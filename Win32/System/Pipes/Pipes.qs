namespace QSharp.Win32 {
    newtype NamedPipeHandleState = (
        Mode : Int,
        CurrentInstances : Int,
        MaxCollectionCount : Int,
        CollectDataTimeout : Int,
        UserName : String
    );

    newtype NamedPipeInformation = (
        Flags : Int,
        OutBufferSize : Int,
        InBufferSize : Int,
        MaximumInstances : Int
    );

    // Native buffers and output pointers use caller-owned addresses.

    operation CallNamedPipe(name : String, inputBuffer : Int, inputSize : Int, outputBuffer : Int, outputSize : Int, bytesRead : Int,
        timeout : Int) : Bool { body intrinsic; }

    operation CallNamedPipeA(name : String, inputBuffer : Int, inputSize : Int, outputBuffer : Int, outputSize : Int, bytesRead : Int,
        timeout : Int) : Bool { body intrinsic; }

    operation ConnectNamedPipe(handle : Int, overlapped : Int) : Bool { body intrinsic; }

    operation CreateNamedPipe(name : String, openMode : Int, pipeMode : Int, maxInstances : Int,
        outBufferSize : Int, inBufferSize : Int, defaultTimeout : Int, attributes : Int) : Int { body intrinsic; }

    operation CreateNamedPipeA(name : String, openMode : Int, pipeMode : Int, maxInstances : Int, outBufferSize : Int, inBufferSize : Int,
        defaultTimeout : Int, attributes : Int) : Int { body intrinsic; }

    operation CreatePipe(attributes : Int, size : Int) : (Bool, Int, Int) { body intrinsic; }

    operation DisconnectNamedPipe(handle : Int) : Bool { body intrinsic; }

    operation GetNamedPipeClientComputerName(handle : Int, capacity : Int) : (Bool, String) { body intrinsic; }

    operation GetNamedPipeClientComputerNameA(pipe : Int, computerName : Int, capacity : Int) : Bool { body intrinsic; }

    operation GetNamedPipeClientProcessId(pipe : Int) : (Bool, Int) { body intrinsic; }

    operation GetNamedPipeClientSessionId(pipe : Int) : (Bool, Int) { body intrinsic; }

    operation GetNamedPipeHandleState(handle : Int, includeRemoteCollection : Bool, userNameCapacity : Int) : (Bool, NamedPipeHandleState) { body intrinsic; }

    operation GetNamedPipeHandleStateA(pipe : Int, mode : Int, currentInstances : Int, maxCollectionCount : Int, collectDataTimeout : Int,
        userName : Int, capacity : Int) : Bool { body intrinsic; }

    operation GetNamedPipeInfo(handle : Int) : (Bool, NamedPipeInformation) { body intrinsic; }

    operation GetNamedPipeServerProcessId(pipe : Int) : (Bool, Int) { body intrinsic; }

    operation GetNamedPipeServerSessionId(pipe : Int) : (Bool, Int) { body intrinsic; }

    operation ImpersonateNamedPipeClient(handle : Int) : Bool { body intrinsic; }

    operation PeekNamedPipe(handle : Int, capacity : Int) : (Bool, Int[], Int, Int) { body intrinsic; }

    operation SetNamedPipeHandleState(handle : Int, mode : Int, maxCollectionCount : Int, collectDataTimeout : Int) : Bool { body intrinsic; }

    operation TransactNamedPipe(handle : Int, bytes : Int[], count : Int) : (Bool, Int[]) { body intrinsic; }

    operation WaitNamedPipe(name : String, timeout : Int) : Bool { body intrinsic; }

    operation WaitNamedPipeA(name : String, timeout : Int) : Bool { body intrinsic; }
}
