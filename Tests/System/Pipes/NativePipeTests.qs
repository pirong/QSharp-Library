namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyAnsiPipeBuffers(name : String, buffer : Int) : Unit {
        let server = CreateNamedPipeA(name, 3, 6, 1, 4096, 4096, 0, 0);
        Require(server != -1, "The ANSI function should create a private message pipe.");
        let client = CreateFile(name, 0xC0000000, 0, 0, 3, 0, 0);
        if client == -1 { let _ = CloseHandle(server); }
        Require(client != -1, "The private pipe should accept a client.");
        let connected = ConnectNamedPipe(server, 0);
        let connectError = GetLastError();
        let state = GetNamedPipeHandleStateA(server, buffer, buffer + 4, 0, 0, 0, 0);
        let named = GetNamedPipeClientComputerNameA(server, buffer + 16, 256);
        let nameError = GetLastError();
        let disconnected = DisconnectNamedPipe(server);
        let clientClosed = CloseHandle(client);
        let serverClosed = CloseHandle(server);
        Require((connected or connectError == 535) and state and (named or nameError == 229),
            "The ANSI queries should return the pipe state and either a client name or ERROR_PIPE_LOCAL.");
        Require(disconnected and clientClosed and serverClosed, "The private pipe should disconnect and close.");
    }

    operation VerifyCallNamedPipe(name : String, buffer : Int, ansi : Bool) : Unit {
        mutable called = false;
        if ansi {
            set called = CallNamedPipeA(name, buffer, 3, buffer + 8, 2, buffer + 16, 5000);
        } else {
            set called = CallNamedPipe(name, buffer, 3, buffer + 8, 2, buffer + 16, 5000);
        }
        Require(called, "CallNamedPipe should exchange messages with the private server.");
    }
}
