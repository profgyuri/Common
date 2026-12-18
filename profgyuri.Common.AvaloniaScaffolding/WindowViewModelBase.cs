using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using profgyuri.Common.AvaloniaScaffolding.Navigation;

namespace profgyuri.Common.AvaloniaScaffolding;

public abstract partial class WindowViewModelBase : ViewModelBase
{
    protected readonly INavigationService NavigationService;
    private readonly NavigationState _navigationState;
    
    [ObservableProperty] public partial object? CurrentViewModel { get; set; }
    [ObservableProperty] public partial string CurrentRoute { get; set; } = string.Empty;
    
    public WindowViewModelBase(
        INavigationService navigationService,
        NavigationState navigationState,
        IMessenger messenger) : base(messenger)
    {
        NavigationService = navigationService;
        _navigationState = navigationState;
        CurrentRoute = _navigationState.CurrentRoute;
        CurrentViewModel = _navigationState.CurrentViewModel;
        _navigationState.PropertyChanged += OnNavigationStateChanged;
    }
    
    [RelayCommand]
    protected Task NavigateAsync(string route) => NavigationService.NavigateToRouteAsync(route);
    
    private void OnNavigationStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NavigationState.CurrentRoute))
        {
            CurrentRoute = _navigationState.CurrentRoute;
        }

        if (e.PropertyName == nameof(NavigationState.CurrentViewModel))
        {
            CurrentViewModel = _navigationState.CurrentViewModel;
        }
    }
}