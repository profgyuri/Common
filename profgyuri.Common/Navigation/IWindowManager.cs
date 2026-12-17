namespace profgyuri.Common.Navigation;

public interface IWindowManager
{
    /// <summary>
    /// Opens the window assigned to the specified view model.
    /// </summary>
    /// <param name="ct">Token to cancel the operation.</param>
    /// <typeparam name="TWindowViewModelBase">Type of the shell view model.</typeparam>
    Task OpenWindowAsync<TWindowViewModelBase>(CancellationToken ct) where TWindowViewModelBase : WindowViewModelBase;
}