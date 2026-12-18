namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

/// <summary>
/// Stores shell - view model pairs.
/// </summary>
public interface IViewRegistry
{
    /// <summary>
    /// Registers a view - view model pair.
    /// </summary>
    void Register<TViewModel, TView>() where TViewModel : ViewModelBase where TView : class;

    /// <summary>
    /// Resolves a view from a view model type.
    /// </summary>
    Type Resolve<TViewModel>() where TViewModel : ViewModelBase;
}