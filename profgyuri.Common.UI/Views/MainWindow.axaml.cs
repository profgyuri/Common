using Avalonia.Controls;
using profgyuri.Common.UI.ViewModels;

namespace profgyuri.Common.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}