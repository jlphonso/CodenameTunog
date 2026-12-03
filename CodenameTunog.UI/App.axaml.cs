using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using CodenameTunog.Core.Audio;
using CodenameTunog.Core.Index;
using CodenameTunog.UI.Services;
using CodenameTunog.UI.ViewModels;
using CodenameTunog.UI.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CodenameTunog.UI;

public partial class App : Application
{
    // incase i really need it
    public static IServiceProvider Services { get; private set; } = null!;

    private bool _shutdownReady = false;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private static ServiceProvider InitializeServices(MainWindow window)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IFileProviderService>(new FileProviderService(window));
        services.AddSingleton<IConfigurationService>(new ConfigurationService());
        services.AddSingleton<IPlaybackManager>(PlaybackManager.Get());
        services.AddSingleton<IQueueManager>(QueueManager.Get());
        services.AddSingleton<IMetadataManager>(MetadataManager.Get());
        
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<PlayerContainerViewModel>();

        return services.BuildServiceProvider();
    }

    private static async Task InitializePost()
    {
        var configurationService = Services.GetRequiredService<IConfigurationService>();

        try
        {
            await configurationService.LoadConfiguration();
        }
        catch (Exception _ex)
        {
            #if DEBUG
            Console.WriteLine(_ex);
            #endif
        }
    }

    private async void OnShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
    {
        if (_shutdownReady) return;
        e.Cancel = true;

        var configurationService = Services.GetRequiredService<IConfigurationService>();

        try
        {
            await configurationService.SaveConfiguration();
        }
        catch (Exception _ex)
        {
            #if DEBUG
            Console.WriteLine(_ex);
            #endif
        }
        finally
        {
            _shutdownReady = true;

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.Shutdown();
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            Services = InitializeServices(window);

            PlaybackManager.Get().Initialize();

            var timer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(33)
            };

            timer.Tick += (_, _) => PlaybackManager.Get().RunUpdate();
            timer.Start();

            Task.Run(() => InitializePost()).GetAwaiter().GetResult();

            window.DataContext = Services.GetRequiredService<MainViewModel>();
            desktop.MainWindow = window;
            desktop.ShutdownRequested += OnShutdownRequested;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
