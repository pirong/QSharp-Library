using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    public partial class ExpandEnvironmentStrings
    {
        public class Native : ExpandEnvironmentStrings
        {
            [DllImport("kernel32.dll", EntryPoint = "ExpandEnvironmentStringsW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(string source, StringBuilder buffer, uint capacity);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, long), (long, string)> __Body__ => args =>
            {
                var (source, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(source, buffer, (uint)buffer.Capacity);
                return ((long)length, length > 0 && length <= buffer.Capacity ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetCommandLine
    {
        public class Native : GetCommandLine
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCommandLineW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call();
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, string> __Body__ => args =>
            {
                return Marshal.PtrToStringUni(Call()) ?? "";
            };
        }
    }

    public partial class GetCurrentDirectory
    {
        public class Native : GetCurrentDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentDirectoryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(uint capacity, StringBuilder buffer);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, (long, string)> __Body__ => capacity =>
            {
                var buffer = CreateBuffer(capacity);
                uint length = Call((uint)buffer.Capacity, buffer);
                return ((long)length, length > 0 && length < buffer.Capacity ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetEnvironmentVariable
    {
        public class Native : GetEnvironmentVariable
        {
            [DllImport("kernel32.dll", EntryPoint = "GetEnvironmentVariableW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(string name, StringBuilder buffer, uint capacity);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, long), (long, string)> __Body__ => args =>
            {
                var (name, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(name, buffer, (uint)buffer.Capacity);
                return ((long)length, length > 0 && length < buffer.Capacity ? buffer.ToString() : "");
            };
        }
    }

    public partial class SetCurrentDirectory
    {
        public class Native : SetCurrentDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "SetCurrentDirectoryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<string, bool> __Body__ => path =>
            {
                return Call(path);
            };
        }
    }

    public partial class SetEnvironmentVariable
    {
        public class Native : SetEnvironmentVariable
        {
            [DllImport("kernel32.dll", EntryPoint = "SetEnvironmentVariableW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string name, string value);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, string, bool), bool> __Body__ => args =>
            {
                var (name, value, delete) = args;
                return Call(name, delete ? null : value);
            };
        }
    }
}
