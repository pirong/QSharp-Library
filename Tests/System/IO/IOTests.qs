namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyCompletionPort(entries : Int, key : Int, overlapped : Int, bytesTransferred : Int,
        entriesRemoved : Int, expectedKey : Int) : Unit {
        let port = CreateIoCompletionPort(-1, 0, 0, 1);
        Require(port != 0, "CreateIoCompletionPort should create a private completion port.");

        let posted = PostQueuedCompletionStatus(port, 37, expectedKey, entries);
        let dequeued = GetQueuedCompletionStatus(port, bytesTransferred, key, overlapped, 0);
        let first = PostQueuedCompletionStatus(port, 10, 123, 0);
        let second = PostQueuedCompletionStatus(port, 20, 456, 0);
        let batch = GetQueuedCompletionStatusEx(port, entries, 2, entriesRemoved, 0, false);
        let closed = CloseHandle(port);

        Require(posted and first and second, "PostQueuedCompletionStatus should enqueue the packets.");
        Require(dequeued and batch, "Both dequeue functions should retrieve completion packets.");
        Require(closed, "CloseHandle should close the completion port.");
    }

    operation VerifyExtendedIoControl(root : String, bytesReturned : Int) : Unit {
        let controlSucceeded = DeviceIoControl(-1, 0, 0, 0, 0, 0, bytesReturned, 0);
        let controlError = GetLastError();
        Require(not controlSucceeded and controlError == 6, "DeviceIoControl should report ERROR_INVALID_HANDLE.");

        let path = root + "\\io-control.bin";
        let file = CreateFile(path, 0xC0000000, 7, 0, 1, 0x40000080, 0);
        Require(file != -1, "CreateFile should create the I/O control file.");
        Require(CancelIo(file), "CancelIo should succeed even with no pending requests.");
        let cancelled = CancelIoEx(file);
        let cancelError = GetLastError();
        Require(not cancelled and cancelError == 1168, "CancelIoEx should report no requests to cancel.");
        let synchronousCancelled = CancelSynchronousIo(-2);
        let synchronousError = GetLastError();
        Require(not synchronousCancelled and synchronousError == 1168, "CancelSynchronousIo should report no synchronous requests on this thread.");
        Require(SetFileCompletionNotificationModes(file, 2), "SetFileCompletionNotificationModes should configure the private file handle.");
        Require(CloseHandle(file), "CloseHandle should close the I/O control file.");
        Require(DeleteFile(path), "DeleteFile should delete the I/O control file.");
    }
}
