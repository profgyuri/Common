using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace profgyuri.Common.Navigation;

public class WindowManager : IWindowManager
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IViewRegistry _viewRegistry;

    public WindowManager(IServiceProvider serviceProvider, IViewRegistry viewRegistry)
    {
        _serviceProvider = serviceProvider;
        _viewRegistry = viewRegistry;
    }

    public async Task OpenWindowAsync<TWindowViewModelBase>(CancellationToken ct = default) where TWindowViewModelBase : WindowViewModelBase
    {
        var window = await GetWindowAsync<TWindowViewModelBase>(ct);
        
        window.Show();
    }

    public async Task<Window> GetWindowAsync<TWindowViewModelBase>(CancellationToken ct = default) where TWindowViewModelBase : WindowViewModelBase
    {
        var viewModel = _serviceProvider.GetRequiredService<TWindowViewModelBase>();
        var view = _viewRegistry.Resolve<TWindowViewModelBase>();
        
        var window = (Window)ActivatorUtilities.CreateInstance(_serviceProvider, view, viewModel);
        await viewModel.EnsureInitializedAsync(ct);
        window.DataContext = viewModel;
        
        return window;
    }
}