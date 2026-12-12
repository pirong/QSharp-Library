using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeFileBasicInformation
    {
        internal const int InformationClass = 0;

        public long CreationTime;
        public long LastAccessTime;
        public long LastWriteTime;
        public long ChangeTime;
        public uint Attributes;

        public NativeFileBasicInformation(FileBasicInformation information)
        {
            var (creation, access, write, change, attributes) = information.Data;
            CreationTime = creation;
            LastAccessTime = access;
            LastWriteTime = write;
            ChangeTime = change;
            Attributes = ToDword(attributes);
        }

        public FileBasicInformation ToQSharp() =>
            new FileBasicInformation((CreationTime, LastAccessTime, LastWriteTime, ChangeTime, Attributes));
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeFileCreationOptions
    {
        public uint Size;
        public uint Attributes;
        public uint Flags;
        public uint SecurityQosFlags;
        public IntPtr SecurityAttributes;
        public IntPtr Template;

        public NativeFileCreationOptions(FileCreationOptions options)
        {
            var (attributes, flags, securityQosFlags, securityAttributes, template) = options.Data;
            Size = (uint)Marshal.SizeOf<NativeFileCreationOptions>();
            Attributes = ToDword(attributes);
            Flags = ToDword(flags);
            SecurityQosFlags = ToDword(securityQosFlags);
            SecurityAttributes = ToPointer(securityAttributes);
            Template = ToPointer(template);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct NativeFindData
    {
        public uint Attributes;
        public NativeFileTime CreationTime;
        public NativeFileTime LastAccessTime;
        public NativeFileTime LastWriteTime;
        public uint SizeHigh;
        public uint SizeLow;
        public uint Reserved0;
        public uint Reserved1;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
        public string AlternateName;

        public FileFindData ToQSharp() =>
            new FileFindData((
                Name ?? "",
                AlternateName ?? "",
                Attributes,
                unchecked((long)(((ulong)SizeHigh << 32) | SizeLow)),
                CreationTime.ToInt64(),
                LastAccessTime.ToInt64(),
                LastWriteTime.ToInt64()));
    }

    internal static class StreamEnumerationNative
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        internal struct StreamData
        {
            public long Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 296)] public string Name;
        }
    }

    internal static class SynchronousFileLocks
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct Overlapped
        {
            public UIntPtr Internal;
            public UIntPtr InternalHigh;
            public uint Offset;
            public uint OffsetHigh;
            public IntPtr Event;
        }
        [DllImport("kernel32.dll", EntryPoint = "CreateEventW", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr CreateEvent(IntPtr attributes, bool manualReset, bool initialState, IntPtr name);
        [DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true, SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);
        [DllImport("kernel32.dll", EntryPoint = "GetOverlappedResult", ExactSpelling = true, SetLastError = true)]
        private static extern bool GetOverlappedResult(IntPtr handle, IntPtr overlapped, out uint transferred, bool wait);
        internal static bool Run(IntPtr file, uint offsetLow, uint offsetHigh, Func<IntPtr, bool> invoke)
        {
            var evt = CreateEvent(IntPtr.Zero, true, false, IntPtr.Zero);
            if (evt == IntPtr.Zero)
            {
                return false;
            }

            IntPtr memory = IntPtr.Zero;
            bool success;
            int error;
            try
            {
                memory = Marshal.AllocHGlobal(Marshal.SizeOf<Overlapped>());
                Marshal.StructureToPtr(new Overlapped { Offset = offsetLow, OffsetHigh = offsetHigh, Event = evt }, memory, false);
                success = invoke(memory);
                error = Marshal.GetLastPInvokeError();
                if (!success && error == 997)
                {
                    success = GetOverlappedResult(file, memory, out _, true);
                    error = Marshal.GetLastPInvokeError();
                }
            }
            finally
            {
                Marshal.FreeHGlobal(memory);
                CloseHandle(evt);
            }
            Marshal.SetLastPInvokeError(error);
            return success;
        }
    }

    public partial class AreFileApisANSI
    {
        public class Native : AreFileApisANSI
        {
            [DllImport("kernel32.dll", EntryPoint = "AreFileApisANSI", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call();
            public Native(IOperationFactory m) : base(m) { }
            public override Func<QVoid, bool> __Body__ => _ => Call();
        }
    }

    public partial class CheckNameLegalDOS8Dot3
    {
        public class Native : CheckNameLegalDOS8Dot3
        {
            [DllImport("kernel32.dll", EntryPoint = "CheckNameLegalDOS8Dot3W", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string name, [Out] byte[] oemName, uint capacity,
                out bool containsSpaces, out bool isLegal);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<string, (bool, bool, bool, IQArray<long>)> __Body__ => name =>
            {
                var buffer = new byte[13];
                bool success = Call(name, buffer, (uint)buffer.Length, out var containsSpaces, out var isLegal);
                var bytes = success && isLegal
                    ? new QArray<long>(buffer.TakeWhile(value => value != 0).Select(value => (long)value))
                    : new QArray<long>();
                return (success, success && isLegal, success && isLegal && containsSpaces, bytes);
            };
        }
    }

    public partial class CopyFile
    {
        public class Native : CopyFile
        {
            [DllImport("kernel32.dll", EntryPoint = "CopyFileW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string source, string destination, bool failIfExists);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, string, bool), bool> __Body__ => args =>
            {
                var (source, destination, failIfExists) = args;
                return Call(source, destination, failIfExists);
            };
        }
    }

    public partial class CopyFile2
    {
        public class Native : CopyFile2
        {
            [StructLayout(LayoutKind.Sequential)]
            private struct CopyOptions
            {
                public uint Size;
                public uint Flags;
                public IntPtr CancelFlag;
                public IntPtr ProgressCallback;
                public IntPtr Context;
            }

            [DllImport("kernel32.dll", EntryPoint = "CopyFile2", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int Call(string source, string destination, in CopyOptions options);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, string, long, long, long, long), long> __Body__ => args =>
            {
                var (source, destination, progressCallback, context, cancelFlag, flags) = args;
                var options = new CopyOptions
                {
                    Size = (uint)Marshal.SizeOf<CopyOptions>(),
                    Flags = ToDword(flags),
                    CancelFlag = ToPointer(cancelFlag),
                    ProgressCallback = ToPointer(progressCallback),
                    Context = ToPointer(context),
                };
                return Call(source, destination, in options);
            };
        }
    }

    public partial class CopyFileEx
    {
        public class Native : CopyFileEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CopyFileExW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string source, string destination, IntPtr progressCallback,
                IntPtr context, IntPtr cancelFlag, uint flags);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, string, long, long, long, long), bool> __Body__ => args =>
            {
                var (source, destination, progressCallback, context, cancelFlag, flags) = args;
                return Call(source, destination, ToPointer(progressCallback), ToPointer(context),
                    ToPointer(cancelFlag), ToDword(flags));
            };
        }
    }

    public partial class CreateDirectory
    {
        public class Native : CreateDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateDirectoryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path, IntPtr securityAttributes);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, long), bool> __Body__ => args =>
            {
                var (path, securityAttributes) = args;
                return Call(path, ToPointer(securityAttributes));
            };
        }
    }

    public partial class CreateDirectoryEx
    {
        public class Native : CreateDirectoryEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateDirectoryExW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string template, string path, IntPtr securityAttributes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, string, long), bool> __Body__ => args =>
            {
                var (template, path, securityAttributes) = args;
                return Call(template, path, ToPointer(securityAttributes));
            };
        }
    }

    public partial class CreateFile
    {
        public class Native : CreateFile
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateFileW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string path, uint desiredAccess, uint shareMode, IntPtr securityAttributes, uint creationDisposition, uint flags, IntPtr template);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (path, desiredAccess, shareMode, securityAttributes, creationDisposition, flags, template) = args;
                return Call(path, ToDword(desiredAccess), ToDword(shareMode), ToPointer(securityAttributes), ToDword(creationDisposition), ToDword(flags), ToPointer(template)).ToInt64();
            };
        }
    }

    public partial class CreateFile2
    {
        public class Native : CreateFile2
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateFile2", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string path, uint desiredAccess, uint shareMode,
                uint disposition, in NativeFileCreationOptions options);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, long, long, long, FileCreationOptions), long> __Body__ => args =>
            {
                var (path, desiredAccess, shareMode, disposition, options) = args;
                var nativeOptions = new NativeFileCreationOptions(options);
                return Call(path, ToDword(desiredAccess), ToDword(shareMode), ToDword(disposition),
                    in nativeOptions).ToInt64();
            };
        }
    }

    public partial class CreateFile3
    {
        public class Native : CreateFile3
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateFile3", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string path, uint desiredAccess, uint shareMode,
                uint disposition, in NativeFileCreationOptions options);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, long, long, long, FileCreationOptions), long> __Body__ => args =>
            {
                var (path, desiredAccess, shareMode, disposition, options) = args;
                var nativeOptions = new NativeFileCreationOptions(options);
                return Call(path, ToDword(desiredAccess), ToDword(shareMode), ToDword(disposition),
                    in nativeOptions).ToInt64();
            };
        }
    }

    public partial class CreateHardLink
    {
        public class Native : CreateHardLink
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateHardLinkW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string newName, string existingName, IntPtr securityAttributes);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, string, long), bool> __Body__ => args => Call(args.Item1, args.Item2, ToPointer(args.Item3));
        }
    }

    public partial class CreateSymbolicLink
    {
        public class Native : CreateSymbolicLink
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateSymbolicLinkW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            [return: MarshalAs(UnmanagedType.U1)]
            private static extern bool Call(string link, string target, uint flags);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, string, long), bool> __Body__ => args => Call(args.Item1, args.Item2, ToDword(args.Item3));
        }
    }

    public partial class DeleteFile
    {
        public class Native : DeleteFile
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteFileW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<string, bool> __Body__ => path =>
            {
                return Call(path);
            };
        }
    }

    public partial class DeleteFile2
    {
        public class Native : DeleteFile2
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteFile2W", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path, uint flags);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, long), bool> __Body__ => args =>
            {
                var (path, flags) = args;
                return Call(path, ToDword(flags));
            };
        }
    }

    public partial class FindClose
    {
        public class Native : FindClose
        {
            [DllImport("kernel32.dll", EntryPoint = "FindClose", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr searchHandle);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<long, bool> __Body__ => searchHandle => Call(ToPointer(searchHandle));
        }
    }

    public partial class FindFirstFileEx
    {
        public class Native : FindFirstFileEx
        {
            [DllImport("kernel32.dll", EntryPoint = "FindFirstFileExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string pattern, int infoLevel, out NativeFindData data, int searchOp, IntPtr filter, uint flags);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, long, long, long), (long, FileFindData)> __Body__ => args =>
            {
                var result = Call(args.Item1, ToInt32(args.Item2), out var data, ToInt32(args.Item3), IntPtr.Zero, ToDword(args.Item4)).ToInt64();
                return (result, (result == -1 ? default : data).ToQSharp());
            };
        }
    }

    public partial class FindFirstFileNameW
    {
        public class Native : FindFirstFileNameW
        {
            [DllImport("kernel32.dll", EntryPoint = "FindFirstFileNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string path, uint flags, ref uint length, StringBuilder name);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, long), (long, long, string)> __Body__ => args =>
            {
                var buffer = CreateBuffer(args.Item2);
                var length = ToDword(args.Item2);
                var handle = Call(args.Item1, 0, ref length, buffer);
                return (handle.ToInt64(), length, handle.ToInt64() != -1 ? buffer.ToString() : "");
            };
        }
    }

    public partial class FindFirstFileW
    {
        public class Native : FindFirstFileW
        {
            [DllImport("kernel32.dll", EntryPoint = "FindFirstFileW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(string pattern, out NativeFindData data);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<string, (long, FileFindData)> __Body__ => pattern =>
            {
                long handle = Call(pattern, out var data).ToInt64();
                return (handle, (handle == -1 ? default : data).ToQSharp());
            };
        }
    }

    public partial class FindFirstStreamW
    {
        public class Native : FindFirstStreamW
        {
            [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr FindFirstStreamW(string path, int infoLevel, out StreamEnumerationNative.StreamData data, uint flags);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<string, (long, long, string)> __Body__ => path =>
            {
                var result = FindFirstStreamW(path, 0, out var data, 0);
                return (result.ToInt64(), data.Size, data.Name ?? "");
            };
        }
    }

    public partial class FindNextFileNameW
    {
        public class Native : FindNextFileNameW
        {
            [DllImport("kernel32.dll", EntryPoint = "FindNextFileNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, ref uint length, StringBuilder name);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long), (bool, long, string)> __Body__ => args =>
            {
                var buffer = CreateBuffer(args.Item2);
                var length = ToDword(args.Item2);
                var ok = Call(ToPointer(args.Item1), ref length, buffer);
                return (ok, length, ok ? buffer.ToString() : "");
            };
        }
    }

    public partial class FindNextFileW
    {
        public class Native : FindNextFileW
        {
            [DllImport("kernel32.dll", EntryPoint = "FindNextFileW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr searchHandle, out NativeFindData data);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<long, (bool, FileFindData)> __Body__ => searchHandle =>
            {
                bool success = Call(ToPointer(searchHandle), out var data);
                return (success, (success ? data : default).ToQSharp());
            };
        }
    }

    public partial class FindNextStreamW
    {
        public class Native : FindNextStreamW
        {
            [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool FindNextStreamW(IntPtr handle, out StreamEnumerationNative.StreamData data);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<long, (bool, long, string)> __Body__ => handle =>
            {
                var ok = FindNextStreamW(ToPointer(handle), out var data);
                return (ok, data.Size, data.Name ?? "");
            };
        }
    }

    public partial class FlushFileBuffers
    {
        public class Native : FlushFileBuffers
        {
            [DllImport("kernel32.dll", EntryPoint = "FlushFileBuffers", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, bool> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    public partial class GetBinaryType
    {
        public class Native : GetBinaryType
        {
            [DllImport("kernel32.dll", EntryPoint = "GetBinaryTypeW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(string path, out uint binaryType);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<string, (bool, long)> __Body__ => path =>
            {
                var ok = Call(path, out var type);
                return (ok, type);
            };
        }
    }

    public partial class GetCompressedFileSize
    {
        public class Native : GetCompressedFileSize
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCompressedFileSizeW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(string path, out uint high);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<string, (long, long)> __Body__ => path =>
            {
                var low = Call(path, out var high);
                return (low, high);
            };
        }
    }

    public partial class GetDiskFreeSpaceEx
    {
        public class Native : GetDiskFreeSpaceEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetDiskFreeSpaceExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path, out ulong available, out ulong total, out ulong free);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<string, (bool, long, long, long)> __Body__ => path =>
            {
                ulong available, total, free;
                bool ok = Call(path, out available, out total, out free);
                return (ok, unchecked((long)available), unchecked((long)total), unchecked((long)free));
            };
        }
    }

    public partial class GetDriveType
    {
        public class Native : GetDriveType
        {
            [DllImport("kernel32.dll", EntryPoint = "GetDriveTypeW", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern uint Call(string rootPath);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<string, long> __Body__ => rootPath => Call(NullName(rootPath));
        }
    }

    public partial class GetFileAttributes
    {
        public class Native : GetFileAttributes
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFileAttributesW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(string path);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<string, long> __Body__ => path =>
            {
                return Call(path);
            };
        }
    }

    public partial class GetFileAttributesEx
    {
        public class Native : GetFileAttributesEx
        {
            [StructLayout(LayoutKind.Sequential)]
            private struct FileTime { public uint Low; public uint High; public long Value => unchecked((long)(((ulong)High << 32) | Low)); }
            [StructLayout(LayoutKind.Sequential)]
            private struct AttributeData
            {
                public uint Attributes;
                public FileTime Creation;
                public FileTime LastAccess;
                public FileTime LastWrite;
                public uint SizeHigh;
                public uint SizeLow;
            }
            [DllImport("kernel32.dll", EntryPoint = "GetFileAttributesExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path, int level, out AttributeData data);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<string, (bool, long, long, long, long, long)> __Body__ => path =>
            {
                var ok = Call(path, 0, out var data);
                var size = unchecked((long)(((ulong)data.SizeHigh << 32) | data.SizeLow));
                return (ok, data.Attributes, data.Creation.Value, data.LastAccess.Value, data.LastWrite.Value, size);
            };
        }
    }

    public partial class GetFileInformationByHandle
    {
        public class Native : GetFileInformationByHandle
        {
            [StructLayout(LayoutKind.Sequential)]
            private struct Info
            {
                public uint Attributes;
                public uint CreationLow, CreationHigh, AccessLow, AccessHigh, WriteLow, WriteHigh;
                public uint VolumeSerial, SizeHigh, SizeLow, LinkCount, IndexHigh, IndexLow;
            }
            [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandle", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out Info info);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<long, (bool, long, long, long, long, long)> __Body__ => handle =>
            {
                var ok = Call(ToPointer(handle), out var info);
                return (ok, info.Attributes, info.VolumeSerial, info.LinkCount,
                    unchecked((long)(((ulong)info.IndexHigh << 32) | info.IndexLow)),
                    unchecked((long)(((ulong)info.SizeHigh << 32) | info.SizeLow)));
            };
        }
    }

    public partial class GetFileInformationByHandleEx
    {
        public class Native : GetFileInformationByHandleEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandleEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, int informationClass,
                out NativeFileBasicInformation information, uint bufferSize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, FileBasicInformation)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), NativeFileBasicInformation.InformationClass, out var information,
                    (uint)Marshal.SizeOf<NativeFileBasicInformation>());
                return (ok, information.ToQSharp());
            };
        }
    }

    public partial class GetFileSize
    {
        public class Native : GetFileSize
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFileSize", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr handle, out uint high);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<long, (long, long)> __Body__ => handle =>
            {
                var low = Call(ToPointer(handle), out var high);
                return (low, high);
            };
        }
    }

    public partial class GetFileSizeEx
    {
        public class Native : GetFileSizeEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFileSizeEx", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out long size);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, (bool, long)> __Body__ => handle =>
            {
                long size;
                bool ok = Call(ToPointer(handle), out size);
                return (ok, size);
            };
        }
    }

    public partial class GetFileStandardInformationByHandle
    {
        public class Native : GetFileStandardInformationByHandle
        {
            private const int FileStandardInfo = 1;

            [StructLayout(LayoutKind.Sequential)]
            private struct Info
            {
                public long AllocationSize;
                public long EndOfFile;
                public uint NumberOfLinks;
                public byte DeletePending;
                public byte IsDirectory;
            }

            [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandleEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, int informationClass, out Info information, uint bufferSize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, FileStandardInformation)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), FileStandardInfo, out var information, (uint)Marshal.SizeOf<Info>());
                return (ok, new FileStandardInformation((information.AllocationSize, information.EndOfFile,
                    information.NumberOfLinks, information.DeletePending != 0, information.IsDirectory != 0)));
            };
        }
    }

    public partial class GetFileTime
    {
        public class Native : GetFileTime
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFileTime", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out NativeFileTime creationTime,
                out NativeFileTime lastAccessTime, out NativeFileTime lastWriteTime);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long, long, long)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), out var creation, out var access, out var write);
                return (ok, creation.ToInt64(), access.ToInt64(), write.ToInt64());
            };
        }
    }

    public partial class GetFileType
    {
        public class Native : GetFileType
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFileType", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, long> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    public partial class GetFinalPathNameByHandle
    {
        public class Native : GetFinalPathNameByHandle
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFinalPathNameByHandleW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr handle, StringBuilder path, uint capacity, uint flags);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long, long), (long, string)> __Body__ => args =>
            {
                var buffer = CreateBuffer(args.Item2);
                var length = Call(ToPointer(args.Item1), buffer, ToDword(args.Item2), ToDword(args.Item3));
                return (length, length > 0 && length < args.Item2 ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetFullPathName
    {
        public class Native : GetFullPathName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetFullPathNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(string path, uint capacity, StringBuilder buffer, IntPtr filePart);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, long), (long, string)> __Body__ => args =>
            {
                var (path, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(path, (uint)buffer.Capacity, buffer, IntPtr.Zero);
                return ((long)length, length > 0 && length < buffer.Capacity ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetLogicalDrives
    {
        public class Native : GetLogicalDrives
        {
            [DllImport("kernel32.dll", EntryPoint = "GetLogicalDrives", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    public partial class GetLongPathName
    {
        public class Native : GetLongPathName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetLongPathNameW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(string source, StringBuilder result, uint capacity);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, long), (long, string)> __Body__ => args =>
            {
                var buffer = CreateBuffer(args.Item2);
                var length = Call(args.Item1, buffer, ToDword(args.Item2));
                return (length, length > 0 && length < args.Item2 ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetShortPathName
    {
        public class Native : GetShortPathName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetShortPathNameW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(string source, StringBuilder result, uint capacity);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, long), (long, string)> __Body__ => args =>
            {
                var buffer = CreateBuffer(args.Item2);
                var length = Call(args.Item1, buffer, ToDword(args.Item2));
                return (length, length > 0 && length < args.Item2 ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetTempFileName
    {
        public class Native : GetTempFileName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetTempFileNameW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(string path, string prefix, uint unique, StringBuilder buffer);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, string, long), (long, string)> __Body__ => args =>
            {
                var (path, prefix, unique) = args;
                var buffer = new StringBuilder(260);
                uint result = Call(path, prefix, ToDword(unique), buffer);
                return ((long)result, result != 0 ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetTempPath
    {
        public class Native : GetTempPath
        {
            [DllImport("kernel32.dll", EntryPoint = "GetTempPathW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(uint capacity, StringBuilder buffer);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, (long, string)> __Body__ => capacity =>
            {
                var buffer = CreateBuffer(capacity);
                uint length = Call((uint)buffer.Capacity, buffer);
                return ((long)length, length > 0 && length < buffer.Capacity ? buffer.ToString() : "");
            };
        }
    }

    public partial class GetVolumeInformation
    {
        public class Native : GetVolumeInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "GetVolumeInformationW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string rootPath, StringBuilder name, uint nameCapacity,
                out uint serialNumber, out uint maximumComponentLength, out uint fileSystemFlags,
                StringBuilder fileSystem, uint fileSystemCapacity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long, long), (bool, VolumeInformation)> __Body__ => args =>
            {
                var (rootPath, nameCapacity, fileSystemCapacity) = args;
                var name = CreateBuffer(nameCapacity);
                var fileSystem = CreateBuffer(fileSystemCapacity);
                bool ok = Call(NullName(rootPath), name, (uint)name.Capacity,
                    out var serialNumber, out var maximumComponentLength, out var fileSystemFlags,
                    fileSystem, (uint)fileSystem.Capacity);
                return (ok, new VolumeInformation((ok ? name.ToString() : "", serialNumber,
                    maximumComponentLength, fileSystemFlags, ok ? fileSystem.ToString() : "")));
            };
        }
    }

    public partial class GetVolumePathName
    {
        public class Native : GetVolumePathName
        {
            [DllImport("kernel32.dll", EntryPoint = "GetVolumePathNameW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path, StringBuilder buffer, uint capacity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, long), (bool, string)> __Body__ => args =>
            {
                var (path, capacity) = args;
                var buffer = CreateBuffer(capacity);
                bool ok = Call(path, buffer, (uint)buffer.Capacity);
                return (ok, ok ? buffer.ToString() : "");
            };
        }
    }

    public partial class LockFile
    {
        public class Native : LockFile
        {
            [DllImport("kernel32.dll", EntryPoint = "LockFile", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, uint offsetLow, uint offsetHigh, uint countLow, uint countHigh);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long, long, long, long), bool> __Body__ => args => Call(ToPointer(args.Item1), ToDword(args.Item2), ToDword(args.Item3), ToDword(args.Item4), ToDword(args.Item5));
        }
    }

    public partial class LockFileEx
    {
        public class Native : LockFileEx
        {
            [DllImport("kernel32.dll", EntryPoint = "LockFileEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, uint flags, uint reserved, uint lowLength, uint highLength, IntPtr overlapped);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var file = ToPointer(args.Item1);
                return SynchronousFileLocks.Run(file, ToDword(args.Item3), ToDword(args.Item4), overlap => Call(file, ToDword(args.Item2), 0, ToDword(args.Item5), ToDword(args.Item6), overlap));
            };
        }
    }

    public partial class MoveFile
    {
        public class Native : MoveFile
        {
            [DllImport("kernel32.dll", EntryPoint = "MoveFileW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string source, string destination);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(string, string), bool> __Body__ => args => Call(args.Item1, args.Item2);
        }
    }

    public partial class MoveFileEx
    {
        public class Native : MoveFileEx
        {
            [DllImport("kernel32.dll", EntryPoint = "MoveFileExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string source, string destination, uint flags);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, string, long), bool> __Body__ => args =>
            {
                var (source, destination, flags) = args;
                return Call(source, destination, ToDword(flags));
            };
        }
    }

    public partial class MoveFileWithProgress
    {
        public class Native : MoveFileWithProgress
        {
            [DllImport("kernel32.dll", EntryPoint = "MoveFileWithProgressW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string source, string destination, IntPtr progressCallback,
                IntPtr context, uint flags);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, string, long, long, long), bool> __Body__ => args =>
            {
                var (source, destination, progressCallback, context, flags) = args;
                return Call(source, NullName(destination), ToPointer(progressCallback), ToPointer(context), ToDword(flags));
            };
        }
    }

    public partial class ReadDirectoryChanges
    {
        public class Native : ReadDirectoryChanges
        {
            private const int HeaderSize = 3 * sizeof(uint);

            [DllImport("kernel32.dll", EntryPoint = "ReadDirectoryChangesW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, [Out] byte[] buffer, uint capacity, bool watchSubtree,
                uint filter, out uint bytesReturned, IntPtr overlapped, IntPtr completionRoutine);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, bool, long), (bool, IQArray<DirectoryChange>)> __Body__ => args =>
            {
                var (handle, capacity, watchSubtree, filter) = args;
                if (capacity < HeaderSize + sizeof(char) || capacity > int.MaxValue)
                {
                    throw new ArgumentOutOfRangeException(nameof(capacity));
                }

                var buffer = new byte[(int)capacity];
                bool ok = Call(ToPointer(handle), buffer, (uint)buffer.Length, watchSubtree, ToDword(filter),
                    out var bytesReturned, IntPtr.Zero, IntPtr.Zero);
                var changes = ok ? ReadChanges(buffer.AsSpan(0, checked((int)bytesReturned))) : Array.Empty<DirectoryChange>();
                return (ok, new QArray<DirectoryChange>(changes));
            };

            private static DirectoryChange[] ReadChanges(ReadOnlySpan<byte> remaining)
            {
                var changes = new List<DirectoryChange>();
                while (!remaining.IsEmpty)
                {
                    if (remaining.Length < HeaderSize)
                    {
                        throw new InvalidOperationException("Windows returned an incomplete directory change header.");
                    }

                    uint next = BinaryPrimitives.ReadUInt32LittleEndian(remaining);
                    uint action = BinaryPrimitives.ReadUInt32LittleEndian(remaining.Slice(sizeof(uint)));
                    uint nameBytes = BinaryPrimitives.ReadUInt32LittleEndian(remaining.Slice(2 * sizeof(uint)));
                    if (nameBytes > remaining.Length - HeaderSize || nameBytes % sizeof(char) != 0
                        || (next != 0 && (next < HeaderSize + nameBytes || next > remaining.Length - HeaderSize)))
                    {
                        throw new InvalidOperationException("Windows returned an invalid directory change record.");
                    }

                    var name = new string(MemoryMarshal.Cast<byte, char>(remaining.Slice(HeaderSize, (int)nameBytes)));
                    changes.Add(new DirectoryChange((action, name)));
                    if (next == 0)
                    {
                        break;
                    }
                    remaining = remaining.Slice((int)next);
                }
                return changes.ToArray();
            }
        }
    }

    public partial class ReadFile
    {
        public class Native : ReadFile
        {
            [DllImport("kernel32.dll", EntryPoint = "ReadFile", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, [Out] byte[] buffer, uint count, out uint read, IntPtr overlapped);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long), (bool, IQArray<long>)> __Body__ => args =>
            {
                var (handle, count) = args;
                var bytes = new byte[checked((int)count)];
                uint read;
                bool ok = Call(ToPointer(handle), bytes, (uint)bytes.Length, out read, IntPtr.Zero);
                return (ok, new QArray<long>(bytes.Take((int)read).Select(x => (long)x)));
            };
        }
    }

    public partial class RemoveDirectory
    {
        public class Native : RemoveDirectory
        {
            [DllImport("kernel32.dll", EntryPoint = "RemoveDirectoryW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<string, bool> __Body__ => path =>
            {
                return Call(path);
            };
        }
    }

    public partial class ReOpenFile
    {
        public class Native : ReOpenFile
        {
            [DllImport("kernel32.dll", EntryPoint = "ReOpenFile", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr handle, uint desiredAccess, uint shareMode, uint flags);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long, long, long), long> __Body__ => args => Call(ToPointer(args.Item1), ToDword(args.Item2), ToDword(args.Item3), ToDword(args.Item4)).ToInt64();
        }
    }

    public partial class ReplaceFile
    {
        public class Native : ReplaceFile
        {
            [DllImport("kernel32.dll", EntryPoint = "ReplaceFileW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string target, string replacement, string backup,
                uint flags, IntPtr exclude, IntPtr reserved);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, string, string, long), bool> __Body__ => args =>
            {
                var (target, replacement, backup, flags) = args;
                return Call(target, replacement, NullName(backup), ToDword(flags), IntPtr.Zero, IntPtr.Zero);
            };
        }
    }

    public partial class SearchPath
    {
        public class Native : SearchPath
        {
            [DllImport("kernel32.dll", EntryPoint = "SearchPathW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(string directoryList, string fileName, string extension,
                uint capacity, StringBuilder result, IntPtr filePart);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(string, string, string, long), (long, string)> __Body__ => args =>
            {
                var (directoryList, fileName, extension, capacity) = args;
                var buffer = CreateBuffer(capacity);
                uint length = Call(NullName(directoryList), fileName, NullName(extension),
                    (uint)buffer.Capacity, buffer, IntPtr.Zero);
                return (length, length > 0 && length < buffer.Capacity ? buffer.ToString() : "");
            };
        }
    }

    public partial class SetEndOfFile
    {
        public class Native : SetEndOfFile
        {
            [DllImport("kernel32.dll", EntryPoint = "SetEndOfFile", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, bool> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    public partial class SetFileApisToANSI
    {
        public class Native : SetFileApisToANSI
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFileApisToANSI", ExactSpelling = true)]
            private static extern void Call();

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<QVoid, QVoid> __Body__ => _ =>
            {
                Call();
                return QVoid.Instance;
            };
        }
    }

    public partial class SetFileApisToOEM
    {
        public class Native : SetFileApisToOEM
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFileApisToOEM", ExactSpelling = true)]
            private static extern void Call();

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<QVoid, QVoid> __Body__ => _ =>
            {
                Call();
                return QVoid.Instance;
            };
        }
    }

    public partial class SetFileAttributes
    {
        public class Native : SetFileAttributes
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFileAttributesW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string path, uint attributes);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(string, long), bool> __Body__ => args =>
            {
                var (path, attributes) = args;
                return Call(path, ToDword(attributes));
            };
        }
    }

    public partial class SetFileCompletionNotificationModes
    {
        public class Native : SetFileCompletionNotificationModes
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFileCompletionNotificationModes", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, byte flags);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long), bool> __Body__ => args => Call(ToPointer(args.Item1), checked((byte)args.Item2));
        }
    }

    public partial class SetFileInformationByHandle
    {
        public class Native : SetFileInformationByHandle
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFileInformationByHandle", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, int informationClass,
                in NativeFileBasicInformation information, uint bufferSize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, FileBasicInformation), bool> __Body__ => args =>
            {
                var (handle, information) = args;
                var nativeInformation = new NativeFileBasicInformation(information);
                return Call(ToPointer(handle), NativeFileBasicInformation.InformationClass, in nativeInformation,
                    (uint)Marshal.SizeOf<NativeFileBasicInformation>());
            };
        }
    }

    public partial class SetFilePointer
    {
        public class Native : SetFilePointer
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFilePointer", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr handle, int distanceLow, ref int distanceHigh, uint method);

            public Native(IOperationFactory factory) : base(factory) { }

            public override Func<(long, long, long), (bool, long)> __Body__ => args =>
            {
                var (handle, distance, method) = args;
                int high = (int)(distance >> 32);
                uint low = Call(ToPointer(handle), unchecked((int)distance), ref high, ToDword(method));
                bool success = low != uint.MaxValue || Marshal.GetLastPInvokeError() == 0;
                return (success, success ? ((long)high << 32) | low : 0);
            };
        }
    }

    public partial class SetFilePointerEx
    {
        public class Native : SetFilePointerEx
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFilePointerEx", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, long distance, out long position, uint method);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long, long), (bool, long)> __Body__ => args =>
            {
                var (handle, distance, method) = args;
                long position;
                bool ok = Call(ToPointer(handle), distance, out position, ToDword(method));
                return (ok, position);
            };
        }
    }

    public partial class SetFileTime
    {
        public class Native : SetFileTime
        {
            [DllImport("kernel32.dll", EntryPoint = "SetFileTime", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, in NativeFileTime creationTime,
                in NativeFileTime lastAccessTime, in NativeFileTime lastWriteTime);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (handle, creation, access, write) = args;
                return Call(ToPointer(handle), new NativeFileTime(creation), new NativeFileTime(access),
                    new NativeFileTime(write));
            };
        }
    }

    public partial class UnlockFile
    {
        public class Native : UnlockFile
        {
            [DllImport("kernel32.dll", EntryPoint = "UnlockFile", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, uint offsetLow, uint offsetHigh, uint countLow, uint countHigh);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long, long, long, long), bool> __Body__ => args => Call(ToPointer(args.Item1), ToDword(args.Item2), ToDword(args.Item3), ToDword(args.Item4), ToDword(args.Item5));
        }
    }

    public partial class UnlockFileEx
    {
        public class Native : UnlockFileEx
        {
            [DllImport("kernel32.dll", EntryPoint = "UnlockFileEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, uint reserved, uint lowLength, uint highLength, IntPtr overlapped);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var file = ToPointer(args.Item1);
                return SynchronousFileLocks.Run(file, ToDword(args.Item2), ToDword(args.Item3), overlap => Call(file, 0, ToDword(args.Item4), ToDword(args.Item5), overlap));
            };
        }
    }

    public partial class WofGetDriverVersion
    {
        public class Native : WofGetDriverVersion
        {
            [DllImport("wofutil.dll", EntryPoint = "WofGetDriverVersion", ExactSpelling = true)]
            private static extern int Call(IntPtr handle, uint provider, out uint version);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<(long, long), (long, long)> __Body__ => args =>
            {
                int status = Call(ToPointer(args.Item1), ToDword(args.Item2), out var version);
                return (status, version);
            };
        }
    }

    public partial class WofIsExternalFile
    {
        public class Native : WofIsExternalFile
        {
            [DllImport("wofutil.dll", EntryPoint = "WofIsExternalFile", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int Call(string path, out bool isExternal, out uint provider, IntPtr info, IntPtr infoLength);
            public Native(IOperationFactory m) : base(m) { }
            public override Func<string, (long, bool, long)> __Body__ => path =>
            {
                int status = Call(path, out var external, out var provider, IntPtr.Zero, IntPtr.Zero);
                return (status, external, provider);
            };
        }
    }

    public partial class WriteFile
    {
        public class Native : WriteFile
        {
            [DllImport("kernel32.dll", EntryPoint = "WriteFile", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, byte[] buffer, uint count, out uint written, IntPtr overlapped);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, IQArray<long>), (bool, long)> __Body__ => args =>
            {
                var (handle, bytes) = args;
                var data = bytes.Select(x => checked((byte)x)).ToArray();
                uint written;
                bool ok = Call(ToPointer(handle), data, (uint)data.Length, out written, IntPtr.Zero);
                return (ok, (long)written);
            };
        }
    }
}
