using System;
using System.Runtime.InteropServices;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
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
}
