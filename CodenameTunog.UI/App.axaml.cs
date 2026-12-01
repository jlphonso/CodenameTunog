using System;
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

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();

            var services = new ServiceCollection();
            services.AddSingleton<IFileProviderService>(new FileProviderService(window));
            services.AddSingleton<IPlaybackManager>(PlaybackManager.Get());
            services.AddSingleton<IQueueManager>(QueueManager.Get());
            services.AddSingleton<IMetadataManager>(MetadataManager.Get());
            
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<PlayerContainerViewModel>();

            var provider = services.BuildServiceProvider();
            Services = provider;

            PlaybackManager.Get().Initialize();

            var timer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(33)
            };

            timer.Tick += (_, _) => PlaybackManager.Get().RunUpdate();
            timer.Start();

            window.DataContext = provider.GetRequiredService<MainViewModel>();
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}