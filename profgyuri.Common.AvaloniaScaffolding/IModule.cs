using Microsoft.Extensions.DependencyInjection;
using profgyuri.Common.AvaloniaScaffolding.Navigation;

namespace profgyuri.Common.AvaloniaScaffolding;

/// <summary>
/// Defines a composable MVVM module.
/// </summary>
public interface IModule
{
    /// <summary>
    /// Gets the unique module name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Registers module services.
    /// </summary>
    void RegisterServices(IServiceCollection services);

    /// <summary>
    /// Registers module navigation routes.
    /// </summary>
    void RegisterNavigation(INavigationRegistry registry);
    
    /// <summary>
    /// Pairs views with their respective view models.
    /// </summary>
    void RegisterViews(IViewRegistry registry);
}