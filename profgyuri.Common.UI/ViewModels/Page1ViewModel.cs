using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using profgyuri.Common.AvaloniaScaffolding;

namespace profgyuri.Common.UI.ViewModels;

public partial class Page1ViewModel : ViewModelBase
{
    public Page1ViewModel(IMessenger messenger) : base(messenger)
    { }
    
    [ObservableProperty]
    private string _text = "";

    public override async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Text = "Hello Page 1!";
        await base.InitializeAsync(cancellationToken);
    }
}