namespace profgyuri.Common.AvaloniaScaffolding.Navigation;

public class ViewRegistry : IViewRegistry
{
    private readonly Dictionary<Type, Type> _map = new();
    
    public void Register<TWindowViewModel, TShell>() where TWindowViewModel : ViewModelBase where TShell : class
    {
        if (!_map.TryAdd(typeof(TWindowViewModel), typeof(TShell)))
        {
            throw new InvalidOperationException(
                $"{typeof(TWindowViewModel).Name} is already mapped to {_map[typeof(TWindowViewModel)].Name}.");
        }
    }

    public Type Resolve<TWindowViewModel>() where TWindowViewModel : ViewModelBase
    {
        if (_map.TryGetValue(typeof(TWindowViewModel), out var windowType))
            return windowType;

        throw new InvalidOperationException(
            $"No window registered for shell ViewModel {typeof(TWindowViewModel).Name}.");
    }
}