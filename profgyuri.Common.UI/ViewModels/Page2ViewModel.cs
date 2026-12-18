using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using profgyuri.Common.AvaloniaScaffolding;

namespace profgyuri.Common.UI.ViewModels;

public partial class Page2ViewModel : ViewModelBase
{
    public Page2ViewModel(IMessenger messenger) : base(messenger)
    { }
    
    [ObservableProperty]
    private string _text = "";

    public override async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Text = "Dummy loading...";
        await Task.Delay(15000, cancellationToken);
        Text = "Hello Page 2!";
        await base.InitializeAsync(cancellationToken);
    }
}