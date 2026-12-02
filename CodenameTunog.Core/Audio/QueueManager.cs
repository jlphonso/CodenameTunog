using CodenameTunog.Core.Index;

namespace CodenameTunog.Core.Audio;

public interface IQueueManager
{
    int Position { get; }
    int Count { get; }

    event Action? QueueUpdated;

    AudioMetadata? GetFromCurrentPosition();
    AudioMetadata? GotoPosition(int position);
    AudioMetadata? IncrementSong();
    AudioMetadata? DecrementSong();
    bool IsAtStart();
    bool IsAtEnd();
    bool Enqueue(AudioMetadata song);
    void RemoveAt(int index);
}

public sealed class QueueManager : IQueueManager
{
    static readonly QueueManager INSTANCE = new();
    public static QueueManager Get() => INSTANCE;
    private QueueManager() { }

    readonly List<AudioMetadata> _songList = [];
    readonly Lock _lock = new();
    int _position;

    public int Position { get { lock (_lock) return _position + 1; } }
    public int Count { get { lock (_lock) return _songList.Count; } }

    public event Action? QueueUpdated;

    public AudioMetadata? GetFromCurrentPosition()
    {
        AudioMetadata? meta;
        lock (_lock)
        {
            meta = _songList.Count == 0 ? null : _songList[_position];
        };

        QueueUpdated?.Invoke();
        return meta;
    }

    /// <summary>
    /// Gets a specified song from queue with position
    /// </summary>
    /// <param name="position">Non-zero-index based position</param>
    /// <returns></returns>
    public AudioMetadata? GotoPosition(int position)
    {
        if (position < 1 || position > _songList.Count) return null;

        AudioMetadata? meta;
        lock (_lock)
        {
            _position = position - 1;
            meta = _songList[_position];
        };

        QueueUpdated?.Invoke();
        return meta;
    }

    public AudioMetadata? IncrementSong()
    {
        AudioMetadata meta;
        lock (_lock)
        {
            if (_position + 1 >= _songList.Count) return null;
            meta = _songList[++_position];
        }

        QueueUpdated?.Invoke();
        return meta;
    }

    public AudioMetadata? DecrementSong()
    {
        AudioMetadata meta;
        lock (_lock)
        {
            if (_position <= 0) return null;
            meta = _songList[--_position];
        }

        QueueUpdated?.Invoke();
        return meta;
    }

    public bool IsAtStart()
    {
        lock (_lock)
            return _position == 0;
    }

    public bool IsAtEnd()
    {
        lock (_lock)
            return _position >= _songList.Count - 1;
    }

    public bool Enqueue(AudioMetadata meta)
    {
        var isUnique = false;

        lock (_lock)
        {
            if (!_songList.Contains(meta)) 
            {
                _songList.Add(meta);
                isUnique = true;
            };
        }

        if (isUnique)
            QueueUpdated?.Invoke();

        return isUnique;
    }

    public void RemoveAt(int index)
    {
        lock (_lock)
        {
            if (index < 0 || index >= _songList.Count) return;

            _songList.RemoveAt(index);

            if (index < _position) _position--;
            if (_position >= _songList.Count) _position = Math.Max(0, _songList.Count - 1);
        }
    }
}
