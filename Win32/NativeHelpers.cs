using System;
using System.Linq;
using System.Text;
using Microsoft.Quantum.Simulation.Core;

namespace QSharp.Win32
{
    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class VerifyNativeExportAttribute : Attribute
    {
    }

    internal static class NativeHelpers
    {
        internal static IntPtr ToPointer(long x) => new IntPtr(x);
        internal static UIntPtr ToUIntPointer(long value) => UIntPtr.Size == sizeof(uint)
            ? new UIntPtr(value < 0 ? unchecked((uint)ToInt32(value)) : ToDword(value))
            : new UIntPtr(unchecked((ulong)value));
        internal static uint ToDword(long x) => checked((uint)x);
        internal static uint ToTimeout(long value) => value == -1 ? uint.MaxValue : ToDword(value);
        internal static int ToInt32(long x) => checked((int)x);
        internal static string NullName(string x) => x.Length == 0 ? null : x;

        internal static IntPtr[] ToWaitHandles(IQArray<long> handles)
        {
            if (handles.Length < 1 || handles.Length > 64) throw new ArgumentOutOfRangeException(nameof(handles));
            return handles.Select(ToPointer).ToArray();
        }

        internal static StringBuilder CreateBuffer(long capacity)
        {
            if (capacity < 1 || capacity > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(capacity));
            return new StringBuilder((int)capacity);
        }
    }
}
