# profgyuri.Common.AvaloniaScaffolding

## Dependency Injection

I try collect the most useful code for Avalonia project scaffolding that I've come across. This repository contains a collection of modules, views, view models, and other components that can be used to quickly bootstrap an Avalonia UI application.

First, you can install the NuGet package `profgyuri.Common.AvaloniaScaffolding` in your Avalonia project.

After that I strongly suggest to start with modifying the 'App.xaml.cs' file, as this is where you can configure the DI container. Everything you need from this package can be registered via the ```.AddCommonServices();``` extension method. The most basic setup can look like this:

```csharp
public async override void OnFrameworkInitializationCompleted()
{
    var collection = new ServiceCollection();
    
    collection.AddCommonServices();
    
    var serviceProvider = collection.BuildServiceProviderWithModules(new[] { "profgyuri." });
    
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
        var windowManager = serviceProvider.GetRequiredService<IWindowManager>();
        await windowManager.OpenWindowAsync<MainViewModel>();
    }

    base.OnFrameworkInitializationCompleted();
} 
```

This approach uses the `Microsoft.Extensions.DependencyInjection` framework. If you want to use a different DI container, you can modify the code based on the contents of `DependencyInjection.cs`.

You may have also noticed, that we build the service provider with modules via a new extension method. As for argument, this method takes in an array, that contains the start (or entirety) of the name of the namespaces that contain your modules.

### Modules

You can create your own modules by implementing the `IModule` interface. Modules are used to register services in the DI container, and also routes and view-viewmodel pairs for their respective registries. Here's an example of a simple module:

```csharp
public class UiModule : IModule
{
    // optional
    public string Name { get; } = "UiModule";
    public void RegisterServices(IServiceCollection services)
    {
        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();
        services.AddTransient<Page1ViewModel>();
        services.AddTransient<Page2ViewModel>();
        services.AddTransient<DummyPage1>();
        services.AddTransient<DummyPage2>();
    }

    public void RegisterNavigation(INavigationRegistry registry)
    {
        registry.Register<Page1ViewModel>("page1");
        registry.Register<Page2ViewModel>("page2");
    }

    public void RegisterViews(IViewRegistry registry)
    {
        registry.Register<MainViewModel, MainWindow>();
        registry.Register<Page1ViewModel, DummyPage1>();
        registry.Register<Page2ViewModel, DummyPage2>();
    }
}
```

The `RegisterServices` method is used to register everything you have to call back from the DI container. The `RegisterNavigation` is basically just giving names to view-viewmodel pairs - this route name will be used by the navigation system. The `RegisterViews` method is used to pair up views with viewmodels.

Since this is pairing only used by the navigation service, we still need to create the data templates in `App.xaml`:
```xaml
<Application.DataTemplates>
    <!-- With this navigation system, we don't need the ViewLocator -->
    <DataTemplate DataType="{x:Type viewModels:Page1ViewModel}">
        <views:DummyPage1/>
    </DataTemplate>
    <DataTemplate DataType="{x:Type viewModels:Page2ViewModel}">
        <views:DummyPage2/>
    </DataTemplate>
</Application.DataTemplates>
```

#### ViewModelBase

The `ViewModelBase.cs` implementation provides much more, that the basic `ObservableObject` inheritance. 

The `Messenger` is used to send and receive messages between viewmodels. It is a powerful tool for decoupling viewmodels and making them more modular. It is also just a wrapper around the `WeakReferenceMessenger` from the `CommunityToolkit.Mvvm` package. Imo, the syntax is much simpler this way (maybe just skill issue).

Sending a message:
```csharp
Messenger.Send<ImportantMessage>();
// or
Messenger.Send(new ImportantMessage(){ Status = "test" });
```

Consuming the message:
```csharp
RegisterMessage<ImportantMessage>(message =>
{
    StatusProperty = message.Status;
    // do something
});
```

`ImportantMessage` is just the random name of a class, that in this example has a `Status` property.

If you have to make some calls that may block the UI thread, you can override `InitializeAsync`:

```csharp
protected override async Task InitializeAsync()
{
    await base.InitializeAsync();
    // do something
}
```

This method is always called by the `EnsureInitialized()` method call via the navigation system. It'll be executed only once, no matter what, so you can keep calling it manually if you have trust issues, or you have your own navigation system.

#### WindowViewModelBase

`ViewModelBase` class is used for pages, user controls and whatnot, and `WindowViewModelBase` is used for windows.

The important distinction is that `WindowViewModelBase` already implements everything needed for navigation within the window, and this is also how the window manager works.

Notice, how in the [demo application](https://github.com/profgyuri/Common/tree/master/profgyuri.Common.UI) the `MainViewModel` implements from `WindowViewModelBase`, while the pages implement from `ViewModelBase`.

## Navigation

We already talked about giving names to view-viewmodel pairs and this is where it comes into play. Following that example, this is how you would initialize a layout within the main window:

`await NavigationService.NavigateToRouteAsync("page2", cancellationToken: cancellationToken);`

This call will modify the `CurrentViewModel` property of the window. This property has to be bound to worth something, and since we already told the system in `App.xaml`, which view has to be rendered for which viewmodel, the only step left is to bind to a `ContentControl`:

`<ContentControl Content="{Binding CurrentViewModel}"/>`

If you put a navbar next to this `ContentControl`, you can navigate between pages by clicking on the navbar items. The navbar items should have their `Command` property bound to the `NavigateCommand` command found in the `ViewModelBase`, with the `CommandParameter` set to the name of the viewmodel you want to navigate to. For the sake of simplicity, see the button in the demo app:

```xaml
<Button Grid.Column="1" Grid.Row="0" 
        Command="{Binding NavigateCommand}"
        CommandParameter="page1">Page 1</Button>
```

### Window Manager

Using the `IWindowManager` interface should be pretty straightforward. You can either get a registered window instance if you want to handle the `.Show()` call yourself, or you can call the built-in Open method, where you can specify if the window should be modal. In that case you also have to specify the owner window.

Example for replacing Avalonia's built-in window open logic:

```csharp
if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
{
    var windowManager = serviceProvider.GetRequiredService<IWindowManager>();
    await windowManager.OpenWindowAsync<MainViewModel>();
}
```