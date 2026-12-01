using System.Collections.Concurrent;
using ATL;

namespace CodenameTunog.Core.Index;

public readonly record struct SongMetadata(
    string Path,
    string Title,
    string Artist,
    int Duration,
    int? RecordingYear,
    byte[]? CoverPicture
)
{
    public bool Equals(SongMetadata other) => Path == other.Path;
    public override int GetHashCode() => Path.GetHashCode();
}

public interface IMetadataManager
{
    public SongMetadata GetMetadata(string path);
}

// SINGLETON
public sealed class MetadataManager : IMetadataManager
{
    static readonly MetadataManager INSTANCE = new();
    public static MetadataManager Get() => INSTANCE;

    readonly ConcurrentDictionary<string, SongMetadata> metadataCache = [];

    private MetadataManager()
    {
        Settings.DisplayValueSeparator = ',';
    }

    public SongMetadata GetMetadata(string path)
    {
        if (metadataCache.TryGetValue(path, out var cachedMetadata))
        {
            return cachedMetadata;
        }
        else
        {
            var metadata = ReadMetadata(path);
            metadataCache.TryAdd(path, metadata);

            return metadata;
        }
    }

    private SongMetadata ReadMetadata(string path)
    {
        var track = new Track(path);
        
        int? year = track.Date != null ? track.Date?.Year : track.Year;

        var pictures = track.EmbeddedPictures;
        var picContainer = pictures.FirstOrDefault();

        return new(path, track.Title, track.Artist, track.Duration, year, picContainer?.PictureData);
    }
}
