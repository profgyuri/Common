using Microsoft.Extensions.DependencyInjection;

namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

/// <summary>
/// Performs asynchronous VM-first navigation.
/// </summary>
public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly INavigationRegistry _registry;
    private readonly NavigationState _state;

    public NavigationService(
        IServiceProvider serviceProvider,
        INavigationRegistry registry,
        NavigationState state)
    {
        _serviceProvider = serviceProvider;
        _registry = registry;
        _state = state;
    }

    public bool CanNavigate(string route) => _registry.TryResolve(route, out _);

    public Task NavigateToRouteAsync(string route, object? parameter = null,
        CancellationToken cancellationToken = default)
    {
        if (!_registry.TryResolve(route, out var target) || target is null)
        {
            throw new InvalidOperationException($"Route '{route}' is not registered.");
        }

        var viewModel = _serviceProvider.GetRequiredService(target.ViewModelType);
        if (viewModel is ViewModelBase vm)
        {
#pragma warning disable CS4014
            vm.EnsureInitializedAsync(cancellationToken);
#pragma warning restore CS4014
        }

        _state.CurrentRoute = target.Route;
        _state.CurrentViewModel = viewModel;
        
        return Task.CompletedTask;
    }
}