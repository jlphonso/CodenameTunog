using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace CodenameTunog.UI.Services;

public interface IFileProviderService
{
    Task<IStorageFile?> OpenFileAsync(IReadOnlyList<FilePickerFileType>? fileFilter);
    Task<IStorageFolder?> OpenFolderAsync();
}

public class FileProviderService(TopLevel target) : IFileProviderService
{
    public async Task<IStorageFile?> OpenFileAsync(IReadOnlyList<FilePickerFileType>? fileFilter)
    {
        var files = await target.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open File",
            AllowMultiple = false,
            FileTypeFilter = fileFilter,
        });

        return files.Count >= 1 ? files[0] : null;
    }

    public async Task<IStorageFolder?> OpenFolderAsync()
    {
        var folders = await target.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Open Folder",
            AllowMultiple = false,
        });

        return folders.Count >= 1 ? folders[0] : null;
    }
}