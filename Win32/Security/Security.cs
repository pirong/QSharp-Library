using System;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Quantum.Simulation.Core;

namespace QSharp.Win32
{
    public partial class RevertToSelf
    {
        public class Native : RevertToSelf
        {
            [DllImport("advapi32.dll", EntryPoint = "RevertToSelf", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, bool> __Body__ => _ => Call();
        }
    }
}
