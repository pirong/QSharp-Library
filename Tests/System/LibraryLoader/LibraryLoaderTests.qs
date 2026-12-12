namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyLoaderAddresses(systemLibrary : String, directory : String, exportName : Int,
        ansiPath : Int, wideModule : Int, ansiModule : Int, wideDirectory : Int, ansiDirectory : Int) : Unit {
        let module = LoadLibrary(systemLibrary);
        let moduleAnsi = LoadLibraryA(systemLibrary);
        if module == 0 or moduleAnsi == 0 {
            if module != 0 { let _ = FreeLibrary(module); }
            if moduleAnsi != 0 { let _ = FreeLibrary(moduleAnsi); }
            fail "Both loaders should acquire a reference to the specified system DLL.";
        }
        let exportAddress = GetProcAddress(module, exportName);
        let pathLength = GetModuleFileNameA(module, ansiPath, 32768);
        let foundWide = GetModuleHandleEx(6, exportAddress, wideModule);
        let foundAnsi = GetModuleHandleExA(6, exportAddress, ansiModule);
        let cookie = AddDllDirectory(directory);
        mutable removed = false;
        if cookie != 0 { set removed = RemoveDllDirectory(cookie); }
        let wideLength = GetDllDirectory(32768, wideDirectory);
        let ansiLength = GetDllDirectoryA(32768, ansiDirectory);
        let released = FreeLibrary(module);
        let releasedAnsi = FreeLibrary(moduleAnsi);

        Require(module == moduleAnsi and released and releasedAnsi,
            "Both loaders should acquire a reference to the specified system DLL.");
        Require(exportAddress != 0 and foundWide and foundAnsi, "Both module lookups should resolve the exported address.");
        Require(pathLength > 0 and pathLength < 32768 and removed, "The ANSI path query and directory cookie should succeed.");
        Require(wideLength < 32768 and ansiLength < 32768, "Both directory queries should fit their buffers.");
    }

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
