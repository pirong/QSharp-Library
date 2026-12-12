namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation WriteTestResources(path : String, data : Int) : Unit {
        let wide = BeginUpdateResource(path, true);
        Require(wide != 0, "BeginUpdateResource should open the private image.");
        let wideWritten = UpdateResource(wide, 10, 123, 1033, data, 4);
        let wideClosed = EndUpdateResource(wide, not wideWritten);
        Require(wideWritten and wideClosed, "The Unicode resource update should commit.");

        let ansi = BeginUpdateResourceA(path, false);
        Require(ansi != 0, "BeginUpdateResourceA should open the private image.");
        let ansiWritten = UpdateResourceA(ansi, 10, 123, 1033, data + 4, 4);
        let ansiClosed = EndUpdateResourceA(ansi, not ansiWritten);
        Require(ansiWritten and ansiClosed, "The ANSI resource update should commit.");
    }

    operation VerifyTestResources(module : Int, typeCallback : Int, nameCallback : Int, languageCallback : Int) : Int {
        Require(EnumResourceTypes(module, typeCallback, 42), "EnumResourceTypes should enumerate the test resource.");
        Require(EnumResourceTypesA(module, typeCallback, 42), "EnumResourceTypesA should enumerate the test resource.");
        Require(EnumResourceTypesEx(module, typeCallback, 42, 1, 0), "EnumResourceTypesEx should enumerate the test resource.");
        Require(EnumResourceTypesExA(module, typeCallback, 42, 1, 0), "EnumResourceTypesExA should enumerate the test resource.");
        Require(EnumResourceNames(module, 10, nameCallback, 42), "EnumResourceNames should enumerate the test resource.");
        Require(EnumResourceNamesA(module, 10, nameCallback, 42), "EnumResourceNamesA should enumerate the test resource.");
        Require(EnumResourceNamesEx(module, 10, nameCallback, 42, 1, 0), "EnumResourceNamesEx should enumerate the test resource.");
        Require(EnumResourceNamesExA(module, 10, nameCallback, 42, 1, 0), "EnumResourceNamesExA should enumerate the test resource.");
        Require(EnumResourceLanguages(module, 10, 123, languageCallback, 42), "EnumResourceLanguages should enumerate the test resource.");
        Require(EnumResourceLanguagesA(module, 10, 123, languageCallback, 42), "EnumResourceLanguagesA should enumerate the test resource.");
        Require(EnumResourceLanguagesEx(module, 10, 123, languageCallback, 42, 1, 0), "EnumResourceLanguagesEx should enumerate the test resource.");
        Require(EnumResourceLanguagesExA(module, 10, 123, languageCallback, 42, 1, 0), "EnumResourceLanguagesExA should enumerate the test resource.");

        let wide = FindResource(module, 123, 10);
        let ansi = FindResourceA(module, 123, 10);
        let wideEx = FindResourceEx(module, 10, 123, 1033);
        let ansiEx = FindResourceExA(module, 10, 123, 1033);
        Require(wide != 0 and wide == ansi and wide == wideEx and wide == ansiEx,
            "All resource lookups should locate the same entry.");
        Require(SizeofResource(module, wide) == 4, "The resource should contain four bytes.");
        let resource = LoadResource(module, wide);
        Require(resource != 0, "Windows should load the test resource.");
        let data = LockResource(resource);
        Require(data != 0, "Windows should return the resource's data address.");
        Require(not FreeResource(resource), "The obsolete FreeResource function should return false.");
        return data;
    }
}
