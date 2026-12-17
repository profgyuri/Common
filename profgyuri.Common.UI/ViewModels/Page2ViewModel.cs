using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

namespace profgyuri.Common.UI.ViewModels;

public partial class Page2ViewModel : ViewModelBase
{
    public Page2ViewModel(IMessenger messenger) : base(messenger)
    { }
    
    [ObservableProperty]
    private string _text = "Hello Page 2!";
}