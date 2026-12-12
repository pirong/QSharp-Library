using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Quantum.Simulation.Core;
using static QSharp.Win32.NativeHelpers;

namespace QSharp.Win32
{
    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class VerifyNativeExportAttribute : Attribute
    {
    }

    public partial class AcquireSRWLockExclusive
    {
        public class Native : AcquireSRWLockExclusive
        {
            [DllImport("kernel32.dll", EntryPoint = "AcquireSRWLockExclusive", ExactSpelling = true)]
            private static extern void Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => srwLock =>
            {
                Call(ToPointer(srwLock));
                return QVoid.Instance;
            };
        }
    }

    public partial class AcquireSRWLockShared
    {
        public class Native : AcquireSRWLockShared
        {
            [DllImport("kernel32.dll", EntryPoint = "AcquireSRWLockShared", ExactSpelling = true)]
            private static extern void Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => srwLock =>
            {
                Call(ToPointer(srwLock));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class AddIntegrityLabelToBoundaryDescriptor
    {
        public class Native : AddIntegrityLabelToBoundaryDescriptor
        {
            [DllImport("kernel32.dll", EntryPoint = "AddIntegrityLabelToBoundaryDescriptor", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr boundarydescriptor, IntPtr integritylabel);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (boundarydescriptor, integritylabel) = args;
                return Call(ToPointer(boundarydescriptor), ToPointer(integritylabel));
            };
        }
    }

    [VerifyNativeExport]
    public partial class AddSIDToBoundaryDescriptor
    {
        public class Native : AddSIDToBoundaryDescriptor
        {
            [DllImport("kernel32.dll", EntryPoint = "AddSIDToBoundaryDescriptor", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr boundarydescriptor, IntPtr requiredsid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (boundarydescriptor, requiredsid) = args;
                return Call(ToPointer(boundarydescriptor), ToPointer(requiredsid));
            };
        }
    }

    [VerifyNativeExport]
    public partial class AttachThreadInput
    {
        public class Native : AttachThreadInput
        {
            [DllImport("user32.dll", EntryPoint = "AttachThreadInput", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint idattach, uint idattachto, bool fattach);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, bool), bool> __Body__ => args =>
            {
                var (idattach, idattachto, fattach) = args;
                return Call(ToDword(idattach), ToDword(idattachto), fattach);
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvQuerySystemResponsiveness
    {
        public class Native : AvQuerySystemResponsiveness
        {
            [DllImport("avrt.dll", EntryPoint = "AvQuerySystemResponsiveness", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr avrthandle, IntPtr systemresponsivenessvalue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (avrthandle, systemresponsivenessvalue) = args;
                return Call(ToPointer(avrthandle), ToPointer(systemresponsivenessvalue));
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvRevertMmThreadCharacteristics
    {
        public class Native : AvRevertMmThreadCharacteristics
        {
            [DllImport("avrt.dll", EntryPoint = "AvRevertMmThreadCharacteristics", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr avrthandle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => avrthandle => Call(ToPointer(avrthandle));
        }
    }

    [VerifyNativeExport]
    public partial class AvRtCreateThreadOrderingGroup
    {
        public class Native : AvRtCreateThreadOrderingGroup
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtCreateThreadOrderingGroup", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context, IntPtr period, IntPtr threadorderingguid, IntPtr timeout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (context, period, threadorderingguid, timeout) = args;
                return Call(ToPointer(context), ToPointer(period), ToPointer(threadorderingguid),
                    ToPointer(timeout));
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvRtCreateThreadOrderingGroupExA
    {
        public class Native : AvRtCreateThreadOrderingGroupExA
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtCreateThreadOrderingGroupExA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context, IntPtr period, IntPtr threadorderingguid, IntPtr timeout, IntPtr taskname);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (context, period, threadorderingguid, timeout, taskname) = args;
                return Call(ToPointer(context), ToPointer(period), ToPointer(threadorderingguid),
                    ToPointer(timeout), ToPointer(taskname));
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvRtCreateThreadOrderingGroupExW
    {
        public class Native : AvRtCreateThreadOrderingGroupExW
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtCreateThreadOrderingGroupExW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context, IntPtr period, IntPtr threadorderingguid, IntPtr timeout, IntPtr taskname);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (context, period, threadorderingguid, timeout, taskname) = args;
                return Call(ToPointer(context), ToPointer(period), ToPointer(threadorderingguid),
                    ToPointer(timeout), ToPointer(taskname));
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvRtDeleteThreadOrderingGroup
    {
        public class Native : AvRtDeleteThreadOrderingGroup
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtDeleteThreadOrderingGroup", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => context => Call(ToPointer(context));
        }
    }

    [VerifyNativeExport]
    public partial class AvRtJoinThreadOrderingGroup
    {
        public class Native : AvRtJoinThreadOrderingGroup
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtJoinThreadOrderingGroup", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context, IntPtr threadorderingguid, bool before);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, bool), bool> __Body__ => args =>
            {
                var (context, threadorderingguid, before) = args;
                return Call(ToPointer(context), ToPointer(threadorderingguid), before);
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvRtLeaveThreadOrderingGroup
    {
        public class Native : AvRtLeaveThreadOrderingGroup
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtLeaveThreadOrderingGroup", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => context => Call(ToPointer(context));
        }
    }

    [VerifyNativeExport]
    public partial class AvRtWaitOnThreadOrderingGroup
    {
        public class Native : AvRtWaitOnThreadOrderingGroup
        {
            [DllImport("avrt.dll", EntryPoint = "AvRtWaitOnThreadOrderingGroup", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => context => Call(ToPointer(context));
        }
    }

    [VerifyNativeExport]
    public partial class AvSetMmMaxThreadCharacteristicsA
    {
        public class Native : AvSetMmMaxThreadCharacteristicsA
        {
            [DllImport("avrt.dll", EntryPoint = "AvSetMmMaxThreadCharacteristicsA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr firsttask, IntPtr secondtask, IntPtr taskindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (firsttask, secondtask, taskindex) = args;
                return Call(ToPointer(firsttask), ToPointer(secondtask), ToPointer(taskindex)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvSetMmMaxThreadCharacteristicsW
    {
        public class Native : AvSetMmMaxThreadCharacteristicsW
        {
            [DllImport("avrt.dll", EntryPoint = "AvSetMmMaxThreadCharacteristicsW", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr firsttask, IntPtr secondtask, IntPtr taskindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (firsttask, secondtask, taskindex) = args;
                return Call(ToPointer(firsttask), ToPointer(secondtask), ToPointer(taskindex)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvSetMmThreadCharacteristicsA
    {
        public class Native : AvSetMmThreadCharacteristicsA
        {
            [DllImport("avrt.dll", EntryPoint = "AvSetMmThreadCharacteristicsA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr taskname, IntPtr taskindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (taskname, taskindex) = args;
                return Call(ToPointer(taskname), ToPointer(taskindex)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvSetMmThreadCharacteristicsW
    {
        public class Native : AvSetMmThreadCharacteristicsW
        {
            [DllImport("avrt.dll", EntryPoint = "AvSetMmThreadCharacteristicsW", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr taskname, IntPtr taskindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (taskname, taskindex) = args;
                return Call(ToPointer(taskname), ToPointer(taskindex)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class AvSetMmThreadPriority
    {
        public class Native : AvSetMmThreadPriority
        {
            [DllImport("avrt.dll", EntryPoint = "AvSetMmThreadPriority", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr avrthandle, int priority);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (avrthandle, priority) = args;
                return Call(ToPointer(avrthandle), ToInt32(priority));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CallbackMayRunLong
    {
        public class Native : CallbackMayRunLong
        {
            [DllImport("kernel32.dll", EntryPoint = "CallbackMayRunLong", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pci);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => pci => Call(ToPointer(pci));
        }
    }

    [VerifyNativeExport]
    public partial class CancelThreadpoolIo
    {
        public class Native : CancelThreadpoolIo
        {
            [DllImport("kernel32.dll", EntryPoint = "CancelThreadpoolIo", ExactSpelling = true)]
            private static extern void Call(IntPtr pio);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pio =>
            {
                Call(ToPointer(pio));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CancelTimerQueueTimer
    {
        public class Native : CancelTimerQueueTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "CancelTimerQueueTimer", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr timerqueue, IntPtr timer);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (timerqueue, timer) = args;
                return Call(ToPointer(timerqueue), ToPointer(timer));
            };
        }
    }

    public partial class CancelWaitableTimer
    {
        public class Native : CancelWaitableTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "CancelWaitableTimer", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => handle => Call(ToPointer(handle));
        }
    }

    [VerifyNativeExport]
    public partial class ChangeTimerQueueTimer
    {
        public class Native : ChangeTimerQueueTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "ChangeTimerQueueTimer", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr timerqueue, IntPtr timer, uint duetime, uint period);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (timerqueue, timer, duetime, period) = args;
                return Call(ToPointer(timerqueue), ToPointer(timer), ToDword(duetime), ToDword(period));
            };
        }
    }

    [VerifyNativeExport]
    public partial class ClosePrivateNamespace
    {
        public class Native : ClosePrivateNamespace
        {
            [DllImport("kernel32.dll", EntryPoint = "ClosePrivateNamespace", ExactSpelling = true, SetLastError = true)]
            private static extern byte Call(IntPtr handle, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (handle, flags) = args;
                return Call(ToPointer(handle), ToDword(flags)) != 0;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CloseThreadpool
    {
        public class Native : CloseThreadpool
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpool", ExactSpelling = true)]
            private static extern void Call(IntPtr ptpp);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => ptpp =>
            {
                Call(ToPointer(ptpp));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CloseThreadpoolCleanupGroup
    {
        public class Native : CloseThreadpoolCleanupGroup
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpoolCleanupGroup", ExactSpelling = true)]
            private static extern void Call(IntPtr ptpcg);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => ptpcg =>
            {
                Call(ToPointer(ptpcg));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CloseThreadpoolCleanupGroupMembers
    {
        public class Native : CloseThreadpoolCleanupGroupMembers
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpoolCleanupGroupMembers", ExactSpelling = true)]
            private static extern void Call(IntPtr ptpcg, bool fcancelpendingcallbacks, IntPtr pvcleanupcontext);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, long), QVoid> __Body__ => args =>
            {
                var (ptpcg, fcancelpendingcallbacks, pvcleanupcontext) = args;
                Call(ToPointer(ptpcg), fcancelpendingcallbacks, ToPointer(pvcleanupcontext));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CloseThreadpoolIo
    {
        public class Native : CloseThreadpoolIo
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpoolIo", ExactSpelling = true)]
            private static extern void Call(IntPtr pio);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pio =>
            {
                Call(ToPointer(pio));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CloseThreadpoolTimer
    {
        public class Native : CloseThreadpoolTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpoolTimer", ExactSpelling = true)]
            private static extern void Call(IntPtr pti);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pti =>
            {
                Call(ToPointer(pti));
                return QVoid.Instance;
            };
        }
    }

    public partial class CloseThreadpoolWait
    {
        public class Native : CloseThreadpoolWait
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpoolWait", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern void Call(IntPtr wait);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, QVoid> __Body__ => wait =>
            {
                Call(ToPointer(wait));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class CloseThreadpoolWork
    {
        public class Native : CloseThreadpoolWork
        {
            [DllImport("kernel32.dll", EntryPoint = "CloseThreadpoolWork", ExactSpelling = true)]
            private static extern void Call(IntPtr pwk);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pwk =>
            {
                Call(ToPointer(pwk));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class ConvertFiberToThread
    {
        public class Native : ConvertFiberToThread
        {
            [DllImport("kernel32.dll", EntryPoint = "ConvertFiberToThread", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, bool> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class ConvertThreadToFiber
    {
        public class Native : ConvertThreadToFiber
        {
            [DllImport("kernel32.dll", EntryPoint = "ConvertThreadToFiber", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpparameter);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => lpparameter => Call(ToPointer(lpparameter)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class ConvertThreadToFiberEx
    {
        public class Native : ConvertThreadToFiberEx
        {
            [DllImport("kernel32.dll", EntryPoint = "ConvertThreadToFiberEx", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpparameter, uint dwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (lpparameter, dwflags) = args;
                return Call(ToPointer(lpparameter), ToDword(dwflags)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateBoundaryDescriptorA
    {
        public class Native : CreateBoundaryDescriptorA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateBoundaryDescriptorA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr name, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (name, flags) = args;
                return Call(ToPointer(name), ToDword(flags)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateBoundaryDescriptorW
    {
        public class Native : CreateBoundaryDescriptorW
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateBoundaryDescriptorW", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr name, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (name, flags) = args;
                return Call(ToPointer(name), ToDword(flags)).ToInt64();
            };
        }
    }

    public partial class CreateEvent
    {
        public class Native : CreateEvent
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateEventW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, bool manualReset, bool initialState, string name);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, bool, bool, string), long> __Body__ => args =>
            {
                var (attributes, manualReset, initialState, name) = args;
                return Call(ToPointer(attributes), manualReset, initialState, NullName(name)).ToInt64();
            };
        }
    }

    public partial class CreateEventA
    {
        public class Native : CreateEventA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateEventA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, bool manualReset, bool initialState, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, bool, string), long> __Body__ => args =>
            {
                var (attributes, manualReset, initialState, name) = args;
                return Call(ToPointer(attributes), manualReset, initialState, NullName(name)).ToInt64();
            };
        }
    }

    public partial class CreateEventEx
    {
        public class Native : CreateEventEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateEventExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, string name, uint flags, uint desiredAccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, long, long), long> __Body__ => args =>
            {
                var (attributes, name, flags, desiredAccess) = args;
                return Call(ToPointer(attributes), NullName(name), ToDword(flags), ToDword(desiredAccess)).ToInt64();
            };
        }
    }

    public partial class CreateEventExA
    {
        public class Native : CreateEventExA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateEventExA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, string name, uint flags, uint desiredAccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, long, long), long> __Body__ => args =>
            {
                var (attributes, name, flags, desiredAccess) = args;
                return Call(ToPointer(attributes), NullName(name), ToDword(flags), ToDword(desiredAccess)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateFiber
    {
        public class Native : CreateFiber
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateFiber", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(UIntPtr dwstacksize, IntPtr lpstartaddress, IntPtr lpparameter);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (dwstacksize, lpstartaddress, lpparameter) = args;
                return Call(ToUIntPointer(dwstacksize), ToPointer(lpstartaddress),
                    ToPointer(lpparameter)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateFiberEx
    {
        public class Native : CreateFiberEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateFiberEx", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(UIntPtr dwstackcommitsize, UIntPtr dwstackreservesize, uint dwflags, IntPtr lpstartaddress,
                IntPtr lpparameter);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), long> __Body__ => args =>
            {
                var (dwstackcommitsize, dwstackreservesize, dwflags, lpstartaddress, lpparameter) = args;
                return Call(ToUIntPointer(dwstackcommitsize),
                    ToUIntPointer(dwstackreservesize), ToDword(dwflags),
                    ToPointer(lpstartaddress), ToPointer(lpparameter)).ToInt64();
            };
        }
    }

    public partial class CreateMutex
    {
        public class Native : CreateMutex
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateMutexW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, bool initialOwner, string name);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (attributes, initialOwner, name) = args;
                return Call(ToPointer(attributes), initialOwner, NullName(name)).ToInt64();
            };
        }
    }

    public partial class CreateMutexA
    {
        public class Native : CreateMutexA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateMutexA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, bool initialOwner, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (attributes, initialOwner, name) = args;
                return Call(ToPointer(attributes), initialOwner, NullName(name)).ToInt64();
            };
        }
    }

    public partial class CreateMutexEx
    {
        public class Native : CreateMutexEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateMutexExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, string name, uint flags, uint desiredAccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, long, long), long> __Body__ => args =>
            {
                var (attributes, name, flags, desiredAccess) = args;
                return Call(ToPointer(attributes), NullName(name), ToDword(flags), ToDword(desiredAccess)).ToInt64();
            };
        }
    }

    public partial class CreateMutexExA
    {
        public class Native : CreateMutexExA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateMutexExA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, string name, uint flags, uint desiredAccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, long, long), long> __Body__ => args =>
            {
                var (attributes, name, flags, desiredAccess) = args;
                return Call(ToPointer(attributes), NullName(name), ToDword(flags), ToDword(desiredAccess)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreatePrivateNamespaceA
    {
        public class Native : CreatePrivateNamespaceA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreatePrivateNamespaceA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpprivatenamespaceattributes, IntPtr lpboundarydescriptor, IntPtr lpaliasprefix);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (lpprivatenamespaceattributes, lpboundarydescriptor, lpaliasprefix) = args;
                return Call(ToPointer(lpprivatenamespaceattributes), ToPointer(lpboundarydescriptor),
                    ToPointer(lpaliasprefix)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreatePrivateNamespaceW
    {
        public class Native : CreatePrivateNamespaceW
        {
            [DllImport("kernel32.dll", EntryPoint = "CreatePrivateNamespaceW", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpprivatenamespaceattributes, IntPtr lpboundarydescriptor, IntPtr lpaliasprefix);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (lpprivatenamespaceattributes, lpboundarydescriptor, lpaliasprefix) = args;
                return Call(ToPointer(lpprivatenamespaceattributes), ToPointer(lpboundarydescriptor),
                    ToPointer(lpaliasprefix)).ToInt64();
            };
        }
    }

    public partial class CreateProcess
    {
        public class Native : CreateProcess
        {
            private const uint ExtendedStartupInfoPresent = 0x00080000;

            [StructLayout(LayoutKind.Sequential)]
            private struct StartupInfo
            {
                public uint Size;
                public IntPtr Reserved;
                public IntPtr Desktop;
                public IntPtr Title;
                public uint X;
                public uint Y;
                public uint Width;
                public uint Height;
                public uint CharactersWide;
                public uint CharactersHigh;
                public uint FillAttribute;
                public uint Flags;
                public ushort ShowWindow;
                public ushort ReservedByteCount;
                public IntPtr ReservedBytes;
                public IntPtr StandardInput;
                public IntPtr StandardOutput;
                public IntPtr StandardError;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct ProcessInformation
            {
                public IntPtr Process;
                public IntPtr Thread;
                public uint ProcessId;
                public uint ThreadId;
            }

            [DllImport("kernel32.dll", EntryPoint = "CreateProcessW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(string applicationName, StringBuilder commandLine,
                IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint creationFlags,
                IntPtr environment, string currentDirectory, in StartupInfo startup, out ProcessInformation information);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(string, string, string, bool, long), (bool, CreatedProcess)> __Body__ => args =>
            {
                var (applicationName, commandLine, currentDirectory, inheritHandles, creationFlags) = args;
                uint flags = ToDword(creationFlags);
                if ((flags & ExtendedStartupInfoPresent) != 0)
                {
                    throw new ArgumentException("Extended startup information requires a STARTUPINFOEX structure.", nameof(creationFlags));
                }

                var mutableCommandLine = commandLine.Length == 0 ? null : new StringBuilder(commandLine);
                var startup = new StartupInfo { Size = (uint)Marshal.SizeOf<StartupInfo>() };
                bool ok = Call(NullName(applicationName), mutableCommandLine, IntPtr.Zero, IntPtr.Zero,
                    inheritHandles, flags, IntPtr.Zero, NullName(currentDirectory), in startup, out var information);
                return (ok, new CreatedProcess((information.Process.ToInt64(), information.Thread.ToInt64(),
                    information.ProcessId, information.ThreadId)));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateProcessA
    {
        public class Native : CreateProcessA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateProcessA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpapplicationname, IntPtr lpcommandline, IntPtr lpprocessattributes,
                IntPtr lpthreadattributes, bool binherithandles, uint dwcreationflags, IntPtr lpenvironment,
                IntPtr lpcurrentdirectory, IntPtr lpstartupinfo, IntPtr lpprocessinformation);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, bool, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (lpapplicationname, lpcommandline, lpprocessattributes, lpthreadattributes,
                    binherithandles, dwcreationflags, lpenvironment, lpcurrentdirectory, lpstartupinfo,
                    lpprocessinformation) = args;
                return Call(ToPointer(lpapplicationname), ToPointer(lpcommandline),
                    ToPointer(lpprocessattributes), ToPointer(lpthreadattributes),
                    binherithandles, ToDword(dwcreationflags), ToPointer(lpenvironment),
                    ToPointer(lpcurrentdirectory), ToPointer(lpstartupinfo),
                    ToPointer(lpprocessinformation));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateProcessAsUserA
    {
        public class Native : CreateProcessAsUserA
        {
            [DllImport("advapi32.dll", EntryPoint = "CreateProcessAsUserA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr htoken, IntPtr lpapplicationname, IntPtr lpcommandline, IntPtr lpprocessattributes,
                IntPtr lpthreadattributes, bool binherithandles, uint dwcreationflags, IntPtr lpenvironment,
                IntPtr lpcurrentdirectory, IntPtr lpstartupinfo, IntPtr lpprocessinformation);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, bool, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (htoken, lpapplicationname, lpcommandline, lpprocessattributes, lpthreadattributes,
                    binherithandles, dwcreationflags, lpenvironment, lpcurrentdirectory, lpstartupinfo,
                    lpprocessinformation) = args;
                return Call(ToPointer(htoken), ToPointer(lpapplicationname), ToPointer(lpcommandline),
                    ToPointer(lpprocessattributes), ToPointer(lpthreadattributes),
                    binherithandles, ToDword(dwcreationflags), ToPointer(lpenvironment),
                    ToPointer(lpcurrentdirectory), ToPointer(lpstartupinfo),
                    ToPointer(lpprocessinformation));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateProcessAsUserW
    {
        public class Native : CreateProcessAsUserW
        {
            [DllImport("advapi32.dll", EntryPoint = "CreateProcessAsUserW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr htoken, IntPtr lpapplicationname, IntPtr lpcommandline, IntPtr lpprocessattributes,
                IntPtr lpthreadattributes, bool binherithandles, uint dwcreationflags, IntPtr lpenvironment,
                IntPtr lpcurrentdirectory, IntPtr lpstartupinfo, IntPtr lpprocessinformation);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, bool, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (htoken, lpapplicationname, lpcommandline, lpprocessattributes, lpthreadattributes,
                    binherithandles, dwcreationflags, lpenvironment, lpcurrentdirectory, lpstartupinfo,
                    lpprocessinformation) = args;
                return Call(ToPointer(htoken), ToPointer(lpapplicationname), ToPointer(lpcommandline),
                    ToPointer(lpprocessattributes), ToPointer(lpthreadattributes),
                    binherithandles, ToDword(dwcreationflags), ToPointer(lpenvironment),
                    ToPointer(lpcurrentdirectory), ToPointer(lpstartupinfo),
                    ToPointer(lpprocessinformation));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateProcessWithLogonW
    {
        public class Native : CreateProcessWithLogonW
        {
            [DllImport("advapi32.dll", EntryPoint = "CreateProcessWithLogonW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpusername, IntPtr lpdomain, IntPtr lppassword, uint dwlogonflags,
                IntPtr lpapplicationname, IntPtr lpcommandline, uint dwcreationflags, IntPtr lpenvironment,
                IntPtr lpcurrentdirectory, IntPtr lpstartupinfo, IntPtr lpprocessinformation);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (lpusername, lpdomain, lppassword, dwlogonflags, lpapplicationname, lpcommandline,
                    dwcreationflags, lpenvironment, lpcurrentdirectory, lpstartupinfo, lpprocessinformation) = args;
                return Call(ToPointer(lpusername), ToPointer(lpdomain), ToPointer(lppassword),
                    ToDword(dwlogonflags), ToPointer(lpapplicationname),
                    ToPointer(lpcommandline), ToDword(dwcreationflags),
                    ToPointer(lpenvironment), ToPointer(lpcurrentdirectory),
                    ToPointer(lpstartupinfo), ToPointer(lpprocessinformation));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateProcessWithTokenW
    {
        public class Native : CreateProcessWithTokenW
        {
            [DllImport("advapi32.dll", EntryPoint = "CreateProcessWithTokenW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr htoken, uint dwlogonflags, IntPtr lpapplicationname, IntPtr lpcommandline,
                uint dwcreationflags, IntPtr lpenvironment, IntPtr lpcurrentdirectory, IntPtr lpstartupinfo,
                IntPtr lpprocessinformation);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (htoken, dwlogonflags, lpapplicationname, lpcommandline, dwcreationflags, lpenvironment,
                    lpcurrentdirectory, lpstartupinfo, lpprocessinformation) = args;
                return Call(ToPointer(htoken), ToDword(dwlogonflags), ToPointer(lpapplicationname),
                    ToPointer(lpcommandline), ToDword(dwcreationflags),
                    ToPointer(lpenvironment), ToPointer(lpcurrentdirectory),
                    ToPointer(lpstartupinfo), ToPointer(lpprocessinformation));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateRemoteThread
    {
        public class Native : CreateRemoteThread
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateRemoteThread", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr hprocess, IntPtr lpthreadattributes, UIntPtr dwstacksize, IntPtr lpstartaddress,
                IntPtr lpparameter, uint dwcreationflags, IntPtr lpthreadid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (hprocess, lpthreadattributes, dwstacksize, lpstartaddress, lpparameter, dwcreationflags,
                    lpthreadid) = args;
                return Call(ToPointer(hprocess), ToPointer(lpthreadattributes),
                    ToUIntPointer(dwstacksize), ToPointer(lpstartaddress),
                    ToPointer(lpparameter), ToDword(dwcreationflags), ToPointer(lpthreadid)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateRemoteThreadEx
    {
        public class Native : CreateRemoteThreadEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateRemoteThreadEx", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr hprocess, IntPtr lpthreadattributes, UIntPtr dwstacksize, IntPtr lpstartaddress,
                IntPtr lpparameter, uint dwcreationflags, IntPtr lpattributelist, IntPtr lpthreadid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (hprocess, lpthreadattributes, dwstacksize, lpstartaddress, lpparameter, dwcreationflags,
                    lpattributelist, lpthreadid) = args;
                return Call(ToPointer(hprocess), ToPointer(lpthreadattributes),
                    ToUIntPointer(dwstacksize), ToPointer(lpstartaddress),
                    ToPointer(lpparameter), ToDword(dwcreationflags),
                    ToPointer(lpattributelist), ToPointer(lpthreadid)).ToInt64();
            };
        }
    }

    public partial class CreateSemaphore
    {
        public class Native : CreateSemaphore
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateSemaphoreW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, int initialCount, int maximumCount, string name);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long, long, string), long> __Body__ => args =>
            {
                var (attributes, initialCount, maximumCount, name) = args;
                return Call(ToPointer(attributes), ToInt32(initialCount), ToInt32(maximumCount), NullName(name)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateSemaphoreA
    {
        public class Native : CreateSemaphoreA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateSemaphoreA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpsemaphoreattributes, int linitialcount, int lmaximumcount, IntPtr lpname);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (lpsemaphoreattributes, linitialcount, lmaximumcount, lpname) = args;
                return Call(ToPointer(lpsemaphoreattributes), ToInt32(linitialcount),
                    ToInt32(lmaximumcount), ToPointer(lpname)).ToInt64();
            };
        }
    }

    public partial class CreateSemaphoreEx
    {
        public class Native : CreateSemaphoreEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateSemaphoreExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, int initialCount, int maximumCount, string name,
                uint flags, uint desiredAccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, string, long), long> __Body__ => args =>
            {
                var (attributes, initialCount, maximumCount, name, desiredAccess) = args;
                return Call(ToPointer(attributes), ToInt32(initialCount), ToInt32(maximumCount), NullName(name), 0, ToDword(desiredAccess)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateSemaphoreExA
    {
        public class Native : CreateSemaphoreExA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateSemaphoreExA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpsemaphoreattributes, int linitialcount, int lmaximumcount, IntPtr lpname,
                uint dwflags, uint dwdesiredaccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (lpsemaphoreattributes, linitialcount, lmaximumcount, lpname, dwflags, dwdesiredaccess) = args;
                return Call(ToPointer(lpsemaphoreattributes), ToInt32(linitialcount),
                    ToInt32(lmaximumcount), ToPointer(lpname), ToDword(dwflags),
                    ToDword(dwdesiredaccess)).ToInt64();
            };
        }
    }

    public partial class CreateThread
    {
        public class Native : CreateThread
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThread", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, UIntPtr stackSize, IntPtr callback,
                IntPtr context, uint creationFlags, out uint threadId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), (long, long)> __Body__ => args =>
            {
                var (attributes, stackSize, callback, context, creationFlags) = args;
                if (callback == 0)
                {
                    throw new ArgumentException("A native callback pointer is required.", nameof(callback));
                }

                var thread = Call(ToPointer(attributes), new UIntPtr(checked((ulong)stackSize)), ToPointer(callback),
                    ToPointer(context), ToDword(creationFlags), out var threadId);
                return (thread.ToInt64(), threadId);
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateThreadpool
    {
        public class Native : CreateThreadpool
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThreadpool", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr reserved);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => reserved => Call(ToPointer(reserved)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class CreateThreadpoolCleanupGroup
    {
        public class Native : CreateThreadpoolCleanupGroup
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThreadpoolCleanupGroup", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call().ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class CreateThreadpoolIo
    {
        public class Native : CreateThreadpoolIo
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThreadpoolIo", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr fl, IntPtr pfnio, IntPtr pv, IntPtr pcbe);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (fl, pfnio, pv, pcbe) = args;
                return Call(ToPointer(fl), ToPointer(pfnio), ToPointer(pv), ToPointer(pcbe)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateThreadpoolTimer
    {
        public class Native : CreateThreadpoolTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThreadpoolTimer", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr pfnti, IntPtr pv, IntPtr pcbe);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (pfnti, pv, pcbe) = args;
                return Call(ToPointer(pfnti), ToPointer(pv), ToPointer(pcbe)).ToInt64();
            };
        }
    }

    public partial class CreateThreadpoolWait
    {
        public class Native : CreateThreadpoolWait
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThreadpoolWait", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr callback, IntPtr context, IntPtr environment);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (callback, context, environment) = args;
                if (callback == 0) throw new ArgumentException("A native callback pointer is required.", nameof(callback));
                return Call(ToPointer(callback), ToPointer(context), ToPointer(environment)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateThreadpoolWork
    {
        public class Native : CreateThreadpoolWork
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateThreadpoolWork", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr pfnwk, IntPtr pv, IntPtr pcbe);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (pfnwk, pv, pcbe) = args;
                return Call(ToPointer(pfnwk), ToPointer(pv), ToPointer(pcbe)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateTimerQueue
    {
        public class Native : CreateTimerQueue
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateTimerQueue", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call().ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class CreateTimerQueueTimer
    {
        public class Native : CreateTimerQueueTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateTimerQueueTimer", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr phnewtimer, IntPtr timerqueue, IntPtr callback, IntPtr parameter, uint duetime,
                uint period, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (phnewtimer, timerqueue, callback, parameter, duetime, period, flags) = args;
                return Call(ToPointer(phnewtimer), ToPointer(timerqueue), ToPointer(callback),
                    ToPointer(parameter), ToDword(duetime), ToDword(period), ToDword(flags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateUmsCompletionList
    {
        public class Native : CreateUmsCompletionList
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateUmsCompletionList", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umscompletionlist);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => umscompletionlist => Call(ToPointer(umscompletionlist));
        }
    }

    [VerifyNativeExport]
    public partial class CreateUmsThreadContext
    {
        public class Native : CreateUmsThreadContext
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateUmsThreadContext", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpumsthread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => lpumsthread => Call(ToPointer(lpumsthread));
        }
    }

    public partial class CreateWaitableTimer
    {
        public class Native : CreateWaitableTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, bool manualReset, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (attributes, manualReset, name) = args;
                return Call(ToPointer(attributes), manualReset, NullName(name)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateWaitableTimerA
    {
        public class Native : CreateWaitableTimerA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lptimerattributes, bool bmanualreset, IntPtr lptimername);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, long), long> __Body__ => args =>
            {
                var (lptimerattributes, bmanualreset, lptimername) = args;
                return Call(ToPointer(lptimerattributes), bmanualreset, ToPointer(lptimername)).ToInt64();
            };
        }
    }

    public partial class CreateWaitableTimerEx
    {
        public class Native : CreateWaitableTimerEx
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerExW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(IntPtr attributes, string name, uint flags, uint desiredAccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string, long, long), long> __Body__ => args =>
            {
                var (attributes, name, flags, desiredAccess) = args;
                return Call(ToPointer(attributes), NullName(name), ToDword(flags), ToDword(desiredAccess)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class CreateWaitableTimerExA
    {
        public class Native : CreateWaitableTimerExA
        {
            [DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerExA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lptimerattributes, IntPtr lptimername, uint dwflags, uint dwdesiredaccess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (lptimerattributes, lptimername, dwflags, dwdesiredaccess) = args;
                return Call(ToPointer(lptimerattributes), ToPointer(lptimername), ToDword(dwflags),
                    ToDword(dwdesiredaccess)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeleteBoundaryDescriptor
    {
        public class Native : DeleteBoundaryDescriptor
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteBoundaryDescriptor", ExactSpelling = true)]
            private static extern void Call(IntPtr boundarydescriptor);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => boundarydescriptor =>
            {
                Call(ToPointer(boundarydescriptor));
                return QVoid.Instance;
            };
        }
    }

    public partial class DeleteCriticalSection
    {
        public class Native : DeleteCriticalSection
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteCriticalSection", ExactSpelling = true)]
            private static extern void Call(IntPtr criticalSection);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => criticalSection =>
            {
                Call(ToPointer(criticalSection));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeleteFiber
    {
        public class Native : DeleteFiber
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteFiber", ExactSpelling = true)]
            private static extern void Call(IntPtr lpfiber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => lpfiber =>
            {
                Call(ToPointer(lpfiber));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeleteProcThreadAttributeList
    {
        public class Native : DeleteProcThreadAttributeList
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteProcThreadAttributeList", ExactSpelling = true)]
            private static extern void Call(IntPtr lpattributelist);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => lpattributelist =>
            {
                Call(ToPointer(lpattributelist));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeleteSynchronizationBarrier
    {
        public class Native : DeleteSynchronizationBarrier
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteSynchronizationBarrier", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpbarrier);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => lpbarrier => Call(ToPointer(lpbarrier));
        }
    }

    [VerifyNativeExport]
    public partial class DeleteTimerQueue
    {
        public class Native : DeleteTimerQueue
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteTimerQueue", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr timerqueue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => timerqueue => Call(ToPointer(timerqueue));
        }
    }

    [VerifyNativeExport]
    public partial class DeleteTimerQueueEx
    {
        public class Native : DeleteTimerQueueEx
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteTimerQueueEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr timerqueue, IntPtr completionevent);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (timerqueue, completionevent) = args;
                return Call(ToPointer(timerqueue), ToPointer(completionevent));
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeleteTimerQueueTimer
    {
        public class Native : DeleteTimerQueueTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteTimerQueueTimer", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr timerqueue, IntPtr timer, IntPtr completionevent);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (timerqueue, timer, completionevent) = args;
                return Call(ToPointer(timerqueue), ToPointer(timer), ToPointer(completionevent));
            };
        }
    }

    [VerifyNativeExport]
    public partial class DeleteUmsCompletionList
    {
        public class Native : DeleteUmsCompletionList
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteUmsCompletionList", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umscompletionlist);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => umscompletionlist => Call(ToPointer(umscompletionlist));
        }
    }

    [VerifyNativeExport]
    public partial class DeleteUmsThreadContext
    {
        public class Native : DeleteUmsThreadContext
        {
            [DllImport("kernel32.dll", EntryPoint = "DeleteUmsThreadContext", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umsthread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => umsthread => Call(ToPointer(umsthread));
        }
    }

    [VerifyNativeExport]
    public partial class DequeueUmsCompletionListItems
    {
        public class Native : DequeueUmsCompletionListItems
        {
            [DllImport("kernel32.dll", EntryPoint = "DequeueUmsCompletionListItems", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umscompletionlist, uint waittimeout, IntPtr umsthreadlist);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (umscompletionlist, waittimeout, umsthreadlist) = args;
                return Call(ToPointer(umscompletionlist), ToDword(waittimeout),
                    ToPointer(umsthreadlist));
            };
        }
    }

    [VerifyNativeExport]
    public partial class DisassociateCurrentThreadFromCallback
    {
        public class Native : DisassociateCurrentThreadFromCallback
        {
            [DllImport("kernel32.dll", EntryPoint = "DisassociateCurrentThreadFromCallback", ExactSpelling = true)]
            private static extern void Call(IntPtr pci);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pci =>
            {
                Call(ToPointer(pci));
                return QVoid.Instance;
            };
        }
    }

    public partial class EnterCriticalSection
    {
        public class Native : EnterCriticalSection
        {
            [DllImport("kernel32.dll", EntryPoint = "EnterCriticalSection", ExactSpelling = true)]
            private static extern void Call(IntPtr criticalSection);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => criticalSection =>
            {
                Call(ToPointer(criticalSection));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnterSynchronizationBarrier
    {
        public class Native : EnterSynchronizationBarrier
        {
            [DllImport("kernel32.dll", EntryPoint = "EnterSynchronizationBarrier", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpbarrier, uint dwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (lpbarrier, dwflags) = args;
                return Call(ToPointer(lpbarrier), ToDword(dwflags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class EnterUmsSchedulingMode
    {
        public class Native : EnterUmsSchedulingMode
        {
            [DllImport("kernel32.dll", EntryPoint = "EnterUmsSchedulingMode", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr schedulerstartupinfo);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => schedulerstartupinfo => Call(ToPointer(schedulerstartupinfo));
        }
    }

    [VerifyNativeExport]
    public partial class ExecuteUmsThread
    {
        public class Native : ExecuteUmsThread
        {
            [DllImport("kernel32.dll", EntryPoint = "ExecuteUmsThread", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umsthread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => umsthread => Call(ToPointer(umsthread));
        }
    }

    [VerifyNativeExport]
    public partial class ExitProcess
    {
        public class Native : ExitProcess
        {
            [DllImport("kernel32.dll", EntryPoint = "ExitProcess", ExactSpelling = true)]
            private static extern void Call(uint uexitcode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => uexitcode =>
            {
                Call(ToDword(uexitcode));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class ExitThread
    {
        public class Native : ExitThread
        {
            [DllImport("kernel32.dll", EntryPoint = "ExitThread", ExactSpelling = true)]
            private static extern void Call(uint dwexitcode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => dwexitcode =>
            {
                Call(ToDword(dwexitcode));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class FlsAlloc
    {
        public class Native : FlsAlloc
        {
            [DllImport("kernel32.dll", EntryPoint = "FlsAlloc", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr lpcallback);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => lpcallback => Call(ToPointer(lpcallback));
        }
    }

    [VerifyNativeExport]
    public partial class FlsFree
    {
        public class Native : FlsFree
        {
            [DllImport("kernel32.dll", EntryPoint = "FlsFree", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint dwflsindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => dwflsindex => Call(ToDword(dwflsindex));
        }
    }

    [VerifyNativeExport]
    public partial class FlsGetValue
    {
        public class Native : FlsGetValue
        {
            [DllImport("kernel32.dll", EntryPoint = "FlsGetValue", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(uint dwflsindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => dwflsindex => Call(ToDword(dwflsindex)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class FlsSetValue
    {
        public class Native : FlsSetValue
        {
            [DllImport("kernel32.dll", EntryPoint = "FlsSetValue", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint dwflsindex, IntPtr lpflsdata);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (dwflsindex, lpflsdata) = args;
                return Call(ToDword(dwflsindex), ToPointer(lpflsdata));
            };
        }
    }

    [VerifyNativeExport]
    public partial class FlushProcessWriteBuffers
    {
        public class Native : FlushProcessWriteBuffers
        {
            [DllImport("kernel32.dll", EntryPoint = "FlushProcessWriteBuffers", ExactSpelling = true)]
            private static extern void Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, QVoid> __Body__ => _ =>
            {
                Call();
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class FreeLibraryWhenCallbackReturns
    {
        public class Native : FreeLibraryWhenCallbackReturns
        {
            [DllImport("kernel32.dll", EntryPoint = "FreeLibraryWhenCallbackReturns", ExactSpelling = true)]
            private static extern void Call(IntPtr pci, IntPtr module);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (pci, module) = args;
                Call(ToPointer(pci), ToPointer(module));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetActiveProcessorCount
    {
        public class Native : GetActiveProcessorCount
        {
            [DllImport("kernel32.dll", EntryPoint = "GetActiveProcessorCount", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(ushort groupnumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => groupnumber => Call(checked((ushort)groupnumber));
        }
    }

    [VerifyNativeExport]
    public partial class GetActiveProcessorGroupCount
    {
        public class Native : GetActiveProcessorGroupCount
        {
            [DllImport("kernel32.dll", EntryPoint = "GetActiveProcessorGroupCount", ExactSpelling = true, SetLastError = true)]
            private static extern ushort Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    public partial class GetCurrentProcess
    {
        public class Native : GetCurrentProcess
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess", ExactSpelling = true)]
            private static extern IntPtr Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call().ToInt64();
        }
    }

    public partial class GetCurrentProcessId
    {
        public class Native : GetCurrentProcessId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentProcessId", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call();
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, long> __Body__ => args =>
            {
                return Call();
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetCurrentProcessorNumber
    {
        public class Native : GetCurrentProcessorNumber
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentProcessorNumber", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class GetCurrentProcessorNumberEx
    {
        public class Native : GetCurrentProcessorNumberEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentProcessorNumberEx", ExactSpelling = true)]
            private static extern void Call(IntPtr procnumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => procnumber =>
            {
                Call(ToPointer(procnumber));
                return QVoid.Instance;
            };
        }
    }

    public partial class GetCurrentThread
    {
        public class Native : GetCurrentThread
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentThread", ExactSpelling = true)]
            private static extern IntPtr Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call().ToInt64();
        }
    }

    public partial class GetCurrentThreadId
    {
        public class Native : GetCurrentThreadId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadId", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call();
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<QVoid, long> __Body__ => args =>
            {
                return Call();
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetCurrentThreadStackLimits
    {
        public class Native : GetCurrentThreadStackLimits
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadStackLimits", ExactSpelling = true)]
            private static extern void Call(IntPtr lowlimit, IntPtr highlimit);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (lowlimit, highlimit) = args;
                Call(ToPointer(lowlimit), ToPointer(highlimit));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetCurrentUmsThread
    {
        public class Native : GetCurrentUmsThread
        {
            [DllImport("kernel32.dll", EntryPoint = "GetCurrentUmsThread", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call().ToInt64();
        }
    }

    public partial class GetExitCodeProcess
    {
        public class Native : GetExitCodeProcess
        {
            [DllImport("kernel32.dll", EntryPoint = "GetExitCodeProcess", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, out uint exitCode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => process =>
            {
                bool ok = Call(ToPointer(process), out var exitCode);
                return (ok, exitCode);
            };
        }
    }

    public partial class GetExitCodeThread
    {
        public class Native : GetExitCodeThread
        {
            [DllImport("kernel32.dll", EntryPoint = "GetExitCodeThread", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread, out uint exitCode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => thread =>
            {
                bool ok = Call(ToPointer(thread), out var exitCode);
                return (ok, exitCode);
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetGuiResources
    {
        public class Native : GetGuiResources
        {
            [DllImport("user32.dll", EntryPoint = "GetGuiResources", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr hprocess, uint uiflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (hprocess, uiflags) = args;
                return Call(ToPointer(hprocess), ToDword(uiflags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetMachineTypeAttributes
    {
        public class Native : GetMachineTypeAttributes
        {
            [DllImport("kernel32.dll", EntryPoint = "GetMachineTypeAttributes", ExactSpelling = true)]
            private static extern int Call(ushort machine, IntPtr machinetypeattributes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (machine, machinetypeattributes) = args;
                return Call(checked((ushort)machine), ToPointer(machinetypeattributes));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetMaximumProcessorCount
    {
        public class Native : GetMaximumProcessorCount
        {
            [DllImport("kernel32.dll", EntryPoint = "GetMaximumProcessorCount", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(ushort groupnumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => groupnumber => Call(checked((ushort)groupnumber));
        }
    }

    [VerifyNativeExport]
    public partial class GetMaximumProcessorGroupCount
    {
        public class Native : GetMaximumProcessorGroupCount
        {
            [DllImport("kernel32.dll", EntryPoint = "GetMaximumProcessorGroupCount", ExactSpelling = true, SetLastError = true)]
            private static extern ushort Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class GetNextUmsListItem
    {
        public class Native : GetNextUmsListItem
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNextUmsListItem", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr umscontext);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => umscontext => Call(ToPointer(umscontext)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaAvailableMemoryNode
    {
        public class Native : GetNumaAvailableMemoryNode
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaAvailableMemoryNode", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(byte node, IntPtr availablebytes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (node, availablebytes) = args;
                return Call(checked((byte)node), ToPointer(availablebytes));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaAvailableMemoryNodeEx
    {
        public class Native : GetNumaAvailableMemoryNodeEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaAvailableMemoryNodeEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(ushort node, IntPtr availablebytes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (node, availablebytes) = args;
                return Call(checked((ushort)node), ToPointer(availablebytes));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaHighestNodeNumber
    {
        public class Native : GetNumaHighestNodeNumber
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaHighestNodeNumber", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr highestnodenumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => highestnodenumber => Call(ToPointer(highestnodenumber));
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaNodeNumberFromHandle
    {
        public class Native : GetNumaNodeNumberFromHandle
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaNodeNumberFromHandle", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hfile, IntPtr nodenumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hfile, nodenumber) = args;
                return Call(ToPointer(hfile), ToPointer(nodenumber));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaNodeProcessorMask
    {
        public class Native : GetNumaNodeProcessorMask
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaNodeProcessorMask", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(byte node, IntPtr processormask);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (node, processormask) = args;
                return Call(checked((byte)node), ToPointer(processormask));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaNodeProcessorMask2
    {
        public class Native : GetNumaNodeProcessorMask2
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaNodeProcessorMask2", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(ushort nodenumber, IntPtr processormasks, ushort processormaskcount, IntPtr requiredmaskcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (nodenumber, processormasks, processormaskcount, requiredmaskcount) = args;
                return Call(checked((ushort)nodenumber), ToPointer(processormasks),
                    checked((ushort)processormaskcount), ToPointer(requiredmaskcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaNodeProcessorMaskEx
    {
        public class Native : GetNumaNodeProcessorMaskEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaNodeProcessorMaskEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(ushort node, IntPtr processormask);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (node, processormask) = args;
                return Call(checked((ushort)node), ToPointer(processormask));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaProcessorNode
    {
        public class Native : GetNumaProcessorNode
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaProcessorNode", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(byte processor, IntPtr nodenumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (processor, nodenumber) = args;
                return Call(checked((byte)processor), ToPointer(nodenumber));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaProcessorNodeEx
    {
        public class Native : GetNumaProcessorNodeEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaProcessorNodeEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr processor, IntPtr nodenumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (processor, nodenumber) = args;
                return Call(ToPointer(processor), ToPointer(nodenumber));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaProximityNode
    {
        public class Native : GetNumaProximityNode
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaProximityNode", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint proximityid, IntPtr nodenumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (proximityid, nodenumber) = args;
                return Call(ToDword(proximityid), ToPointer(nodenumber));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetNumaProximityNodeEx
    {
        public class Native : GetNumaProximityNodeEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetNumaProximityNodeEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint proximityid, IntPtr nodenumber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (proximityid, nodenumber) = args;
                return Call(ToDword(proximityid), ToPointer(nodenumber));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetPriorityClass
    {
        public class Native : GetPriorityClass
        {
            [DllImport("kernel32.dll", EntryPoint = "GetPriorityClass", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr hprocess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => hprocess => Call(ToPointer(hprocess));
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessAffinityMask
    {
        public class Native : GetProcessAffinityMask
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessAffinityMask", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr lpprocessaffinitymask, IntPtr lpsystemaffinitymask);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, lpprocessaffinitymask, lpsystemaffinitymask) = args;
                return Call(ToPointer(hprocess), ToPointer(lpprocessaffinitymask),
                    ToPointer(lpsystemaffinitymask));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessDefaultCpuSetMasks
    {
        public class Native : GetProcessDefaultCpuSetMasks
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessDefaultCpuSetMasks", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, IntPtr cpusetmasks, ushort cpusetmaskcount, IntPtr requiredmaskcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (process, cpusetmasks, cpusetmaskcount, requiredmaskcount) = args;
                return Call(ToPointer(process), ToPointer(cpusetmasks),
                    checked((ushort)cpusetmaskcount), ToPointer(requiredmaskcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessDefaultCpuSets
    {
        public class Native : GetProcessDefaultCpuSets
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessDefaultCpuSets", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, IntPtr cpusetids, uint cpusetidcount, IntPtr requiredidcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (process, cpusetids, cpusetidcount, requiredidcount) = args;
                return Call(ToPointer(process), ToPointer(cpusetids), ToDword(cpusetidcount),
                    ToPointer(requiredidcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessDEPPolicy
    {
        public class Native : GetProcessDEPPolicy
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessDEPPolicy", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr lpflags, IntPtr lppermanent);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, lpflags, lppermanent) = args;
                return Call(ToPointer(hprocess), ToPointer(lpflags), ToPointer(lppermanent));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessGroupAffinity
    {
        public class Native : GetProcessGroupAffinity
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessGroupAffinity", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr groupcount, IntPtr grouparray);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, groupcount, grouparray) = args;
                return Call(ToPointer(hprocess), ToPointer(groupcount), ToPointer(grouparray));
            };
        }
    }

    public partial class GetProcessHandleCount
    {
        public class Native : GetProcessHandleCount
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessHandleCount", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, out uint handleCount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long)> __Body__ => process =>
            {
                bool ok = Call(ToPointer(process), out var handleCount);
                return (ok, handleCount);
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessHandleFromHwnd
    {
        public class Native : GetProcessHandleFromHwnd
        {
            [DllImport("oleacc.dll", EntryPoint = "GetProcessHandleFromHwnd", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr hwnd);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => hwnd => Call(ToPointer(hwnd)).ToInt64();
        }
    }

    public partial class GetProcessId
    {
        public class Native : GetProcessId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessId", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr process);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => process => Call(ToPointer(process));
        }
    }

    public partial class GetProcessIdOfThread
    {
        public class Native : GetProcessIdOfThread
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessIdOfThread", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr thread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => thread => Call(ToPointer(thread));
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessInformation
    {
        public class Native : GetProcessInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, int processinformationclass, IntPtr processinformation,
                uint processinformationsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, processinformationclass, processinformation, processinformationsize) = args;
                return Call(ToPointer(hprocess), ToInt32(processinformationclass),
                    ToPointer(processinformation), ToDword(processinformationsize));
            };
        }
    }

    public partial class GetProcessIoCounters
    {
        public class Native : GetProcessIoCounters
        {
            [StructLayout(LayoutKind.Sequential)]
            private struct IoCounters
            {
                public ulong ReadOperations;
                public ulong WriteOperations;
                public ulong OtherOperations;
                public ulong ReadBytes;
                public ulong WriteBytes;
                public ulong OtherBytes;
            }

            [DllImport("kernel32.dll", EntryPoint = "GetProcessIoCounters", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, out IoCounters counters);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, ProcessIoCounters)> __Body__ => process =>
            {
                bool ok = Call(ToPointer(process), out var counters);
                return (ok, new ProcessIoCounters((
                    unchecked((long)counters.ReadOperations), unchecked((long)counters.WriteOperations),
                    unchecked((long)counters.OtherOperations), unchecked((long)counters.ReadBytes),
                    unchecked((long)counters.WriteBytes), unchecked((long)counters.OtherBytes))));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessMitigationPolicy
    {
        public class Native : GetProcessMitigationPolicy
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessMitigationPolicy", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, int mitigationpolicy, IntPtr lpbuffer, UIntPtr dwlength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, mitigationpolicy, lpbuffer, dwlength) = args;
                return Call(ToPointer(hprocess), ToInt32(mitigationpolicy), ToPointer(lpbuffer),
                    ToUIntPointer(dwlength));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessPriorityBoost
    {
        public class Native : GetProcessPriorityBoost
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessPriorityBoost", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr pdisablepriorityboost);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, pdisablepriorityboost) = args;
                return Call(ToPointer(hprocess), ToPointer(pdisablepriorityboost));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessShutdownParameters
    {
        public class Native : GetProcessShutdownParameters
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessShutdownParameters", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpdwlevel, IntPtr lpdwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (lpdwlevel, lpdwflags) = args;
                return Call(ToPointer(lpdwlevel), ToPointer(lpdwflags));
            };
        }
    }

    public partial class GetProcessTimes
    {
        public class Native : GetProcessTimes
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessTimes", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out NativeFileTime creationTime,
                out NativeFileTime exitTime, out NativeFileTime kernelTime, out NativeFileTime userTime);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long, long, long, long)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), out var creation, out var exit, out var kernel, out var user);
                return (ok, creation.ToInt64(), exit.ToInt64(), kernel.ToInt64(), user.ToInt64());
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessVersion
    {
        public class Native : GetProcessVersion
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessVersion", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(uint processid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => processid => Call(ToDword(processid));
        }
    }

    [VerifyNativeExport]
    public partial class GetProcessWorkingSetSize
    {
        public class Native : GetProcessWorkingSetSize
        {
            [DllImport("kernel32.dll", EntryPoint = "GetProcessWorkingSetSize", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr lpminimumworkingsetsize, IntPtr lpmaximumworkingsetsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, lpminimumworkingsetsize, lpmaximumworkingsetsize) = args;
                return Call(ToPointer(hprocess), ToPointer(lpminimumworkingsetsize),
                    ToPointer(lpmaximumworkingsetsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetStartupInfoA
    {
        public class Native : GetStartupInfoA
        {
            [DllImport("kernel32.dll", EntryPoint = "GetStartupInfoA", ExactSpelling = true)]
            private static extern void Call(IntPtr lpstartupinfo);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => lpstartupinfo =>
            {
                Call(ToPointer(lpstartupinfo));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetStartupInfoW
    {
        public class Native : GetStartupInfoW
        {
            [DllImport("kernel32.dll", EntryPoint = "GetStartupInfoW", ExactSpelling = true)]
            private static extern void Call(IntPtr lpstartupinfo);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => lpstartupinfo =>
            {
                Call(ToPointer(lpstartupinfo));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetSystemTimes
    {
        public class Native : GetSystemTimes
        {
            [DllImport("kernel32.dll", EntryPoint = "GetSystemTimes", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpidletime, IntPtr lpkerneltime, IntPtr lpusertime);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (lpidletime, lpkerneltime, lpusertime) = args;
                return Call(ToPointer(lpidletime), ToPointer(lpkerneltime), ToPointer(lpusertime));
            };
        }
    }

    public partial class GetThreadDescription
    {
        public class Native : GetThreadDescription
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadDescription", ExactSpelling = true)]
            private static extern int Call(IntPtr thread, out IntPtr description);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (long, string)> __Body__ => thread =>
            {
                int status = Call(ToPointer(thread), out var description);
                if (status < 0) return (status, "");

                int previousError = Marshal.GetLastPInvokeError();
                try
                {
                    return (status, Marshal.PtrToStringUni(description) ?? "");
                }
                finally
                {
                    LocalFree.FreeNative(description);
                    Marshal.SetLastPInvokeError(previousError);
                }
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadGroupAffinity
    {
        public class Native : GetThreadGroupAffinity
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadGroupAffinity", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, IntPtr groupaffinity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hthread, groupaffinity) = args;
                return Call(ToPointer(hthread), ToPointer(groupaffinity));
            };
        }
    }

    public partial class GetThreadId
    {
        public class Native : GetThreadId
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadId", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr thread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => thread => Call(ToPointer(thread));
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadIdealProcessorEx
    {
        public class Native : GetThreadIdealProcessorEx
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadIdealProcessorEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, IntPtr lpidealprocessor);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hthread, lpidealprocessor) = args;
                return Call(ToPointer(hthread), ToPointer(lpidealprocessor));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadInformation
    {
        public class Native : GetThreadInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, int threadinformationclass, IntPtr threadinformation,
                uint threadinformationsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (hthread, threadinformationclass, threadinformation, threadinformationsize) = args;
                return Call(ToPointer(hthread), ToInt32(threadinformationclass),
                    ToPointer(threadinformation), ToDword(threadinformationsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadIOPendingFlag
    {
        public class Native : GetThreadIOPendingFlag
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadIOPendingFlag", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, IntPtr lpioispending);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hthread, lpioispending) = args;
                return Call(ToPointer(hthread), ToPointer(lpioispending));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadPriority
    {
        public class Native : GetThreadPriority
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadPriority", ExactSpelling = true, SetLastError = true)]
            private static extern int Call(IntPtr hthread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => hthread => Call(ToPointer(hthread));
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadPriorityBoost
    {
        public class Native : GetThreadPriorityBoost
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadPriorityBoost", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, IntPtr pdisablepriorityboost);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hthread, pdisablepriorityboost) = args;
                return Call(ToPointer(hthread), ToPointer(pdisablepriorityboost));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadSelectedCpuSetMasks
    {
        public class Native : GetThreadSelectedCpuSetMasks
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadSelectedCpuSetMasks", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread, IntPtr cpusetmasks, ushort cpusetmaskcount, IntPtr requiredmaskcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (thread, cpusetmasks, cpusetmaskcount, requiredmaskcount) = args;
                return Call(ToPointer(thread), ToPointer(cpusetmasks),
                    checked((ushort)cpusetmaskcount), ToPointer(requiredmaskcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetThreadSelectedCpuSets
    {
        public class Native : GetThreadSelectedCpuSets
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadSelectedCpuSets", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread, IntPtr cpusetids, uint cpusetidcount, IntPtr requiredidcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (thread, cpusetids, cpusetidcount, requiredidcount) = args;
                return Call(ToPointer(thread), ToPointer(cpusetids), ToDword(cpusetidcount),
                    ToPointer(requiredidcount));
            };
        }
    }

    public partial class GetThreadTimes
    {
        public class Native : GetThreadTimes
        {
            [DllImport("kernel32.dll", EntryPoint = "GetThreadTimes", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, out NativeFileTime creationTime,
                out NativeFileTime exitTime, out NativeFileTime kernelTime, out NativeFileTime userTime);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, (bool, long, long, long, long)> __Body__ => handle =>
            {
                bool ok = Call(ToPointer(handle), out var creation, out var exit, out var kernel, out var user);
                return (ok, creation.ToInt64(), exit.ToInt64(), kernel.ToInt64(), user.ToInt64());
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetUmsCompletionListEvent
    {
        public class Native : GetUmsCompletionListEvent
        {
            [DllImport("kernel32.dll", EntryPoint = "GetUmsCompletionListEvent", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umscompletionlist, IntPtr umscompletionevent);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (umscompletionlist, umscompletionevent) = args;
                return Call(ToPointer(umscompletionlist), ToPointer(umscompletionevent));
            };
        }
    }

    [VerifyNativeExport]
    public partial class GetUmsSystemThreadInformation
    {
        public class Native : GetUmsSystemThreadInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "GetUmsSystemThreadInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr threadhandle, IntPtr systemthreadinfo);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (threadhandle, systemthreadinfo) = args;
                return Call(ToPointer(threadhandle), ToPointer(systemthreadinfo));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitializeConditionVariable
    {
        public class Native : InitializeConditionVariable
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeConditionVariable", ExactSpelling = true)]
            private static extern void Call(IntPtr conditionvariable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => conditionvariable =>
            {
                Call(ToPointer(conditionvariable));
                return QVoid.Instance;
            };
        }
    }

    public partial class InitializeCriticalSection
    {
        public class Native : InitializeCriticalSection
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeCriticalSection", ExactSpelling = true)]
            private static extern void Call(IntPtr criticalSection);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => criticalSection =>
            {
                Call(ToPointer(criticalSection));
                return QVoid.Instance;
            };
        }
    }

    public partial class InitializeCriticalSectionAndSpinCount
    {
        public class Native : InitializeCriticalSectionAndSpinCount
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeCriticalSectionAndSpinCount", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr criticalSection, uint spinCount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (criticalSection, spinCount) = args;
                return Call(ToPointer(criticalSection), ToDword(spinCount));
            };
        }
    }

    public partial class InitializeCriticalSectionEx
    {
        public class Native : InitializeCriticalSectionEx
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeCriticalSectionEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr criticalSection, uint spinCount, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (criticalSection, spinCount, flags) = args;
                return Call(ToPointer(criticalSection), ToDword(spinCount), ToDword(flags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitializeProcThreadAttributeList
    {
        public class Native : InitializeProcThreadAttributeList
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeProcThreadAttributeList", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpattributelist, uint dwattributecount, uint dwflags, IntPtr lpsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (lpattributelist, dwattributecount, dwflags, lpsize) = args;
                return Call(ToPointer(lpattributelist), ToDword(dwattributecount), ToDword(dwflags),
                    ToPointer(lpsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitializeSListHead
    {
        public class Native : InitializeSListHead
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeSListHead", ExactSpelling = true)]
            private static extern void Call(IntPtr listhead);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => listhead =>
            {
                Call(ToPointer(listhead));
                return QVoid.Instance;
            };
        }
    }

    public partial class InitializeSRWLock
    {
        public class Native : InitializeSRWLock
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeSRWLock", ExactSpelling = true)]
            private static extern void Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => srwLock =>
            {
                Call(ToPointer(srwLock));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitializeSynchronizationBarrier
    {
        public class Native : InitializeSynchronizationBarrier
        {
            [DllImport("kernel32.dll", EntryPoint = "InitializeSynchronizationBarrier", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpbarrier, int ltotalthreads, int lspincount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (lpbarrier, ltotalthreads, lspincount) = args;
                return Call(ToPointer(lpbarrier), ToInt32(ltotalthreads), ToInt32(lspincount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitOnceBeginInitialize
    {
        public class Native : InitOnceBeginInitialize
        {
            [DllImport("kernel32.dll", EntryPoint = "InitOnceBeginInitialize", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpinitonce, uint dwflags, IntPtr fpending, IntPtr lpcontext);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (lpinitonce, dwflags, fpending, lpcontext) = args;
                return Call(ToPointer(lpinitonce), ToDword(dwflags), ToPointer(fpending),
                    ToPointer(lpcontext));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitOnceComplete
    {
        public class Native : InitOnceComplete
        {
            [DllImport("kernel32.dll", EntryPoint = "InitOnceComplete", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpinitonce, uint dwflags, IntPtr lpcontext);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (lpinitonce, dwflags, lpcontext) = args;
                return Call(ToPointer(lpinitonce), ToDword(dwflags), ToPointer(lpcontext));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitOnceExecuteOnce
    {
        public class Native : InitOnceExecuteOnce
        {
            [DllImport("kernel32.dll", EntryPoint = "InitOnceExecuteOnce", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr initonce, IntPtr initfn, IntPtr parameter, IntPtr context);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (initonce, initfn, parameter, context) = args;
                return Call(ToPointer(initonce), ToPointer(initfn), ToPointer(parameter),
                    ToPointer(context));
            };
        }
    }

    [VerifyNativeExport]
    public partial class InitOnceInitialize
    {
        public class Native : InitOnceInitialize
        {
            [DllImport("kernel32.dll", EntryPoint = "InitOnceInitialize", ExactSpelling = true)]
            private static extern void Call(IntPtr initonce);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => initonce =>
            {
                Call(ToPointer(initonce));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class InterlockedFlushSList
    {
        public class Native : InterlockedFlushSList
        {
            [DllImport("kernel32.dll", EntryPoint = "InterlockedFlushSList", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr listhead);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => listhead => Call(ToPointer(listhead)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class InterlockedPopEntrySList
    {
        public class Native : InterlockedPopEntrySList
        {
            [DllImport("kernel32.dll", EntryPoint = "InterlockedPopEntrySList", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr listhead);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => listhead => Call(ToPointer(listhead)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class InterlockedPushEntrySList
    {
        public class Native : InterlockedPushEntrySList
        {
            [DllImport("kernel32.dll", EntryPoint = "InterlockedPushEntrySList", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr listhead, IntPtr listentry);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (listhead, listentry) = args;
                return Call(ToPointer(listhead), ToPointer(listentry)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class InterlockedPushListSListEx
    {
        public class Native : InterlockedPushListSListEx
        {
            [DllImport("kernel32.dll", EntryPoint = "InterlockedPushListSListEx", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr listhead, IntPtr list, IntPtr listend, uint count);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (listhead, list, listend, count) = args;
                return Call(ToPointer(listhead), ToPointer(list), ToPointer(listend), ToDword(count)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class IsImmersiveProcess
    {
        public class Native : IsImmersiveProcess
        {
            [DllImport("user32.dll", EntryPoint = "IsImmersiveProcess", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => hprocess => Call(ToPointer(hprocess));
        }
    }

    [VerifyNativeExport]
    public partial class IsProcessCritical
    {
        public class Native : IsProcessCritical
        {
            [DllImport("kernel32.dll", EntryPoint = "IsProcessCritical", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr critical);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, critical) = args;
                return Call(ToPointer(hprocess), ToPointer(critical));
            };
        }
    }

    [VerifyNativeExport]
    public partial class IsProcessorFeaturePresent
    {
        public class Native : IsProcessorFeaturePresent
        {
            [DllImport("kernel32.dll", EntryPoint = "IsProcessorFeaturePresent", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint processorfeature);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => processorfeature => Call(ToDword(processorfeature));
        }
    }

    [VerifyNativeExport]
    public partial class IsThreadAFiber
    {
        public class Native : IsThreadAFiber
        {
            [DllImport("kernel32.dll", EntryPoint = "IsThreadAFiber", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, bool> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class IsThreadpoolTimerSet
    {
        public class Native : IsThreadpoolTimerSet
        {
            [DllImport("kernel32.dll", EntryPoint = "IsThreadpoolTimerSet", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pti);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => pti => Call(ToPointer(pti));
        }
    }

    [VerifyNativeExport]
    public partial class IsWow64Process
    {
        public class Native : IsWow64Process
        {
            [DllImport("kernel32.dll", EntryPoint = "IsWow64Process", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr wow64process);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, wow64process) = args;
                return Call(ToPointer(hprocess), ToPointer(wow64process));
            };
        }
    }

    [VerifyNativeExport]
    public partial class IsWow64Process2
    {
        public class Native : IsWow64Process2
        {
            [DllImport("kernel32.dll", EntryPoint = "IsWow64Process2", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr pprocessmachine, IntPtr pnativemachine);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, pprocessmachine, pnativemachine) = args;
                return Call(ToPointer(hprocess), ToPointer(pprocessmachine), ToPointer(pnativemachine));
            };
        }
    }

    public partial class LeaveCriticalSection
    {
        public class Native : LeaveCriticalSection
        {
            [DllImport("kernel32.dll", EntryPoint = "LeaveCriticalSection", ExactSpelling = true)]
            private static extern void Call(IntPtr criticalSection);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => criticalSection =>
            {
                Call(ToPointer(criticalSection));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class LeaveCriticalSectionWhenCallbackReturns
    {
        public class Native : LeaveCriticalSectionWhenCallbackReturns
        {
            [DllImport("kernel32.dll", EntryPoint = "LeaveCriticalSectionWhenCallbackReturns", ExactSpelling = true)]
            private static extern void Call(IntPtr pci, IntPtr pcs);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (pci, pcs) = args;
                Call(ToPointer(pci), ToPointer(pcs));
                return QVoid.Instance;
            };
        }
    }

    public partial class OpenEvent
    {
        public class Native : OpenEvent
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenEventW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (desiredAccess, inheritHandle, name) = args;
                return Call(ToDword(desiredAccess), inheritHandle, name).ToInt64();
            };
        }
    }

    public partial class OpenEventA
    {
        public class Native : OpenEventA
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenEventA", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (desiredAccess, inheritHandle, name) = args;
                return Call(ToDword(desiredAccess), inheritHandle, name).ToInt64();
            };
        }
    }

    public partial class OpenMutex
    {
        public class Native : OpenMutex
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenMutexW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (desiredAccess, inheritHandle, name) = args;
                return Call(ToDword(desiredAccess), inheritHandle, name).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class OpenPrivateNamespaceA
    {
        public class Native : OpenPrivateNamespaceA
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenPrivateNamespaceA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpboundarydescriptor, IntPtr lpaliasprefix);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (lpboundarydescriptor, lpaliasprefix) = args;
                return Call(ToPointer(lpboundarydescriptor), ToPointer(lpaliasprefix)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class OpenPrivateNamespaceW
    {
        public class Native : OpenPrivateNamespaceW
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenPrivateNamespaceW", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr lpboundarydescriptor, IntPtr lpaliasprefix);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (lpboundarydescriptor, lpaliasprefix) = args;
                return Call(ToPointer(lpboundarydescriptor), ToPointer(lpaliasprefix)).ToInt64();
            };
        }
    }

    public partial class OpenProcess
    {
        public class Native : OpenProcess
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenProcess", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, uint processId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, long), long> __Body__ => args =>
            {
                var (access, inheritHandle, processId) = args;
                return Call(ToDword(access), inheritHandle, ToDword(processId)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class OpenProcessToken
    {
        public class Native : OpenProcessToken
        {
            [DllImport("advapi32.dll", EntryPoint = "OpenProcessToken", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr processhandle, uint desiredaccess, IntPtr tokenhandle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (processhandle, desiredaccess, tokenhandle) = args;
                return Call(ToPointer(processhandle), ToDword(desiredaccess), ToPointer(tokenhandle));
            };
        }
    }

    public partial class OpenSemaphore
    {
        public class Native : OpenSemaphore
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenSemaphoreW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (desiredAccess, inheritHandle, name) = args;
                return Call(ToDword(desiredAccess), inheritHandle, name).ToInt64();
            };
        }
    }

    public partial class OpenThread
    {
        public class Native : OpenThread
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenThread", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, uint threadId);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, long), long> __Body__ => args =>
            {
                var (access, inheritHandle, threadId) = args;
                return Call(ToDword(access), inheritHandle, ToDword(threadId)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class OpenThreadToken
    {
        public class Native : OpenThreadToken
        {
            [DllImport("advapi32.dll", EntryPoint = "OpenThreadToken", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr threadhandle, uint desiredaccess, bool openasself, IntPtr tokenhandle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, bool, long), bool> __Body__ => args =>
            {
                var (threadhandle, desiredaccess, openasself, tokenhandle) = args;
                return Call(ToPointer(threadhandle), ToDword(desiredaccess), openasself,
                    ToPointer(tokenhandle));
            };
        }
    }

    public partial class OpenWaitableTimer
    {
        public class Native : OpenWaitableTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenWaitableTimerW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr Call(uint desiredAccess, bool inheritHandle, string name);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, string), long> __Body__ => args =>
            {
                var (desiredAccess, inheritHandle, name) = args;
                return Call(ToDword(desiredAccess), inheritHandle, name).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class OpenWaitableTimerA
    {
        public class Native : OpenWaitableTimerA
        {
            [DllImport("kernel32.dll", EntryPoint = "OpenWaitableTimerA", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(uint dwdesiredaccess, bool binherithandle, IntPtr lptimername);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool, long), long> __Body__ => args =>
            {
                var (dwdesiredaccess, binherithandle, lptimername) = args;
                return Call(ToDword(dwdesiredaccess), binherithandle, ToPointer(lptimername)).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class PulseEvent
    {
        public class Native : PulseEvent
        {
            [DllImport("kernel32.dll", EntryPoint = "PulseEvent", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hevent);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => hevent => Call(ToPointer(hevent));
        }
    }

    [VerifyNativeExport]
    public partial class QueryDepthSList
    {
        public class Native : QueryDepthSList
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryDepthSList", ExactSpelling = true, SetLastError = true)]
            private static extern ushort Call(IntPtr listhead);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => listhead => Call(ToPointer(listhead));
        }
    }

    public partial class QueryFullProcessImageName
    {
        public class Native : QueryFullProcessImageName
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryFullProcessImageNameW", ExactSpelling = true,
                CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr process, uint flags, StringBuilder name, ref uint size);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), (bool, long, string)> __Body__ => args =>
            {
                var (process, flags, capacity) = args;
                var name = CreateBuffer(capacity);
                uint size = (uint)name.Capacity;
                bool ok = Call(ToPointer(process), ToDword(flags), name, ref size);
                return ok ? (true, size, name.ToString()) : (false, 0L, "");
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueryFullProcessImageNameA
    {
        public class Native : QueryFullProcessImageNameA
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryFullProcessImageNameA", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, uint dwflags, IntPtr lpexename, IntPtr lpdwsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, dwflags, lpexename, lpdwsize) = args;
                return Call(ToPointer(hprocess), ToDword(dwflags), ToPointer(lpexename),
                    ToPointer(lpdwsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueryProcessAffinityUpdateMode
    {
        public class Native : QueryProcessAffinityUpdateMode
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryProcessAffinityUpdateMode", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, IntPtr lpdwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, lpdwflags) = args;
                return Call(ToPointer(hprocess), ToPointer(lpdwflags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueryProtectedPolicy
    {
        public class Native : QueryProtectedPolicy
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryProtectedPolicy", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr policyguid, IntPtr policyvalue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (policyguid, policyvalue) = args;
                return Call(ToPointer(policyguid), ToPointer(policyvalue));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueryThreadpoolStackInformation
    {
        public class Native : QueryThreadpoolStackInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryThreadpoolStackInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr ptpp, IntPtr ptpsi);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (ptpp, ptpsi) = args;
                return Call(ToPointer(ptpp), ToPointer(ptpsi));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueryUmsThreadInformation
    {
        public class Native : QueryUmsThreadInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "QueryUmsThreadInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umsthread, int umsthreadinfoclass, IntPtr umsthreadinformation,
                uint umsthreadinformationlength, IntPtr returnlength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long), bool> __Body__ => args =>
            {
                var (umsthread, umsthreadinfoclass, umsthreadinformation, umsthreadinformationlength,
                    returnlength) = args;
                return Call(ToPointer(umsthread), ToInt32(umsthreadinfoclass),
                    ToPointer(umsthreadinformation), ToDword(umsthreadinformationlength),
                    ToPointer(returnlength));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueueUserAPC
    {
        public class Native : QueueUserAPC
        {
            [DllImport("kernel32.dll", EntryPoint = "QueueUserAPC", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr pfnapc, IntPtr hthread, UIntPtr dwdata);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (pfnapc, hthread, dwdata) = args;
                return Call(ToPointer(pfnapc), ToPointer(hthread), ToUIntPointer(dwdata));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueueUserAPC2
    {
        public class Native : QueueUserAPC2
        {
            [DllImport("kernel32.dll", EntryPoint = "QueueUserAPC2", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr apcroutine, IntPtr thread, UIntPtr data, int flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (apcroutine, thread, data, flags) = args;
                return Call(ToPointer(apcroutine), ToPointer(thread),
                    ToUIntPointer(data), ToInt32(flags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class QueueUserWorkItem
    {
        public class Native : QueueUserWorkItem
        {
            [DllImport("kernel32.dll", EntryPoint = "QueueUserWorkItem", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr functionValue, IntPtr context, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (functionValue, context, flags) = args;
                return Call(ToPointer(functionValue), ToPointer(context), ToDword(flags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RegisterWaitForSingleObject
    {
        public class Native : RegisterWaitForSingleObject
        {
            [DllImport("kernel32.dll", EntryPoint = "RegisterWaitForSingleObject", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr phnewwaitobject, IntPtr hobject, IntPtr callback, IntPtr context, uint dwmilliseconds,
                uint dwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (phnewwaitobject, hobject, callback, context, dwmilliseconds, dwflags) = args;
                return Call(ToPointer(phnewwaitobject), ToPointer(hobject), ToPointer(callback),
                    ToPointer(context), ToDword(dwmilliseconds), ToDword(dwflags));
            };
        }
    }

    public partial class ReleaseMutex
    {
        public class Native : ReleaseMutex
        {
            [DllImport("kernel32.dll", EntryPoint = "ReleaseMutex", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, bool> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    [VerifyNativeExport]
    public partial class ReleaseMutexWhenCallbackReturns
    {
        public class Native : ReleaseMutexWhenCallbackReturns
        {
            [DllImport("kernel32.dll", EntryPoint = "ReleaseMutexWhenCallbackReturns", ExactSpelling = true)]
            private static extern void Call(IntPtr pci, IntPtr mutex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (pci, mutex) = args;
                Call(ToPointer(pci), ToPointer(mutex));
                return QVoid.Instance;
            };
        }
    }

    public partial class ReleaseSemaphore
    {
        public class Native : ReleaseSemaphore
        {
            [DllImport("kernel32.dll", EntryPoint = "ReleaseSemaphore", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle, int count, out int previous);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long), (bool, long)> __Body__ => args =>
            {
                var (handle, count) = args;
                int previous;
                bool ok = Call(ToPointer(handle), ToInt32(count), out previous);
                return (ok, (long)previous);
            };
        }
    }

    [VerifyNativeExport]
    public partial class ReleaseSemaphoreWhenCallbackReturns
    {
        public class Native : ReleaseSemaphoreWhenCallbackReturns
        {
            [DllImport("kernel32.dll", EntryPoint = "ReleaseSemaphoreWhenCallbackReturns", ExactSpelling = true)]
            private static extern void Call(IntPtr pci, IntPtr sem, uint crel);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), QVoid> __Body__ => args =>
            {
                var (pci, sem, crel) = args;
                Call(ToPointer(pci), ToPointer(sem), ToDword(crel));
                return QVoid.Instance;
            };
        }
    }

    public partial class ReleaseSRWLockExclusive
    {
        public class Native : ReleaseSRWLockExclusive
        {
            [DllImport("kernel32.dll", EntryPoint = "ReleaseSRWLockExclusive", ExactSpelling = true)]
            private static extern void Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => srwLock =>
            {
                Call(ToPointer(srwLock));
                return QVoid.Instance;
            };
        }
    }

    public partial class ReleaseSRWLockShared
    {
        public class Native : ReleaseSRWLockShared
        {
            [DllImport("kernel32.dll", EntryPoint = "ReleaseSRWLockShared", ExactSpelling = true)]
            private static extern void Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => srwLock =>
            {
                Call(ToPointer(srwLock));
                return QVoid.Instance;
            };
        }
    }

    public partial class ResetEvent
    {
        public class Native : ResetEvent
        {
            [DllImport("kernel32.dll", EntryPoint = "ResetEvent", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, bool> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    public partial class ResumeThread
    {
        public class Native : ResumeThread
        {
            [DllImport("kernel32.dll", EntryPoint = "ResumeThread", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr thread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => thread => Call(ToPointer(thread));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqAddPeriodicCallback
    {
        public class Native : RtwqAddPeriodicCallback
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqAddPeriodicCallback", ExactSpelling = true)]
            private static extern int Call(IntPtr callback, IntPtr context, IntPtr key);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (callback, context, key) = args;
                return Call(ToPointer(callback), ToPointer(context), ToPointer(key));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqAllocateSerialWorkQueue
    {
        public class Native : RtwqAllocateSerialWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqAllocateSerialWorkQueue", ExactSpelling = true)]
            private static extern int Call(uint workqueueidin, IntPtr workqueueidout);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (workqueueidin, workqueueidout) = args;
                return Call(ToDword(workqueueidin), ToPointer(workqueueidout));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqAllocateWorkQueue
    {
        public class Native : RtwqAllocateWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqAllocateWorkQueue", ExactSpelling = true)]
            private static extern int Call(int workqueuetype, IntPtr workqueueid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (workqueuetype, workqueueid) = args;
                return Call(ToInt32(workqueuetype), ToPointer(workqueueid));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqBeginRegisterWorkQueueWithMMCSS
    {
        public class Native : RtwqBeginRegisterWorkQueueWithMMCSS
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqBeginRegisterWorkQueueWithMMCSS", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr usageclass, uint dwtaskid, int lpriority, IntPtr donecallback,
                IntPtr donestate);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long), long> __Body__ => args =>
            {
                var (workqueueid, usageclass, dwtaskid, lpriority, donecallback, donestate) = args;
                return Call(ToDword(workqueueid), ToPointer(usageclass), ToDword(dwtaskid),
                    ToInt32(lpriority), ToPointer(donecallback), ToPointer(donestate));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqBeginUnregisterWorkQueueWithMMCSS
    {
        public class Native : RtwqBeginUnregisterWorkQueueWithMMCSS
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqBeginUnregisterWorkQueueWithMMCSS", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr donecallback, IntPtr donestate);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (workqueueid, donecallback, donestate) = args;
                return Call(ToDword(workqueueid), ToPointer(donecallback), ToPointer(donestate));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqCancelDeadline
    {
        public class Native : RtwqCancelDeadline
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqCancelDeadline", ExactSpelling = true)]
            private static extern int Call(IntPtr prequest);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => prequest => Call(ToPointer(prequest));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqCancelWorkItem
    {
        public class Native : RtwqCancelWorkItem
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqCancelWorkItem", ExactSpelling = true)]
            private static extern int Call(ulong key);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => key => Call(unchecked((ulong)key));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqCreateAsyncResult
    {
        public class Native : RtwqCreateAsyncResult
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqCreateAsyncResult", ExactSpelling = true)]
            private static extern int Call(IntPtr appobject, IntPtr callback, IntPtr appstate, IntPtr asyncresult);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (appobject, callback, appstate, asyncresult) = args;
                return Call(ToPointer(appobject), ToPointer(callback), ToPointer(appstate),
                    ToPointer(asyncresult));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqEndRegisterWorkQueueWithMMCSS
    {
        public class Native : RtwqEndRegisterWorkQueueWithMMCSS
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqEndRegisterWorkQueueWithMMCSS", ExactSpelling = true)]
            private static extern int Call(IntPtr resultValue, IntPtr taskid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (resultValue, taskid) = args;
                return Call(ToPointer(resultValue), ToPointer(taskid));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqGetWorkQueueMMCSSClass
    {
        public class Native : RtwqGetWorkQueueMMCSSClass
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqGetWorkQueueMMCSSClass", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr usageclass, IntPtr usageclasslength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (workqueueid, usageclass, usageclasslength) = args;
                return Call(ToDword(workqueueid), ToPointer(usageclass), ToPointer(usageclasslength));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqGetWorkQueueMMCSSPriority
    {
        public class Native : RtwqGetWorkQueueMMCSSPriority
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqGetWorkQueueMMCSSPriority", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr priority);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (workqueueid, priority) = args;
                return Call(ToDword(workqueueid), ToPointer(priority));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqGetWorkQueueMMCSSTaskId
    {
        public class Native : RtwqGetWorkQueueMMCSSTaskId
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqGetWorkQueueMMCSSTaskId", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr taskid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (workqueueid, taskid) = args;
                return Call(ToDword(workqueueid), ToPointer(taskid));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqInvokeCallback
    {
        public class Native : RtwqInvokeCallback
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqInvokeCallback", ExactSpelling = true)]
            private static extern int Call(IntPtr resultValue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => resultValue => Call(ToPointer(resultValue));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqJoinWorkQueue
    {
        public class Native : RtwqJoinWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqJoinWorkQueue", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr hfile, IntPtr outValue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (workqueueid, hfile, outValue) = args;
                return Call(ToDword(workqueueid), ToPointer(hfile), ToPointer(outValue));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqLockPlatform
    {
        public class Native : RtwqLockPlatform
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqLockPlatform", ExactSpelling = true)]
            private static extern int Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class RtwqLockSharedWorkQueue
    {
        public class Native : RtwqLockSharedWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqLockSharedWorkQueue", ExactSpelling = true)]
            private static extern int Call(IntPtr usageclass, int basepriority, IntPtr taskid, IntPtr id);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (usageclass, basepriority, taskid, id) = args;
                return Call(ToPointer(usageclass), ToInt32(basepriority), ToPointer(taskid),
                    ToPointer(id));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqLockWorkQueue
    {
        public class Native : RtwqLockWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqLockWorkQueue", ExactSpelling = true)]
            private static extern int Call(uint workqueueid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => workqueueid => Call(ToDword(workqueueid));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqPutWaitingWorkItem
    {
        public class Native : RtwqPutWaitingWorkItem
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqPutWaitingWorkItem", ExactSpelling = true)]
            private static extern int Call(IntPtr hevent, int lpriority, IntPtr resultValue, IntPtr key);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (hevent, lpriority, resultValue, key) = args;
                return Call(ToPointer(hevent), ToInt32(lpriority), ToPointer(resultValue),
                    ToPointer(key));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqPutWorkItem
    {
        public class Native : RtwqPutWorkItem
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqPutWorkItem", ExactSpelling = true)]
            private static extern int Call(uint dwqueue, int lpriority, IntPtr resultValue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (dwqueue, lpriority, resultValue) = args;
                return Call(ToDword(dwqueue), ToInt32(lpriority), ToPointer(resultValue));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqRegisterPlatformEvents
    {
        public class Native : RtwqRegisterPlatformEvents
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqRegisterPlatformEvents", ExactSpelling = true)]
            private static extern int Call(IntPtr platformevents);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => platformevents => Call(ToPointer(platformevents));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqRegisterPlatformWithMMCSS
    {
        public class Native : RtwqRegisterPlatformWithMMCSS
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqRegisterPlatformWithMMCSS", ExactSpelling = true)]
            private static extern int Call(IntPtr usageclass, IntPtr taskid, int lpriority);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (usageclass, taskid, lpriority) = args;
                return Call(ToPointer(usageclass), ToPointer(taskid), ToInt32(lpriority));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqRemovePeriodicCallback
    {
        public class Native : RtwqRemovePeriodicCallback
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqRemovePeriodicCallback", ExactSpelling = true)]
            private static extern int Call(uint dwkey);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => dwkey => Call(ToDword(dwkey));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqScheduleWorkItem
    {
        public class Native : RtwqScheduleWorkItem
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqScheduleWorkItem", ExactSpelling = true)]
            private static extern int Call(IntPtr resultValue, long timeout, IntPtr key);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (resultValue, timeout, key) = args;
                return Call(ToPointer(resultValue), timeout, ToPointer(key));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqSetDeadline
    {
        public class Native : RtwqSetDeadline
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqSetDeadline", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, long deadlineinhns, IntPtr prequest);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), long> __Body__ => args =>
            {
                var (workqueueid, deadlineinhns, prequest) = args;
                return Call(ToDword(workqueueid), deadlineinhns, ToPointer(prequest));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqSetDeadline2
    {
        public class Native : RtwqSetDeadline2
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqSetDeadline2", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, long deadlineinhns, long predeadlineinhns, IntPtr prequest);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), long> __Body__ => args =>
            {
                var (workqueueid, deadlineinhns, predeadlineinhns, prequest) = args;
                return Call(ToDword(workqueueid), deadlineinhns, predeadlineinhns, ToPointer(prequest));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqSetLongRunning
    {
        public class Native : RtwqSetLongRunning
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqSetLongRunning", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, bool enable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), long> __Body__ => args =>
            {
                var (workqueueid, enable) = args;
                return Call(ToDword(workqueueid), enable);
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqShutdown
    {
        public class Native : RtwqShutdown
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqShutdown", ExactSpelling = true)]
            private static extern int Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class RtwqStartup
    {
        public class Native : RtwqStartup
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqStartup", ExactSpelling = true)]
            private static extern int Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class RtwqUnjoinWorkQueue
    {
        public class Native : RtwqUnjoinWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqUnjoinWorkQueue", ExactSpelling = true)]
            private static extern int Call(uint workqueueid, IntPtr hfile);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (workqueueid, hfile) = args;
                return Call(ToDword(workqueueid), ToPointer(hfile));
            };
        }
    }

    [VerifyNativeExport]
    public partial class RtwqUnlockPlatform
    {
        public class Native : RtwqUnlockPlatform
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqUnlockPlatform", ExactSpelling = true)]
            private static extern int Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class RtwqUnlockWorkQueue
    {
        public class Native : RtwqUnlockWorkQueue
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqUnlockWorkQueue", ExactSpelling = true)]
            private static extern int Call(uint workqueueid);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => workqueueid => Call(ToDword(workqueueid));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqUnregisterPlatformEvents
    {
        public class Native : RtwqUnregisterPlatformEvents
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqUnregisterPlatformEvents", ExactSpelling = true)]
            private static extern int Call(IntPtr platformevents);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => platformevents => Call(ToPointer(platformevents));
        }
    }

    [VerifyNativeExport]
    public partial class RtwqUnregisterPlatformFromMMCSS
    {
        public class Native : RtwqUnregisterPlatformFromMMCSS
        {
            [DllImport("rtworkq.dll", EntryPoint = "RtwqUnregisterPlatformFromMMCSS", ExactSpelling = true)]
            private static extern int Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    public partial class SetCriticalSectionSpinCount
    {
        public class Native : SetCriticalSectionSpinCount
        {
            [DllImport("kernel32.dll", EntryPoint = "SetCriticalSectionSpinCount", ExactSpelling = true)]
            private static extern uint Call(IntPtr criticalSection, uint spinCount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (criticalSection, spinCount) = args;
                return Call(ToPointer(criticalSection), ToDword(spinCount));
            };
        }
    }

    public partial class SetEvent
    {
        public class Native : SetEvent
        {
            [DllImport("kernel32.dll", EntryPoint = "SetEvent", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool Call(IntPtr handle);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, bool> __Body__ => handle =>
            {
                return Call(ToPointer(handle));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetEventWhenCallbackReturns
    {
        public class Native : SetEventWhenCallbackReturns
        {
            [DllImport("kernel32.dll", EntryPoint = "SetEventWhenCallbackReturns", ExactSpelling = true)]
            private static extern void Call(IntPtr pci, IntPtr evt);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (pci, evt) = args;
                Call(ToPointer(pci), ToPointer(evt));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetPriorityClass
    {
        public class Native : SetPriorityClass
        {
            [DllImport("kernel32.dll", EntryPoint = "SetPriorityClass", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, uint dwpriorityclass);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, dwpriorityclass) = args;
                return Call(ToPointer(hprocess), ToDword(dwpriorityclass));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessAffinityMask
    {
        public class Native : SetProcessAffinityMask
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessAffinityMask", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, UIntPtr dwprocessaffinitymask);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, dwprocessaffinitymask) = args;
                return Call(ToPointer(hprocess), ToUIntPointer(dwprocessaffinitymask));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessAffinityUpdateMode
    {
        public class Native : SetProcessAffinityUpdateMode
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessAffinityUpdateMode", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, uint dwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, dwflags) = args;
                return Call(ToPointer(hprocess), ToDword(dwflags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessDefaultCpuSetMasks
    {
        public class Native : SetProcessDefaultCpuSetMasks
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessDefaultCpuSetMasks", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, IntPtr cpusetmasks, ushort cpusetmaskcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (process, cpusetmasks, cpusetmaskcount) = args;
                return Call(ToPointer(process), ToPointer(cpusetmasks),
                    checked((ushort)cpusetmaskcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessDefaultCpuSets
    {
        public class Native : SetProcessDefaultCpuSets
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessDefaultCpuSets", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, IntPtr cpusetids, uint cpusetidcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (process, cpusetids, cpusetidcount) = args;
                return Call(ToPointer(process), ToPointer(cpusetids), ToDword(cpusetidcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessDEPPolicy
    {
        public class Native : SetProcessDEPPolicy
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessDEPPolicy", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint dwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => dwflags => Call(ToDword(dwflags));
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessDynamicEHContinuationTargets
    {
        public class Native : SetProcessDynamicEHContinuationTargets
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessDynamicEHContinuationTargets", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, ushort numberoftargets, IntPtr targets);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (process, numberoftargets, targets) = args;
                return Call(ToPointer(process), checked((ushort)numberoftargets), ToPointer(targets));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessDynamicEnforcedCetCompatibleRanges
    {
        public class Native : SetProcessDynamicEnforcedCetCompatibleRanges
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessDynamicEnforcedCetCompatibleRanges", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr process, ushort numberofranges, IntPtr ranges);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (process, numberofranges, ranges) = args;
                return Call(ToPointer(process), checked((ushort)numberofranges), ToPointer(ranges));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessInformation
    {
        public class Native : SetProcessInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, int processinformationclass, IntPtr processinformation,
                uint processinformationsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, processinformationclass, processinformation, processinformationsize) = args;
                return Call(ToPointer(hprocess), ToInt32(processinformationclass),
                    ToPointer(processinformation), ToDword(processinformationsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessMitigationPolicy
    {
        public class Native : SetProcessMitigationPolicy
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessMitigationPolicy", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(int mitigationpolicy, IntPtr lpbuffer, UIntPtr dwlength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (mitigationpolicy, lpbuffer, dwlength) = args;
                return Call(ToInt32(mitigationpolicy), ToPointer(lpbuffer),
                    ToUIntPointer(dwlength));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessPriorityBoost
    {
        public class Native : SetProcessPriorityBoost
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessPriorityBoost", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, bool bdisablepriorityboost);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), bool> __Body__ => args =>
            {
                var (hprocess, bdisablepriorityboost) = args;
                return Call(ToPointer(hprocess), bdisablepriorityboost);
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessRestrictionExemption
    {
        public class Native : SetProcessRestrictionExemption
        {
            [DllImport("user32.dll", EntryPoint = "SetProcessRestrictionExemption", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(bool fenableexemption);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<bool, bool> __Body__ => fenableexemption => Call(fenableexemption);
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessShutdownParameters
    {
        public class Native : SetProcessShutdownParameters
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessShutdownParameters", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint dwlevel, uint dwflags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (dwlevel, dwflags) = args;
                return Call(ToDword(dwlevel), ToDword(dwflags));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProcessWorkingSetSize
    {
        public class Native : SetProcessWorkingSetSize
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, UIntPtr dwminimumworkingsetsize, UIntPtr dwmaximumworkingsetsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hprocess, dwminimumworkingsetsize, dwmaximumworkingsetsize) = args;
                return Call(ToPointer(hprocess), ToUIntPointer(dwminimumworkingsetsize),
                    ToUIntPointer(dwmaximumworkingsetsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetProtectedPolicy
    {
        public class Native : SetProtectedPolicy
        {
            [DllImport("kernel32.dll", EntryPoint = "SetProtectedPolicy", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr policyguid, UIntPtr policyvalue, IntPtr oldpolicyvalue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (policyguid, policyvalue, oldpolicyvalue) = args;
                return Call(ToPointer(policyguid), ToUIntPointer(policyvalue),
                    ToPointer(oldpolicyvalue));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadAffinityMask
    {
        public class Native : SetThreadAffinityMask
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadAffinityMask", ExactSpelling = true, SetLastError = true)]
            private static extern UIntPtr Call(IntPtr hthread, UIntPtr dwthreadaffinitymask);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (hthread, dwthreadaffinitymask) = args;
                return unchecked((long)Call(ToPointer(hthread), ToUIntPointer(dwthreadaffinitymask)).ToUInt64());
            };
        }
    }

    public partial class SetThreadDescription
    {
        public class Native : SetThreadDescription
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadDescription", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int Call(IntPtr thread, string description);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, string), long> __Body__ => args =>
            {
                var (thread, description) = args;
                return Call(ToPointer(thread), description);
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadGroupAffinity
    {
        public class Native : SetThreadGroupAffinity
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadGroupAffinity", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, IntPtr groupaffinity, IntPtr previousgroupaffinity);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hthread, groupaffinity, previousgroupaffinity) = args;
                return Call(ToPointer(hthread), ToPointer(groupaffinity),
                    ToPointer(previousgroupaffinity));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadIdealProcessor
    {
        public class Native : SetThreadIdealProcessor
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadIdealProcessor", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr hthread, uint dwidealprocessor);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (hthread, dwidealprocessor) = args;
                return Call(ToPointer(hthread), ToDword(dwidealprocessor));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadIdealProcessorEx
    {
        public class Native : SetThreadIdealProcessorEx
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadIdealProcessorEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, IntPtr lpidealprocessor, IntPtr lppreviousidealprocessor);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (hthread, lpidealprocessor, lppreviousidealprocessor) = args;
                return Call(ToPointer(hthread), ToPointer(lpidealprocessor),
                    ToPointer(lppreviousidealprocessor));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadInformation
    {
        public class Native : SetThreadInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, int threadinformationclass, IntPtr threadinformation,
                uint threadinformationsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (hthread, threadinformationclass, threadinformation, threadinformationsize) = args;
                return Call(ToPointer(hthread), ToInt32(threadinformationclass),
                    ToPointer(threadinformation), ToDword(threadinformationsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadpoolStackInformation
    {
        public class Native : SetThreadpoolStackInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolStackInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr ptpp, IntPtr ptpsi);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (ptpp, ptpsi) = args;
                return Call(ToPointer(ptpp), ToPointer(ptpsi));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadpoolThreadMaximum
    {
        public class Native : SetThreadpoolThreadMaximum
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolThreadMaximum", ExactSpelling = true)]
            private static extern void Call(IntPtr ptpp, uint cthrdmost);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), QVoid> __Body__ => args =>
            {
                var (ptpp, cthrdmost) = args;
                Call(ToPointer(ptpp), ToDword(cthrdmost));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadpoolThreadMinimum
    {
        public class Native : SetThreadpoolThreadMinimum
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolThreadMinimum", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr ptpp, uint cthrdmic);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (ptpp, cthrdmic) = args;
                return Call(ToPointer(ptpp), ToDword(cthrdmic));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadpoolTimer
    {
        public class Native : SetThreadpoolTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolTimer", ExactSpelling = true)]
            private static extern void Call(IntPtr pti, IntPtr pftduetime, uint msperiod, uint mswindowlength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), QVoid> __Body__ => args =>
            {
                var (pti, pftduetime, msperiod, mswindowlength) = args;
                Call(ToPointer(pti), ToPointer(pftduetime), ToDword(msperiod),
                    ToDword(mswindowlength));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadpoolTimerEx
    {
        public class Native : SetThreadpoolTimerEx
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolTimerEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pti, IntPtr pftduetime, uint msperiod, uint mswindowlength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (pti, pftduetime, msperiod, mswindowlength) = args;
                return Call(ToPointer(pti), ToPointer(pftduetime), ToDword(msperiod),
                    ToDword(mswindowlength));
            };
        }
    }

    public partial class SetThreadpoolWait
    {
        public class Native : SetThreadpoolWait
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolWait", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern void Call(IntPtr wait, IntPtr handle, IntPtr timeout);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long, long), QVoid> __Body__ => args =>
            {
                var (wait, handle, timeout) = args;
                Call(ToPointer(wait), ToPointer(handle), ToPointer(timeout));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadpoolWaitEx
    {
        public class Native : SetThreadpoolWaitEx
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadpoolWaitEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pwa, IntPtr h, IntPtr pfttimeout, IntPtr reserved);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (pwa, h, pfttimeout, reserved) = args;
                return Call(ToPointer(pwa), ToPointer(h), ToPointer(pfttimeout), ToPointer(reserved));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadPriority
    {
        public class Native : SetThreadPriority
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadPriority", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, int npriority);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hthread, npriority) = args;
                return Call(ToPointer(hthread), ToInt32(npriority));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadPriorityBoost
    {
        public class Native : SetThreadPriorityBoost
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadPriorityBoost", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, bool bdisablepriorityboost);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), bool> __Body__ => args =>
            {
                var (hthread, bdisablepriorityboost) = args;
                return Call(ToPointer(hthread), bdisablepriorityboost);
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadSelectedCpuSetMasks
    {
        public class Native : SetThreadSelectedCpuSetMasks
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadSelectedCpuSetMasks", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread, IntPtr cpusetmasks, ushort cpusetmaskcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (thread, cpusetmasks, cpusetmaskcount) = args;
                return Call(ToPointer(thread), ToPointer(cpusetmasks), checked((ushort)cpusetmaskcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadSelectedCpuSets
    {
        public class Native : SetThreadSelectedCpuSets
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadSelectedCpuSets", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread, IntPtr cpusetids, uint cpusetidcount);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (thread, cpusetids, cpusetidcount) = args;
                return Call(ToPointer(thread), ToPointer(cpusetids), ToDword(cpusetidcount));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadStackGuarantee
    {
        public class Native : SetThreadStackGuarantee
        {
            [DllImport("kernel32.dll", EntryPoint = "SetThreadStackGuarantee", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr stacksizeinbytes);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => stacksizeinbytes => Call(ToPointer(stacksizeinbytes));
        }
    }

    [VerifyNativeExport]
    public partial class SetThreadToken
    {
        public class Native : SetThreadToken
        {
            [DllImport("advapi32.dll", EntryPoint = "SetThreadToken", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr thread, IntPtr token);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (thread, token) = args;
                return Call(ToPointer(thread), ToPointer(token));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetTimerQueueTimer
    {
        public class Native : SetTimerQueueTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "SetTimerQueueTimer", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(IntPtr timerqueue, IntPtr callback, IntPtr parameter, uint duetime, uint period, bool preferio);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, bool), long> __Body__ => args =>
            {
                var (timerqueue, callback, parameter, duetime, period, preferio) = args;
                return Call(ToPointer(timerqueue), ToPointer(callback), ToPointer(parameter),
                    ToDword(duetime), ToDword(period), preferio).ToInt64();
            };
        }
    }

    [VerifyNativeExport]
    public partial class SetUmsThreadInformation
    {
        public class Native : SetUmsThreadInformation
        {
            [DllImport("kernel32.dll", EntryPoint = "SetUmsThreadInformation", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr umsthread, int umsthreadinfoclass, IntPtr umsthreadinformation,
                uint umsthreadinformationlength);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (umsthread, umsthreadinfoclass, umsthreadinformation, umsthreadinformationlength) = args;
                return Call(ToPointer(umsthread), ToInt32(umsthreadinfoclass),
                    ToPointer(umsthreadinformation), ToDword(umsthreadinformationlength));
            };
        }
    }

    public partial class SetWaitableTimer
    {
        public class Native : SetWaitableTimer
        {
            [DllImport("kernel32.dll", EntryPoint = "SetWaitableTimer", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, in long dueTime, int periodMilliseconds,
                IntPtr completionRoutine, IntPtr context, bool resume);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (handle, dueTime, periodMilliseconds) = args;
                return Call(ToPointer(handle), in dueTime, ToInt32(periodMilliseconds), IntPtr.Zero, IntPtr.Zero, false);
            };
        }
    }

    public partial class SetWaitableTimerEx
    {
        public class Native : SetWaitableTimerEx
        {
            [DllImport("kernel32.dll", EntryPoint = "SetWaitableTimerEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr handle, in long dueTime, int periodMilliseconds, IntPtr callback,
                IntPtr context, IntPtr wakeContext, uint tolerableDelay);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (handle, dueTime, periodMilliseconds, callback, context, wakeContext, tolerableDelay) = args;
                return Call(ToPointer(handle), in dueTime, ToInt32(periodMilliseconds), ToPointer(callback),
                    ToPointer(context), ToPointer(wakeContext), ToDword(tolerableDelay));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SignalObjectAndWait
    {
        public class Native : SignalObjectAndWait
        {
            [DllImport("kernel32.dll", EntryPoint = "SignalObjectAndWait", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr hobjecttosignal, IntPtr hobjecttowaiton, uint dwmilliseconds, bool balertable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, bool), long> __Body__ => args =>
            {
                var (hobjecttosignal, hobjecttowaiton, dwmilliseconds, balertable) = args;
                return Call(ToPointer(hobjecttosignal), ToPointer(hobjecttowaiton),
                    ToDword(dwmilliseconds), balertable);
            };
        }
    }

    public partial class Sleep
    {
        public class Native : Sleep
        {
            [DllImport("kernel32.dll", EntryPoint = "Sleep", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern void Call(uint milliseconds);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<long, QVoid> __Body__ => milliseconds =>
            {
                Call(ToTimeout(milliseconds));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SleepConditionVariableCS
    {
        public class Native : SleepConditionVariableCS
        {
            [DllImport("kernel32.dll", EntryPoint = "SleepConditionVariableCS", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr conditionvariable, IntPtr criticalsection, uint dwmilliseconds);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (conditionvariable, criticalsection, dwmilliseconds) = args;
                return Call(ToPointer(conditionvariable), ToPointer(criticalsection),
                    ToDword(dwmilliseconds));
            };
        }
    }

    [VerifyNativeExport]
    public partial class SleepConditionVariableSRW
    {
        public class Native : SleepConditionVariableSRW
        {
            [DllImport("kernel32.dll", EntryPoint = "SleepConditionVariableSRW", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr conditionvariable, IntPtr srwlock, uint dwmilliseconds, uint flags);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (conditionvariable, srwlock, dwmilliseconds, flags) = args;
                return Call(ToPointer(conditionvariable), ToPointer(srwlock), ToDword(dwmilliseconds),
                    ToDword(flags));
            };
        }
    }

    public partial class SleepEx
    {
        public class Native : SleepEx
        {
            [DllImport("kernel32.dll", EntryPoint = "SleepEx", ExactSpelling = true)]
            private static extern uint Call(uint milliseconds, bool alertable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), long> __Body__ => args =>
            {
                var (milliseconds, alertable) = args;
                return Call(ToTimeout(milliseconds), alertable);
            };
        }
    }

    [VerifyNativeExport]
    public partial class StartThreadpoolIo
    {
        public class Native : StartThreadpoolIo
        {
            [DllImport("kernel32.dll", EntryPoint = "StartThreadpoolIo", ExactSpelling = true)]
            private static extern void Call(IntPtr pio);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pio =>
            {
                Call(ToPointer(pio));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SubmitThreadpoolWork
    {
        public class Native : SubmitThreadpoolWork
        {
            [DllImport("kernel32.dll", EntryPoint = "SubmitThreadpoolWork", ExactSpelling = true)]
            private static extern void Call(IntPtr pwk);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => pwk =>
            {
                Call(ToPointer(pwk));
                return QVoid.Instance;
            };
        }
    }

    public partial class SuspendThread
    {
        public class Native : SuspendThread
        {
            [DllImport("kernel32.dll", EntryPoint = "SuspendThread", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr thread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => thread => Call(ToPointer(thread));
        }
    }

    [VerifyNativeExport]
    public partial class SwitchToFiber
    {
        public class Native : SwitchToFiber
        {
            [DllImport("kernel32.dll", EntryPoint = "SwitchToFiber", ExactSpelling = true)]
            private static extern void Call(IntPtr lpfiber);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => lpfiber =>
            {
                Call(ToPointer(lpfiber));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class SwitchToThread
    {
        public class Native : SwitchToThread
        {
            [DllImport("kernel32.dll", EntryPoint = "SwitchToThread", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, bool> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class TerminateProcess
    {
        public class Native : TerminateProcess
        {
            [DllImport("kernel32.dll", EntryPoint = "TerminateProcess", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hprocess, uint uexitcode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hprocess, uexitcode) = args;
                return Call(ToPointer(hprocess), ToDword(uexitcode));
            };
        }
    }

    [VerifyNativeExport]
    public partial class TerminateThread
    {
        public class Native : TerminateThread
        {
            [DllImport("kernel32.dll", EntryPoint = "TerminateThread", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr hthread, uint dwexitcode);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (hthread, dwexitcode) = args;
                return Call(ToPointer(hthread), ToDword(dwexitcode));
            };
        }
    }

    [VerifyNativeExport]
    public partial class TlsAlloc
    {
        public class Native : TlsAlloc
        {
            [DllImport("kernel32.dll", EntryPoint = "TlsAlloc", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call();

            public Native(IOperationFactory m) : base(m) { }

            public override Func<QVoid, long> __Body__ => _ => Call();
        }
    }

    [VerifyNativeExport]
    public partial class TlsFree
    {
        public class Native : TlsFree
        {
            [DllImport("kernel32.dll", EntryPoint = "TlsFree", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint dwtlsindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => dwtlsindex => Call(ToDword(dwtlsindex));
        }
    }

    [VerifyNativeExport]
    public partial class TlsGetValue
    {
        public class Native : TlsGetValue
        {
            [DllImport("kernel32.dll", EntryPoint = "TlsGetValue", ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr Call(uint dwtlsindex);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => dwtlsindex => Call(ToDword(dwtlsindex)).ToInt64();
        }
    }

    [VerifyNativeExport]
    public partial class TlsSetValue
    {
        public class Native : TlsSetValue
        {
            [DllImport("kernel32.dll", EntryPoint = "TlsSetValue", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(uint dwtlsindex, IntPtr lptlsvalue);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (dwtlsindex, lptlsvalue) = args;
                return Call(ToDword(dwtlsindex), ToPointer(lptlsvalue));
            };
        }
    }

    public partial class TryAcquireSRWLockExclusive
    {
        public class Native : TryAcquireSRWLockExclusive
        {
            [DllImport("kernel32.dll", EntryPoint = "TryAcquireSRWLockExclusive", ExactSpelling = true)]
            private static extern byte Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => srwLock => Call(ToPointer(srwLock)) != 0;
        }
    }

    public partial class TryAcquireSRWLockShared
    {
        public class Native : TryAcquireSRWLockShared
        {
            [DllImport("kernel32.dll", EntryPoint = "TryAcquireSRWLockShared", ExactSpelling = true)]
            private static extern byte Call(IntPtr srwLock);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => srwLock => Call(ToPointer(srwLock)) != 0;
        }
    }

    public partial class TryEnterCriticalSection
    {
        public class Native : TryEnterCriticalSection
        {
            [DllImport("kernel32.dll", EntryPoint = "TryEnterCriticalSection", ExactSpelling = true)]
            private static extern bool Call(IntPtr criticalSection);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => criticalSection => Call(ToPointer(criticalSection));
        }
    }

    [VerifyNativeExport]
    public partial class TrySubmitThreadpoolCallback
    {
        public class Native : TrySubmitThreadpoolCallback
        {
            [DllImport("kernel32.dll", EntryPoint = "TrySubmitThreadpoolCallback", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr pfns, IntPtr pv, IntPtr pcbe);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long), bool> __Body__ => args =>
            {
                var (pfns, pv, pcbe) = args;
                return Call(ToPointer(pfns), ToPointer(pv), ToPointer(pcbe));
            };
        }
    }

    [VerifyNativeExport]
    public partial class UmsThreadYield
    {
        public class Native : UmsThreadYield
        {
            [DllImport("kernel32.dll", EntryPoint = "UmsThreadYield", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr schedulerparam);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => schedulerparam => Call(ToPointer(schedulerparam));
        }
    }

    [VerifyNativeExport]
    public partial class UnregisterWait
    {
        public class Native : UnregisterWait
        {
            [DllImport("kernel32.dll", EntryPoint = "UnregisterWait", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr waithandle);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, bool> __Body__ => waithandle => Call(ToPointer(waithandle));
        }
    }

    [VerifyNativeExport]
    public partial class UnregisterWaitEx
    {
        public class Native : UnregisterWaitEx
        {
            [DllImport("kernel32.dll", EntryPoint = "UnregisterWaitEx", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr waithandle, IntPtr completionevent);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), bool> __Body__ => args =>
            {
                var (waithandle, completionevent) = args;
                return Call(ToPointer(waithandle), ToPointer(completionevent));
            };
        }
    }

    [VerifyNativeExport]
    public partial class UpdateProcThreadAttribute
    {
        public class Native : UpdateProcThreadAttribute
        {
            [DllImport("kernel32.dll", EntryPoint = "UpdateProcThreadAttribute", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr lpattributelist, uint dwflags, UIntPtr attribute, IntPtr lpvalue, UIntPtr cbsize,
                IntPtr lppreviousvalue, IntPtr lpreturnsize);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long, long, long, long), bool> __Body__ => args =>
            {
                var (lpattributelist, dwflags, attribute, lpvalue, cbsize, lppreviousvalue, lpreturnsize) = args;
                return Call(ToPointer(lpattributelist), ToDword(dwflags),
                    ToUIntPointer(attribute), ToPointer(lpvalue),
                    ToUIntPointer(cbsize), ToPointer(lppreviousvalue),
                    ToPointer(lpreturnsize));
            };
        }
    }

    [VerifyNativeExport]
    public partial class WaitForInputIdle
    {
        public class Native : WaitForInputIdle
        {
            [DllImport("user32.dll", EntryPoint = "WaitForInputIdle", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr hprocess, uint dwmilliseconds);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (hprocess, dwmilliseconds) = args;
                return Call(ToPointer(hprocess), ToDword(dwmilliseconds));
            };
        }
    }

    public partial class WaitForMultipleObjects
    {
        public class Native : WaitForMultipleObjects
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForMultipleObjects", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(uint count, IntPtr[] handles, bool waitAll, uint milliseconds);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(IQArray<long>, bool, long), long> __Body__ => args =>
            {
                var (handles, waitAll, milliseconds) = args;
                var values = ToWaitHandles(handles);
                return Call((uint)values.Length, values, waitAll, ToTimeout(milliseconds));
            };
        }
    }

    public partial class WaitForMultipleObjectsEx
    {
        public class Native : WaitForMultipleObjectsEx
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForMultipleObjectsEx", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(uint count, IntPtr[] handles, bool waitAll, uint milliseconds, bool alertable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(IQArray<long>, bool, long, bool), long> __Body__ => args =>
            {
                var (handles, waitAll, milliseconds, alertable) = args;
                var values = ToWaitHandles(handles);
                return Call((uint)values.Length, values, waitAll, ToTimeout(milliseconds), alertable);
            };
        }
    }

    public partial class WaitForSingleObject
    {
        public class Native : WaitForSingleObject
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint Call(IntPtr handle, uint milliseconds);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, long), long> __Body__ => args =>
            {
                var (handle, milliseconds) = args;
                return Call(ToPointer(handle), ToTimeout(milliseconds));
            };
        }
    }

    public partial class WaitForSingleObjectEx
    {
        public class Native : WaitForSingleObjectEx
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForSingleObjectEx", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr handle, uint milliseconds, bool alertable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, bool), long> __Body__ => args =>
            {
                var (handle, milliseconds, alertable) = args;
                return Call(ToPointer(handle), ToTimeout(milliseconds), alertable);
            };
        }
    }

    [VerifyNativeExport]
    public partial class WaitForThreadpoolIoCallbacks
    {
        public class Native : WaitForThreadpoolIoCallbacks
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForThreadpoolIoCallbacks", ExactSpelling = true)]
            private static extern void Call(IntPtr pio, bool fcancelpendingcallbacks);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), QVoid> __Body__ => args =>
            {
                var (pio, fcancelpendingcallbacks) = args;
                Call(ToPointer(pio), fcancelpendingcallbacks);
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WaitForThreadpoolTimerCallbacks
    {
        public class Native : WaitForThreadpoolTimerCallbacks
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForThreadpoolTimerCallbacks", ExactSpelling = true)]
            private static extern void Call(IntPtr pti, bool fcancelpendingcallbacks);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), QVoid> __Body__ => args =>
            {
                var (pti, fcancelpendingcallbacks) = args;
                Call(ToPointer(pti), fcancelpendingcallbacks);
                return QVoid.Instance;
            };
        }
    }

    public partial class WaitForThreadpoolWaitCallbacks
    {
        public class Native : WaitForThreadpoolWaitCallbacks
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForThreadpoolWaitCallbacks", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern void Call(IntPtr wait, bool cancelPending);
            public Native(IOperationFactory m) : base(m)
            {
            }
            public override Func<(long, bool), QVoid> __Body__ => args =>
            {
                var (wait, cancelPending) = args;
                Call(ToPointer(wait), cancelPending);
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WaitForThreadpoolWorkCallbacks
    {
        public class Native : WaitForThreadpoolWorkCallbacks
        {
            [DllImport("kernel32.dll", EntryPoint = "WaitForThreadpoolWorkCallbacks", ExactSpelling = true)]
            private static extern void Call(IntPtr pwk, bool fcancelpendingcallbacks);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, bool), QVoid> __Body__ => args =>
            {
                var (pwk, fcancelpendingcallbacks) = args;
                Call(ToPointer(pwk), fcancelpendingcallbacks);
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WaitOnAddress
    {
        public class Native : WaitOnAddress
        {
            [DllImport("api-ms-win-core-synch-l1-2-0.dll", EntryPoint = "WaitOnAddress", ExactSpelling = true, SetLastError = true)]
            private static extern bool Call(IntPtr address, IntPtr compareaddress, UIntPtr addresssize, uint dwmilliseconds);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long, long, long), bool> __Body__ => args =>
            {
                var (address, compareaddress, addresssize, dwmilliseconds) = args;
                return Call(ToPointer(address), ToPointer(compareaddress),
                    ToUIntPointer(addresssize), ToDword(dwmilliseconds));
            };
        }
    }

    [VerifyNativeExport]
    public partial class WakeAllConditionVariable
    {
        public class Native : WakeAllConditionVariable
        {
            [DllImport("kernel32.dll", EntryPoint = "WakeAllConditionVariable", ExactSpelling = true)]
            private static extern void Call(IntPtr conditionvariable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => conditionvariable =>
            {
                Call(ToPointer(conditionvariable));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WakeByAddressAll
    {
        public class Native : WakeByAddressAll
        {
            [DllImport("api-ms-win-core-synch-l1-2-0.dll", EntryPoint = "WakeByAddressAll", ExactSpelling = true)]
            private static extern void Call(IntPtr address);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => address =>
            {
                Call(ToPointer(address));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WakeByAddressSingle
    {
        public class Native : WakeByAddressSingle
        {
            [DllImport("api-ms-win-core-synch-l1-2-0.dll", EntryPoint = "WakeByAddressSingle", ExactSpelling = true)]
            private static extern void Call(IntPtr address);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => address =>
            {
                Call(ToPointer(address));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WakeConditionVariable
    {
        public class Native : WakeConditionVariable
        {
            [DllImport("kernel32.dll", EntryPoint = "WakeConditionVariable", ExactSpelling = true)]
            private static extern void Call(IntPtr conditionvariable);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, QVoid> __Body__ => conditionvariable =>
            {
                Call(ToPointer(conditionvariable));
                return QVoid.Instance;
            };
        }
    }

    [VerifyNativeExport]
    public partial class WinExec
    {
        public class Native : WinExec
        {
            [DllImport("kernel32.dll", EntryPoint = "WinExec", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr lpcmdline, uint ucmdshow);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<(long, long), long> __Body__ => args =>
            {
                var (lpcmdline, ucmdshow) = args;
                return Call(ToPointer(lpcmdline), ToDword(ucmdshow));
            };
        }
    }

    [VerifyNativeExport]
    public partial class Wow64SetThreadDefaultGuestMachine
    {
        public class Native : Wow64SetThreadDefaultGuestMachine
        {
            [DllImport("api-ms-win-core-wow64-l1-1-1.dll", EntryPoint = "Wow64SetThreadDefaultGuestMachine", ExactSpelling = true, SetLastError = true)]
            private static extern ushort Call(ushort machine);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => machine => Call(checked((ushort)machine));
        }
    }

    [VerifyNativeExport]
    public partial class Wow64SuspendThread
    {
        public class Native : Wow64SuspendThread
        {
            [DllImport("kernel32.dll", EntryPoint = "Wow64SuspendThread", ExactSpelling = true, SetLastError = true)]
            private static extern uint Call(IntPtr hthread);

            public Native(IOperationFactory m) : base(m) { }

            public override Func<long, long> __Body__ => hthread => Call(ToPointer(hthread));
        }
    }
}
