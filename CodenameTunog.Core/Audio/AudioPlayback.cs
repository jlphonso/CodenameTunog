using CodenameTunog.Core.Native.Audio;

namespace CodenameTunog.Core.Audio;

public sealed class AudioPlayback(AudioDevice currentDevice, AudioSound currentSound)
{
    float _volume = currentDevice.Gain;
    PlaybackState _state = currentSound.State;

    public float TimePositionSeconds
    {
        get => currentSound.GetTimePositionSeconds();
        set => currentSound.SetTimePositionSeconds(value);
    }
    public float Volume
    {
        get => _volume;
        set => OnVolumeChanged(value);
    }
    public PlaybackState State => _state;

    public event EventHandler<PlaybackState>? StateChanged;

    public void OnVolumeChanged(float value)
    {
        if (_volume == value) return;

        _volume = value;
        currentDevice.Gain = value;
    }

    public void Pause() => currentSound.Pause();
    public void Play() => currentSound.Play();
    public void Rewind() => currentSound.Rewind();
    public void Stop() => currentSound.Stop();

    public void Change(AudioDevice newDevice, AudioSound newSound)
    {
        float currentTimePos = currentSound.GetTimePositionSeconds();

        currentSound = newSound;
        currentDevice = newDevice;

        newDevice.Gain = _volume;

        newSound.SetTimePositionSeconds(currentTimePos);

        switch (_state)
        {
            case PlaybackState.Playing:
                newSound.Play();
                break;
            case PlaybackState.Paused:
                newSound.Pause();
                break;
            case PlaybackState.Stopped:
                newSound.Stop();
                break;
        }
    }

    public void Change(AudioDevice newDevice)
    {
        Change(newDevice, currentSound);
    }

    public void Update()
    {
        currentSound.Update();

        if (_state != currentSound.State)
        {
            _state = currentSound.State;
            StateChanged?.Invoke(this, _state);
        }

        _volume = (_volume != currentDevice.Gain) ? currentDevice.Gain : _volume;
    }
}
