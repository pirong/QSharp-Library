namespace QSharp.Win32 {
    newtype DirectoryChange = (Action : Int, Name : String);

    newtype FileBasicInformation = (
        CreationTime : Int,
        LastAccessTime : Int,
        LastWriteTime : Int,
        ChangeTime : Int,
        Attributes : Int
    );

    newtype FileCreationOptions = (
        Attributes : Int,
        Flags : Int,
        SecurityQosFlags : Int,
        SecurityAttributes : Int,
        Template : Int
    );

    newtype FileFindData = (
        Name : String,
        AlternateName : String,
        Attributes : Int,
        Size : Int,
        CreationTime : Int,
        LastAccessTime : Int,
        LastWriteTime : Int
    );

    newtype FileStandardInformation = (
        AllocationSize : Int,
        EndOfFile : Int,
        NumberOfLinks : Int,
        DeletePending : Bool,
        IsDirectory : Bool
    );

    newtype VolumeInformation = (
        Name : String,
        SerialNumber : Int,
        MaximumComponentLength : Int,
        FileSystemFlags : Int,
        FileSystemName : String
    );

    operation AreFileApisANSI() : Bool { body intrinsic; }

    operation CheckNameLegalDOS8Dot3(name : String) : (Bool, Bool, Bool, Int[]) { body intrinsic; }

    operation CopyFile(source : String, destination : String, failIfExists : Bool) : Bool { body intrinsic; }

    operation CopyFile2(source : String, destination : String, progressCallback : Int, context : Int, cancelFlag : Int, flags : Int) : Int { body intrinsic; }

    operation CopyFileEx(source : String, destination : String, progressCallback : Int, context : Int, cancelFlag : Int, flags : Int) : Bool { body intrinsic; }

    operation CreateDirectory(path : String, securityAttributes : Int) : Bool { body intrinsic; }

    operation CreateDirectoryEx(template : String, path : String, securityAttributes : Int) : Bool { body intrinsic; }

    operation CreateFile(path : String, desiredAccess : Int, shareMode : Int, securityAttributes : Int, creationDisposition : Int, flags : Int, template : Int) : Int { body intrinsic; }

    operation CreateFile2(path : String, desiredAccess : Int, shareMode : Int, disposition : Int, options : FileCreationOptions) : Int { body intrinsic; }

    operation CreateFile3(path : String, desiredAccess : Int, shareMode : Int, disposition : Int, options : FileCreationOptions) : Int { body intrinsic; }

    operation CreateHardLink(newName : String, existingName : String, securityAttributes : Int) : Bool { body intrinsic; }

    operation CreateSymbolicLink(link : String, target : String, flags : Int) : Bool { body intrinsic; }

    operation DeleteFile(path : String) : Bool { body intrinsic; }

    operation DeleteFile2(path : String, flags : Int) : Bool { body intrinsic; }

    operation FindClose(searchHandle : Int) : Bool { body intrinsic; }

    operation FindFirstFileEx(pattern : String, infoLevel : Int, searchOp : Int, flags : Int) : (Int, FileFindData) { body intrinsic; }

    operation FindFirstFileNameW(path : String, capacity : Int) : (Int, Int, String) { body intrinsic; }

    operation FindFirstFileW(pattern : String) : (Int, FileFindData) { body intrinsic; }

    operation FindFirstStreamW(path : String) : (Int, Int, String) { body intrinsic; }

    operation FindNextFileNameW(handle : Int, capacity : Int) : (Bool, Int, String) { body intrinsic; }

    operation FindNextFileW(searchHandle : Int) : (Bool, FileFindData) { body intrinsic; }

    operation FindNextStreamW(handle : Int) : (Bool, Int, String) { body intrinsic; }

    operation FlushFileBuffers(handle : Int) : Bool { body intrinsic; }

    operation GetBinaryType(path : String) : (Bool, Int) { body intrinsic; }

    operation GetCompressedFileSize(path : String) : (Int, Int) { body intrinsic; }

    operation GetDiskFreeSpaceEx(path : String) : (Bool, Int, Int, Int) { body intrinsic; }

    operation GetDriveType(rootPath : String) : Int { body intrinsic; }

    operation GetFileAttributes(path : String) : Int { body intrinsic; }

    operation GetFileAttributesEx(path : String) : (Bool, Int, Int, Int, Int, Int) { body intrinsic; }

    operation GetFileInformationByHandle(handle : Int) : (Bool, Int, Int, Int, Int, Int) { body intrinsic; }

    operation GetFileInformationByHandleEx(handle : Int) : (Bool, FileBasicInformation) { body intrinsic; }

    operation GetFileSize(handle : Int) : (Int, Int) { body intrinsic; }

    operation GetFileSizeEx(handle : Int) : (Bool, Int) { body intrinsic; }

    operation GetFileStandardInformationByHandle(handle : Int) : (Bool, FileStandardInformation) { body intrinsic; }

    operation GetFileTime(handle : Int) : (Bool, Int, Int, Int) { body intrinsic; }

    operation GetFileType(handle : Int) : Int { body intrinsic; }

    operation GetFinalPathNameByHandle(handle : Int, capacity : Int, flags : Int) : (Int, String) { body intrinsic; }

    operation GetFullPathName(path : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetLogicalDrives() : Int { body intrinsic; }

    operation GetLongPathName(source : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetShortPathName(source : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetTempFileName(path : String, prefix : String, unique : Int) : (Int, String) { body intrinsic; }

    operation GetTempPath(capacity : Int) : (Int, String) { body intrinsic; }

    operation GetVolumeInformation(rootPath : String, nameCapacity : Int, fileSystemCapacity : Int) : (Bool, VolumeInformation) { body intrinsic; }

    operation GetVolumePathName(path : String, capacity : Int) : (Bool, String) { body intrinsic; }

    operation LockFile(handle : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation LockFileEx(handle : Int, flags : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation MoveFile(source : String, destination : String) : Bool { body intrinsic; }

    operation MoveFileEx(source : String, destination : String, flags : Int) : Bool { body intrinsic; }

    operation MoveFileWithProgress(source : String, destination : String, progressCallback : Int, context : Int, flags : Int) : Bool { body intrinsic; }

    operation ReadDirectoryChanges(handle : Int, capacity : Int, watchSubtree : Bool, filter : Int) : (Bool, DirectoryChange[]) { body intrinsic; }

    operation ReadFile(handle : Int, count : Int) : (Bool, Int[]) { body intrinsic; }

    operation RemoveDirectory(path : String) : Bool { body intrinsic; }

    operation ReOpenFile(handle : Int, desiredAccess : Int, shareMode : Int, flags : Int) : Int { body intrinsic; }

    operation ReplaceFile(target : String, replacement : String, backup : String, flags : Int) : Bool { body intrinsic; }

    operation SearchPath(directoryList : String, fileName : String, extension : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation SetEndOfFile(handle : Int) : Bool { body intrinsic; }

    operation SetFileApisToANSI() : Unit { body intrinsic; }

    operation SetFileApisToOEM() : Unit { body intrinsic; }

    operation SetFileAttributes(path : String, attributes : Int) : Bool { body intrinsic; }

    operation SetFileCompletionNotificationModes(handle : Int, flags : Int) : Bool { body intrinsic; }

    operation SetFileInformationByHandle(handle : Int, information : FileBasicInformation) : Bool { body intrinsic; }

    operation SetFilePointer(handle : Int, distance : Int, method : Int) : (Bool, Int) { body intrinsic; }

    operation SetFilePointerEx(handle : Int, distance : Int, method : Int) : (Bool, Int) { body intrinsic; }

    operation SetFileTime(handle : Int, creationTime : Int, lastAccessTime : Int, lastWriteTime : Int) : Bool { body intrinsic; }

    operation UnlockFile(handle : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation UnlockFileEx(handle : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation WofGetDriverVersion(handle : Int, provider : Int) : (Int, Int) { body intrinsic; }

    operation WofIsExternalFile(path : String) : (Int, Bool, Int) { body intrinsic; }

    operation WriteFile(handle : Int, bytes : Int[]) : (Bool, Int) { body intrinsic; }
}
