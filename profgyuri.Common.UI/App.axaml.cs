using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using profgyuri.Common.Navigation;
using profgyuri.Common.UI.ViewModels;
using profgyuri.Common.UI.Views;

namespace profgyuri.Common.UI;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public async override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        
        collection.AddCommonServices();
        
        var serviceProvider = collection.BuildServiceProviderWithModules(new[] { "profgyuri." });
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var windowManager = serviceProvider.GetRequiredService<IWindowManager>();
            await windowManager.OpenWindowAsync<MainViewModel>();
        }

        base.OnFrameworkInitializationCompleted();
    }
}