using Microsoft.Extensions.DependencyInjection;
using profgyuri.Common.Navigation;

namespace profgyuri.Common;

public static class DependencyInjection
{
    public static IServiceCollection RegisterCommonServices(this IServiceCollection services)
    {
        services.AddSingleton<IInitializeAsync, ViewModelBase>();
        services.AddSingleton<IViewRegistry, ViewRegistry>();
        services.AddScoped<NavigationState>();
        services.AddSingleton<IWindowManager, WindowManager>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<INavigationRegistry, NavigationRegistry>();
        
        return services;
    }
}