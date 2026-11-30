using System.Runtime.InteropServices;

namespace CodenameTunog.Core.Native;

internal static unsafe class NativeAlloc
{
    public static T* AllocZeroed<T>() where T: unmanaged
    {
        return (T*)NativeMemory.AllocZeroed((nuint)sizeof(T));
    }

    public static void Free<T>(ref T* ptr) where T : unmanaged
    {
        if (ptr == null) return;
        NativeMemory.Free(ptr);
        ptr = null;
    }
}
