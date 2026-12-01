using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CodenameTunog.Core.Audio;
using CodenameTunog.Core.Index;
using CodenameTunog.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace CodenameTunog.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IFileProviderService _fileProvider;
    private readonly IMetadataManager _metadataManager;
    private readonly IQueueManager _queueManager;

    [ObservableProperty]
    public partial ViewModelBase CurrentPage { get; set; }

    public Dictionary<string, ViewModelBase> Pages = new() {
        ["home"] = new HomeViewModel(),
        // ["settings"] = new SettingsViewModel(),
    };

    public MainViewModel(IFileProviderService fileProvider, IMetadataManager metadataManager, IQueueManager queueManager)
    {
        _fileProvider = fileProvider;
        _metadataManager = metadataManager;
        _queueManager = queueManager;

        CurrentPage = Pages["home"];
    }

    [RelayCommand]
    public async Task OpenFileClick()
    {
        var file = await _fileProvider.OpenFileAsync([
            new FilePickerFileType("Sound file")
            {
                Patterns = ["*.mp3","*.mpga","*.wav","*.wave","*.flac"]
            },
        ]);
        if (file is null) return;

        var player = App.Services.GetRequiredService<PlayerContainerViewModel>();

        var metadata = _metadataManager.GetMetadata(file.Path.LocalPath);
        _queueManager.PlayNext(metadata);
        player.LoadMusic(metadata);
    }
}
