namespace QSharp.Win32 {
    operation CloseHandle(handle : Int) : Bool { body intrinsic; }

    operation CompareObjectHandles(first : Int, second : Int) : Bool { body intrinsic; }

    operation DuplicateHandle(sourceProcess : Int, sourceHandle : Int, targetProcess : Int, desiredAccess : Int, inheritHandle : Bool, options : Int) : (Bool, Int) { body intrinsic; }

    operation FreeLibrary(module : Int) : Bool { body intrinsic; }

    operation GetHandleInformation(handle : Int) : (Bool, Int) { body intrinsic; }

    operation GetLastError() : Int { body intrinsic; }

    operation GlobalFree(memory : Int) : Int { body intrinsic; }

    operation LocalFree(memory : Int) : Int { body intrinsic; }

    operation RtlNtStatusToDosError(status : Int) : Int { body intrinsic; }

    operation SetHandleInformation(handle : Int, mask : Int, flags : Int) : Bool { body intrinsic; }

    operation SetLastError(error : Int) : Unit { body intrinsic; }

    operation SetLastErrorEx(error : Int, errorType : Int) : Unit { body intrinsic; }

    operation SysAddRefString(bstr : Int) : Int { body intrinsic; }

    operation SysAllocString(value : String) : Int { body intrinsic; }

    operation SysAllocStringByteLen(bytes : Int[]) : Int { body intrinsic; }

    operation SysAllocStringLen(value : String, count : Int) : Int { body intrinsic; }

    operation SysFreeString(bstr : Int) : Unit { body intrinsic; }

    operation SysReAllocString(bstr : Int, value : String) : (Bool, Int) { body intrinsic; }

    operation SysReAllocStringLen(bstr : Int, value : String, count : Int) : (Bool, Int) { body intrinsic; }

    operation SysReleaseString(bstr : Int) : Unit { body intrinsic; }

    operation SysStringByteLen(bstr : Int) : Int { body intrinsic; }

    operation SysStringLen(bstr : Int) : Int { body intrinsic; }
}
