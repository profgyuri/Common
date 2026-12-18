using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using profgyuri.Common.AvaloniaScaffolding.Navigation;

namespace profgyuri.Common.AvaloniaScaffolding;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonServices(this IServiceCollection services)
    {
        services.AddSingleton<IInitializeAsync, ViewModelBase>();
        services.AddSingleton<IViewRegistry, ViewRegistry>();
        services.AddScoped<NavigationState>();
        services.AddSingleton<IWindowManager, WindowManager>();
        services.AddScoped<INavigationService, NavigationService>();
        services.AddSingleton<INavigationRegistry, NavigationRegistry>();
        services.AddSingleton<IMessenger, WeakReferenceMessenger>();
        
        return services;
    }
    
    public static ServiceProvider BuildServiceProviderWithModules(this IServiceCollection services, string[] moduleAssemblies)
    {
        var modules = ModuleCatalog.DiscoverModules(moduleAssemblies);
        foreach (var module in modules)
        {
            module.RegisterServices(services);
        }
        
        var serviceProvider = services.BuildServiceProvider();
        
        foreach (var module in modules)
        {
            module.RegisterViews(serviceProvider.GetRequiredService<IViewRegistry>());
            module.RegisterNavigation(serviceProvider.GetRequiredService<INavigationRegistry>());
        }

        return serviceProvider;
    }

}