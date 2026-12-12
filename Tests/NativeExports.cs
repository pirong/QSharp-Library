using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace QSharp.Win32.Tests
{
    internal static class NativeExports
    {
        internal static Dictionary<string, string> Verify(IEnumerable<Type> operations)
        {
            var libraries = new Dictionary<string, IntPtr>(StringComparer.OrdinalIgnoreCase);
            var verified = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                foreach (var operation in operations.Where(RequiresVerification))
                {
                    var native = operation.GetNestedType("Native");
                    var import = native?.GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                        .Select(method => method.GetCustomAttribute<DllImportAttribute>())
                        .SingleOrDefault(attribute => attribute != null);
                    if (import == null || !import.ExactSpelling ||
                        (import.EntryPoint != operation.Name &&
                            !(import.CharSet == CharSet.Unicode && import.EntryPoint == operation.Name + "W")))
                    {
                        throw new InvalidOperationException($"The native declaration for {operation.Name} is missing or mismatched.");
                    }

                    if (!libraries.TryGetValue(import.Value, out var library))
                    {
                        library = NativeLibrary.Load(import.Value, typeof(NativeExports).Assembly, DllImportSearchPath.System32);
                        libraries.Add(import.Value, library);
                    }
                    if (!NativeLibrary.TryGetExport(library, import.EntryPoint, out _))
                    {
                        throw new EntryPointNotFoundException($"{import.Value} does not export {import.EntryPoint}.");
                    }
                    verified.Add(operation.FullName, $"{import.Value}!{import.EntryPoint}");
                }
                return verified;
            }
            finally
            {
                foreach (IntPtr library in libraries.Values)
                {
                    NativeLibrary.Free(library);
                }
            }
        }

        private static bool RequiresVerification(Type operation) =>
            operation.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == "QSharp.Win32.VerifyNativeExportAttribute");
    }
}
