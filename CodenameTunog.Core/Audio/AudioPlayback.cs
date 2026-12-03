using CodenameTunog.Core.Native.Audio;

namespace CodenameTunog.Core.Audio;

public sealed class AudioPlayback
{
    public string PlaybackPath { get; private set; } = "";

    private AudioDevice? currentDevice;
    private AudioSound? currentSound;

    float _volume = 0;
    float _pitch = 0;
    PlaybackState _state = default;

    public float TimePositionSeconds
    {
        get => currentSound?.GetTimePositionSeconds() ?? 0;
        set => currentSound?.SetTimePositionSeconds(value);
    }
    public float Pitch
    {
        get => _pitch;
        set => OnPitchChanged(value);
    }
    public float Volume
    {
        get => _volume;
        set => OnVolumeChanged(value);
    }
    public PlaybackState State => _state;

    public event EventHandler<PlaybackState>? StateChanged;

    private void OnPitchChanged(float value)
    {
        if (_pitch == value) return;

        _pitch = value;
        currentSound?.Pitch = value;
    }

    private void OnVolumeChanged(float value)
    {
        if (_volume == value) return;

        _volume = value;
        currentDevice?.Gain = value;
    }

    private void OnSoundStateChanged(object? _, PlaybackState state)
    {
        _state = state;
        StateChanged?.Invoke(this, state);
    }

    public void Pause() => currentSound?.Pause();
    public void Play() => currentSound?.Play();
    public void Rewind() => currentSound?.Rewind();
    public void Stop() => currentSound?.Stop();

    internal void SetPlaybackPath(string path) => PlaybackPath = path;

    internal void SetDevice(AudioDevice newDevice)
    {
        currentDevice = newDevice;

        currentDevice.Gain = _volume;
    }

    /// <summary>
    /// Used for changing sound without state syncing.
    /// </summary>
    internal void SetSound(AudioSound newSound)
    {
        currentSound = newSound;

        currentSound.Pitch = _pitch;
        currentSound.StateChanged += OnSoundStateChanged;
    }

    /// <summary>
    /// Used for changing sound with state syncing.
    /// </summary>
    internal void SwitchSound(AudioSound newSound)
    {
        if (currentSound is null) return;
        var timePos = currentSound.GetTimePositionSeconds();

        SetSound(newSound);
        currentSound.SetTimePositionSeconds(timePos);

        switch (_state)
        {
            case PlaybackState.Playing:
                currentSound.Play();
                break;
            case PlaybackState.Paused:
                currentSound.Pause();
                break;
            case PlaybackState.Stopped:
                currentSound.Stop();
                break;
        }
    }

    public void Update() => currentDevice?.Update();
}
