using Avalonia.Controls;

namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

public interface IWindowManager
{
    /// <summary>
    /// Opens the window assigned to the specified view model.
    /// </summary>
    /// <param name="isModal">Whether the window should be modal.</param>
    /// <param name="parent">The parent window for the modal window. Required when IsModal is true.</param>
    /// <param name="ct">Token to cancel the operation.</param>
    /// <typeparam name="TWindowViewModelBase">Type of the shell view model.</typeparam>
    Task OpenWindowAsync<TWindowViewModelBase>(bool isModal = false, Window? parent = null, CancellationToken ct = default) where TWindowViewModelBase : WindowViewModelBase;
    
    /// <summary>
    /// Returns the window assigned to the specified view model.
    /// </summary>
    /// <typeparam name="TWindowViewModelBase">Type of the shell view model.</typeparam>
    Task<Window> GetWindowAsync<TWindowViewModelBase>(CancellationToken ct = default) where TWindowViewModelBase : WindowViewModelBase;
}