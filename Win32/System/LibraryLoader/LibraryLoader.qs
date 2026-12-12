namespace QSharp.Win32 {
    // Resource names and types accept string addresses or MAKEINTRESOURCE values.
    // GetProcAddress accepts an ANSI string address or an ordinal.
    // GetModuleHandleEx interprets its second argument as a name or address according to its flags.
    // SetDllDirectory accepts a string address or 0 to restore the default search order.

    operation AddDllDirectory(directory : String) : Int { body intrinsic; }

    operation BeginUpdateResource(path : String, deleteExistingResources : Bool) : Int { body intrinsic; }

    operation BeginUpdateResourceA(path : String, deleteExistingResources : Bool) : Int { body intrinsic; }

    operation DisableThreadLibraryCalls(module : Int) : Bool { body intrinsic; }

    operation EndUpdateResource(update : Int, discard : Bool) : Bool { body intrinsic; }

    operation EndUpdateResourceA(update : Int, discard : Bool) : Bool { body intrinsic; }

    operation EnumResourceLanguages(module : Int, resourceType : Int, name : Int, callback : Int, context : Int) : Bool { body intrinsic; }

    operation EnumResourceLanguagesA(module : Int, resourceType : Int, name : Int, callback : Int, context : Int) : Bool { body intrinsic; }

    operation EnumResourceLanguagesEx(module : Int, resourceType : Int, name : Int, callback : Int, context : Int, flags : Int, languageId : Int) : Bool { body intrinsic; }

    operation EnumResourceLanguagesExA(module : Int, resourceType : Int, name : Int, callback : Int, context : Int, flags : Int, languageId : Int) : Bool { body intrinsic; }

    operation EnumResourceNames(module : Int, resourceType : Int, callback : Int, context : Int) : Bool { body intrinsic; }

    operation EnumResourceNamesA(module : Int, resourceType : Int, callback : Int, context : Int) : Bool { body intrinsic; }

    operation EnumResourceNamesEx(module : Int, resourceType : Int, callback : Int, context : Int, flags : Int, languageId : Int) : Bool { body intrinsic; }

    operation EnumResourceNamesExA(module : Int, resourceType : Int, callback : Int, context : Int, flags : Int, languageId : Int) : Bool { body intrinsic; }

    operation EnumResourceTypes(module : Int, callback : Int, context : Int) : Bool { body intrinsic; }

    operation EnumResourceTypesA(module : Int, callback : Int, context : Int) : Bool { body intrinsic; }

    operation EnumResourceTypesEx(module : Int, callback : Int, context : Int, flags : Int, languageId : Int) : Bool { body intrinsic; }

    operation EnumResourceTypesExA(module : Int, callback : Int, context : Int, flags : Int, languageId : Int) : Bool { body intrinsic; }

    operation FindResource(module : Int, name : Int, resourceType : Int) : Int { body intrinsic; }

    operation FindResourceA(module : Int, name : Int, resourceType : Int) : Int { body intrinsic; }

    operation FindResourceEx(module : Int, resourceType : Int, name : Int, languageId : Int) : Int { body intrinsic; }

    operation FindResourceExA(module : Int, resourceType : Int, name : Int, languageId : Int) : Int { body intrinsic; }

    operation FreeLibraryAndExitThread(module : Int, exitCode : Int) : Unit { body intrinsic; }

    operation FreeResource(resource : Int) : Bool { body intrinsic; }

    operation GetDllDirectory(capacity : Int, buffer : Int) : Int { body intrinsic; }

    operation GetDllDirectoryA(capacity : Int, buffer : Int) : Int { body intrinsic; }

    operation GetModuleFileName(module : Int, capacity : Int) : (Int, String) { body intrinsic; }

    operation GetModuleFileNameA(module : Int, fileName : Int, capacity : Int) : Int { body intrinsic; }

    operation GetModuleHandle(moduleName : String) : Int { body intrinsic; }

    operation GetModuleHandleA(moduleName : String) : Int { body intrinsic; }

    operation GetModuleHandleEx(flags : Int, moduleNameOrAddress : Int, module : Int) : Bool { body intrinsic; }

    operation GetModuleHandleExA(flags : Int, moduleNameOrAddress : Int, module : Int) : Bool { body intrinsic; }

    operation GetProcAddress(module : Int, nameOrOrdinal : Int) : Int { body intrinsic; }

    operation LoadLibrary(fileName : String) : Int { body intrinsic; }

    operation LoadLibraryA(fileName : String) : Int { body intrinsic; }

    operation LoadLibraryEx(fileName : String, file : Int, flags : Int) : Int { body intrinsic; }

    operation LoadLibraryExA(fileName : String, file : Int, flags : Int) : Int { body intrinsic; }

    operation LoadModule(moduleName : String, parameterBlock : Int) : Int { body intrinsic; }

    operation LoadPackagedLibrary(fileName : String, reserved : Int) : Int { body intrinsic; }

    operation LoadResource(module : Int, resourceInfo : Int) : Int { body intrinsic; }

    operation LockResource(resource : Int) : Int { body intrinsic; }

    operation QueryOptionalDelayLoadedAPI(parentModule : Int, dllName : String, procedureName : String, reserved : Int) : Bool { body intrinsic; }

    operation RemoveDllDirectory(cookie : Int) : Bool { body intrinsic; }

    operation SetDefaultDllDirectories(flags : Int) : Bool { body intrinsic; }

    operation SetDllDirectory(directory : Int) : Bool { body intrinsic; }

    operation SetDllDirectoryA(directory : Int) : Bool { body intrinsic; }

    operation SizeofResource(module : Int, resourceInfo : Int) : Int { body intrinsic; }

    operation UpdateResource(update : Int, resourceType : Int, name : Int, languageId : Int, data : Int, size : Int) : Bool { body intrinsic; }

    operation UpdateResourceA(update : Int, resourceType : Int, name : Int, languageId : Int, data : Int, size : Int) : Bool { body intrinsic; }
}
