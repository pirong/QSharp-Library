using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Quantum.Simulation.Simulators;

namespace QSharp.Win32.Tests
{
    internal static partial class Program
    {
        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate int InitOnceCallback(IntPtr once, IntPtr parameter, IntPtr context);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void QueueTimerCallback(IntPtr context, byte fired);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void PoolTimerCallback(IntPtr instance, IntPtr context, IntPtr timer);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void PoolIoCallback(IntPtr instance, IntPtr context, IntPtr overlapped, uint error, UIntPtr bytes, IntPtr io);

        private static async Task TestNativeCollections(QuantumSimulator simulator)
        {
            await WithNativeStorage(176, buffer =>
            {
                Marshal.WriteIntPtr(buffer, 128, IntPtr.Add(buffer, 144));
                return VerifyNativeListsAndBarrier.Run(simulator, buffer.ToInt64());
            });
            await WithNativeStorage(128, async buffer =>
            {
                int calls = 0;
                InitOnceCallback callback = (once, parameter, context) =>
                {
                    calls++;
                    Marshal.WriteIntPtr(context, parameter);
                    return 1;
                };
                await VerifyNativeInitOnce.Run(simulator, buffer.ToInt64(), Marshal.GetFunctionPointerForDelegate(callback).ToInt64());
                GC.KeepAlive(callback);
                if (calls != 1 || Marshal.ReadInt32(buffer, 16) == 0 || Marshal.ReadInt32(buffer, 20) != 0 ||
                    Marshal.ReadIntPtr(buffer, 48) != IntPtr.Add(buffer, 64) ||
                    Marshal.ReadIntPtr(buffer, 96) != IntPtr.Add(buffer, 112) ||
                    Marshal.ReadIntPtr(buffer, 104) != IntPtr.Add(buffer, 112))
                {
                    throw new InvalidOperationException("The one-time initialization did not publish and reuse its contexts.");
                }
            });
        }

        private static Task TestAdditionalThreadQueries(QuantumSimulator simulator) =>
            WithNativeStorage(4096 + 32768, async buffer =>
            {
                Marshal.WriteInt32(buffer, 400, 32768);
                try
                {
                    int machine = RuntimeInformation.OSArchitecture switch
                    {
                        Architecture.X86 => 0x014c,
                        Architecture.X64 => 0x8664,
                        Architecture.Arm => 0x01c4,
                        Architecture.Arm64 => 0xaa64,
                        _ => throw new PlatformNotSupportedException("The host architecture has no machine type in this test.")
                    };
                    await VerifyAdditionalThreadQueries.Run(simulator, buffer.ToInt64(), buffer.ToInt64() + 4096, machine);
                    string image = Marshal.PtrToStringAnsi(IntPtr.Add(buffer, 4096));
                    int startupSize = Marshal.ReadInt32(buffer);
                    if (startupSize != (IntPtr.Size == 8 ? 104 : 68) || Marshal.ReadInt32(buffer, 128) != startupSize ||
                        Marshal.ReadInt64(buffer, 272) <= 0 || Marshal.ReadInt32(buffer, 448) < 1 ||
                        (Marshal.ReadInt32(buffer, 496) & 1) == 0 ||
                        string.IsNullOrEmpty(image) || !File.Exists(image) || Marshal.ReadIntPtr(buffer, 3216) == IntPtr.Zero)
                    {
                        throw new InvalidOperationException("Windows did not return the expected startup, CPU time, NUMA, or image data.");
                    }
                }
                finally
                {
                    long token = Marshal.ReadIntPtr(buffer, 3216).ToInt64();
                    long threadToken = Marshal.ReadIntPtr(buffer, 3232).ToInt64();
                    if (token != 0) await CloseHandle.Run(simulator, token);
                    if (threadToken != 0) await CloseHandle.Run(simulator, threadToken);
                }
            });

        private static async Task TestNativeTimers(QuantumSimulator simulator)
        {
            await WithNativeStorage(16, async buffer =>
            {
                int calls = 0;
                QueueTimerCallback callback = (_, _) => System.Threading.Interlocked.Increment(ref calls);
                long queue = await VerifyNativeTimerQueue.Run(simulator, buffer.ToInt64(), Marshal.GetFunctionPointerForDelegate(callback).ToInt64());
                try
                {
                    await VerifyNativeTimerQueueCleanup.Run(simulator, queue, Marshal.ReadIntPtr(buffer).ToInt64());
                }
                finally
                {
                    await DeleteTimerQueueEx.Run(simulator, queue, -1);
                    GC.KeepAlive(callback);
                }
                if (calls != 0) throw new InvalidOperationException("The deleted timer fired unexpectedly.");
            });
            await WithNativeStorage(8, async dueTime =>
            {
                int calls = 0;
                Marshal.WriteInt64(dueTime, -600000000);
                PoolTimerCallback callback = (_, _, _) => System.Threading.Interlocked.Increment(ref calls);
                await VerifyNativePoolTimer.Run(simulator, Marshal.GetFunctionPointerForDelegate(callback).ToInt64(), dueTime.ToInt64());
                GC.KeepAlive(callback);
                if (calls != 0) throw new InvalidOperationException("The disarmed timer fired unexpectedly.");
            });
        }

        private static Task TestNativePoolIo(QuantumSimulator simulator) =>
            WithTempDirectory(async root =>
            {
                int calls = 0;
                PoolIoCallback callback = (_, _, _, _, _, _) => System.Threading.Interlocked.Increment(ref calls);
                await VerifyNativePoolIo.Run(simulator, Path.Combine(root, "pool-io.bin"), Marshal.GetFunctionPointerForDelegate(callback).ToInt64());
                GC.KeepAlive(callback);
                if (calls != 0) throw new InvalidOperationException("The canceled notification was delivered.");
            });
    }
}
