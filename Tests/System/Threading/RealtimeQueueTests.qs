namespace QSharp.Win32.Tests {
    open QSharp.Win32;

    operation StartRealtimeQueuePlatform() : Unit {
        Require(RtwqStartup() == 0, "Windows should start the work queue platform.");
    }

    operation LockRealtimeQueuePlatform() : Unit {
        Require(RtwqLockPlatform() == 0, "Windows should retain the work queue platform.");
    }

    operation AllocateRealtimeQueue(output : Int) : Unit {
        Require(RtwqAllocateWorkQueue(0, output) == 0, "Windows should allocate a standard work queue.");
    }

    operation AllocateSerialRealtimeQueue(queue : Int, output : Int) : Unit {
        Require(RtwqAllocateSerialWorkQueue(queue, output) == 0, "Windows should allocate a serial queue on the standard queue.");
    }

    operation LockRealtimeQueue(queue : Int) : Unit {
        Require(RtwqLockWorkQueue(queue) == 0, "Windows should retain the standard work queue.");
    }

    operation UnlockRealtimeQueue(queue : Int) : Unit {
        Require(RtwqUnlockWorkQueue(queue) == 0, "Windows should release the queue reference.");
    }

    operation UnlockRealtimeQueuePlatform() : Unit {
        Require(RtwqUnlockPlatform() == 0, "Windows should release its extra platform reference.");
    }

    operation StopRealtimeQueuePlatform() : Unit {
        Require(RtwqShutdown() == 0, "Windows should shut down the work queue platform.");
    }
}
