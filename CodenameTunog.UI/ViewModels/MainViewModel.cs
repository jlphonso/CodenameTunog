using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using CodenameTunog.Core.Audio;
using CodenameTunog.Core.Index;
using CodenameTunog.Core.Native.Audio;
using CodenameTunog.UI.Observables;
using CodenameTunog.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace CodenameTunog.UI.ViewModels;

public partial class MenuChoice : ObservableObject
{
    public string Group { get; init; } = null!;
    public string Label { get; init; } = null!;
    public object Value { get; init; } = null!;

    public bool IsSelected { get; init; } = false;
    public ICommand OnPick { get; init; } = null!;
};

public partial class MainViewModel : ViewModelBase
{
    private readonly IConfigurationService _configurationService;
    private readonly IFileProviderService _fileProvider;
    private readonly IMetadataManager _metadataManager;
    private readonly IPlaybackManager _playbackManager;
    private readonly IQueueManager _queueManager;

    [ObservableProperty]
    public partial ViewModelBase CurrentPage { get; set; }

    public MenuPicker<string> ThemePicker { get; } = null!;
    public MenuPicker<AudioDeviceInfo> AudioDevicePicker { get; } = null!;
    public MenuPicker<float> AudioSpeedPicker { get; } = null!;

    public AudioDeviceInfo CurrentAudioDevice;
    
    [ObservableProperty]
    public partial bool AudioIsMuted { get; set; } = false;

    public Dictionary<string, ViewModelBase> Pages = new() {
        ["home"] = new HomeViewModel(),
        // ["settings"] = new SettingsViewModel(),
    };

    public MainViewModel(IConfigurationService configurationService, IFileProviderService fileProvider, IMetadataManager metadataManager, IPlaybackManager playbackManager, IQueueManager queueManager)
    {
        _configurationService = configurationService;
        _fileProvider = fileProvider;
        _metadataManager = metadataManager;
        _playbackManager = playbackManager;
        _queueManager = queueManager;

        CurrentPage = Pages["home"];

        CurrentAudioDevice = _playbackManager.GetCurrentDevice();

        ThemePicker = new()
        {
            GroupName = "interface.theme",
            PickedValue = _configurationService.GetValueOrDefault("interface.theme", "Default"),
            Labeler = (v) => v,
            OnChoiceRefresh = () => ["Default", "Light", "Dark"],
            OnPick = OnThemePicked,
        };
        ThemePicker.RefreshChoices();
        ThemePicker.OnPick(ThemePicker.PickedValue);

        AudioDevicePicker = new()
        {
            GroupName = "audio.device",
            PickedValue = _playbackManager.GetCurrentDevice(),
            Labeler = (v) => v.Name,
            OnChoiceRefresh = () => _playbackManager.GetPlaybackDevices(),
            OnPick = OnAudioDevicePicked,
        };
        AudioDevicePicker.RefreshChoices();
        // don't need to invoke the OnPick here since we don't load config

        AudioSpeedPicker = new()
        {
            GroupName = "audio.speed",
            PickedValue = _configurationService.GetValueOrDefault("audio.speed", 1f),
            Labeler = (v) => $"{v}x",
            OnChoiceRefresh = () => [0.5f, 1f, 1.5f, 2f],
            OnPick = OnAudioSpeedPicked,
        };
        AudioSpeedPicker.RefreshChoices();
        AudioSpeedPicker.OnPick(AudioSpeedPicker.PickedValue);

        var pollTimer = new DispatcherTimer()
        {
            Interval = TimeSpan.FromMilliseconds(500),
        };

        pollTimer.Tick += (_, _) => AudioDevicePicker.RefreshChoices();
        pollTimer.Start();
    }

    private void OnThemePicked(string value)
    {
        var themeVariant = value switch
        {
            "Default" => ThemeVariant.Default,
            "Light" => ThemeVariant.Light,
            "Dark" => ThemeVariant.Dark,
            _ => throw new UnreachableException()
        };
        var app = Application.Current!;

        app.RequestedThemeVariant = themeVariant;
        _configurationService.SetValue("interface.theme", value);
    }

    private void OnAudioDevicePicked(AudioDeviceInfo value)
    {
        _playbackManager.ChangePlaybackDevice(new()
        {
            Id = value.Id,
            SampleRate = 0,
            Channels = 0,
        });
    }

    private void OnAudioSpeedPicked(float value)
    {
        _playbackManager.GetAudioPlayback().Pitch = value;
        _configurationService.SetValue("audio.speed", value);
    }

    [RelayCommand]
    private async Task ClickOnOpenFile()
    {
        using var file = await _fileProvider.OpenFileAsync([
            new FilePickerFileType("Sound file")
            {
                Patterns = ["*.mp3","*.mpga","*.wav","*.wave","*.flac"]
            },
        ]);
        if (file is null) return;

        var path = file.Path.LocalPath;
        if (!_metadataManager.TryGetMetadata(path, out var metadata)) return;

        var player = App.Services.GetRequiredService<PlayerContainerViewModel>();

        if (_queueManager.Enqueue(metadata.Value))
            player.LoadMusic(_queueManager.GotoPosition(_queueManager.Count));
    }

    [RelayCommand]
    private async Task ClickOnOpenFolder()
    {
        using var folder = await _fileProvider.OpenFolderAsync();
        if (folder is null) return;

        var player = App.Services.GetRequiredService<PlayerContainerViewModel>();

        var gotSomethingUnique = false;

        await foreach (var file in folder.GetItemsAsync())
        {
            var path = file.Path.LocalPath;
            if (!_metadataManager.TryGetMetadata(path, out var metadata)) continue;

            gotSomethingUnique |= _queueManager.Enqueue(metadata.Value);
        }

        if (gotSomethingUnique)
            player.LoadMusic(_queueManager.GotoPosition(_queueManager.Count));
    }

    [RelayCommand]
    private async Task ClickOnExit()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.TryShutdown();
    }

    [RelayCommand]
    private void ClickOnIncreaseVolume()
    {
        var player = App.Services.GetRequiredService<PlayerContainerViewModel>();

        player.StateCurrentVolume = Math.Min(1, player.StateCurrentVolume + 0.1f);
    }

    [RelayCommand]
    private void ClickOnDecreaseVolume()
    {
        var player = App.Services.GetRequiredService<PlayerContainerViewModel>();

        player.StateCurrentVolume = Math.Max(0, player.StateCurrentVolume - 0.1f);
    }

    [RelayCommand]
    private void ClickOnToggleMuteVolume()
    {
        var player = App.Services.GetRequiredService<PlayerContainerViewModel>();

        player.ToggleMuteVolumeCommand.Execute(null);
    }
}
