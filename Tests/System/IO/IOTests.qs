namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyExtendedIoControl(root : String) : Unit {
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
