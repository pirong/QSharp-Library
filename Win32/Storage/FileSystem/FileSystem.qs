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

    // Native buffers, structures, output pointers, and callbacks use caller-owned addresses.

    operation AddUsersToEncryptedFile(path : String, certificates : Int) : Int { body intrinsic; }

    operation AreFileApisANSI() : Bool { body intrinsic; }

    operation CheckNameLegalDOS8Dot3(name : String) : (Bool, Bool, Bool, Int[]) { body intrinsic; }

    operation CloseEncryptedFileRaw(context : Int) : Unit { body intrinsic; }

    operation CopyFile(source : String, destination : String, failIfExists : Bool) : Bool { body intrinsic; }

    operation CopyFile2(source : String, destination : String, progressCallback : Int, context : Int, cancelFlag : Int, flags : Int) : Int { body intrinsic; }

    operation CopyFileEx(source : String, destination : String, progressCallback : Int, context : Int, cancelFlag : Int, flags : Int) : Bool { body intrinsic; }

    operation CopyFileTransacted(source : String, destination : String, progressCallback : Int, context : Int, cancelFlag : Int,
        copyFlags : Int, transaction : Int) : Bool { body intrinsic; }

    operation CreateDirectory(path : String, securityAttributes : Int) : Bool { body intrinsic; }

    operation CreateDirectoryEx(template : String, path : String, securityAttributes : Int) : Bool { body intrinsic; }

    operation CreateFile(path : String, desiredAccess : Int, shareMode : Int, securityAttributes : Int, creationDisposition : Int, flags : Int, template : Int) : Int { body intrinsic; }

    operation CreateFile2(path : String, desiredAccess : Int, shareMode : Int, disposition : Int, options : FileCreationOptions) : Int { body intrinsic; }

    operation CreateFile3(path : String, desiredAccess : Int, shareMode : Int, disposition : Int, options : FileCreationOptions) : Int { body intrinsic; }

    operation CreateFileTransacted(path : String, desiredAccess : Int, shareMode : Int, securityAttributes : Int, creationDisposition : Int,
        flags : Int, template : Int, transaction : Int, miniVersion : Int, extendedParameter : Int) : Int { body intrinsic; }

    operation CreateHardLink(newName : String, existingName : String, securityAttributes : Int) : Bool { body intrinsic; }

    operation CreateHardLinkTransacted(newName : String, existingName : String, securityAttributes : Int, transaction : Int) : Bool { body intrinsic; }

    operation CreateSymbolicLink(link : String, target : String, flags : Int) : Bool { body intrinsic; }

    operation CreateSymbolicLinkTransacted(link : String, target : String, flags : Int, transaction : Int) : Bool { body intrinsic; }

    operation DecryptFile(path : String, reserved : Int) : Bool { body intrinsic; }

    operation DeleteFile(path : String) : Bool { body intrinsic; }

    operation DeleteFile2(path : String, flags : Int) : Bool { body intrinsic; }

    operation DeleteFileTransacted(path : String, transaction : Int) : Bool { body intrinsic; }

    operation DuplicateEncryptionInfoFile(source : String, destination : String, creationDisposition : Int, attributes : Int, securityAttributes : Int) : Int { body intrinsic; }

    operation EncryptFile(path : String) : Bool { body intrinsic; }

    operation EncryptionDisable(directory : String, disable : Bool) : Bool { body intrinsic; }

    operation FileEncryptionStatus(path : String) : (Bool, Int) { body intrinsic; }

    operation FindClose(searchHandle : Int) : Bool { body intrinsic; }

    operation FindFirstFileEx(pattern : String, infoLevel : Int, searchOp : Int, flags : Int) : (Int, FileFindData) { body intrinsic; }

    operation FindFirstFileNameTransactedW(path : String, flags : Int, nameLength : Int, linkName : Int, transaction : Int) : Int { body intrinsic; }

    operation FindFirstFileNameW(path : String, capacity : Int) : (Int, Int, String) { body intrinsic; }

    operation FindFirstFileTransacted(path : String, infoLevel : Int, findData : Int, searchOperation : Int, searchFilter : Int, flags : Int,
        transaction : Int) : Int { body intrinsic; }

    operation FindFirstFileW(pattern : String) : (Int, FileFindData) { body intrinsic; }

    operation FindFirstStreamTransactedW(path : String, infoLevel : Int, streamData : Int, flags : Int, transaction : Int) : Int { body intrinsic; }

    operation FindFirstStreamW(path : String) : (Int, Int, String) { body intrinsic; }

    operation FindNextFileNameW(handle : Int, capacity : Int) : (Bool, Int, String) { body intrinsic; }

    operation FindNextFileW(searchHandle : Int) : (Bool, FileFindData) { body intrinsic; }

    operation FindNextStreamW(handle : Int) : (Bool, Int, String) { body intrinsic; }

    operation FlushFileBuffers(handle : Int) : Bool { body intrinsic; }

    operation FreeEncryptionCertificateHashList(users : Int) : Unit { body intrinsic; }

    operation GetBinaryType(path : String) : (Bool, Int) { body intrinsic; }

    operation GetCompressedFileSize(path : String) : (Int, Int) { body intrinsic; }

    operation GetCompressedFileSizeTransacted(path : String, fileSizeHigh : Int, transaction : Int) : Int { body intrinsic; }

    operation GetDiskFreeSpaceEx(path : String) : (Bool, Int, Int, Int) { body intrinsic; }

    operation GetDriveType(rootPath : String) : Int { body intrinsic; }

    operation GetExpandedName(source : String, buffer : Int) : Int { body intrinsic; }

    operation GetFileAttributes(path : String) : Int { body intrinsic; }

    operation GetFileAttributesEx(path : String) : (Bool, Int, Int, Int, Int, Int) { body intrinsic; }

    operation GetFileAttributesTransacted(path : String, infoLevel : Int, fileInformation : Int, transaction : Int) : Bool { body intrinsic; }

    operation GetFileBandwidthReservation(file : Int, periodMilliseconds : Int, bytesPerPeriod : Int, discardable : Int, transferSize : Int,
        outstandingRequests : Int) : Bool { body intrinsic; }

    operation GetFileInformationByHandle(handle : Int) : (Bool, Int, Int, Int, Int, Int) { body intrinsic; }

    operation GetFileInformationByHandleEx(handle : Int) : (Bool, FileBasicInformation) { body intrinsic; }

    operation GetFileSize(handle : Int) : (Int, Int) { body intrinsic; }

    operation GetFileSizeEx(handle : Int) : (Bool, Int) { body intrinsic; }

    operation GetFileStandardInformationByHandle(handle : Int) : (Bool, FileStandardInformation) { body intrinsic; }

    operation GetFileTime(handle : Int) : (Bool, Int, Int, Int) { body intrinsic; }

    operation GetFileType(handle : Int) : Int { body intrinsic; }

    operation GetFinalPathNameByHandle(handle : Int, capacity : Int, flags : Int) : (Int, String) { body intrinsic; }

    operation GetFullPathName(path : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetFullPathNameTransacted(path : String, bufferLength : Int, buffer : Int, filePart : Int, transaction : Int) : Int { body intrinsic; }

    operation GetLogicalDrives() : Int { body intrinsic; }

    operation GetLongPathName(source : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetLongPathNameTransacted(shortPath : String, longPath : Int, bufferLength : Int, transaction : Int) : Int { body intrinsic; }

    operation GetShortPathName(source : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetTempFileName(path : String, prefix : String, unique : Int) : (Int, String) { body intrinsic; }

    operation GetTempPath(capacity : Int) : (Int, String) { body intrinsic; }

    operation GetVolumeInformation(rootPath : String, nameCapacity : Int, fileSystemCapacity : Int) : (Bool, VolumeInformation) { body intrinsic; }

    operation GetVolumePathName(path : String, capacity : Int) : (Bool, String) { body intrinsic; }

    operation LockFile(handle : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation LockFileEx(handle : Int, flags : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation LZClose(file : Int) : Unit { body intrinsic; }

    operation LZCopy(source : Int, destination : Int) : Int { body intrinsic; }

    operation LZInit(file : Int) : Int { body intrinsic; }

    operation LZOpenFile(path : String, reopenBuffer : Int, style : Int) : Int { body intrinsic; }

    operation LZRead(file : Int, buffer : Int, bytesToRead : Int) : Int { body intrinsic; }

    operation LZSeek(file : Int, offset : Int, origin : Int) : Int { body intrinsic; }

    operation MoveFile(source : String, destination : String) : Bool { body intrinsic; }

    operation MoveFileEx(source : String, destination : String, flags : Int) : Bool { body intrinsic; }

    operation MoveFileTransacted(source : String, destination : String, progressCallback : Int, context : Int, flags : Int, transaction : Int) : Bool { body intrinsic; }

    operation MoveFileWithProgress(source : String, destination : String, progressCallback : Int, context : Int, flags : Int) : Bool { body intrinsic; }

    operation OpenEncryptedFileRaw(path : String, flags : Int, context : Int) : Int { body intrinsic; }

    operation OpenFile(path : String, reopenBuffer : Int, style : Int) : Int { body intrinsic; }

    operation OpenFileById(volumeHint : Int, fileId : Int, desiredAccess : Int, shareMode : Int, securityAttributes : Int, flags : Int) : Int { body intrinsic; }

    operation QueryRecoveryAgentsOnEncryptedFile(path : String, recoveryAgents : Int) : Int { body intrinsic; }

    operation QueryUsersOnEncryptedFile(path : String, users : Int) : Int { body intrinsic; }

    operation ReadDirectoryChanges(handle : Int, capacity : Int, watchSubtree : Bool, filter : Int) : (Bool, DirectoryChange[]) { body intrinsic; }

    operation ReadEncryptedFileRaw(exportCallback : Int, callbackContext : Int, context : Int) : Int { body intrinsic; }

    operation ReadFile(handle : Int, count : Int) : (Bool, Int[]) { body intrinsic; }

    operation ReadFileEx(file : Int, buffer : Int, bytesToRead : Int, overlapped : Int, completionCallback : Int) : Bool { body intrinsic; }

    operation ReadFileScatter(file : Int, segments : Int, bytesToRead : Int, reserved : Int, overlapped : Int) : Bool { body intrinsic; }

    operation RemoveDirectory(path : String) : Bool { body intrinsic; }

    operation RemoveUsersFromEncryptedFile(path : String, users : Int) : Int { body intrinsic; }

    operation ReOpenFile(handle : Int, desiredAccess : Int, shareMode : Int, flags : Int) : Int { body intrinsic; }

    operation ReplaceFile(target : String, replacement : String, backup : String, flags : Int) : Bool { body intrinsic; }

    operation SearchPath(directoryList : String, fileName : String, extension : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation SetEndOfFile(handle : Int) : Bool { body intrinsic; }

    operation SetFileApisToANSI() : Unit { body intrinsic; }

    operation SetFileApisToOEM() : Unit { body intrinsic; }

    operation SetFileAttributes(path : String, attributes : Int) : Bool { body intrinsic; }

    operation SetFileAttributesTransacted(path : String, attributes : Int, transaction : Int) : Bool { body intrinsic; }

    operation SetFileBandwidthReservation(file : Int, periodMilliseconds : Int, bytesPerPeriod : Int, discardable : Bool, transferSize : Int,
        outstandingRequests : Int) : Bool { body intrinsic; }

    operation SetFileCompletionNotificationModes(handle : Int, flags : Int) : Bool { body intrinsic; }

    operation SetFileInformationByHandle(handle : Int, information : FileBasicInformation) : Bool { body intrinsic; }

    operation SetFileIoOverlappedRange(file : Int, rangeStart : Int, length : Int) : Bool { body intrinsic; }

    operation SetFilePointer(handle : Int, distance : Int, method : Int) : (Bool, Int) { body intrinsic; }

    operation SetFilePointerEx(handle : Int, distance : Int, method : Int) : (Bool, Int) { body intrinsic; }

    operation SetFileShortName(file : Int, shortName : String) : Bool { body intrinsic; }

    operation SetFileTime(handle : Int, creationTime : Int, lastAccessTime : Int, lastWriteTime : Int) : Bool { body intrinsic; }

    operation SetFileValidData(file : Int, validDataLength : Int) : Bool { body intrinsic; }

    operation SetSearchPathMode(flags : Int) : Bool { body intrinsic; }

    operation SetUserFileEncryptionKey(certificate : Int) : Int { body intrinsic; }

    operation UnlockFile(handle : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation UnlockFileEx(handle : Int, offsetLow : Int, offsetHigh : Int, countLow : Int, countHigh : Int) : Bool { body intrinsic; }

    operation WofEnumEntries(volume : String, provider : Int, callback : Int, context : Int) : Int { body intrinsic; }

    operation WofFileEnumFiles(volume : String, algorithm : Int, callback : Int, context : Int) : Int { body intrinsic; }

    operation WofGetDriverVersion(handle : Int, provider : Int) : (Int, Int) { body intrinsic; }

    operation WofIsExternalFile(path : String) : (Int, Bool, Int) { body intrinsic; }

    operation WofSetFileDataLocation(file : Int, provider : Int, externalFileInfo : Int, length : Int) : Int { body intrinsic; }

    operation WofShouldCompressBinaries(volume : String, algorithm : Int) : Bool { body intrinsic; }

    operation WofWimAddEntry(volume : String, wimPath : String, wimType : Int, wimIndex : Int, dataSourceId : Int) : Int { body intrinsic; }

    operation WofWimEnumFiles(volume : String, dataSourceId : Int, callback : Int, context : Int) : Int { body intrinsic; }

    operation WofWimRemoveEntry(volume : String, dataSourceId : Int) : Int { body intrinsic; }

    operation WofWimSuspendEntry(volume : String, dataSourceId : Int) : Int { body intrinsic; }

    operation WofWimUpdateEntry(volume : String, dataSourceId : Int, newWimPath : String) : Int { body intrinsic; }

    operation Wow64DisableWow64FsRedirection(oldValue : Int) : Bool { body intrinsic; }

    operation Wow64EnableWow64FsRedirection(enable : Bool) : Bool { body intrinsic; }

    operation Wow64RevertWow64FsRedirection(oldValue : Int) : Bool { body intrinsic; }

    operation WriteEncryptedFileRaw(importCallback : Int, callbackContext : Int, context : Int) : Int { body intrinsic; }

    operation WriteFile(handle : Int, bytes : Int[]) : (Bool, Int) { body intrinsic; }

    operation WriteFileEx(file : Int, buffer : Int, bytesToWrite : Int, overlapped : Int, completionCallback : Int) : Bool { body intrinsic; }

    operation WriteFileGather(file : Int, segments : Int, bytesToWrite : Int, reserved : Int, overlapped : Int) : Bool { body intrinsic; }
}
