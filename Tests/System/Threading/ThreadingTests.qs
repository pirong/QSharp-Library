namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyThreadDescription(description : String) : Unit {
        let thread = GetCurrentThread();
        let (originalStatus, original) = GetThreadDescription(thread);
        Require(originalStatus >= 0, "GetThreadDescription should read the current thread's description.");

        let setStatus = SetThreadDescription(thread, description);
        let (readStatus, actual) = GetThreadDescription(thread);
        let restored = SetThreadDescription(thread, original);
        Require(setStatus >= 0 and readStatus >= 0 and restored >= 0 and actual == description,
            "The thread description should round-trip as Unicode and the original should be restored.");

        let (invalidStatus, invalidDescription) = GetThreadDescription(0);
        let invalidSet = SetThreadDescription(0, description);
        Require(invalidStatus < 0 and invalidDescription == "" and invalidSet < 0,
            "Thread description operations should return failing HRESULTs for a null thread handle.");
    }

    operation VerifyProcessInformation(expectedPath : String) : Unit {
        let process = GetCurrentProcess();
        let (ok, length, path) = QueryFullProcessImageName(process, 0, 32768);
        Require(ok and length > 0 and path == expectedPath, "The process image query should report the host executable.");
        let (shortOk, shortLength, shortPath) = QueryFullProcessImageName(process, 0, 1);
        let shortError = GetLastError();
        Require(not shortOk and shortLength == 0 and shortPath == "" and shortError == 122,
            "A short process image buffer should report ERROR_INSUFFICIENT_BUFFER.");

        let (counted, counters) = GetProcessIoCounters(process);
        Require(counted and counters::OtherOperationCount > 0 and counters::ReadTransferCount >= 0
            and counters::WriteTransferCount >= 0, "GetProcessIoCounters should report the host's I/O totals.");
        let priorityClass = GetPriorityClass(process);
        let threadPriority = GetThreadPriority(GetCurrentThread());
        let processorCount = GetActiveProcessorCount(0xFFFF);
        let processor = GetCurrentProcessorNumber();
        Require(priorityClass > 0 and threadPriority != 0x7FFFFFFF and processorCount > 0 and processor >= 0,
            "The priority and processor queries should succeed for the host.");
    }

    operation VerifyThreadAndFiberLocalStorage() : Unit {
        let tlsIndex = TlsAlloc();
        Require(tlsIndex != 0xFFFFFFFF, "TlsAlloc should allocate a slot.");
        let tlsSet = TlsSetValue(tlsIndex, 37);
        let tlsValue = TlsGetValue(tlsIndex);
        let tlsFreed = TlsFree(tlsIndex);
        Require(tlsSet and tlsValue == 37 and tlsFreed, "The TLS slot should preserve a pointer-sized value and release successfully.");

        let flsIndex = FlsAlloc(0);
        Require(flsIndex != 0xFFFFFFFF, "FlsAlloc should allocate a slot.");
        let flsSet = FlsSetValue(flsIndex, 58);
        let flsValue = FlsGetValue(flsIndex);
        let flsFreed = FlsFree(flsIndex);
        Require(flsSet and flsValue == 58 and flsFreed, "The FLS slot should preserve a pointer-sized value and release successfully.");
    }

    operation VerifyNativeThreadingPrimitives(critical : Int, srwLock : Int, condition : Int, address : Int, comparison : Int) : Unit {
        InitializeConditionVariable(condition);
        InitializeCriticalSection(critical);
        EnterCriticalSection(critical);
        let criticalWait = SleepConditionVariableCS(condition, critical, 0);
        let criticalError = GetLastError();
        LeaveCriticalSection(critical);
        DeleteCriticalSection(critical);

        InitializeSRWLock(srwLock);
        AcquireSRWLockExclusive(srwLock);
        let srwWait = SleepConditionVariableSRW(condition, srwLock, 0, 0);
        let srwError = GetLastError();
        ReleaseSRWLockExclusive(srwLock);
        WakeConditionVariable(condition);
        WakeAllConditionVariable(condition);
        Require(not criticalWait and criticalError == 1460 and not srwWait and srwError == 1460,
            "A condition variable with no signal should time out with either kind of lock.");

        let changed = WaitOnAddress(address, comparison, 4, -1);
        WakeByAddressSingle(address);
        WakeByAddressAll(address);
        Require(changed, "WaitOnAddress should return immediately for different values.");
    }

    operation VerifyThreadpoolWork(callback : Int, context : Int) : Unit {
        let work = CreateThreadpoolWork(callback, context, 0);
        Require(work != 0, "CreateThreadpoolWork should allocate a work item.");
        SubmitThreadpoolWork(work);
        WaitForThreadpoolWorkCallbacks(work, false);
        CloseThreadpoolWork(work);
    }

    operation VerifyNamedEvents(name : String) : Unit {
        let synchronize = 0x00100000;
        let ansi = CreateEventA(0, true, true, name);
        Require(ansi != 0, "CreateEventA should create a signaled event.");
        let ansiOpened = OpenEventA(synchronize, false, name);
        let unicodeOpened = OpenEvent(synchronize, false, name);
        let ansiWait = WaitForSingleObjectEx(ansiOpened, 0, false);
        let unicodeWait = WaitForSingleObjectEx(unicodeOpened, 0, true);
        let ansiClosed = CloseHandle(ansiOpened);
        let unicodeClosed = CloseHandle(unicodeOpened);
        let originalClosed = CloseHandle(ansi);
        Require(ansiOpened != 0 and unicodeOpened != 0 and ansiWait == 0 and unicodeWait == 0,
            "The ANSI and Unicode open operations should both reach the signaled event.");
        Require(ansiClosed and unicodeClosed and originalClosed, "The event handles should close.");

        let extendedAnsi = CreateEventExA(0, "", 1, synchronize);
        let extendedUnicode = CreateEventEx(0, "", 3, synchronize);
        let firstWait = WaitForMultipleObjectsEx([extendedAnsi, extendedUnicode], false, 0, false);
        let allWait = WaitForMultipleObjectsEx([extendedAnsi, extendedUnicode], true, 0, true);
        let closedAnsi = CloseHandle(extendedAnsi);
        let closedUnicode = CloseHandle(extendedUnicode);
        Require(firstWait == 1 and allWait == 258, "The extended wait should select the signaled event and time out on an all-object wait.");
        Require(closedAnsi and closedUnicode, "The extended event handles should close.");
        Require(SleepEx(0, false) == 0, "SleepEx should report an ordinary completed sleep.");
    }

    operation VerifyNamedMutexAndSemaphore(name : String) : Unit {
        let waitAndModify = 0x00100001;
        let ansiMutex = CreateMutexA(0, true, "");
        Require(ansiMutex != 0, "CreateMutexA should return an owned mutex.");
        let releasedAnsi = ReleaseMutex(ansiMutex);
        let closedAnsi = CloseHandle(ansiMutex);
        Require(releasedAnsi and closedAnsi, "An initially owned ANSI mutex should release and close.");

        let extendedAnsi = CreateMutexExA(0, "", 1, waitAndModify);
        Require(extendedAnsi != 0, "CreateMutexExA should return an owned mutex when requested.");
        let releasedExtendedAnsi = ReleaseMutex(extendedAnsi);
        let closedExtendedAnsi = CloseHandle(extendedAnsi);
        Require(releasedExtendedAnsi and closedExtendedAnsi, "The extended ANSI mutex should release and close.");

        let mutex = CreateMutexEx(0, name, 0, waitAndModify);
        Require(mutex != 0, "CreateMutexEx should create a named mutex.");
        let openedMutex = OpenMutex(waitAndModify, false, name);
        let acquired = WaitForSingleObject(openedMutex, 0);
        let released = ReleaseMutex(openedMutex);
        let mutexClosed = CloseHandle(mutex);
        let openedMutexClosed = CloseHandle(openedMutex);
        Require(openedMutex != 0 and acquired == 0 and released and mutexClosed and openedMutexClosed,
            "OpenMutex should allow a second handle to acquire and release the mutex.");

        let semaphoreWaitAndModify = 0x00100002;
        let semaphore = CreateSemaphoreEx(0, 0, 1, name, semaphoreWaitAndModify);
        Require(semaphore != 0, "CreateSemaphoreEx should create a named semaphore.");
        let openedSemaphore = OpenSemaphore(semaphoreWaitAndModify, false, name);
        let (releasedSemaphore, previousCount) = ReleaseSemaphore(semaphore, 1);
        let acquiredSemaphore = WaitForSingleObject(openedSemaphore, 0);
        let exhausted = WaitForSingleObject(semaphore, 0);
        let semaphoreClosed = CloseHandle(semaphore);
        let openedSemaphoreClosed = CloseHandle(openedSemaphore);
        Require(openedSemaphore != 0 and releasedSemaphore and previousCount == 0 and acquiredSemaphore == 0 and exhausted == 258,
            "OpenSemaphore should allow another handle to consume the released count.");
        Require(semaphoreClosed and openedSemaphoreClosed, "The semaphore handles should close.");
    }

    operation VerifyExtendedWaitableTimer() : Unit {
        let waitAndModify = 0x00100002;
        let timer = CreateWaitableTimerEx(0, "", 0, waitAndModify);
        Require(timer != 0, "CreateWaitableTimerEx should create a waitable synchronization timer.");
        let armed = SetWaitableTimerEx(timer, -10000, 0, 0, 0, 0, 10);
        let triggered = WaitForSingleObject(timer, 5000);
        let consumed = WaitForSingleObject(timer, 0);
        let closed = CloseHandle(timer);
        Require(armed and triggered == 0 and consumed == 258 and closed,
            "SetWaitableTimerEx should signal the one-shot timer once.");
    }

    operation VerifyProcessAndThreadHandles(expectedProcessId : Int) : Unit {
        let process = OpenProcess(0x1000, false, expectedProcessId);
        Require(process != 0, "OpenProcess should open the current process for limited queries.");
        let currentThreadId = GetCurrentThreadId();
        let thread = OpenThread(0x0800, false, currentThreadId);
        if thread == 0 {
            let error = GetLastError();
            let _ = CloseHandle(process);
            fail $"OpenThread failed with error {error}.";
        }

        let processId = GetProcessId(process);
        let threadId = GetThreadId(thread);
        let owningProcessId = GetProcessIdOfThread(thread);
        let (countOk, handleCount) = GetProcessHandleCount(process);
        let (timesOk, creation, _, _, _) = GetProcessTimes(process);
        let processClosed = CloseHandle(process);
        let threadClosed = CloseHandle(thread);

        Require(processId == expectedProcessId and threadId == currentThreadId and owningProcessId == expectedProcessId,
            "The handle queries should identify the current thread and its owning process.");
        Require(countOk and handleCount > 0 and timesOk and creation > 0,
            "A process opened for limited queries should provide its handle count and timing.");
        Require(processClosed and threadClosed, "CloseHandle should close both opened handles.");

        let invalidProcess = GetProcessId(0);
        let processError = GetLastError();
        let invalidThread = GetThreadId(0);
        let threadError = GetLastError();
        Require(invalidProcess == 0 and processError == 6 and invalidThread == 0 and threadError == 6,
            "The ID queries should reject null handles.");
    }

    operation VerifyChildProcess(executable : String, commandLine : String) : Unit {
        let createNoWindow = 0x08000000;
        let (ok, child) = CreateProcess(executable, commandLine, "", false, createNoWindow);
        let creationError = GetLastError();
        Require(ok, $"CreateProcess should launch the test child. Error {creationError}.");
        let processId = GetProcessId(child::ProcessHandle);
        let threadId = GetThreadId(child::ThreadHandle);
        let waited = WaitForSingleObject(child::ProcessHandle, 5000);
        let (exitOk, exitCode) = GetExitCodeProcess(child::ProcessHandle);
        let processClosed = CloseHandle(child::ProcessHandle);
        let threadClosed = CloseHandle(child::ThreadHandle);
        Require(processId > 0 and processId == child::ProcessId and threadId > 0 and threadId == child::ThreadId,
            "CreateProcess should report the IDs associated with the returned handles.");
        Require(waited == 0 and exitOk and exitCode == 23 and processClosed and threadClosed,
            "The child should exit with code 23 and both handles should close.");
    }

    operation VerifyNativeThread(callback : Int) : Unit {
        let createSuspended = 4;
        let (thread, threadId) = CreateThread(0, 0, callback, 37, createSuspended);
        Require(thread != 0, "CreateThread should return the initially suspended thread.");
        let actualId = GetThreadId(thread);
        let initiallySuspended = WaitForSingleObject(thread, 0);
        let (activeOk, activeCode) = GetExitCodeThread(thread);
        let previousSuspendCount = SuspendThread(thread);
        let firstResumeCount = ResumeThread(thread);
        let stillSuspended = WaitForSingleObject(thread, 0);
        let secondResumeCount = ResumeThread(thread);
        let waited = WaitForSingleObject(thread, 5000);
        let (exitOk, exitCode) = GetExitCodeThread(thread);
        let closed = CloseHandle(thread);
        Require(actualId > 0 and actualId == threadId, "CreateThread should return the new thread's ID.");
        Require(initiallySuspended == 258 and activeOk and activeCode == 259,
            "The thread should still be active before its callback starts.");
        Require(previousSuspendCount == 1 and firstResumeCount == 2 and stillSuspended == 258 and secondResumeCount == 1,
            "SuspendThread and ResumeThread should track the suspension count.");
        Require(waited == 0 and exitOk and exitCode == 37 and closed,
            "The native callback should return the supplied context as its exit code.");

        let invalidSuspend = SuspendThread(0);
        let suspendError = GetLastError();
        let invalidResume = ResumeThread(0);
        let resumeError = GetLastError();
        Require(invalidSuspend == 0xFFFFFFFF and suspendError == 6 and invalidResume == 0xFFFFFFFF and resumeError == 6,
            "SuspendThread and ResumeThread should reject null handles.");
    }

    operation VerifyProcessAndThreadTimes(expectedProcessCreation : Int) : Unit {
        let process = GetCurrentProcess();
        let thread = GetCurrentThread();
        let (processOk, processCreation, _, processKernel, processUser) = GetProcessTimes(process);
        let (threadOk, threadCreation, _, threadKernel, threadUser) = GetThreadTimes(thread);
        let now = GetSystemTimeAsFileTime();

        Require(process != 0 and processOk and processCreation == expectedProcessCreation,
            "GetProcessTimes should report the host process creation time.");
        Require(thread != 0 and threadOk and threadCreation >= processCreation and threadCreation <= now,
            "GetThreadTimes should report the calling thread's creation time.");
        Require(processKernel >= 0 and processUser >= 0 and threadKernel >= 0 and threadUser >= 0,
            "Process and thread CPU times should be nonnegative.");

        let (invalidProcess, _, _, _, _) = GetProcessTimes(0);
        let processError = GetLastError();
        let (invalidThread, _, _, _, _) = GetThreadTimes(0);
        let threadError = GetLastError();
        Require(not invalidProcess and processError == 6 and not invalidThread and threadError == 6,
            "Process and thread timing should report ERROR_INVALID_HANDLE for a null handle.");
    }

    operation VerifySynchronizationLocks(criticalSection : Int, srwLock : Int, singleProcessor : Bool) : Unit {
        InitializeCriticalSection(criticalSection);
        EnterCriticalSection(criticalSection);
        let recursive = TryEnterCriticalSection(criticalSection);
        if recursive {
            LeaveCriticalSection(criticalSection);
        }
        LeaveCriticalSection(criticalSection);
        DeleteCriticalSection(criticalSection);
        Require(recursive, "The thread owning a critical section should be able to enter it again.");

        Require(InitializeCriticalSectionAndSpinCount(criticalSection, 0), "The spin-count initializer should succeed.");
        let _ = SetCriticalSectionSpinCount(criticalSection, 100);
        let previousSpinCount = SetCriticalSectionSpinCount(criticalSection, 200);
        DeleteCriticalSection(criticalSection);
        Require(previousSpinCount == 100 or (singleProcessor and previousSpinCount == 0),
            "SetCriticalSectionSpinCount should return the configured count or zero on a single-processor system.");

        Require(InitializeCriticalSectionEx(criticalSection, 0, 0), "The extended initializer should succeed.");
        let extendedAcquired = TryEnterCriticalSection(criticalSection);
        if extendedAcquired {
            LeaveCriticalSection(criticalSection);
        }
        DeleteCriticalSection(criticalSection);
        Require(extendedAcquired, "An extended-initialized critical section should be available.");

        InitializeSRWLock(srwLock);
        AcquireSRWLockExclusive(srwLock);
        ReleaseSRWLockExclusive(srwLock);
        AcquireSRWLockShared(srwLock);
        ReleaseSRWLockShared(srwLock);
        let exclusive = TryAcquireSRWLockExclusive(srwLock);
        if exclusive {
            ReleaseSRWLockExclusive(srwLock);
        }
        let shared = TryAcquireSRWLockShared(srwLock);
        if shared {
            ReleaseSRWLockShared(srwLock);
        }
        Require(exclusive and shared, "Both try-acquire modes should succeed after the previous owner releases the lock.");
    }

    operation VerifyEvent() : Unit {
        let handle = CreateEvent(0, true, false, "");
        Require(handle != 0, "CreateEvent should return a valid handle.");
        let initial = WaitForSingleObject(handle, 0);
        let setOk = SetEvent(handle);
        let signaled = WaitForSingleObject(handle, 0);
        let reset = ResetEvent(handle);
        let afterReset = WaitForSingleObject(handle, 0);
        let closed = CloseHandle(handle);

        Require(initial == 258, "The initial event wait should time out.");
        Require(setOk and signaled == 0, "SetEvent should signal the event.");
        Require(reset and afterReset == 258, "ResetEvent should clear the signal.");
        Require(closed, "CloseHandle should close the event.");
    }

    operation VerifyMutex() : Unit {
        let mutex = CreateMutex(0, true, "");
        Require(mutex != 0, "CreateMutex should return an owned mutex.");
        let released = ReleaseMutex(mutex);
        let closed = CloseHandle(mutex);
        Require(released, "ReleaseMutex should release the owned mutex.");
        Require(closed, "CloseHandle should close the mutex.");
    }

    operation VerifySemaphoreAndMultipleWait() : Unit {
        let eventHandle = CreateEvent(0, true, false, "");
        Require(eventHandle != 0, "CreateEvent should return a valid handle.");
        let semaphore = CreateSemaphore(0, 0, 2, "");
        if semaphore == 0 {
            let error = GetLastError();
            let _ = CloseHandle(eventHandle);
            fail $"CreateSemaphore failed with error {error}.";
        }

        let (released, previousCount) = ReleaseSemaphore(semaphore, 1);
        let signaledIndex = WaitForMultipleObjects([eventHandle, semaphore], false, 0);
        let afterAcquire = WaitForSingleObject(semaphore, 0);
        let closedSemaphore = CloseHandle(semaphore);
        let closedEvent = CloseHandle(eventHandle);
        Require(released and previousCount == 0, "ReleaseSemaphore should report its previous count.");
        Require(signaledIndex == 1, "WaitForMultipleObjects should identify the second handle.");
        Require(afterAcquire == 258, "A successful wait should consume the semaphore count.");
        Require(closedSemaphore and closedEvent, "CloseHandle should close both handles.");
    }

    operation ArmCallbackWait(callback : Int) : (Int, Int) {
        let eventHandle = CreateEvent(0, true, true, "");
        Require(eventHandle != 0, "CreateEvent should return a signaled event for the callback.");
        let wait = CreateThreadpoolWait(callback, 0, 0);
        if wait == 0 {
            let error = GetLastError();
            let _ = CloseHandle(eventHandle);
            fail $"CreateThreadpoolWait failed with error {error}.";
        }
        SetThreadpoolWait(wait, eventHandle, 0);
        return (wait, eventHandle);
    }

    operation CloseCallbackWait(wait : Int, eventHandle : Int) : Unit {
        SetThreadpoolWait(wait, 0, 0);
        WaitForThreadpoolWaitCallbacks(wait, true);
        CloseThreadpoolWait(wait);
        Require(CloseHandle(eventHandle), "CloseHandle should close the callback event.");
    }

    operation VerifyProcess(expectedProcessId : Int) : Unit {
        Require(GetCurrentProcessId() == expectedProcessId, "GetCurrentProcessId should identify the C# host process.");
        Require(GetCurrentThreadId() > 0, "GetCurrentThreadId should return a thread ID.");
        Require(GetCommandLine() != "", "GetCommandLine should return the host command line.");
        let (moduleLength, modulePath) = GetModuleFileName(0, 32768);
        Require(moduleLength > 0 and modulePath != "", "GetModuleFileName should return the executable path.");
        let (computerOk, computerLength, computerName) = GetComputerName(256);
        Require(computerOk and computerLength > 0 and computerName != "", "GetComputerName should return the machine name.");
        OutputDebugString("Q# Win32 test invoked OutputDebugString.");
    }

    operation VerifyWaitableTimer(name : String) : Unit {
        let timer = CreateWaitableTimer(0, false, name);
        Require(timer != 0, "CreateWaitableTimer should create a named synchronization timer.");
        let synchronize = 0x00100000;
        let opened = OpenWaitableTimer(synchronize, false, name);
        if opened == 0 {
            let error = GetLastError();
            let _ = CloseHandle(timer);
            fail $"OpenWaitableTimer failed with error {error}.";
        }

        let initial = WaitForSingleObject(opened, 0);
        let armed = SetWaitableTimer(timer, -10000, 0);
        let triggered = WaitForSingleObject(opened, 5000);
        let consumed = WaitForSingleObject(opened, 0);
        let armedAgain = SetWaitableTimer(timer, -3000000, 0);
        let canceled = CancelWaitableTimer(timer);
        let afterCancel = WaitForSingleObject(opened, 600);
        let closedOpened = CloseHandle(opened);
        let closedTimer = CloseHandle(timer);

        Require(initial == 258, "A new timer should start unsignaled.");
        Require(armed and triggered == 0 and consumed == 258,
            "A one-shot synchronization timer should signal the opened handle once.");
        Require(armedAgain and canceled and afterCancel == 258,
            "A canceled timer should stay unsignaled beyond its due time.");
        Require(closedOpened and closedTimer, "CloseHandle should close both timer handles.");

        let missing = OpenWaitableTimer(synchronize, false, name);
        let missingError = GetLastError();
        Require(missing == 0 and missingError == 2, "The timer should be gone after its last handle is closed.");
    }
}
