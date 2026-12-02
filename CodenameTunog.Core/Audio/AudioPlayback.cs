using CodenameTunog.Core.Native.Audio;

namespace CodenameTunog.Core.Audio;

public sealed class AudioPlayback
{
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

    internal void SetAttachables(AudioDevice newDevice, AudioSound newSound)
    {
        currentSound = newSound;
        currentDevice = newDevice;

        currentDevice.Gain = _volume;
        currentSound.Pitch = _pitch;
        currentSound.StateChanged += OnSoundStateChanged;
    }

    internal void SetAttachables(AudioDevice newDevice)
    {
        SetAttachables(newDevice, currentSound!);
    }

    public void Update() => currentDevice?.Update();
}
