using System;
using System.Runtime.InteropServices;
using Microsoft.Quantum.Simulation.Core;

namespace QSharp.Win32
{
    public partial class QueryPerformanceCounter
    {
        public class Native : QueryPerformanceCounter
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryPerformanceCounter", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(out long value);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, (bool, long)> __Body__ => args =>
            {
                long value;
                bool ok = Call(out value);
                return (ok, value);
            };
        }
    }

    public partial class QueryPerformanceFrequency
    {
        public class Native : QueryPerformanceFrequency
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryPerformanceFrequency", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(out long value);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, (bool, long)> __Body__ => args =>
            {
                long value;
                bool ok = Call(out value);
                return (ok, value);
            };
        }
    }
}
