namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyDirectoryTemplateAndMove(root : String) : Unit {
        let template = root + "\\template";
        let destination = root + "\\destination";
        let source = root + "\\source.bin";
        let moved = destination + "\\moved.bin";

        Require(CreateDirectory(template, 0), "CreateDirectory should create the template.");
        Require(CreateDirectoryEx(template, destination, 0), "CreateDirectoryEx should create a directory from the template.");
        let repeated = CreateDirectoryEx(template, destination, 0);
        let repeatError = GetLastError();
        Require(not repeated and repeatError == 183, "CreateDirectoryEx should report an existing destination.");

        let file = CreateFile(source, 0x40000000, 0, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the source to move.");
        let (written, count) = WriteFile(file, [31, 32, 33]);
        let closed = CloseHandle(file);
        Require(written and count == 3 and closed, "The source should contain the test bytes before moving.");

        Require(MoveFileWithProgress(source, moved, 0, 0, 0), "MoveFileWithProgress should move the source into the new directory.");
        let sourceAttributes = GetFileAttributes(source);
        let sourceError = GetLastError();
        Require(sourceAttributes == 0xFFFFFFFF and sourceError == 2, "The source path should no longer exist.");

        let target = CreateFile(moved, 0x80000000, 1, 0, 3, 0x80, 0);
        Require(target != -1, "The moved file should open at its new path.");
        let (read, bytes) = ReadFile(target, 8);
        let targetClosed = CloseHandle(target);
        Require(read and targetClosed and Length(bytes) == 3, "The moved file should contain the three original bytes.");
        Require(bytes[0] == 31 and bytes[1] == 32 and bytes[2] == 33, "Moving should preserve the file contents.");
    }

    operation VerifyDirectoryChanges(root : String, expectedNames : String[]) : Unit {
        let listDirectory = 1;
        let backupSemantics = 0x02000000;
        let directory = CreateFile(root, listDirectory, 7, 0, 3, backupSemantics, 0);
        Require(directory != -1, "CreateFile should open the directory for change notifications.");
        let notifyFileName = 1;
        let (ok, changes) = ReadDirectoryChanges(directory, 4096, false, notifyFileName);
        let changeError = GetLastError();
        let closed = CloseHandle(directory);
        Require(ok and closed, $"The directory read should succeed and the handle should close. Read error {changeError}.");

        mutable matched = false;
        for change in changes {
            for name in expectedNames {
                if change::Action == 1 and change::Name == name {
                    set matched = true;
                }
            }
        }
        Require(matched, "ReadDirectoryChanges should report the added file and its relative name.");

        let (invalid, invalidChanges) = ReadDirectoryChanges(0, 4096, false, notifyFileName);
        let invalidError = GetLastError();
        Require(not invalid and Length(invalidChanges) == 0 and invalidError == 6,
            "An invalid directory handle should report ERROR_INVALID_HANDLE and return no changes.");
    }

    operation VerifyExtendedFileAttributes(root : String) : Unit {
        let path = root + "\\attribute-test.bin";
        let handle = CreateFile(path, 0x40000000, 3, 0, 1, 0x80, 0);
        Require(handle != -1, "CreateFile should create the attribute file.");
        let (written, count) = WriteFile(handle, [1, 2, 3, 4]);
        Require(written and count == 4, "WriteFile should populate the attribute file.");
        Require(CloseHandle(handle), "CloseHandle should close the attribute file.");
        let (ok, attributes, creation, _, writeTime, size) = GetFileAttributesEx(path);
        Require(ok and attributes != 0xFFFFFFFF and size == 4, "GetFileAttributesEx should return attributes and size.");
        Require(creation > 0 and writeTime > 0, "GetFileAttributesEx should return timestamps.");
        Require(DeleteFile(path), "DeleteFile should delete the attribute file.");
        let (missing, _, _, _, _, _) = GetFileAttributesEx(path);
        Require(not missing, "GetFileAttributesEx should fail for a missing file.");
    }

    operation VerifyExtendedFileManagement(root : String) : Unit {
        let source = root + "\\extended-source.bin";
        let moved = root + "\\extended-moved.bin";
        let linked = root + "\\extended-linked.bin";
        let handle = CreateFile(source, 0xC0000000, 3, 0, 1, 0x80, 0);
        Require(handle != -1, "CreateFile should create the extended test file.");
        let (writtenOk, written) = WriteFile(handle, [1, 2, 3]);
        Require(writtenOk and written == 3, "WriteFile should populate the file.");
        Require(LockFile(handle, 0, 0, 3, 0), "LockFile should lock the byte range.");
        Require(UnlockFile(handle, 0, 0, 3, 0), "UnlockFile should unlock the byte range.");
        let reopened = ReOpenFile(handle, 0x80000000, 3, 0);
        Require(reopened != -1, "ReOpenFile should open a second handle.");
        let (sizeOk, size) = GetFileSizeEx(reopened);
        Require(sizeOk and size == 3, "ReOpenFile should reference the same file.");
        Require(CloseHandle(reopened), "The reopened handle should close.");
        Require(CloseHandle(handle), "The original handle should close.");
        Require(MoveFile(source, moved), "MoveFile should rename the file.");
        Require(CreateHardLink(linked, moved, 0), "CreateHardLink should link the file.");
        Require(GetFileAttributes(linked) != 0xFFFFFFFF, "The new hard link should exist.");
        let _ = AreFileApisANSI();
        Require(DeleteFile(linked), "The link should be removable.");
        Require(DeleteFile(moved), "The moved file should be removable.");
    }

    operation VerifyExtendedFileMetadata(root : String, executable : String) : Unit {
        let path = root + "\\metadata-example.bin";
        let handle = CreateFile(path, 0xC0000000, 3, 0, 1, 0x80, 0);
        Require(handle != -1, "CreateFile should create the metadata file.");
        let (ok, count) = WriteFile(handle, [1, 2, 3]);
        Require(ok and count == 3, "WriteFile should populate the metadata file.");
        let (low, high) = GetFileSize(handle);
        Require(low == 3 and high == 0, "GetFileSize should return both size words.");
        let (length, finalPath) = GetFinalPathNameByHandle(handle, 32768, 0);
        Require(length > 0 and finalPath != "", "GetFinalPathNameByHandle should return a path.");
        let (needed, shortBuffer) = GetFinalPathNameByHandle(handle, 1, 0);
        Require(needed > 1 and shortBuffer == "", "GetFinalPathNameByHandle should report required capacity.");
        Require(CloseHandle(handle), "CloseHandle should close the metadata file.");
        let (compressedLow, compressedHigh) = GetCompressedFileSize(path);
        Require(compressedLow != 0xFFFFFFFF and compressedHigh == 0, "GetCompressedFileSize should inspect the file.");
        let (longLength, longPath) = GetLongPathName("metadata-example.bin", 32768);
        let longPathError = GetLastError();
        Require(longLength > 0 and longPath == "metadata-example.bin", $"GetLongPathName should resolve the file. Error {longPathError}.");
        let (shortLength, shortPath) = GetShortPathName("metadata-example.bin", 32768);
        if shortLength > 0 {
            Require(shortPath != "", "GetShortPathName should return its path on success.");
        }
        let (binaryOk, _) = GetBinaryType(path);
        Require(not binaryOk, "A data file should not be identified as an executable.");
        let (executableOk, binaryType) = GetBinaryType(executable);
        Require(executableOk and (binaryType == 0 or binaryType == 6), "GetBinaryType should identify the test executable.");
        Require(DeleteFile(path), "DeleteFile should remove the metadata file.");
    }

    operation VerifyExtendedFileSearchAndLocks(root : String) : Unit {
        let path = root + "\\search-and-lock.bin";
        let file = CreateFile(path, 0xC0000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create a file for the search and lock test.");
        Require(LockFileEx(file, 3, 0, 0, 3, 0), "LockFileEx should acquire an exclusive nonblocking lock.");
        Require(UnlockFileEx(file, 0, 0, 3, 0), "UnlockFileEx should release the lock.");
        Require(CloseHandle(file), "CloseHandle should close the file.");
        let (search, data) = FindFirstFileEx(path, 1, 0, 0);
        Require(search != -1 and data::Name == "search-and-lock.bin", "FindFirstFileEx should return the file.");
        Require(FindClose(search), "FindClose should close the search.");
        Require(DeleteFile(path), "DeleteFile should delete the file.");
    }

    operation VerifyExtendedFileStreams(root : String) : Unit {
        let path = root + "\\streams.bin";
        let file = CreateFile(path, 0x40000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the stream test file.");
        let (ok, count) = WriteFile(file, [1, 2, 3]);
        Require(ok and count == 3, "WriteFile should populate the default stream.");
        Require(CloseHandle(file), "CloseHandle should close the stream test file.");
        let (search, size, name) = FindFirstStreamW(path);
        if search != -1 {
            Require(size == 3 and name == "::$DATA", "FindFirstStreamW should return the default data stream.");
            let (next, _, _) = FindNextStreamW(search);
            let endError = GetLastError();
            let closed = FindClose(search);
            Require(not next and endError == 38, "A new file should have only its default stream.");
            Require(closed, "FindClose should close the stream search.");
        } else {
            // A filesystem may not support stream enumeration; still exercise FindNextStreamW safely.
            let (next, _, _) = FindNextStreamW(-1);
            Require(not next, "FindNextStreamW should reject an invalid search handle.");
        }
        Require(DeleteFile(path), "DeleteFile should delete the stream test file.");
    }

    operation VerifyExtendedHandleInformation(root : String) : Unit {
        let path = root + "\\handle-info.bin";
        let file = CreateFile(path, 0xC0000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the handle information file.");
        let (written, count) = WriteFile(file, [1, 2]);
        Require(written and count == 2, "WriteFile should populate the file.");
        let (ok, _, _, links, _, size) = GetFileInformationByHandle(file);
        Require(ok and links >= 1 and size == 2, "GetFileInformationByHandle should report links and size.");
        Require(CloseHandle(file), "CloseHandle should close the file.");
        let (invalid, _, _, _, _, _) = GetFileInformationByHandle(-1);
        Require(not invalid, "GetFileInformationByHandle should reject an invalid handle.");
        Require(DeleteFile(path), "DeleteFile should delete the file.");
    }

    operation VerifyTypedHandleInformation(root : String) : Unit {
        let path = root + "\\typed-handle-info.bin";
        let file = CreateFile(path, 0xC0000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the typed handle information file.");

        let (written, count) = WriteFile(file, [1, 2, 3]);
        let (initialOk, initial) = GetFileInformationByHandleEx(file);
        let hidden = 0x2;
        let updated = SetFileInformationByHandle(file, FileBasicInformation(0, 0, 0, 0, hidden));
        let (updatedOk, basic) = GetFileInformationByHandleEx(file);
        let (standardOk, standard) = GetFileStandardInformationByHandle(file);
        let closed = CloseHandle(file);

        Require(written and count == 3, "WriteFile should populate the test file.");
        Require(initialOk and initial::CreationTime > 0 and (initial::Attributes &&& hidden) == 0,
            "FileBasicInfo should report the initial timestamps and attributes.");
        Require(updated and updatedOk and (basic::Attributes &&& hidden) != 0
            and basic::CreationTime == initial::CreationTime,
            "SetFileInformationByHandle should change attributes and preserve the creation time.");
        Require(standardOk and standard::EndOfFile == 3 and standard::NumberOfLinks == 1
            and not standard::DeletePending and not standard::IsDirectory,
            "FileStandardInfo should describe a regular three-byte file with one link.");
        Require(closed, "CloseHandle should close the test file.");

        let backupSemantics = 0x02000000;
        let directory = CreateFile(root, 0x80, 7, 0, 3, backupSemantics, 0);
        Require(directory != -1, "CreateFile should open the test directory.");
        let (directoryOk, directoryInformation) = GetFileStandardInformationByHandle(directory);
        let closedDirectory = CloseHandle(directory);
        Require(directoryOk and directoryInformation::IsDirectory and not directoryInformation::DeletePending,
            "FileStandardInfo should identify an open directory.");
        Require(closedDirectory, "CloseHandle should close the test directory.");

        let (invalidBasic, _) = GetFileInformationByHandleEx(0);
        let (invalidStandard, _) = GetFileStandardInformationByHandle(0);
        let invalidSet = SetFileInformationByHandle(0, FileBasicInformation(0, 0, 0, 0, hidden));
        Require(not invalidBasic and not invalidStandard and not invalidSet,
            "The typed file information operations should reject a null handle.");
    }

    operation VerifyExtendedHardLinkEnumeration(root : String) : Unit {
        let path = root + "\\hardlink-source.bin";
        let link = root + "\\hardlink-second.bin";
        let file = CreateFile(path, 0x40000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create a file for link enumeration.");
        Require(CloseHandle(file), "CloseHandle should close the file.");
        let linked = CreateHardLink(link, path, 0);
        let (search, _, firstName) = FindFirstFileNameW(path, 32768);
        if search != -1 {
            Require(firstName != "", "FindFirstFileNameW should return a name.");
            let (next, _, nextName) = FindNextFileNameW(search, 32768);
            if linked {
                Require(next and nextName != "" and nextName != firstName, "FindNextFileNameW should return the second link.");
            }
            Require(FindClose(search), "FindClose should close the link enumeration.");
        } else {
            let (next, _, _) = FindNextFileNameW(-1, 32768);
            Require(not next, "FindNextFileNameW should reject an invalid handle.");
        }
        if linked { Require(DeleteFile(link), "DeleteFile should delete the hard link."); }
        Require(DeleteFile(path), "DeleteFile should delete the source.");
    }

    operation VerifyExtendedSymbolicLinks(root : String) : Unit {
        let path = root + "\\symbolic-target.bin";
        let link = root + "\\symbolic-link.bin";
        let file = CreateFile(path, 0x40000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the symbolic-link target.");
        Require(CloseHandle(file), "CloseHandle should close the symbolic-link target.");
        let created = CreateSymbolicLink(link, path, 2);
        if created {
            let attributes = GetFileAttributes(link);
            Require(attributes != 0xFFFFFFFF and (attributes &&& 0x400) != 0, "The symbolic link should have the reparse-point attribute.");
            Require(DeleteFile(link), "DeleteFile should delete the symbolic link.");
        } else {
            let error = GetLastError();
            Require(error == 1314 or error == 5 or error == 50,
                $"The symbolic link should fail only when unsupported or disallowed. Windows error {error}.");
        }
        Require(DeleteFile(path), "DeleteFile should delete the target.");
    }

    operation VerifyFileEncryptionStatus(root : String) : Unit {
        let missing = root + "\\missing-Ω.txt";
        let (success, _) = FileEncryptionStatus(missing);
        let error = GetLastError();
        Require(not success and error == 2, "FileEncryptionStatus should report a missing file.");

        let file = CreateFile(missing, 0, 7, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the encryption status test file.");
        let closed = CloseHandle(file);
        let (exists, status) = FileEncryptionStatus(missing);
        let removed = DeleteFile(missing);
        Require(closed and removed, "The encryption status test should clean up its file.");
        Require(exists and status >= 0 and status <= 9, "FileEncryptionStatus should return the file's encryption status.");
    }

    operation VerifyExtendedWofQueries(root : String) : Unit {
        let path = root + "\\wof-query.bin";
        let file = CreateFile(path, 0xC0000000, 7, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the WOF query file.");
        let (written, count) = WriteFile(file, [1, 2, 3]);
        Require(written and count == 3, "WriteFile should populate the WOF query file.");
        let (status, external, _) = WofIsExternalFile(path);
        if status >= 0 { Require(not external, "A new ordinary file should not be externally backed."); }
        let (versionStatus, _) = WofGetDriverVersion(file, 2);
        let (invalidStatus, _) = WofGetDriverVersion(-1, 2);
        Require(invalidStatus < 0, "WofGetDriverVersion should fail for an invalid handle.");
        if versionStatus >= 0 { Require(status >= 0, "A supported WOF driver should permit inspection of the file."); }
        Require(CloseHandle(file), "CloseHandle should close the WOF query file.");
        Require(DeleteFile(path), "DeleteFile should remove the WOF query file.");
    }

    operation VerifyFileCopyAndReplace(directory : String) : Unit {
        let source = directory + "\\source.bin";
        let copy = directory + "\\copy.bin";
        let replacement = directory + "\\replacement.bin";
        let target = directory + "\\target.bin";
        let backup = directory + "\\backup.bin";

        let (found, resolved) = SearchPath(directory, "source", ".bin", 32768);
        Require(found > 0 and resolved == source, "SearchPath should resolve the name within the supplied directory.");
        let (needed, shortResult) = SearchPath(directory, "source", ".bin", 1);
        Require(needed > 1 and shortResult == "", "SearchPath should report the required capacity.");
        Require(CopyFileEx(source, copy, 0, 0, 0, 1), "CopyFileEx should copy without a callback.");
        Require(CopyFile2(source, replacement, 0, 0, 0, 1) == 0, "CopyFile2 should return S_OK.");
        Require(CopyFile2(source, replacement, 0, 0, 0, 1) < 0, "CopyFile2 should return a failed HRESULT if the destination exists.");
        Require(ReplaceFile(target, replacement, backup, 0), "ReplaceFile should replace the target and keep a backup.");
    }

    operation VerifyFileOpenOptions(directory : String) : Unit {
        let path = directory + "\\file-options.bin";
        let options = FileCreationOptions(0x80, 0, 0, 0, 0);
        let created = CreateFile2(path, 0xC0000000, 1, 1, options);
        Require(created != -1, "CreateFile2 should create a file with extended options.");
        let (writeOk, written) = WriteFile(created, [1, 2, 3]);
        let (seekOk, position) = SetFilePointer(created, 0xFFFFFFFF, 0);
        let (seekWideOk, widePosition) = SetFilePointer(created, 0x100000002, 0);
        let closed = CloseHandle(created);
        Require(closed, "CloseHandle should close the CreateFile2 handle.");
        Require(writeOk and written == 3, "The CreateFile2 handle should support writes.");
        Require(seekOk and position == 0xFFFFFFFF, "SetFilePointer should distinguish a valid low word from failure.");
        Require(seekWideOk and widePosition == 0x100000002, "SetFilePointer should preserve the high word.");

        let opened = CreateFile3(path, 0x80000000, 1, 3, options);
        Require(opened != -1, "CreateFile3 should open the file with extended options.");
        let (readOk, bytes) = ReadFile(opened, 3);
        Require(CloseHandle(opened), "CloseHandle should close the CreateFile3 handle.");
        Require(readOk and Length(bytes) == 3, "The CreateFile3 handle should support reads.");
        Require(bytes[0] == 1 and bytes[1] == 2 and bytes[2] == 3, "CreateFile3 should open the file written by CreateFile2.");

        Require(DeleteFile2(path, 0), "DeleteFile2 should delete the closed file.");
        let removedAgain = DeleteFile2(path, 0);
        let deleteError = GetLastError();
        Require(not removedAgain and deleteError == 2, "DeleteFile2 should report ERROR_FILE_NOT_FOUND on a second delete.");
    }

    operation VerifyFileEncoding() : Unit {
        let initialAnsi = AreFileApisANSI();
        SetFileApisToOEM();
        let afterOem = AreFileApisANSI();
        SetFileApisToANSI();
        let afterAnsi = AreFileApisANSI();
        if not initialAnsi {
            SetFileApisToOEM();
        }
        Require(not afterOem and afterAnsi, "The file API code page should switch between OEM and ANSI.");
        Require(AreFileApisANSI() == initialAnsi, "The original file API code page should be restored.");

        let (shortOk, legal, spaces, bytes) = CheckNameLegalDOS8Dot3("DATA.BIN");
        Require(shortOk and legal and not spaces and Length(bytes) == 8, "DATA.BIN should be a legal 8.3 name.");
        Require(bytes[0] == 68 and bytes[4] == 46, "The legal name should be returned as OEM bytes.");
        let (longOk, longLegal, _, _) = CheckNameLegalDOS8Dot3("experimental-measurements.bin");
        Require(longOk and not longLegal, "A long base name should be rejected as an 8.3 name.");
    }

    operation VerifyFileEnumeration(directory : String) : Unit {
        let (searchHandle, firstEntry) = FindFirstFileW(directory + "\\*.bin");
        if searchHandle == -1 {
            let error = GetLastError();
            fail $"FindFirstFileW failed with error {error}.";
        }

        let (foundSecond, secondEntry) = FindNextFileW(searchHandle);
        let (foundThird, _) = FindNextFileW(searchHandle);
        let endError = GetLastError();
        let closed = FindClose(searchHandle);
        Require(closed, "FindClose should release the search handle.");
        Require(foundSecond, "FindNextFileW should find the second matching file.");
        Require(not foundThird and endError == 18, "The search should end with ERROR_NO_MORE_FILES.");

        let firstName = firstEntry::Name;
        let secondName = secondEntry::Name;
        Require(
            (firstName == "café.bin" and secondName == "量子.bin") or
            (firstName == "量子.bin" and secondName == "café.bin"),
            "Enumeration should return both Unicode names and exclude other extensions."
        );
        Require(firstEntry::Size == (firstName == "café.bin" ? 3 | 5), "The first entry should report its file size.");
        Require(secondEntry::Size == (secondName == "café.bin" ? 3 | 5), "The second entry should report its file size.");
        Require(firstEntry::LastWriteTime > 0 and secondEntry::LastWriteTime > 0, "Entries should include a FILETIME.");
        Require((firstEntry::Attributes &&& 0x10) == 0, "A regular file should lack the directory attribute.");

        let (missingHandle, _) = FindFirstFileW(directory + "\\*.missing");
        let missingError = GetLastError();
        if missingHandle != -1 {
            let _ = FindClose(missingHandle);
            fail "An unmatched pattern should return INVALID_HANDLE_VALUE.";
        }
        Require(missingError == 2, "An unmatched pattern should report ERROR_FILE_NOT_FOUND.");
    }

    operation OpenBinaryFile(path : String) : Int {
        let genericReadWrite = 0xC0000000;
        let createNew = 1;
        let fileAttributeNormal = 0x80;
        let handle = CreateFile(path, genericReadWrite, 0, 0, createNew, fileAttributeNormal, 0);
        if handle == -1 {
            let error = GetLastError();
            fail $"CreateFile failed with error {error}.";
        }
        return handle;
    }

    operation VerifyBinaryFile(handle : Int) : Unit {
        let expected = [0, 1, 127, 128, 255];
        let (writeOk, written) = WriteFile(handle, expected);
        Require(writeOk and written == Length(expected), "WriteFile should write every byte.");
        Require(FlushFileBuffers(handle), "FlushFileBuffers should flush the file.");
        Require(GetFileType(handle) == 1, "GetFileType should identify a disk file.");

        let (sizeOk, size) = GetFileSizeEx(handle);
        Require(sizeOk and size == Length(expected), "GetFileSizeEx should report the bytes written.");
        let (seekOk, position) = SetFilePointerEx(handle, 0, 0);
        Require(seekOk and position == 0, "SetFilePointerEx should rewind the file.");

        let (readOk, actual) = ReadFile(handle, Length(expected) + 3);
        Require(readOk and Length(actual) == Length(expected), "ReadFile should return a short read.");
        for index in 0 .. Length(expected) - 1 {
            Require(actual[index] == expected[index], $"ReadFile returned the wrong byte at index {index}.");
        }
        let (eofOk, eofBytes) = ReadFile(handle, 1);
        Require(eofOk and Length(eofBytes) == 0, "ReadFile should return an empty array at EOF.");

        let largeOffset = 0x100000005;
        let (largeSeekOk, largePosition) = SetFilePointerEx(handle, largeOffset, 0);
        Require(largeSeekOk and largePosition == largeOffset, "SetFilePointerEx should preserve a 64-bit offset.");

        let (truncateOk, newEnd) = SetFilePointerEx(handle, 3, 0);
        Require(truncateOk and newEnd == 3, "SetFilePointerEx should seek to the truncation point.");
        Require(SetEndOfFile(handle), "SetEndOfFile should truncate the file.");
        let (newSizeOk, newSize) = GetFileSizeEx(handle);
        Require(newSizeOk and newSize == 3, "GetFileSizeEx should report the truncated size.");
    }

    operation VerifyPaths(root : String) : Unit {
        let (cwdLength, originalDirectory) = GetCurrentDirectory(32768);
        Require(cwdLength > 0 and originalDirectory != "", "GetCurrentDirectory should return the original path.");
        let directory = root + "\\café-量子";
        Require(CreateDirectory(directory, 0), "CreateDirectory should accept a Unicode path.");

        Require(SetCurrentDirectory(directory), "SetCurrentDirectory should enter the test directory.");
        let (fullLength, fullPath) = GetFullPathName("data.bin", 32768);
        Require(SetCurrentDirectory(originalDirectory), "SetCurrentDirectory should restore the original path.");
        Require(fullLength > 0 and fullPath == directory + "\\data.bin", "GetFullPathName should resolve a relative path.");

        let attributes = GetFileAttributes(directory);
        Require(attributes != 0xFFFFFFFF and (attributes &&& 0x10) != 0, "GetFileAttributes should identify a directory.");
        let missing = GetFileAttributes(fullPath);
        let missingError = GetLastError();
        Require(missing == 0xFFFFFFFF and missingError == 2, "A missing file should report ERROR_FILE_NOT_FOUND.");
        let missingHandle = CreateFile(fullPath, 0x80000000, 1, 0, 3, 0x80, 0);
        let openError = GetLastError();
        if missingHandle != -1 {
            let _ = CloseHandle(missingHandle);
            fail "CreateFile should return INVALID_HANDLE_VALUE for a missing file.";
        }
        Require(openError == 2, "CreateFile should report ERROR_FILE_NOT_FOUND.");

        let (_, tempPath) = GetTempPath(32768);
        Require(tempPath != "", "GetTempPath should return a path.");
        let (unique, temporaryFile) = GetTempFileName(directory, "qsh", 0);
        Require(unique != 0 and temporaryFile != "", "GetTempFileName should create a temporary file.");
        let copiedFile = directory + "\\copied.bin";
        Require(CopyFile(temporaryFile, copiedFile, true), "CopyFile should copy the temporary file.");
        Require(MoveFileEx(copiedFile, fullPath, 0), "MoveFileEx should rename the copy.");
        Require(SetFileAttributes(fullPath, 0x80), "SetFileAttributes should accept FILE_ATTRIBUTE_NORMAL.");

        let (diskOk, available, total, free) = GetDiskFreeSpaceEx(directory);
        Require(diskOk and total > 0 and available >= 0 and free >= 0, "GetDiskFreeSpaceEx should report disk space.");
        Require(DeleteFile(fullPath), "DeleteFile should remove the renamed copy.");
        Require(DeleteFile(temporaryFile), "DeleteFile should remove the temporary file.");
        Require(RemoveDirectory(directory), "RemoveDirectory should remove the empty directory.");
    }

    operation VerifyFileTimes(root : String) : Unit {
        let path = root + "\\file-times.bin";
        let file = CreateFile(path, 0xC0000000, 3, 0, 1, 0x80, 0);
        Require(file != -1, "CreateFile should create the timestamp test file.");

        let creation = 132537600000000000;
        let access = creation + 864000000000;
        let write = creation + 20000000;
        let anotherWrite = write + 20000000;
        let setTimes = SetFileTime(file, creation, access, write);
        let (firstRead, firstCreation, firstAccess, firstWrite) = GetFileTime(file);
        let updatedWrite = SetFileTime(file, 0, 0, anotherWrite);
        let (secondRead, secondCreation, secondAccess, secondWrite) = GetFileTime(file);
        let closed = CloseHandle(file);

        Require(setTimes and firstRead and firstCreation == creation and firstAccess == access and firstWrite == write,
            "SetFileTime and GetFileTime should round-trip all three timestamps.");
        Require(updatedWrite and secondRead and secondCreation == creation and secondAccess == access and secondWrite == anotherWrite,
            "Zero timestamp arguments should preserve the existing creation and access times.");
        Require(closed, "CloseHandle should close the timestamp test file.");

        let (invalidRead, _, _, _) = GetFileTime(0);
        let readError = GetLastError();
        let invalidWrite = SetFileTime(0, creation, 0, write);
        let writeError = GetLastError();
        Require(not invalidRead and readError == 6 and not invalidWrite and writeError == 6,
            "The timestamp operations should report ERROR_INVALID_HANDLE for a null handle.");
    }

    operation VerifyVolumes(path : String, expectedRoot : String, expectedDriveMask : Int, expectedType : Int,
        expectedFileSystem : String) : Unit {
        let drives = GetLogicalDrives();
        Require((drives &&& expectedDriveMask) == expectedDriveMask,
            "GetLogicalDrives should include the system drive.");

        let (pathOk, volumePath) = GetVolumePathName(path, 260);
        Require(pathOk and volumePath == expectedRoot, "GetVolumePathName should resolve the system volume.");
        Require(GetDriveType(volumePath) == expectedType, "GetDriveType should report the system volume's drive type.");

        let (volumeOk, volume) = GetVolumeInformation(volumePath, 261, 261);
        Require(volumeOk and volume::FileSystemName == expectedFileSystem and volume::MaximumComponentLength > 0,
            "GetVolumeInformation should report the filesystem name and component limit.");

        let (shortPathOk, shortPath) = GetVolumePathName(path, 1);
        Require(not shortPathOk and shortPath == "", "A one-character buffer should be too small for the volume root.");
        let (shortVolumeOk, shortVolume) = GetVolumeInformation(volumePath, 261, 1);
        Require(not shortVolumeOk and shortVolume::FileSystemName == "",
            "A one-character filesystem buffer should be rejected.");
    }
}
