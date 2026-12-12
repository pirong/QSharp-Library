using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Quantum.Simulation.Core;
using Microsoft.Quantum.Simulation.Simulators;

namespace QSharp.Win32.Tests
{
    internal static partial class Program
    {
        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void WaitCallback(IntPtr instance, IntPtr context, IntPtr wait, uint result);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void WorkCallback(IntPtr instance, IntPtr context, IntPtr work);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate uint ThreadStartCallback(IntPtr context);

        private static readonly ThreadStartCallback ReturnThreadContext = context => (uint)context.ToInt64();

        [DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
        private static extern uint GetNativeThreadId();

        [DllImport("kernel32.dll", EntryPoint = "GlobalAlloc", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr AllocateTestGlobalMemory(uint flags, UIntPtr size);

        [DllImport("kernel32.dll", EntryPoint = "GlobalFree", ExactSpelling = true)]
        private static extern IntPtr FreeTestGlobalMemory(IntPtr memory);

        [StructLayout(LayoutKind.Sequential)]
        private struct CriticalSectionStorage
        {
            public IntPtr DebugInfo;
            public int LockCount;
            public int RecursionCount;
            public IntPtr OwningThread;
            public IntPtr LockSemaphore;
            public UIntPtr SpinCount;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct CompletionPortEntry
        {
            public UIntPtr Key;
            public IntPtr Overlapped;
            public UIntPtr Internal;
            public uint BytesTransferred;
        }

        private sealed record TestCase(
            string Name, Func<QuantumSimulator, Task> Run, string Source = null, params string[] Operations);

        private static async Task<int> Main(string[] args)
        {
            if (args.Length != 0 &&
                (args.Length != 2 || (args[0] != "--write-coverage" && args[0] != "--check-coverage")))
            {
                Console.Error.WriteLine("Usage: Win32.Tests [--write-coverage PATH | --check-coverage PATH]");
                return 1;
            }

            if (!OperatingSystem.IsWindows())
            {
                Console.Error.WriteLine("The Win32 tests require Windows.");
                return 1;
            }

            TestCase[] tests =
            {
                new("Binary file round trip", TestBinaryFile, "Storage/FileSystem/FileSystemTests.qs", nameof(OpenBinaryFile), nameof(VerifyBinaryFile)),
                new("Legacy file seek, read, and copy", TestLegacyFiles,
                    "Storage/FileSystem/LegacyFileTests.qs", nameof(VerifyLegacyFiles)),
                new("Missing encrypted file status", TestMissingEncryptedFile,
                    "Storage/FileSystem/LegacyFileTests.qs", nameof(VerifyMissingEncryptedFile)),
                new("Unicode paths and file management", TestPaths, "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyPaths)),
                new("File enumeration", TestFileEnumeration, "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyFileEnumeration)),
                new("Copying, replacing, and finding files", TestFileCopyAndReplace, "Storage/FileSystem/FileSystemTests.qs",
                    nameof(VerifyFileCopyAndReplace)),
                new("Directory template and file move",
                    sim => WithTempDirectory(root => VerifyDirectoryTemplateAndMove.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyDirectoryTemplateAndMove)),
                new("Directory change notifications", TestDirectoryChanges,
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyDirectoryChanges)),
                new("Opening and seeking with extended options", sim => WithTempDirectory(root => VerifyFileOpenOptions.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyFileOpenOptions)),
                new("File API encoding", sim => VerifyFileEncoding.Run(sim), "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyFileEncoding)),
                new("Extended file management", sim => WithTempDirectory(root => VerifyExtendedFileManagement.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedFileManagement)),
                new("Extended file metadata", TestExtendedFileMetadata,
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedFileMetadata)),
                new("Extended file attributes", sim => WithTempDirectory(root => VerifyExtendedFileAttributes.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedFileAttributes)),
                new("File handle information", sim => WithTempDirectory(root => VerifyExtendedHandleInformation.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedHandleInformation)),
                new("Typed file handle information", sim => WithTempDirectory(root => VerifyTypedHandleInformation.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyTypedHandleInformation)),
                new("File timestamps", sim => WithTempDirectory(root => VerifyFileTimes.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyFileTimes)),
                new("Drives and volume information", TestVolumes, "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyVolumes)),
                new("File streams", sim => WithTempDirectory(root => VerifyExtendedFileStreams.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedFileStreams)),
                new("Hard-link enumeration", sim => WithTempDirectory(root => VerifyExtendedHardLinkEnumeration.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedHardLinkEnumeration)),
                new("Extended search and locks", sim => WithTempDirectory(root => VerifyExtendedFileSearchAndLocks.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedFileSearchAndLocks)),
                new("Symbolic links", sim => WithTempDirectory(root => VerifyExtendedSymbolicLinks.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedSymbolicLinks)),
                new("I/O control", TestIoControl,
                    "System/IO/IOTests.qs", nameof(VerifyExtendedIoControl)),
                new("I/O completion port", TestCompletionPort,
                    "System/IO/IOTests.qs", nameof(VerifyCompletionPort)),
                new("Load and release a system DLL", sim => VerifyLibraryLoading.Run(sim),
                    "System/LibraryLoader/LibraryLoaderTests.qs", nameof(VerifyLibraryLoading)),
                new("DLL loader addresses and directory cookie", TestLoaderAddresses,
                    "System/LibraryLoader/LibraryLoaderTests.qs", nameof(VerifyLoaderAddresses)),
                new("Update, enumerate, and read private PE resources", TestResourceBindings,
                    "System/LibraryLoader/ResourceTests.qs", nameof(WriteTestResources), nameof(VerifyTestResources)),
                new("Processor, stack, and NUMA queries", TestProcessorSignatures,
                    "System/Threading/ThreadingSignatureTests.qs", nameof(VerifyProcessorQueries), nameof(VerifyNumaNode)),
                new("Process and thread native output buffers", TestProcessSignatures,
                    "System/Threading/ThreadingSignatureTests.qs", nameof(VerifyProcessQueries)),
                new("Private thread-pool configuration", TestThreadpoolSignatures,
                    "System/Threading/ThreadingSignatureTests.qs", nameof(VerifyThreadpoolConfiguration)),
                new("ANSI synchronization objects", TestAnsiSynchronization,
                    "System/Threading/ThreadingSignatureTests.qs", nameof(VerifyAnsiSynchronization)),
                new("Native lists, barrier, and one-time initialization", TestNativeCollections,
                    "System/Threading/NativeRuntimeTests.qs", nameof(VerifyNativeListsAndBarrier), nameof(VerifyNativeInitOnce)),
                new("Native process, thread, and system queries", TestAdditionalThreadQueries,
                    "System/Threading/NativeRuntimeTests.qs", nameof(VerifyAdditionalThreadQueries)),
                new("Private timer queue and thread-pool timer", TestNativeTimers,
                    "System/Threading/NativeRuntimeTests.qs", nameof(VerifyNativeTimerQueue), nameof(VerifyNativeTimerQueueCleanup), nameof(VerifyNativePoolTimer)),
                new("Thread-pool I/O notification cancellation", TestNativePoolIo,
                    "System/Threading/NativeRuntimeTests.qs", nameof(VerifyNativePoolIo)),
                new("Standard and serial real-time work queues", TestRealtimeQueues,
                    "System/Threading/RealtimeQueueTests.qs", nameof(StartRealtimeQueuePlatform), nameof(LockRealtimeQueuePlatform),
                    nameof(AllocateRealtimeQueue), nameof(AllocateSerialRealtimeQueue), nameof(LockRealtimeQueue),
                    nameof(UnlockRealtimeQueue), nameof(UnlockRealtimeQueuePlatform), nameof(StopRealtimeQueuePlatform)),
                new("File encryption status", sim => WithTempDirectory(root => VerifyFileEncryptionStatus.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyFileEncryptionStatus)),
                new("WOF queries", sim => WithTempDirectory(root => VerifyExtendedWofQueries.Run(sim, root)),
                    "Storage/FileSystem/FileSystemTests.qs", nameof(VerifyExtendedWofQueries)),
                new("Environment variables and buffer sizes", TestEnvironment, "System/Environment/EnvironmentTests.qs", nameof(VerifyEnvironment)),
                new("Process and computer information", sim => VerifyProcess.Run(sim, Environment.ProcessId),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyProcess)),
                new("Clocks and timing", sim => VerifyClock.Run(sim, DateTime.UtcNow.ToFileTimeUtc()),
                    "System/Performance/PerformanceTests.qs", nameof(VerifyClock)),
                new("Process and thread timing", TestProcessAndThreadTimes,
                    "System/Threading/ThreadingTests.qs", nameof(VerifyProcessAndThreadTimes)),
                new("Process and thread handle queries", sim => VerifyProcessAndThreadHandles.Run(sim, Environment.ProcessId),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyProcessAndThreadHandles)),
                new("Thread description round trip", sim => VerifyThreadDescription.Run(sim, "Q# thread Ω"),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyThreadDescription)),
                new("Process image and I/O counters", sim => VerifyProcessInformation.Run(sim, Environment.ProcessPath),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyProcessInformation)),
                new("Thread-local and fiber-local storage", sim => VerifyThreadAndFiberLocalStorage.Run(sim),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyThreadAndFiberLocalStorage)),
                new("Native condition variables and address waits", TestNativeThreadingPrimitives,
                    "System/Threading/ThreadingTests.qs", nameof(VerifyNativeThreadingPrimitives)),
                new("Native thread-pool work callback", TestThreadpoolWork,
                    "System/Threading/ThreadingTests.qs", nameof(VerifyThreadpoolWork)),
                new("Launch a child process and read its exit code", TestChildProcess,
                    "System/Threading/ThreadingTests.qs", nameof(VerifyChildProcess)),
                new("Start a native thread and read its exit code",
                    sim => VerifyNativeThread.Run(sim, Marshal.GetFunctionPointerForDelegate(ReturnThreadContext).ToInt64()),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyNativeThread)),
                new("System error messages", sim => VerifyFormatMessage.Run(sim),
                    "System/Diagnostics/Debug/DebugTests.qs", nameof(VerifyFormatMessage)),
                new("Event signaling and reset", sim => VerifyEvent.Run(sim), "System/Threading/ThreadingTests.qs", nameof(VerifyEvent)),
                new("Mutex ownership and release", sim => VerifyMutex.Run(sim), "System/Threading/ThreadingTests.qs", nameof(VerifyMutex)),
                new("Semaphore and multiple-handle wait", sim => VerifySemaphoreAndMultipleWait.Run(sim),
                    "System/Threading/ThreadingTests.qs", nameof(VerifySemaphoreAndMultipleWait)),
                new("Waitable timer lifecycle", sim => VerifyWaitableTimer.Run(sim, "qsharp-timer-" + Guid.NewGuid().ToString("N")),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyWaitableTimer)),
                new("Named events and alertable waits", sim => VerifyNamedEvents.Run(sim, UniqueName("event")),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyNamedEvents)),
                new("Named mutex and semaphore", sim => VerifyNamedMutexAndSemaphore.Run(sim, UniqueName("sync")),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyNamedMutexAndSemaphore)),
                new("Extended waitable timer", sim => VerifyExtendedWaitableTimer.Run(sim),
                    "System/Threading/ThreadingTests.qs", nameof(VerifyExtendedWaitableTimer)),
                new("Critical sections and SRW locks", TestSynchronizationLocks,
                    "System/Threading/ThreadingTests.qs", nameof(VerifySynchronizationLocks)),
                new("Object handle duplication and flags", sim => VerifyHandles.Run(sim),
                    "Foundation/FoundationTests.qs", nameof(VerifyHandles)),
                new("Foundation resource release", TestFoundationFrees,
                    "Foundation/FoundationTests.qs", nameof(ReleaseFoundationResources)),
                new("Foundation last errors and NTSTATUS", sim => VerifyFoundationErrors.Run(sim),
                    "Foundation/FoundationTests.qs", nameof(VerifyFoundationErrors)),
                new("Foundation BSTR allocation, reallocation, and pinning", sim => VerifyBstrs.Run(sim, "a\0β!"),
                    "Foundation/FoundationTests.qs", nameof(VerifyBstrs)),
                new("Anonymous pipe round trip", sim => VerifyAnonymousPipe.Run(sim),
                    "System/Pipes/PipesTests.qs", nameof(VerifyAnonymousPipe)),
                new("Named pipe connection and client identity",
                    TestNamedPipe,
                    "System/Pipes/PipesTests.qs", nameof(VerifyNamedPipe)),
                new("Named pipe message transaction", TestPipeTransaction,
                    "System/Pipes/PipesTests.qs", nameof(VerifyPipeTransaction)),
                new("ANSI named-pipe output buffers", TestAnsiPipeBuffers,
                    "System/Pipes/NativePipeTests.qs", nameof(VerifyAnsiPipeBuffers)),
                new("ANSI and Unicode named-pipe calls", TestCallNamedPipe,
                    "System/Pipes/NativePipeTests.qs", nameof(VerifyCallNamedPipe)),
                new("Native thread-pool callback", TestThreadPoolCallback,
                    "System/Threading/ThreadingTests.qs", nameof(ArmCallbackWait), nameof(CloseCallbackWait)),
                new("Reject an out-of-range byte", sim => ExpectException<OverflowException>(
                    () => WriteFile.Run(sim, 0, new QArray<long>(new long[] { 256 })))),
                new("Reject a BSTR character count past the supplied text", sim => ExpectException<ArgumentOutOfRangeException>(
                    () => SysAllocStringLen.Run(sim, "a", 2))),
                new("Reject an empty wait array", sim => ExpectException<ArgumentOutOfRangeException>(
                    () => WaitForMultipleObjects.Run(sim, new QArray<long>(), false, 0))),
                new("Reject an empty extended wait array", sim => ExpectException<ArgumentOutOfRangeException>(
                    () => WaitForMultipleObjectsEx.Run(sim, new QArray<long>(), false, 0, false))),
                new("Reject a zero string buffer capacity", sim => ExpectException<ArgumentOutOfRangeException>(
                    () => GetCurrentDirectory.Run(sim, 0))),
                new("Reject a null callback", sim => ExpectException<ArgumentException>(
                    () => CreateThreadpoolWait.Run(sim, 0, 0, 0))),
            };

            var operations = typeof(CreateFile).Assembly.GetExportedTypes()
                .Where(type => type.Namespace == "QSharp.Win32" && !type.IsNested &&
                    typeof(ICallable).IsAssignableFrom(type))
                .ToArray();
            var coverage = operations.ToDictionary(type => type.FullName, _ => new List<TestCase>(), StringComparer.Ordinal);
            Dictionary<string, string> nativeExports;
            try
            {
                nativeExports = NativeExports.Verify(operations);
                Console.WriteLine($"PASS Native exports ({nativeExports.Count} entry points)");
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine($"FAIL Native exports{Environment.NewLine}{exception}");
                return 1;
            }

            int failures = 0;
            foreach (var test in tests)
            {
                try
                {
                    using var simulator = new QuantumSimulator();
                    simulator.DisableExceptionPrinting();
                    var calledOperations = new HashSet<string>(StringComparer.Ordinal);
                    if (test.Source != null)
                    {
                        simulator.OnOperationStart += (operation, _) => calledOperations.Add(operation.FullName);
                    }
                    await test.Run(simulator);
                    foreach (var operation in calledOperations)
                    {
                        if (coverage.TryGetValue(operation, out var coveringTests))
                        {
                            coveringTests.Add(test);
                        }
                    }
                    Console.WriteLine($"PASS {test.Name}");
                }
                catch (Exception exception)
                {
                    failures++;
                    Console.Error.WriteLine($"FAIL {test.Name}{Environment.NewLine}{exception}");
                }
            }

            var untested = coverage.Where(entry => entry.Value.Count == 0 && !nativeExports.ContainsKey(entry.Key))
                .Select(entry => entry.Key).OrderBy(name => name, StringComparer.Ordinal).ToArray();
            int coveredCount = coverage.Count(entry => entry.Value.Count > 0);
            int exportOnlyCount = nativeExports.Count(entry => coverage[entry.Key].Count == 0);
            Console.WriteLine($"{tests.Length - failures + 1}/{tests.Length + 1} tests passed.");
            Console.WriteLine($"Exercised {coveredCount}/{coverage.Count} Win32 operations in passing Q# scenarios.");
            Console.WriteLine($"Verified the native export of {exportOnlyCount} additional Win32 operations.");
            if (untested.Length > 0)
            {
                Console.Error.WriteLine($"Untested Win32 operations: {string.Join(", ", untested)}");
            }

            if (failures != 0 || untested.Length != 0)
            {
                return 1;
            }
            return args.Length == 0 ? 0 : UpdateCoverageReport(args[0], args[1], coverage, nativeExports);
        }

        private static int UpdateCoverageReport(
            string command, string path, Dictionary<string, List<TestCase>> coverage, Dictionary<string, string> nativeExports)
        {
            var report = new StringBuilder();
            report.AppendLine("# Win32 operation coverage");
            report.AppendLine();
            report.AppendLine("Generated by the test runner. Q# scenarios link to the tests that called the operation.");
            report.AppendLine("Native export checks inspect the exact P/Invoke entry point and resolve it without invoking it.");
            report.AppendLine();
            report.AppendLine("| Operation | Q# tests | Native export checked |");
            report.AppendLine("| --- | --- | --- |");
            foreach (var (name, tests) in coverage.OrderBy(entry => entry.Key, StringComparer.Ordinal))
            {
                var links = tests.Select(test =>
                    $"[{string.Join(", ", test.Operations.Select(op => $"`{op}`"))}]({test.Source})");
                string verified = nativeExports.TryGetValue(name, out var export) ? $"`{export}`" : "";
                report.AppendLine($"| `{name[(name.LastIndexOf('.') + 1)..]}` | {string.Join(" · ", links)} | {verified} |");
            }

            string expected = report.ToString().Replace("\r\n", "\n");
            if (command == "--write-coverage")
            {
                File.WriteAllText(path, expected);
                Console.WriteLine($"Wrote the operation coverage map to {path}.");
                return 0;
            }

            if (File.Exists(path) && File.ReadAllText(path).Replace("\r\n", "\n") == expected)
            {
                Console.WriteLine($"The operation coverage map is current at {path}.");
                return 0;
            }
            Console.Error.WriteLine($"Coverage map is missing or stale at {path}. Regenerate it with --write-coverage.");
            return 1;
        }

        private static Task TestProcessorSignatures(QuantumSimulator simulator) =>
            WithNativeStorage(96, async buffer =>
            {
                await VerifyProcessorQueries.Run(simulator, buffer.ToInt64());
                ushort group = unchecked((ushort)Marshal.ReadInt16(buffer));
                int processor = Marshal.ReadByte(buffer, 2);
                ushort node = unchecked((ushort)Marshal.ReadInt16(buffer, 64));
                uint highestNode = unchecked((uint)Marshal.ReadInt32(buffer, 48));
                long low = Marshal.ReadIntPtr(buffer, 16).ToInt64();
                long high = Marshal.ReadIntPtr(buffer, 32).ToInt64();
                if (low == 0 || high <= low || node > highestNode)
                {
                    throw new InvalidOperationException("Unexpected native stack limits or NUMA node number.");
                }

                await VerifyNumaNode.Run(simulator, node, buffer.ToInt64());
                ulong mask = IntPtr.Size == 8 ? unchecked((ulong)Marshal.ReadInt64(buffer)) :
                    unchecked((uint)Marshal.ReadInt32(buffer));
                ushort maskGroup = unchecked((ushort)Marshal.ReadInt16(buffer, IntPtr.Size));
                if (mask == 0 || (maskGroup == group && (mask & (1UL << processor)) == 0))
                {
                    throw new InvalidOperationException("The NUMA processor mask should contain a processor from the queried node.");
                }
            });

        private static Task TestProcessSignatures(QuantumSimulator simulator) =>
            WithNativeStorage(352, async buffer =>
            {
                Marshal.WriteInt16(buffer, 208, 64);
                Marshal.WriteInt32(buffer, 128, -1);
                await VerifyProcessQueries.Run(simulator, buffer.ToInt64(), Environment.ProcessId);
                long minimum = Marshal.ReadIntPtr(buffer, 96).ToInt64();
                long maximum = Marshal.ReadIntPtr(buffer, 112).ToInt64();
                int wow64 = Marshal.ReadInt32(buffer, 144);
                ushort processMachine = unchecked((ushort)Marshal.ReadInt16(buffer, 160));
                ushort nativeMachine = unchecked((ushort)Marshal.ReadInt16(buffer, 176));
                int groupCount = Marshal.ReadInt16(buffer, 208);
                if (minimum <= 0 || maximum < minimum || Marshal.ReadInt32(buffer, 128) != 0 ||
                    nativeMachine == 0 || (nativeMachine == 0x8664 && (processMachine != 0) != (wow64 != 0)) ||
                    groupCount < 1 || groupCount > 64)
                {
                    throw new InvalidOperationException("Unexpected process working set, machine, or processor group output.");
                }
            });

        private static Task TestThreadpoolSignatures(QuantumSimulator simulator) =>
            WithNativeStorage(32, async buffer =>
            {
                Marshal.WriteIntPtr(buffer, 0, new IntPtr(1024 * 1024));
                Marshal.WriteIntPtr(buffer, IntPtr.Size, new IntPtr(64 * 1024));
                await VerifyThreadpoolConfiguration.Run(simulator, buffer.ToInt64());
                if (Marshal.ReadIntPtr(buffer, 16) != Marshal.ReadIntPtr(buffer) ||
                    Marshal.ReadIntPtr(buffer, 16 + IntPtr.Size) != Marshal.ReadIntPtr(buffer, IntPtr.Size))
                {
                    throw new InvalidOperationException("The private pool should report the configured stack reserve and commit.");
                }
            });

        private static Task TestAnsiSynchronization(QuantumSimulator simulator) =>
            WithNativeStorage(256, async buffer =>
            {
                string name = UniqueName("signature");
                Marshal.Copy(Encoding.ASCII.GetBytes(name + "\0"), 0, buffer, name.Length + 1);
                Marshal.Copy(Encoding.Unicode.GetBytes(name + "\0"), 0, IntPtr.Add(buffer, 96), 2 * (name.Length + 1));
                await VerifyAnsiSynchronization.Run(simulator, buffer.ToInt64(), buffer.ToInt64() + 96);
            });

        private static Task TestLoaderAddresses(QuantumSimulator simulator)
        {
            const int ModuleOffset = 32;
            const int AnsiModuleOffset = 48;
            const int PathOffset = 64;
            const int WideDirectoryOffset = PathOffset + 32768;
            const int AnsiDirectoryOffset = WideDirectoryOffset + 32768 * sizeof(char);
            return WithTempDirectory(root => WithNativeStorage(AnsiDirectoryOffset + 32768, async buffer =>
            {
                string library = Path.Combine(Environment.SystemDirectory, "ntdll.dll");
                byte[] exportName = Encoding.ASCII.GetBytes("RtlGetVersion\0");
                Marshal.Copy(exportName, 0, buffer, exportName.Length);
                long address = buffer.ToInt64();
                await VerifyLoaderAddresses.Run(simulator, library, root, address, address + PathOffset,
                    address + ModuleOffset, address + AnsiModuleOffset, address + WideDirectoryOffset,
                    address + AnsiDirectoryOffset);
                string reportedPath = Marshal.PtrToStringAnsi(IntPtr.Add(buffer, PathOffset));
                IntPtr module = Marshal.ReadIntPtr(buffer, ModuleOffset);
                if (!string.Equals(reportedPath, library, StringComparison.OrdinalIgnoreCase) ||
                    module == IntPtr.Zero || module != Marshal.ReadIntPtr(buffer, AnsiModuleOffset))
                {
                    throw new InvalidOperationException("The ANSI path and both address lookups should describe the same system DLL.");
                }
            }));
        }

        private static async Task WithNativeStorage(int size, Func<IntPtr, Task> test)
        {
            IntPtr buffer = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.Copy(new byte[size], 0, buffer, size);
                await test(buffer);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        private static async Task TestIoControl(QuantumSimulator simulator)
        {
            IntPtr bytesReturned = Marshal.AllocHGlobal(sizeof(uint));
            try
            {
                await WithTempDirectory(root => VerifyExtendedIoControl.Run(simulator, root, bytesReturned.ToInt64()));
            }
            finally
            {
                Marshal.FreeHGlobal(bytesReturned);
            }
        }

        private static Task TestNamedPipe(QuantumSimulator simulator)
        {
            using var process = Process.GetCurrentProcess();
            return VerifyNamedPipe.Run(simulator, @"\\.\pipe\" + UniqueName("pipe"), process.Id, process.SessionId);
        }

        private static async Task TestCompletionPort(QuantumSimulator simulator)
        {
            int entrySize = Marshal.SizeOf<CompletionPortEntry>();
            IntPtr storage = Marshal.AllocHGlobal(2 * entrySize + 2 * IntPtr.Size + 2 * sizeof(uint));
            try
            {
                IntPtr key = IntPtr.Add(storage, 2 * entrySize);
                IntPtr overlapped = IntPtr.Add(key, IntPtr.Size);
                IntPtr bytesTransferred = IntPtr.Add(overlapped, IntPtr.Size);
                IntPtr entriesRemoved = IntPtr.Add(bytesTransferred, sizeof(uint));
                long expectedKey = IntPtr.Size == 8 ? unchecked((long)0xFEDCBA9876543210UL) : 0xFEDCBA98;

                await VerifyCompletionPort.Run(simulator, storage.ToInt64(), key.ToInt64(), overlapped.ToInt64(),
                    bytesTransferred.ToInt64(), entriesRemoved.ToInt64(), expectedKey);

                long actualKey = Marshal.ReadIntPtr(key).ToInt64();
                if (IntPtr.Size == 4)
                {
                    actualKey = unchecked((uint)actualKey);
                }
                if (actualKey != expectedKey || Marshal.ReadIntPtr(overlapped) != storage ||
                    Marshal.ReadInt32(bytesTransferred) != 37 || Marshal.ReadInt32(entriesRemoved) != 2)
                {
                    throw new InvalidOperationException("The completion port returned unexpected packet data or counts.");
                }

                var first = Marshal.PtrToStructure<CompletionPortEntry>(storage);
                var second = Marshal.PtrToStructure<CompletionPortEntry>(IntPtr.Add(storage, entrySize));
                if (first.Key.ToUInt64() != 123 || second.Key.ToUInt64() != 456 ||
                    first.BytesTransferred != 10 || second.BytesTransferred != 20 ||
                    first.Overlapped != IntPtr.Zero || second.Overlapped != IntPtr.Zero)
                {
                    throw new InvalidOperationException("The batched completion port read should preserve the packets and their order.");
                }
            }
            finally
            {
                Marshal.FreeHGlobal(storage);
            }
        }

        private static Task TestFileEnumeration(QuantumSimulator simulator) =>
            WithTempDirectory(directory =>
            {
                File.WriteAllBytes(Path.Combine(directory, "café.bin"), new byte[3]);
                File.WriteAllBytes(Path.Combine(directory, "量子.bin"), new byte[5]);
                File.WriteAllText(Path.Combine(directory, "ignored.txt"), "");
                return VerifyFileEnumeration.Run(simulator, directory);
            });

        private static Task TestFileCopyAndReplace(QuantumSimulator simulator) =>
            WithTempDirectory(async directory =>
            {
                File.WriteAllText(Path.Combine(directory, "source.bin"), "copied contents");
                File.WriteAllText(Path.Combine(directory, "target.bin"), "original contents");
                await VerifyFileCopyAndReplace.Run(simulator, directory);
                if (File.ReadAllText(Path.Combine(directory, "copy.bin")) != "copied contents" ||
                    File.ReadAllText(Path.Combine(directory, "target.bin")) != "copied contents" ||
                    File.ReadAllText(Path.Combine(directory, "backup.bin")) != "original contents" ||
                    File.Exists(Path.Combine(directory, "replacement.bin")))
                {
                    throw new InvalidOperationException("The copy and replacement did not leave the expected files.");
                }
            });

        private static Task TestExtendedFileMetadata(QuantumSimulator simulator) =>
            WithTempDirectory(async directory =>
            {
                var originalDirectory = Directory.GetCurrentDirectory();
                try
                {
                    Directory.SetCurrentDirectory(directory);
                    await VerifyExtendedFileMetadata.Run(simulator, directory, Environment.ProcessPath);
                }
                finally
                {
                    Directory.SetCurrentDirectory(originalDirectory);
                }
            });

        private static Task TestBinaryFile(QuantumSimulator simulator) =>
            WithTempDirectory(async directory =>
            {
                var handle = await OpenBinaryFile.Run(simulator, Path.Combine(directory, "measurements.bin"));
                try
                {
                    await VerifyBinaryFile.Run(simulator, handle);
                }
                finally
                {
                    if (!await CloseHandle.Run(simulator, handle))
                    {
                        throw new InvalidOperationException("CloseHandle failed for the binary test file.");
                    }
                }
            });

        private static Task TestPaths(QuantumSimulator simulator) =>
            WithTempDirectory(async directory =>
            {
                var originalDirectory = Directory.GetCurrentDirectory();
                try
                {
                    await VerifyPaths.Run(simulator, directory);
                }
                finally
                {
                    Directory.SetCurrentDirectory(originalDirectory);
                }
            });

        private static async Task WithTempDirectory(Func<string, Task> test)
        {
            var directory = Directory.CreateDirectory(Path.Combine(
                Path.GetTempPath(), "qsharp-win32-tests-" + Guid.NewGuid().ToString("N")));
            try
            {
                await test(directory.FullName);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        private static string UniqueName(string purpose) => "qsharp-" + purpose + "-" + Guid.NewGuid().ToString("N");

        private static async Task TestFoundationFrees(QuantumSimulator simulator)
        {
            var module = NativeLibrary.Load("version.dll", typeof(Program).Assembly, DllImportSearchPath.System32);
            var localMemory = IntPtr.Zero;
            var globalMemory = IntPtr.Zero;
            try
            {
                localMemory = Marshal.AllocHGlobal(32);
                globalMemory = AllocateTestGlobalMemory(0, new UIntPtr(32));
                if (globalMemory == IntPtr.Zero)
                {
                    throw new InvalidOperationException($"GlobalAlloc failed with error {Marshal.GetLastPInvokeError()}.");
                }

                var (unloaded, remainingLocal, remainingGlobal) = await ReleaseFoundationResources.Run(
                    simulator, module.ToInt64(), localMemory.ToInt64(), globalMemory.ToInt64());
                if (unloaded)
                {
                    module = IntPtr.Zero;
                }
                localMemory = new IntPtr(remainingLocal);
                globalMemory = new IntPtr(remainingGlobal);
                if (!unloaded || remainingLocal != 0 || remainingGlobal != 0)
                {
                    throw new InvalidOperationException("Each Foundation release operation should free its matching resource.");
                }
            }
            finally
            {
                if (globalMemory != IntPtr.Zero) FreeTestGlobalMemory(globalMemory);
                if (localMemory != IntPtr.Zero) Marshal.FreeHGlobal(localMemory);
                if (module != IntPtr.Zero) NativeLibrary.Free(module);
            }
        }

        private static Task TestDirectoryChanges(QuantumSimulator simulator) =>
            WithTempDirectory(async directory =>
            {
                var readerThread = new TaskCompletionSource<uint>(TaskCreationOptions.RunContinuationsAsynchronously);
                simulator.OnOperationStart += (operation, _) =>
                {
                    if (operation.FullName == "QSharp.Win32.ReadDirectoryChanges")
                    {
                        readerThread.TrySetResult(GetNativeThreadId());
                    }
                };
                var names = Enumerable.Range(0, 20).Select(index => $"WATCH{index}.BIN").ToArray();
                var reader = VerifyDirectoryChanges.Run(simulator, directory, new QArray<string>(names));
                try
                {
                    var started = await Task.WhenAny(readerThread.Task, reader).WaitAsync(TimeSpan.FromSeconds(5));
                    if (started == readerThread.Task)
                    {
                        foreach (var name in names)
                        {
                            if (reader.IsCompleted)
                            {
                                break;
                            }
                            File.WriteAllBytes(Path.Combine(directory, name), new byte[] { 1 });
                            await Task.WhenAny(reader, Task.Delay(50));
                        }
                    }
                    await reader.WaitAsync(TimeSpan.FromSeconds(5));
                }
                finally
                {
                    if (!reader.IsCompleted && readerThread.Task.IsCompletedSuccessfully)
                    {
                        await CancelDirectoryRead(readerThread.Task.Result, reader);
                    }
                }
            });

        private static async Task CancelDirectoryRead(uint threadId, Task reader)
        {
            using var cleanup = new QuantumSimulator();
            const int threadTerminate = 1;
            long thread = await OpenThread.Run(cleanup, threadTerminate, false, threadId);
            if (thread == 0)
            {
                return;
            }
            try
            {
                await CancelSynchronousIo.Run(cleanup, thread);
                await Task.WhenAny(reader, Task.Delay(TimeSpan.FromSeconds(5)));
            }
            finally
            {
                await CloseHandle.Run(cleanup, thread);
            }
        }

        private static async Task TestSynchronizationLocks(QuantumSimulator simulator)
        {
            int criticalSectionSize = Marshal.SizeOf<CriticalSectionStorage>();
            var storage = Marshal.AllocHGlobal(criticalSectionSize + IntPtr.Size);
            try
            {
                await VerifySynchronizationLocks.Run(simulator, storage.ToInt64(),
                    IntPtr.Add(storage, criticalSectionSize).ToInt64(), Environment.ProcessorCount == 1);
            }
            finally
            {
                Marshal.FreeHGlobal(storage);
            }
        }

        private static async Task TestNativeThreadingPrimitives(QuantumSimulator simulator)
        {
            int criticalSectionSize = Marshal.SizeOf<CriticalSectionStorage>();
            var storage = Marshal.AllocHGlobal(criticalSectionSize + 2 * IntPtr.Size + 2 * sizeof(int));
            try
            {
                var srwLock = IntPtr.Add(storage, criticalSectionSize);
                var condition = IntPtr.Add(srwLock, IntPtr.Size);
                var address = IntPtr.Add(condition, IntPtr.Size);
                var comparison = IntPtr.Add(address, sizeof(int));
                Marshal.WriteInt32(address, 13);
                Marshal.WriteInt32(comparison, 27);
                await VerifyNativeThreadingPrimitives.Run(simulator, storage.ToInt64(), srwLock.ToInt64(),
                    condition.ToInt64(), address.ToInt64(), comparison.ToInt64());
            }
            finally
            {
                Marshal.FreeHGlobal(storage);
            }
        }

        private static async Task TestThreadpoolWork(QuantumSimulator simulator)
        {
            var completed = new TaskCompletionSource<long>(TaskCreationOptions.RunContinuationsAsynchronously);
            WorkCallback callback = (_, context, _) => completed.TrySetResult(context.ToInt64());
            try
            {
                const long expected = 47;
                await VerifyThreadpoolWork.Run(simulator, Marshal.GetFunctionPointerForDelegate(callback).ToInt64(), expected);
                if (!completed.Task.IsCompletedSuccessfully || completed.Task.Result != expected)
                {
                    throw new InvalidOperationException("The thread-pool work callback should receive its original context.");
                }
            }
            finally
            {
                GC.KeepAlive(callback);
            }
        }

        [SupportedOSPlatform("windows")]
        private static async Task TestPipeTransaction(QuantumSimulator simulator)
        {
            var name = UniqueName("transaction");
            using var server = new NamedPipeServerStream(name, PipeDirection.InOut, 1,
                PipeTransmissionMode.Message, PipeOptions.Asynchronous);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var serverTask = ReplyToPipeTransaction(server, timeout.Token);
            var clientTask = Task.Run(() => VerifyPipeTransaction.Run(simulator, @"\\.\pipe\" + name));
            var completed = await Task.WhenAny(serverTask, clientTask);
            if (!completed.IsCompletedSuccessfully)
            {
                timeout.Cancel();
                server.Dispose();
            }
            await Task.WhenAll(serverTask, clientTask);
        }

        private static async Task ReplyToPipeTransaction(NamedPipeServerStream server, CancellationToken cancellation)
        {
            await server.WaitForConnectionAsync(cancellation);
            var request = new byte[3];
            int count = await server.ReadAsync(request.AsMemory(), cancellation);
            if (count != request.Length || !server.IsMessageComplete || !request.SequenceEqual(new byte[] { 10, 11, 12 }))
            {
                throw new InvalidOperationException("The pipe server did not receive the complete transaction request.");
            }
            await server.WriteAsync(new byte[] { 20, 21 }.AsMemory(), cancellation);
        }

        private static Task TestVolumes(QuantumSimulator simulator)
        {
            var systemDirectory = Environment.SystemDirectory;
            var root = Path.GetPathRoot(systemDirectory);
            var drive = new DriveInfo(root);
            long mask = 1L << (char.ToUpperInvariant(root[0]) - 'A');
            return VerifyVolumes.Run(simulator, systemDirectory, root, mask, (long)drive.DriveType, drive.DriveFormat);
        }

        private static Task TestProcessAndThreadTimes(QuantumSimulator simulator)
        {
            using var process = Process.GetCurrentProcess();
            return VerifyProcessAndThreadTimes.Run(simulator, process.StartTime.ToFileTimeUtc());
        }

        private static Task TestChildProcess(QuantumSimulator simulator)
        {
            var executable = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            return VerifyChildProcess.Run(simulator, executable, $"\"{executable}\" /d /c exit 23");
        }

        private static async Task TestEnvironment(QuantumSimulator simulator)
        {
            var name = "QSHARP_WIN32_TEST_" + Guid.NewGuid().ToString("N");
            try
            {
                await VerifyEnvironment.Run(simulator, name);
            }
            finally
            {
                Environment.SetEnvironmentVariable(name, null);
            }
        }

        private static async Task TestThreadPoolCallback(QuantumSimulator simulator)
        {
            var callbackResult = new TaskCompletionSource<uint>(TaskCreationOptions.RunContinuationsAsynchronously);
            WaitCallback callback = (_, _, _, result) => callbackResult.TrySetResult(result);
            var pointer = Marshal.GetFunctionPointerForDelegate(callback).ToInt64();
            var (wait, eventHandle) = await ArmCallbackWait.Run(simulator, pointer);

            try
            {
                const uint waitObject0 = 0;
                uint result = await callbackResult.Task.WaitAsync(TimeSpan.FromSeconds(5));
                if (result != waitObject0)
                {
                    throw new InvalidOperationException($"Expected a signaled wait. Callback returned {result}.");
                }
            }
            finally
            {
                try
                {
                    await CloseCallbackWait.Run(simulator, wait, eventHandle);
                }
                finally
                {
                    GC.KeepAlive(callback);
                }
            }
        }

        private static async Task ExpectException<TException>(Func<Task> action) where TException : Exception
        {
            try
            {
                await action();
            }
            catch (TException)
            {
                return;
            }

            throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
        }
    }
}
