namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyEnvironment(name : String) : Unit {
        let value = "résultat";
        Require(SetEnvironmentVariable(name, value, false), "SetEnvironmentVariable should set a Unicode value.");
        let (length, actual) = GetEnvironmentVariable(name, 9);
        Require(length == 8 and actual == value, "GetEnvironmentVariable should return the exact Unicode value.");

        let (required, shortValue) = GetEnvironmentVariable(name, 1);
        Require(required == 9 and shortValue == "", "A short environment buffer should report the required capacity.");
        let (expandedLength, expanded) = ExpandEnvironmentStrings($"%{name}%!", 10);
        Require(expandedLength == 10 and expanded == "résultat!", "ExpandEnvironmentStrings should count the terminating NUL.");

        Require(SetEnvironmentVariable(name, "", false), "SetEnvironmentVariable should accept an empty value.");
        let (emptyLength, emptyValue) = GetEnvironmentVariable(name, 8);
        let emptyError = GetLastError();
        Require(emptyLength == 0 and emptyValue == "" and emptyError == 0, "An empty variable should still exist.");

        Require(SetEnvironmentVariable(name, "", true), "SetEnvironmentVariable should delete a variable.");
        let (deletedLength, deletedValue) = GetEnvironmentVariable(name, 8);
        let deletedError = GetLastError();
        Require(deletedLength == 0 and deletedValue == "" and deletedError == 203, "A deleted variable should report ERROR_ENVVAR_NOT_FOUND.");
    }
}
