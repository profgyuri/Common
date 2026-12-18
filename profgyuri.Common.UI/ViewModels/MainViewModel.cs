using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using profgyuri.Common.AvaloniaScaffolding;
using profgyuri.Common.AvaloniaScaffolding.Navigation;

namespace profgyuri.Common.UI.ViewModels;

public partial class MainViewModel : WindowViewModelBase
{
    public MainViewModel(INavigationService navigationService, NavigationState navigationState, IMessenger messenger) : 
        base(navigationService, navigationState, messenger)
    {
        RegisterMessage<MainViewModel>(_ =>
        {
            // do something
        });
    }

    public override async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await NavigationService.NavigateToRouteAsync("page2", cancellationToken: cancellationToken);
        
        await base.InitializeAsync(cancellationToken);
    }
}