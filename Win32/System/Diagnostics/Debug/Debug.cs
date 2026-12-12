using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    public partial class FormatMessage
    {
        public class Native : FormatMessage
        {
            private const uint FromSystem = 0x1000;
            private const uint IgnoreInserts = 0x0200;

            [DllImport("kernel32.dll", EntryPoint = "FormatMessageW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(uint flags, IntPtr source, uint messageId, uint languageId,
                StringBuilder buffer, uint capacity, IntPtr arguments);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), (long, string)> __Body__ => args =>
            {
                var (messageId, languageId, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(FromSystem | IgnoreInserts, IntPtr.Zero, ToDword(messageId), ToDword(languageId),
                    buffer, (uint)buffer.Capacity, IntPtr.Zero);
                return (length, length == 0 ? "" : buffer.ToString());
            };
        }
    }

    public partial class OutputDebugString
    {
        public class Native : OutputDebugString
        {
            [DllImport("kernel32.dll", EntryPoint = "OutputDebugStringW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern void Call(string message);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<string, QVoid> __Body__ => message =>
            {
                Call(message);
                return QVoid.Instance;
            };
        }
    }
}
