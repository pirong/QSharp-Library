using System;
using System.Runtime.InteropServices;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    [VerifyNativeExport]
    public partial class BindIoCompletionCallback
    {
        public class Native : BindIoCompletionCallback
        {
            [DllImport("kernel32.dll", EntryPoint = "BindIoCompletionCallback", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr file, IntPtr callback, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (file, callback, flags) = args;
                return Call(ToPointer(file), ToPointer(callback), ToDword(flags));
            };
        }
    }

    public partial class CancelIo
    {
        public class Native : CancelIo
        {
            [DllImport("kernel32.dll", EntryPoint = "CancelIo", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<long, bool> __Body__ => handle => Call(ToPointer(handle));
        }
    }

    public partial class CancelIoEx
    {
        public class Native : CancelIoEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CancelIoEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, IntPtr overlapped);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<long, bool> __Body__ => handle => Call(ToPointer(handle), IntPtr.Zero);
        }
    }

    public partial class CancelSynchronousIo
    {
        public class Native : CancelSynchronousIo
        {
            [DllImport("kernel32.dll", EntryPoint = "CancelSynchronousIo", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<long, bool> __Body__ => thread => Call(ToPointer(thread));
        }
    }

    [VerifyNativeExport]
    public partial class CreateIoCompletionPort
    {
        public class Native : CreateIoCompletionPort
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateIoCompletionPort", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr file, IntPtr existingPort, UIntPtr completionKey, uint concurrentThreads);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (file, existingPort, completionKey, concurrentThreads) = args;
                return Call(ToPointer(file), ToPointer(existingPort), ToUIntPointer(completionKey),
                    ToDword(concurrentThreads)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeviceIoControl
    {
        public class Native : DeviceIoControl
        {
            [DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr device, uint controlCode, IntPtr inputBuffer, uint inputSize, IntPtr outputBuffer,
                uint outputSize, IntPtr bytesReturned, IntPtr overlapped);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (device, controlCode, inputBuffer, inputSize, outputBuffer, outputSize, bytesReturned, overlapped) = args;
                return Call(ToPointer(device), ToDword(controlCode), ToPointer(inputBuffer),
                    ToDword(inputSize), ToPointer(outputBuffer), ToDword(outputSize),
                    ToPointer(bytesReturned), ToPointer(overlapped));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetOverlappedResult
    {
        public class Native : GetOverlappedResult
        {
            [DllImport("kernel32.dll", EntryPoint = "GetOverlappedResult", ExactSpelling = true, SetLastError = true)]
            internal static extern bool Call(IntPtr file, IntPtr overlapped, out uint bytesTransferred, bool wait);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, bool), (bool, long)> __Body__ => args =>
            {
                var (file, overlapped, wait) = args;
                bool success = Call(ToPointer(file), ToPointer(overlapped), out uint bytesTransferred, wait);
                return (success, bytesTransferred);
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetOverlappedResultEx
    {
        public class Native : GetOverlappedResultEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetOverlappedResultEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr file, IntPtr overlapped, out uint bytesTransferred, uint milliseconds, bool alertable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, bool), (bool, long)> __Body__ => args =>
            {
                var (file, overlapped, milliseconds, alertable) = args;
                bool success = Call(ToPointer(file), ToPointer(overlapped), out uint bytesTransferred,
                    ToTimeout(milliseconds), alertable);
                return (success, bytesTransferred);
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetQueuedCompletionStatus
    {
        public class Native : GetQueuedCompletionStatus
        {
            [DllImport("kernel32.dll", EntryPoint = "GetQueuedCompletionStatus", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr port, IntPtr bytesTransferred, IntPtr completionKey, IntPtr overlapped, uint milliseconds);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (port, bytesTransferred, completionKey, overlapped, milliseconds) = args;
                return Call(ToPointer(port), ToPointer(bytesTransferred), ToPointer(completionKey),
                    ToPointer(overlapped), ToTimeout(milliseconds));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetQueuedCompletionStatusEx
    {
        public class Native : GetQueuedCompletionStatusEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetQueuedCompletionStatusEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr port, IntPtr entries, uint entryCount, IntPtr entriesRemoved, uint milliseconds, bool alertable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, bool), bool> __Body__ => args =>
            {
                var (port, entries, entryCount, entriesRemoved, milliseconds, alertable) = args;
                return Call(ToPointer(port), ToPointer(entries), ToDword(entryCount),
                    ToPointer(entriesRemoved), ToTimeout(milliseconds), alertable);
            };
        }
    }

    [VerifyNativeExport]
    public partial class PostQueuedCompletionStatus
    {
        public class Native : PostQueuedCompletionStatus
        {
            [DllImport("kernel32.dll", EntryPoint = "PostQueuedCompletionStatus", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr port, uint bytesTransferred, UIntPtr completionKey, IntPtr overlapped);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (port, bytesTransferred, completionKey, overlapped) = args;
                return Call(ToPointer(port), ToDword(bytesTransferred), ToUIntPointer(completionKey),
                    ToPointer(overlapped));
            };
        }
    }
}
