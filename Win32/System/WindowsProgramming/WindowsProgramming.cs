using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    public partial class GetComputerName
    {
        public class Native : GetComputerName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetComputerNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(StringBuilder buffer, ref uint size);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, (bool, long, string)> __Body__ => capacity =>
            {
                var buffer = CreateBuffer(capacity);
                uint size = (uint)buffer.Capacity;
                bool success = Call(buffer, ref size);
                return (success, (long)size, success ? buffer.ToString() : "");
            };
        }
    }
}
