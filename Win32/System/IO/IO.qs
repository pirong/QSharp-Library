namespace QSharp.Win32 {
    operation CancelIo(handle : Int) : Bool { body intrinsic; }

    operation CancelIoEx(handle : Int) : Bool { body intrinsic; }

    operation CancelSynchronousIo(thread : Int) : Bool { body intrinsic; }
}
