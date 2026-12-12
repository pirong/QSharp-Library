using System;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeFileTime
    {
        public uint Low;
        public uint High;

        public NativeFileTime(long value)
        {
            Low = unchecked((uint)value);
            High = unchecked((uint)(value >> 32));
        }

        public long ToInt64() => unchecked((long)(((ulong)High << 32) | Low));
    }

    internal static class BstrMarshalling
    {
        internal static uint ToCharacterCount(string value, long count)
        {
            if (count < 0 || count > value.Length) throw new ArgumentOutOfRangeException(nameof(count));
            return (uint)count;
        }
    }

    public partial class CloseHandle
    {
        public class Native : CloseHandle
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, bool> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    public partial class CompareObjectHandles
    {
        public class Native : CompareObjectHandles
        {
            [DllImport("kernelbase.dll", EntryPoint = "CompareObjectHandles", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr first, IntPtr second);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (first, second) = args;
                return Call(ToPointer(first), ToPointer(second));
            };
        }
    }

    public partial class DuplicateHandle
    {
        public class Native : DuplicateHandle
        {
            [DllImport("kernel32.dll", EntryPoint = "DuplicateHandle", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr sourceProcess, IntPtr sourceHandle, IntPtr targetProcess, out IntPtr targetHandle,
                uint desiredAccess, bool inheritHandle, uint options);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, bool, long), (bool, long)> __Body__ => args =>
            {
                var (sourceProcess, sourceHandle, targetProcess, desiredAccess, inheritHandle, options) = args;
                bool ok = Call(ToPointer(sourceProcess), ToPointer(sourceHandle), ToPointer(targetProcess),
                    out var targetHandle, ToDword(desiredAccess), inheritHandle, ToDword(options));
                return (ok, targetHandle.ToInt64());
            };
        }
    }

    public partial class FreeLibrary
    {
        public class Native : FreeLibrary
        {
            [DllImport("kernel32.dll", EntryPoint = "FreeLibrary", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => module => Call(ToPointer(module));
        }
    }

    public partial class GetHandleInformation
    {
        public class Native : GetHandleInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "GetHandleInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), out var flags);
                return (ok, flags);
            };
        }
    }

    public partial class GetLastError
    {
        public class Native : GetLastError
        {
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, long> __Body__ => args =>
            {
                return unchecked((uint)Marshal.GetLastPInvokeError());
            };
        }
    }

    public partial class GlobalFree
    {
        public class Native : GlobalFree
        {
            [DllImport("kernel32.dll", EntryPoint = "GlobalFree", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr memory);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => memory => Call(ToPointer(memory)).ToInt64();
        }
    }

    public partial class LocalFree
    {
        [DllImport("kernel32.dll", EntryPoint = "LocalFree", ExactSpelling = true, SetLastError = true)]
        internal static extern IntPtr FreeNative(IntPtr memory);

        public class Native : LocalFree
        {
            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => memory => FreeNative(ToPointer(memory)).ToInt64();
        }
    }

    public partial class RtlNtStatusToDosError
    {
        public class Native : RtlNtStatusToDosError
        {
            [DllImport("ntdll.dll", EntryPoint = "RtlNtStatusToDosError", ExactSpelling = true)]
            private static extern uint Call(int status);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => status =>
            {
                int nativeStatus = status < 0 ? ToInt32(status) : unchecked((int)ToDword(status));
                return Call(nativeStatus);
            };
        }
    }

    public partial class SetHandleInformation
    {
        public class Native : SetHandleInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "SetHandleInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, uint mask, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (handle, mask, flags) = args;
                return Call(ToPointer(handle), ToDword(mask), ToDword(flags));
            };
        }
    }

    public partial class SetLastError
    {
        public class Native : SetLastError
        {
            [DllImport("kernel32.dll", EntryPoint = "SetLastError", ExactSpelling = true, SetLastError = true)]
            private static extern void Call(uint error);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => error =>
            {
                Call(ToDword(error));
                return QVoid.Instance;
            };
        }
    }

    public partial class SetLastErrorEx
    {
        public class Native : SetLastErrorEx
        {
            [DllImport("user32.dll", EntryPoint = "SetLastErrorEx", ExactSpelling = true, SetLastError = true)]
            private static extern void Call(uint error, uint errorType);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (error, errorType) = args;
                Call(ToDword(error), ToDword(errorType));
                return QVoid.Instance;
            };
        }
    }

    public partial class SysAddRefString
    {
        public class Native : SysAddRefString
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysAddRefString", ExactSpelling = true)]
            private static extern int Call(IntPtr bstr);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => bstr => Call(ToPointer(bstr));
        }
    }

    public partial class SysAllocString
    {
        public class Native : SysAllocString
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysAllocString", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern IntPtr Call(string value);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => value => Call(value).ToInt64();
        }
    }

    public partial class SysAllocStringByteLen
    {
        public class Native : SysAllocStringByteLen
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysAllocStringByteLen", ExactSpelling = true)]
            private static extern IntPtr Call(byte[] bytes, uint count);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<IQArray<long>, long> __Body__ => bytes =>
            {
                var data = bytes.Select(value => checked((byte)value)).ToArray();
                return Call(data, (uint)data.Length).ToInt64();
            };
        }
    }

    public partial class SysAllocStringLen
    {
        public class Native : SysAllocStringLen
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysAllocStringLen", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern IntPtr Call(string value, uint count);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long), long> __Body__ => args =>
            {
                var (value, count) = args;
                return Call(value, BstrMarshalling.ToCharacterCount(value, count)).ToInt64();
            };
        }
    }

    public partial class SysFreeString
    {
        public class Native : SysFreeString
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysFreeString", ExactSpelling = true)]
            private static extern void Call(IntPtr bstr);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => bstr =>
            {
                Call(ToPointer(bstr));
                return QVoid.Instance;
            };
        }
    }

    public partial class SysReAllocString
    {
        public class Native : SysReAllocString
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysReAllocString", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int Call(ref IntPtr bstr, string value);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string), (bool, long)> __Body__ => args =>
            {
                var (bstr, value) = args;
                var pointer = ToPointer(bstr);
                bool ok = Call(ref pointer, value) != 0;
                return (ok, pointer.ToInt64());
            };
        }
    }

    public partial class SysReAllocStringLen
    {
        public class Native : SysReAllocStringLen
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysReAllocStringLen", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int Call(ref IntPtr bstr, string value, uint count);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, long), (bool, long)> __Body__ => args =>
            {
                var (bstr, value, count) = args;
                var pointer = ToPointer(bstr);
                bool ok = Call(ref pointer, value, BstrMarshalling.ToCharacterCount(value, count)) != 0;
                return (ok, pointer.ToInt64());
            };
        }
    }

    public partial class SysReleaseString
    {
        public class Native : SysReleaseString
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysReleaseString", ExactSpelling = true)]
            private static extern void Call(IntPtr bstr);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => bstr =>
            {
                Call(ToPointer(bstr));
                return QVoid.Instance;
            };
        }
    }

    public partial class SysStringByteLen
    {
        public class Native : SysStringByteLen
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysStringByteLen", ExactSpelling = true)]
            private static extern uint Call(IntPtr bstr);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => bstr => Call(ToPointer(bstr));
        }
    }

    public partial class SysStringLen
    {
        public class Native : SysStringLen
        {
            [DllImport("oleaut32.dll", EntryPoint = "SysStringLen", ExactSpelling = true)]
            private static extern uint Call(IntPtr bstr);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => bstr => Call(ToPointer(bstr));
        }
    }
}
