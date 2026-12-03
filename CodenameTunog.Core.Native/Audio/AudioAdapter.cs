using System.Runtime.InteropServices;
using Hexa.NET.MiniAudio;

namespace CodenameTunog.Core.Native.Audio;

public struct AudioDeviceDesc
{
    public uint Id;
    public uint SampleRate;
    public uint Channels;
}

public struct AudioDeviceInfo
{
    public uint Id;
    public string Name;
    public bool IsDefault;
}

public sealed unsafe class AudioAdapter : IDisposable
{
    MaContext* context;
    MaResourceManager* resourceManager;
    MaDeviceId[] playbackDeviceIds = null!;
    readonly List<AudioDeviceInfo> playbackDeviceInfos = [];

    public AudioAdapter()
    {
        context = NativeAlloc.AllocZeroed<MaContext>();

        try
        {
            MiniAudio.ContextInit(null, 0, null, context).CheckError();
        }
        catch
        {
            NativeAlloc.Free(ref context);
            throw;
        }

        RefreshDevices();
    }

    ~AudioAdapter() => Dispose(false);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (!disposing) return;

        if (resourceManager != null)
        {
            MiniAudio.ResourceManagerUninit(resourceManager);
            NativeAlloc.Free(ref resourceManager);
        }

        if (context != null)
        {
            MiniAudio.ContextUninit(context);
            NativeAlloc.Free(ref context);
        }
    }

    public void RefreshDevices()
    {
        MaDeviceInfo* playbackDevices;
        uint playbackDeviceCount;
        
        playbackDeviceInfos.Clear();
        MiniAudio.ContextGetDevices(context, &playbackDevices, &playbackDeviceCount, null, null).CheckError();

        playbackDeviceIds = new MaDeviceId[playbackDeviceCount];

        for (uint i = 0; i < playbackDeviceCount; i += 1)
        {
            var device = &playbackDevices[i];
            var name = Marshal.PtrToStringUTF8((nint)(&device->Name_0)) ?? string.Empty;

            playbackDeviceInfos.Add(new AudioDeviceInfo
            {
                Id = i + 1, // 0 is reserved for default device
                Name = name,
                IsDefault = device->IsDefault != 0,
            });
            playbackDeviceIds[i] = device->Id;
        }
    }

    public List<AudioDeviceInfo> GetDevices() => [..playbackDeviceInfos];

    public void Initialize()
    {
        var config = MiniAudio.ResourceManagerConfigInit();
        resourceManager = NativeAlloc.AllocZeroed<MaResourceManager>();

        try
        {
            MiniAudio.ResourceManagerInit(config, resourceManager).CheckError();
        }
        catch
        {
            NativeAlloc.Free(ref resourceManager);
            throw;
        }
    }

    public AudioDevice CreatePlaybackDevice(in AudioDeviceDesc desc)
    {
        var config = MiniAudio.EngineConfigInit();
        config.PResourceManager = resourceManager;
        config.Channels = desc.Channels;
        config.SampleRate = desc.SampleRate;

        if (desc.Id != 0)
        {
            var deviceId = playbackDeviceIds[(int)desc.Id - 1];
            config.PPlaybackDeviceID = &deviceId;
        }

        var engine = NativeAlloc.AllocZeroed<MaEngine>();

        try
        {
            MiniAudio.EngineInit(config, engine).CheckError();
        }
        catch
        {
            NativeAlloc.Free(ref engine);
            throw;
        }

        return new(engine, desc);
    }
}
