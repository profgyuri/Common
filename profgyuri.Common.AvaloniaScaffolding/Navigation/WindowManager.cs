using Avalonia;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

public class WindowManager : IWindowManager
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IViewRegistry _viewRegistry;

    public WindowManager(IServiceProvider serviceProvider, IViewRegistry viewRegistry)
    {
        _serviceProvider = serviceProvider;
        _viewRegistry = viewRegistry;
    }

    public async Task OpenWindowAsync<TWindowViewModelBase>(bool isModal = false, Window? parentWindow = null, CancellationToken ct = default) where TWindowViewModelBase : WindowViewModelBase
    {
        var window = await GetWindowAsync<TWindowViewModelBase>(ct);
        
        if (isModal)
        {
            if (parentWindow is null)
            {
                throw new ArgumentNullException(nameof(parentWindow), "Parent window cannot be null when opening a modal window.");
            }
            
            await window.ShowDialog(parentWindow);
        }
        else
        {
            window.Show();
        }
    }

    public Task<Window> GetWindowAsync<TWindowViewModelBase>(CancellationToken ct = default) where TWindowViewModelBase : WindowViewModelBase
    {
        var viewModel = _serviceProvider.GetRequiredService<TWindowViewModelBase>();
        var view = _viewRegistry.Resolve<TWindowViewModelBase>();
        
        var window = (Window)ActivatorUtilities.CreateInstance(_serviceProvider, view);
        window.DataContext = viewModel;
#pragma warning disable CS4014
        viewModel.EnsureInitializedAsync(ct);
#pragma warning restore CS4014
        
        return Task.FromResult(window);
    }
}