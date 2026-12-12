using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Quantum.Simulation.Simulators;

namespace QSharp.Win32.Tests
{
    internal static partial class Program
    {
        private static Task TestRealtimeQueues(QuantumSimulator simulator) =>
            WithNativeStorage(8, async output =>
            {
                await StartRealtimeQueuePlatform.Run(simulator);
                try
                {
                    await LockRealtimeQueuePlatform.Run(simulator);
                    try
                    {
                        await AllocateRealtimeQueue.Run(simulator, output.ToInt64());
                        long queue = unchecked((uint)Marshal.ReadInt32(output));
                        try
                        {
                            await AllocateSerialRealtimeQueue.Run(simulator, queue, output.ToInt64() + 4);
                            long serial = unchecked((uint)Marshal.ReadInt32(output, 4));
                            try
                            {
                                if (queue == 0 || serial == 0 || serial == queue)
                                {
                                    throw new InvalidOperationException("The standard and serial queues should have distinct IDs.");
                                }
                                await LockRealtimeQueue.Run(simulator, queue);
                                await UnlockRealtimeQueue.Run(simulator, queue);
                            }
                            finally
                            {
                                await UnlockRealtimeQueue.Run(simulator, serial);
                            }
                        }
                        finally
                        {
                            await UnlockRealtimeQueue.Run(simulator, queue);
                        }
                    }
                    finally
                    {
                        await UnlockRealtimeQueuePlatform.Run(simulator);
                    }
                }
                finally
                {
                    await StopRealtimeQueuePlatform.Run(simulator);
                }
            });
    }
}
