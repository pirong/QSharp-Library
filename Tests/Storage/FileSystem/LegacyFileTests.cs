using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Quantum.Simulation.Simulators;

namespace QSharp.Win32.Tests
{
    internal static partial class Program
    {
        private static Task TestLegacyFiles(QuantumSimulator simulator) =>
            WithTempDirectory(root => WithNativeStorage(512 + 260 * sizeof(char), async buffer =>
            {
                string source = Path.Combine(root, "plain.bin");
                string destination = Path.Combine(root, "copy.bin");
                byte[] payload = { 10, 20, 30, 40 };
                File.WriteAllBytes(source, payload);
                await VerifyLegacyFiles.Run(simulator, source, destination, buffer.ToInt64(), buffer.ToInt64() + 512);
                var read = new byte[3];
                Marshal.Copy(IntPtr.Add(buffer, 256), read, 0, read.Length);
                string expanded = Marshal.PtrToStringUni(IntPtr.Add(buffer, 512));
                if (!read.SequenceEqual(payload.Skip(1)) || !File.ReadAllBytes(destination).SequenceEqual(payload) ||
                    !string.Equals(expanded, source, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Legacy file operations did not preserve the expected path or payload.");
                }
            }));

        private static Task TestMissingEncryptedFile(QuantumSimulator simulator) =>
            WithTempDirectory(root => WithNativeStorage(IntPtr.Size, output =>
                VerifyMissingEncryptedFile.Run(simulator, Path.Combine(root, "missing.bin"), output.ToInt64())));
    }
}
