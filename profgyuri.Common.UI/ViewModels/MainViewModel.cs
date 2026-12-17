using CommunityToolkit.Mvvm.Messaging;
using profgyuri.Common.Navigation;

namespace profgyuri.Common.UI.ViewModels;

public partial class MainViewModel : WindowViewModelBase
{
    public MainViewModel(INavigationService navigationService, NavigationState navigationState, IMessenger messenger) : 
        base(navigationService, navigationState, messenger)
    {
    }
}