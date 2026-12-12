namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyLegacyFiles(source : String, destination : String, storage : Int, expanded : Int) : Unit {
        Require(GetExpandedName(source, expanded) >= 0, "Windows should resolve the name of the ordinary input file.");
        let lz = LZOpenFile(source, storage, 0);
        Require(lz >= 0, "LZOpenFile should open the ordinary input file.");
        let offset = LZSeek(lz, 1, 0);
        let read = LZRead(lz, storage + 256, 3);
        LZClose(lz);
        Require(offset == 1 and read == 3, "The legacy reader should seek and read from the selected offset.");

        let input = OpenFile(source, storage, 0);
        Require(input >= 0, "OpenFile should open the copy source.");
        let initialized = LZInit(input);
        if initialized < 0 { LZClose(input); }
        Require(initialized >= 0, "LZInit should prepare the source handle for copying.");
        let output = OpenFile(destination, storage, 0x1000);
        if output < 0 { LZClose(initialized); }
        Require(output >= 0, "OpenFile should create the private copy destination.");
        let copied = LZCopy(initialized, output);
        LZClose(initialized);
        LZClose(output);
        Require(copied == 4, "The ordinary file should be copied byte for byte.");
    }

    operation VerifyMissingEncryptedFile(path : String, output : Int) : Unit {
        let users = QueryUsersOnEncryptedFile(path, output);
        let recovery = QueryRecoveryAgentsOnEncryptedFile(path, output);
        let raw = OpenEncryptedFileRaw(path, 0, output);
        Require(users != 0 and recovery != 0 and raw != 0,
            "The three EFS entry points should return an error status for a missing file.");
    }
}
