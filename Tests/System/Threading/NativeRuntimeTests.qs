namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyNativeListsAndBarrier(storage : Int) : Unit {
        let first = storage + 16;
        let second = storage + 32;
        InitializeSListHead(storage);
        Require(QueryDepthSList(storage) == 0, "A new list should be empty.");
        Require(InterlockedPushEntrySList(storage, first) == 0, "A push on an empty list has no previous head.");
        Require(InterlockedPushEntrySList(storage, second) == first, "The next push should return the previous entry.");
        Require(QueryDepthSList(storage) == 2, "Both pushes should count toward list depth.");
        Require(InterlockedPopEntrySList(storage) == second, "Pop should remove the latest entry.");
        Require(InterlockedFlushSList(storage) == first, "Flush should return the remaining entry.");
        Require(InterlockedPushListSListEx(storage, storage + 128, storage + 144, 2) == 0, "A chain should prepend to the empty list.");
        Require(QueryDepthSList(storage) == 2, "The chain should restore both entries.");
        Require(InterlockedFlushSList(storage) == storage + 128, "Flushing the chain should recover its head.");
        Require(QueryDepthSList(storage) == 0, "Flush should leave the list empty.");

        let barrier = storage + 64;
        Require(InitializeSynchronizationBarrier(barrier, 1, 0), "Windows should initialize a single-participant barrier.");
        let leader = EnterSynchronizationBarrier(barrier, 0);
        let deleted = DeleteSynchronizationBarrier(barrier);
        Require(leader and deleted, "The only participant should release the barrier and permit deletion.");
    }

    operation VerifyNativeInitOnce(storage : Int, callback : Int) : Unit {
        InitOnceInitialize(storage);
        Require(InitOnceBeginInitialize(storage, 0, storage + 16, storage + 32), "The first begin should start initialization.");
        Require(InitOnceComplete(storage, 0, storage + 64), "Complete should publish the aligned context.");
        Require(InitOnceBeginInitialize(storage, 1, storage + 20, storage + 48), "Check-only should find the completed context.");

        InitOnceInitialize(storage + 80);
        Require(InitOnceExecuteOnce(storage + 80, callback, storage + 112, storage + 96), "ExecuteOnce should publish the callback context.");
        Require(InitOnceExecuteOnce(storage + 80, callback, storage + 112, storage + 104), "ExecuteOnce should reuse the completed context.");
    }

    operation VerifyAdditionalThreadQueries(storage : Int, path : Int, machine : Int) : Unit {
        let process = GetCurrentProcess();
        let thread = GetCurrentThread();
        GetStartupInfoA(storage);
        GetStartupInfoW(storage + 128);
        Require(GetSystemTimes(storage + 256, storage + 272, storage + 288), "Windows should return system CPU times.");
        Require(GetThreadGroupAffinity(thread, storage + 304), "The current thread should have group affinity.");
        Require(GetThreadInformation(thread, 0, storage + 320, 4), "Windows should return thread memory priority.");
        Require(GetThreadIOPendingFlag(thread, storage + 336), "Windows should return the thread I/O flag.");
        Require(GetProcessInformation(process, 0, storage + 352, 4), "Windows should return process memory priority.");
        Require(GetProcessMitigationPolicy(process, 6, storage + 368, 4), "Windows should return process extension-point policy.");
        Require(QueryProcessAffinityUpdateMode(process, storage + 384), "Windows should return affinity update flags.");
        Require(QueryFullProcessImageNameA(process, 0, path, storage + 400), "The ANSI image query should name this process.");
        Require(GetNumaAvailableMemoryNode(0, storage + 416), "Windows should report available memory for NUMA node zero.");
        Require(GetNumaNodeProcessorMask(0, storage + 432), "Windows should report the legacy mask for NUMA node zero.");
        Require(GetNumaNodeProcessorMask2(0, storage + 512, 64, storage + 448), "Windows should report the group masks for NUMA node zero.");
        Require(GetNumaProcessorNode(0, storage + 464), "Windows should map logical processor zero to a NUMA node.");
        Require(GetProcessDefaultCpuSets(process, storage + 2048, 256, storage + 480), "Windows should report the process CPU-set IDs.");
        Require(GetThreadSelectedCpuSets(thread, storage + 2048, 256, storage + 480), "Windows should report the thread CPU-set IDs.");
        Require(GetProcessDefaultCpuSetMasks(process, storage + 2048, 64, storage + 480), "Windows should report the process CPU-set masks.");
        Require(GetThreadSelectedCpuSetMasks(thread, storage + 2048, 64, storage + 480), "Windows should report the thread CPU-set masks.");
        Require(GetMachineTypeAttributes(machine, storage + 496) == 0, "Windows should report the host machine's capabilities.");
        Require(not IsImmersiveProcess(process), "The console test host should not be an immersive process.");
        let guiHandles = GetGuiResources(process, 0);
        let guiError = GetLastError();
        Require(guiHandles > 0 or guiError == 0, "The current process's GUI resource count should be queryable.");
        Require(OpenProcessToken(process, 8, storage + 3216), "The process should allow query access to its token.");
        let threadToken = OpenThreadToken(thread, 8, true, storage + 3232);
        let tokenError = GetLastError();
        Require(not threadToken and tokenError == 1008, "A non-impersonating thread should have no separate token.");
    }

    operation VerifyNativeTimerQueue(storage : Int, callback : Int) : Int {
        let queue = CreateTimerQueue();
        Require(queue != 0, "Windows should allocate a private timer queue.");
        let added = CreateTimerQueueTimer(storage, queue, callback, 41, 60000, 0, 0);
        if not added { let _ = DeleteTimerQueueEx(queue, -1); }
        Require(added, "Windows should create a timer in the private queue.");
        return queue;
    }

    operation VerifyNativeTimerQueueCleanup(queue : Int, timer : Int) : Unit {
        let changed = ChangeTimerQueueTimer(queue, timer, 60000, 0);
        let deleted = DeleteTimerQueueTimer(queue, timer, -1);
        Require(changed and deleted, "Windows should reschedule and then delete the queued timer.");
    }

    operation VerifyNativePoolTimer(callback : Int, dueTime : Int) : Unit {
        let timer = CreateThreadpoolTimer(callback, 42, 0);
        Require(timer != 0, "Windows should allocate a private thread-pool timer.");
        let initiallySet = IsThreadpoolTimerSet(timer);
        SetThreadpoolTimer(timer, dueTime, 0, 0);
        let armed = IsThreadpoolTimerSet(timer);
        let disarmed = SetThreadpoolTimerEx(timer, 0, 0, 0);
        WaitForThreadpoolTimerCallbacks(timer, true);
        let stillSet = IsThreadpoolTimerSet(timer);
        CloseThreadpoolTimer(timer);
        Require(not initiallySet and armed and disarmed and not stillSet, "The timer should arm and disarm without firing.");
    }

    operation VerifyNativePoolIo(path : String, callback : Int) : Unit {
        let file = CreateFile(path, 0xC0000000, 7, 0, 1, 0x40000080, 0);
        Require(file != -1, "The test should own an overlapped file handle.");
        let io = CreateThreadpoolIo(file, callback, 0, 0);
        if io == 0 { let _ = CloseHandle(file); }
        Require(io != 0, "Windows should bind the file to a private thread-pool I/O object.");
        StartThreadpoolIo(io);
        CancelThreadpoolIo(io);
        WaitForThreadpoolIoCallbacks(io, false);
        CloseThreadpoolIo(io);
        Require(CloseHandle(file), "The private file should close after the I/O object.");
    }
}
