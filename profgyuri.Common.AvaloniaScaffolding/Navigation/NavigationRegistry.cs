using System.Collections.Concurrent;

namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

/// <summary>
/// Stores route-to-view model mappings.
/// </summary>
public sealed class NavigationRegistry : INavigationRegistry
{
    private readonly ConcurrentDictionary<string, NavigationTarget> _routes =
        new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> Routes => _routes.Keys.ToArray();

    public void Register<TViewModel>(string route) where TViewModel : class
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            throw new ArgumentException("Route must be non-empty.", nameof(route));
        }

        var normalizedRoute = route.Trim();
        var target = new NavigationTarget(normalizedRoute, typeof(TViewModel));
        if (!_routes.TryAdd(normalizedRoute, target))
        {
            throw new InvalidOperationException($"Route '{normalizedRoute}' is already registered.");
        }
    }

    public bool TryResolve(string route, out NavigationTarget? target)
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            target = null;
            return false;
        }

        return _routes.TryGetValue(route.Trim(), out target);
    }
}