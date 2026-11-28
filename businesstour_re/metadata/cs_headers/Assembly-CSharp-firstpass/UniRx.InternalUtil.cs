// Assembly: Assembly-CSharp-firstpass.dll

namespace UniRx.InternalUtil
{
    // Token: 0x0200031F | TypeDefIndex: 14425
    internal sealed class AsyncLock : System.IDisposable
    {
        Type#21522 queue; // 0x040008CC
        Type#28949 isAcquired; // 0x040008CD
        Type#28949 hasFaulted; // 0x040008CE
        public System.Void Wait(System.Action action); // 0x0600102F
        public virtual System.Void Dispose(); // 0x06001030
        public System.Void .ctor(); // 0x06001031
    }

    // Token: 0x02000320 | TypeDefIndex: 14426
    internal interface ICancellableTaskCompletionSource
    {
        System.Boolean TrySetException(System.Exception exception); // 0x06001032
        System.Boolean TrySetCanceled(); // 0x06001033
    }

    // Token: 0x02000321 | TypeDefIndex: 14427
    internal class CancellableTaskCompletionSource`1 : Type#22465, UniRx.InternalUtil.ICancellableTaskCompletionSource
    {
        public System.Void .ctor(); // 0x06001034
        private virtual System.Boolean UniRx.InternalUtil.ICancellableTaskCompletionSource.TrySetException(System.Exception exception); // 0x06001035
        private virtual System.Boolean UniRx.InternalUtil.ICancellableTaskCompletionSource.TrySetCanceled(); // 0x06001036
    }

    // Token: 0x02000322 | TypeDefIndex: 14428
    internal static class ExceptionExtensions
    {
        public static System.Void Throw(System.Exception exception); // 0x06001037
    }

    // Token: 0x02000323 | TypeDefIndex: 14429
    public class ImmutableList`1
    {
        Type#16704 Empty; // 0x040008CF
        Type#25567 data; // 0x040008D0
        Type#25566 Data { get; } // 0x17000126
        public Type#25566 get_Data(); // 0x06001038
        private System.Void .ctor(); // 0x06001039
        public System.Void .ctor(Type#25566 data); // 0x0600103A
        public Type#16703 Add(Type#2343 value); // 0x0600103B
        public Type#16703 Remove(Type#2343 value); // 0x0600103C
        public System.Int32 IndexOf(Type#2343 value); // 0x0600103D
        private static System.Void .cctor(); // 0x0600103E
    }

    // Token: 0x02000324 | TypeDefIndex: 14430
    public class ListObserver`1 : Type#15293
    {
        Type#16707 _observers; // 0x040008D1
        public System.Void .ctor(Type#16706 observers); // 0x0600103F
        public virtual System.Void OnCompleted(); // 0x06001040
        public virtual System.Void OnError(System.Exception error); // 0x06001041
        public virtual System.Void OnNext(Type#2403 value); // 0x06001042
        internal Type#15293 Add(Type#15293 observer); // 0x06001043
        internal Type#15293 Remove(Type#15293 observer); // 0x06001044
    }

    // Token: 0x02000325 | TypeDefIndex: 14431
    public class EmptyObserver`1 : Type#15279
    {
        Type#8769 Instance; // 0x040008D2
        private System.Void .ctor(); // 0x06001045
        public virtual System.Void OnCompleted(); // 0x06001046
        public virtual System.Void OnError(System.Exception error); // 0x06001047
        public virtual System.Void OnNext(Type#2101 value); // 0x06001048
        private static System.Void .cctor(); // 0x06001049
    }

    // Token: 0x02000326 | TypeDefIndex: 14432
    public class ThrowObserver`1 : Type#15345
    {
        Type#22782 Instance; // 0x040008D3
        private System.Void .ctor(); // 0x0600104A
        public virtual System.Void OnCompleted(); // 0x0600104B
        public virtual System.Void OnError(System.Exception error); // 0x0600104C
        public virtual System.Void OnNext(Type#2677 value); // 0x0600104D
        private static System.Void .cctor(); // 0x0600104E
    }

    // Token: 0x02000327 | TypeDefIndex: 14433
    public class DisposedObserver`1 : Type#15265
    {
        Type#8681 Instance; // 0x040008D4
        private System.Void .ctor(); // 0x0600104F
        public virtual System.Void OnCompleted(); // 0x06001050
        public virtual System.Void OnError(System.Exception error); // 0x06001051
        public virtual System.Void OnNext(Type#2078 value); // 0x06001052
        private static System.Void .cctor(); // 0x06001053
    }

    // Token: 0x02000328 | TypeDefIndex: 14434
    public class MicroCoroutine
    {
        Type#38124 InitialSize; // 0x040008D5
        Type#41090 runningAndQueueLock; // 0x040008D6
        Type#41090 arrayLock; // 0x040008D7
        Type#6345 unhandledExceptionCallback; // 0x040008D8
        Type#38101 tail; // 0x040008D9
        Type#28949 running; // 0x040008DA
        Type#26261 coroutines; // 0x040008DB
        Type#21535 waitQueue; // 0x040008DC
        public System.Void .ctor(Type#6341 unhandledExceptionCallback); // 0x06001054
        public System.Void AddCoroutine(System.Collections.IEnumerator enumerator); // 0x06001055
        public System.Void Run(); // 0x06001056
    }

    // Token: 0x02000329 | TypeDefIndex: 14436
    internal class PriorityQueue`1
    {
        Type#38144 _count; // 0x040008DD
        Type#25788 _items; // 0x040008DE
        Type#38101 _size; // 0x040008DF
        System.Int32 Count { get; } // 0x17000127
        public System.Void .ctor(); // 0x06001057
        public System.Void .ctor(System.Int32 capacity); // 0x06001058
        private System.Boolean IsHigherPriority(System.Int32 left, System.Int32 right); // 0x06001059
        private System.Void Percolate(System.Int32 index); // 0x0600105A
        private System.Void Heapify(); // 0x0600105B
        private System.Void Heapify(System.Int32 index); // 0x0600105C
        public System.Int32 get_Count(); // 0x0600105D
        public Type#2508 Peek(); // 0x0600105E
        private System.Void RemoveAt(System.Int32 index); // 0x0600105F
        public Type#2508 Dequeue(); // 0x06001060
        public System.Void Enqueue(Type#2508 item); // 0x06001061
        public System.Boolean Remove(Type#2508 item); // 0x06001062
        private static System.Void .cctor(); // 0x06001063

        // Token: 0x0200032A | TypeDefIndex: 14435
        private struct IndexedItem : Type#11414
        {
            Type#3329 Value; // 0x040008E0
            Type#38143 Id; // 0x040008E1
            public virtual System.Int32 CompareTo(Type#16719 other); // 0x06001064
        }
    }

    // Token: 0x0200032B | TypeDefIndex: 14437
    internal static class PromiseHelper
    {
        internal static System.Void TrySetResultAll(Type#12299 source, Type#1427 value); // 0x06001065
    }

    // Token: 0x0200032C | TypeDefIndex: 14438
    internal class ScheduledItem : Type#11463
    {
        Type#28982 _disposable; // 0x040008E2
        Type#46859 _dueTime; // 0x040008E3
        Type#27440 _action; // 0x040008E4
        System.TimeSpan DueTime { get; } // 0x17000128
        System.IDisposable Cancellation { get; } // 0x17000129
        System.Boolean IsCanceled { get; } // 0x1700012A
        public System.Void .ctor(System.Action action, System.TimeSpan dueTime); // 0x06001066
        public System.TimeSpan get_DueTime(); // 0x06001067
        public System.Void Invoke(); // 0x06001068
        public virtual System.Int32 CompareTo(UniRx.InternalUtil.ScheduledItem other); // 0x06001069
        public static System.Boolean op_LessThan(UniRx.InternalUtil.ScheduledItem left, UniRx.InternalUtil.ScheduledItem right); // 0x0600106A
        public static System.Boolean op_LessThanOrEqual(UniRx.InternalUtil.ScheduledItem left, UniRx.InternalUtil.ScheduledItem right); // 0x0600106B
        public static System.Boolean op_GreaterThan(UniRx.InternalUtil.ScheduledItem left, UniRx.InternalUtil.ScheduledItem right); // 0x0600106C
        public static System.Boolean op_GreaterThanOrEqual(UniRx.InternalUtil.ScheduledItem left, UniRx.InternalUtil.ScheduledItem right); // 0x0600106D
        public static System.Boolean op_Equality(UniRx.InternalUtil.ScheduledItem left, UniRx.InternalUtil.ScheduledItem right); // 0x0600106E
        public static System.Boolean op_Inequality(UniRx.InternalUtil.ScheduledItem left, UniRx.InternalUtil.ScheduledItem right); // 0x0600106F
        public virtual System.Boolean Equals(System.Object obj); // 0x06001070
        public virtual System.Int32 GetHashCode(); // 0x06001071
        public System.IDisposable get_Cancellation(); // 0x06001072
        public System.Boolean get_IsCanceled(); // 0x06001073
    }

    // Token: 0x0200032D | TypeDefIndex: 14439
    internal class SchedulerQueue
    {
        Type#21368 _queue; // 0x040008E5
        System.Int32 Count { get; } // 0x1700012B
        public System.Void .ctor(); // 0x06001074
        public System.Void .ctor(System.Int32 capacity); // 0x06001075
        public System.Int32 get_Count(); // 0x06001076
        public System.Void Enqueue(UniRx.InternalUtil.ScheduledItem scheduledItem); // 0x06001077
        public System.Boolean Remove(UniRx.InternalUtil.ScheduledItem scheduledItem); // 0x06001078
        public UniRx.InternalUtil.ScheduledItem Dequeue(); // 0x06001079
        public UniRx.InternalUtil.ScheduledItem Peek(); // 0x0600107A
    }

    // Token: 0x0200032E | TypeDefIndex: 14440
    public class ThreadSafeQueueWorker
    {
        Type#38124 MaxArrayLength; // 0x040008E6
        Type#38124 InitialSize; // 0x040008E7
        Type#41085 gate; // 0x040008E8
        Type#28949 dequing; // 0x040008E9
        Type#38101 actionListCount; // 0x040008EA
        Type#25725 actionList; // 0x040008EB
        Type#26518 actionStates; // 0x040008EC
        Type#38101 waitingListCount; // 0x040008ED
        Type#25725 waitingList; // 0x040008EE
        Type#26518 waitingStates; // 0x040008EF
        public System.Void Enqueue(Type#6668 action, System.Object state); // 0x0600107B
        public System.Void ExecuteAll(Type#6341 unhandledExceptionCallback); // 0x0600107C
        public System.Void .ctor(); // 0x0600107D
    }

    // Token: 0x0200032F | TypeDefIndex: 14455
    internal static class UnityEqualityComparer
    {
        Type#13011 Vector2; // 0x040008F0
        Type#13015 Vector3; // 0x040008F1
        Type#13019 Vector4; // 0x040008F2
        Type#12987 Color; // 0x040008F3
        Type#12989 Color32; // 0x040008F4
        Type#13001 Rect; // 0x040008F5
        Type#12981 Bounds; // 0x040008F6
        Type#12997 Quaternion; // 0x040008F7
        Type#43973 vector2Type; // 0x040008F8
        Type#43973 vector3Type; // 0x040008F9
        Type#43973 vector4Type; // 0x040008FA
        Type#43973 colorType; // 0x040008FB
        Type#43973 color32Type; // 0x040008FC
        Type#43973 rectType; // 0x040008FD
        Type#43973 boundsType; // 0x040008FE
        Type#43973 quaternionType; // 0x040008FF
        Type#13013 Vector2Int; // 0x04000900
        Type#13017 Vector3Int; // 0x04000901
        Type#12999 RangeInt; // 0x04000902
        Type#13003 RectInt; // 0x04000903
        Type#12983 BoundsInt; // 0x04000904
        Type#43973 vector2IntType; // 0x04000905
        Type#43973 vector3IntType; // 0x04000906
        Type#43973 rangeIntType; // 0x04000907
        Type#43973 rectIntType; // 0x04000908
        Type#43973 boundsIntType; // 0x04000909
        public static Type#12900 GetDefault(); // 0x0600107E
        private static System.Object GetDefaultHelper(System.Type type); // 0x0600107F
        private static System.Void .cctor(); // 0x06001080

        // Token: 0x02000330 | TypeDefIndex: 14441
        private static class Cache`1
        {
            Type#12944 Comparer; // 0x0400090A
            private static System.Void .cctor(); // 0x06001081
        }

        // Token: 0x02000331 | TypeDefIndex: 14442
        private sealed class Vector2EqualityComparer : Type#13010
        {
            public virtual System.Boolean Equals(UnityEngine.Vector2 self, UnityEngine.Vector2 vector); // 0x06001082
            public virtual System.Int32 GetHashCode(UnityEngine.Vector2 obj); // 0x06001083
            public System.Void .ctor(); // 0x06001084
        }

        // Token: 0x02000332 | TypeDefIndex: 14443
        private sealed class Vector3EqualityComparer : Type#13014
        {
            public virtual System.Boolean Equals(UnityEngine.Vector3 self, UnityEngine.Vector3 vector); // 0x06001085
            public virtual System.Int32 GetHashCode(UnityEngine.Vector3 obj); // 0x06001086
            public System.Void .ctor(); // 0x06001087
        }

        // Token: 0x02000333 | TypeDefIndex: 14444
        private sealed class Vector4EqualityComparer : Type#13018
        {
            public virtual System.Boolean Equals(UnityEngine.Vector4 self, UnityEngine.Vector4 vector); // 0x06001088
            public virtual System.Int32 GetHashCode(UnityEngine.Vector4 obj); // 0x06001089
            public System.Void .ctor(); // 0x0600108A
        }

        // Token: 0x02000334 | TypeDefIndex: 14445
        private sealed class ColorEqualityComparer : Type#12986
        {
            public virtual System.Boolean Equals(UnityEngine.Color self, UnityEngine.Color other); // 0x0600108B
            public virtual System.Int32 GetHashCode(UnityEngine.Color obj); // 0x0600108C
            public System.Void .ctor(); // 0x0600108D
        }

        // Token: 0x02000335 | TypeDefIndex: 14446
        private sealed class RectEqualityComparer : Type#13000
        {
            public virtual System.Boolean Equals(UnityEngine.Rect self, UnityEngine.Rect other); // 0x0600108E
            public virtual System.Int32 GetHashCode(UnityEngine.Rect obj); // 0x0600108F
            public System.Void .ctor(); // 0x06001090
        }

        // Token: 0x02000336 | TypeDefIndex: 14447
        private sealed class BoundsEqualityComparer : Type#12980
        {
            public virtual System.Boolean Equals(UnityEngine.Bounds self, UnityEngine.Bounds vector); // 0x06001091
            public virtual System.Int32 GetHashCode(UnityEngine.Bounds obj); // 0x06001092
            public System.Void .ctor(); // 0x06001093
        }

        // Token: 0x02000337 | TypeDefIndex: 14448
        private sealed class QuaternionEqualityComparer : Type#12996
        {
            public virtual System.Boolean Equals(UnityEngine.Quaternion self, UnityEngine.Quaternion vector); // 0x06001094
            public virtual System.Int32 GetHashCode(UnityEngine.Quaternion obj); // 0x06001095
            public System.Void .ctor(); // 0x06001096
        }

        // Token: 0x02000338 | TypeDefIndex: 14449
        private sealed class Color32EqualityComparer : Type#12988
        {
            public virtual System.Boolean Equals(UnityEngine.Color32 self, UnityEngine.Color32 vector); // 0x06001097
            public virtual System.Int32 GetHashCode(UnityEngine.Color32 obj); // 0x06001098
            public System.Void .ctor(); // 0x06001099
        }

        // Token: 0x02000339 | TypeDefIndex: 14450
        private sealed class Vector2IntEqualityComparer : Type#13012
        {
            public virtual System.Boolean Equals(UnityEngine.Vector2Int self, UnityEngine.Vector2Int vector); // 0x0600109A
            public virtual System.Int32 GetHashCode(UnityEngine.Vector2Int obj); // 0x0600109B
            public System.Void .ctor(); // 0x0600109C
        }

        // Token: 0x0200033A | TypeDefIndex: 14451
        private sealed class Vector3IntEqualityComparer : Type#13016
        {
            Type#58523 Default; // 0x0400090B
            public virtual System.Boolean Equals(UnityEngine.Vector3Int self, UnityEngine.Vector3Int vector); // 0x0600109D
            public virtual System.Int32 GetHashCode(UnityEngine.Vector3Int obj); // 0x0600109E
            public System.Void .ctor(); // 0x0600109F
            private static System.Void .cctor(); // 0x060010A0
        }

        // Token: 0x0200033B | TypeDefIndex: 14452
        private sealed class RangeIntEqualityComparer : Type#12998
        {
            public virtual System.Boolean Equals(UnityEngine.RangeInt self, UnityEngine.RangeInt vector); // 0x060010A1
            public virtual System.Int32 GetHashCode(UnityEngine.RangeInt obj); // 0x060010A2
            public System.Void .ctor(); // 0x060010A3
        }

        // Token: 0x0200033C | TypeDefIndex: 14453
        private sealed class RectIntEqualityComparer : Type#13002
        {
            public virtual System.Boolean Equals(UnityEngine.RectInt self, UnityEngine.RectInt other); // 0x060010A4
            public virtual System.Int32 GetHashCode(UnityEngine.RectInt obj); // 0x060010A5
            public System.Void .ctor(); // 0x060010A6
        }

        // Token: 0x0200033D | TypeDefIndex: 14454
        private sealed class BoundsIntEqualityComparer : Type#12982
        {
            public virtual System.Boolean Equals(UnityEngine.BoundsInt self, UnityEngine.BoundsInt vector); // 0x060010A7
            public virtual System.Int32 GetHashCode(UnityEngine.BoundsInt obj); // 0x060010A8
            public System.Void .ctor(); // 0x060010A9
        }
    }

}