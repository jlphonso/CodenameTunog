using CodenameTunog.Core.Index;

namespace CodenameTunog.Core.Audio;

public interface IQueueManager
{
    int Position { get; }
    int Count { get; }

    event Action<int>? PositionChanged;

    SongMetadata? GetCurrentSong();
    SongMetadata? IncrementSong();
    SongMetadata? DecrementSong();
    bool IsAtStart();
    bool IsAtEnd();
    void InsertNext(SongMetadata song);
    SongMetadata PlayNext(SongMetadata song);
    void Enqueue(SongMetadata song);
    void RemoveAt(int index);
}

public sealed class QueueManager : IQueueManager
{
    static readonly QueueManager INSTANCE = new();
    public static QueueManager Get() => INSTANCE;
    private QueueManager() { }

    readonly List<SongMetadata> _songList = [];
    readonly Lock _lock = new();
    int _position;

    public int Position { get { lock (_lock) return _position; } }
    public int Count { get { lock (_lock) return _songList.Count; } }

    public event Action<int>? PositionChanged;

    public SongMetadata? GetCurrentSong()
    {
        lock (_lock)
            return _songList.Count == 0 ? null : _songList[_position];
    }

    public SongMetadata? IncrementSong()
    {
        SongMetadata song;
        int pos;

        lock (_lock)
        {
            if (_position + 1 >= _songList.Count) return null;
            pos = ++_position;
            song = _songList[pos];
        }
        PositionChanged?.Invoke(pos);
        return song;
    }

    public SongMetadata? DecrementSong()
    {
        SongMetadata song;
        int pos;
        lock (_lock)
        {
            if (_position <= 0) return null;
            pos = --_position;
            song = _songList[pos];
        }
        PositionChanged?.Invoke(pos);
        return song;
    }

    public bool IsAtStart() { lock (_lock) return _position == 0; }
    public bool IsAtEnd()   { lock (_lock) return _position >= _songList.Count - 1; }

    public void InsertNext(SongMetadata song)
    {
        lock (_lock)
        {
            if (_songList.Count == 0) _songList.Add(song);
            else _songList.Insert(_position + 1, song);
        }
    }

    public SongMetadata PlayNext(SongMetadata song)
    {
        int pos;
        lock (_lock)
        {
            if (_songList.Count == 0)
            {
                _songList.Add(song);
                _position = 0;
            }
            else
            {
                _songList.Insert(_position + 1, song);
                _position++;
            }
            pos = _position;
        }
        PositionChanged?.Invoke(pos);
        return song;
    }

    public void Enqueue(SongMetadata song)
    {
        lock (_lock) _songList.Add(song);
    }

    public void RemoveAt(int index)
    {
        bool changed;
        int pos;
        lock (_lock)
        {
            if (index < 0 || index >= _songList.Count) return;

            int old = _position;
            bool removedCurrent = index == _position;

            _songList.RemoveAt(index);

            if (index < _position) _position--;
            if (_position >= _songList.Count) _position = Math.Max(0, _songList.Count - 1);

            pos = _position;
            changed = removedCurrent || pos != old;
        }
        if (changed) PositionChanged?.Invoke(pos);
    }
}
