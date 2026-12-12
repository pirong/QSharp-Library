namespace QSharp.Win32 {
    newtype ProcessIoCounters = (
        ReadOperationCount : Int,
        WriteOperationCount : Int,
        OtherOperationCount : Int,
        ReadTransferCount : Int,
        WriteTransferCount : Int,
        OtherTransferCount : Int
    );

    newtype CreatedProcess = (
        ProcessHandle : Int,
        ThreadHandle : Int,
        ProcessId : Int,
        ThreadId : Int
    );

    operation AcquireSRWLockExclusive(srwLock : Int) : Unit { body intrinsic; }

    operation AcquireSRWLockShared(srwLock : Int) : Unit { body intrinsic; }

    operation AddIntegrityLabelToBoundaryDescriptor(boundarydescriptor : Int, integritylabel : Int) : Bool { body intrinsic; }

    operation AddSIDToBoundaryDescriptor(boundarydescriptor : Int, requiredsid : Int) : Bool { body intrinsic; }

    operation AttachThreadInput(idattach : Int, idattachto : Int, fattach : Bool) : Bool { body intrinsic; }

    operation AvQuerySystemResponsiveness(avrthandle : Int, systemresponsivenessvalue : Int) : Bool { body intrinsic; }

    operation AvRevertMmThreadCharacteristics(avrthandle : Int) : Bool { body intrinsic; }

    operation AvRtCreateThreadOrderingGroup(context : Int, period : Int, threadorderingguid : Int, timeout : Int) : Bool { body intrinsic; }

    operation AvRtCreateThreadOrderingGroupExA(context : Int, period : Int, threadorderingguid : Int, timeout : Int, taskname : Int) : Bool { body intrinsic; }

    operation AvRtCreateThreadOrderingGroupExW(context : Int, period : Int, threadorderingguid : Int, timeout : Int, taskname : Int) : Bool { body intrinsic; }

    operation AvRtDeleteThreadOrderingGroup(context : Int) : Bool { body intrinsic; }

    operation AvRtJoinThreadOrderingGroup(context : Int, threadorderingguid : Int, before : Bool) : Bool { body intrinsic; }

    operation AvRtLeaveThreadOrderingGroup(context : Int) : Bool { body intrinsic; }

    operation AvRtWaitOnThreadOrderingGroup(context : Int) : Bool { body intrinsic; }

    operation AvSetMmMaxThreadCharacteristicsA(firsttask : Int, secondtask : Int, taskindex : Int) : Int { body intrinsic; }

    operation AvSetMmMaxThreadCharacteristicsW(firsttask : Int, secondtask : Int, taskindex : Int) : Int { body intrinsic; }

    operation AvSetMmThreadCharacteristicsA(taskname : Int, taskindex : Int) : Int { body intrinsic; }

    operation AvSetMmThreadCharacteristicsW(taskname : Int, taskindex : Int) : Int { body intrinsic; }

    operation AvSetMmThreadPriority(avrthandle : Int, priority : Int) : Bool { body intrinsic; }

    operation CallbackMayRunLong(pci : Int) : Bool { body intrinsic; }

    operation CancelThreadpoolIo(pio : Int) : Unit { body intrinsic; }

    operation CancelTimerQueueTimer(timerqueue : Int, timer : Int) : Bool { body intrinsic; }

    operation CancelWaitableTimer(handle : Int) : Bool { body intrinsic; }

    operation ChangeTimerQueueTimer(timerqueue : Int, timer : Int, duetime : Int, period : Int) : Bool { body intrinsic; }

    operation ClosePrivateNamespace(handle : Int, flags : Int) : Bool { body intrinsic; }

    operation CloseThreadpool(ptpp : Int) : Unit { body intrinsic; }

    operation CloseThreadpoolCleanupGroup(ptpcg : Int) : Unit { body intrinsic; }

    operation CloseThreadpoolCleanupGroupMembers(ptpcg : Int, fcancelpendingcallbacks : Bool, pvcleanupcontext : Int) : Unit { body intrinsic; }

    operation CloseThreadpoolIo(pio : Int) : Unit { body intrinsic; }

    operation CloseThreadpoolTimer(pti : Int) : Unit { body intrinsic; }

    operation CloseThreadpoolWait(wait : Int) : Unit { body intrinsic; }

    operation CloseThreadpoolWork(pwk : Int) : Unit { body intrinsic; }

    operation ConvertFiberToThread() : Bool { body intrinsic; }

    operation ConvertThreadToFiber(lpparameter : Int) : Int { body intrinsic; }

    operation ConvertThreadToFiberEx(lpparameter : Int, dwflags : Int) : Int { body intrinsic; }

    operation CreateBoundaryDescriptorA(name : Int, flags : Int) : Int { body intrinsic; }

    operation CreateBoundaryDescriptorW(name : Int, flags : Int) : Int { body intrinsic; }

    operation CreateEvent(attributes : Int, manualReset : Bool, initialState : Bool, name : String) : Int { body intrinsic; }

    operation CreateEventA(attributes : Int, manualReset : Bool, initialState : Bool, name : String) : Int { body intrinsic; }

    operation CreateEventEx(attributes : Int, name : String, flags : Int, desiredAccess : Int) : Int { body intrinsic; }

    operation CreateEventExA(attributes : Int, name : String, flags : Int, desiredAccess : Int) : Int { body intrinsic; }

    operation CreateFiber(dwstacksize : Int, lpstartaddress : Int, lpparameter : Int) : Int { body intrinsic; }

    operation CreateFiberEx(dwstackcommitsize : Int, dwstackreservesize : Int, dwflags : Int, lpstartaddress : Int,
        lpparameter : Int) : Int { body intrinsic; }

    operation CreateMutex(attributes : Int, initialOwner : Bool, name : String) : Int { body intrinsic; }

    operation CreateMutexA(attributes : Int, initialOwner : Bool, name : String) : Int { body intrinsic; }

    operation CreateMutexEx(attributes : Int, name : String, flags : Int, desiredAccess : Int) : Int { body intrinsic; }

    operation CreateMutexExA(attributes : Int, name : String, flags : Int, desiredAccess : Int) : Int { body intrinsic; }

    operation CreatePrivateNamespaceA(lpprivatenamespaceattributes : Int, lpboundarydescriptor : Int, lpaliasprefix : Int) : Int { body intrinsic; }

    operation CreatePrivateNamespaceW(lpprivatenamespaceattributes : Int, lpboundarydescriptor : Int, lpaliasprefix : Int) : Int { body intrinsic; }

    operation CreateProcess(applicationName : String, commandLine : String, currentDirectory : String,
        inheritHandles : Bool, creationFlags : Int) : (Bool, CreatedProcess) { body intrinsic; }

    operation CreateProcessA(lpapplicationname : Int, lpcommandline : Int, lpprocessattributes : Int, lpthreadattributes : Int,
        binherithandles : Bool, dwcreationflags : Int, lpenvironment : Int, lpcurrentdirectory : Int,
        lpstartupinfo : Int, lpprocessinformation : Int) : Bool { body intrinsic; }

    operation CreateProcessAsUserA(htoken : Int, lpapplicationname : Int, lpcommandline : Int, lpprocessattributes : Int,
        lpthreadattributes : Int, binherithandles : Bool, dwcreationflags : Int, lpenvironment : Int,
        lpcurrentdirectory : Int, lpstartupinfo : Int, lpprocessinformation : Int) : Bool { body intrinsic; }

    operation CreateProcessAsUserW(htoken : Int, lpapplicationname : Int, lpcommandline : Int, lpprocessattributes : Int,
        lpthreadattributes : Int, binherithandles : Bool, dwcreationflags : Int, lpenvironment : Int,
        lpcurrentdirectory : Int, lpstartupinfo : Int, lpprocessinformation : Int) : Bool { body intrinsic; }

    operation CreateProcessWithLogonW(lpusername : Int, lpdomain : Int, lppassword : Int, dwlogonflags : Int, lpapplicationname : Int,
        lpcommandline : Int, dwcreationflags : Int, lpenvironment : Int, lpcurrentdirectory : Int,
        lpstartupinfo : Int, lpprocessinformation : Int) : Bool { body intrinsic; }

    operation CreateProcessWithTokenW(htoken : Int, dwlogonflags : Int, lpapplicationname : Int, lpcommandline : Int,
        dwcreationflags : Int, lpenvironment : Int, lpcurrentdirectory : Int, lpstartupinfo : Int,
        lpprocessinformation : Int) : Bool { body intrinsic; }

    operation CreateRemoteThread(hprocess : Int, lpthreadattributes : Int, dwstacksize : Int, lpstartaddress : Int, lpparameter : Int,
        dwcreationflags : Int, lpthreadid : Int) : Int { body intrinsic; }

    operation CreateRemoteThreadEx(hprocess : Int, lpthreadattributes : Int, dwstacksize : Int, lpstartaddress : Int, lpparameter : Int,
        dwcreationflags : Int, lpattributelist : Int, lpthreadid : Int) : Int { body intrinsic; }

    operation CreateSemaphore(attributes : Int, initialCount : Int, maximumCount : Int, name : String) : Int { body intrinsic; }

    operation CreateSemaphoreA(lpsemaphoreattributes : Int, linitialcount : Int, lmaximumcount : Int, lpname : Int) : Int { body intrinsic; }

    operation CreateSemaphoreEx(attributes : Int, initialCount : Int, maximumCount : Int, name : String, desiredAccess : Int) : Int { body intrinsic; }

    operation CreateSemaphoreExA(lpsemaphoreattributes : Int, linitialcount : Int, lmaximumcount : Int, lpname : Int, dwflags : Int,
        dwdesiredaccess : Int) : Int { body intrinsic; }

    operation CreateThread(attributes : Int, stackSize : Int, callback : Int, context : Int,
        creationFlags : Int) : (Int, Int) { body intrinsic; }

    operation CreateThreadpool(reserved : Int) : Int { body intrinsic; }

    operation CreateThreadpoolCleanupGroup() : Int { body intrinsic; }

    operation CreateThreadpoolIo(fl : Int, pfnio : Int, pv : Int, pcbe : Int) : Int { body intrinsic; }

    operation CreateThreadpoolTimer(pfnti : Int, pv : Int, pcbe : Int) : Int { body intrinsic; }

    operation CreateThreadpoolWait(callback : Int, context : Int, environment : Int) : Int { body intrinsic; }

    operation CreateThreadpoolWork(pfnwk : Int, pv : Int, pcbe : Int) : Int { body intrinsic; }

    operation CreateTimerQueue() : Int { body intrinsic; }

    operation CreateTimerQueueTimer(phnewtimer : Int, timerqueue : Int, callback : Int, parameter : Int, duetime : Int, period : Int,
        flags : Int) : Bool { body intrinsic; }

    operation CreateUmsCompletionList(umscompletionlist : Int) : Bool { body intrinsic; }

    operation CreateUmsThreadContext(lpumsthread : Int) : Bool { body intrinsic; }

    operation CreateWaitableTimer(attributes : Int, manualReset : Bool, name : String) : Int { body intrinsic; }

    operation CreateWaitableTimerA(lptimerattributes : Int, bmanualreset : Bool, lptimername : Int) : Int { body intrinsic; }

    operation CreateWaitableTimerEx(attributes : Int, name : String, flags : Int, desiredAccess : Int) : Int { body intrinsic; }

    operation CreateWaitableTimerExA(lptimerattributes : Int, lptimername : Int, dwflags : Int, dwdesiredaccess : Int) : Int { body intrinsic; }

    operation DeleteBoundaryDescriptor(boundarydescriptor : Int) : Unit { body intrinsic; }

    operation DeleteCriticalSection(criticalSection : Int) : Unit { body intrinsic; }

    operation DeleteFiber(lpfiber : Int) : Unit { body intrinsic; }

    operation DeleteProcThreadAttributeList(lpattributelist : Int) : Unit { body intrinsic; }

    operation DeleteSynchronizationBarrier(lpbarrier : Int) : Bool { body intrinsic; }

    operation DeleteTimerQueue(timerqueue : Int) : Bool { body intrinsic; }

    operation DeleteTimerQueueEx(timerqueue : Int, completionevent : Int) : Bool { body intrinsic; }

    operation DeleteTimerQueueTimer(timerqueue : Int, timer : Int, completionevent : Int) : Bool { body intrinsic; }

    operation DeleteUmsCompletionList(umscompletionlist : Int) : Bool { body intrinsic; }

    operation DeleteUmsThreadContext(umsthread : Int) : Bool { body intrinsic; }

    operation DequeueUmsCompletionListItems(umscompletionlist : Int, waittimeout : Int, umsthreadlist : Int) : Bool { body intrinsic; }

    operation DisassociateCurrentThreadFromCallback(pci : Int) : Unit { body intrinsic; }

    operation EnterCriticalSection(criticalSection : Int) : Unit { body intrinsic; }

    operation EnterSynchronizationBarrier(lpbarrier : Int, dwflags : Int) : Bool { body intrinsic; }

    operation EnterUmsSchedulingMode(schedulerstartupinfo : Int) : Bool { body intrinsic; }

    operation ExecuteUmsThread(umsthread : Int) : Bool { body intrinsic; }

    operation ExitProcess(uexitcode : Int) : Unit { body intrinsic; }

    operation ExitThread(dwexitcode : Int) : Unit { body intrinsic; }

    operation FlsAlloc(lpcallback : Int) : Int { body intrinsic; }

    operation FlsFree(dwflsindex : Int) : Bool { body intrinsic; }

    operation FlsGetValue(dwflsindex : Int) : Int { body intrinsic; }

    operation FlsSetValue(dwflsindex : Int, lpflsdata : Int) : Bool { body intrinsic; }

    operation FlushProcessWriteBuffers() : Unit { body intrinsic; }

    operation FreeLibraryWhenCallbackReturns(pci : Int, module : Int) : Unit { body intrinsic; }

    operation GetActiveProcessorCount(groupnumber : Int) : Int { body intrinsic; }

    operation GetActiveProcessorGroupCount() : Int { body intrinsic; }

    operation GetCurrentProcess() : Int { body intrinsic; }

    operation GetCurrentProcessId() : Int { body intrinsic; }

    operation GetCurrentProcessorNumber() : Int { body intrinsic; }

    operation GetCurrentProcessorNumberEx(procnumber : Int) : Unit { body intrinsic; }

    operation GetCurrentThread() : Int { body intrinsic; }

    operation GetCurrentThreadId() : Int { body intrinsic; }

    operation GetCurrentThreadStackLimits(lowlimit : Int, highlimit : Int) : Unit { body intrinsic; }

    operation GetCurrentUmsThread() : Int { body intrinsic; }

    operation GetExitCodeProcess(process : Int) : (Bool, Int) { body intrinsic; }

    operation GetExitCodeThread(thread : Int) : (Bool, Int) { body intrinsic; }

    operation GetGuiResources(hprocess : Int, uiflags : Int) : Int { body intrinsic; }

    operation GetMachineTypeAttributes(machine : Int, machinetypeattributes : Int) : Int { body intrinsic; }

    operation GetMaximumProcessorCount(groupnumber : Int) : Int { body intrinsic; }

    operation GetMaximumProcessorGroupCount() : Int { body intrinsic; }

    operation GetNextUmsListItem(umscontext : Int) : Int { body intrinsic; }

    operation GetNumaAvailableMemoryNode(node : Int, availablebytes : Int) : Bool { body intrinsic; }

    operation GetNumaAvailableMemoryNodeEx(node : Int, availablebytes : Int) : Bool { body intrinsic; }

    operation GetNumaHighestNodeNumber(highestnodenumber : Int) : Bool { body intrinsic; }

    operation GetNumaNodeNumberFromHandle(hfile : Int, nodenumber : Int) : Bool { body intrinsic; }

    operation GetNumaNodeProcessorMask(node : Int, processormask : Int) : Bool { body intrinsic; }

    operation GetNumaNodeProcessorMask2(nodenumber : Int, processormasks : Int, processormaskcount : Int, requiredmaskcount : Int) : Bool { body intrinsic; }

    operation GetNumaNodeProcessorMaskEx(node : Int, processormask : Int) : Bool { body intrinsic; }

    operation GetNumaProcessorNode(processor : Int, nodenumber : Int) : Bool { body intrinsic; }

    operation GetNumaProcessorNodeEx(processor : Int, nodenumber : Int) : Bool { body intrinsic; }

    operation GetNumaProximityNode(proximityid : Int, nodenumber : Int) : Bool { body intrinsic; }

    operation GetNumaProximityNodeEx(proximityid : Int, nodenumber : Int) : Bool { body intrinsic; }

    operation GetPriorityClass(hprocess : Int) : Int { body intrinsic; }

    operation GetProcessAffinityMask(hprocess : Int, lpprocessaffinitymask : Int, lpsystemaffinitymask : Int) : Bool { body intrinsic; }

    operation GetProcessDefaultCpuSetMasks(process : Int, cpusetmasks : Int, cpusetmaskcount : Int, requiredmaskcount : Int) : Bool { body intrinsic; }

    operation GetProcessDefaultCpuSets(process : Int, cpusetids : Int, cpusetidcount : Int, requiredidcount : Int) : Bool { body intrinsic; }

    operation GetProcessDEPPolicy(hprocess : Int, lpflags : Int, lppermanent : Int) : Bool { body intrinsic; }

    operation GetProcessGroupAffinity(hprocess : Int, groupcount : Int, grouparray : Int) : Bool { body intrinsic; }

    operation GetProcessHandleCount(process : Int) : (Bool, Int) { body intrinsic; }

    operation GetProcessHandleFromHwnd(hwnd : Int) : Int { body intrinsic; }

    operation GetProcessId(process : Int) : Int { body intrinsic; }

    operation GetProcessIdOfThread(thread : Int) : Int { body intrinsic; }

    operation GetProcessInformation(hprocess : Int, processinformationclass : Int, processinformation : Int, processinformationsize : Int) : Bool { body intrinsic; }

    operation GetProcessIoCounters(process : Int) : (Bool, ProcessIoCounters) { body intrinsic; }

    operation GetProcessMitigationPolicy(hprocess : Int, mitigationpolicy : Int, lpbuffer : Int, dwlength : Int) : Bool { body intrinsic; }

    operation GetProcessPriorityBoost(hprocess : Int, pdisablepriorityboost : Int) : Bool { body intrinsic; }

    operation GetProcessShutdownParameters(lpdwlevel : Int, lpdwflags : Int) : Bool { body intrinsic; }

    operation GetProcessTimes(handle : Int) : (Bool, Int, Int, Int, Int) { body intrinsic; }

    operation GetProcessVersion(processid : Int) : Int { body intrinsic; }

    operation GetProcessWorkingSetSize(hprocess : Int, lpminimumworkingsetsize : Int, lpmaximumworkingsetsize : Int) : Bool { body intrinsic; }

    operation GetStartupInfoA(lpstartupinfo : Int) : Unit { body intrinsic; }

    operation GetStartupInfoW(lpstartupinfo : Int) : Unit { body intrinsic; }

    operation GetSystemTimes(lpidletime : Int, lpkerneltime : Int, lpusertime : Int) : Bool { body intrinsic; }

    operation GetThreadDescription(thread : Int) : (Int, String) { body intrinsic; }

    operation GetThreadGroupAffinity(hthread : Int, groupaffinity : Int) : Bool { body intrinsic; }

    operation GetThreadId(thread : Int) : Int { body intrinsic; }

    operation GetThreadIdealProcessorEx(hthread : Int, lpidealprocessor : Int) : Bool { body intrinsic; }

    operation GetThreadInformation(hthread : Int, threadinformationclass : Int, threadinformation : Int, threadinformationsize : Int) : Bool { body intrinsic; }

    operation GetThreadIOPendingFlag(hthread : Int, lpioispending : Int) : Bool { body intrinsic; }

    operation GetThreadPriority(hthread : Int) : Int { body intrinsic; }

    operation GetThreadPriorityBoost(hthread : Int, pdisablepriorityboost : Int) : Bool { body intrinsic; }

    operation GetThreadSelectedCpuSetMasks(thread : Int, cpusetmasks : Int, cpusetmaskcount : Int, requiredmaskcount : Int) : Bool { body intrinsic; }

    operation GetThreadSelectedCpuSets(thread : Int, cpusetids : Int, cpusetidcount : Int, requiredidcount : Int) : Bool { body intrinsic; }

    operation GetThreadTimes(handle : Int) : (Bool, Int, Int, Int, Int) { body intrinsic; }

    operation GetUmsCompletionListEvent(umscompletionlist : Int, umscompletionevent : Int) : Bool { body intrinsic; }

    operation GetUmsSystemThreadInformation(threadhandle : Int, systemthreadinfo : Int) : Bool { body intrinsic; }

    operation InitializeConditionVariable(conditionvariable : Int) : Unit { body intrinsic; }

    operation InitializeCriticalSection(criticalSection : Int) : Unit { body intrinsic; }

    operation InitializeCriticalSectionAndSpinCount(criticalSection : Int, spinCount : Int) : Bool { body intrinsic; }

    operation InitializeCriticalSectionEx(criticalSection : Int, spinCount : Int, flags : Int) : Bool { body intrinsic; }

    operation InitializeProcThreadAttributeList(lpattributelist : Int, dwattributecount : Int, dwflags : Int, lpsize : Int) : Bool { body intrinsic; }

    operation InitializeSListHead(listhead : Int) : Unit { body intrinsic; }

    operation InitializeSRWLock(srwLock : Int) : Unit { body intrinsic; }

    operation InitializeSynchronizationBarrier(lpbarrier : Int, ltotalthreads : Int, lspincount : Int) : Bool { body intrinsic; }

    operation InitOnceBeginInitialize(lpinitonce : Int, dwflags : Int, fpending : Int, lpcontext : Int) : Bool { body intrinsic; }

    operation InitOnceComplete(lpinitonce : Int, dwflags : Int, lpcontext : Int) : Bool { body intrinsic; }

    operation InitOnceExecuteOnce(initonce : Int, initfn : Int, parameter : Int, context : Int) : Bool { body intrinsic; }

    operation InitOnceInitialize(initonce : Int) : Unit { body intrinsic; }

    operation InterlockedFlushSList(listhead : Int) : Int { body intrinsic; }

    operation InterlockedPopEntrySList(listhead : Int) : Int { body intrinsic; }

    operation InterlockedPushEntrySList(listhead : Int, listentry : Int) : Int { body intrinsic; }

    operation InterlockedPushListSListEx(listhead : Int, list : Int, listend : Int, count : Int) : Int { body intrinsic; }

    operation IsImmersiveProcess(hprocess : Int) : Bool { body intrinsic; }

    operation IsProcessCritical(hprocess : Int, critical : Int) : Bool { body intrinsic; }

    operation IsProcessorFeaturePresent(processorfeature : Int) : Bool { body intrinsic; }

    operation IsThreadAFiber() : Bool { body intrinsic; }

    operation IsThreadpoolTimerSet(pti : Int) : Bool { body intrinsic; }

    operation IsWow64Process(hprocess : Int, wow64process : Int) : Bool { body intrinsic; }

    operation IsWow64Process2(hprocess : Int, pprocessmachine : Int, pnativemachine : Int) : Bool { body intrinsic; }

    operation LeaveCriticalSection(criticalSection : Int) : Unit { body intrinsic; }

    operation LeaveCriticalSectionWhenCallbackReturns(pci : Int, pcs : Int) : Unit { body intrinsic; }

    operation OpenEvent(desiredAccess : Int, inheritHandle : Bool, name : String) : Int { body intrinsic; }

    operation OpenEventA(desiredAccess : Int, inheritHandle : Bool, name : String) : Int { body intrinsic; }

    operation OpenMutex(desiredAccess : Int, inheritHandle : Bool, name : String) : Int { body intrinsic; }

    operation OpenPrivateNamespaceA(lpboundarydescriptor : Int, lpaliasprefix : Int) : Int { body intrinsic; }

    operation OpenPrivateNamespaceW(lpboundarydescriptor : Int, lpaliasprefix : Int) : Int { body intrinsic; }

    operation OpenProcess(desiredAccess : Int, inheritHandle : Bool, processId : Int) : Int { body intrinsic; }

    operation OpenProcessToken(processhandle : Int, desiredaccess : Int, tokenhandle : Int) : Bool { body intrinsic; }

    operation OpenSemaphore(desiredAccess : Int, inheritHandle : Bool, name : String) : Int { body intrinsic; }

    operation OpenThread(desiredAccess : Int, inheritHandle : Bool, threadId : Int) : Int { body intrinsic; }

    operation OpenThreadToken(threadhandle : Int, desiredaccess : Int, openasself : Bool, tokenhandle : Int) : Bool { body intrinsic; }

    operation OpenWaitableTimer(desiredAccess : Int, inheritHandle : Bool, name : String) : Int { body intrinsic; }

    operation OpenWaitableTimerA(dwdesiredaccess : Int, binherithandle : Bool, lptimername : Int) : Int { body intrinsic; }

    operation PulseEvent(hevent : Int) : Bool { body intrinsic; }

    operation QueryDepthSList(listhead : Int) : Int { body intrinsic; }

    operation QueryFullProcessImageName(process : Int, flags : Int, capacity : Int) : (Bool, Int, String) { body intrinsic; }

    operation QueryFullProcessImageNameA(hprocess : Int, dwflags : Int, lpexename : Int, lpdwsize : Int) : Bool { body intrinsic; }

    operation QueryProcessAffinityUpdateMode(hprocess : Int, lpdwflags : Int) : Bool { body intrinsic; }

    operation QueryProtectedPolicy(policyguid : Int, policyvalue : Int) : Bool { body intrinsic; }

    operation QueryThreadpoolStackInformation(ptpp : Int, ptpsi : Int) : Bool { body intrinsic; }

    operation QueryUmsThreadInformation(umsthread : Int, umsthreadinfoclass : Int, umsthreadinformation : Int,
        umsthreadinformationlength : Int, returnlength : Int) : Bool { body intrinsic; }

    operation QueueUserAPC(pfnapc : Int, hthread : Int, dwdata : Int) : Int { body intrinsic; }

    operation QueueUserAPC2(apcroutine : Int, thread : Int, data : Int, flags : Int) : Bool { body intrinsic; }

    operation QueueUserWorkItem(functionValue : Int, context : Int, flags : Int) : Bool { body intrinsic; }

    operation RegisterWaitForSingleObject(phnewwaitobject : Int, hobject : Int, callback : Int, context : Int, dwmilliseconds : Int,
        dwflags : Int) : Bool { body intrinsic; }

    operation ReleaseMutex(handle : Int) : Bool { body intrinsic; }

    operation ReleaseMutexWhenCallbackReturns(pci : Int, mutex : Int) : Unit { body intrinsic; }

    operation ReleaseSemaphore(handle : Int, count : Int) : (Bool, Int) { body intrinsic; }

    operation ReleaseSemaphoreWhenCallbackReturns(pci : Int, sem : Int, crel : Int) : Unit { body intrinsic; }

    operation ReleaseSRWLockExclusive(srwLock : Int) : Unit { body intrinsic; }

    operation ReleaseSRWLockShared(srwLock : Int) : Unit { body intrinsic; }

    operation ResetEvent(handle : Int) : Bool { body intrinsic; }

    operation ResumeThread(thread : Int) : Int { body intrinsic; }

    operation RtwqAddPeriodicCallback(callback : Int, context : Int, key : Int) : Int { body intrinsic; }

    operation RtwqAllocateSerialWorkQueue(workqueueidin : Int, workqueueidout : Int) : Int { body intrinsic; }

    operation RtwqAllocateWorkQueue(workqueuetype : Int, workqueueid : Int) : Int { body intrinsic; }

    operation RtwqBeginRegisterWorkQueueWithMMCSS(workqueueid : Int, usageclass : Int, dwtaskid : Int, lpriority : Int, donecallback : Int,
        donestate : Int) : Int { body intrinsic; }

    operation RtwqBeginUnregisterWorkQueueWithMMCSS(workqueueid : Int, donecallback : Int, donestate : Int) : Int { body intrinsic; }

    operation RtwqCancelDeadline(prequest : Int) : Int { body intrinsic; }

    operation RtwqCancelWorkItem(key : Int) : Int { body intrinsic; }

    operation RtwqCreateAsyncResult(appobject : Int, callback : Int, appstate : Int, asyncresult : Int) : Int { body intrinsic; }

    operation RtwqEndRegisterWorkQueueWithMMCSS(resultValue : Int, taskid : Int) : Int { body intrinsic; }

    operation RtwqGetWorkQueueMMCSSClass(workqueueid : Int, usageclass : Int, usageclasslength : Int) : Int { body intrinsic; }

    operation RtwqGetWorkQueueMMCSSPriority(workqueueid : Int, priority : Int) : Int { body intrinsic; }

    operation RtwqGetWorkQueueMMCSSTaskId(workqueueid : Int, taskid : Int) : Int { body intrinsic; }

    operation RtwqInvokeCallback(resultValue : Int) : Int { body intrinsic; }

    operation RtwqJoinWorkQueue(workqueueid : Int, hfile : Int, outValue : Int) : Int { body intrinsic; }

    operation RtwqLockPlatform() : Int { body intrinsic; }

    operation RtwqLockSharedWorkQueue(usageclass : Int, basepriority : Int, taskid : Int, id : Int) : Int { body intrinsic; }

    operation RtwqLockWorkQueue(workqueueid : Int) : Int { body intrinsic; }

    operation RtwqPutWaitingWorkItem(hevent : Int, lpriority : Int, resultValue : Int, key : Int) : Int { body intrinsic; }

    operation RtwqPutWorkItem(dwqueue : Int, lpriority : Int, resultValue : Int) : Int { body intrinsic; }

    operation RtwqRegisterPlatformEvents(platformevents : Int) : Int { body intrinsic; }

    operation RtwqRegisterPlatformWithMMCSS(usageclass : Int, taskid : Int, lpriority : Int) : Int { body intrinsic; }

    operation RtwqRemovePeriodicCallback(dwkey : Int) : Int { body intrinsic; }

    operation RtwqScheduleWorkItem(resultValue : Int, timeout : Int, key : Int) : Int { body intrinsic; }

    operation RtwqSetDeadline(workqueueid : Int, deadlineinhns : Int, prequest : Int) : Int { body intrinsic; }

    operation RtwqSetDeadline2(workqueueid : Int, deadlineinhns : Int, predeadlineinhns : Int, prequest : Int) : Int { body intrinsic; }

    operation RtwqSetLongRunning(workqueueid : Int, enable : Bool) : Int { body intrinsic; }

    operation RtwqShutdown() : Int { body intrinsic; }

    operation RtwqStartup() : Int { body intrinsic; }

    operation RtwqUnjoinWorkQueue(workqueueid : Int, hfile : Int) : Int { body intrinsic; }

    operation RtwqUnlockPlatform() : Int { body intrinsic; }

    operation RtwqUnlockWorkQueue(workqueueid : Int) : Int { body intrinsic; }

    operation RtwqUnregisterPlatformEvents(platformevents : Int) : Int { body intrinsic; }

    operation RtwqUnregisterPlatformFromMMCSS() : Int { body intrinsic; }

    operation SetCriticalSectionSpinCount(criticalSection : Int, spinCount : Int) : Int { body intrinsic; }

    operation SetEvent(handle : Int) : Bool { body intrinsic; }

    operation SetEventWhenCallbackReturns(pci : Int, evt : Int) : Unit { body intrinsic; }

    operation SetPriorityClass(hprocess : Int, dwpriorityclass : Int) : Bool { body intrinsic; }

    operation SetProcessAffinityMask(hprocess : Int, dwprocessaffinitymask : Int) : Bool { body intrinsic; }

    operation SetProcessAffinityUpdateMode(hprocess : Int, dwflags : Int) : Bool { body intrinsic; }

    operation SetProcessDefaultCpuSetMasks(process : Int, cpusetmasks : Int, cpusetmaskcount : Int) : Bool { body intrinsic; }

    operation SetProcessDefaultCpuSets(process : Int, cpusetids : Int, cpusetidcount : Int) : Bool { body intrinsic; }

    operation SetProcessDEPPolicy(dwflags : Int) : Bool { body intrinsic; }

    operation SetProcessDynamicEHContinuationTargets(process : Int, numberoftargets : Int, targets : Int) : Bool { body intrinsic; }

    operation SetProcessDynamicEnforcedCetCompatibleRanges(process : Int, numberofranges : Int, ranges : Int) : Bool { body intrinsic; }

    operation SetProcessInformation(hprocess : Int, processinformationclass : Int, processinformation : Int, processinformationsize : Int) : Bool { body intrinsic; }

    operation SetProcessMitigationPolicy(mitigationpolicy : Int, lpbuffer : Int, dwlength : Int) : Bool { body intrinsic; }

    operation SetProcessPriorityBoost(hprocess : Int, bdisablepriorityboost : Bool) : Bool { body intrinsic; }

    operation SetProcessRestrictionExemption(fenableexemption : Bool) : Bool { body intrinsic; }

    operation SetProcessShutdownParameters(dwlevel : Int, dwflags : Int) : Bool { body intrinsic; }

    operation SetProcessWorkingSetSize(hprocess : Int, dwminimumworkingsetsize : Int, dwmaximumworkingsetsize : Int) : Bool { body intrinsic; }

    operation SetProtectedPolicy(policyguid : Int, policyvalue : Int, oldpolicyvalue : Int) : Bool { body intrinsic; }

    operation SetThreadAffinityMask(hthread : Int, dwthreadaffinitymask : Int) : Int { body intrinsic; }

    operation SetThreadDescription(thread : Int, description : String) : Int { body intrinsic; }

    operation SetThreadGroupAffinity(hthread : Int, groupaffinity : Int, previousgroupaffinity : Int) : Bool { body intrinsic; }

    operation SetThreadIdealProcessor(hthread : Int, dwidealprocessor : Int) : Int { body intrinsic; }

    operation SetThreadIdealProcessorEx(hthread : Int, lpidealprocessor : Int, lppreviousidealprocessor : Int) : Bool { body intrinsic; }

    operation SetThreadInformation(hthread : Int, threadinformationclass : Int, threadinformation : Int, threadinformationsize : Int) : Bool { body intrinsic; }

    operation SetThreadpoolStackInformation(ptpp : Int, ptpsi : Int) : Bool { body intrinsic; }

    operation SetThreadpoolThreadMaximum(ptpp : Int, cthrdmost : Int) : Unit { body intrinsic; }

    operation SetThreadpoolThreadMinimum(ptpp : Int, cthrdmic : Int) : Bool { body intrinsic; }

    operation SetThreadpoolTimer(pti : Int, pftduetime : Int, msperiod : Int, mswindowlength : Int) : Unit { body intrinsic; }

    operation SetThreadpoolTimerEx(pti : Int, pftduetime : Int, msperiod : Int, mswindowlength : Int) : Bool { body intrinsic; }

    operation SetThreadpoolWait(wait : Int, handle : Int, timeout : Int) : Unit { body intrinsic; }

    operation SetThreadpoolWaitEx(pwa : Int, h : Int, pfttimeout : Int, reserved : Int) : Bool { body intrinsic; }

    operation SetThreadPriority(hthread : Int, npriority : Int) : Bool { body intrinsic; }

    operation SetThreadPriorityBoost(hthread : Int, bdisablepriorityboost : Bool) : Bool { body intrinsic; }

    operation SetThreadSelectedCpuSetMasks(thread : Int, cpusetmasks : Int, cpusetmaskcount : Int) : Bool { body intrinsic; }

    operation SetThreadSelectedCpuSets(thread : Int, cpusetids : Int, cpusetidcount : Int) : Bool { body intrinsic; }

    operation SetThreadStackGuarantee(stacksizeinbytes : Int) : Bool { body intrinsic; }

    operation SetThreadToken(thread : Int, token : Int) : Bool { body intrinsic; }

    operation SetTimerQueueTimer(timerqueue : Int, callback : Int, parameter : Int, duetime : Int, period : Int, preferio : Bool) : Int { body intrinsic; }

    operation SetUmsThreadInformation(umsthread : Int, umsthreadinfoclass : Int, umsthreadinformation : Int,
        umsthreadinformationlength : Int) : Bool { body intrinsic; }

    operation SetWaitableTimer(handle : Int, dueTime : Int, periodMilliseconds : Int) : Bool { body intrinsic; }

    operation SetWaitableTimerEx(handle : Int, dueTime : Int, periodMilliseconds : Int, callback : Int, context : Int, wakeContext : Int, tolerableDelay : Int) : Bool { body intrinsic; }

    operation SignalObjectAndWait(hobjecttosignal : Int, hobjecttowaiton : Int, dwmilliseconds : Int, balertable : Bool) : Int { body intrinsic; }

    operation Sleep(milliseconds : Int) : Unit { body intrinsic; }

    operation SleepConditionVariableCS(conditionvariable : Int, criticalsection : Int, dwmilliseconds : Int) : Bool { body intrinsic; }

    operation SleepConditionVariableSRW(conditionvariable : Int, srwlock : Int, dwmilliseconds : Int, flags : Int) : Bool { body intrinsic; }

    operation SleepEx(milliseconds : Int, alertable : Bool) : Int { body intrinsic; }

    operation StartThreadpoolIo(pio : Int) : Unit { body intrinsic; }

    operation SubmitThreadpoolWork(pwk : Int) : Unit { body intrinsic; }

    operation SuspendThread(thread : Int) : Int { body intrinsic; }

    operation SwitchToFiber(lpfiber : Int) : Unit { body intrinsic; }

    operation SwitchToThread() : Bool { body intrinsic; }

    operation TerminateProcess(hprocess : Int, uexitcode : Int) : Bool { body intrinsic; }

    operation TerminateThread(hthread : Int, dwexitcode : Int) : Bool { body intrinsic; }

    operation TlsAlloc() : Int { body intrinsic; }

    operation TlsFree(dwtlsindex : Int) : Bool { body intrinsic; }

    operation TlsGetValue(dwtlsindex : Int) : Int { body intrinsic; }

    operation TlsSetValue(dwtlsindex : Int, lptlsvalue : Int) : Bool { body intrinsic; }

    operation TryAcquireSRWLockExclusive(srwLock : Int) : Bool { body intrinsic; }

    operation TryAcquireSRWLockShared(srwLock : Int) : Bool { body intrinsic; }

    operation TryEnterCriticalSection(criticalSection : Int) : Bool { body intrinsic; }

    operation TrySubmitThreadpoolCallback(pfns : Int, pv : Int, pcbe : Int) : Bool { body intrinsic; }

    operation UmsThreadYield(schedulerparam : Int) : Bool { body intrinsic; }

    operation UnregisterWait(waithandle : Int) : Bool { body intrinsic; }

    operation UnregisterWaitEx(waithandle : Int, completionevent : Int) : Bool { body intrinsic; }

    operation UpdateProcThreadAttribute(lpattributelist : Int, dwflags : Int, attribute : Int, lpvalue : Int, cbsize : Int,
        lppreviousvalue : Int, lpreturnsize : Int) : Bool { body intrinsic; }

    operation WaitForInputIdle(hprocess : Int, dwmilliseconds : Int) : Int { body intrinsic; }

    operation WaitForMultipleObjects(handles : Int[], waitAll : Bool, milliseconds : Int) : Int { body intrinsic; }

    operation WaitForMultipleObjectsEx(handles : Int[], waitAll : Bool, milliseconds : Int, alertable : Bool) : Int { body intrinsic; }

    operation WaitForSingleObject(handle : Int, milliseconds : Int) : Int { body intrinsic; }

    operation WaitForSingleObjectEx(handle : Int, milliseconds : Int, alertable : Bool) : Int { body intrinsic; }

    operation WaitForThreadpoolIoCallbacks(pio : Int, fcancelpendingcallbacks : Bool) : Unit { body intrinsic; }

    operation WaitForThreadpoolTimerCallbacks(pti : Int, fcancelpendingcallbacks : Bool) : Unit { body intrinsic; }

    operation WaitForThreadpoolWaitCallbacks(wait : Int, cancelPending : Bool) : Unit { body intrinsic; }

    operation WaitForThreadpoolWorkCallbacks(pwk : Int, fcancelpendingcallbacks : Bool) : Unit { body intrinsic; }

    operation WaitOnAddress(address : Int, compareaddress : Int, addresssize : Int, dwmilliseconds : Int) : Bool { body intrinsic; }

    operation WakeAllConditionVariable(conditionvariable : Int) : Unit { body intrinsic; }

    operation WakeByAddressAll(address : Int) : Unit { body intrinsic; }

    operation WakeByAddressSingle(address : Int) : Unit { body intrinsic; }

    operation WakeConditionVariable(conditionvariable : Int) : Unit { body intrinsic; }

    operation WinExec(lpcmdline : Int, ucmdshow : Int) : Int { body intrinsic; }

    operation Wow64SetThreadDefaultGuestMachine(machine : Int) : Int { body intrinsic; }

    operation Wow64SuspendThread(hthread : Int) : Int { body intrinsic; }
}
