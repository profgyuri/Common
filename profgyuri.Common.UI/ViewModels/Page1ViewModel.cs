using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

namespace profgyuri.Common.UI.ViewModels;

public partial class Page1ViewModel : ViewModelBase
{
    public Page1ViewModel(IMessenger messenger) : base(messenger)
    { }
    
    [ObservableProperty]
    private string _text = "Hello Page 1!";
}