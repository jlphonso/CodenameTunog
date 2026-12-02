using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using ATL;

namespace CodenameTunog.Core.Index;

public readonly record struct AudioMetadata(
    string Path,
    string Title,
    string Artist,
    int Duration,
    int? RecordingYear,
    byte[]? CoverPicture
)
{
    public bool Equals(AudioMetadata other) => Path == other.Path;
    public override int GetHashCode() => Path.GetHashCode();
}

public interface IMetadataManager
{
    public bool TryGetMetadata(string path, [NotNullWhen(true)] out AudioMetadata? metadata);
}

// SINGLETON
public sealed class MetadataManager : IMetadataManager
{
    static readonly MetadataManager INSTANCE = new();
    public static MetadataManager Get() => INSTANCE;

    readonly ConcurrentDictionary<string, AudioMetadata> metadataCache = [];

    public bool TryGetMetadata(string path, [NotNullWhen(true)] out AudioMetadata? metadata)
    {
        if (metadataCache.TryGetValue(path, out var cachedMetadata))
        {
            metadata = cachedMetadata;
            return true;
        }

        var track = new Track(path);
        if (!IsValidAudioFile(track))
        {
            metadata = null;
            return false;
        }

        metadata = ReadMetadata(track);
        metadataCache.TryAdd(path, metadata.Value);
        return true;
    }

    private bool IsValidAudioFile(Track track)
    {
        // if audio format is unrecognizable
        if (track.AudioFormat is null || track.AudioFormat == Format.UNKNOWN_FORMAT) return false;

        // if audio couldn't be parsed properly
        if (track.Duration <= 0 || track.Bitrate <= 0) return false;

        return true;
    }

    private AudioMetadata ReadMetadata(Track track)
    {
        var pictures = track.EmbeddedPictures;
        var picContainer = pictures.FirstOrDefault();

        var artist = string.IsNullOrEmpty(track.Artist) ? "Unknown Artist" : FormatizeArtist(track.Artist);
        var year = track.Year == 0 ? null : track.Year;

        return new(track.Path, track.Title, artist, track.Duration, year, picContainer?.PictureData);
    }

    private string FormatizeArtist(string artist)
    {
        return string.Join(", ", artist.Split(ATL.Settings.DisplayValueSeparator));
    }
}
