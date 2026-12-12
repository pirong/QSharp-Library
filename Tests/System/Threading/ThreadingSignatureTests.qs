namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation VerifyProcessorQueries(storage : Int) : Unit {
        let groups = GetActiveProcessorGroupCount();
        let maxGroups = GetMaximumProcessorGroupCount();
        let maxProcessors = GetMaximumProcessorCount(65535);
        let activeProcessors = GetActiveProcessorCount(65535);
        Require(groups >= 1 and maxGroups >= groups and maxProcessors >= activeProcessors,
            "Processor topology limits should include all active groups and processors.");

        GetCurrentProcessorNumberEx(storage);
        GetCurrentThreadStackLimits(storage + 16, storage + 32);
        Require(GetNumaHighestNodeNumber(storage + 48), "Windows should report the highest NUMA node.");
        Require(GetNumaProcessorNodeEx(storage, storage + 64), "The current processor should map to a NUMA node.");
        Require(not IsProcessorFeaturePresent(65535), "Windows should reject an unknown processor feature.");
        Require(not IsThreadAFiber(), "The test thread should start as a regular thread.");
    }

    operation VerifyNumaNode(node : Int, storage : Int) : Unit {
        Require(GetNumaNodeProcessorMaskEx(node, storage), "Windows should report the node's processor mask.");
        Require(GetNumaAvailableMemoryNodeEx(node, storage + 16), "Windows should report available memory for the node.");
    }

    operation VerifyProcessQueries(storage : Int, processId : Int) : Unit {
        let process = GetCurrentProcess();
        let thread = GetCurrentThread();
        Require(GetProcessAffinityMask(process, storage, storage + 16), "The current process should have affinity masks.");
        Require(GetProcessPriorityBoost(process, storage + 32), "Windows should report process priority boost state.");
        Require(GetThreadPriorityBoost(thread, storage + 48), "Windows should report thread priority boost state.");
        Require(GetProcessShutdownParameters(storage + 64, storage + 80), "Windows should report shutdown settings.");
        Require(GetProcessVersion(processId) > 0, "Windows should return the process executable subsystem version.");
        Require(GetProcessWorkingSetSize(process, storage + 96, storage + 112), "Windows should report working set limits.");
        Require(IsProcessCritical(process, storage + 128), "The current process should support the critical-state query.");
        Require(IsWow64Process(process, storage + 144), "Windows should report the process WOW64 state.");
        Require(IsWow64Process2(process, storage + 160, storage + 176), "Windows should report process and native architectures.");
        Require(GetThreadIdealProcessorEx(thread, storage + 192), "Windows should report the thread's ideal processor.");
        Require(GetProcessGroupAffinity(process, storage + 208, storage + 224), "Windows should report the process processor groups.");
    }

    operation VerifyThreadpoolConfiguration(storage : Int) : Unit {
        let pool = CreateThreadpool(0);
        Require(pool != 0, "Windows should create a private thread pool.");
        SetThreadpoolThreadMaximum(pool, 2);
        let minimumSet = SetThreadpoolThreadMinimum(pool, 1);
        let stackSet = SetThreadpoolStackInformation(pool, storage);
        let stackRead = QueryThreadpoolStackInformation(pool, storage + 16);
        CloseThreadpool(pool);
        Require(minimumSet and stackSet and stackRead, "Windows should accept and report the private thread pool configuration.");

        let group = CreateThreadpoolCleanupGroup();
        Require(group != 0, "Windows should create a cleanup group.");
        CloseThreadpoolCleanupGroupMembers(group, true, 0);
        CloseThreadpoolCleanupGroup(group);
    }

    operation VerifyAnsiSynchronization(ansiName : Int, wideName : Int) : Unit {
        let ansiBoundary = CreateBoundaryDescriptorA(ansiName, 0);
        let wideBoundary = CreateBoundaryDescriptorW(wideName, 0);
        if ansiBoundary != 0 { DeleteBoundaryDescriptor(ansiBoundary); }
        if wideBoundary != 0 { DeleteBoundaryDescriptor(wideBoundary); }
        Require(ansiBoundary != 0 and wideBoundary != 0, "Both boundary descriptor variants should allocate a descriptor.");

        let ready = CreateSemaphoreA(0, 1, 1, 0);
        let pending = CreateSemaphoreExA(0, 0, 1, 0, 0, 0x100002);
        Require(ready != 0 and pending != 0, "Both ANSI semaphore variants should create handles.");
        let acquired = SignalObjectAndWait(pending, ready, -1, false);
        let signaled = WaitForSingleObject(pending, 0);
        let consumed = WaitForSingleObject(ready, 0);
        let readyClosed = CloseHandle(ready);
        let pendingClosed = CloseHandle(pending);
        Require(acquired == 0 and signaled == 0 and consumed == 258 and readyClosed and pendingClosed,
            "SignalObjectAndWait should signal one semaphore and consume the other.");

        let timer = CreateWaitableTimerA(0, true, ansiName);
        Require(timer != 0, "CreateWaitableTimerA should create a named timer.");
        let opened = OpenWaitableTimerA(0x100000, false, ansiName);
        let timerClosed = CloseHandle(timer);
        Require(opened != 0 and timerClosed, "OpenWaitableTimerA should find the named timer.");
        Require(CloseHandle(opened), "The opened timer handle should close.");
        let extended = CreateWaitableTimerExA(0, 0, 0, 0x100000);
        Require(extended != 0, "CreateWaitableTimerExA should create an unnamed timer.");
        Require(CloseHandle(extended), "The unnamed timer should close.");

        let queue = CreateTimerQueue();
        Require(queue != 0, "Windows should create a timer queue.");
        Require(DeleteTimerQueue(queue), "A private timer queue should be deletable.");
        let otherQueue = CreateTimerQueue();
        Require(otherQueue != 0, "Windows should create a second timer queue.");
        Require(DeleteTimerQueueEx(otherQueue, -1), "The extended delete should close a private timer queue.");
    }
}
