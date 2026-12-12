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
        private delegate int ResourceTypeCallback(IntPtr module, IntPtr type, IntPtr context);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate int ResourceNameCallback(IntPtr module, IntPtr type, IntPtr name, IntPtr context);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate int ResourceLanguageCallback(IntPtr module, IntPtr type, IntPtr name, ushort language, IntPtr context);

        private static Task TestResourceBindings(QuantumSimulator simulator) =>
            WithTempDirectory(root => WithNativeStorage(8, async data =>
            {
                string image = Path.Combine(root, "resources.exe");
                File.Copy(Environment.ProcessPath, image);
                Marshal.WriteInt32(data, 0, 0x12345678);
                Marshal.WriteInt32(data, 4, 0x01020304);
                await WriteTestResources.Run(simulator, image, data.ToInt64());

                long module = await LoadLibraryEx.Run(simulator, image, 0, 0x22);
                if (module == 0)
                {
                    throw new InvalidOperationException("Could not map the private image as a resource file.");
                }

                int typeHits = 0;
                int nameHits = 0;
                int languageHits = 0;
                bool Matches(IntPtr handle, IntPtr type, IntPtr context) =>
                    handle.ToInt64() == module && type.ToInt64() == 10 && context.ToInt64() == 42;
                ResourceTypeCallback typeCallback = (handle, type, context) =>
                    Matches(handle, type, context) ? ++typeHits : 0;
                ResourceNameCallback nameCallback = (handle, type, name, context) =>
                    Matches(handle, type, context) && name.ToInt64() == 123 ? ++nameHits : 0;
                ResourceLanguageCallback languageCallback = (handle, type, name, language, context) =>
                    Matches(handle, type, context) && name.ToInt64() == 123 && language == 1033 ? ++languageHits : 0;
                try
                {
                    long result = await VerifyTestResources.Run(simulator, module,
                        Marshal.GetFunctionPointerForDelegate(typeCallback).ToInt64(),
                        Marshal.GetFunctionPointerForDelegate(nameCallback).ToInt64(),
                        Marshal.GetFunctionPointerForDelegate(languageCallback).ToInt64());
                    if (typeHits != 4 || nameHits != 4 || languageHits != 4 ||
                        Marshal.ReadInt32(new IntPtr(result)) != 0x01020304)
                    {
                        throw new InvalidOperationException("Resource callbacks or the stored bytes differed from the test fixture.");
                    }
                }
                finally
                {
                    GC.KeepAlive(typeCallback);
                    GC.KeepAlive(nameCallback);
                    GC.KeepAlive(languageCallback);
                    await FreeLibrary.Run(simulator, module);
                }
            }));
    }
}
