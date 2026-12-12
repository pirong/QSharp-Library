namespace QSharp.Win32.Tests {
    function Require(condition : Bool, description : String) : Unit {
        if not condition {
            fail description;
        }
    }
}
