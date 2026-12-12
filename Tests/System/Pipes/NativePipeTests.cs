using System;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Quantum.Simulation.Simulators;

namespace QSharp.Win32.Tests
{
    internal static partial class Program
    {
        private static Task TestAnsiPipeBuffers(QuantumSimulator simulator) =>
            WithNativeStorage(272, async buffer =>
            {
                await VerifyAnsiPipeBuffers.Run(simulator, @"\\.\pipe\" + UniqueName("ansi"), buffer.ToInt64());
                if (Marshal.ReadInt32(buffer) != 2 || Marshal.ReadInt32(buffer, 4) != 1)
                {
                    throw new InvalidOperationException("The ANSI pipe state should report message-read mode and one instance.");
                }
            });

        [SupportedOSPlatform("windows")]
        private static Task TestCallNamedPipe(QuantumSimulator simulator) =>
            WithNativeStorage(24, async buffer =>
            {
                Marshal.Copy(new byte[] { 10, 11, 12 }, 0, buffer, 3);
                foreach (bool ansi in new[] { false, true })
                {
                    string name = UniqueName("call-pipe");
                    using var server = new NamedPipeServerStream(name, PipeDirection.InOut, 1,
                        PipeTransmissionMode.Message, PipeOptions.Asynchronous);
                    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                    Marshal.WriteInt32(buffer, 16, -1);
                    var serverTask = ReplyToPipeTransaction(server, timeout.Token);
                    var clientTask = VerifyCallNamedPipe.Run(simulator, @"\\.\pipe\" + name, buffer.ToInt64(), ansi);
                    var completed = await Task.WhenAny(serverTask, clientTask);
                    if (!completed.IsCompletedSuccessfully)
                    {
                        timeout.Cancel();
                        server.Dispose();
                    }
                    await Task.WhenAll(serverTask, clientTask);
                    if (Marshal.ReadInt32(buffer, 16) != 2 || Marshal.ReadByte(buffer, 8) != 20 ||
                        Marshal.ReadByte(buffer, 9) != 21)
                    {
                        throw new InvalidOperationException("The named pipe returned the wrong reply.");
                    }
                }
            });
    }
}
