namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyLibraryLoading() : Unit {
        let library = "kernel32.dll";
        let borrowed = GetModuleHandle(library);
        let borrowedAnsi = GetModuleHandleA(library);
        Require(borrowed != 0 and borrowed == borrowedAnsi, "Both module lookup functions should find Kernel32.");

        let loaded = LoadLibraryEx(library, 0, 0x800);
        let loadedAnsi = LoadLibraryExA(library, 0, 0x800);
        let (length, path) = GetModuleFileName(loaded, 32768);
        mutable released = false;
        mutable releasedAnsi = false;
        if loaded != 0 { set released = FreeLibrary(loaded); }
        if loadedAnsi != 0 { set releasedAnsi = FreeLibrary(loadedAnsi); }

        Require(loaded == borrowed and loadedAnsi == borrowed and released and releasedAnsi,
            "Both loader variants should acquire and release a reference to Kernel32.");
        Require(length > 0 and path != "", "The module should have a file path.");
    }
}
