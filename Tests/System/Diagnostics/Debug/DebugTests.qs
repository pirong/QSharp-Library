namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyFormatMessage() : Unit {
        let errorFileNotFound = 2;
        let (length, message) = FormatMessage(errorFileNotFound, 0, 512);
        Require(length > 0 and message != "", "FormatMessage should look up a system error message.");
        let (exactLength, exactMessage) = FormatMessage(errorFileNotFound, 0, length + 1);
        Require(exactLength == length and exactMessage == message,
            "The reported length plus one should include enough room for the terminating NUL.");

        let (smallLength, smallMessage) = FormatMessage(errorFileNotFound, 0, 1);
        let error = GetLastError();
        Require(smallLength == 0 and smallMessage == "" and error == 122,
            "A short message buffer should report ERROR_INSUFFICIENT_BUFFER.");
    }
}
