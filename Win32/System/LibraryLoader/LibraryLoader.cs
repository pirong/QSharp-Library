using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    [VerifyNativeExport]
    public partial class AddDllDirectory
    {
        public class Native : AddDllDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "AddDllDirectory", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string directory);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => directory => Call(directory).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class BeginUpdateResource
    {
        public class Native : BeginUpdateResource
        {
            [DllImport("kernel32.dll", EntryPoint = "BeginUpdateResourceW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string path, bool deleteExistingResources);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, bool), long> __Body__ => args =>
            {
                var (path, deleteExistingResources) = args;
                return Call(path, deleteExistingResources).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class BeginUpdateResourceA
    {
        public class Native : BeginUpdateResourceA
        {
            [DllImport("kernel32.dll", EntryPoint = "BeginUpdateResourceA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(string path, bool deleteExistingResources);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, bool), long> __Body__ => args =>
            {
                var (path, deleteExistingResources) = args;
                return Call(path, deleteExistingResources).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class DisableThreadLibraryCalls
    {
        public class Native : DisableThreadLibraryCalls
        {
            [DllImport("kernel32.dll", EntryPoint = "DisableThreadLibraryCalls", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => module => Call(ToPointer(module));
        }
    }

    [VerifyNativeExport]
    public partial class EndUpdateResource
    {
        public class Native : EndUpdateResource
        {
            [DllImport("kernel32.dll", EntryPoint = "EndUpdateResourceW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr update, bool discard);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), bool> __Body__ => args =>
            {
                var (update, discard) = args;
                return Call(ToPointer(update), discard);
            };
        }
    }

    [VerifyNativeExport]
    public partial class EndUpdateResourceA
    {
        public class Native : EndUpdateResourceA
        {
            [DllImport("kernel32.dll", EntryPoint = "EndUpdateResourceA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr update, bool discard);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), bool> __Body__ => args =>
            {
                var (update, discard) = args;
                return Call(ToPointer(update), discard);
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceLanguages
    {
        public class Native : EnumResourceLanguages
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceLanguagesW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr name, IntPtr callback, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, name, callback, context) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(name),
                    ToPointer(callback), ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceLanguagesA
    {
        public class Native : EnumResourceLanguagesA
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceLanguagesA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr name, IntPtr callback, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, name, callback, context) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(name),
                    ToPointer(callback), ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceLanguagesEx
    {
        public class Native : EnumResourceLanguagesEx
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceLanguagesExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr name, IntPtr callback, IntPtr context, uint flags,
                ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, name, callback, context, flags, languageId) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(name),
                    ToPointer(callback), ToPointer(context), ToDword(flags),
                    checked((ushort)languageId));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceLanguagesExA
    {
        public class Native : EnumResourceLanguagesExA
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceLanguagesExA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr name, IntPtr callback, IntPtr context, uint flags,
                ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, name, callback, context, flags, languageId) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(name),
                    ToPointer(callback), ToPointer(context), ToDword(flags),
                    checked((ushort)languageId));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceNames
    {
        public class Native : EnumResourceNames
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr callback, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, callback, context) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(callback),
                    ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceNamesA
    {
        public class Native : EnumResourceNamesA
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr callback, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, callback, context) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(callback),
                    ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceNamesEx
    {
        public class Native : EnumResourceNamesEx
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr callback, IntPtr context, uint flags, ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, callback, context, flags, languageId) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(callback),
                    ToPointer(context), ToDword(flags), checked((ushort)languageId));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceNamesExA
    {
        public class Native : EnumResourceNamesExA
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesExA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr resourceType, IntPtr callback, IntPtr context, uint flags, ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, resourceType, callback, context, flags, languageId) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(callback),
                    ToPointer(context), ToDword(flags), checked((ushort)languageId));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceTypes
    {
        public class Native : EnumResourceTypes
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceTypesW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr callback, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (module, callback, context) = args;
                return Call(ToPointer(module), ToPointer(callback), ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceTypesA
    {
        public class Native : EnumResourceTypesA
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceTypesA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr callback, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (module, callback, context) = args;
                return Call(ToPointer(module), ToPointer(callback), ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceTypesEx
    {
        public class Native : EnumResourceTypesEx
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceTypesExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr callback, IntPtr context, uint flags, ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, callback, context, flags, languageId) = args;
                return Call(ToPointer(module), ToPointer(callback), ToPointer(context), ToDword(flags),
                    checked((ushort)languageId));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnumResourceTypesExA
    {
        public class Native : EnumResourceTypesExA
        {
            [DllImport("kernel32.dll", EntryPoint = "EnumResourceTypesExA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr module, IntPtr callback, IntPtr context, uint flags, ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (module, callback, context, flags, languageId) = args;
                return Call(ToPointer(module), ToPointer(callback), ToPointer(context), ToDword(flags),
                    checked((ushort)languageId));
            };
        }
    }

    [VerifyNativeExport]
    public partial class FindResource
    {
        public class Native : FindResource
        {
            [DllImport("kernel32.dll", EntryPoint = "FindResourceW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr module, IntPtr name, IntPtr resourceType);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (module, name, resourceType) = args;
                return Call(ToPointer(module), ToPointer(name), ToPointer(resourceType)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class FindResourceA
    {
        public class Native : FindResourceA
        {
            [DllImport("kernel32.dll", EntryPoint = "FindResourceA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr module, IntPtr name, IntPtr resourceType);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (module, name, resourceType) = args;
                return Call(ToPointer(module), ToPointer(name), ToPointer(resourceType)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class FindResourceEx
    {
        public class Native : FindResourceEx
        {
            [DllImport("kernel32.dll", EntryPoint = "FindResourceExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr module, IntPtr resourceType, IntPtr name, ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (module, resourceType, name, languageId) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(name),
                    checked((ushort)languageId)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class FindResourceExA
    {
        public class Native : FindResourceExA
        {
            [DllImport("kernel32.dll", EntryPoint = "FindResourceExA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr module, IntPtr resourceType, IntPtr name, ushort languageId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (module, resourceType, name, languageId) = args;
                return Call(ToPointer(module), ToPointer(resourceType), ToPointer(name),
                    checked((ushort)languageId)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class FreeLibraryAndExitThread
    {
        public class Native : FreeLibraryAndExitThread
        {
            [DllImport("kernel32.dll", EntryPoint = "FreeLibraryAndExitThread", ExactSpelling = true)]
            private static extern void Call(IntPtr module, uint exitCode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (module, exitCode) = args;
                Call(ToPointer(module), ToDword(exitCode));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class FreeResource
    {
        public class Native : FreeResource
        {
            [DllImport("kernel32.dll", EntryPoint = "FreeResource", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr resource);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => resource => Call(ToPointer(resource));
        }
    }

    [VerifyNativeExport]
    public partial class GetDllDirectory
    {
        public class Native : GetDllDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "GetDllDirectoryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(uint capacity, IntPtr buffer);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (capacity, buffer) = args;
                return Call(ToDword(capacity), ToPointer(buffer));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetDllDirectoryA
    {
        public class Native : GetDllDirectoryA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetDllDirectoryA", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(uint capacity, IntPtr buffer);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (capacity, buffer) = args;
                return Call(ToDword(capacity), ToPointer(buffer));
            };
        }
    }

    public partial class GetModuleFileName
    {
        public class Native : GetModuleFileName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleFileNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(IntPtr module, StringBuilder buffer, uint capacity);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long), (long, string)> __Body__ => args =>
            {
                var (module, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(ToPointer(module), buffer, (uint)buffer.Capacity);
                return ((long)length, length != 0 ? buffer.ToString() : "");
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetModuleFileNameA
    {
        public class Native : GetModuleFileNameA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleFileNameA", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr module, IntPtr fileName, uint capacity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (module, fileName, capacity) = args;
                return Call(ToPointer(module), ToPointer(fileName), ToDword(capacity));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetModuleHandle
    {
        public class Native : GetModuleHandle
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleHandleW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string moduleName);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => moduleName => Call(NullName(moduleName)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class GetModuleHandleA
    {
        public class Native : GetModuleHandleA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleHandleA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(string moduleName);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => moduleName => Call(NullName(moduleName)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class GetModuleHandleEx
    {
        public class Native : GetModuleHandleEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleHandleExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(uint flags, IntPtr moduleNameOrAddress, IntPtr module);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (flags, moduleNameOrAddress, module) = args;
                return Call(ToDword(flags), ToPointer(moduleNameOrAddress), ToPointer(module));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetModuleHandleExA
    {
        public class Native : GetModuleHandleExA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetModuleHandleExA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint flags, IntPtr moduleNameOrAddress, IntPtr module);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (flags, moduleNameOrAddress, module) = args;
                return Call(ToDword(flags), ToPointer(moduleNameOrAddress), ToPointer(module));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcAddress
    {
        public class Native : GetProcAddress
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcAddress", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr module, IntPtr nameOrOrdinal);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (module, nameOrOrdinal) = args;
                return Call(ToPointer(module), ToPointer(nameOrOrdinal)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class LoadLibrary
    {
        public class Native : LoadLibrary
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadLibraryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string fileName);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => fileName => Call(fileName).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class LoadLibraryA
    {
        public class Native : LoadLibraryA
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadLibraryA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(string fileName);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => fileName => Call(fileName).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class LoadLibraryEx
    {
        public class Native : LoadLibraryEx
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadLibraryExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string fileName, IntPtr file, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long), long> __Body__ => args =>
            {
                var (fileName, file, flags) = args;
                return Call(fileName, ToPointer(file), ToDword(flags)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class LoadLibraryExA
    {
        public class Native : LoadLibraryExA
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadLibraryExA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(string fileName, IntPtr file, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long), long> __Body__ => args =>
            {
                var (fileName, file, flags) = args;
                return Call(fileName, ToPointer(file), ToDword(flags)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class LoadModule
    {
        public class Native : LoadModule
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadModule", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern uint Call(string moduleName, IntPtr parameterBlock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long), long> __Body__ => args =>
            {
                var (moduleName, parameterBlock) = args;
                return Call(moduleName, ToPointer(parameterBlock));
            };
        }
    }

    [VerifyNativeExport]
    public partial class LoadPackagedLibrary
    {
        public class Native : LoadPackagedLibrary
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadPackagedLibrary", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string fileName, uint reserved);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long), long> __Body__ => args =>
            {
                var (fileName, reserved) = args;
                return Call(fileName, ToDword(reserved)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class LoadResource
    {
        public class Native : LoadResource
        {
            [DllImport("kernel32.dll", EntryPoint = "LoadResource", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr module, IntPtr resourceInfo);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (module, resourceInfo) = args;
                return Call(ToPointer(module), ToPointer(resourceInfo)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class LockResource
    {
        public class Native : LockResource
        {
            [DllImport("kernel32.dll", EntryPoint = "LockResource", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr resource);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => resource => Call(ToPointer(resource)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class QueryOptionalDelayLoadedAPI
    {
        public class Native : QueryOptionalDelayLoadedAPI
        {
            [DllImport("api-ms-win-core-libraryloader-l2-1-0.dll", EntryPoint = "QueryOptionalDelayLoadedAPI", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern bool Call(IntPtr parentModule, string dllName, string procedureName, uint reserved);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, string, long), bool> __Body__ => args =>
            {
                var (parentModule, dllName, procedureName, reserved) = args;
                return Call(ToPointer(parentModule), dllName, procedureName, ToDword(reserved));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RemoveDllDirectory
    {
        public class Native : RemoveDllDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "RemoveDllDirectory", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr cookie);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => cookie => Call(ToPointer(cookie));
        }
    }

    [VerifyNativeExport]
    public partial class SetDefaultDllDirectories
    {
        public class Native : SetDefaultDllDirectories
        {
            [DllImport("kernel32.dll", EntryPoint = "SetDefaultDllDirectories", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => flags => Call(ToDword(flags));
        }
    }

    [VerifyNativeExport]
    public partial class SetDllDirectory
    {
        public class Native : SetDllDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "SetDllDirectoryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr directory);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => directory => Call(ToPointer(directory));
        }
    }

    [VerifyNativeExport]
    public partial class SetDllDirectoryA
    {
        public class Native : SetDllDirectoryA
        {
            [DllImport("kernel32.dll", EntryPoint = "SetDllDirectoryA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr directory);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => directory => Call(ToPointer(directory));
        }
    }

    [VerifyNativeExport]
    public partial class SizeofResource
    {
        public class Native : SizeofResource
        {
            [DllImport("kernel32.dll", EntryPoint = "SizeofResource", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr module, IntPtr resourceInfo);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (module, resourceInfo) = args;
                return Call(ToPointer(module), ToPointer(resourceInfo));
            };
        }
    }

    [VerifyNativeExport]
    public partial class UpdateResource
    {
        public class Native : UpdateResource
        {
            [DllImport("kernel32.dll", EntryPoint = "UpdateResourceW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr update, IntPtr resourceType, IntPtr name, ushort languageId, IntPtr data, uint size);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (update, resourceType, name, languageId, data, size) = args;
                return Call(ToPointer(update), ToPointer(resourceType), ToPointer(name),
                    checked((ushort)languageId), ToPointer(data), ToDword(size));
            };
        }
    }

    [VerifyNativeExport]
    public partial class UpdateResourceA
    {
        public class Native : UpdateResourceA
        {
            [DllImport("kernel32.dll", EntryPoint = "UpdateResourceA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr update, IntPtr resourceType, IntPtr name, ushort languageId, IntPtr data, uint size);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (update, resourceType, name, languageId, data, size) = args;
                return Call(ToPointer(update), ToPointer(resourceType), ToPointer(name),
                    checked((ushort)languageId), ToPointer(data), ToDword(size));
            };
        }
    }
}
