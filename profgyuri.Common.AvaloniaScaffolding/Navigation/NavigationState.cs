using CommunityToolkit.Mvvm.ComponentModel;

namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

/// <summary>
/// Stores the active navigation state for the shell.
/// </summary>
public sealed partial class NavigationState : ObservableObject
{
    [ObservableProperty] public partial string CurrentRoute { get; set; } = string.Empty;

    [ObservableProperty] public partial object? CurrentViewModel { get; set; }
}