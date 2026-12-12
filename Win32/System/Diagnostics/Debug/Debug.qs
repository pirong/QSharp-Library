namespace QSharp.Win32 {
    operation FormatMessage(messageId : Int, languageId : Int, capacity : Int) : (Int, String) { body intrinsic; }

    operation OutputDebugString(message : String) : Unit { body intrinsic; }
}
