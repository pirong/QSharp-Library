namespace MyQuantumApp {
    open Microsoft.Quantum.Intrinsic;
    open Microsoft.Quantum.Measurement;
    open QSharp.Win32;

    @EntryPoint()
    operation Main() : Unit {
        use qubit = Qubit();
        H(qubit);
        let measurement = MResetZ(qubit);

        // Write the measured bit as an ASCII digit followed by a newline.
        let digit = measurement == One ? 49 | 48;
        let payload = [digit, 10];

        let (pathLength, directory) = GetTempPath(260);
        if pathLength == 0 {
            let error = GetLastError();
            fail $"Could not obtain the temporary directory (error {error}).";
        }
        if pathLength >= 260 {
            fail $"The temporary directory requires {pathLength} UTF-16 code units.";
        }
        let (created, path) = GetTempFileName(directory, "qsh", 0);
        if created == 0 {
            let error = GetLastError();
            fail $"Could not create a temporary file (error {error}).";
        }

        let genericReadWrite = 0xC0000000;
        let openExisting = 3;
        let fileAttributeNormal = 0x80;
        let handle = CreateFile(path, genericReadWrite, 0, 0, openExisting, fileAttributeNormal, 0);
        if handle == -1 {
            let error = GetLastError();
            let cleanupSucceeded = DeleteFile(path);
            fail $"Could not open the temporary file (error {error}, cleanup succeeded {cleanupSucceeded}).";
        }

        let (writtenOk, written) = WriteFile(handle, payload);
        let (seekOk, _) = SetFilePointerEx(handle, 0, 0);
        let (readOk, bytes) = ReadFile(handle, Length(payload));
        let closed = CloseHandle(handle);
        let deleted = DeleteFile(path);

        if not writtenOk or written != Length(payload) or not seekOk or not readOk or not closed or not deleted {
            fail "Temporary file I/O failed.";
        }
        if Length(bytes) != Length(payload) {
            fail "Read back the wrong number of bytes.";
        }
        if bytes[0] != digit or bytes[1] != 10 {
            fail "The file contents did not match the measurement.";
        }

        Message($"Wrote and read back the qubit measurement {measurement}.");
    }
}
