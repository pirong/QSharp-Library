namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    function RequirePipeBytes(actual : Int[], expected : Int[]) : Unit {
        Require(Length(actual) == Length(expected), "The pipe returned the wrong number of bytes.");
        for index in 0 .. Length(expected) - 1 {
            Require(actual[index] == expected[index], $"The pipe returned the wrong byte at index {index}.");
        }
    }

    operation VerifyAnonymousPipe() : Unit {
        let (created, reader, writer) = CreatePipe(0, 0);
        Require(created, "CreatePipe should return an anonymous pipe.");
        let (written, count) = WriteFile(writer, [1, 2, 3]);
        let writerClosed = CloseHandle(writer);
        let (peeked, preview, available, _) = PeekNamedPipe(reader, 2);
        let (read, bytes) = ReadFile(reader, 3);
        let readerClosed = CloseHandle(reader);
        Require(written and count == 3 and writerClosed, "The write handle should send all three bytes and close.");
        Require(peeked and available == 3, "PeekNamedPipe should report data without consuming it.");
        RequirePipeBytes(preview, [1, 2]);
        Require(read and readerClosed, "The full payload should still be ready to read.");
        RequirePipeBytes(bytes, [1, 2, 3]);
    }

    operation VerifyNamedPipe(name : String, processId : Int, sessionId : Int) : Unit {
        let messagePipe = 6;
        let server = CreateNamedPipe(name, 3, messagePipe, 1, 4096, 4096, 0, 0);
        Require(server != -1, "CreateNamedPipe should create a duplex message pipe.");
        let ready = WaitNamedPipe(name, 2000);
        let readyAnsi = WaitNamedPipeA(name, 2000);
        let client = CreateFile(name, 0xC0000000, 0, 0, 3, 0, 0);
        if client == -1 {
            let error = GetLastError();
            let _ = CloseHandle(server);
            fail $"CreateFile could not open the pipe client, error {error}.";
        }

        let connected = ConnectNamedPipe(server, 0);
        let connectError = GetLastError();
        let (clientProcessOk, clientProcess) = GetNamedPipeClientProcessId(server);
        let (clientSessionOk, clientSession) = GetNamedPipeClientSessionId(server);
        let (serverProcessOk, serverProcess) = GetNamedPipeServerProcessId(client);
        let (serverSessionOk, serverSession) = GetNamedPipeServerSessionId(client);
        let (serverInfoOk, serverInfo) = GetNamedPipeInfo(server);
        let (clientInfoOk, clientInfo) = GetNamedPipeInfo(client);
        let (serverStateOk, serverState) = GetNamedPipeHandleState(server, false, 0);
        let (clientStateOk, clientState) = GetNamedPipeHandleState(client, false, 0);
        let setClientMode = SetNamedPipeHandleState(client, 2, -1, -1);
        let (updatedStateOk, updatedState) = GetNamedPipeHandleState(client, false, 0);
        let (written, count) = WriteFile(client, [4, 5, 6]);
        if not written or count != 3 {
            let _ = CloseHandle(client);
            let _ = CloseHandle(server);
            fail "WriteFile should send a complete message to the server.";
        }
        let (read, bytes) = ReadFile(server, 3);
        let (namedClient, clientComputer) = GetNamedPipeClientComputerName(server, 256);
        let clientNameError = GetLastError();
        let impersonated = ImpersonateNamedPipeClient(server);
        mutable reverted = true;
        if impersonated {
            set reverted = RevertToSelf();
        }
        let disconnected = DisconnectNamedPipe(server);
        let clientClosed = CloseHandle(client);
        let serverClosed = CloseHandle(server);

        Require(ready and readyAnsi and (connected or connectError == 535), "The named pipe should report an available instance and accept the connected client.");
        Require(clientProcessOk and serverProcessOk and clientProcess == processId and serverProcess == processId,
            "Both pipe endpoints should report the current process.");
        Require(clientSessionOk and serverSessionOk and clientSession == sessionId and serverSession == sessionId,
            "Both pipe endpoints should report the current session.");
        Require(serverInfoOk and clientInfoOk and (serverInfo::Flags &&& 5) == 5
            and (clientInfo::Flags &&& 5) == 4 and serverInfo::MaximumInstances == 1
            and serverInfo::InBufferSize >= 4096 and serverInfo::OutBufferSize >= 4096,
            "GetNamedPipeInfo should describe both ends of the configured message pipe.");
        Require(serverStateOk and clientStateOk and serverState::Mode == 2 and clientState::Mode == 0
            and serverState::CurrentInstances == 1, "GetNamedPipeHandleState should report the initial read modes.");
        Require(setClientMode and updatedStateOk and updatedState::Mode == 2,
            "GetNamedPipeHandleState should reflect changing the client to message-read mode.");
        Require(read, "The server should receive the client's message.");
        RequirePipeBytes(bytes, [4, 5, 6]);
        Require((namedClient and clientComputer != "") or (not namedClient and clientNameError == 229),
            "The client computer lookup should return a name or ERROR_PIPE_LOCAL for the local client.");
        Require(impersonated and reverted, "The server should impersonate its own client and restore the thread identity.");
        Require(disconnected and clientClosed and serverClosed, "The pipe connection and handles should close.");

        let (invalidInfo, _) = GetNamedPipeInfo(0);
        let infoError = GetLastError();
        let (invalidState, _) = GetNamedPipeHandleState(0, false, 0);
        let stateError = GetLastError();
        Require(not invalidInfo and infoError == 6 and not invalidState and stateError == 6,
            "Both pipe queries should report ERROR_INVALID_HANDLE for a null handle.");
    }

    operation VerifyPipeTransaction(name : String) : Unit {
        let client = CreateFile(name, 0xC0000000, 0, 0, 3, 0, 0);
        Require(client != -1, "CreateFile should open the duplex transaction client.");
        let setMode = SetNamedPipeHandleState(client, 2, -1, -1);
        if not setMode {
            let error = GetLastError();
            let _ = CloseHandle(client);
            fail $"SetNamedPipeHandleState failed with error {error}.";
        }
        let (transacted, response) = TransactNamedPipe(client, [10, 11, 12], 16);
        let closed = CloseHandle(client);
        Require(transacted and closed, "The transaction should send a request and return the response.");
        RequirePipeBytes(response, [20, 21]);
    }
}
