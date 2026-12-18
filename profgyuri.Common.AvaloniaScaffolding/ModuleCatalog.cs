using System.Reflection;

namespace profgyuri.Common.AvaloniaScaffolding;

/// <summary>
/// Stores discovered modules and provides discovery helpers.
/// </summary>
public static class ModuleCatalog
{
    /// <summary>
    /// Discovers modules through assembly scanning.
    /// </summary>
    /// <param name="scanAssemblyPrefixes">Assembly prefixes to scan.</param>
    /// <returns>A deterministic discovered module list.</returns>
    public static IReadOnlyList<IModule> DiscoverModules(string[] scanAssemblyPrefixes)
    {
        var discovered = new List<IModule>();
        var seenModuleTypes = new HashSet<Type>();

        var prefixes = scanAssemblyPrefixes
            .Where(prefix => !string.IsNullOrWhiteSpace(prefix))
            .Select(prefix => prefix.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var candidateAssemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => !assembly.IsDynamic)
            .Where(assembly =>
            {
                if (prefixes.Length == 0)
                {
                    return true;
                }

                var assemblyName = assembly.GetName().Name ?? string.Empty;
                return prefixes.Any(prefix => assemblyName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            })
            .OrderBy(assembly => assembly.GetName().Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        foreach (var assembly in candidateAssemblies)
        {
            foreach (var moduleType in GetLoadableModuleTypes(assembly))
            {
                if (!seenModuleTypes.Add(moduleType))
                {
                    continue;
                }

                if (Activator.CreateInstance(moduleType) is not IModule module)
                {
                    continue;
                }

                discovered.Add(module);
            }
        }

        EnsureUniqueNames(discovered);
        return discovered;
    }

    private static IEnumerable<Type> GetLoadableModuleTypes(Assembly assembly)
    {
        try
        {
            return assembly
                .GetTypes()
                .Where(type =>
                    typeof(IModule).IsAssignableFrom(type) &&
                    type is { IsClass: true, IsAbstract: false } &&
                    (type.IsPublic || type.IsNestedPublic) &&
                    type.GetConstructor(Type.EmptyTypes) is not null)
                .OrderBy(type => type.FullName, StringComparer.Ordinal)
                .ToArray();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types
                .Where(type => type is not null)
                .Cast<Type>()
                .Where(type =>
                    typeof(IModule).IsAssignableFrom(type) &&
                    type is { IsClass: true, IsAbstract: false } &&
                    (type.IsPublic || type.IsNestedPublic) &&
                    type.GetConstructor(Type.EmptyTypes) is not null)
                .OrderBy(type => type.FullName, StringComparer.Ordinal)
                .ToArray();
        }
    }

    private static void EnsureUniqueNames(IEnumerable<IModule> modules)
    {
        var duplicate = modules
            .GroupBy(module => module.Name, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicate is null)
        {
            return;
        }

        throw new InvalidOperationException($"Duplicate module name detected: '{duplicate.Key}'.");
    }
}