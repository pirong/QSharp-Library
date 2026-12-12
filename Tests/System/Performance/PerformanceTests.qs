namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyClock(expectedFileTime : Int) : Unit {
        let (frequencyOk, frequency) = QueryPerformanceFrequency();
        Require(frequencyOk and frequency > 0, "QueryPerformanceFrequency should return positive ticks per second.");
        let tickBefore = GetTickCount64();
        let (counterOk, counterBefore) = QueryPerformanceCounter();
        Sleep(1);
        let (counterAfterOk, counterAfter) = QueryPerformanceCounter();
        let tickAfter = GetTickCount64();
        Require(counterOk and counterAfterOk and counterAfter > counterBefore, "QueryPerformanceCounter should advance.");
        Require(tickBefore >= 0 and tickAfter >= tickBefore, "GetTickCount64 should be monotonic.");

        let currentFileTime = GetSystemTimeAsFileTime();
        let oneMinuteInFileTimeUnits = 600000000;
        Require(
            currentFileTime > expectedFileTime - oneMinuteInFileTimeUnits and
            currentFileTime < expectedFileTime + oneMinuteInFileTimeUnits,
            "GetSystemTimeAsFileTime should return the current UTC time in FILETIME units."
        );
    }
}
