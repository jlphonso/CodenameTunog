using System;
using Avalonia.Threading;
using CodenameTunog.Core.Audio;
using CodenameTunog.Core.Index;
using CodenameTunog.Core.Native.Audio;
using CodenameTunog.UI.Observables;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CodenameTunog.UI.ViewModels;

public partial class PlayerContainerViewModel : ViewModelBase
{
    private readonly IPlaybackManager _playbackManager;
    private readonly IQueueManager _queueManager;

    private bool _isPolling = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MusicLoaded))]
    public partial SongMetadataObservable? CurrentSong { get; set; }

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

    [ObservableProperty]
    public partial float StateUnmutedVolume { get; set; }

    public bool QueueIsAtStart => _queueManager.IsAtStart();

    public bool QueueIsAtEnd => _queueManager.IsAtEnd();

    public PlayerContainerViewModel(IPlaybackManager playbackManager, IQueueManager queueManager)
    {
        _playbackManager = playbackManager;
        _queueManager = queueManager;

        _queueManager.PositionChanged += (i) => Dispatcher.UIThread.Post(() =>
        {
            OnPropertyChanged(nameof(QueueIsAtStart));
            OnPropertyChanged(nameof(QueueIsAtEnd));
        });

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
        if (StateCurrentVolume > 0.01)
        {
            StateUnmutedVolume = StateCurrentVolume;
            StateCurrentVolume = 0;
        }
        else
        {
            StateCurrentVolume = StateUnmutedVolume;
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

    public void LoadMusic(SongMetadata? metadata)
    {
        CurrentSong = metadata is not null ? new SongMetadataObservable(metadata.Value) : null;

        if (CurrentSong is not null)
        {
            StateIsPlaying = true;
            _playbackManager.LoadPlaybackFromFile(metadata!.Value.Path);
            _playbackManager.GetAudioPlayback().Play();
        }
    }
}
