using System;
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

public partial class PlayerContainerViewModel : ViewModelBase
{
    private readonly IConfigurationService _configurationService;
    private readonly IPlaybackManager _playbackManager;
    private readonly IQueueManager _queueManager;

    private bool _isPolling = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MusicLoaded))]
    public partial AudioMetadataObservable? CurrentSong { get; set; }

    public bool MusicLoaded => CurrentSong is not null;

    [ObservableProperty]
    public partial bool SliderIsDragging { get; set; }

    // States
    [ObservableProperty]
    public partial bool StateIsPlaying { get; set; }

    [ObservableProperty]
    public partial int StateCurrentDuration { get; set; } = 0;

    [ObservableProperty]
    public partial float StateCurrentVolume { get; set; } = 1;

    public bool StateVolumeIsMuted { get; set; } = false;

    [ObservableProperty]
    public partial float StateUnmutedVolume { get; set; }

    public bool QueueIsAtStart => _queueManager.IsAtStart();

    public bool QueueIsAtEnd => _queueManager.IsAtEnd();

    public PlayerContainerViewModel(IConfigurationService configurationService, IPlaybackManager playbackManager, IQueueManager queueManager)
    {
        _configurationService = configurationService;
        _playbackManager = playbackManager;
        _queueManager = queueManager;

        _queueManager.QueueUpdated += () => Dispatcher.UIThread.Post(() =>
        {
            OnPropertyChanged(nameof(QueueIsAtStart));
            OnPropertyChanged(nameof(QueueIsAtEnd));
        });

        StateVolumeIsMuted = _configurationService.GetValueOrDefault("audio.isMuted", false);
        var loadedVolume = _configurationService.GetValueOrDefault<float>("audio.volume", 1);

        StateUnmutedVolume = loadedVolume;
        StateCurrentVolume = StateVolumeIsMuted ? 0 : loadedVolume;

        var playback = _playbackManager.GetAudioPlayback();
        playback.Volume = StateCurrentVolume;
        playback.StateChanged += (_, state) =>
        {
            StateIsPlaying = !(state == PlaybackState.Paused || state == PlaybackState.Stopped);

            if (state == PlaybackState.Stopped && !QueueIsAtEnd) GotoNextTrack();
        };

        var pollTimer = new DispatcherTimer()
        {
            Interval = TimeSpan.FromMilliseconds(33),
        };

        pollTimer.Tick += (_, _) => PollPlayback();
        pollTimer.Start();
    }

    private void PollPlayback()
    {
        var playback = _playbackManager.GetAudioPlayback();
        if (SliderIsDragging) return;

        _isPolling = true;
        StateCurrentDuration = (int)playback.TimePositionSeconds;
        _isPolling = false;
    }

    private void Seek(int seconds) => _playbackManager.GetAudioPlayback().TimePositionSeconds = seconds;

    partial void OnStateCurrentDurationChanged(int value)
    {
        if (_isPolling || SliderIsDragging) return;

        Seek(value);
    }

    partial void OnSliderIsDraggingChanged(bool value)
    {
        if (!value) Seek(StateCurrentDuration);
    }

    partial void OnStateCurrentVolumeChanged(float value)
    {
        var playback = _playbackManager.GetAudioPlayback();
        playback.Volume = value;

        var mainView = App.Services.GetRequiredService<MainViewModel>();
        mainView.AudioIsMuted = value == 0;
        StateVolumeIsMuted = value == 0;

        _configurationService.SetValue("audio.volume", StateVolumeIsMuted ? StateUnmutedVolume : value);
    }

    [RelayCommand]
    private void TogglePlayback()
    {
        StateIsPlaying = !StateIsPlaying;

        var playback = _playbackManager.GetAudioPlayback();

        if (!StateIsPlaying) playback.Pause();
        else playback.Play();
    }

    [RelayCommand]
    private void ToggleMuteVolume()
    {
        StateVolumeIsMuted = !StateVolumeIsMuted;
        _configurationService.SetValue("audio.isMuted", StateVolumeIsMuted);

        if (!StateVolumeIsMuted)
        {
            StateCurrentVolume = StateUnmutedVolume;
        }
        else
        {
            StateUnmutedVolume = StateCurrentVolume;
            StateCurrentVolume = 0;
        }
    }

    [RelayCommand]
    private void GotoPreviousTrack()
    {
        LoadMusic(_queueManager.DecrementSong());
    }

    [RelayCommand]
    private void GotoNextTrack()
    {
        LoadMusic(_queueManager.IncrementSong());
    }

    public void LoadMusic(AudioMetadata? metadata)
    {
        if (metadata is not AudioMetadata meta) return;
        CurrentSong = new AudioMetadataObservable(meta);

        if (!_playbackManager.TryLoadFile(meta.Path)) return;

        StateIsPlaying = true;
        _playbackManager.GetAudioPlayback().Play();
    }
}
