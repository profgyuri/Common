using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

namespace profgyuri.Common.AvaloniaScaffolding;

public partial class ViewModelBase : ObservableObject, IInitializeAsync, IDisposable
{
    private int _isInitialized;
    private int _isDisposed;
    private int _hasMessageRegistrations;
    private readonly SemaphoreSlim _initializeSync = new(1, 1);

    public ViewModelBase(IMessenger messenger)
    {
        Messenger = messenger ?? throw new ArgumentNullException(nameof(messenger), "You have to register a messenger instance in your DI container.");
    }
    
    /// <summary>
    /// Gets a unique identifier for this view model instance for logging and debugging.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();
    
    /// <summary>
    /// Gets the messenger used for decoupled communication.
    /// </summary>
    protected IMessenger Messenger { get; }
    
    /// <summary>
    /// Gets a value that indicates whether this instance was initialized successfully.
    /// </summary>
    public bool IsInitialized => Volatile.Read(ref _isInitialized) == 1;
    
    /// <summary>
    /// Gets or sets a value that indicates whether this instance is actively visible.
    /// </summary>
    [ObservableProperty] public partial bool IsActive { get; set; }
    
    /// <summary>
    /// Registers a message handler for the current view model instance.
    /// </summary>
    /// <typeparam name="TMessage">The message type.</typeparam>
    /// <param name="handler">The message handler action.</param>
    protected void RegisterMessage<TMessage>(Action<TMessage> handler) where TMessage : class
    {
        ArgumentNullException.ThrowIfNull(handler);
        ThrowIfDisposed();

        Messenger.Register<ViewModelBase, TMessage>(this, (_, message) => handler(message));
        Volatile.Write(ref _hasMessageRegistrations, 1);
    }
    
    /// <summary>
    /// Unregisters all messenger handlers for the current view model instance.
    /// </summary>
    protected void UnregisterAllMessages()
    {
        if (Interlocked.Exchange(ref _hasMessageRegistrations, 0) == 0)
        {
            return;
        }

        Messenger.UnregisterAll(this);
    }
    
    /// <summary>
    /// Initializes the view model.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel initialization.</param>
    /// <returns>A task representing initialization logic.</returns>
    public virtual Task InitializeAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    
    /// <summary>
    /// Ensures <see cref="InitializeAsync"/> runs once per view model instance.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel initialization.</param>
    /// <returns>A task representing initialization coordination.</returns>
    public async Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (Volatile.Read(ref _isInitialized) == 1)
        {
            return;
        }

        await _initializeSync.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (Volatile.Read(ref _isInitialized) == 1)
            {
                return;
            }

            await InitializeAsync(cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref _isInitialized, 1);
        }
        finally
        {
            _initializeSync.Release();
        }
    }
    
    /// <summary>
    /// Disposes this view model instance and unregisters message handlers.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _isDisposed, 1) == 1)
        {
            return;
        }

        UnregisterAllMessages();
        _initializeSync.Dispose();
        GC.SuppressFinalize(this);
    }
    
    private void ThrowIfDisposed()
    {
        if (Volatile.Read(ref _isDisposed) == 1)
        {
            throw new ObjectDisposedException(GetType().FullName);
        }
    }
}