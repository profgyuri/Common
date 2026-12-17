using Microsoft.Extensions.DependencyInjection;

namespace profgyuri.Common.Navigation;

public class WindowManager : IWindowManager
{
    private readonly IServiceProvider _serviceProvider;
    
    public async Task OpenWindowAsync<TWindowViewModelBase>(CancellationToken ct) where TWindowViewModelBase : WindowViewModelBase
    {
        var viewModel = _serviceProvider.GetRequiredService<TWindowViewModelBase>();
        
    }
}