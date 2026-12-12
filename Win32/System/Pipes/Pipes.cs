using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    [VerifyNativeExport]
    public partial class CallNamedPipe
    {
        public class Native : CallNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "CallNamedPipeW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string name, IntPtr inputBuffer, uint inputSize, IntPtr outputBuffer, uint outputSize,
                IntPtr bytesRead, uint timeout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (name, inputBuffer, inputSize, outputBuffer, outputSize, bytesRead, timeout) = args;
                return Call(name, ToPointer(inputBuffer), ToDword(inputSize), ToPointer(outputBuffer),
                    ToDword(outputSize), ToPointer(bytesRead), ToTimeout(timeout));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CallNamedPipeA
    {
        public class Native : CallNamedPipeA
        {
            [DllImport("kernel32.dll", EntryPoint = "CallNamedPipeA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern bool Call(string name, IntPtr inputBuffer, uint inputSize, IntPtr outputBuffer, uint outputSize,
                IntPtr bytesRead, uint timeout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (name, inputBuffer, inputSize, outputBuffer, outputSize, bytesRead, timeout) = args;
                return Call(name, ToPointer(inputBuffer), ToDword(inputSize), ToPointer(outputBuffer),
                    ToDword(outputSize), ToPointer(bytesRead), ToTimeout(timeout));
            };
        }
    }

    public partial class ConnectNamedPipe
    {
        public class Native : ConnectNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "ConnectNamedPipe", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, IntPtr overlapped);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (handle, overlapped) = args;
                return Call(ToPointer(handle), ToPointer(overlapped));
            };
        }
    }

    public partial class CreateNamedPipe
    {
        public class Native : CreateNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateNamedPipeW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string name, uint openMode, uint pipeMode, uint maxInstances,
                uint outBufferSize, uint inBufferSize, uint defaultTimeout, IntPtr attributes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (name, openMode, pipeMode, maxInstances, outBufferSize, inBufferSize, defaultTimeout, attributes) = args;
                return Call(name, ToDword(openMode), ToDword(pipeMode), ToDword(maxInstances),
                    ToDword(outBufferSize), ToDword(inBufferSize), ToDword(defaultTimeout), ToPointer(attributes)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateNamedPipeA
    {
        public class Native : CreateNamedPipeA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateNamedPipeA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(string name, uint openMode, uint pipeMode, uint maxInstances, uint outBufferSize, uint inBufferSize,
                uint defaultTimeout, IntPtr attributes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (name, openMode, pipeMode, maxInstances, outBufferSize, inBufferSize, defaultTimeout, attributes) = args;
                return Call(name, ToDword(openMode), ToDword(pipeMode), ToDword(maxInstances),
                    ToDword(outBufferSize), ToDword(inBufferSize), ToDword(defaultTimeout),
                    ToPointer(attributes)).ToInt64();
            };
        }
    }

    public partial class CreatePipe
    {
        public class Native : CreatePipe
        {
            [DllImport("kernel32.dll", EntryPoint = "CreatePipe", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(out IntPtr readHandle, out IntPtr writeHandle, IntPtr attributes, uint size);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), (bool, long, long)> __Body__ => args =>
            {
                var (attributes, size) = args;
                bool ok = Call(out var read, out var write, ToPointer(attributes), ToDword(size));
                return ok ? (true, read.ToInt64(), write.ToInt64()) : (false, 0L, 0L);
            };
        }
    }

    public partial class DisconnectNamedPipe
    {
        public class Native : DisconnectNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "DisconnectNamedPipe", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => handle => Call(ToPointer(handle));
        }
    }

    public partial class GetNamedPipeClientComputerName
    {
        public class Native : GetNamedPipeClientComputerName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeClientComputerNameW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, StringBuilder name, uint nameSize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), (bool, string)> __Body__ => args =>
            {
                var (handle, capacity) = args;
                var name = CreateBuffer(capacity);
                bool ok = Call(ToPointer(handle), name, (uint)name.Capacity * sizeof(char));
                return (ok, ok ? name.ToString() : "");
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNamedPipeClientComputerNameA
    {
        public class Native : GetNamedPipeClientComputerNameA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeClientComputerNameA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pipe, IntPtr computerName, uint capacity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (pipe, computerName, capacity) = args;
                return Call(ToPointer(pipe), ToPointer(computerName), ToDword(capacity));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNamedPipeClientProcessId
    {
        public class Native : GetNamedPipeClientProcessId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeClientProcessId", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pipe, out uint processId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => pipe =>
            {
                bool success = Call(ToPointer(pipe), out uint processId);
                return (success, processId);
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNamedPipeClientSessionId
    {
        public class Native : GetNamedPipeClientSessionId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeClientSessionId", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pipe, out uint sessionId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => pipe =>
            {
                bool success = Call(ToPointer(pipe), out uint sessionId);
                return (success, sessionId);
            };
        }
    }

    public partial class GetNamedPipeHandleState
    {
        public class Native : GetNamedPipeHandleState
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeHandleStateW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out uint mode, out uint currentInstances,
                [Out] uint[] maxCollectionCount, [Out] uint[] collectDataTimeout,
                StringBuilder userName, uint userNameCapacity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, long), (bool, NamedPipeHandleState)> __Body__ => args =>
            {
                var (handle, includeRemoteCollection, userNameCapacity) = args;
                var maxCollectionCount = includeRemoteCollection ? new uint[1] : null;
                var collectDataTimeout = includeRemoteCollection ? new uint[1] : null;
                var userName = userNameCapacity == 0 ? null : CreateBuffer(userNameCapacity);
                bool ok = Call(ToPointer(handle), out var mode, out var instances, maxCollectionCount,
                    collectDataTimeout, userName, (uint)(userName?.Capacity ?? 0));
                return (ok, new NamedPipeHandleState((mode, instances, maxCollectionCount?[0] ?? 0,
                    collectDataTimeout?[0] ?? 0, ok ? userName?.ToString() ?? "" : "")));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNamedPipeHandleStateA
    {
        public class Native : GetNamedPipeHandleStateA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeHandleStateA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pipe, IntPtr mode, IntPtr currentInstances, IntPtr maxCollectionCount,
                IntPtr collectDataTimeout, IntPtr userName, uint capacity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (pipe, mode, currentInstances, maxCollectionCount, collectDataTimeout, userName, capacity) = args;
                return Call(ToPointer(pipe), ToPointer(mode), ToPointer(currentInstances),
                    ToPointer(maxCollectionCount), ToPointer(collectDataTimeout),
                    ToPointer(userName), ToDword(capacity));
            };
        }
    }

    public partial class GetNamedPipeInfo
    {
        public class Native : GetNamedPipeInfo
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeInfo", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out uint flags, out uint outBufferSize,
                out uint inBufferSize, out uint maximumInstances);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, NamedPipeInformation)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), out var flags, out var outBufferSize,
                    out var inBufferSize, out var maximumInstances);
                return (ok, new NamedPipeInformation((flags, outBufferSize, inBufferSize, maximumInstances)));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNamedPipeServerProcessId
    {
        public class Native : GetNamedPipeServerProcessId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeServerProcessId", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pipe, out uint processId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => pipe =>
            {
                bool success = Call(ToPointer(pipe), out uint processId);
                return (success, processId);
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNamedPipeServerSessionId
    {
        public class Native : GetNamedPipeServerSessionId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNamedPipeServerSessionId", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pipe, out uint sessionId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => pipe =>
            {
                bool success = Call(ToPointer(pipe), out uint sessionId);
                return (success, sessionId);
            };
        }
    }

    public partial class ImpersonateNamedPipeClient
    {
        public class Native : ImpersonateNamedPipeClient
        {
            [DllImport("advapi32.dll", EntryPoint = "ImpersonateNamedPipeClient", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => handle => Call(ToPointer(handle));
        }
    }

    public partial class PeekNamedPipe
    {
        public class Native : PeekNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "PeekNamedPipe", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, [Out] byte[] buffer, uint count, out uint bytesRead,
                out uint available, out uint bytesLeftThisMessage);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), (bool, IQArray<long>, long, long)> __Body__ => args =>
            {
                var (handle, capacity) = args;
                var buffer = new byte[checked((int)capacity)];
                bool ok = Call(ToPointer(handle), buffer, (uint)buffer.Length, out var bytesRead,
                    out var available, out var bytesLeftThisMessage);
                return (ok, new QArray<long>(buffer.Take((int)bytesRead).Select(value => (long)value)),
                    available, bytesLeftThisMessage);
            };
        }
    }

    public partial class SetNamedPipeHandleState
    {
        public class Native : SetNamedPipeHandleState
        {
            [DllImport("kernel32.dll", EntryPoint = "SetNamedPipeHandleState", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, uint[] mode, uint[] maxCollectionCount, uint[] collectDataTimeout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (handle, mode, maxCollectionCount, collectDataTimeout) = args;
                return Call(ToPointer(handle), OptionalDword(mode), OptionalDword(maxCollectionCount),
                    OptionalDword(collectDataTimeout));
            };

            private static uint[] OptionalDword(long value) => value == -1 ? null : new[] { ToDword(value) };
        }
    }

    public partial class TransactNamedPipe
    {
        public class Native : TransactNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "TransactNamedPipe", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, byte[] input, uint inputSize, [Out] byte[] output,
                uint outputSize, out uint bytesRead, IntPtr overlapped);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, IQArray<long>, long), (bool, IQArray<long>)> __Body__ => args =>
            {
                var (handle, bytes, count) = args;
                var input = bytes.Select(value => checked((byte)value)).ToArray();
                var output = new byte[checked((int)count)];
                bool ok = Call(ToPointer(handle), input, (uint)input.Length, output, (uint)output.Length,
                    out var bytesRead, IntPtr.Zero);
                return (ok, new QArray<long>(output.Take((int)bytesRead).Select(value => (long)value)));
            };
        }
    }

    public partial class WaitNamedPipe
    {
        public class Native : WaitNamedPipe
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitNamedPipeW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string name, uint timeout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long), bool> __Body__ => args =>
            {
                var (name, timeout) = args;
                return Call(name, ToTimeout(timeout));
            };
        }
    }

    [VerifyNativeExport]
    public partial class WaitNamedPipeA
    {
        public class Native : WaitNamedPipeA
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitNamedPipeA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern bool Call(string name, uint timeout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long), bool> __Body__ => args =>
            {
                var (name, timeout) = args;
                return Call(name, ToTimeout(timeout));
            };
        }
    }
}
