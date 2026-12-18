using Microsoft.Extensions.DependencyInjection;
using profgyuri.Common.AvaloniaScaffolding;
using profgyuri.Common.AvaloniaScaffolding.Navigation;
using profgyuri.Common.UI.ViewModels;
using profgyuri.Common.UI.Views;

namespace profgyuri.Common.UI;

public class UiModule : IModule
{
    // optional
    public string Name { get; } = "UiModule";
    public void RegisterServices(IServiceCollection services)
    {
        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();
        services.AddTransient<Page1ViewModel>();
        services.AddTransient<Page2ViewModel>();
        services.AddTransient<DummyPage1>();
        services.AddTransient<DummyPage2>();
    }

    public void RegisterNavigation(INavigationRegistry registry)
    {
        registry.Register<Page1ViewModel>("page1");
        registry.Register<Page2ViewModel>("page2");
    }

    public void RegisterViews(IViewRegistry registry)
    {
        registry.Register<MainViewModel, MainWindow>();
        registry.Register<Page1ViewModel, DummyPage1>();
        registry.Register<Page2ViewModel, DummyPage2>();
    }
}