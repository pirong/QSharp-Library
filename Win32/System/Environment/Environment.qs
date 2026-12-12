namespace QSharp.Win32 {
    operation ExpandEnvironmentStrings(source : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetCommandLine() : String { body intrinsic; }

    operation GetCurrentDirectory(capacity : Int) : (Int, String) { body intrinsic; }

    operation GetEnvironmentVariable(name : String, capacity : Int) : (Int, String) { body intrinsic; }

    operation SetCurrentDirectory(path : String) : Bool { body intrinsic; }

    operation SetEnvironmentVariable(name : String, value : String, delete : Bool) : Bool { body intrinsic; }
}
