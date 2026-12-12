using System;
using System.Runtime.InteropServices;
using Microsoft.Quantum.Simulation.Core;

namespace QSharp.Win32
{
    public partial class GetSystemTimeAsFileTime
    {
        public class Native : GetSystemTimeAsFileTime
        {
            [DllImport("kernel32.dll", EntryPoint = "GetSystemTimeAsFileTime", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern void Call(out long time);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, long> __Body__ => args =>
            {
                long time;
                Call(out time);
                return time;
            };
        }
    }

    public partial class GetTickCount64
    {
        public class Native : GetTickCount64
        {
            [DllImport("kernel32.dll", EntryPoint = "GetTickCount64", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern ulong Call();
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, long> __Body__ => args =>
            {
                return unchecked((long)Call());
            };
        }
    }
}
