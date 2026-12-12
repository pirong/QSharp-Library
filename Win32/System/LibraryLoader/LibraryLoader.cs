using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    public partial class GetModuleFileName
    {
        public class Native : GetModuleFileName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleFileNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(IntPtr module, StringBuilder buffer, uint capacity);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long), (long, string)> __Body__ => args =>
            {
                var (module, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(ToPointer(module), buffer, (uint)buffer.Capacity);
                return ((long)length, length != 0 ? buffer.ToString() : "");
            };
        }
    }
}
