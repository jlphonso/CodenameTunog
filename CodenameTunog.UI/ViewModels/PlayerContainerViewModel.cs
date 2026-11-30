using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CodenameTunog.UI.ViewModels;

public partial class PlayerContainerViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial bool MusicLoaded { get; set; }

    [ObservableProperty]
    public partial Bitmap? MusicCover { get; set; } = null;

    [ObservableProperty]
    public partial string? MusicTitle { get; set; } = null;

    [ObservableProperty]
    public partial string? MusicArtist { get; set; } = null;

    [ObservableProperty]
    public partial int? MusicYearCreation { get; set; } = null;

    [ObservableProperty]
    public partial int? MusicTotalDuration { get; set; } = null;

    // States
    [ObservableProperty]
    public partial bool StateIsPlaying { get; set; }

    [ObservableProperty]
    public partial int StateCurrentDuration { get; set; } = 0;

    [ObservableProperty]
    public partial float StateCurrentVolume { get; set; } = 0.5f;

    [ObservableProperty]
    public partial float StateUnmutedVolume { get; set; }

    [RelayCommand]
    public void TogglePlayback()
    {
        StateIsPlaying = !StateIsPlaying;
    }

    [RelayCommand]
    public void ToggleMuteVolume()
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
    public void GotoPreviousTrack()
    {
        
    }

    [RelayCommand]
    public void GotoNextTrack()
    {
        
    }
}
