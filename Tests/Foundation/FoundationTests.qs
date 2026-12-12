namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyHandles() : Unit {
        let original = CreateEvent(0, true, true, "");
        Require(original != 0, "CreateEvent should provide a handle to duplicate.");
        let process = GetCurrentProcess();
        let (copied, duplicate) = DuplicateHandle(process, original, process, 0, false, 2);
        if not copied {
            let error = GetLastError();
            let _ = CloseHandle(original);
            fail $"DuplicateHandle failed with error {error}.";
        }

        let sameObject = CompareObjectHandles(original, duplicate);
        let differentObject = CompareObjectHandles(original, process);
        let (initialOk, initialFlags) = GetHandleInformation(duplicate);
        let inheritFlag = 1;
        let inheritSet = SetHandleInformation(duplicate, inheritFlag, inheritFlag);
        let (changedOk, changedFlags) = GetHandleInformation(duplicate);
        let originalClosed = CloseHandle(original);
        let stillSignaled = WaitForSingleObject(duplicate, 0);
        let duplicateClosed = CloseHandle(duplicate);

        Require(sameObject and not differentObject, "CompareObjectHandles should distinguish the duplicate from a different object.");
        Require(initialOk and (initialFlags &&& inheritFlag) == 0 and inheritSet
            and changedOk and (changedFlags &&& inheritFlag) != 0, "The duplicate should reflect a change to its inheritance flag.");
        Require(originalClosed and stillSignaled == 0 and duplicateClosed,
            "The duplicate should remain usable after the original handle closes.");

        let (invalid, _) = GetHandleInformation(0);
        Require(not invalid, "GetHandleInformation should reject a null handle.");
    }

    operation ReleaseFoundationResources(module : Int, localMemory : Int, globalMemory : Int) : (Bool, Int, Int) {
        let unloaded = FreeLibrary(module);
        let remainingLocal = LocalFree(localMemory);
        let remainingGlobal = GlobalFree(globalMemory);
        return (unloaded, remainingLocal, remainingGlobal);
    }

    operation VerifyFoundationErrors() : Unit {
        let customError = 0xE0000042;
        SetLastError(customError);
        let actualError = GetLastError();
        SetLastErrorEx(5, 0);
        let extendedError = GetLastError();
        SetLastError(0);
        Require(actualError == customError, "SetLastError should preserve the entire 32-bit error code.");
        Require(extendedError == 5, "SetLastErrorEx should update the error read by GetLastError.");

        let accessDenied = RtlNtStatusToDosError(0xC0000022);
        let signedAccessDenied = RtlNtStatusToDosError(-1073741790);
        Require(accessDenied == 5 and signedAccessDenied == 5,
            "RtlNtStatusToDosError should map both representations of STATUS_ACCESS_DENIED to ERROR_ACCESS_DENIED.");
    }

    operation VerifyBstrs(value : String) : Unit {
        let text = SysAllocString(value);
        Require(text != 0, "SysAllocString should allocate a BSTR.");
        let originalLength = SysStringLen(text);
        let (reallocated, replacement) = SysReAllocString(text, "second");
        let replacementLength = SysStringLen(replacement);
        let (resized, result) = SysReAllocStringLen(replacement, value, 3);
        let resultLength = SysStringLen(result);
        let resultBytes = SysStringByteLen(result);
        SysFreeString(result);
        Require(originalLength == 1 and reallocated and replacementLength == 6,
            "SysAllocString should stop at the embedded NUL and SysReAllocString should replace the text.");
        Require(resized and resultLength == 3 and resultBytes == 6,
            "SysReAllocStringLen should count UTF-16 code units including the embedded NUL.");

        let counted = SysAllocStringLen(value, 4);
        Require(counted != 0, "SysAllocStringLen should allocate the requested number of code units.");
        let countedLength = SysStringLen(counted);
        let countedBytes = SysStringByteLen(counted);
        SysFreeString(counted);
        Require(countedLength == 4 and countedBytes == 8,
            "SysAllocStringLen should include embedded NULs in the requested length.");

        let binary = SysAllocStringByteLen([65, 0, 255]);
        Require(binary != 0, "SysAllocStringByteLen should allocate a BSTR with binary data.");
        let pinned = SysAddRefString(binary);
        let binaryLength = SysStringByteLen(binary);
        if pinned == 0 {
            SysReleaseString(binary);
        }
        SysFreeString(binary);
        Require(pinned == 0 and binaryLength == 3,
            "The binary BSTR should keep its odd byte count while pinned.");
        let nullLength = SysStringLen(0);
        let nullByteLength = SysStringByteLen(0);
        Require(nullLength == 0 and nullByteLength == 0, "Null BSTRs should have length zero.");
    }
}
