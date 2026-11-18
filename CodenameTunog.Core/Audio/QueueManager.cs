using CodenameTunog.Core.Index;

namespace CodenameTunog.Core.Audio;

// SINGLETON
public sealed class QueueManager
{
    static readonly QueueManager INSTANCE = new();
    public static QueueManager Get() => INSTANCE;

    public int Position = 0;

    readonly List<SongMetadata> SongList = [];

    public SongMetadata GetCurrentSong() => SongList[Position];

    public SongMetadata? IncrementSong()
    {
        if ((Position + 1) > SongList.Count) return null;

        return SongList[++Position];
    }

    public SongMetadata? DecrementSong()
    {
        if ((Position - 1) < 0) return null;

        return SongList[--Position];
    }

    public bool IsAtStart() => Position == 0;

    public bool IsAtEnd() => Position >= (SongList.Count - 1);

    public void InsertSong(in SongMetadata song) => SongList.Insert(Position++, song);

    public void RemoveSong(in SongMetadata song) => SongList.Remove(song);
}
