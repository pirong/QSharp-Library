namespace QSharp.Win32 {
    // Native buffers, structures, output pointers, and callbacks use caller-owned addresses.

    operation BindIoCompletionCallback(file : Int, callback : Int, flags : Int) : Bool { body intrinsic; }

    operation CancelIo(handle : Int) : Bool { body intrinsic; }

    operation CancelIoEx(handle : Int) : Bool { body intrinsic; }

    operation CancelSynchronousIo(thread : Int) : Bool { body intrinsic; }

    operation CreateIoCompletionPort(file : Int, existingPort : Int, completionKey : Int, concurrentThreads : Int) : Int { body intrinsic; }

    operation DeviceIoControl(device : Int, controlCode : Int, inputBuffer : Int, inputSize : Int, outputBuffer : Int, outputSize : Int,
        bytesReturned : Int, overlapped : Int) : Bool { body intrinsic; }

    operation GetOverlappedResult(file : Int, overlapped : Int, wait : Bool) : (Bool, Int) { body intrinsic; }

    operation GetOverlappedResultEx(file : Int, overlapped : Int, milliseconds : Int, alertable : Bool) : (Bool, Int) { body intrinsic; }

    operation GetQueuedCompletionStatus(port : Int, bytesTransferred : Int, completionKey : Int, overlapped : Int, milliseconds : Int) : Bool { body intrinsic; }

    operation GetQueuedCompletionStatusEx(port : Int, entries : Int, entryCount : Int, entriesRemoved : Int, milliseconds : Int, alertable : Bool) : Bool { body intrinsic; }

    operation PostQueuedCompletionStatus(port : Int, bytesTransferred : Int, completionKey : Int, overlapped : Int) : Bool { body intrinsic; }
}
