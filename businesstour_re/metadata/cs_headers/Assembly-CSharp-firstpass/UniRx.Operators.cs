// Assembly: Assembly-CSharp-firstpass.dll

namespace UniRx.Operators
{
    // Token: 0x020001A3 | TypeDefIndex: 14046
    internal class AggregateObservable`1 : Type#19357
    {
        Type#14461 source; // 0x040004A5
        Type#10798 accumulator; // 0x040004A6
        public System.Void .ctor(Type#14460 source, Type#10797 accumulator); // 0x06000AA0
        protected virtual System.IDisposable SubscribeCore(Type#15244 observer, System.IDisposable cancel); // 0x06000AA1

        // Token: 0x020001A4 | TypeDefIndex: 14045
        private class Aggregate : Type#19483
        {
            Type#7197 parent; // 0x040004A7
            Type#2830 accumulation; // 0x040004A8
            Type#28949 seenValue; // 0x040004A9
            public System.Void .ctor(Type#7196 parent, Type#15354 observer, System.IDisposable cancel); // 0x06000AA2
            public virtual System.Void OnNext(Type#2829 value); // 0x06000AA3
            public virtual System.Void OnError(System.Exception error); // 0x06000AA4
            public virtual System.Void OnCompleted(); // 0x06000AA5
        }
    }

    // Token: 0x020001A5 | TypeDefIndex: 14048
    internal class AggregateObservable`2 : Type#19428
    {
        Type#14463 source; // 0x040004AA
        Type#4105 seed; // 0x040004AB
        Type#10846 accumulator; // 0x040004AC
        public System.Void .ctor(Type#14462 source, Type#4104 seed, Type#10845 accumulator); // 0x06000AA6
        protected virtual System.IDisposable SubscribeCore(Type#15543 observer, System.IDisposable cancel); // 0x06000AA7

        // Token: 0x020001A6 | TypeDefIndex: 14047
        private class Aggregate : Type#19484
        {
            Type#7199 parent; // 0x040004AD
            Type#4368 accumulation; // 0x040004AE
            public System.Void .ctor(Type#7198 parent, Type#15559 observer, System.IDisposable cancel); // 0x06000AA8
            public virtual System.Void OnNext(Type#2831 value); // 0x06000AA9
            public virtual System.Void OnError(System.Exception error); // 0x06000AAA
            public virtual System.Void OnCompleted(); // 0x06000AAB
        }
    }

    // Token: 0x020001A7 | TypeDefIndex: 14050
    internal class AggregateObservable`3 : Type#19439
    {
        Type#14465 source; // 0x040004AF
        Type#4107 seed; // 0x040004B0
        Type#10848 accumulator; // 0x040004B1
        Type#10198 resultSelector; // 0x040004B2
        public System.Void .ctor(Type#14464 source, Type#4106 seed, Type#10847 accumulator, Type#10197 resultSelector); // 0x06000AAC
        protected virtual System.IDisposable SubscribeCore(Type#15596 observer, System.IDisposable cancel); // 0x06000AAD

        // Token: 0x020001A8 | TypeDefIndex: 14049
        private class Aggregate : Type#19485
        {
            Type#7201 parent; // 0x040004B3
            Type#4370 accumulation; // 0x040004B4
            public System.Void .ctor(Type#7200 parent, Type#15602 observer, System.IDisposable cancel); // 0x06000AAE
            public virtual System.Void OnNext(Type#2832 value); // 0x06000AAF
            public virtual System.Void OnError(System.Exception error); // 0x06000AB0
            public virtual System.Void OnCompleted(); // 0x06000AB1
        }
    }

    // Token: 0x020001A9 | TypeDefIndex: 14055
    internal class AmbObservable`1 : Type#19358
    {
        Type#14467 source; // 0x040004B5
        Type#14467 second; // 0x040004B6
        public System.Void .ctor(Type#14466 source, Type#14466 second); // 0x06000AB2
        protected virtual System.IDisposable SubscribeCore(Type#15245 observer, System.IDisposable cancel); // 0x06000AB3

        // Token: 0x020001AA | TypeDefIndex: 14054
        private class AmbOuterObserver : Type#19486
        {
            Type#7269 parent; // 0x040004B7
            Type#41090 gate; // 0x040004B8
            Type#44828 leftSubscription; // 0x040004B9
            Type#44828 rightSubscription; // 0x040004BA
            Type#7272 choice; // 0x040004BB
            public System.Void .ctor(Type#7268 parent, Type#15357 observer, System.IDisposable cancel); // 0x06000AB4
            public System.IDisposable Run(); // 0x06000AB5
            public virtual System.Void OnNext(Type#2837 value); // 0x06000AB6
            public virtual System.Void OnError(System.Exception error); // 0x06000AB7
            public virtual System.Void OnCompleted(); // 0x06000AB8

            // Token: 0x020001AB | TypeDefIndex: 14051
            private enum AmbState
            {
                Type#38121 value__; // 0x040004BC
                Type#7275 Left; // 0x040004BD
                Type#7275 Right; // 0x040004BE
                Type#7275 Neither; // 0x040004BF
            }

            // Token: 0x020001AC | TypeDefIndex: 14052
            private class Amb : Type#15522
            {
                Type#15523 targetObserver; // 0x040004C0
                Type#35653 targetDisposable; // 0x040004C1
                public virtual System.Void OnNext(Type#3654 value); // 0x06000AB9
                public virtual System.Void OnError(System.Exception error); // 0x06000ABA
                public virtual System.Void OnCompleted(); // 0x06000ABB
                public System.Void .ctor(); // 0x06000ABC
            }

            // Token: 0x020001AD | TypeDefIndex: 14053
            private class AmbDecisionObserver : Type#15524
            {
                Type#7271 parent; // 0x040004C2
                Type#7274 me; // 0x040004C3
                Type#35654 otherSubscription; // 0x040004C4
                Type#7267 self; // 0x040004C5
                public System.Void .ctor(Type#7270 parent, Type#7273 me, System.IDisposable otherSubscription, Type#7266 self); // 0x06000ABD
                public virtual System.Void OnNext(Type#3655 value); // 0x06000ABE
                public virtual System.Void OnError(System.Exception error); // 0x06000ABF
                public virtual System.Void OnCompleted(); // 0x06000AC0
            }
        }
    }

    // Token: 0x020001AE | TypeDefIndex: 14057
    internal class AsObservableObservable`1 : Type#19359
    {
        Type#14469 source; // 0x040004C6
        public System.Void .ctor(Type#14468 source); // 0x06000AC1
        protected virtual System.IDisposable SubscribeCore(Type#15246 observer, System.IDisposable cancel); // 0x06000AC2

        // Token: 0x020001AF | TypeDefIndex: 14056
        private class AsObservable : Type#19487
        {
            public System.Void .ctor(Type#15358 observer, System.IDisposable cancel); // 0x06000AC3
            public virtual System.Void OnNext(Type#2855 value); // 0x06000AC4
            public virtual System.Void OnError(System.Exception error); // 0x06000AC5
            public virtual System.Void OnCompleted(); // 0x06000AC6
        }
    }

    // Token: 0x020001B0 | TypeDefIndex: 14059
    internal class AsSingleUnitObservableObservable`1 : Type#19479
    {
        Type#14471 source; // 0x040004C7
        public System.Void .ctor(Type#14470 source); // 0x06000AC7
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000AC8

        // Token: 0x020001B1 | TypeDefIndex: 14058
        private class AsSingleUnitObservable : Type#19488
        {
            public System.Void .ctor(Type#15706 observer, System.IDisposable cancel); // 0x06000AC9
            public virtual System.Void OnNext(Type#2856 value); // 0x06000ACA
            public virtual System.Void OnError(System.Exception error); // 0x06000ACB
            public virtual System.Void OnCompleted(); // 0x06000ACC
        }
    }

    // Token: 0x020001B2 | TypeDefIndex: 14061
    internal class AsUnitObservableObservable`1 : Type#19479
    {
        Type#14473 source; // 0x040004C8
        public System.Void .ctor(Type#14472 source); // 0x06000ACD
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000ACE

        // Token: 0x020001B3 | TypeDefIndex: 14060
        private class AsUnitObservable : Type#19489
        {
            public System.Void .ctor(Type#15706 observer, System.IDisposable cancel); // 0x06000ACF
            public virtual System.Void OnNext(Type#2857 value); // 0x06000AD0
            public virtual System.Void OnError(System.Exception error); // 0x06000AD1
            public virtual System.Void OnCompleted(); // 0x06000AD2
        }
    }

    // Token: 0x020001B4 | TypeDefIndex: 14070
    internal class BufferObservable`1 : Type#19464
    {
        Type#14480 source; // 0x040004C9
        Type#38110 count; // 0x040004CA
        Type#38110 skip; // 0x040004CB
        Type#46859 timeSpan; // 0x040004CC
        Type#46859 timeShift; // 0x040004CD
        Type#37014 scheduler; // 0x040004CE
        public System.Void .ctor(Type#14479 source, System.Int32 count, System.Int32 skip); // 0x06000AD3
        public System.Void .ctor(Type#14479 source, System.TimeSpan timeSpan, System.TimeSpan timeShift, UniRx.IScheduler scheduler); // 0x06000AD4
        public System.Void .ctor(Type#14479 source, System.TimeSpan timeSpan, System.Int32 count, UniRx.IScheduler scheduler); // 0x06000AD5
        protected virtual System.IDisposable SubscribeCore(Type#15649 observer, System.IDisposable cancel); // 0x06000AD6

        // Token: 0x020001B5 | TypeDefIndex: 14062
        private class Buffer : Type#19491
        {
            Type#7509 parent; // 0x040004CF
            Type#17526 list; // 0x040004D0
            public System.Void .ctor(Type#7508 parent, Type#15656 observer, System.IDisposable cancel); // 0x06000AD7
            public System.IDisposable Run(); // 0x06000AD8
            public virtual System.Void OnNext(Type#2910 value); // 0x06000AD9
            public virtual System.Void OnError(System.Exception error); // 0x06000ADA
            public virtual System.Void OnCompleted(); // 0x06000ADB
        }

        // Token: 0x020001B6 | TypeDefIndex: 14063
        private class Buffer_ : Type#19495
        {
            Type#7517 parent; // 0x040004D1
            Type#21512 q; // 0x040004D2
            Type#38101 index; // 0x040004D3
            public System.Void .ctor(Type#7516 parent, Type#15660 observer, System.IDisposable cancel); // 0x06000ADC
            public System.IDisposable Run(); // 0x06000ADD
            public virtual System.Void OnNext(Type#2914 value); // 0x06000ADE
            public virtual System.Void OnError(System.Exception error); // 0x06000ADF
            public virtual System.Void OnCompleted(); // 0x06000AE0
        }

        // Token: 0x020001B7 | TypeDefIndex: 14065
        private class BufferT : Type#19492
        {
            Type#25647 EmptyArray; // 0x040004D4
            Type#7511 parent; // 0x040004D5
            Type#41090 gate; // 0x040004D6
            Type#17527 list; // 0x040004D7
            public System.Void .ctor(Type#7510 parent, Type#15657 observer, System.IDisposable cancel); // 0x06000AE1
            public System.IDisposable Run(); // 0x06000AE2
            public virtual System.Void OnNext(Type#2911 value); // 0x06000AE3
            public virtual System.Void OnError(System.Exception error); // 0x06000AE4
            public virtual System.Void OnCompleted(); // 0x06000AE5
            private static System.Void .cctor(); // 0x06000AE6

            // Token: 0x020001B8 | TypeDefIndex: 14064
            private class Buffer : Type#15699
            {
                Type#7524 parent; // 0x040004D8
                public System.Void .ctor(Type#7523 parent); // 0x06000AE7
                public virtual System.Void OnNext(System.Int64 value); // 0x06000AE8
                public virtual System.Void OnError(System.Exception error); // 0x06000AE9
                public virtual System.Void OnCompleted(); // 0x06000AEA
            }
        }

        // Token: 0x020001B9 | TypeDefIndex: 14067
        private class BufferTS : Type#19494
        {
            Type#7515 parent; // 0x040004D9
            Type#41090 gate; // 0x040004DA
            Type#21509 q; // 0x040004DB
            Type#46854 totalTime; // 0x040004DC
            Type#46854 nextShift; // 0x040004DD
            Type#46854 nextSpan; // 0x040004DE
            Type#44435 timerD; // 0x040004DF
            public System.Void .ctor(Type#7514 parent, Type#15659 observer, System.IDisposable cancel); // 0x06000AEB
            public System.IDisposable Run(); // 0x06000AEC
            private System.Void CreateTimer(); // 0x06000AED
            public virtual System.Void OnNext(Type#2913 value); // 0x06000AEE
            public virtual System.Void OnError(System.Exception error); // 0x06000AEF
            public virtual System.Void OnCompleted(); // 0x06000AF0

            // Token: 0x020001BA | TypeDefIndex: 14066
            private sealed class <>c__DisplayClass9_0
            {
                Type#7526 <>4__this; // 0x040004E0
                Type#28953 isShift; // 0x040004E1
                Type#28953 isSpan; // 0x040004E2
                public System.Void .ctor(); // 0x06000AF1
                internal System.Void <CreateTimer>b__0(); // 0x06000AF2
            }
        }

        // Token: 0x020001BB | TypeDefIndex: 14069
        private class BufferTC : Type#19493
        {
            Type#25648 EmptyArray; // 0x040004E3
            Type#7513 parent; // 0x040004E4
            Type#41090 gate; // 0x040004E5
            Type#17528 list; // 0x040004E6
            Type#38140 timerId; // 0x040004E7
            Type#44435 timerD; // 0x040004E8
            public System.Void .ctor(Type#7512 parent, Type#15658 observer, System.IDisposable cancel); // 0x06000AF3
            public System.IDisposable Run(); // 0x06000AF4
            private System.Void CreateTimer(); // 0x06000AF5
            private System.Void OnNextTick(System.Int64 currentTimerId); // 0x06000AF6
            private System.Void OnNextRecursive(System.Int64 currentTimerId, Type#6823 self); // 0x06000AF7
            public virtual System.Void OnNext(Type#2912 value); // 0x06000AF8
            public virtual System.Void OnError(System.Exception error); // 0x06000AF9
            public virtual System.Void OnCompleted(); // 0x06000AFA
            private static System.Void .cctor(); // 0x06000AFB

            // Token: 0x020001BC | TypeDefIndex: 14068
            private sealed class <>c__DisplayClass8_0
            {
                Type#7525 <>4__this; // 0x040004E9
                Type#38143 currentTimerId; // 0x040004EA
                public System.Void .ctor(); // 0x06000AFC
                internal System.Void <CreateTimer>b__0(); // 0x06000AFD
                internal System.Void <CreateTimer>b__1(Type#6823 self); // 0x06000AFE
            }
        }
    }

    // Token: 0x020001BD | TypeDefIndex: 14073
    internal class BufferObservable`2 : Type#19465
    {
        Type#14482 source; // 0x040004EB
        Type#14791 windowBoundaries; // 0x040004EC
        public System.Void .ctor(Type#14481 source, Type#14790 windowBoundaries); // 0x06000AFF
        protected virtual System.IDisposable SubscribeCore(Type#15650 observer, System.IDisposable cancel); // 0x06000B00

        // Token: 0x020001BE | TypeDefIndex: 14072
        private class Buffer : Type#19496
        {
            Type#25649 EmptyArray; // 0x040004ED
            Type#7519 parent; // 0x040004EE
            Type#41085 gate; // 0x040004EF
            Type#17530 list; // 0x040004F0
            public System.Void .ctor(Type#7518 parent, Type#15661 observer, System.IDisposable cancel); // 0x06000B01
            public System.IDisposable Run(); // 0x06000B02
            public virtual System.Void OnNext(Type#2915 value); // 0x06000B03
            public virtual System.Void OnError(System.Exception error); // 0x06000B04
            public virtual System.Void OnCompleted(); // 0x06000B05
            private static System.Void .cctor(); // 0x06000B06

            // Token: 0x020001BF | TypeDefIndex: 14071
            private class Buffer_ : Type#15584
            {
                Type#7507 parent; // 0x040004F1
                public System.Void .ctor(Type#7506 parent); // 0x06000B07
                public virtual System.Void OnNext(Type#4586 value); // 0x06000B08
                public virtual System.Void OnError(System.Exception error); // 0x06000B09
                public virtual System.Void OnCompleted(); // 0x06000B0A
            }
        }
    }

    // Token: 0x020001C0 | TypeDefIndex: 14075
    internal class CastObservable`2 : Type#19429
    {
        Type#14484 source; // 0x040004F2
        public System.Void .ctor(Type#14483 source); // 0x06000B0B
        protected virtual System.IDisposable SubscribeCore(Type#15544 observer, System.IDisposable cancel); // 0x06000B0C

        // Token: 0x020001C1 | TypeDefIndex: 14074
        private class Cast : Type#19497
        {
            public System.Void .ctor(Type#15560 observer, System.IDisposable cancel); // 0x06000B0D
            public virtual System.Void OnNext(Type#2923 value); // 0x06000B0E
            public virtual System.Void OnError(System.Exception error); // 0x06000B0F
            public virtual System.Void OnCompleted(); // 0x06000B10
        }
    }

    // Token: 0x020001C2 | TypeDefIndex: 14077
    internal class CatchObservable`2 : Type#19361
    {
        Type#14487 source; // 0x040004F3
        Type#10201 errorHandler; // 0x040004F4
        public System.Void .ctor(Type#14486 source, Type#10200 errorHandler); // 0x06000B11
        protected virtual System.IDisposable SubscribeCore(Type#15252 observer, System.IDisposable cancel); // 0x06000B12

        // Token: 0x020001C3 | TypeDefIndex: 14076
        private class Catch : Type#19499
        {
            Type#7580 parent; // 0x040004F5
            Type#44828 sourceSubscription; // 0x040004F6
            Type#44828 exceptionSubscription; // 0x040004F7
            public System.Void .ctor(Type#7579 parent, Type#15377 observer, System.IDisposable cancel); // 0x06000B13
            public System.IDisposable Run(); // 0x06000B14
            public virtual System.Void OnNext(Type#2925 value); // 0x06000B15
            public virtual System.Void OnError(System.Exception error); // 0x06000B16
            public virtual System.Void OnCompleted(); // 0x06000B17
        }
    }

    // Token: 0x020001C4 | TypeDefIndex: 14079
    internal class CatchObservable`1 : Type#19360
    {
        Type#12193 sources; // 0x040004F8
        public System.Void .ctor(Type#12192 sources); // 0x06000B18
        protected virtual System.IDisposable SubscribeCore(Type#15251 observer, System.IDisposable cancel); // 0x06000B19

        // Token: 0x020001C5 | TypeDefIndex: 14078
        private class Catch : Type#19498
        {
            Type#7578 parent; // 0x040004F9
            Type#41090 gate; // 0x040004FA
            Type#28949 isDisposed; // 0x040004FB
            Type#12715 e; // 0x040004FC
            Type#44435 subscription; // 0x040004FD
            Type#32785 lastException; // 0x040004FE
            Type#27433 nextSelf; // 0x040004FF
            public System.Void .ctor(Type#7577 parent, Type#15376 observer, System.IDisposable cancel); // 0x06000B1A
            public System.IDisposable Run(); // 0x06000B1B
            private System.Void RecursiveRun(System.Action self); // 0x06000B1C
            public virtual System.Void OnNext(Type#2924 value); // 0x06000B1D
            public virtual System.Void OnError(System.Exception error); // 0x06000B1E
            public virtual System.Void OnCompleted(); // 0x06000B1F
            private System.Void <Run>b__8_0(); // 0x06000B20
        }
    }

    // Token: 0x020001C6 | TypeDefIndex: 14080
    public sealed class CombineLatestFunc`4 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000B21
        public virtual Type#5039 Invoke(Type#2003 arg1, Type#4127 arg2, Type#4791 arg3); // 0x06000B22
        public virtual System.IAsyncResult BeginInvoke(Type#2003 arg1, Type#4127 arg2, Type#4791 arg3, System.AsyncCallback callback, System.Object object); // 0x06000B23
        public virtual Type#5039 EndInvoke(System.IAsyncResult result); // 0x06000B24
    }

    // Token: 0x020001C7 | TypeDefIndex: 14081
    public sealed class CombineLatestFunc`5 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000B25
        public virtual Type#5193 Invoke(Type#2004 arg1, Type#4128 arg2, Type#4792 arg3, Type#5040 arg4); // 0x06000B26
        public virtual System.IAsyncResult BeginInvoke(Type#2004 arg1, Type#4128 arg2, Type#4792 arg3, Type#5040 arg4, System.AsyncCallback callback, System.Object object); // 0x06000B27
        public virtual Type#5193 EndInvoke(System.IAsyncResult result); // 0x06000B28
    }

    // Token: 0x020001C8 | TypeDefIndex: 14082
    public sealed class CombineLatestFunc`6 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000B29
        public virtual Type#5312 Invoke(Type#2005 arg1, Type#4129 arg2, Type#4793 arg3, Type#5041 arg4, Type#5194 arg5); // 0x06000B2A
        public virtual System.IAsyncResult BeginInvoke(Type#2005 arg1, Type#4129 arg2, Type#4793 arg3, Type#5041 arg4, Type#5194 arg5, System.AsyncCallback callback, System.Object object); // 0x06000B2B
        public virtual Type#5312 EndInvoke(System.IAsyncResult result); // 0x06000B2C
    }

    // Token: 0x020001C9 | TypeDefIndex: 14083
    public sealed class CombineLatestFunc`7 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000B2D
        public virtual Type#5408 Invoke(Type#2006 arg1, Type#4130 arg2, Type#4794 arg3, Type#5042 arg4, Type#5195 arg5, Type#5313 arg6); // 0x06000B2E
        public virtual System.IAsyncResult BeginInvoke(Type#2006 arg1, Type#4130 arg2, Type#4794 arg3, Type#5042 arg4, Type#5195 arg5, Type#5313 arg6, System.AsyncCallback callback, System.Object object); // 0x06000B2F
        public virtual Type#5408 EndInvoke(System.IAsyncResult result); // 0x06000B30
    }

    // Token: 0x020001CA | TypeDefIndex: 14084
    public sealed class CombineLatestFunc`8 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000B31
        public virtual Type#5485 Invoke(Type#2007 arg1, Type#4131 arg2, Type#4795 arg3, Type#5043 arg4, Type#5196 arg5, Type#5314 arg6, Type#5409 arg7); // 0x06000B32
        public virtual System.IAsyncResult BeginInvoke(Type#2007 arg1, Type#4131 arg2, Type#4795 arg3, Type#5043 arg4, Type#5196 arg5, Type#5314 arg6, Type#5409 arg7, System.AsyncCallback callback, System.Object object); // 0x06000B33
        public virtual Type#5485 EndInvoke(System.IAsyncResult result); // 0x06000B34
    }

    // Token: 0x020001CB | TypeDefIndex: 14088
    internal class CombineLatestObservable`3 : Type#19440
    {
        Type#14490 left; // 0x04000500
        Type#14794 right; // 0x04000501
        Type#10800 selector; // 0x04000502
        public System.Void .ctor(Type#14489 left, Type#14793 right, Type#10799 selector); // 0x06000B35
        protected virtual System.IDisposable SubscribeCore(Type#15597 observer, System.IDisposable cancel); // 0x06000B36

        // Token: 0x020001CC | TypeDefIndex: 14087
        private class CombineLatest : Type#19601
        {
            Type#7683 parent; // 0x04000503
            Type#41090 gate; // 0x04000504
            Type#2943 leftValue; // 0x04000505
            Type#28949 leftStarted; // 0x04000506
            Type#28949 leftCompleted; // 0x04000507
            Type#4384 rightValue; // 0x04000508
            Type#28949 rightStarted; // 0x04000509
            Type#28949 rightCompleted; // 0x0400050A
            public System.Void .ctor(Type#7682 parent, Type#15603 observer, System.IDisposable cancel); // 0x06000B37
            public System.IDisposable Run(); // 0x06000B38
            public System.Void Publish(); // 0x06000B39
            public virtual System.Void OnNext(Type#4884 value); // 0x06000B3A
            public virtual System.Void OnError(System.Exception error); // 0x06000B3B
            public virtual System.Void OnCompleted(); // 0x06000B3C

            // Token: 0x020001CD | TypeDefIndex: 14085
            private class LeftObserver : Type#15526
            {
                Type#7662 parent; // 0x0400050B
                public System.Void .ctor(Type#7661 parent); // 0x06000B3D
                public virtual System.Void OnNext(Type#3666 value); // 0x06000B3E
                public virtual System.Void OnError(System.Exception error); // 0x06000B3F
                public virtual System.Void OnCompleted(); // 0x06000B40
            }

            // Token: 0x020001CE | TypeDefIndex: 14086
            private class RightObserver : Type#15585
            {
                Type#7664 parent; // 0x0400050C
                public System.Void .ctor(Type#7663 parent); // 0x06000B41
                public virtual System.Void OnNext(Type#4588 value); // 0x06000B42
                public virtual System.Void OnError(System.Exception error); // 0x06000B43
                public virtual System.Void OnCompleted(); // 0x06000B44
            }
        }
    }

    // Token: 0x020001CF | TypeDefIndex: 14091
    internal class CombineLatestObservable`1 : Type#19466
    {
        Type#25772 sources; // 0x0400050D
        public System.Void .ctor(Type#25771 sources); // 0x06000B45
        protected virtual System.IDisposable SubscribeCore(Type#15651 observer, System.IDisposable cancel); // 0x06000B46

        // Token: 0x020001D0 | TypeDefIndex: 14090
        private class CombineLatest : Type#19605
        {
            Type#7681 parent; // 0x0400050E
            Type#41090 gate; // 0x0400050F
            Type#38101 length; // 0x04000510
            Type#25651 values; // 0x04000511
            Type#25945 isStarted; // 0x04000512
            Type#25945 isCompleted; // 0x04000513
            Type#28949 isAllValueStarted; // 0x04000514
            public System.Void .ctor(Type#7680 parent, Type#15662 observer, System.IDisposable cancel); // 0x06000B47
            public System.IDisposable Run(); // 0x06000B48
            private System.Void Publish(System.Int32 index); // 0x06000B49
            public virtual System.Void OnNext(Type#13632 value); // 0x06000B4A
            public virtual System.Void OnError(System.Exception error); // 0x06000B4B
            public virtual System.Void OnCompleted(); // 0x06000B4C

            // Token: 0x020001D1 | TypeDefIndex: 14089
            private class CombineLatestObserver : Type#15525
            {
                Type#7660 parent; // 0x04000515
                Type#38110 index; // 0x04000516
                public System.Void .ctor(Type#7659 parent, System.Int32 index); // 0x06000B4D
                public virtual System.Void OnNext(Type#3665 value); // 0x06000B4E
                public virtual System.Void OnError(System.Exception ex); // 0x06000B4F
                public virtual System.Void OnCompleted(); // 0x06000B50
            }
        }
    }

    // Token: 0x020001D2 | TypeDefIndex: 14093
    internal class CombineLatestObservable`4 : Type#19445
    {
        Type#14492 source1; // 0x04000517
        Type#14796 source2; // 0x04000518
        Type#14893 source3; // 0x04000519
        Type#7667 resultSelector; // 0x0400051A
        public System.Void .ctor(Type#14491 source1, Type#14795 source2, Type#14892 source3, Type#7666 resultSelector); // 0x06000B51
        protected virtual System.IDisposable SubscribeCore(Type#15611 observer, System.IDisposable cancel); // 0x06000B52

        // Token: 0x020001D3 | TypeDefIndex: 14092
        private class CombineLatest : Type#18986
        {
            Type#7685 parent; // 0x0400051B
            Type#41090 gate; // 0x0400051C
            Type#7694 c1; // 0x0400051D
            Type#7699 c2; // 0x0400051E
            Type#7704 c3; // 0x0400051F
            public System.Void .ctor(System.Int32 length, Type#7684 parent, Type#15614 observer, System.IDisposable cancel); // 0x06000B53
            public System.IDisposable Run(); // 0x06000B54
            public virtual Type#5098 GetResult(); // 0x06000B55
            public virtual System.Void OnNext(Type#5098 value); // 0x06000B56
            public virtual System.Void OnError(System.Exception error); // 0x06000B57
            public virtual System.Void OnCompleted(); // 0x06000B58
        }
    }

    // Token: 0x020001D4 | TypeDefIndex: 14095
    internal class CombineLatestObservable`5 : Type#19448
    {
        Type#14494 source1; // 0x04000520
        Type#14798 source2; // 0x04000521
        Type#14895 source3; // 0x04000522
        Type#14944 source4; // 0x04000523
        Type#7670 resultSelector; // 0x04000524
        public System.Void .ctor(Type#14493 source1, Type#14797 source2, Type#14894 source3, Type#14943 source4, Type#7669 resultSelector); // 0x06000B59
        protected virtual System.IDisposable SubscribeCore(Type#15617 observer, System.IDisposable cancel); // 0x06000B5A

        // Token: 0x020001D5 | TypeDefIndex: 14094
        private class CombineLatest : Type#18987
        {
            Type#7687 parent; // 0x04000525
            Type#41090 gate; // 0x04000526
            Type#7695 c1; // 0x04000527
            Type#7700 c2; // 0x04000528
            Type#7705 c3; // 0x04000529
            Type#7709 c4; // 0x0400052A
            public System.Void .ctor(System.Int32 length, Type#7686 parent, Type#15620 observer, System.IDisposable cancel); // 0x06000B5B
            public System.IDisposable Run(); // 0x06000B5C
            public virtual Type#5235 GetResult(); // 0x06000B5D
            public virtual System.Void OnNext(Type#5235 value); // 0x06000B5E
            public virtual System.Void OnError(System.Exception error); // 0x06000B5F
            public virtual System.Void OnCompleted(); // 0x06000B60
        }
    }

    // Token: 0x020001D6 | TypeDefIndex: 14097
    internal class CombineLatestObservable`6 : Type#19451
    {
        Type#14496 source1; // 0x0400052B
        Type#14800 source2; // 0x0400052C
        Type#14897 source3; // 0x0400052D
        Type#14946 source4; // 0x0400052E
        Type#14983 source5; // 0x0400052F
        Type#7673 resultSelector; // 0x04000530
        public System.Void .ctor(Type#14495 source1, Type#14799 source2, Type#14896 source3, Type#14945 source4, Type#14982 source5, Type#7672 resultSelector); // 0x06000B61
        protected virtual System.IDisposable SubscribeCore(Type#15623 observer, System.IDisposable cancel); // 0x06000B62

        // Token: 0x020001D7 | TypeDefIndex: 14096
        private class CombineLatest : Type#18988
        {
            Type#7689 parent; // 0x04000531
            Type#41090 gate; // 0x04000532
            Type#7696 c1; // 0x04000533
            Type#7701 c2; // 0x04000534
            Type#7706 c3; // 0x04000535
            Type#7710 c4; // 0x04000536
            Type#7713 c5; // 0x04000537
            public System.Void .ctor(System.Int32 length, Type#7688 parent, Type#15626 observer, System.IDisposable cancel); // 0x06000B63
            public System.IDisposable Run(); // 0x06000B64
            public virtual Type#5344 GetResult(); // 0x06000B65
            public virtual System.Void OnNext(Type#5344 value); // 0x06000B66
            public virtual System.Void OnError(System.Exception error); // 0x06000B67
            public virtual System.Void OnCompleted(); // 0x06000B68
        }
    }

    // Token: 0x020001D8 | TypeDefIndex: 14099
    internal class CombineLatestObservable`7 : Type#19454
    {
        Type#14498 source1; // 0x04000538
        Type#14802 source2; // 0x04000539
        Type#14899 source3; // 0x0400053A
        Type#14948 source4; // 0x0400053B
        Type#14985 source5; // 0x0400053C
        Type#15013 source6; // 0x0400053D
        Type#7676 resultSelector; // 0x0400053E
        public System.Void .ctor(Type#14497 source1, Type#14801 source2, Type#14898 source3, Type#14947 source4, Type#14984 source5, Type#15012 source6, Type#7675 resultSelector); // 0x06000B69
        protected virtual System.IDisposable SubscribeCore(Type#15629 observer, System.IDisposable cancel); // 0x06000B6A

        // Token: 0x020001D9 | TypeDefIndex: 14098
        private class CombineLatest : Type#18989
        {
            Type#7691 parent; // 0x0400053F
            Type#41090 gate; // 0x04000540
            Type#7697 c1; // 0x04000541
            Type#7702 c2; // 0x04000542
            Type#7707 c3; // 0x04000543
            Type#7711 c4; // 0x04000544
            Type#7714 c5; // 0x04000545
            Type#7716 c6; // 0x04000546
            public System.Void .ctor(System.Int32 length, Type#7690 parent, Type#15632 observer, System.IDisposable cancel); // 0x06000B6B
            public System.IDisposable Run(); // 0x06000B6C
            public virtual Type#5433 GetResult(); // 0x06000B6D
            public virtual System.Void OnNext(Type#5433 value); // 0x06000B6E
            public virtual System.Void OnError(System.Exception error); // 0x06000B6F
            public virtual System.Void OnCompleted(); // 0x06000B70
        }
    }

    // Token: 0x020001DA | TypeDefIndex: 14101
    internal class CombineLatestObservable`8 : Type#19457
    {
        Type#14500 source1; // 0x04000547
        Type#14804 source2; // 0x04000548
        Type#14901 source3; // 0x04000549
        Type#14950 source4; // 0x0400054A
        Type#14987 source5; // 0x0400054B
        Type#15015 source6; // 0x0400054C
        Type#15034 source7; // 0x0400054D
        Type#7679 resultSelector; // 0x0400054E
        public System.Void .ctor(Type#14499 source1, Type#14803 source2, Type#14900 source3, Type#14949 source4, Type#14986 source5, Type#15014 source6, Type#15033 source7, Type#7678 resultSelector); // 0x06000B71
        protected virtual System.IDisposable SubscribeCore(Type#15635 observer, System.IDisposable cancel); // 0x06000B72

        // Token: 0x020001DB | TypeDefIndex: 14100
        private class CombineLatest : Type#18990
        {
            Type#7693 parent; // 0x0400054F
            Type#41090 gate; // 0x04000550
            Type#7698 c1; // 0x04000551
            Type#7703 c2; // 0x04000552
            Type#7708 c3; // 0x04000553
            Type#7712 c4; // 0x04000554
            Type#7715 c5; // 0x04000555
            Type#7717 c6; // 0x04000556
            Type#7718 c7; // 0x04000557
            public System.Void .ctor(System.Int32 length, Type#7692 parent, Type#15638 observer, System.IDisposable cancel); // 0x06000B73
            public System.IDisposable Run(); // 0x06000B74
            public virtual Type#5503 GetResult(); // 0x06000B75
            public virtual System.Void OnNext(Type#5503 value); // 0x06000B76
            public virtual System.Void OnError(System.Exception error); // 0x06000B77
            public virtual System.Void OnCompleted(); // 0x06000B78
        }
    }

    // Token: 0x020001DC | TypeDefIndex: 14102
    internal interface ICombineLatestObservable
    {
        System.Void Publish(System.Int32 index); // 0x06000B79
        System.Void Fail(System.Exception error); // 0x06000B7A
        System.Void Done(System.Int32 index); // 0x06000B7B
    }

    // Token: 0x020001DD | TypeDefIndex: 14103
    internal abstract class NthCombineLatestObserverBase`1 : Type#19480, UniRx.Operators.ICombineLatestObservable
    {
        Type#38110 length; // 0x04000558
        Type#28949 isAllValueStarted; // 0x04000559
        Type#25947 isStarted; // 0x0400055A
        Type#25947 isCompleted; // 0x0400055B
        public System.Void .ctor(System.Int32 length, Type#15297 observer, System.IDisposable cancel); // 0x06000B7C
        public abstract Type#2450 GetResult(); // 0x06000B7D
        public virtual System.Void Publish(System.Int32 index); // 0x06000B7E
        public virtual System.Void Done(System.Int32 index); // 0x06000B7F
        public virtual System.Void Fail(System.Exception error); // 0x06000B80
    }

    // Token: 0x020001DE | TypeDefIndex: 14104
    internal class CombineLatestObserver`1 : Type#15253
    {
        Type#41090 gate; // 0x0400055C
        Type#35401 parent; // 0x0400055D
        Type#38110 index; // 0x0400055E
        Type#2016 value; // 0x0400055F
        Type#2015 Value { get; } // 0x1700011A
        public Type#2015 get_Value(); // 0x06000B81
        public System.Void .ctor(System.Object gate, UniRx.Operators.ICombineLatestObservable parent, System.Int32 index); // 0x06000B82
        public virtual System.Void OnNext(Type#2015 value); // 0x06000B83
        public virtual System.Void OnError(System.Exception error); // 0x06000B84
        public virtual System.Void OnCompleted(); // 0x06000B85
    }

    // Token: 0x020001DF | TypeDefIndex: 14107
    internal class ConcatObservable`1 : Type#19362
    {
        Type#12195 sources; // 0x04000560
        public System.Void .ctor(Type#12194 sources); // 0x06000B86
        public Type#14501 Combine(Type#12194 combineSources); // 0x06000B87
        private static Type#12194 CombineSources(Type#12194 first, Type#12194 second); // 0x06000B88
        protected virtual System.IDisposable SubscribeCore(Type#15254 observer, System.IDisposable cancel); // 0x06000B89

        // Token: 0x020001E0 | TypeDefIndex: 14105
        private class Concat : Type#19500
        {
            Type#7765 parent; // 0x04000561
            Type#41090 gate; // 0x04000562
            Type#28949 isDisposed; // 0x04000563
            Type#12718 e; // 0x04000564
            Type#44435 subscription; // 0x04000565
            Type#27433 nextSelf; // 0x04000566
            public System.Void .ctor(Type#7764 parent, Type#15378 observer, System.IDisposable cancel); // 0x06000B8A
            public System.IDisposable Run(); // 0x06000B8B
            private System.Void RecursiveRun(System.Action self); // 0x06000B8C
            public virtual System.Void OnNext(Type#2952 value); // 0x06000B8D
            public virtual System.Void OnError(System.Exception error); // 0x06000B8E
            public virtual System.Void OnCompleted(); // 0x06000B8F
            private System.Void <Run>b__7_0(); // 0x06000B90
        }

        // Token: 0x020001E1 | TypeDefIndex: 14106
        private sealed class <CombineSources>d__3 : Type#12202, System.Collections.IEnumerable, Type#12716, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000567
            Type#14709 <>2__current; // 0x04000568
            Type#38101 <>l__initialThreadId; // 0x04000569
            Type#12203 first; // 0x0400056A
            Type#12204 <>3__first; // 0x0400056B
            Type#12203 second; // 0x0400056C
            Type#12204 <>3__second; // 0x0400056D
            Type#12717 <>7__wrap1; // 0x0400056E
            Type#14708 System.Collections.Generic.IEnumerator<System.IObservable<T>>.Current { get; } // 0x1700011B
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700011C
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000B91
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000B92
            private virtual System.Boolean MoveNext(); // 0x06000B93
            private System.Void <>m__Finally1(); // 0x06000B94
            private System.Void <>m__Finally2(); // 0x06000B95
            private virtual Type#14708 System.Collections.Generic.IEnumerator<System.IObservable<T>>.get_Current(); // 0x06000B96
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000B97
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000B98
            private virtual Type#12716 System.Collections.Generic.IEnumerable<System.IObservable<T>>.GetEnumerator(); // 0x06000B99
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000B9A
        }
    }

    // Token: 0x020001E2 | TypeDefIndex: 14109
    internal class ContinueWithObservable`2 : Type#19430
    {
        Type#14503 source; // 0x0400056F
        Type#10076 selector; // 0x04000570
        public System.Void .ctor(Type#14502 source, Type#10075 selector); // 0x06000B9B
        protected virtual System.IDisposable SubscribeCore(Type#15545 observer, System.IDisposable cancel); // 0x06000B9C

        // Token: 0x020001E3 | TypeDefIndex: 14108
        private class ContinueWith : Type#19501
        {
            Type#7867 parent; // 0x04000571
            Type#44437 serialDisposable; // 0x04000572
            Type#28949 seenValue; // 0x04000573
            Type#2971 lastValue; // 0x04000574
            public System.Void .ctor(Type#7866 parent, Type#15561 observer, System.IDisposable cancel); // 0x06000B9D
            public System.IDisposable Run(); // 0x06000B9E
            public virtual System.Void OnNext(Type#2970 value); // 0x06000B9F
            public virtual System.Void OnError(System.Exception error); // 0x06000BA0
            public virtual System.Void OnCompleted(); // 0x06000BA1
        }
    }

    // Token: 0x020001E4 | TypeDefIndex: 14111
    internal class CreateObservable`1 : Type#19363
    {
        Type#10250 subscribe; // 0x04000575
        public System.Void .ctor(Type#10249 subscribe); // 0x06000BA2
        public System.Void .ctor(Type#10249 subscribe, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000BA3
        protected virtual System.IDisposable SubscribeCore(Type#15255 observer, System.IDisposable cancel); // 0x06000BA4

        // Token: 0x020001E5 | TypeDefIndex: 14110
        private class Create : Type#19502
        {
            public System.Void .ctor(Type#15380 observer, System.IDisposable cancel); // 0x06000BA5
            public virtual System.Void OnNext(Type#2979 value); // 0x06000BA6
            public virtual System.Void OnError(System.Exception error); // 0x06000BA7
            public virtual System.Void OnCompleted(); // 0x06000BA8
        }
    }

    // Token: 0x020001E6 | TypeDefIndex: 14113
    internal class CreateObservable`2 : Type#19364
    {
        Type#4144 state; // 0x04000576
        Type#10850 subscribe; // 0x04000577
        public System.Void .ctor(Type#4143 state, Type#10849 subscribe); // 0x06000BA9
        public System.Void .ctor(Type#4143 state, Type#10849 subscribe, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000BAA
        protected virtual System.IDisposable SubscribeCore(Type#15256 observer, System.IDisposable cancel); // 0x06000BAB

        // Token: 0x020001E7 | TypeDefIndex: 14112
        private class Create : Type#19503
        {
            public System.Void .ctor(Type#15381 observer, System.IDisposable cancel); // 0x06000BAC
            public virtual System.Void OnNext(Type#2980 value); // 0x06000BAD
            public virtual System.Void OnError(System.Exception error); // 0x06000BAE
            public virtual System.Void OnCompleted(); // 0x06000BAF
        }
    }

    // Token: 0x020001E8 | TypeDefIndex: 14115
    internal class CreateSafeObservable`1 : Type#19365
    {
        Type#10252 subscribe; // 0x04000578
        public System.Void .ctor(Type#10251 subscribe); // 0x06000BB0
        public System.Void .ctor(Type#10251 subscribe, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000BB1
        protected virtual System.IDisposable SubscribeCore(Type#15257 observer, System.IDisposable cancel); // 0x06000BB2

        // Token: 0x020001E9 | TypeDefIndex: 14114
        private class CreateSafe : Type#19504
        {
            public System.Void .ctor(Type#15382 observer, System.IDisposable cancel); // 0x06000BB3
            public virtual System.Void OnNext(Type#2981 value); // 0x06000BB4
            public virtual System.Void OnError(System.Exception error); // 0x06000BB5
            public virtual System.Void OnCompleted(); // 0x06000BB6
        }
    }

    // Token: 0x020001EA | TypeDefIndex: 14117
    internal class DefaultIfEmptyObservable`1 : Type#19366
    {
        Type#14508 source; // 0x04000579
        Type#2052 defaultValue; // 0x0400057A
        public System.Void .ctor(Type#14507 source, Type#2051 defaultValue); // 0x06000BB7
        protected virtual System.IDisposable SubscribeCore(Type#15258 observer, System.IDisposable cancel); // 0x06000BB8

        // Token: 0x020001EB | TypeDefIndex: 14116
        private class DefaultIfEmpty : Type#19505
        {
            Type#7955 parent; // 0x0400057B
            Type#28949 hasValue; // 0x0400057C
            public System.Void .ctor(Type#7954 parent, Type#15383 observer, System.IDisposable cancel); // 0x06000BB9
            public virtual System.Void OnNext(Type#2983 value); // 0x06000BBA
            public virtual System.Void OnError(System.Exception error); // 0x06000BBB
            public virtual System.Void OnCompleted(); // 0x06000BBC
        }
    }

    // Token: 0x020001EC | TypeDefIndex: 14119
    internal class DeferObservable`1 : Type#19367
    {
        Type#9828 observableFactory; // 0x0400057D
        public System.Void .ctor(Type#9827 observableFactory); // 0x06000BBD
        protected virtual System.IDisposable SubscribeCore(Type#15259 observer, System.IDisposable cancel); // 0x06000BBE

        // Token: 0x020001ED | TypeDefIndex: 14118
        private class Defer : Type#19506
        {
            public System.Void .ctor(Type#15384 observer, System.IDisposable cancel); // 0x06000BBF
            public virtual System.Void OnNext(Type#2984 value); // 0x06000BC0
            public virtual System.Void OnError(System.Exception error); // 0x06000BC1
            public virtual System.Void OnCompleted(); // 0x06000BC2
        }
    }

    // Token: 0x020001EE | TypeDefIndex: 14121
    internal class DelayObservable`1 : Type#19370
    {
        Type#14515 source; // 0x0400057E
        Type#46859 dueTime; // 0x0400057F
        Type#37014 scheduler; // 0x04000580
        public System.Void .ctor(Type#14514 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000BC3
        protected virtual System.IDisposable SubscribeCore(Type#15262 observer, System.IDisposable cancel); // 0x06000BC4

        // Token: 0x020001EF | TypeDefIndex: 14120
        private class Delay : Type#19508
        {
            Type#7970 parent; // 0x04000581
            Type#41090 gate; // 0x04000582
            Type#28949 hasFailed; // 0x04000583
            Type#28949 running; // 0x04000584
            Type#28949 active; // 0x04000585
            Type#32785 exception; // 0x04000586
            Type#21516 queue; // 0x04000587
            Type#28949 onCompleted; // 0x04000588
            Type#31391 completeAt; // 0x04000589
            Type#35652 sourceSubscription; // 0x0400058A
            Type#46854 delay; // 0x0400058B
            Type#28949 ready; // 0x0400058C
            Type#44435 cancelable; // 0x0400058D
            public System.Void .ctor(Type#7969 parent, Type#15387 observer, System.IDisposable cancel); // 0x06000BC5
            public System.IDisposable Run(); // 0x06000BC6
            public virtual System.Void OnNext(Type#2990 value); // 0x06000BC7
            public virtual System.Void OnError(System.Exception error); // 0x06000BC8
            public virtual System.Void OnCompleted(); // 0x06000BC9
            private System.Void DrainQueue(Type#6823 recurse); // 0x06000BCA
        }
    }

    // Token: 0x020001F0 | TypeDefIndex: 14125
    internal class DelaySubscriptionObservable`1 : Type#19371
    {
        Type#14517 source; // 0x0400058E
        Type#37014 scheduler; // 0x0400058F
        Type#19223 dueTimeT; // 0x04000590
        Type#19072 dueTimeD; // 0x04000591
        public System.Void .ctor(Type#14516 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000BCB
        public System.Void .ctor(Type#14516 source, System.DateTimeOffset dueTime, UniRx.IScheduler scheduler); // 0x06000BCC
        protected virtual System.IDisposable SubscribeCore(Type#15263 observer, System.IDisposable cancel); // 0x06000BCD

        // Token: 0x020001F1 | TypeDefIndex: 14122
        private sealed class <>c__DisplayClass6_0
        {
            Type#7971 <>4__this; // 0x04000592
            Type#15388 observer; // 0x04000593
            public System.Void .ctor(); // 0x06000BCE
        }

        // Token: 0x020001F2 | TypeDefIndex: 14123
        private sealed class <>c__DisplayClass6_1
        {
            Type#40506 d; // 0x04000594
            Type#5809 CS$<>8__locals1; // 0x04000595
            public System.Void .ctor(); // 0x06000BCF
            internal System.Void <SubscribeCore>b__0(); // 0x06000BD0
        }

        // Token: 0x020001F3 | TypeDefIndex: 14124
        private sealed class <>c__DisplayClass6_2
        {
            Type#40506 d; // 0x04000596
            Type#5810 CS$<>8__locals2; // 0x04000597
            public System.Void .ctor(); // 0x06000BD1
            internal System.Void <SubscribeCore>b__1(); // 0x06000BD2
        }
    }

    // Token: 0x020001F4 | TypeDefIndex: 14127
    internal class DematerializeObservable`1 : Type#19372
    {
        Type#15110 source; // 0x04000598
        public System.Void .ctor(Type#15109 source); // 0x06000BD3
        protected virtual System.IDisposable SubscribeCore(Type#15264 observer, System.IDisposable cancel); // 0x06000BD4

        // Token: 0x020001F5 | TypeDefIndex: 14126
        private class Dematerialize : Type#19611
        {
            Type#7976 parent; // 0x04000599
            public System.Void .ctor(Type#7975 parent, Type#15389 observer, System.IDisposable cancel); // 0x06000BD5
            public System.IDisposable Run(); // 0x06000BD6
            public virtual System.Void OnNext(Type#18975 value); // 0x06000BD7
            public virtual System.Void OnError(System.Exception error); // 0x06000BD8
            public virtual System.Void OnCompleted(); // 0x06000BD9
        }
    }

    // Token: 0x020001F6 | TypeDefIndex: 14129
    internal class DistinctObservable`1 : Type#19373
    {
        Type#14520 source; // 0x0400059A
        Type#12908 comparer; // 0x0400059B
        public System.Void .ctor(Type#14519 source, Type#12907 comparer); // 0x06000BDA
        protected virtual System.IDisposable SubscribeCore(Type#15266 observer, System.IDisposable cancel); // 0x06000BDB

        // Token: 0x020001F7 | TypeDefIndex: 14128
        private class Distinct : Type#19509
        {
            Type#11052 hashSet; // 0x0400059C
            public System.Void .ctor(Type#8682 parent, Type#15390 observer, System.IDisposable cancel); // 0x06000BDC
            public virtual System.Void OnNext(Type#3007 value); // 0x06000BDD
            public virtual System.Void OnError(System.Exception error); // 0x06000BDE
            public virtual System.Void OnCompleted(); // 0x06000BDF
        }
    }

    // Token: 0x020001F8 | TypeDefIndex: 14131
    internal class DistinctObservable`2 : Type#19374
    {
        Type#14522 source; // 0x0400059D
        Type#12960 comparer; // 0x0400059E
        Type#10078 keySelector; // 0x0400059F
        public System.Void .ctor(Type#14521 source, Type#10077 keySelector, Type#12959 comparer); // 0x06000BE0
        protected virtual System.IDisposable SubscribeCore(Type#15267 observer, System.IDisposable cancel); // 0x06000BE1

        // Token: 0x020001F9 | TypeDefIndex: 14130
        private class Distinct : Type#19510
        {
            Type#8684 parent; // 0x040005A0
            Type#11056 hashSet; // 0x040005A1
            public System.Void .ctor(Type#8683 parent, Type#15391 observer, System.IDisposable cancel); // 0x06000BE2
            public virtual System.Void OnNext(Type#3008 value); // 0x06000BE3
            public virtual System.Void OnError(System.Exception error); // 0x06000BE4
            public virtual System.Void OnCompleted(); // 0x06000BE5
        }
    }

    // Token: 0x020001FA | TypeDefIndex: 14133
    internal class DistinctUntilChangedObservable`1 : Type#19375
    {
        Type#14524 source; // 0x040005A2
        Type#12910 comparer; // 0x040005A3
        public System.Void .ctor(Type#14523 source, Type#12909 comparer); // 0x06000BE6
        protected virtual System.IDisposable SubscribeCore(Type#15268 observer, System.IDisposable cancel); // 0x06000BE7

        // Token: 0x020001FB | TypeDefIndex: 14132
        private class DistinctUntilChanged : Type#19511
        {
            Type#8686 parent; // 0x040005A4
            Type#28949 isFirst; // 0x040005A5
            Type#3010 prevKey; // 0x040005A6
            public System.Void .ctor(Type#8685 parent, Type#15392 observer, System.IDisposable cancel); // 0x06000BE8
            public virtual System.Void OnNext(Type#3009 value); // 0x06000BE9
            public virtual System.Void OnError(System.Exception error); // 0x06000BEA
            public virtual System.Void OnCompleted(); // 0x06000BEB
        }
    }

    // Token: 0x020001FC | TypeDefIndex: 14135
    internal class DistinctUntilChangedObservable`2 : Type#19376
    {
        Type#14526 source; // 0x040005A7
        Type#12962 comparer; // 0x040005A8
        Type#10080 keySelector; // 0x040005A9
        public System.Void .ctor(Type#14525 source, Type#10079 keySelector, Type#12961 comparer); // 0x06000BEC
        protected virtual System.IDisposable SubscribeCore(Type#15269 observer, System.IDisposable cancel); // 0x06000BED

        // Token: 0x020001FD | TypeDefIndex: 14134
        private class DistinctUntilChanged : Type#19512
        {
            Type#8688 parent; // 0x040005AA
            Type#28949 isFirst; // 0x040005AB
            Type#4407 prevKey; // 0x040005AC
            public System.Void .ctor(Type#8687 parent, Type#15393 observer, System.IDisposable cancel); // 0x06000BEE
            public virtual System.Void OnNext(Type#3011 value); // 0x06000BEF
            public virtual System.Void OnError(System.Exception error); // 0x06000BF0
            public virtual System.Void OnCompleted(); // 0x06000BF1
        }
    }

    // Token: 0x020001FE | TypeDefIndex: 14137
    internal class DoObservable`1 : Type#19377
    {
        Type#14528 source; // 0x040005AD
        Type#5940 onNext; // 0x040005AE
        Type#6345 onError; // 0x040005AF
        Type#27440 onCompleted; // 0x040005B0
        public System.Void .ctor(Type#14527 source, Type#5939 onNext, Type#6341 onError, System.Action onCompleted); // 0x06000BF2
        protected virtual System.IDisposable SubscribeCore(Type#15270 observer, System.IDisposable cancel); // 0x06000BF3

        // Token: 0x020001FF | TypeDefIndex: 14136
        private class Do : Type#19513
        {
            Type#8690 parent; // 0x040005B1
            public System.Void .ctor(Type#8689 parent, Type#15394 observer, System.IDisposable cancel); // 0x06000BF4
            public System.IDisposable Run(); // 0x06000BF5
            public virtual System.Void OnNext(Type#3012 value); // 0x06000BF6
            public virtual System.Void OnError(System.Exception error); // 0x06000BF7
            public virtual System.Void OnCompleted(); // 0x06000BF8
        }
    }

    // Token: 0x02000200 | TypeDefIndex: 14139
    internal class DoObserverObservable`1 : Type#19378
    {
        Type#14530 source; // 0x040005B2
        Type#15272 observer; // 0x040005B3
        public System.Void .ctor(Type#14529 source, Type#15271 observer); // 0x06000BF9
        protected virtual System.IDisposable SubscribeCore(Type#15271 observer, System.IDisposable cancel); // 0x06000BFA

        // Token: 0x02000201 | TypeDefIndex: 14138
        private class Do : Type#19514
        {
            Type#8692 parent; // 0x040005B4
            public System.Void .ctor(Type#8691 parent, Type#15395 observer, System.IDisposable cancel); // 0x06000BFB
            public System.IDisposable Run(); // 0x06000BFC
            public virtual System.Void OnNext(Type#3013 value); // 0x06000BFD
            public virtual System.Void OnError(System.Exception error); // 0x06000BFE
            public virtual System.Void OnCompleted(); // 0x06000BFF
        }
    }

    // Token: 0x02000202 | TypeDefIndex: 14141
    internal class DoOnErrorObservable`1 : Type#19381
    {
        Type#14536 source; // 0x040005B5
        Type#6345 onError; // 0x040005B6
        public System.Void .ctor(Type#14535 source, Type#6341 onError); // 0x06000C00
        protected virtual System.IDisposable SubscribeCore(Type#15275 observer, System.IDisposable cancel); // 0x06000C01

        // Token: 0x02000203 | TypeDefIndex: 14140
        private class DoOnError : Type#19517
        {
            Type#8698 parent; // 0x040005B7
            public System.Void .ctor(Type#8697 parent, Type#15398 observer, System.IDisposable cancel); // 0x06000C02
            public System.IDisposable Run(); // 0x06000C03
            public virtual System.Void OnNext(Type#3016 value); // 0x06000C04
            public virtual System.Void OnError(System.Exception error); // 0x06000C05
            public virtual System.Void OnCompleted(); // 0x06000C06
        }
    }

    // Token: 0x02000204 | TypeDefIndex: 14143
    internal class DoOnCompletedObservable`1 : Type#19380
    {
        Type#14534 source; // 0x040005B8
        Type#27440 onCompleted; // 0x040005B9
        public System.Void .ctor(Type#14533 source, System.Action onCompleted); // 0x06000C07
        protected virtual System.IDisposable SubscribeCore(Type#15274 observer, System.IDisposable cancel); // 0x06000C08

        // Token: 0x02000205 | TypeDefIndex: 14142
        private class DoOnCompleted : Type#19516
        {
            Type#8696 parent; // 0x040005BA
            public System.Void .ctor(Type#8695 parent, Type#15397 observer, System.IDisposable cancel); // 0x06000C09
            public System.IDisposable Run(); // 0x06000C0A
            public virtual System.Void OnNext(Type#3015 value); // 0x06000C0B
            public virtual System.Void OnError(System.Exception error); // 0x06000C0C
            public virtual System.Void OnCompleted(); // 0x06000C0D
        }
    }

    // Token: 0x02000206 | TypeDefIndex: 14145
    internal class DoOnTerminateObservable`1 : Type#19383
    {
        Type#14540 source; // 0x040005BB
        Type#27440 onTerminate; // 0x040005BC
        public System.Void .ctor(Type#14539 source, System.Action onTerminate); // 0x06000C0E
        protected virtual System.IDisposable SubscribeCore(Type#15277 observer, System.IDisposable cancel); // 0x06000C0F

        // Token: 0x02000207 | TypeDefIndex: 14144
        private class DoOnTerminate : Type#19519
        {
            Type#8702 parent; // 0x040005BD
            public System.Void .ctor(Type#8701 parent, Type#15400 observer, System.IDisposable cancel); // 0x06000C10
            public System.IDisposable Run(); // 0x06000C11
            public virtual System.Void OnNext(Type#3018 value); // 0x06000C12
            public virtual System.Void OnError(System.Exception error); // 0x06000C13
            public virtual System.Void OnCompleted(); // 0x06000C14
        }
    }

    // Token: 0x02000208 | TypeDefIndex: 14147
    internal class DoOnSubscribeObservable`1 : Type#19382
    {
        Type#14538 source; // 0x040005BE
        Type#27440 onSubscribe; // 0x040005BF
        public System.Void .ctor(Type#14537 source, System.Action onSubscribe); // 0x06000C15
        protected virtual System.IDisposable SubscribeCore(Type#15276 observer, System.IDisposable cancel); // 0x06000C16

        // Token: 0x02000209 | TypeDefIndex: 14146
        private class DoOnSubscribe : Type#19518
        {
            Type#8700 parent; // 0x040005C0
            public System.Void .ctor(Type#8699 parent, Type#15399 observer, System.IDisposable cancel); // 0x06000C17
            public System.IDisposable Run(); // 0x06000C18
            public virtual System.Void OnNext(Type#3017 value); // 0x06000C19
            public virtual System.Void OnError(System.Exception error); // 0x06000C1A
            public virtual System.Void OnCompleted(); // 0x06000C1B
        }
    }

    // Token: 0x0200020A | TypeDefIndex: 14149
    internal class DoOnCancelObservable`1 : Type#19379
    {
        Type#14532 source; // 0x040005C1
        Type#27440 onCancel; // 0x040005C2
        public System.Void .ctor(Type#14531 source, System.Action onCancel); // 0x06000C1C
        protected virtual System.IDisposable SubscribeCore(Type#15273 observer, System.IDisposable cancel); // 0x06000C1D

        // Token: 0x0200020B | TypeDefIndex: 14148
        private class DoOnCancel : Type#19515
        {
            Type#8694 parent; // 0x040005C3
            Type#28949 isCompletedCall; // 0x040005C4
            public System.Void .ctor(Type#8693 parent, Type#15396 observer, System.IDisposable cancel); // 0x06000C1E
            public System.IDisposable Run(); // 0x06000C1F
            public virtual System.Void OnNext(Type#3014 value); // 0x06000C20
            public virtual System.Void OnError(System.Exception error); // 0x06000C21
            public virtual System.Void OnCompleted(); // 0x06000C22
            private System.Void <Run>b__3_0(); // 0x06000C23
        }
    }

    // Token: 0x0200020C | TypeDefIndex: 14151
    internal class EmptyObservable`1 : Type#19384
    {
        Type#37014 scheduler; // 0x040005C5
        public System.Void .ctor(UniRx.IScheduler scheduler); // 0x06000C24
        protected virtual System.IDisposable SubscribeCore(Type#15278 observer, System.IDisposable cancel); // 0x06000C25

        // Token: 0x0200020D | TypeDefIndex: 14150
        private class Empty : Type#19520
        {
            public System.Void .ctor(Type#15401 observer, System.IDisposable cancel); // 0x06000C26
            public virtual System.Void OnNext(Type#3048 value); // 0x06000C27
            public virtual System.Void OnError(System.Exception error); // 0x06000C28
            public virtual System.Void OnCompleted(); // 0x06000C29
        }
    }

    // Token: 0x0200020E | TypeDefIndex: 14152
    internal class ImmutableEmptyObservable`1 : Type#14567, Type#15755
    {
        Type#16702 Instance; // 0x040005C6
        private System.Void .ctor(); // 0x06000C2A
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000C2B
        public virtual System.IDisposable Subscribe(Type#15290 observer); // 0x06000C2C
        private static System.Void .cctor(); // 0x06000C2D
    }

    // Token: 0x0200020F | TypeDefIndex: 14154
    internal class FinallyObservable`1 : Type#19385
    {
        Type#14543 source; // 0x040005C7
        Type#27440 finallyAction; // 0x040005C8
        public System.Void .ctor(Type#14542 source, System.Action finallyAction); // 0x06000C2E
        protected virtual System.IDisposable SubscribeCore(Type#15280 observer, System.IDisposable cancel); // 0x06000C2F

        // Token: 0x02000210 | TypeDefIndex: 14153
        private class Finally : Type#19521
        {
            Type#9693 parent; // 0x040005C9
            public System.Void .ctor(Type#9692 parent, Type#15402 observer, System.IDisposable cancel); // 0x06000C30
            public System.IDisposable Run(); // 0x06000C31
            public virtual System.Void OnNext(Type#3110 value); // 0x06000C32
            public virtual System.Void OnError(System.Exception error); // 0x06000C33
            public virtual System.Void OnCompleted(); // 0x06000C34
            private System.Void <Run>b__2_0(); // 0x06000C35
        }
    }

    // Token: 0x02000211 | TypeDefIndex: 14157
    internal class FirstObservable`1 : Type#19386
    {
        Type#14545 source; // 0x040005CA
        Type#28957 useDefault; // 0x040005CB
        Type#10084 predicate; // 0x040005CC
        public System.Void .ctor(Type#14544 source, System.Boolean useDefault); // 0x06000C36
        public System.Void .ctor(Type#14544 source, Type#10083 predicate, System.Boolean useDefault); // 0x06000C37
        protected virtual System.IDisposable SubscribeCore(Type#15281 observer, System.IDisposable cancel); // 0x06000C38

        // Token: 0x02000212 | TypeDefIndex: 14155
        private class First : Type#19522
        {
            Type#9700 parent; // 0x040005CD
            Type#28949 notPublished; // 0x040005CE
            public System.Void .ctor(Type#9699 parent, Type#15403 observer, System.IDisposable cancel); // 0x06000C39
            public virtual System.Void OnNext(Type#3111 value); // 0x06000C3A
            public virtual System.Void OnError(System.Exception error); // 0x06000C3B
            public virtual System.Void OnCompleted(); // 0x06000C3C
        }

        // Token: 0x02000213 | TypeDefIndex: 14156
        private class First_ : Type#19523
        {
            Type#9702 parent; // 0x040005CF
            Type#28949 notPublished; // 0x040005D0
            public System.Void .ctor(Type#9701 parent, Type#15404 observer, System.IDisposable cancel); // 0x06000C3D
            public virtual System.Void OnNext(Type#3112 value); // 0x06000C3E
            public virtual System.Void OnError(System.Exception error); // 0x06000C3F
            public virtual System.Void OnCompleted(); // 0x06000C40
        }
    }

    // Token: 0x02000214 | TypeDefIndex: 14160
    internal class ForEachAsyncObservable`1 : Type#19479
    {
        Type#14547 source; // 0x040005D1
        Type#5946 onNext; // 0x040005D2
        Type#6933 onNextWithIndex; // 0x040005D3
        public System.Void .ctor(Type#14546 source, Type#5945 onNext); // 0x06000C41
        public System.Void .ctor(Type#14546 source, Type#6932 onNext); // 0x06000C42
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000C43

        // Token: 0x02000215 | TypeDefIndex: 14158
        private class ForEachAsync : Type#19524
        {
            Type#9714 parent; // 0x040005D4
            public System.Void .ctor(Type#9713 parent, Type#15706 observer, System.IDisposable cancel); // 0x06000C44
            public virtual System.Void OnNext(Type#3113 value); // 0x06000C45
            public virtual System.Void OnError(System.Exception error); // 0x06000C46
            public virtual System.Void OnCompleted(); // 0x06000C47
        }

        // Token: 0x02000216 | TypeDefIndex: 14159
        private class ForEachAsync_ : Type#19525
        {
            Type#9716 parent; // 0x040005D5
            Type#38101 index; // 0x040005D6
            public System.Void .ctor(Type#9715 parent, Type#15706 observer, System.IDisposable cancel); // 0x06000C48
            public virtual System.Void OnNext(Type#3114 value); // 0x06000C49
            public virtual System.Void OnError(System.Exception error); // 0x06000C4A
            public virtual System.Void OnCompleted(); // 0x06000C4B
        }
    }

    // Token: 0x02000217 | TypeDefIndex: 14162
    internal class FromEventPatternObservable`2 : Type#19460
    {
        Type#10223 conversion; // 0x040005D7
        Type#5953 addHandler; // 0x040005D8
        Type#5953 removeHandler; // 0x040005D9
        public System.Void .ctor(Type#10222 conversion, Type#5952 addHandler, Type#5952 removeHandler); // 0x06000C4C
        protected virtual System.IDisposable SubscribeCore(Type#15641 observer, System.IDisposable cancel); // 0x06000C4D

        // Token: 0x02000218 | TypeDefIndex: 14161
        private class FromEventPattern : System.IDisposable
        {
            Type#9745 parent; // 0x040005DA
            Type#15643 observer; // 0x040005DB
            Type#3127 handler; // 0x040005DC
            public System.Void .ctor(Type#9744 parent, Type#15642 observer); // 0x06000C4E
            public System.Boolean Register(); // 0x06000C4F
            private System.Void OnNext(System.Object sender, Type#4429 eventArgs); // 0x06000C50
            public virtual System.Void Dispose(); // 0x06000C51
        }
    }

    // Token: 0x02000219 | TypeDefIndex: 14164
    internal class FromEventObservable`1 : Type#19479
    {
        Type#10343 conversion; // 0x040005DD
        Type#5949 addHandler; // 0x040005DE
        Type#5949 removeHandler; // 0x040005DF
        public System.Void .ctor(Type#10342 conversion, Type#5948 addHandler, Type#5948 removeHandler); // 0x06000C52
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000C53

        // Token: 0x0200021A | TypeDefIndex: 14163
        private class FromEvent : System.IDisposable
        {
            Type#9741 parent; // 0x040005E0
            Type#15708 observer; // 0x040005E1
            Type#3123 handler; // 0x040005E2
            public System.Void .ctor(Type#9740 parent, Type#15706 observer); // 0x06000C54
            public System.Boolean Register(); // 0x06000C55
            private System.Void OnNext(); // 0x06000C56
            public virtual System.Void Dispose(); // 0x06000C57
        }
    }

    // Token: 0x0200021B | TypeDefIndex: 14166
    internal class FromEventObservable`2 : Type#19431
    {
        Type#10217 conversion; // 0x040005E3
        Type#5951 addHandler; // 0x040005E4
        Type#5951 removeHandler; // 0x040005E5
        public System.Void .ctor(Type#10216 conversion, Type#5950 addHandler, Type#5950 removeHandler); // 0x06000C58
        protected virtual System.IDisposable SubscribeCore(Type#15546 observer, System.IDisposable cancel); // 0x06000C59

        // Token: 0x0200021C | TypeDefIndex: 14165
        private class FromEvent : System.IDisposable
        {
            Type#9743 parent; // 0x040005E6
            Type#15563 observer; // 0x040005E7
            Type#3125 handler; // 0x040005E8
            public System.Void .ctor(Type#9742 parent, Type#15562 observer); // 0x06000C5A
            public System.Boolean Register(); // 0x06000C5B
            private System.Void OnNext(Type#4428 args); // 0x06000C5C
            public virtual System.Void Dispose(); // 0x06000C5D
        }
    }

    // Token: 0x0200021D | TypeDefIndex: 14168
    internal class FromEventObservable : Type#19479
    {
        Type#6193 addHandler; // 0x040005E9
        Type#6193 removeHandler; // 0x040005EA
        public System.Void .ctor(Type#6190 addHandler, Type#6190 removeHandler); // 0x06000C5E
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000C5F

        // Token: 0x0200021E | TypeDefIndex: 14167
        private class FromEvent : System.IDisposable
        {
            Type#33584 parent; // 0x040005EB
            Type#15708 observer; // 0x040005EC
            Type#27433 handler; // 0x040005ED
            public System.Void .ctor(UniRx.Operators.FromEventObservable parent, Type#15706 observer); // 0x06000C60
            public System.Boolean Register(); // 0x06000C61
            private System.Void OnNext(); // 0x06000C62
            public virtual System.Void Dispose(); // 0x06000C63
        }
    }

    // Token: 0x0200021F | TypeDefIndex: 14170
    internal class FromEventObservable_`1 : Type#19388
    {
        Type#6057 addHandler; // 0x040005EE
        Type#6057 removeHandler; // 0x040005EF
        public System.Void .ctor(Type#6056 addHandler, Type#6056 removeHandler); // 0x06000C64
        protected virtual System.IDisposable SubscribeCore(Type#15283 observer, System.IDisposable cancel); // 0x06000C65

        // Token: 0x02000220 | TypeDefIndex: 14169
        private class FromEvent : System.IDisposable
        {
            Type#9739 parent; // 0x040005F0
            Type#15411 observer; // 0x040005F1
            Type#5987 handler; // 0x040005F2
            public System.Void .ctor(Type#9738 parent, Type#15410 observer); // 0x06000C66
            public System.Boolean Register(); // 0x06000C67
            private System.Void OnNext(Type#3121 value); // 0x06000C68
            public virtual System.Void Dispose(); // 0x06000C69
        }
    }

    // Token: 0x02000221 | TypeDefIndex: 14171
    internal class GroupedObservable`2 : Type#13483, Type#14807
    {
        Type#2211 key; // 0x040005F3
        Type#14808 subject; // 0x040005F4
        Type#43289 refCount; // 0x040005F5
        Type#2210 Key { get; } // 0x1700011D
        public virtual Type#2210 get_Key(); // 0x06000C6A
        public System.Void .ctor(Type#2210 key, Type#16553 subject, UniRx.RefCountDisposable refCount); // 0x06000C6B
        public virtual System.IDisposable Subscribe(Type#15547 observer); // 0x06000C6C
    }

    // Token: 0x02000222 | TypeDefIndex: 14173
    internal class GroupByObservable`3 : Type#19462
    {
        Type#14556 source; // 0x040005F6
        Type#10086 keySelector; // 0x040005F7
        Type#10088 elementSelector; // 0x040005F8
        Type#19136 capacity; // 0x040005F9
        Type#12964 comparer; // 0x040005FA
        public System.Void .ctor(Type#14555 source, Type#10085 keySelector, Type#10087 elementSelector, Type#19131 capacity, Type#12963 comparer); // 0x06000C6D
        protected virtual System.IDisposable SubscribeCore(Type#15646 observer, System.IDisposable cancel); // 0x06000C6E

        // Token: 0x02000223 | TypeDefIndex: 14172
        private class GroupBy : Type#19530
        {
            Type#11033 parent; // 0x040005FB
            Type#8049 map; // 0x040005FC
            Type#16555 nullKeySubject; // 0x040005FD
            Type#30329 groupDisposable; // 0x040005FE
            Type#43287 refCountDisposable; // 0x040005FF
            public System.Void .ctor(Type#11032 parent, Type#15647 observer, System.IDisposable cancel); // 0x06000C6F
            public System.IDisposable Run(); // 0x06000C70
            public virtual System.Void OnNext(Type#3134 value); // 0x06000C71
            public virtual System.Void OnError(System.Exception error); // 0x06000C72
            public virtual System.Void OnCompleted(); // 0x06000C73
            private System.Void Error(System.Exception exception); // 0x06000C74
        }
    }

    // Token: 0x02000224 | TypeDefIndex: 14175
    internal class IgnoreElementsObservable`1 : Type#19390
    {
        Type#14565 source; // 0x04000600
        public System.Void .ctor(Type#14564 source); // 0x06000C75
        protected virtual System.IDisposable SubscribeCore(Type#15288 observer, System.IDisposable cancel); // 0x06000C76

        // Token: 0x02000225 | TypeDefIndex: 14174
        private class IgnoreElements : Type#19531
        {
            public System.Void .ctor(Type#15414 observer, System.IDisposable cancel); // 0x06000C77
            public virtual System.Void OnNext(Type#3146 value); // 0x06000C78
            public virtual System.Void OnError(System.Exception error); // 0x06000C79
            public virtual System.Void OnCompleted(); // 0x06000C7A
        }
    }

    // Token: 0x02000226 | TypeDefIndex: 14178
    internal class LastObservable`1 : Type#19391
    {
        Type#14570 source; // 0x04000601
        Type#28957 useDefault; // 0x04000602
        Type#10099 predicate; // 0x04000603
        public System.Void .ctor(Type#14569 source, System.Boolean useDefault); // 0x06000C7B
        public System.Void .ctor(Type#14569 source, Type#10098 predicate, System.Boolean useDefault); // 0x06000C7C
        protected virtual System.IDisposable SubscribeCore(Type#15292 observer, System.IDisposable cancel); // 0x06000C7D

        // Token: 0x02000227 | TypeDefIndex: 14176
        private class Last : Type#19532
        {
            Type#17351 parent; // 0x04000604
            Type#28949 notPublished; // 0x04000605
            Type#3170 lastValue; // 0x04000606
            public System.Void .ctor(Type#17350 parent, Type#15415 observer, System.IDisposable cancel); // 0x06000C7E
            public virtual System.Void OnNext(Type#3169 value); // 0x06000C7F
            public virtual System.Void OnError(System.Exception error); // 0x06000C80
            public virtual System.Void OnCompleted(); // 0x06000C81
        }

        // Token: 0x02000228 | TypeDefIndex: 14177
        private class Last_ : Type#19533
        {
            Type#17353 parent; // 0x04000607
            Type#28949 notPublished; // 0x04000608
            Type#3172 lastValue; // 0x04000609
            public System.Void .ctor(Type#17352 parent, Type#15416 observer, System.IDisposable cancel); // 0x06000C82
            public virtual System.Void OnNext(Type#3171 value); // 0x06000C83
            public virtual System.Void OnError(System.Exception error); // 0x06000C84
            public virtual System.Void OnCompleted(); // 0x06000C85
        }
    }

    // Token: 0x02000229 | TypeDefIndex: 14180
    internal class MaterializeObservable`1 : Type#19470
    {
        Type#14572 source; // 0x0400060A
        public System.Void .ctor(Type#14571 source); // 0x06000C86
        protected virtual System.IDisposable SubscribeCore(Type#15669 observer, System.IDisposable cancel); // 0x06000C87

        // Token: 0x0200022A | TypeDefIndex: 14179
        private class Materialize : Type#19534
        {
            Type#18692 parent; // 0x0400060B
            public System.Void .ctor(Type#18691 parent, Type#15671 observer, System.IDisposable cancel); // 0x06000C88
            public System.IDisposable Run(); // 0x06000C89
            public virtual System.Void OnNext(Type#3197 value); // 0x06000C8A
            public virtual System.Void OnError(System.Exception error); // 0x06000C8B
            public virtual System.Void OnCompleted(); // 0x06000C8C
        }
    }

    // Token: 0x0200022B | TypeDefIndex: 14185
    internal class MergeObservable`1 : Type#19392
    {
        Type#15104 sources; // 0x0400060C
        Type#38110 maxConcurrent; // 0x0400060D
        public System.Void .ctor(Type#15103 sources, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000C8D
        public System.Void .ctor(Type#15103 sources, System.Int32 maxConcurrent, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000C8E
        protected virtual System.IDisposable SubscribeCore(Type#15294 observer, System.IDisposable cancel); // 0x06000C8F

        // Token: 0x0200022C | TypeDefIndex: 14182
        private class MergeOuterObserver : Type#19609
        {
            Type#18713 parent; // 0x0400060E
            Type#30329 collectionDisposable; // 0x0400060F
            Type#44828 sourceDisposable; // 0x04000610
            Type#41085 gate; // 0x04000611
            Type#28949 isStopped; // 0x04000612
            public System.Void .ctor(Type#18712 parent, Type#15419 observer, System.IDisposable cancel); // 0x06000C90
            public System.IDisposable Run(); // 0x06000C91
            public virtual System.Void OnNext(Type#14713 value); // 0x06000C92
            public virtual System.Void OnError(System.Exception error); // 0x06000C93
            public virtual System.Void OnCompleted(); // 0x06000C94

            // Token: 0x0200022D | TypeDefIndex: 14181
            private class Merge : Type#19596
            {
                Type#18715 parent; // 0x04000613
                Type#35654 cancel; // 0x04000614
                public System.Void .ctor(Type#18714 parent, System.IDisposable cancel); // 0x06000C95
                public virtual System.Void OnNext(Type#3682 value); // 0x06000C96
                public virtual System.Void OnError(System.Exception error); // 0x06000C97
                public virtual System.Void OnCompleted(); // 0x06000C98
            }
        }

        // Token: 0x0200022E | TypeDefIndex: 14184
        private class MergeConcurrentObserver : Type#19608
        {
            Type#18711 parent; // 0x04000615
            Type#30329 collectionDisposable; // 0x04000616
            Type#44828 sourceDisposable; // 0x04000617
            Type#41085 gate; // 0x04000618
            Type#28949 isStopped; // 0x04000619
            Type#21510 q; // 0x0400061A
            Type#38101 activeCount; // 0x0400061B
            public System.Void .ctor(Type#18710 parent, Type#15418 observer, System.IDisposable cancel); // 0x06000C99
            public System.IDisposable Run(); // 0x06000C9A
            public virtual System.Void OnNext(Type#14712 value); // 0x06000C9B
            public virtual System.Void OnError(System.Exception error); // 0x06000C9C
            public virtual System.Void OnCompleted(); // 0x06000C9D
            private System.Void Subscribe(Type#14712 innerSource); // 0x06000C9E

            // Token: 0x0200022F | TypeDefIndex: 14183
            private class Merge : Type#19595
            {
                Type#18709 parent; // 0x0400061C
                Type#35654 cancel; // 0x0400061D
                public System.Void .ctor(Type#18708 parent, System.IDisposable cancel); // 0x06000C9F
                public virtual System.Void OnNext(Type#3681 value); // 0x06000CA0
                public virtual System.Void OnError(System.Exception error); // 0x06000CA1
                public virtual System.Void OnCompleted(); // 0x06000CA2
            }
        }
    }

    // Token: 0x02000230 | TypeDefIndex: 14186
    internal class NeverObservable`1 : Type#19393
    {
        public System.Void .ctor(); // 0x06000CA3
        protected virtual System.IDisposable SubscribeCore(Type#15295 observer, System.IDisposable cancel); // 0x06000CA4
    }

    // Token: 0x02000231 | TypeDefIndex: 14187
    internal class ImmutableNeverObservable`1 : Type#14568, Type#15756
    {
        Type#16708 Instance; // 0x0400061E
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000CA5
        public virtual System.IDisposable Subscribe(Type#15291 observer); // 0x06000CA6
        public System.Void .ctor(); // 0x06000CA7
        private static System.Void .cctor(); // 0x06000CA8
    }

    // Token: 0x02000232 | TypeDefIndex: 14192
    internal class ObserveOnObservable`1 : Type#19394
    {
        Type#14578 source; // 0x0400061F
        Type#37014 scheduler; // 0x04000620
        public System.Void .ctor(Type#14577 source, UniRx.IScheduler scheduler); // 0x06000CA9
        protected virtual System.IDisposable SubscribeCore(Type#15300 observer, System.IDisposable cancel); // 0x06000CAA

        // Token: 0x02000233 | TypeDefIndex: 14190
        private class ObserveOn : Type#19535
        {
            Type#19336 parent; // 0x04000621
            Type#17396 actions; // 0x04000622
            Type#28949 isDisposed; // 0x04000623
            public System.Void .ctor(Type#19335 parent, Type#15434 observer, System.IDisposable cancel); // 0x06000CAB
            public System.IDisposable Run(); // 0x06000CAC
            public virtual System.Void OnNext(Type#3276 value); // 0x06000CAD
            public virtual System.Void OnError(System.Exception error); // 0x06000CAE
            public virtual System.Void OnCompleted(); // 0x06000CAF
            private System.Void QueueAction(Type#18981 data); // 0x06000CB0
            private System.Void ProcessNext(); // 0x06000CB1
            private System.Void <Run>b__5_0(); // 0x06000CB2

            // Token: 0x02000234 | TypeDefIndex: 14188
            private class SchedulableAction : System.IDisposable
            {
                Type#18982 data; // 0x04000624
                Type#17379 node; // 0x04000625
                Type#35653 schedule; // 0x04000626
                System.Boolean IsScheduled { get; } // 0x1700011E
                public virtual System.Void Dispose(); // 0x06000CB3
                public System.Boolean get_IsScheduled(); // 0x06000CB4
                public System.Void .ctor(); // 0x06000CB5
            }

            // Token: 0x02000235 | TypeDefIndex: 14189
            private sealed class <>c__DisplayClass10_0
            {
                Type#19334 <>4__this; // 0x04000627
                Type#21859 action; // 0x04000628
                public System.Void .ctor(); // 0x06000CB6
                internal System.Void <ProcessNext>b__0(); // 0x06000CB7
            }
        }

        // Token: 0x02000236 | TypeDefIndex: 14191
        private class ObserveOn_ : Type#19536
        {
            Type#19338 parent; // 0x04000629
            Type#37022 scheduler; // 0x0400062A
            Type#28982 isDisposed; // 0x0400062B
            Type#5994 onNext; // 0x0400062C
            public System.Void .ctor(Type#19337 parent, UniRx.ISchedulerQueueing scheduler, Type#15435 observer, System.IDisposable cancel); // 0x06000CB8
            public System.IDisposable Run(); // 0x06000CB9
            private System.Void OnNext_(Type#3277 value); // 0x06000CBA
            private System.Void OnError_(System.Exception error); // 0x06000CBB
            private System.Void OnCompleted_(UniRx.Unit _); // 0x06000CBC
            public virtual System.Void OnNext(Type#3277 value); // 0x06000CBD
            public virtual System.Void OnError(System.Exception error); // 0x06000CBE
            public virtual System.Void OnCompleted(); // 0x06000CBF
        }
    }

    // Token: 0x02000237 | TypeDefIndex: 14194
    internal class OfTypeObservable`2 : Type#19432
    {
        Type#14580 source; // 0x0400062D
        public System.Void .ctor(Type#14579 source); // 0x06000CC0
        protected virtual System.IDisposable SubscribeCore(Type#15548 observer, System.IDisposable cancel); // 0x06000CC1

        // Token: 0x02000238 | TypeDefIndex: 14193
        private class OfType : Type#19538
        {
            public System.Void .ctor(Type#15568 observer, System.IDisposable cancel); // 0x06000CC2
            public virtual System.Void OnNext(Type#3286 value); // 0x06000CC3
            public virtual System.Void OnError(System.Exception error); // 0x06000CC4
            public virtual System.Void OnCompleted(); // 0x06000CC5
        }
    }

    // Token: 0x02000239 | TypeDefIndex: 14196
    public abstract class OperatorObservableBase`1 : Type#14581, Type#15761
    {
        Type#28957 isRequiredSubscribeOnCurrentThread; // 0x0400062E
        public System.Void .ctor(System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000CC6
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000CC7
        public virtual System.IDisposable Subscribe(Type#15304 observer); // 0x06000CC8
        protected abstract System.IDisposable SubscribeCore(Type#15304 observer, System.IDisposable cancel); // 0x06000CC9

        // Token: 0x0200023A | TypeDefIndex: 14195
        private sealed class <>c__DisplayClass3_0
        {
            Type#44829 subscription; // 0x0400062F
            Type#19427 <>4__this; // 0x04000630
            Type#15445 observer; // 0x04000631
            public System.Void .ctor(); // 0x06000CCA
            internal System.Void <Subscribe>b__0(); // 0x06000CCB
        }
    }

    // Token: 0x0200023B | TypeDefIndex: 14197
    public abstract class OperatorObserverBase`2 : System.IDisposable, Type#15305
    {
        Type#15550 observer; // 0x04000632
        Type#35652 cancel; // 0x04000633
        public System.Void .ctor(Type#15549 observer, System.IDisposable cancel); // 0x06000CCC
        public abstract System.Void OnNext(Type#2480 value); // 0x06000CCD
        public abstract System.Void OnError(System.Exception error); // 0x06000CCE
        public abstract System.Void OnCompleted(); // 0x06000CCF
        public virtual System.Void Dispose(); // 0x06000CD0
    }

    // Token: 0x0200023C | TypeDefIndex: 14199
    internal class PairwiseObservable`2 : Type#19433
    {
        Type#14585 source; // 0x04000634
        Type#10802 selector; // 0x04000635
        public System.Void .ctor(Type#14584 source, Type#10801 selector); // 0x06000CD1
        protected virtual System.IDisposable SubscribeCore(Type#15551 observer, System.IDisposable cancel); // 0x06000CD2

        // Token: 0x0200023D | TypeDefIndex: 14198
        private class Pairwise : Type#19540
        {
            Type#19638 parent; // 0x04000636
            Type#3300 prev; // 0x04000637
            Type#28949 isFirst; // 0x04000638
            public System.Void .ctor(Type#19637 parent, Type#15569 observer, System.IDisposable cancel); // 0x06000CD3
            public virtual System.Void OnNext(Type#3299 value); // 0x06000CD4
            public virtual System.Void OnError(System.Exception error); // 0x06000CD5
            public virtual System.Void OnCompleted(); // 0x06000CD6
        }
    }

    // Token: 0x0200023E | TypeDefIndex: 14201
    internal class PairwiseObservable`1 : Type#19471
    {
        Type#14583 source; // 0x04000639
        public System.Void .ctor(Type#14582 source); // 0x06000CD7
        protected virtual System.IDisposable SubscribeCore(Type#15672 observer, System.IDisposable cancel); // 0x06000CD8

        // Token: 0x0200023F | TypeDefIndex: 14200
        private class Pairwise : Type#19539
        {
            Type#3298 prev; // 0x0400063A
            Type#28949 isFirst; // 0x0400063B
            public System.Void .ctor(Type#15673 observer, System.IDisposable cancel); // 0x06000CD9
            public virtual System.Void OnNext(Type#3297 value); // 0x06000CDA
            public virtual System.Void OnError(System.Exception error); // 0x06000CDB
            public virtual System.Void OnCompleted(); // 0x06000CDC
        }
    }

    // Token: 0x02000240 | TypeDefIndex: 14204
    internal class RangeObservable : Type#19477
    {
        Type#38110 start; // 0x0400063C
        Type#38110 count; // 0x0400063D
        Type#37014 scheduler; // 0x0400063E
        public System.Void .ctor(System.Int32 start, System.Int32 count, UniRx.IScheduler scheduler); // 0x06000CDD
        protected virtual System.IDisposable SubscribeCore(Type#15697 observer, System.IDisposable cancel); // 0x06000CDE

        // Token: 0x02000241 | TypeDefIndex: 14202
        private class Range : Type#19614
        {
            public System.Void .ctor(Type#15697 observer, System.IDisposable cancel); // 0x06000CDF
            public virtual System.Void OnNext(System.Int32 value); // 0x06000CE0
            public virtual System.Void OnError(System.Exception error); // 0x06000CE1
            public virtual System.Void OnCompleted(); // 0x06000CE2
        }

        // Token: 0x02000242 | TypeDefIndex: 14203
        private sealed class <>c__DisplayClass4_0
        {
            Type#43064 <>4__this; // 0x0400063F
            Type#15698 observer; // 0x04000640
            Type#38105 i; // 0x04000641
            public System.Void .ctor(); // 0x06000CE3
            internal System.Void <SubscribeCore>b__0(System.Action self); // 0x06000CE4
        }
    }

    // Token: 0x02000243 | TypeDefIndex: 14207
    internal class RefCountObservable`1 : Type#19395
    {
        Type#11563 source; // 0x04000642
        Type#41090 gate; // 0x04000643
        Type#38101 refCount; // 0x04000644
        Type#35652 connection; // 0x04000645
        public System.Void .ctor(Type#11562 source); // 0x06000CE5
        protected virtual System.IDisposable SubscribeCore(Type#15309 observer, System.IDisposable cancel); // 0x06000CE6

        // Token: 0x02000244 | TypeDefIndex: 14206
        private class RefCount : Type#19541
        {
            Type#21773 parent; // 0x04000646
            public System.Void .ctor(Type#21772 parent, Type#15448 observer, System.IDisposable cancel); // 0x06000CE7
            public System.IDisposable Run(); // 0x06000CE8
            public virtual System.Void OnNext(Type#3358 value); // 0x06000CE9
            public virtual System.Void OnError(System.Exception error); // 0x06000CEA
            public virtual System.Void OnCompleted(); // 0x06000CEB

            // Token: 0x02000245 | TypeDefIndex: 14205
            private sealed class <>c__DisplayClass2_0
            {
                Type#35653 subcription; // 0x04000647
                Type#21771 <>4__this; // 0x04000648
                public System.Void .ctor(); // 0x06000CEC
                internal System.Void <Run>b__0(); // 0x06000CED
            }
        }
    }

    // Token: 0x02000246 | TypeDefIndex: 14211
    internal class RepeatObservable`1 : Type#19396
    {
        Type#2542 value; // 0x04000649
        Type#19136 repeatCount; // 0x0400064A
        Type#37014 scheduler; // 0x0400064B
        public System.Void .ctor(Type#2541 value, Type#19131 repeatCount, UniRx.IScheduler scheduler); // 0x06000CEE
        protected virtual System.IDisposable SubscribeCore(Type#15310 observer, System.IDisposable cancel); // 0x06000CEF

        // Token: 0x02000247 | TypeDefIndex: 14208
        private class Repeat : Type#19542
        {
            public System.Void .ctor(Type#15450 observer, System.IDisposable cancel); // 0x06000CF0
            public virtual System.Void OnNext(Type#3370 value); // 0x06000CF1
            public virtual System.Void OnError(System.Exception error); // 0x06000CF2
            public virtual System.Void OnCompleted(); // 0x06000CF3
        }

        // Token: 0x02000248 | TypeDefIndex: 14209
        private sealed class <>c__DisplayClass4_0
        {
            Type#15449 observer; // 0x0400064C
            Type#21780 <>4__this; // 0x0400064D
            public System.Void .ctor(); // 0x06000CF4
            internal System.Void <SubscribeCore>b__0(System.Action self); // 0x06000CF5
        }

        // Token: 0x02000249 | TypeDefIndex: 14210
        private sealed class <>c__DisplayClass4_1
        {
            Type#38105 currentCount; // 0x0400064E
            Type#5804 CS$<>8__locals1; // 0x0400064F
            public System.Void .ctor(); // 0x06000CF6
            internal System.Void <SubscribeCore>b__1(System.Action self); // 0x06000CF7
        }
    }

    // Token: 0x0200024A | TypeDefIndex: 14213
    internal class RepeatSafeObservable`1 : Type#19397
    {
        Type#12197 sources; // 0x04000650
        public System.Void .ctor(Type#12196 sources, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000CF8
        protected virtual System.IDisposable SubscribeCore(Type#15311 observer, System.IDisposable cancel); // 0x06000CF9

        // Token: 0x0200024B | TypeDefIndex: 14212
        private class RepeatSafe : Type#19543
        {
            Type#21782 parent; // 0x04000651
            Type#41090 gate; // 0x04000652
            Type#12721 e; // 0x04000653
            Type#44435 subscription; // 0x04000654
            Type#27433 nextSelf; // 0x04000655
            Type#28949 isDisposed; // 0x04000656
            Type#28949 isRunNext; // 0x04000657
            public System.Void .ctor(Type#21781 parent, Type#15451 observer, System.IDisposable cancel); // 0x06000CFA
            public System.IDisposable Run(); // 0x06000CFB
            private System.Void RecursiveRun(System.Action self); // 0x06000CFC
            public virtual System.Void OnNext(Type#3371 value); // 0x06000CFD
            public virtual System.Void OnError(System.Exception error); // 0x06000CFE
            public virtual System.Void OnCompleted(); // 0x06000CFF
            private System.Void <Run>b__8_0(); // 0x06000D00
        }
    }

    // Token: 0x0200024C | TypeDefIndex: 14216
    internal class ReturnObservable`1 : Type#19399
    {
        Type#2557 value; // 0x04000658
        Type#37014 scheduler; // 0x04000659
        public System.Void .ctor(Type#2556 value, UniRx.IScheduler scheduler); // 0x06000D01
        protected virtual System.IDisposable SubscribeCore(Type#15315 observer, System.IDisposable cancel); // 0x06000D02

        // Token: 0x0200024D | TypeDefIndex: 14214
        private class Return : Type#19545
        {
            public System.Void .ctor(Type#15456 observer, System.IDisposable cancel); // 0x06000D03
            public virtual System.Void OnNext(Type#3383 value); // 0x06000D04
            public virtual System.Void OnError(System.Exception error); // 0x06000D05
            public virtual System.Void OnCompleted(); // 0x06000D06
        }

        // Token: 0x0200024E | TypeDefIndex: 14215
        private sealed class <>c__DisplayClass3_0
        {
            Type#15455 observer; // 0x0400065A
            Type#21839 <>4__this; // 0x0400065B
            public System.Void .ctor(); // 0x06000D07
            internal System.Void <SubscribeCore>b__0(); // 0x06000D08
        }
    }

    // Token: 0x0200024F | TypeDefIndex: 14217
    internal class ImmediateReturnObservable`1 : Type#14566, Type#15754
    {
        Type#2341 value; // 0x0400065C
        public System.Void .ctor(Type#2340 value); // 0x06000D09
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000D0A
        public virtual System.IDisposable Subscribe(Type#15289 observer); // 0x06000D0B
    }

    // Token: 0x02000250 | TypeDefIndex: 14218
    internal class ImmutableReturnUnitObservable : Type#15182, Type#15860
    {
        Type#37665 Instance; // 0x0400065D
        private System.Void .ctor(); // 0x06000D0C
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000D0D
        public virtual System.IDisposable Subscribe(Type#15706 observer); // 0x06000D0E
        private static System.Void .cctor(); // 0x06000D0F
    }

    // Token: 0x02000251 | TypeDefIndex: 14219
    internal class ImmutableReturnTrueObservable : Type#15143, Type#15848
    {
        Type#37663 Instance; // 0x0400065E
        private System.Void .ctor(); // 0x06000D10
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000D11
        public virtual System.IDisposable Subscribe(Type#15691 observer); // 0x06000D12
        private static System.Void .cctor(); // 0x06000D13
    }

    // Token: 0x02000252 | TypeDefIndex: 14220
    internal class ImmutableReturnFalseObservable : Type#15143, Type#15848
    {
        Type#37660 Instance; // 0x0400065F
        private System.Void .ctor(); // 0x06000D14
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000D15
        public virtual System.IDisposable Subscribe(Type#15691 observer); // 0x06000D16
        private static System.Void .cctor(); // 0x06000D17
    }

    // Token: 0x02000253 | TypeDefIndex: 14221
    internal class ImmutableReturnInt32Observable : Type#15166, Type#15853
    {
        Type#26335 Caches; // 0x04000660
        Type#38110 x; // 0x04000661
        public static Type#15166 GetInt32Observable(System.Int32 x); // 0x06000D18
        private System.Void .ctor(System.Int32 x); // 0x06000D19
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x06000D1A
        public virtual System.IDisposable Subscribe(Type#15697 observer); // 0x06000D1B
        private static System.Void .cctor(); // 0x06000D1C
    }

    // Token: 0x02000254 | TypeDefIndex: 14223
    internal class SampleObservable`1 : Type#19401
    {
        Type#14598 source; // 0x04000662
        Type#46859 interval; // 0x04000663
        Type#37014 scheduler; // 0x04000664
        public System.Void .ctor(Type#14597 source, System.TimeSpan interval, UniRx.IScheduler scheduler); // 0x06000D1D
        protected virtual System.IDisposable SubscribeCore(Type#15317 observer, System.IDisposable cancel); // 0x06000D1E

        // Token: 0x02000255 | TypeDefIndex: 14222
        private class Sample : Type#19547
        {
            Type#21851 parent; // 0x04000665
            Type#41090 gate; // 0x04000666
            Type#3391 latestValue; // 0x04000667
            Type#28949 isUpdated; // 0x04000668
            Type#28949 isCompleted; // 0x04000669
            Type#44828 sourceSubscription; // 0x0400066A
            public System.Void .ctor(Type#21850 parent, Type#15458 observer, System.IDisposable cancel); // 0x06000D1F
            public System.IDisposable Run(); // 0x06000D20
            private System.Void OnNextTick(); // 0x06000D21
            private System.Void OnNextRecursive(Type#6823 self); // 0x06000D22
            public virtual System.Void OnNext(Type#3390 value); // 0x06000D23
            public virtual System.Void OnError(System.Exception error); // 0x06000D24
            public virtual System.Void OnCompleted(); // 0x06000D25
        }
    }

    // Token: 0x02000256 | TypeDefIndex: 14226
    internal class SampleObservable`2 : Type#19402
    {
        Type#14600 source; // 0x0400066B
        Type#14814 intervalSource; // 0x0400066C
        public System.Void .ctor(Type#14599 source, Type#14813 intervalSource); // 0x06000D26
        protected virtual System.IDisposable SubscribeCore(Type#15318 observer, System.IDisposable cancel); // 0x06000D27

        // Token: 0x02000257 | TypeDefIndex: 14225
        private class Sample : Type#19548
        {
            Type#21853 parent; // 0x0400066D
            Type#41090 gate; // 0x0400066E
            Type#3393 latestValue; // 0x0400066F
            Type#28949 isUpdated; // 0x04000670
            Type#28949 isCompleted; // 0x04000671
            Type#44828 sourceSubscription; // 0x04000672
            public System.Void .ctor(Type#21852 parent, Type#15459 observer, System.IDisposable cancel); // 0x06000D28
            public System.IDisposable Run(); // 0x06000D29
            public virtual System.Void OnNext(Type#3392 value); // 0x06000D2A
            public virtual System.Void OnError(System.Exception error); // 0x06000D2B
            public virtual System.Void OnCompleted(); // 0x06000D2C

            // Token: 0x02000258 | TypeDefIndex: 14224
            private class SampleTick : Type#15586
            {
                Type#21845 parent; // 0x04000673
                public System.Void .ctor(Type#21844 parent); // 0x06000D2D
                public virtual System.Void OnCompleted(); // 0x06000D2E
                public virtual System.Void OnError(System.Exception error); // 0x06000D2F
                public virtual System.Void OnNext(Type#4601 _); // 0x06000D30
            }
        }
    }

    // Token: 0x02000259 | TypeDefIndex: 14228
    internal class ScanObservable`1 : Type#19403
    {
        Type#14602 source; // 0x04000674
        Type#10804 accumulator; // 0x04000675
        public System.Void .ctor(Type#14601 source, Type#10803 accumulator); // 0x06000D31
        protected virtual System.IDisposable SubscribeCore(Type#15319 observer, System.IDisposable cancel); // 0x06000D32

        // Token: 0x0200025A | TypeDefIndex: 14227
        private class Scan : Type#19549
        {
            Type#21855 parent; // 0x04000676
            Type#3396 accumulation; // 0x04000677
            Type#28949 isFirst; // 0x04000678
            public System.Void .ctor(Type#21854 parent, Type#15460 observer, System.IDisposable cancel); // 0x06000D33
            public virtual System.Void OnNext(Type#3395 value); // 0x06000D34
            public virtual System.Void OnError(System.Exception error); // 0x06000D35
            public virtual System.Void OnCompleted(); // 0x06000D36
        }
    }

    // Token: 0x0200025B | TypeDefIndex: 14230
    internal class ScanObservable`2 : Type#19434
    {
        Type#14604 source; // 0x04000679
        Type#4280 seed; // 0x0400067A
        Type#10852 accumulator; // 0x0400067B
        public System.Void .ctor(Type#14603 source, Type#4279 seed, Type#10851 accumulator); // 0x06000D37
        protected virtual System.IDisposable SubscribeCore(Type#15552 observer, System.IDisposable cancel); // 0x06000D38

        // Token: 0x0200025C | TypeDefIndex: 14229
        private class Scan : Type#19550
        {
            Type#21857 parent; // 0x0400067C
            Type#4505 accumulation; // 0x0400067D
            Type#28949 isFirst; // 0x0400067E
            public System.Void .ctor(Type#21856 parent, Type#15570 observer, System.IDisposable cancel); // 0x06000D39
            public virtual System.Void OnNext(Type#3397 value); // 0x06000D3A
            public virtual System.Void OnError(System.Exception error); // 0x06000D3B
            public virtual System.Void OnCompleted(); // 0x06000D3C
        }
    }

    // Token: 0x0200025D | TypeDefIndex: 14231
    internal interface ISelect`1
    {
        Type#14562 CombinePredicate(Type#10095 predicate); // 0x06000D3D
    }

    // Token: 0x0200025E | TypeDefIndex: 14234
    internal class SelectObservable`2 : Type#19436, Type#16451
    {
        Type#14613 source; // 0x0400067F
        Type#10117 selector; // 0x04000680
        Type#10816 selectorWithIndex; // 0x04000681
        public System.Void .ctor(Type#14612 source, Type#10116 selector); // 0x06000D3E
        public System.Void .ctor(Type#14612 source, Type#10815 selector); // 0x06000D3F
        public virtual Type#14819 CombinePredicate(Type#10202 predicate); // 0x06000D40
        protected virtual System.IDisposable SubscribeCore(Type#15555 observer, System.IDisposable cancel); // 0x06000D41

        // Token: 0x0200025F | TypeDefIndex: 14232
        private class Select : Type#19559
        {
            Type#21916 parent; // 0x04000682
            public System.Void .ctor(Type#21915 parent, Type#15577 observer, System.IDisposable cancel); // 0x06000D42
            public virtual System.Void OnNext(Type#3413 value); // 0x06000D43
            public virtual System.Void OnError(System.Exception error); // 0x06000D44
            public virtual System.Void OnCompleted(); // 0x06000D45
        }

        // Token: 0x02000260 | TypeDefIndex: 14233
        private class Select_ : Type#19560
        {
            Type#21918 parent; // 0x04000683
            Type#38101 index; // 0x04000684
            public System.Void .ctor(Type#21917 parent, Type#15578 observer, System.IDisposable cancel); // 0x06000D46
            public virtual System.Void OnNext(Type#3414 value); // 0x06000D47
            public virtual System.Void OnError(System.Exception error); // 0x06000D48
            public virtual System.Void OnCompleted(); // 0x06000D49
        }
    }

    // Token: 0x02000261 | TypeDefIndex: 14241
    internal class SelectManyObservable`2 : Type#19435
    {
        Type#14607 source; // 0x04000685
        Type#10109 selector; // 0x04000686
        Type#10808 selectorWithIndex; // 0x04000687
        Type#10107 selectorEnumerable; // 0x04000688
        Type#10806 selectorEnumerableWithIndex; // 0x04000689
        public System.Void .ctor(Type#14606 source, Type#10108 selector); // 0x06000D4A
        public System.Void .ctor(Type#14606 source, Type#10807 selector); // 0x06000D4B
        public System.Void .ctor(Type#14606 source, Type#10106 selector); // 0x06000D4C
        public System.Void .ctor(Type#14606 source, Type#10805 selector); // 0x06000D4D
        protected virtual System.IDisposable SubscribeCore(Type#15553 observer, System.IDisposable cancel); // 0x06000D4E

        // Token: 0x02000262 | TypeDefIndex: 14236
        private class SelectManyOuterObserver : Type#19554
        {
            Type#21896 parent; // 0x0400068A
            Type#30329 collectionDisposable; // 0x0400068B
            Type#44828 sourceDisposable; // 0x0400068C
            Type#41085 gate; // 0x0400068D
            Type#28949 isStopped; // 0x0400068E
            public System.Void .ctor(Type#21895 parent, Type#15574 observer, System.IDisposable cancel); // 0x06000D4F
            public System.IDisposable Run(); // 0x06000D50
            public virtual System.Void OnNext(Type#3407 value); // 0x06000D51
            public virtual System.Void OnError(System.Exception error); // 0x06000D52
            public virtual System.Void OnCompleted(); // 0x06000D53

            // Token: 0x02000263 | TypeDefIndex: 14235
            private class SelectMany : Type#19598
            {
                Type#21912 parent; // 0x0400068F
                Type#35654 cancel; // 0x04000690
                public System.Void .ctor(Type#21911 parent, System.IDisposable cancel); // 0x06000D54
                public virtual System.Void OnNext(Type#4603 value); // 0x06000D55
                public virtual System.Void OnError(System.Exception error); // 0x06000D56
                public virtual System.Void OnCompleted(); // 0x06000D57
            }
        }

        // Token: 0x02000264 | TypeDefIndex: 14238
        private class SelectManyObserverWithIndex : Type#19553
        {
            Type#21894 parent; // 0x04000691
            Type#30329 collectionDisposable; // 0x04000692
            Type#38101 index; // 0x04000693
            Type#41085 gate; // 0x04000694
            Type#28949 isStopped; // 0x04000695
            Type#44828 sourceDisposable; // 0x04000696
            public System.Void .ctor(Type#21893 parent, Type#15573 observer, System.IDisposable cancel); // 0x06000D58
            public System.IDisposable Run(); // 0x06000D59
            public virtual System.Void OnNext(Type#3406 value); // 0x06000D5A
            public virtual System.Void OnError(System.Exception error); // 0x06000D5B
            public virtual System.Void OnCompleted(); // 0x06000D5C

            // Token: 0x02000265 | TypeDefIndex: 14237
            private class SelectMany : Type#19597
            {
                Type#21908 parent; // 0x04000697
                Type#35654 cancel; // 0x04000698
                public System.Void .ctor(Type#21907 parent, System.IDisposable cancel); // 0x06000D5D
                public virtual System.Void OnNext(Type#4602 value); // 0x06000D5E
                public virtual System.Void OnError(System.Exception error); // 0x06000D5F
                public virtual System.Void OnCompleted(); // 0x06000D60
            }
        }

        // Token: 0x02000266 | TypeDefIndex: 14239
        private class SelectManyEnumerableObserver : Type#19551
        {
            Type#21890 parent; // 0x04000699
            public System.Void .ctor(Type#21889 parent, Type#15571 observer, System.IDisposable cancel); // 0x06000D61
            public System.IDisposable Run(); // 0x06000D62
            public virtual System.Void OnNext(Type#3404 value); // 0x06000D63
            public virtual System.Void OnError(System.Exception error); // 0x06000D64
            public virtual System.Void OnCompleted(); // 0x06000D65
        }

        // Token: 0x02000267 | TypeDefIndex: 14240
        private class SelectManyEnumerableObserverWithIndex : Type#19552
        {
            Type#21892 parent; // 0x0400069A
            Type#38101 index; // 0x0400069B
            public System.Void .ctor(Type#21891 parent, Type#15572 observer, System.IDisposable cancel); // 0x06000D66
            public System.IDisposable Run(); // 0x06000D67
            public virtual System.Void OnNext(Type#3405 value); // 0x06000D68
            public virtual System.Void OnError(System.Exception error); // 0x06000D69
            public virtual System.Void OnCompleted(); // 0x06000D6A
        }
    }

    // Token: 0x02000268 | TypeDefIndex: 14248
    internal class SelectManyObservable`3 : Type#19441
    {
        Type#14611 source; // 0x0400069C
        Type#10115 collectionSelector; // 0x0400069D
        Type#10814 collectionSelectorWithIndex; // 0x0400069E
        Type#10113 collectionSelectorEnumerable; // 0x0400069F
        Type#10812 collectionSelectorEnumerableWithIndex; // 0x040006A0
        Type#10810 resultSelector; // 0x040006A1
        Type#10995 resultSelectorWithIndex; // 0x040006A2
        public System.Void .ctor(Type#14610 source, Type#10114 collectionSelector, Type#10809 resultSelector); // 0x06000D6B
        public System.Void .ctor(Type#14610 source, Type#10813 collectionSelector, Type#10994 resultSelector); // 0x06000D6C
        public System.Void .ctor(Type#14610 source, Type#10112 collectionSelector, Type#10809 resultSelector); // 0x06000D6D
        public System.Void .ctor(Type#14610 source, Type#10811 collectionSelector, Type#10994 resultSelector); // 0x06000D6E
        protected virtual System.IDisposable SubscribeCore(Type#15598 observer, System.IDisposable cancel); // 0x06000D6F

        // Token: 0x02000269 | TypeDefIndex: 14243
        private class SelectManyOuterObserver : Type#19558
        {
            Type#21906 parent; // 0x040006A3
            Type#30329 collectionDisposable; // 0x040006A4
            Type#41085 gate; // 0x040006A5
            Type#28949 isStopped; // 0x040006A6
            Type#44828 sourceDisposable; // 0x040006A7
            public System.Void .ctor(Type#21905 parent, Type#15607 observer, System.IDisposable cancel); // 0x06000D70
            public System.IDisposable Run(); // 0x06000D71
            public virtual System.Void OnNext(Type#3412 value); // 0x06000D72
            public virtual System.Void OnError(System.Exception error); // 0x06000D73
            public virtual System.Void OnCompleted(); // 0x06000D74

            // Token: 0x0200026A | TypeDefIndex: 14242
            private class SelectMany : Type#19600
            {
                Type#21914 parent; // 0x040006A8
                Type#3710 sourceValue; // 0x040006A9
                Type#35654 cancel; // 0x040006AA
                public System.Void .ctor(Type#21913 parent, Type#3709 value, System.IDisposable cancel); // 0x06000D75
                public virtual System.Void OnNext(Type#4605 value); // 0x06000D76
                public virtual System.Void OnError(System.Exception error); // 0x06000D77
                public virtual System.Void OnCompleted(); // 0x06000D78
            }
        }

        // Token: 0x0200026B | TypeDefIndex: 14245
        private class SelectManyObserverWithIndex : Type#19557
        {
            Type#21904 parent; // 0x040006AB
            Type#30329 collectionDisposable; // 0x040006AC
            Type#41085 gate; // 0x040006AD
            Type#28949 isStopped; // 0x040006AE
            Type#44828 sourceDisposable; // 0x040006AF
            Type#38101 index; // 0x040006B0
            public System.Void .ctor(Type#21903 parent, Type#15606 observer, System.IDisposable cancel); // 0x06000D79
            public System.IDisposable Run(); // 0x06000D7A
            public virtual System.Void OnNext(Type#3411 value); // 0x06000D7B
            public virtual System.Void OnError(System.Exception error); // 0x06000D7C
            public virtual System.Void OnCompleted(); // 0x06000D7D

            // Token: 0x0200026C | TypeDefIndex: 14244
            private class SelectManyObserver : Type#19599
            {
                Type#21910 parent; // 0x040006B1
                Type#3708 sourceValue; // 0x040006B2
                Type#38110 sourceIndex; // 0x040006B3
                Type#35654 cancel; // 0x040006B4
                Type#38101 index; // 0x040006B5
                public System.Void .ctor(Type#21909 parent, Type#3707 value, System.Int32 index, System.IDisposable cancel); // 0x06000D7E
                public virtual System.Void OnNext(Type#4604 value); // 0x06000D7F
                public virtual System.Void OnError(System.Exception error); // 0x06000D80
                public virtual System.Void OnCompleted(); // 0x06000D81
            }
        }

        // Token: 0x0200026D | TypeDefIndex: 14246
        private class SelectManyEnumerableObserver : Type#19555
        {
            Type#21900 parent; // 0x040006B6
            public System.Void .ctor(Type#21899 parent, Type#15604 observer, System.IDisposable cancel); // 0x06000D82
            public System.IDisposable Run(); // 0x06000D83
            public virtual System.Void OnNext(Type#3409 value); // 0x06000D84
            public virtual System.Void OnError(System.Exception error); // 0x06000D85
            public virtual System.Void OnCompleted(); // 0x06000D86
        }

        // Token: 0x0200026E | TypeDefIndex: 14247
        private class SelectManyEnumerableObserverWithIndex : Type#19556
        {
            Type#21902 parent; // 0x040006B7
            Type#38101 index; // 0x040006B8
            public System.Void .ctor(Type#21901 parent, Type#15605 observer, System.IDisposable cancel); // 0x06000D87
            public System.IDisposable Run(); // 0x06000D88
            public virtual System.Void OnNext(Type#3410 value); // 0x06000D89
            public virtual System.Void OnError(System.Exception error); // 0x06000D8A
            public virtual System.Void OnCompleted(); // 0x06000D8B
        }
    }

    // Token: 0x0200026F | TypeDefIndex: 14250
    internal class SelectWhereObservable`2 : Type#19437
    {
        Type#14617 source; // 0x040006B9
        Type#10121 selector; // 0x040006BA
        Type#10204 predicate; // 0x040006BB
        public System.Void .ctor(Type#14616 source, Type#10120 selector, Type#10203 predicate); // 0x06000D8C
        protected virtual System.IDisposable SubscribeCore(Type#15557 observer, System.IDisposable cancel); // 0x06000D8D

        // Token: 0x02000270 | TypeDefIndex: 14249
        private class SelectWhere : Type#19561
        {
            Type#21922 parent; // 0x040006BC
            public System.Void .ctor(Type#21921 parent, Type#15581 observer, System.IDisposable cancel); // 0x06000D8E
            public virtual System.Void OnNext(Type#3416 value); // 0x06000D8F
            public virtual System.Void OnError(System.Exception error); // 0x06000D90
            public virtual System.Void OnCompleted(); // 0x06000D91
        }
    }

    // Token: 0x02000271 | TypeDefIndex: 14253
    internal class SingleObservable`1 : Type#19404
    {
        Type#14619 source; // 0x040006BD
        Type#28957 useDefault; // 0x040006BE
        Type#10123 predicate; // 0x040006BF
        public System.Void .ctor(Type#14618 source, System.Boolean useDefault); // 0x06000D92
        public System.Void .ctor(Type#14618 source, Type#10122 predicate, System.Boolean useDefault); // 0x06000D93
        protected virtual System.IDisposable SubscribeCore(Type#15321 observer, System.IDisposable cancel); // 0x06000D94

        // Token: 0x02000272 | TypeDefIndex: 14251
        private class Single : Type#19562
        {
            Type#22027 parent; // 0x040006C0
            Type#28949 seenValue; // 0x040006C1
            Type#3430 lastValue; // 0x040006C2
            public System.Void .ctor(Type#22026 parent, Type#15475 observer, System.IDisposable cancel); // 0x06000D95
            public virtual System.Void OnNext(Type#3429 value); // 0x06000D96
            public virtual System.Void OnError(System.Exception error); // 0x06000D97
            public virtual System.Void OnCompleted(); // 0x06000D98
        }

        // Token: 0x02000273 | TypeDefIndex: 14252
        private class Single_ : Type#19563
        {
            Type#22029 parent; // 0x040006C3
            Type#28949 seenValue; // 0x040006C4
            Type#3432 lastValue; // 0x040006C5
            public System.Void .ctor(Type#22028 parent, Type#15476 observer, System.IDisposable cancel); // 0x06000D99
            public virtual System.Void OnNext(Type#3431 value); // 0x06000D9A
            public virtual System.Void OnError(System.Exception error); // 0x06000D9B
            public virtual System.Void OnCompleted(); // 0x06000D9C
        }
    }

    // Token: 0x02000274 | TypeDefIndex: 14256
    internal class SkipObservable`1 : Type#19405
    {
        Type#14621 source; // 0x040006C6
        Type#38110 count; // 0x040006C7
        Type#46859 duration; // 0x040006C8
        Type#37015 scheduler; // 0x040006C9
        public System.Void .ctor(Type#14620 source, System.Int32 count); // 0x06000D9D
        public System.Void .ctor(Type#14620 source, System.TimeSpan duration, UniRx.IScheduler scheduler); // 0x06000D9E
        public Type#14620 Combine(System.Int32 count); // 0x06000D9F
        public Type#14620 Combine(System.TimeSpan duration); // 0x06000DA0
        protected virtual System.IDisposable SubscribeCore(Type#15322 observer, System.IDisposable cancel); // 0x06000DA1

        // Token: 0x02000275 | TypeDefIndex: 14254
        private class Skip : Type#19564
        {
            Type#38101 remaining; // 0x040006CA
            public System.Void .ctor(Type#22034 parent, Type#15477 observer, System.IDisposable cancel); // 0x06000DA2
            public virtual System.Void OnNext(Type#3433 value); // 0x06000DA3
            public virtual System.Void OnError(System.Exception error); // 0x06000DA4
            public virtual System.Void OnCompleted(); // 0x06000DA5
        }

        // Token: 0x02000276 | TypeDefIndex: 14255
        private class Skip_ : Type#19565
        {
            Type#22036 parent; // 0x040006CB
            Type#28949 open; // 0x040006CC
            public System.Void .ctor(Type#22035 parent, Type#15478 observer, System.IDisposable cancel); // 0x06000DA6
            public System.IDisposable Run(); // 0x06000DA7
            private System.Void Tick(); // 0x06000DA8
            public virtual System.Void OnNext(Type#3434 value); // 0x06000DA9
            public virtual System.Void OnError(System.Exception error); // 0x06000DAA
            public virtual System.Void OnCompleted(); // 0x06000DAB
        }
    }

    // Token: 0x02000277 | TypeDefIndex: 14260
    internal class SkipUntilObservable`2 : Type#19406
    {
        Type#14623 source; // 0x040006CD
        Type#14823 other; // 0x040006CE
        public System.Void .ctor(Type#14622 source, Type#14822 other); // 0x06000DAC
        protected virtual System.IDisposable SubscribeCore(Type#15323 observer, System.IDisposable cancel); // 0x06000DAD

        // Token: 0x02000278 | TypeDefIndex: 14259
        private class SkipUntilOuterObserver : Type#19566
        {
            Type#22040 parent; // 0x040006CF
            public System.Void .ctor(Type#22039 parent, Type#15479 observer, System.IDisposable cancel); // 0x06000DAE
            public System.IDisposable Run(); // 0x06000DAF
            public virtual System.Void OnNext(Type#3435 value); // 0x06000DB0
            public virtual System.Void OnError(System.Exception error); // 0x06000DB1
            public virtual System.Void OnCompleted(); // 0x06000DB2

            // Token: 0x02000279 | TypeDefIndex: 14257
            private class SkipUntil : Type#15530
            {
                Type#15531 observer; // 0x040006D0
                Type#22042 parent; // 0x040006D1
                Type#35654 subscription; // 0x040006D2
                public System.Void .ctor(Type#22041 parent, System.IDisposable subscription); // 0x06000DB3
                public virtual System.Void OnNext(Type#3711 value); // 0x06000DB4
                public virtual System.Void OnError(System.Exception error); // 0x06000DB5
                public virtual System.Void OnCompleted(); // 0x06000DB6
            }

            // Token: 0x0200027A | TypeDefIndex: 14258
            private class SkipUntilOther : Type#15591
            {
                Type#22044 parent; // 0x040006D3
                Type#22038 sourceObserver; // 0x040006D4
                Type#35654 subscription; // 0x040006D5
                public System.Void .ctor(Type#22043 parent, Type#22037 sourceObserver, System.IDisposable subscription); // 0x06000DB7
                public virtual System.Void OnNext(Type#4607 value); // 0x06000DB8
                public virtual System.Void OnError(System.Exception error); // 0x06000DB9
                public virtual System.Void OnCompleted(); // 0x06000DBA
            }
        }
    }

    // Token: 0x0200027B | TypeDefIndex: 14263
    internal class SkipWhileObservable`1 : Type#19407
    {
        Type#14625 source; // 0x040006D6
        Type#10125 predicate; // 0x040006D7
        Type#10818 predicateWithIndex; // 0x040006D8
        public System.Void .ctor(Type#14624 source, Type#10124 predicate); // 0x06000DBB
        public System.Void .ctor(Type#14624 source, Type#10817 predicateWithIndex); // 0x06000DBC
        protected virtual System.IDisposable SubscribeCore(Type#15324 observer, System.IDisposable cancel); // 0x06000DBD

        // Token: 0x0200027C | TypeDefIndex: 14261
        private class SkipWhile : Type#19567
        {
            Type#22046 parent; // 0x040006D9
            Type#28949 endSkip; // 0x040006DA
            public System.Void .ctor(Type#22045 parent, Type#15480 observer, System.IDisposable cancel); // 0x06000DBE
            public System.IDisposable Run(); // 0x06000DBF
            public virtual System.Void OnNext(Type#3436 value); // 0x06000DC0
            public virtual System.Void OnError(System.Exception error); // 0x06000DC1
            public virtual System.Void OnCompleted(); // 0x06000DC2
        }

        // Token: 0x0200027D | TypeDefIndex: 14262
        private class SkipWhile_ : Type#19568
        {
            Type#22048 parent; // 0x040006DB
            Type#28949 endSkip; // 0x040006DC
            Type#38101 index; // 0x040006DD
            public System.Void .ctor(Type#22047 parent, Type#15481 observer, System.IDisposable cancel); // 0x06000DC3
            public System.IDisposable Run(); // 0x06000DC4
            public virtual System.Void OnNext(Type#3437 value); // 0x06000DC5
            public virtual System.Void OnError(System.Exception error); // 0x06000DC6
            public virtual System.Void OnCompleted(); // 0x06000DC7
        }
    }

    // Token: 0x0200027E | TypeDefIndex: 14265
    internal class StartObservable`1 : Type#19408
    {
        Type#27440 action; // 0x040006DE
        Type#9798 function; // 0x040006DF
        Type#37014 scheduler; // 0x040006E0
        Type#19223 startAfter; // 0x040006E1
        public System.Void .ctor(Type#9797 function, Type#19221 startAfter, UniRx.IScheduler scheduler); // 0x06000DC8
        public System.Void .ctor(System.Action action, Type#19221 startAfter, UniRx.IScheduler scheduler); // 0x06000DC9
        protected virtual System.IDisposable SubscribeCore(Type#15325 observer, System.IDisposable cancel); // 0x06000DCA

        // Token: 0x0200027F | TypeDefIndex: 14264
        private class StartObserver : Type#19569
        {
            Type#22226 parent; // 0x040006E2
            public System.Void .ctor(Type#22225 parent, Type#15482 observer, System.IDisposable cancel); // 0x06000DCB
            public System.Void Run(); // 0x06000DCC
            public virtual System.Void OnNext(Type#3475 value); // 0x06000DCD
            public virtual System.Void OnError(System.Exception error); // 0x06000DCE
            public virtual System.Void OnCompleted(); // 0x06000DCF
        }
    }

    // Token: 0x02000280 | TypeDefIndex: 14267
    internal class StartWithObservable`1 : Type#19409
    {
        Type#14628 source; // 0x040006E3
        Type#2619 value; // 0x040006E4
        Type#9800 valueFactory; // 0x040006E5
        public System.Void .ctor(Type#14627 source, Type#2618 value); // 0x06000DD0
        public System.Void .ctor(Type#14627 source, Type#9799 valueFactory); // 0x06000DD1
        protected virtual System.IDisposable SubscribeCore(Type#15326 observer, System.IDisposable cancel); // 0x06000DD2

        // Token: 0x02000281 | TypeDefIndex: 14266
        private class StartWith : Type#19570
        {
            Type#22228 parent; // 0x040006E6
            public System.Void .ctor(Type#22227 parent, Type#15483 observer, System.IDisposable cancel); // 0x06000DD3
            public System.IDisposable Run(); // 0x06000DD4
            public virtual System.Void OnNext(Type#3476 value); // 0x06000DD5
            public virtual System.Void OnError(System.Exception error); // 0x06000DD6
            public virtual System.Void OnCompleted(); // 0x06000DD7
        }
    }

    // Token: 0x02000282 | TypeDefIndex: 14269
    internal class SubscribeOnObservable`1 : Type#19411
    {
        Type#14633 source; // 0x040006E7
        Type#37014 scheduler; // 0x040006E8
        public System.Void .ctor(Type#14632 source, UniRx.IScheduler scheduler); // 0x06000DD8
        protected virtual System.IDisposable SubscribeCore(Type#15330 observer, System.IDisposable cancel); // 0x06000DD9

        // Token: 0x02000283 | TypeDefIndex: 14268
        private sealed class <>c__DisplayClass3_0
        {
            Type#44436 d; // 0x040006E9
            Type#22340 <>4__this; // 0x040006EA
            Type#15490 observer; // 0x040006EB
            public System.Void .ctor(); // 0x06000DDA
            internal System.Void <SubscribeCore>b__0(); // 0x06000DDB
        }
    }

    // Token: 0x02000284 | TypeDefIndex: 14272
    internal class SwitchObservable`1 : Type#19412
    {
        Type#15106 sources; // 0x040006EC
        public System.Void .ctor(Type#15105 sources); // 0x06000DDC
        protected virtual System.IDisposable SubscribeCore(Type#15331 observer, System.IDisposable cancel); // 0x06000DDD

        // Token: 0x02000285 | TypeDefIndex: 14271
        private class SwitchObserver : Type#19610
        {
            Type#22342 parent; // 0x040006ED
            Type#41090 gate; // 0x040006EE
            Type#44437 innerSubscription; // 0x040006EF
            Type#28949 isStopped; // 0x040006F0
            Type#48224 latest; // 0x040006F1
            Type#28949 hasLatest; // 0x040006F2
            public System.Void .ctor(Type#22341 parent, Type#15491 observer, System.IDisposable cancel); // 0x06000DDE
            public System.IDisposable Run(); // 0x06000DDF
            public virtual System.Void OnNext(Type#14735 value); // 0x06000DE0
            public virtual System.Void OnError(System.Exception error); // 0x06000DE1
            public virtual System.Void OnCompleted(); // 0x06000DE2

            // Token: 0x02000286 | TypeDefIndex: 14270
            private class Switch : Type#15532
            {
                Type#22344 parent; // 0x040006F3
                Type#48228 id; // 0x040006F4
                public System.Void .ctor(Type#22343 observer, System.UInt64 id); // 0x06000DE3
                public virtual System.Void OnNext(Type#3723 value); // 0x06000DE4
                public virtual System.Void OnError(System.Exception error); // 0x06000DE5
                public virtual System.Void OnCompleted(); // 0x06000DE6
            }
        }
    }

    // Token: 0x02000287 | TypeDefIndex: 14274
    internal class SynchronizeObservable`1 : Type#19413
    {
        Type#14636 source; // 0x040006F5
        Type#41090 gate; // 0x040006F6
        public System.Void .ctor(Type#14635 source, System.Object gate); // 0x06000DE7
        protected virtual System.IDisposable SubscribeCore(Type#15332 observer, System.IDisposable cancel); // 0x06000DE8

        // Token: 0x02000288 | TypeDefIndex: 14273
        private class Synchronize : Type#19571
        {
            Type#22346 parent; // 0x040006F7
            public System.Void .ctor(Type#22345 parent, Type#15492 observer, System.IDisposable cancel); // 0x06000DE9
            public virtual System.Void OnNext(Type#3495 value); // 0x06000DEA
            public virtual System.Void OnError(System.Exception error); // 0x06000DEB
            public virtual System.Void OnCompleted(); // 0x06000DEC
        }
    }

    // Token: 0x02000289 | TypeDefIndex: 14275
    internal class SynchronizedObserver`1 : Type#15333
    {
        Type#15334 observer; // 0x040006F8
        Type#41090 gate; // 0x040006F9
        public System.Void .ctor(Type#15333 observer, System.Object gate); // 0x06000DED
        public virtual System.Void OnNext(Type#2644 value); // 0x06000DEE
        public virtual System.Void OnError(System.Exception error); // 0x06000DEF
        public virtual System.Void OnCompleted(); // 0x06000DF0
    }

    // Token: 0x0200028A | TypeDefIndex: 14278
    internal class TakeObservable`1 : Type#19415
    {
        Type#14642 source; // 0x040006FA
        Type#38110 count; // 0x040006FB
        Type#46859 duration; // 0x040006FC
        Type#37015 scheduler; // 0x040006FD
        public System.Void .ctor(Type#14641 source, System.Int32 count); // 0x06000DF1
        public System.Void .ctor(Type#14641 source, System.TimeSpan duration, UniRx.IScheduler scheduler); // 0x06000DF2
        public Type#14641 Combine(System.Int32 count); // 0x06000DF3
        public Type#14641 Combine(System.TimeSpan duration); // 0x06000DF4
        protected virtual System.IDisposable SubscribeCore(Type#15337 observer, System.IDisposable cancel); // 0x06000DF5

        // Token: 0x0200028B | TypeDefIndex: 14276
        private class Take : Type#19574
        {
            Type#38101 rest; // 0x040006FE
            public System.Void .ctor(Type#22381 parent, Type#15497 observer, System.IDisposable cancel); // 0x06000DF6
            public virtual System.Void OnNext(Type#3500 value); // 0x06000DF7
            public virtual System.Void OnError(System.Exception error); // 0x06000DF8
            public virtual System.Void OnCompleted(); // 0x06000DF9
        }

        // Token: 0x0200028C | TypeDefIndex: 14277
        private class Take_ : Type#19575
        {
            Type#22383 parent; // 0x040006FF
            Type#41090 gate; // 0x04000700
            public System.Void .ctor(Type#22382 parent, Type#15498 observer, System.IDisposable cancel); // 0x06000DFA
            public System.IDisposable Run(); // 0x06000DFB
            private System.Void Tick(); // 0x06000DFC
            public virtual System.Void OnNext(Type#3501 value); // 0x06000DFD
            public virtual System.Void OnError(System.Exception error); // 0x06000DFE
            public virtual System.Void OnCompleted(); // 0x06000DFF
        }
    }

    // Token: 0x0200028D | TypeDefIndex: 14281
    internal class TakeLastObservable`1 : Type#19414
    {
        Type#14638 source; // 0x04000701
        Type#38110 count; // 0x04000702
        Type#46859 duration; // 0x04000703
        Type#37014 scheduler; // 0x04000704
        public System.Void .ctor(Type#14637 source, System.Int32 count); // 0x06000E00
        public System.Void .ctor(Type#14637 source, System.TimeSpan duration, UniRx.IScheduler scheduler); // 0x06000E01
        protected virtual System.IDisposable SubscribeCore(Type#15335 observer, System.IDisposable cancel); // 0x06000E02

        // Token: 0x0200028E | TypeDefIndex: 14279
        private class TakeLast : Type#19572
        {
            Type#22377 parent; // 0x04000705
            Type#21473 q; // 0x04000706
            public System.Void .ctor(Type#22376 parent, Type#15493 observer, System.IDisposable cancel); // 0x06000E03
            public System.IDisposable Run(); // 0x06000E04
            public virtual System.Void OnNext(Type#3497 value); // 0x06000E05
            public virtual System.Void OnError(System.Exception error); // 0x06000E06
            public virtual System.Void OnCompleted(); // 0x06000E07
        }

        // Token: 0x0200028F | TypeDefIndex: 14280
        private class TakeLast_ : Type#19573
        {
            Type#31391 startTime; // 0x04000707
            Type#22379 parent; // 0x04000708
            Type#21515 q; // 0x04000709
            public System.Void .ctor(Type#22378 parent, Type#15494 observer, System.IDisposable cancel); // 0x06000E08
            public System.IDisposable Run(); // 0x06000E09
            public virtual System.Void OnNext(Type#3498 value); // 0x06000E0A
            public virtual System.Void OnError(System.Exception error); // 0x06000E0B
            public virtual System.Void OnCompleted(); // 0x06000E0C
            private System.Void Trim(System.TimeSpan now); // 0x06000E0D
        }
    }

    // Token: 0x02000290 | TypeDefIndex: 14284
    internal class TakeUntilObservable`2 : Type#19416
    {
        Type#14644 source; // 0x0400070A
        Type#14825 other; // 0x0400070B
        public System.Void .ctor(Type#14643 source, Type#14824 other); // 0x06000E0E
        protected virtual System.IDisposable SubscribeCore(Type#15338 observer, System.IDisposable cancel); // 0x06000E0F

        // Token: 0x02000291 | TypeDefIndex: 14283
        private class TakeUntil : Type#19576
        {
            Type#22387 parent; // 0x0400070C
            Type#41085 gate; // 0x0400070D
            public System.Void .ctor(Type#22386 parent, Type#15499 observer, System.IDisposable cancel); // 0x06000E10
            public System.IDisposable Run(); // 0x06000E11
            public virtual System.Void OnNext(Type#3502 value); // 0x06000E12
            public virtual System.Void OnError(System.Exception error); // 0x06000E13
            public virtual System.Void OnCompleted(); // 0x06000E14

            // Token: 0x02000292 | TypeDefIndex: 14282
            private class TakeUntilOther : Type#15592
            {
                Type#22385 sourceObserver; // 0x0400070E
                Type#35654 subscription; // 0x0400070F
                public System.Void .ctor(Type#22384 sourceObserver, System.IDisposable subscription); // 0x06000E15
                public virtual System.Void OnNext(Type#4614 value); // 0x06000E16
                public virtual System.Void OnError(System.Exception error); // 0x06000E17
                public virtual System.Void OnCompleted(); // 0x06000E18
            }
        }
    }

    // Token: 0x02000293 | TypeDefIndex: 14287
    internal class TakeWhileObservable`1 : Type#19417
    {
        Type#14646 source; // 0x04000710
        Type#10128 predicate; // 0x04000711
        Type#10820 predicateWithIndex; // 0x04000712
        public System.Void .ctor(Type#14645 source, Type#10127 predicate); // 0x06000E19
        public System.Void .ctor(Type#14645 source, Type#10819 predicateWithIndex); // 0x06000E1A
        protected virtual System.IDisposable SubscribeCore(Type#15339 observer, System.IDisposable cancel); // 0x06000E1B

        // Token: 0x02000294 | TypeDefIndex: 14285
        private class TakeWhile : Type#19577
        {
            Type#22389 parent; // 0x04000713
            public System.Void .ctor(Type#22388 parent, Type#15500 observer, System.IDisposable cancel); // 0x06000E1C
            public System.IDisposable Run(); // 0x06000E1D
            public virtual System.Void OnNext(Type#3503 value); // 0x06000E1E
            public virtual System.Void OnError(System.Exception error); // 0x06000E1F
            public virtual System.Void OnCompleted(); // 0x06000E20
        }

        // Token: 0x02000295 | TypeDefIndex: 14286
        private class TakeWhile_ : Type#19578
        {
            Type#22391 parent; // 0x04000714
            Type#38101 index; // 0x04000715
            public System.Void .ctor(Type#22390 parent, Type#15501 observer, System.IDisposable cancel); // 0x06000E21
            public System.IDisposable Run(); // 0x06000E22
            public virtual System.Void OnNext(Type#3504 value); // 0x06000E23
            public virtual System.Void OnError(System.Exception error); // 0x06000E24
            public virtual System.Void OnCompleted(); // 0x06000E25
        }
    }

    // Token: 0x02000296 | TypeDefIndex: 14290
    internal class ThrottleObservable`1 : Type#19421
    {
        Type#14654 source; // 0x04000716
        Type#46859 dueTime; // 0x04000717
        Type#37014 scheduler; // 0x04000718
        public System.Void .ctor(Type#14653 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000E26
        protected virtual System.IDisposable SubscribeCore(Type#15343 observer, System.IDisposable cancel); // 0x06000E27

        // Token: 0x02000297 | TypeDefIndex: 14289
        private class Throttle : Type#19582
        {
            Type#22777 parent; // 0x04000719
            Type#41090 gate; // 0x0400071A
            Type#3539 latestValue; // 0x0400071B
            Type#28949 hasValue; // 0x0400071C
            Type#44435 cancelable; // 0x0400071D
            Type#48224 id; // 0x0400071E
            public System.Void .ctor(Type#22776 parent, Type#15505 observer, System.IDisposable cancel); // 0x06000E28
            public System.IDisposable Run(); // 0x06000E29
            private System.Void OnNext(System.UInt64 currentid); // 0x06000E2A
            public virtual System.Void OnNext(Type#3538 value); // 0x06000E2B
            public virtual System.Void OnError(System.Exception error); // 0x06000E2C
            public virtual System.Void OnCompleted(); // 0x06000E2D

            // Token: 0x02000298 | TypeDefIndex: 14288
            private sealed class <>c__DisplayClass9_0
            {
                Type#22764 <>4__this; // 0x0400071F
                Type#48226 currentid; // 0x04000720
                public System.Void .ctor(); // 0x06000E2E
                internal System.Void <OnNext>b__0(); // 0x06000E2F
            }
        }
    }

    // Token: 0x02000299 | TypeDefIndex: 14292
    internal class ThrottleFirstObservable`1 : Type#19419
    {
        Type#14650 source; // 0x04000721
        Type#46859 dueTime; // 0x04000722
        Type#37014 scheduler; // 0x04000723
        public System.Void .ctor(Type#14649 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000E30
        protected virtual System.IDisposable SubscribeCore(Type#15341 observer, System.IDisposable cancel); // 0x06000E31

        // Token: 0x0200029A | TypeDefIndex: 14291
        private class ThrottleFirst : Type#19580
        {
            Type#22771 parent; // 0x04000724
            Type#41090 gate; // 0x04000725
            Type#28949 open; // 0x04000726
            Type#44435 cancelable; // 0x04000727
            public System.Void .ctor(Type#22770 parent, Type#15503 observer, System.IDisposable cancel); // 0x06000E32
            public System.IDisposable Run(); // 0x06000E33
            private System.Void OnNext(); // 0x06000E34
            public virtual System.Void OnNext(Type#3535 value); // 0x06000E35
            public virtual System.Void OnError(System.Exception error); // 0x06000E36
            public virtual System.Void OnCompleted(); // 0x06000E37
        }
    }

    // Token: 0x0200029B | TypeDefIndex: 14295
    internal class ThrowObservable`1 : Type#19422
    {
        Type#32789 error; // 0x04000728
        Type#37014 scheduler; // 0x04000729
        public System.Void .ctor(System.Exception error, UniRx.IScheduler scheduler); // 0x06000E38
        protected virtual System.IDisposable SubscribeCore(Type#15344 observer, System.IDisposable cancel); // 0x06000E39

        // Token: 0x0200029C | TypeDefIndex: 14293
        private class Throw : Type#19583
        {
            public System.Void .ctor(Type#15507 observer, System.IDisposable cancel); // 0x06000E3A
            public virtual System.Void OnNext(Type#3543 value); // 0x06000E3B
            public virtual System.Void OnError(System.Exception error); // 0x06000E3C
            public virtual System.Void OnCompleted(); // 0x06000E3D
        }

        // Token: 0x0200029D | TypeDefIndex: 14294
        private sealed class <>c__DisplayClass3_0
        {
            Type#15506 observer; // 0x0400072A
            Type#22781 <>4__this; // 0x0400072B
            public System.Void .ctor(); // 0x06000E3E
            internal System.Void <SubscribeCore>b__0(); // 0x06000E3F
        }
    }

    // Token: 0x0200029E | TypeDefIndex: 14297
    internal class TimeIntervalObservable`1 : Type#19473
    {
        Type#14657 source; // 0x0400072C
        Type#37014 scheduler; // 0x0400072D
        public System.Void .ctor(Type#14656 source, UniRx.IScheduler scheduler); // 0x06000E40
        protected virtual System.IDisposable SubscribeCore(Type#15675 observer, System.IDisposable cancel); // 0x06000E41

        // Token: 0x0200029F | TypeDefIndex: 14296
        private class TimeInterval : Type#19584
        {
            Type#22784 parent; // 0x0400072E
            Type#31391 lastTime; // 0x0400072F
            public System.Void .ctor(Type#22783 parent, Type#15677 observer, System.IDisposable cancel); // 0x06000E42
            public virtual System.Void OnNext(Type#3544 value); // 0x06000E43
            public virtual System.Void OnError(System.Exception error); // 0x06000E44
            public virtual System.Void OnCompleted(); // 0x06000E45
        }
    }

    // Token: 0x020002A0 | TypeDefIndex: 14301
    internal class TimeoutObservable`1 : Type#19424
    {
        Type#14661 source; // 0x04000730
        Type#19223 dueTime; // 0x04000731
        Type#19072 dueTimeDT; // 0x04000732
        Type#37014 scheduler; // 0x04000733
        public System.Void .ctor(Type#14660 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000E46
        public System.Void .ctor(Type#14660 source, System.DateTimeOffset dueTime, UniRx.IScheduler scheduler); // 0x06000E47
        protected virtual System.IDisposable SubscribeCore(Type#15347 observer, System.IDisposable cancel); // 0x06000E48

        // Token: 0x020002A1 | TypeDefIndex: 14299
        private class Timeout : Type#19586
        {
            Type#22801 parent; // 0x04000734
            Type#41090 gate; // 0x04000735
            Type#48224 objectId; // 0x04000736
            Type#28949 isTimeout; // 0x04000737
            Type#44828 sourceSubscription; // 0x04000738
            Type#44435 timerSubscription; // 0x04000739
            public System.Void .ctor(Type#22800 parent, Type#15510 observer, System.IDisposable cancel); // 0x06000E49
            public System.IDisposable Run(); // 0x06000E4A
            private System.IDisposable RunTimer(System.UInt64 timerId); // 0x06000E4B
            public virtual System.Void OnNext(Type#3550 value); // 0x06000E4C
            public virtual System.Void OnError(System.Exception error); // 0x06000E4D
            public virtual System.Void OnCompleted(); // 0x06000E4E

            // Token: 0x020002A2 | TypeDefIndex: 14298
            private sealed class <>c__DisplayClass8_0
            {
                Type#22795 <>4__this; // 0x0400073A
                Type#48226 timerId; // 0x0400073B
                public System.Void .ctor(); // 0x06000E4F
                internal System.Void <RunTimer>b__0(); // 0x06000E50
            }
        }

        // Token: 0x020002A3 | TypeDefIndex: 14300
        private class Timeout_ : Type#19587
        {
            Type#22803 parent; // 0x0400073C
            Type#41090 gate; // 0x0400073D
            Type#28949 isFinished; // 0x0400073E
            Type#44828 sourceSubscription; // 0x0400073F
            Type#35652 timerSubscription; // 0x04000740
            public System.Void .ctor(Type#22802 parent, Type#15511 observer, System.IDisposable cancel); // 0x06000E51
            public System.IDisposable Run(); // 0x06000E52
            private System.Void OnNext(); // 0x06000E53
            public virtual System.Void OnNext(Type#3551 value); // 0x06000E54
            public virtual System.Void OnError(System.Exception error); // 0x06000E55
            public virtual System.Void OnCompleted(); // 0x06000E56
        }
    }

    // Token: 0x020002A4 | TypeDefIndex: 14307
    internal class TimerObservable : Type#19478
    {
        Type#19072 dueTimeA; // 0x04000741
        Type#19223 dueTimeB; // 0x04000742
        Type#19223 period; // 0x04000743
        Type#37014 scheduler; // 0x04000744
        public System.Void .ctor(System.DateTimeOffset dueTime, Type#19221 period, UniRx.IScheduler scheduler); // 0x06000E57
        public System.Void .ctor(System.TimeSpan dueTime, Type#19221 period, UniRx.IScheduler scheduler); // 0x06000E58
        protected virtual System.IDisposable SubscribeCore(Type#15699 observer, System.IDisposable cancel); // 0x06000E59

        // Token: 0x020002A5 | TypeDefIndex: 14302
        private class Timer : Type#19615
        {
            Type#38140 index; // 0x04000745
            public System.Void .ctor(Type#15699 observer, System.IDisposable cancel); // 0x06000E5A
            public System.Void OnNext(); // 0x06000E5B
            public virtual System.Void OnNext(System.Int64 value); // 0x06000E5C
            public virtual System.Void OnError(System.Exception error); // 0x06000E5D
            public virtual System.Void OnCompleted(); // 0x06000E5E
        }

        // Token: 0x020002A6 | TypeDefIndex: 14303
        private sealed class <>c__DisplayClass6_0
        {
            Type#57786 timerObserver; // 0x04000746
            Type#46922 <>4__this; // 0x04000747
            public System.Void .ctor(); // 0x06000E5F
            internal System.Void <SubscribeCore>b__0(); // 0x06000E60
        }

        // Token: 0x020002A7 | TypeDefIndex: 14304
        private sealed class <>c__DisplayClass6_1
        {
            Type#37020 periodicScheduler; // 0x04000748
            Type#57780 CS$<>8__locals1; // 0x04000749
            public System.Void .ctor(); // 0x06000E61
        }

        // Token: 0x020002A8 | TypeDefIndex: 14305
        private sealed class <>c__DisplayClass6_2
        {
            Type#44436 disposable; // 0x0400074A
            Type#57782 CS$<>8__locals2; // 0x0400074B
            public System.Void .ctor(); // 0x06000E62
            internal System.Void <SubscribeCore>b__1(); // 0x06000E63
        }

        // Token: 0x020002A9 | TypeDefIndex: 14306
        private sealed class <>c__DisplayClass6_3
        {
            Type#46857 timeP; // 0x0400074C
            Type#57782 CS$<>8__locals3; // 0x0400074D
            public System.Void .ctor(); // 0x06000E64
            internal System.Void <SubscribeCore>b__2(Type#6823 self); // 0x06000E65
        }
    }

    // Token: 0x020002AA | TypeDefIndex: 14309
    internal class TimestampObservable`1 : Type#19474
    {
        Type#14663 source; // 0x0400074E
        Type#37014 scheduler; // 0x0400074F
        public System.Void .ctor(Type#14662 source, UniRx.IScheduler scheduler); // 0x06000E66
        protected virtual System.IDisposable SubscribeCore(Type#15678 observer, System.IDisposable cancel); // 0x06000E67

        // Token: 0x020002AB | TypeDefIndex: 14308
        private class Timestamp : Type#19588
        {
            Type#22812 parent; // 0x04000750
            public System.Void .ctor(Type#22811 parent, Type#15679 observer, System.IDisposable cancel); // 0x06000E68
            public virtual System.Void OnNext(Type#3553 value); // 0x06000E69
            public virtual System.Void OnError(System.Exception error); // 0x06000E6A
            public virtual System.Void OnCompleted(); // 0x06000E6B
        }
    }

    // Token: 0x020002AC | TypeDefIndex: 14311
    internal class ToArrayObservable`1 : Type#19475
    {
        Type#14665 source; // 0x04000751
        public System.Void .ctor(Type#14664 source); // 0x06000E6C
        protected virtual System.IDisposable SubscribeCore(Type#15680 observer, System.IDisposable cancel); // 0x06000E6D

        // Token: 0x020002AD | TypeDefIndex: 14310
        private class ToArray : Type#19589
        {
            Type#17542 list; // 0x04000752
            public System.Void .ctor(Type#15682 observer, System.IDisposable cancel); // 0x06000E6E
            public virtual System.Void OnNext(Type#3557 value); // 0x06000E6F
            public virtual System.Void OnError(System.Exception error); // 0x06000E70
            public virtual System.Void OnCompleted(); // 0x06000E71
        }
    }

    // Token: 0x020002AE | TypeDefIndex: 14313
    internal class ToListObservable`1 : Type#19467
    {
        Type#14667 source; // 0x04000753
        public System.Void .ctor(Type#14666 source); // 0x06000E72
        protected virtual System.IDisposable SubscribeCore(Type#15652 observer, System.IDisposable cancel); // 0x06000E73

        // Token: 0x020002AF | TypeDefIndex: 14312
        private class ToList : Type#19590
        {
            Type#17543 list; // 0x04000754
            public System.Void .ctor(Type#15663 observer, System.IDisposable cancel); // 0x06000E74
            public virtual System.Void OnNext(Type#3558 value); // 0x06000E75
            public virtual System.Void OnError(System.Exception error); // 0x06000E76
            public virtual System.Void OnCompleted(); // 0x06000E77
        }
    }

    // Token: 0x020002B0 | TypeDefIndex: 14316
    internal class ToObservableObservable`1 : Type#19425
    {
        Type#12037 source; // 0x04000755
        Type#37014 scheduler; // 0x04000756
        public System.Void .ctor(Type#12036 source, UniRx.IScheduler scheduler); // 0x06000E78
        protected virtual System.IDisposable SubscribeCore(Type#15348 observer, System.IDisposable cancel); // 0x06000E79

        // Token: 0x020002B1 | TypeDefIndex: 14315
        private class ToObservable : Type#19591
        {
            Type#22838 parent; // 0x04000757
            public System.Void .ctor(Type#22837 parent, Type#15515 observer, System.IDisposable cancel); // 0x06000E7A
            public System.IDisposable Run(); // 0x06000E7B
            public virtual System.Void OnNext(Type#3559 value); // 0x06000E7C
            public virtual System.Void OnError(System.Exception error); // 0x06000E7D
            public virtual System.Void OnCompleted(); // 0x06000E7E

            // Token: 0x020002B2 | TypeDefIndex: 14314
            private sealed class <>c__DisplayClass2_0
            {
                Type#44829 flag; // 0x04000758
                Type#12685 e; // 0x04000759
                Type#22836 <>4__this; // 0x0400075A
                public System.Void .ctor(); // 0x06000E7F
                internal System.Void <Run>b__0(System.Action self); // 0x06000E80
            }
        }
    }

    // Token: 0x020002B3 | TypeDefIndex: 14317
    internal class Wait`1 : Type#15349
    {
        Type#46861 InfiniteTimeSpan; // 0x0400075B
        Type#14670 source; // 0x0400075C
        Type#46859 timeout; // 0x0400075D
        Type#39694 semaphore; // 0x0400075E
        Type#28949 seenValue; // 0x0400075F
        Type#2786 value; // 0x04000760
        Type#32785 ex; // 0x04000761
        public System.Void .ctor(Type#14669 source, System.TimeSpan timeout); // 0x06000E81
        public Type#2785 Run(); // 0x06000E82
        public virtual System.Void OnNext(Type#2785 value); // 0x06000E83
        public virtual System.Void OnError(System.Exception error); // 0x06000E84
        public virtual System.Void OnCompleted(); // 0x06000E85
        private static System.Void .cctor(); // 0x06000E86
    }

    // Token: 0x020002B4 | TypeDefIndex: 14322
    internal class WhenAllObservable`1 : Type#19476
    {
        Type#25774 sources; // 0x04000762
        Type#12201 sourcesEnumerable; // 0x04000763
        public System.Void .ctor(Type#25773 sources); // 0x06000E87
        public System.Void .ctor(Type#12200 sources); // 0x06000E88
        protected virtual System.IDisposable SubscribeCore(Type#15681 observer, System.IDisposable cancel); // 0x06000E89

        // Token: 0x020002B5 | TypeDefIndex: 14319
        private class WhenAll : Type#19612
        {
            Type#25782 sources; // 0x04000764
            Type#41090 gate; // 0x04000765
            Type#38101 completedCount; // 0x04000766
            Type#38101 length; // 0x04000767
            Type#25695 values; // 0x04000768
            public System.Void .ctor(Type#25781 sources, Type#15683 observer, System.IDisposable cancel); // 0x06000E8A
            public System.IDisposable Run(); // 0x06000E8B
            public virtual System.Void OnNext(Type#25694 value); // 0x06000E8C
            public virtual System.Void OnError(System.Exception error); // 0x06000E8D
            public virtual System.Void OnCompleted(); // 0x06000E8E

            // Token: 0x020002B6 | TypeDefIndex: 14318
            private class WhenAllCollectionObserver : Type#15533
            {
                Type#23781 parent; // 0x04000769
                Type#38110 index; // 0x0400076A
                Type#28949 isCompleted; // 0x0400076B
                public System.Void .ctor(Type#23780 parent, System.Int32 index); // 0x06000E8F
                public virtual System.Void OnNext(Type#3732 value); // 0x06000E90
                public virtual System.Void OnError(System.Exception error); // 0x06000E91
                public virtual System.Void OnCompleted(); // 0x06000E92
            }
        }

        // Token: 0x020002B7 | TypeDefIndex: 14321
        private class WhenAll_ : Type#19613
        {
            Type#13662 sources; // 0x0400076C
            Type#41090 gate; // 0x0400076D
            Type#38101 completedCount; // 0x0400076E
            Type#38101 length; // 0x0400076F
            Type#25697 values; // 0x04000770
            public System.Void .ctor(Type#13661 sources, Type#15684 observer, System.IDisposable cancel); // 0x06000E93
            public System.IDisposable Run(); // 0x06000E94
            public virtual System.Void OnNext(Type#25696 value); // 0x06000E95
            public virtual System.Void OnError(System.Exception error); // 0x06000E96
            public virtual System.Void OnCompleted(); // 0x06000E97

            // Token: 0x020002B8 | TypeDefIndex: 14320
            private class WhenAllCollectionObserver : Type#15534
            {
                Type#23783 parent; // 0x04000771
                Type#38110 index; // 0x04000772
                Type#28949 isCompleted; // 0x04000773
                public System.Void .ctor(Type#23782 parent, System.Int32 index); // 0x06000E98
                public virtual System.Void OnNext(Type#3733 value); // 0x06000E99
                public virtual System.Void OnError(System.Exception error); // 0x06000E9A
                public virtual System.Void OnCompleted(); // 0x06000E9B
            }
        }
    }

    // Token: 0x020002B9 | TypeDefIndex: 14327
    internal class WhenAllObservable : Type#19479
    {
        Type#25784 sources; // 0x04000774
        Type#12209 sourcesEnumerable; // 0x04000775
        public System.Void .ctor(Type#25783 sources); // 0x06000E9C
        public System.Void .ctor(Type#12208 sources); // 0x06000E9D
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000E9E

        // Token: 0x020002BA | TypeDefIndex: 14324
        private class WhenAll : Type#19616
        {
            Type#25784 sources; // 0x04000776
            Type#41090 gate; // 0x04000777
            Type#38101 completedCount; // 0x04000778
            Type#38101 length; // 0x04000779
            public System.Void .ctor(Type#25783 sources, Type#15706 observer, System.IDisposable cancel); // 0x06000E9F
            public System.IDisposable Run(); // 0x06000EA0
            public virtual System.Void OnNext(UniRx.Unit value); // 0x06000EA1
            public virtual System.Void OnError(System.Exception error); // 0x06000EA2
            public virtual System.Void OnCompleted(); // 0x06000EA3

            // Token: 0x020002BB | TypeDefIndex: 14323
            private class WhenAllCollectionObserver : Type#15706
            {
                Type#59052 parent; // 0x0400077A
                Type#28949 isCompleted; // 0x0400077B
                public System.Void .ctor(WhenAll parent); // 0x06000EA4
                public virtual System.Void OnNext(UniRx.Unit value); // 0x06000EA5
                public virtual System.Void OnError(System.Exception error); // 0x06000EA6
                public virtual System.Void OnCompleted(); // 0x06000EA7
            }
        }

        // Token: 0x020002BC | TypeDefIndex: 14326
        private class WhenAll_ : Type#19616
        {
            Type#13664 sources; // 0x0400077C
            Type#41090 gate; // 0x0400077D
            Type#38101 completedCount; // 0x0400077E
            Type#38101 length; // 0x0400077F
            public System.Void .ctor(Type#13663 sources, Type#15706 observer, System.IDisposable cancel); // 0x06000EA8
            public System.IDisposable Run(); // 0x06000EA9
            public virtual System.Void OnNext(UniRx.Unit value); // 0x06000EAA
            public virtual System.Void OnError(System.Exception error); // 0x06000EAB
            public virtual System.Void OnCompleted(); // 0x06000EAC

            // Token: 0x020002BD | TypeDefIndex: 14325
            private class WhenAllCollectionObserver : Type#15706
            {
                Type#59054 parent; // 0x04000780
                Type#28949 isCompleted; // 0x04000781
                public System.Void .ctor(WhenAll_ parent); // 0x06000EAD
                public virtual System.Void OnNext(UniRx.Unit value); // 0x06000EAE
                public virtual System.Void OnError(System.Exception error); // 0x06000EAF
                public virtual System.Void OnCompleted(); // 0x06000EB0
            }
        }
    }

    // Token: 0x020002BE | TypeDefIndex: 14331
    internal class WhereObservable`1 : Type#19426
    {
        Type#14673 source; // 0x04000782
        Type#10134 predicate; // 0x04000783
        Type#10822 predicateWithIndex; // 0x04000784
        public System.Void .ctor(Type#14672 source, Type#10133 predicate); // 0x06000EB1
        public System.Void .ctor(Type#14672 source, Type#10821 predicateWithIndex); // 0x06000EB2
        public Type#14672 CombinePredicate(Type#10133 combinePredicate); // 0x06000EB3
        public Type#14459 CombineSelector(Type#10132 selector); // 0x06000EB4
        protected virtual System.IDisposable SubscribeCore(Type#15350 observer, System.IDisposable cancel); // 0x06000EB5

        // Token: 0x020002BF | TypeDefIndex: 14328
        private class Where : Type#19592
        {
            Type#23786 parent; // 0x04000785
            public System.Void .ctor(Type#23785 parent, Type#15517 observer, System.IDisposable cancel); // 0x06000EB6
            public virtual System.Void OnNext(Type#3628 value); // 0x06000EB7
            public virtual System.Void OnError(System.Exception error); // 0x06000EB8
            public virtual System.Void OnCompleted(); // 0x06000EB9
        }

        // Token: 0x020002C0 | TypeDefIndex: 14329
        private class Where_ : Type#19593
        {
            Type#23788 parent; // 0x04000786
            Type#38101 index; // 0x04000787
            public System.Void .ctor(Type#23787 parent, Type#15518 observer, System.IDisposable cancel); // 0x06000EBA
            public virtual System.Void OnNext(Type#3629 value); // 0x06000EBB
            public virtual System.Void OnError(System.Exception error); // 0x06000EBC
            public virtual System.Void OnCompleted(); // 0x06000EBD
        }

        // Token: 0x020002C1 | TypeDefIndex: 14330
        private sealed class <>c__DisplayClass5_0
        {
            Type#23784 <>4__this; // 0x04000788
            Type#10193 combinePredicate; // 0x04000789
            public System.Void .ctor(); // 0x06000EBE
            internal System.Boolean <CombinePredicate>b__0(Type#3627 x); // 0x06000EBF
        }
    }

    // Token: 0x020002C2 | TypeDefIndex: 14333
    internal class WhereSelectObservable`2 : Type#19438
    {
        Type#14677 source; // 0x0400078A
        Type#10140 predicate; // 0x0400078B
        Type#10138 selector; // 0x0400078C
        public System.Void .ctor(Type#14676 source, Type#10139 predicate, Type#10137 selector); // 0x06000EC0
        protected virtual System.IDisposable SubscribeCore(Type#15558 observer, System.IDisposable cancel); // 0x06000EC1

        // Token: 0x020002C3 | TypeDefIndex: 14332
        private class WhereSelect : Type#19594
        {
            Type#23792 parent; // 0x0400078D
            public System.Void .ctor(Type#23791 parent, Type#15583 observer, System.IDisposable cancel); // 0x06000EC2
            public virtual System.Void OnNext(Type#3631 value); // 0x06000EC3
            public virtual System.Void OnError(System.Exception error); // 0x06000EC4
            public virtual System.Void OnCompleted(); // 0x06000EC5
        }
    }

    // Token: 0x020002C4 | TypeDefIndex: 14337
    internal class WithLatestFromObservable`3 : Type#19442
    {
        Type#14679 left; // 0x0400078E
        Type#14828 right; // 0x0400078F
        Type#10824 selector; // 0x04000790
        public System.Void .ctor(Type#14678 left, Type#14827 right, Type#10823 selector); // 0x06000EC6
        protected virtual System.IDisposable SubscribeCore(Type#15599 observer, System.IDisposable cancel); // 0x06000EC7

        // Token: 0x020002C5 | TypeDefIndex: 14336
        private class WithLatestFrom : Type#19602
        {
            Type#23805 parent; // 0x04000791
            Type#41090 gate; // 0x04000792
            Type#28949 hasLatest; // 0x04000793
            Type#4570 latestValue; // 0x04000794
            public System.Void .ctor(Type#23804 parent, Type#15608 observer, System.IDisposable cancel); // 0x06000EC8
            public System.IDisposable Run(); // 0x06000EC9
            public virtual System.Void OnNext(Type#4920 value); // 0x06000ECA
            public virtual System.Void OnError(System.Exception error); // 0x06000ECB
            public virtual System.Void OnCompleted(); // 0x06000ECC

            // Token: 0x020002C6 | TypeDefIndex: 14334
            private class LeftObserver : Type#15535
            {
                Type#23801 parent; // 0x04000795
                public System.Void .ctor(Type#23800 parent); // 0x06000ECD
                public virtual System.Void OnNext(Type#3734 value); // 0x06000ECE
                public virtual System.Void OnError(System.Exception error); // 0x06000ECF
                public virtual System.Void OnCompleted(); // 0x06000ED0
            }

            // Token: 0x020002C7 | TypeDefIndex: 14335
            private class RightObserver : Type#15593
            {
                Type#23803 parent; // 0x04000796
                Type#35654 selfSubscription; // 0x04000797
                public System.Void .ctor(Type#23802 parent, System.IDisposable subscription); // 0x06000ED1
                public virtual System.Void OnNext(Type#4616 value); // 0x06000ED2
                public virtual System.Void OnError(System.Exception error); // 0x06000ED3
                public virtual System.Void OnCompleted(); // 0x06000ED4
            }
        }
    }

    // Token: 0x020002C8 | TypeDefIndex: 14338
    public sealed class ZipFunc`4 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000ED5
        public virtual Type#5078 Invoke(Type#2801 arg1, Type#4345 arg2, Type#4859 arg3); // 0x06000ED6
        public virtual System.IAsyncResult BeginInvoke(Type#2801 arg1, Type#4345 arg2, Type#4859 arg3, System.AsyncCallback callback, System.Object object); // 0x06000ED7
        public virtual Type#5078 EndInvoke(System.IAsyncResult result); // 0x06000ED8
    }

    // Token: 0x020002C9 | TypeDefIndex: 14339
    public sealed class ZipFunc`5 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000ED9
        public virtual Type#5219 Invoke(Type#2802 arg1, Type#4346 arg2, Type#4860 arg3, Type#5079 arg4); // 0x06000EDA
        public virtual System.IAsyncResult BeginInvoke(Type#2802 arg1, Type#4346 arg2, Type#4860 arg3, Type#5079 arg4, System.AsyncCallback callback, System.Object object); // 0x06000EDB
        public virtual Type#5219 EndInvoke(System.IAsyncResult result); // 0x06000EDC
    }

    // Token: 0x020002CA | TypeDefIndex: 14340
    public sealed class ZipFunc`6 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000EDD
        public virtual Type#5332 Invoke(Type#2803 arg1, Type#4347 arg2, Type#4861 arg3, Type#5080 arg4, Type#5220 arg5); // 0x06000EDE
        public virtual System.IAsyncResult BeginInvoke(Type#2803 arg1, Type#4347 arg2, Type#4861 arg3, Type#5080 arg4, Type#5220 arg5, System.AsyncCallback callback, System.Object object); // 0x06000EDF
        public virtual Type#5332 EndInvoke(System.IAsyncResult result); // 0x06000EE0
    }

    // Token: 0x020002CB | TypeDefIndex: 14341
    public sealed class ZipFunc`7 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000EE1
        public virtual Type#5425 Invoke(Type#2804 arg1, Type#4348 arg2, Type#4862 arg3, Type#5081 arg4, Type#5221 arg5, Type#5333 arg6); // 0x06000EE2
        public virtual System.IAsyncResult BeginInvoke(Type#2804 arg1, Type#4348 arg2, Type#4862 arg3, Type#5081 arg4, Type#5221 arg5, Type#5333 arg6, System.AsyncCallback callback, System.Object object); // 0x06000EE3
        public virtual Type#5425 EndInvoke(System.IAsyncResult result); // 0x06000EE4
    }

    // Token: 0x020002CC | TypeDefIndex: 14342
    public sealed class ZipFunc`8 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000EE5
        public virtual Type#5499 Invoke(Type#2805 arg1, Type#4349 arg2, Type#4863 arg3, Type#5082 arg4, Type#5222 arg5, Type#5334 arg6, Type#5426 arg7); // 0x06000EE6
        public virtual System.IAsyncResult BeginInvoke(Type#2805 arg1, Type#4349 arg2, Type#4863 arg3, Type#5082 arg4, Type#5222 arg5, Type#5334 arg6, Type#5426 arg7, System.AsyncCallback callback, System.Object object); // 0x06000EE7
        public virtual Type#5499 EndInvoke(System.IAsyncResult result); // 0x06000EE8
    }

    // Token: 0x020002CD | TypeDefIndex: 14346
    internal class ZipObservable`3 : Type#19444
    {
        Type#14695 left; // 0x04000798
        Type#14842 right; // 0x04000799
        Type#10828 selector; // 0x0400079A
        public System.Void .ctor(Type#14694 left, Type#14841 right, Type#10827 selector); // 0x06000EE9
        protected virtual System.IDisposable SubscribeCore(Type#15601 observer, System.IDisposable cancel); // 0x06000EEA

        // Token: 0x020002CE | TypeDefIndex: 14345
        private class Zip : Type#19604
        {
            Type#23908 parent; // 0x0400079B
            Type#41090 gate; // 0x0400079C
            Type#21475 leftQ; // 0x0400079D
            Type#28949 leftCompleted; // 0x0400079E
            Type#21485 rightQ; // 0x0400079F
            Type#28949 rightCompleted; // 0x040007A0
            public System.Void .ctor(Type#23907 parent, Type#15610 observer, System.IDisposable cancel); // 0x06000EEB
            public System.IDisposable Run(); // 0x06000EEC
            private System.Void Dequeue(); // 0x06000EED
            public virtual System.Void OnNext(Type#4927 value); // 0x06000EEE
            public virtual System.Void OnError(System.Exception error); // 0x06000EEF
            public virtual System.Void OnCompleted(); // 0x06000EF0
            private System.Void <Run>b__7_0(); // 0x06000EF1

            // Token: 0x020002CF | TypeDefIndex: 14343
            private class LeftZipObserver : Type#15539
            {
                Type#23827 parent; // 0x040007A1
                public System.Void .ctor(Type#23826 parent); // 0x06000EF2
                public virtual System.Void OnNext(Type#3741 value); // 0x06000EF3
                public virtual System.Void OnError(System.Exception ex); // 0x06000EF4
                public virtual System.Void OnCompleted(); // 0x06000EF5
            }

            // Token: 0x020002D0 | TypeDefIndex: 14344
            private class RightZipObserver : Type#15595
            {
                Type#23829 parent; // 0x040007A2
                public System.Void .ctor(Type#23828 parent); // 0x06000EF6
                public virtual System.Void OnNext(Type#4620 value); // 0x06000EF7
                public virtual System.Void OnError(System.Exception ex); // 0x06000EF8
                public virtual System.Void OnCompleted(); // 0x06000EF9
            }
        }
    }

    // Token: 0x020002D1 | TypeDefIndex: 14349
    internal class ZipObservable`1 : Type#19469
    {
        Type#25778 sources; // 0x040007A3
        public System.Void .ctor(Type#25777 sources); // 0x06000EFA
        protected virtual System.IDisposable SubscribeCore(Type#15654 observer, System.IDisposable cancel); // 0x06000EFB

        // Token: 0x020002D2 | TypeDefIndex: 14348
        private class Zip : Type#19607
        {
            Type#23906 parent; // 0x040007A4
            Type#41090 gate; // 0x040007A5
            Type#25834 queues; // 0x040007A6
            Type#25945 isDone; // 0x040007A7
            Type#38101 length; // 0x040007A8
            public System.Void .ctor(Type#23905 parent, Type#15665 observer, System.IDisposable cancel); // 0x06000EFC
            public System.IDisposable Run(); // 0x06000EFD
            private System.Void Dequeue(System.Int32 index); // 0x06000EFE
            public virtual System.Void OnNext(Type#13637 value); // 0x06000EFF
            public virtual System.Void OnError(System.Exception error); // 0x06000F00
            public virtual System.Void OnCompleted(); // 0x06000F01
            private System.Void <Run>b__6_0(); // 0x06000F02

            // Token: 0x020002D3 | TypeDefIndex: 14347
            private class ZipObserver : Type#15538
            {
                Type#23825 parent; // 0x040007A9
                Type#38110 index; // 0x040007AA
                public System.Void .ctor(Type#23824 parent, System.Int32 index); // 0x06000F03
                public virtual System.Void OnNext(Type#3740 value); // 0x06000F04
                public virtual System.Void OnError(System.Exception ex); // 0x06000F05
                public virtual System.Void OnCompleted(); // 0x06000F06
            }
        }
    }

    // Token: 0x020002D4 | TypeDefIndex: 14351
    internal class ZipObservable`4 : Type#19447
    {
        Type#14697 source1; // 0x040007AB
        Type#14844 source2; // 0x040007AC
        Type#14917 source3; // 0x040007AD
        Type#23832 resultSelector; // 0x040007AE
        public System.Void .ctor(Type#14696 source1, Type#14843 source2, Type#14916 source3, Type#23831 resultSelector); // 0x06000F07
        protected virtual System.IDisposable SubscribeCore(Type#15613 observer, System.IDisposable cancel); // 0x06000F08

        // Token: 0x020002D5 | TypeDefIndex: 14350
        private class Zip : Type#18996
        {
            Type#23910 parent; // 0x040007AF
            Type#41090 gate; // 0x040007B0
            Type#21476 q1; // 0x040007B1
            Type#21486 q2; // 0x040007B2
            Type#21491 q3; // 0x040007B3
            public System.Void .ctor(Type#23909 parent, Type#15616 observer, System.IDisposable cancel); // 0x06000F09
            public System.IDisposable Run(); // 0x06000F0A
            public virtual Type#5115 GetResult(); // 0x06000F0B
            public virtual System.Void OnNext(Type#5115 value); // 0x06000F0C
            public virtual System.Void OnError(System.Exception error); // 0x06000F0D
            public virtual System.Void OnCompleted(); // 0x06000F0E
            private System.Void <Run>b__6_0(); // 0x06000F0F
        }
    }

    // Token: 0x020002D6 | TypeDefIndex: 14353
    internal class ZipObservable`5 : Type#19450
    {
        Type#14699 source1; // 0x040007B4
        Type#14846 source2; // 0x040007B5
        Type#14919 source3; // 0x040007B6
        Type#14962 source4; // 0x040007B7
        Type#23835 resultSelector; // 0x040007B8
        public System.Void .ctor(Type#14698 source1, Type#14845 source2, Type#14918 source3, Type#14961 source4, Type#23834 resultSelector); // 0x06000F10
        protected virtual System.IDisposable SubscribeCore(Type#15619 observer, System.IDisposable cancel); // 0x06000F11

        // Token: 0x020002D7 | TypeDefIndex: 14352
        private class Zip : Type#18997
        {
            Type#23912 parent; // 0x040007B9
            Type#41090 gate; // 0x040007BA
            Type#21477 q1; // 0x040007BB
            Type#21487 q2; // 0x040007BC
            Type#21492 q3; // 0x040007BD
            Type#21496 q4; // 0x040007BE
            public System.Void .ctor(Type#23911 parent, Type#15622 observer, System.IDisposable cancel); // 0x06000F12
            public System.IDisposable Run(); // 0x06000F13
            public virtual Type#5244 GetResult(); // 0x06000F14
            public virtual System.Void OnNext(Type#5244 value); // 0x06000F15
            public virtual System.Void OnError(System.Exception error); // 0x06000F16
            public virtual System.Void OnCompleted(); // 0x06000F17
            private System.Void <Run>b__7_0(); // 0x06000F18
        }
    }

    // Token: 0x020002D8 | TypeDefIndex: 14355
    internal class ZipObservable`6 : Type#19453
    {
        Type#14701 source1; // 0x040007BF
        Type#14848 source2; // 0x040007C0
        Type#14921 source3; // 0x040007C1
        Type#14964 source4; // 0x040007C2
        Type#14997 source5; // 0x040007C3
        Type#23838 resultSelector; // 0x040007C4
        public System.Void .ctor(Type#14700 source1, Type#14847 source2, Type#14920 source3, Type#14963 source4, Type#14996 source5, Type#23837 resultSelector); // 0x06000F19
        protected virtual System.IDisposable SubscribeCore(Type#15625 observer, System.IDisposable cancel); // 0x06000F1A

        // Token: 0x020002D9 | TypeDefIndex: 14354
        private class Zip : Type#18998
        {
            Type#23914 parent; // 0x040007C5
            Type#41090 gate; // 0x040007C6
            Type#21478 q1; // 0x040007C7
            Type#21488 q2; // 0x040007C8
            Type#21493 q3; // 0x040007C9
            Type#21497 q4; // 0x040007CA
            Type#21500 q5; // 0x040007CB
            public System.Void .ctor(Type#23913 parent, Type#15628 observer, System.IDisposable cancel); // 0x06000F1B
            public System.IDisposable Run(); // 0x06000F1C
            public virtual Type#5350 GetResult(); // 0x06000F1D
            public virtual System.Void OnNext(Type#5350 value); // 0x06000F1E
            public virtual System.Void OnError(System.Exception error); // 0x06000F1F
            public virtual System.Void OnCompleted(); // 0x06000F20
            private System.Void <Run>b__8_0(); // 0x06000F21
        }
    }

    // Token: 0x020002DA | TypeDefIndex: 14357
    internal class ZipObservable`7 : Type#19456
    {
        Type#14703 source1; // 0x040007CC
        Type#14850 source2; // 0x040007CD
        Type#14923 source3; // 0x040007CE
        Type#14966 source4; // 0x040007CF
        Type#14999 source5; // 0x040007D0
        Type#15023 source6; // 0x040007D1
        Type#23841 resultSelector; // 0x040007D2
        public System.Void .ctor(Type#14702 source1, Type#14849 source2, Type#14922 source3, Type#14965 source4, Type#14998 source5, Type#15022 source6, Type#23840 resultSelector); // 0x06000F22
        protected virtual System.IDisposable SubscribeCore(Type#15631 observer, System.IDisposable cancel); // 0x06000F23

        // Token: 0x020002DB | TypeDefIndex: 14356
        private class Zip : Type#18999
        {
            Type#23916 parent; // 0x040007D3
            Type#41090 gate; // 0x040007D4
            Type#21479 q1; // 0x040007D5
            Type#21489 q2; // 0x040007D6
            Type#21494 q3; // 0x040007D7
            Type#21498 q4; // 0x040007D8
            Type#21501 q5; // 0x040007D9
            Type#21503 q6; // 0x040007DA
            public System.Void .ctor(Type#23915 parent, Type#15634 observer, System.IDisposable cancel); // 0x06000F24
            public System.IDisposable Run(); // 0x06000F25
            public virtual Type#5437 GetResult(); // 0x06000F26
            public virtual System.Void OnNext(Type#5437 value); // 0x06000F27
            public virtual System.Void OnError(System.Exception error); // 0x06000F28
            public virtual System.Void OnCompleted(); // 0x06000F29
            private System.Void <Run>b__9_0(); // 0x06000F2A
        }
    }

    // Token: 0x020002DC | TypeDefIndex: 14359
    internal class ZipObservable`8 : Type#19459
    {
        Type#14705 source1; // 0x040007DB
        Type#14852 source2; // 0x040007DC
        Type#14925 source3; // 0x040007DD
        Type#14968 source4; // 0x040007DE
        Type#15001 source5; // 0x040007DF
        Type#15025 source6; // 0x040007E0
        Type#15040 source7; // 0x040007E1
        Type#23844 resultSelector; // 0x040007E2
        public System.Void .ctor(Type#14704 source1, Type#14851 source2, Type#14924 source3, Type#14967 source4, Type#15000 source5, Type#15024 source6, Type#15039 source7, Type#23843 resultSelector); // 0x06000F2B
        protected virtual System.IDisposable SubscribeCore(Type#15637 observer, System.IDisposable cancel); // 0x06000F2C

        // Token: 0x020002DD | TypeDefIndex: 14358
        private class Zip : Type#19000
        {
            Type#23918 parent; // 0x040007E3
            Type#41090 gate; // 0x040007E4
            Type#21480 q1; // 0x040007E5
            Type#21490 q2; // 0x040007E6
            Type#21495 q3; // 0x040007E7
            Type#21499 q4; // 0x040007E8
            Type#21502 q5; // 0x040007E9
            Type#21504 q6; // 0x040007EA
            Type#21505 q7; // 0x040007EB
            public System.Void .ctor(Type#23917 parent, Type#15640 observer, System.IDisposable cancel); // 0x06000F2D
            public System.IDisposable Run(); // 0x06000F2E
            public virtual Type#5505 GetResult(); // 0x06000F2F
            public virtual System.Void OnNext(Type#5505 value); // 0x06000F30
            public virtual System.Void OnError(System.Exception error); // 0x06000F31
            public virtual System.Void OnCompleted(); // 0x06000F32
            private System.Void <Run>b__10_0(); // 0x06000F33
        }
    }

    // Token: 0x020002DE | TypeDefIndex: 14360
    internal interface IZipObservable
    {
        System.Void Dequeue(System.Int32 index); // 0x06000F34
        System.Void Fail(System.Exception error); // 0x06000F35
        System.Void Done(System.Int32 index); // 0x06000F36
    }

    // Token: 0x020002DF | TypeDefIndex: 14361
    internal abstract class NthZipObserverBase`1 : Type#19482, UniRx.Operators.IZipObservable
    {
        Type#26247 queues; // 0x040007EC
        Type#25945 isDone; // 0x040007ED
        Type#38101 length; // 0x040007EE
        public System.Void .ctor(Type#15299 observer, System.IDisposable cancel); // 0x06000F37
        protected System.Void SetQueue(Type#26246 queues); // 0x06000F38
        public abstract Type#2452 GetResult(); // 0x06000F39
        public virtual System.Void Dequeue(System.Int32 index); // 0x06000F3A
        public virtual System.Void Done(System.Int32 index); // 0x06000F3B
        public virtual System.Void Fail(System.Exception error); // 0x06000F3C
    }

    // Token: 0x020002E0 | TypeDefIndex: 14362
    internal class ZipObserver`1 : Type#15353
    {
        Type#41090 gate; // 0x040007EF
        Type#37573 parent; // 0x040007F0
        Type#38110 index; // 0x040007F1
        Type#21467 queue; // 0x040007F2
        public System.Void .ctor(System.Object gate, UniRx.Operators.IZipObservable parent, System.Int32 index, Type#21466 queue); // 0x06000F3D
        public virtual System.Void OnNext(Type#2827 value); // 0x06000F3E
        public virtual System.Void OnError(System.Exception error); // 0x06000F3F
        public virtual System.Void OnCompleted(); // 0x06000F40
    }

    // Token: 0x020002E1 | TypeDefIndex: 14363
    public sealed class ZipLatestFunc`4 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000F41
        public virtual Type#5083 Invoke(Type#2806 arg1, Type#4350 arg2, Type#4864 arg3); // 0x06000F42
        public virtual System.IAsyncResult BeginInvoke(Type#2806 arg1, Type#4350 arg2, Type#4864 arg3, System.AsyncCallback callback, System.Object object); // 0x06000F43
        public virtual Type#5083 EndInvoke(System.IAsyncResult result); // 0x06000F44
    }

    // Token: 0x020002E2 | TypeDefIndex: 14364
    public sealed class ZipLatestFunc`5 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000F45
        public virtual Type#5223 Invoke(Type#2807 arg1, Type#4351 arg2, Type#4865 arg3, Type#5084 arg4); // 0x06000F46
        public virtual System.IAsyncResult BeginInvoke(Type#2807 arg1, Type#4351 arg2, Type#4865 arg3, Type#5084 arg4, System.AsyncCallback callback, System.Object object); // 0x06000F47
        public virtual Type#5223 EndInvoke(System.IAsyncResult result); // 0x06000F48
    }

    // Token: 0x020002E3 | TypeDefIndex: 14365
    public sealed class ZipLatestFunc`6 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000F49
        public virtual Type#5335 Invoke(Type#2808 arg1, Type#4352 arg2, Type#4866 arg3, Type#5085 arg4, Type#5224 arg5); // 0x06000F4A
        public virtual System.IAsyncResult BeginInvoke(Type#2808 arg1, Type#4352 arg2, Type#4866 arg3, Type#5085 arg4, Type#5224 arg5, System.AsyncCallback callback, System.Object object); // 0x06000F4B
        public virtual Type#5335 EndInvoke(System.IAsyncResult result); // 0x06000F4C
    }

    // Token: 0x020002E4 | TypeDefIndex: 14366
    public sealed class ZipLatestFunc`7 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000F4D
        public virtual Type#5427 Invoke(Type#2809 arg1, Type#4353 arg2, Type#4867 arg3, Type#5086 arg4, Type#5225 arg5, Type#5336 arg6); // 0x06000F4E
        public virtual System.IAsyncResult BeginInvoke(Type#2809 arg1, Type#4353 arg2, Type#4867 arg3, Type#5086 arg4, Type#5225 arg5, Type#5336 arg6, System.AsyncCallback callback, System.Object object); // 0x06000F4F
        public virtual Type#5427 EndInvoke(System.IAsyncResult result); // 0x06000F50
    }

    // Token: 0x020002E5 | TypeDefIndex: 14367
    public sealed class ZipLatestFunc`8 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000F51
        public virtual Type#5500 Invoke(Type#2810 arg1, Type#4354 arg2, Type#4868 arg3, Type#5087 arg4, Type#5226 arg5, Type#5337 arg6, Type#5428 arg7); // 0x06000F52
        public virtual System.IAsyncResult BeginInvoke(Type#2810 arg1, Type#4354 arg2, Type#4868 arg3, Type#5087 arg4, Type#5226 arg5, Type#5337 arg6, Type#5428 arg7, System.AsyncCallback callback, System.Object object); // 0x06000F53
        public virtual Type#5500 EndInvoke(System.IAsyncResult result); // 0x06000F54
    }

    // Token: 0x020002E6 | TypeDefIndex: 14371
    internal class ZipLatestObservable`3 : Type#19443
    {
        Type#14682 left; // 0x040007F3
        Type#14830 right; // 0x040007F4
        Type#10826 selector; // 0x040007F5
        public System.Void .ctor(Type#14681 left, Type#14829 right, Type#10825 selector); // 0x06000F55
        protected virtual System.IDisposable SubscribeCore(Type#15600 observer, System.IDisposable cancel); // 0x06000F56

        // Token: 0x020002E7 | TypeDefIndex: 14370
        private class ZipLatest : Type#19603
        {
            Type#23869 parent; // 0x040007F6
            Type#41090 gate; // 0x040007F7
            Type#3641 leftValue; // 0x040007F8
            Type#28949 leftStarted; // 0x040007F9
            Type#28949 leftCompleted; // 0x040007FA
            Type#4574 rightValue; // 0x040007FB
            Type#28949 rightStarted; // 0x040007FC
            Type#28949 rightCompleted; // 0x040007FD
            public System.Void .ctor(Type#23868 parent, Type#15609 observer, System.IDisposable cancel); // 0x06000F57
            public System.IDisposable Run(); // 0x06000F58
            public System.Void Publish(); // 0x06000F59
            public virtual System.Void OnNext(Type#4921 value); // 0x06000F5A
            public virtual System.Void OnError(System.Exception error); // 0x06000F5B
            public virtual System.Void OnCompleted(); // 0x06000F5C

            // Token: 0x020002E8 | TypeDefIndex: 14368
            private class LeftObserver : Type#15537
            {
                Type#23848 parent; // 0x040007FE
                public System.Void .ctor(Type#23847 parent); // 0x06000F5D
                public virtual System.Void OnNext(Type#3738 value); // 0x06000F5E
                public virtual System.Void OnError(System.Exception error); // 0x06000F5F
                public virtual System.Void OnCompleted(); // 0x06000F60
            }

            // Token: 0x020002E9 | TypeDefIndex: 14369
            private class RightObserver : Type#15594
            {
                Type#23850 parent; // 0x040007FF
                public System.Void .ctor(Type#23849 parent); // 0x06000F61
                public virtual System.Void OnNext(Type#4618 value); // 0x06000F62
                public virtual System.Void OnError(System.Exception error); // 0x06000F63
                public virtual System.Void OnCompleted(); // 0x06000F64
            }
        }
    }

    // Token: 0x020002EA | TypeDefIndex: 14374
    internal class ZipLatestObservable`1 : Type#19468
    {
        Type#25776 sources; // 0x04000800
        public System.Void .ctor(Type#25775 sources); // 0x06000F65
        protected virtual System.IDisposable SubscribeCore(Type#15653 observer, System.IDisposable cancel); // 0x06000F66

        // Token: 0x020002EB | TypeDefIndex: 14373
        private class ZipLatest : Type#19606
        {
            Type#23867 parent; // 0x04000801
            Type#41090 gate; // 0x04000802
            Type#38101 length; // 0x04000803
            Type#25698 values; // 0x04000804
            Type#25945 isStarted; // 0x04000805
            Type#25945 isCompleted; // 0x04000806
            public System.Void .ctor(Type#23866 parent, Type#15664 observer, System.IDisposable cancel); // 0x06000F67
            public System.IDisposable Run(); // 0x06000F68
            private System.Void Publish(System.Int32 index); // 0x06000F69
            public virtual System.Void OnNext(Type#13636 value); // 0x06000F6A
            public virtual System.Void OnError(System.Exception error); // 0x06000F6B
            public virtual System.Void OnCompleted(); // 0x06000F6C

            // Token: 0x020002EC | TypeDefIndex: 14372
            private class ZipLatestObserver : Type#15536
            {
                Type#23846 parent; // 0x04000807
                Type#38110 index; // 0x04000808
                public System.Void .ctor(Type#23845 parent, System.Int32 index); // 0x06000F6D
                public virtual System.Void OnNext(Type#3737 value); // 0x06000F6E
                public virtual System.Void OnError(System.Exception ex); // 0x06000F6F
                public virtual System.Void OnCompleted(); // 0x06000F70
            }
        }
    }

    // Token: 0x020002ED | TypeDefIndex: 14376
    internal class ZipLatestObservable`4 : Type#19446
    {
        Type#14684 source1; // 0x04000809
        Type#14832 source2; // 0x0400080A
        Type#14906 source3; // 0x0400080B
        Type#23853 resultSelector; // 0x0400080C
        public System.Void .ctor(Type#14683 source1, Type#14831 source2, Type#14905 source3, Type#23852 resultSelector); // 0x06000F71
        protected virtual System.IDisposable SubscribeCore(Type#15612 observer, System.IDisposable cancel); // 0x06000F72

        // Token: 0x020002EE | TypeDefIndex: 14375
        private class ZipLatest : Type#18991
        {
            Type#23871 parent; // 0x0400080D
            Type#41090 gate; // 0x0400080E
            Type#23880 c1; // 0x0400080F
            Type#23885 c2; // 0x04000810
            Type#23890 c3; // 0x04000811
            public System.Void .ctor(System.Int32 length, Type#23870 parent, Type#15615 observer, System.IDisposable cancel); // 0x06000F73
            public System.IDisposable Run(); // 0x06000F74
            public virtual Type#5110 GetResult(); // 0x06000F75
            public virtual System.Void OnNext(Type#5110 value); // 0x06000F76
            public virtual System.Void OnError(System.Exception error); // 0x06000F77
            public virtual System.Void OnCompleted(); // 0x06000F78
        }
    }

    // Token: 0x020002EF | TypeDefIndex: 14378
    internal class ZipLatestObservable`5 : Type#19449
    {
        Type#14686 source1; // 0x04000812
        Type#14834 source2; // 0x04000813
        Type#14908 source3; // 0x04000814
        Type#14953 source4; // 0x04000815
        Type#23856 resultSelector; // 0x04000816
        public System.Void .ctor(Type#14685 source1, Type#14833 source2, Type#14907 source3, Type#14952 source4, Type#23855 resultSelector); // 0x06000F79
        protected virtual System.IDisposable SubscribeCore(Type#15618 observer, System.IDisposable cancel); // 0x06000F7A

        // Token: 0x020002F0 | TypeDefIndex: 14377
        private class ZipLatest : Type#18992
        {
            Type#23873 parent; // 0x04000817
            Type#41090 gate; // 0x04000818
            Type#23881 c1; // 0x04000819
            Type#23886 c2; // 0x0400081A
            Type#23891 c3; // 0x0400081B
            Type#23895 c4; // 0x0400081C
            public System.Void .ctor(System.Int32 length, Type#23872 parent, Type#15621 observer, System.IDisposable cancel); // 0x06000F7B
            public System.IDisposable Run(); // 0x06000F7C
            public virtual Type#5240 GetResult(); // 0x06000F7D
            public virtual System.Void OnNext(Type#5240 value); // 0x06000F7E
            public virtual System.Void OnError(System.Exception error); // 0x06000F7F
            public virtual System.Void OnCompleted(); // 0x06000F80
        }
    }

    // Token: 0x020002F1 | TypeDefIndex: 14380
    internal class ZipLatestObservable`6 : Type#19452
    {
        Type#14688 source1; // 0x0400081D
        Type#14836 source2; // 0x0400081E
        Type#14910 source3; // 0x0400081F
        Type#14955 source4; // 0x04000820
        Type#14990 source5; // 0x04000821
        Type#23859 resultSelector; // 0x04000822
        public System.Void .ctor(Type#14687 source1, Type#14835 source2, Type#14909 source3, Type#14954 source4, Type#14989 source5, Type#23858 resultSelector); // 0x06000F81
        protected virtual System.IDisposable SubscribeCore(Type#15624 observer, System.IDisposable cancel); // 0x06000F82

        // Token: 0x020002F2 | TypeDefIndex: 14379
        private class ZipLatest : Type#18993
        {
            Type#23875 parent; // 0x04000823
            Type#41090 gate; // 0x04000824
            Type#23882 c1; // 0x04000825
            Type#23887 c2; // 0x04000826
            Type#23892 c3; // 0x04000827
            Type#23896 c4; // 0x04000828
            Type#23899 c5; // 0x04000829
            public System.Void .ctor(System.Int32 length, Type#23874 parent, Type#15627 observer, System.IDisposable cancel); // 0x06000F83
            public System.IDisposable Run(); // 0x06000F84
            public virtual Type#5347 GetResult(); // 0x06000F85
            public virtual System.Void OnNext(Type#5347 value); // 0x06000F86
            public virtual System.Void OnError(System.Exception error); // 0x06000F87
            public virtual System.Void OnCompleted(); // 0x06000F88
        }
    }

    // Token: 0x020002F3 | TypeDefIndex: 14382
    internal class ZipLatestObservable`7 : Type#19455
    {
        Type#14690 source1; // 0x0400082A
        Type#14838 source2; // 0x0400082B
        Type#14912 source3; // 0x0400082C
        Type#14957 source4; // 0x0400082D
        Type#14992 source5; // 0x0400082E
        Type#15018 source6; // 0x0400082F
        Type#23862 resultSelector; // 0x04000830
        public System.Void .ctor(Type#14689 source1, Type#14837 source2, Type#14911 source3, Type#14956 source4, Type#14991 source5, Type#15017 source6, Type#23861 resultSelector); // 0x06000F89
        protected virtual System.IDisposable SubscribeCore(Type#15630 observer, System.IDisposable cancel); // 0x06000F8A

        // Token: 0x020002F4 | TypeDefIndex: 14381
        private class ZipLatest : Type#18994
        {
            Type#23877 parent; // 0x04000831
            Type#41090 gate; // 0x04000832
            Type#23883 c1; // 0x04000833
            Type#23888 c2; // 0x04000834
            Type#23893 c3; // 0x04000835
            Type#23897 c4; // 0x04000836
            Type#23900 c5; // 0x04000837
            Type#23902 c6; // 0x04000838
            public System.Void .ctor(System.Int32 length, Type#23876 parent, Type#15633 observer, System.IDisposable cancel); // 0x06000F8B
            public System.IDisposable Run(); // 0x06000F8C
            public virtual Type#5435 GetResult(); // 0x06000F8D
            public virtual System.Void OnNext(Type#5435 value); // 0x06000F8E
            public virtual System.Void OnError(System.Exception error); // 0x06000F8F
            public virtual System.Void OnCompleted(); // 0x06000F90
        }
    }

    // Token: 0x020002F5 | TypeDefIndex: 14384
    internal class ZipLatestObservable`8 : Type#19458
    {
        Type#14692 source1; // 0x04000839
        Type#14840 source2; // 0x0400083A
        Type#14914 source3; // 0x0400083B
        Type#14959 source4; // 0x0400083C
        Type#14994 source5; // 0x0400083D
        Type#15020 source6; // 0x0400083E
        Type#15037 source7; // 0x0400083F
        Type#23865 resultSelector; // 0x04000840
        public System.Void .ctor(Type#14691 source1, Type#14839 source2, Type#14913 source3, Type#14958 source4, Type#14993 source5, Type#15019 source6, Type#15036 source7, Type#23864 resultSelector); // 0x06000F91
        protected virtual System.IDisposable SubscribeCore(Type#15636 observer, System.IDisposable cancel); // 0x06000F92

        // Token: 0x020002F6 | TypeDefIndex: 14383
        private class ZipLatest : Type#18995
        {
            Type#23879 parent; // 0x04000841
            Type#41090 gate; // 0x04000842
            Type#23884 c1; // 0x04000843
            Type#23889 c2; // 0x04000844
            Type#23894 c3; // 0x04000845
            Type#23898 c4; // 0x04000846
            Type#23901 c5; // 0x04000847
            Type#23903 c6; // 0x04000848
            Type#23904 c7; // 0x04000849
            public System.Void .ctor(System.Int32 length, Type#23878 parent, Type#15639 observer, System.IDisposable cancel); // 0x06000F93
            public System.IDisposable Run(); // 0x06000F94
            public virtual Type#5504 GetResult(); // 0x06000F95
            public virtual System.Void OnNext(Type#5504 value); // 0x06000F96
            public virtual System.Void OnError(System.Exception error); // 0x06000F97
            public virtual System.Void OnCompleted(); // 0x06000F98
        }
    }

    // Token: 0x020002F7 | TypeDefIndex: 14385
    internal interface IZipLatestObservable
    {
        System.Void Publish(System.Int32 index); // 0x06000F99
        System.Void Fail(System.Exception error); // 0x06000F9A
        System.Void Done(System.Int32 index); // 0x06000F9B
    }

    // Token: 0x020002F8 | TypeDefIndex: 14386
    internal abstract class NthZipLatestObserverBase`1 : Type#19481, UniRx.Operators.IZipLatestObservable
    {
        Type#38110 length; // 0x0400084A
        Type#25947 isStarted; // 0x0400084B
        Type#25947 isCompleted; // 0x0400084C
        public System.Void .ctor(System.Int32 length, Type#15298 observer, System.IDisposable cancel); // 0x06000F9C
        public abstract Type#2451 GetResult(); // 0x06000F9D
        public virtual System.Void Publish(System.Int32 index); // 0x06000F9E
        public virtual System.Void Done(System.Int32 index); // 0x06000F9F
        public virtual System.Void Fail(System.Exception error); // 0x06000FA0
    }

    // Token: 0x020002F9 | TypeDefIndex: 14387
    internal class ZipLatestObserver`1 : Type#15352
    {
        Type#41090 gate; // 0x0400084D
        Type#37571 parent; // 0x0400084E
        Type#38110 index; // 0x0400084F
        Type#2819 value; // 0x04000850
        Type#2818 Value { get; } // 0x1700011F
        public Type#2818 get_Value(); // 0x06000FA1
        public System.Void .ctor(System.Object gate, UniRx.Operators.IZipLatestObservable parent, System.Int32 index); // 0x06000FA2
        public virtual System.Void OnNext(Type#2818 value); // 0x06000FA3
        public virtual System.Void OnError(System.Exception error); // 0x06000FA4
        public virtual System.Void OnCompleted(); // 0x06000FA5
    }

    // Token: 0x020002FA | TypeDefIndex: 14390
    internal class BatchFrameObservable`1 : Type#19463
    {
        Type#14477 source; // 0x04000851
        Type#38110 frameCount; // 0x04000852
        Type#33536 frameCountType; // 0x04000853
        public System.Void .ctor(Type#14476 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000FA6
        protected virtual System.IDisposable SubscribeCore(Type#15648 observer, System.IDisposable cancel); // 0x06000FA7

        // Token: 0x020002FB | TypeDefIndex: 14389
        private class BatchFrame : Type#19490
        {
            Type#7495 parent; // 0x04000854
            Type#41090 gate; // 0x04000855
            Type#28982 cancellationToken; // 0x04000856
            Type#35728 timer; // 0x04000857
            Type#28949 isRunning; // 0x04000858
            Type#28949 isCompleted; // 0x04000859
            Type#17525 list; // 0x0400085A
            public System.Void .ctor(Type#7494 parent, Type#15655 observer, System.IDisposable cancel); // 0x06000FA8
            public System.IDisposable Run(); // 0x06000FA9
            public virtual System.Void OnNext(Type#2906 value); // 0x06000FAA
            public virtual System.Void OnError(System.Exception error); // 0x06000FAB
            public virtual System.Void OnCompleted(); // 0x06000FAC

            // Token: 0x020002FC | TypeDefIndex: 14388
            private class ReusableEnumerator : System.Collections.IEnumerator
            {
                Type#7493 parent; // 0x0400085B
                Type#38101 currentFrame; // 0x0400085C
                System.Object Current { get; } // 0x17000120
                public System.Void .ctor(Type#7492 parent); // 0x06000FAD
                public virtual System.Object get_Current(); // 0x06000FAE
                public virtual System.Boolean MoveNext(); // 0x06000FAF
                public virtual System.Void Reset(); // 0x06000FB0
            }
        }
    }

    // Token: 0x020002FD | TypeDefIndex: 14393
    internal class BatchFrameObservable : Type#19479
    {
        Type#15183 source; // 0x0400085D
        Type#38110 frameCount; // 0x0400085E
        Type#33536 frameCountType; // 0x0400085F
        public System.Void .ctor(Type#15182 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000FB1
        protected virtual System.IDisposable SubscribeCore(Type#15706 observer, System.IDisposable cancel); // 0x06000FB2

        // Token: 0x020002FE | TypeDefIndex: 14392
        private class BatchFrame : Type#19616
        {
            Type#28633 parent; // 0x04000860
            Type#41090 gate; // 0x04000861
            Type#28982 cancellationToken; // 0x04000862
            Type#35728 timer; // 0x04000863
            Type#28949 isRunning; // 0x04000864
            Type#28949 isCompleted; // 0x04000865
            public System.Void .ctor(UniRx.Operators.BatchFrameObservable parent, Type#15706 observer, System.IDisposable cancel); // 0x06000FB3
            public System.IDisposable Run(); // 0x06000FB4
            public virtual System.Void OnNext(UniRx.Unit value); // 0x06000FB5
            public virtual System.Void OnError(System.Exception error); // 0x06000FB6
            public virtual System.Void OnCompleted(); // 0x06000FB7

            // Token: 0x020002FF | TypeDefIndex: 14391
            private class ReusableEnumerator : System.Collections.IEnumerator
            {
                Type#51636 parent; // 0x04000866
                Type#38101 currentFrame; // 0x04000867
                System.Object Current { get; } // 0x17000121
                public System.Void .ctor(BatchFrame parent); // 0x06000FB8
                public virtual System.Object get_Current(); // 0x06000FB9
                public virtual System.Boolean MoveNext(); // 0x06000FBA
                public virtual System.Void Reset(); // 0x06000FBB
            }
        }
    }

    // Token: 0x02000300 | TypeDefIndex: 14397
    internal class DelayFrameObservable`1 : Type#19368
    {
        Type#14511 source; // 0x04000868
        Type#38110 frameCount; // 0x04000869
        Type#33536 frameCountType; // 0x0400086A
        public System.Void .ctor(Type#14510 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000FBC
        protected virtual System.IDisposable SubscribeCore(Type#15260 observer, System.IDisposable cancel); // 0x06000FBD

        // Token: 0x02000301 | TypeDefIndex: 14395
        private class DelayFrame : Type#19507
        {
            Type#7968 parent; // 0x0400086B
            Type#41090 gate; // 0x0400086C
            Type#21461 pool; // 0x0400086D
            Type#38101 runningEnumeratorCount; // 0x0400086E
            Type#28949 readyDrainEnumerator; // 0x0400086F
            Type#28949 running; // 0x04000870
            Type#35652 sourceSubscription; // 0x04000871
            Type#21469 currentQueueReference; // 0x04000872
            Type#28949 calledCompleted; // 0x04000873
            Type#28949 hasError; // 0x04000874
            Type#32785 error; // 0x04000875
            Type#28980 cancelationToken; // 0x04000876
            public System.Void .ctor(Type#7967 parent, Type#15385 observer, System.IDisposable cancel); // 0x06000FBE
            public System.IDisposable Run(); // 0x06000FBF
            private System.Collections.IEnumerator DrainQueue(Type#21468 q, System.Int32 frameCount); // 0x06000FC0
            public virtual System.Void OnNext(Type#2987 value); // 0x06000FC1
            public virtual System.Void OnError(System.Exception error); // 0x06000FC2
            public virtual System.Void OnCompleted(); // 0x06000FC3

            // Token: 0x02000302 | TypeDefIndex: 14394
            private sealed class <DrainQueue>d__14 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000877
                Type#41085 <>2__current; // 0x04000878
                Type#7966 <>4__this; // 0x04000879
                Type#38105 frameCount; // 0x0400087A
                Type#21481 q; // 0x0400087B
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000122
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000123
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000FC4
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000FC5
                private virtual System.Boolean MoveNext(); // 0x06000FC6
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000FC7
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000FC8
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000FC9
            }
        }

        // Token: 0x02000303 | TypeDefIndex: 14396
        private class QueuePool
        {
            Type#41090 gate; // 0x0400087C
            Type#21513 pool; // 0x0400087D
            public Type#21470 Get(); // 0x06000FCA
            public System.Void Return(Type#21470 q); // 0x06000FCB
            public System.Void .ctor(); // 0x06000FCC
        }
    }

    // Token: 0x02000304 | TypeDefIndex: 14399
    internal class DelayFrameSubscriptionObservable`1 : Type#19369
    {
        Type#14513 source; // 0x0400087E
        Type#38110 frameCount; // 0x0400087F
        Type#33536 frameCountType; // 0x04000880
        public System.Void .ctor(Type#14512 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000FCD
        protected virtual System.IDisposable SubscribeCore(Type#15261 observer, System.IDisposable cancel); // 0x06000FCE

        // Token: 0x02000305 | TypeDefIndex: 14398
        private sealed class <>c
        {
            Type#5724 <>9; // 0x04000881
            Type#7182 <>9__4_0; // 0x04000882
            private static System.Void .cctor(); // 0x06000FCF
            public System.Void .ctor(); // 0x06000FD0
            internal System.Void <SubscribeCore>b__4_0(System.Int64 _, Type#15386 o, UniRx.MultipleAssignmentDisposable disp, Type#14711 s); // 0x06000FD1
        }
    }

    // Token: 0x02000306 | TypeDefIndex: 14401
    internal class FrameIntervalObservable`1 : Type#19461
    {
        Type#14549 source; // 0x04000883
        public System.Void .ctor(Type#14548 source); // 0x06000FD2
        protected virtual System.IDisposable SubscribeCore(Type#15644 observer, System.IDisposable cancel); // 0x06000FD3

        // Token: 0x02000307 | TypeDefIndex: 14400
        private class FrameInterval : Type#19526
        {
            Type#38101 lastFrame; // 0x04000884
            public System.Void .ctor(Type#15645 observer, System.IDisposable cancel); // 0x06000FD4
            public virtual System.Void OnNext(Type#3116 value); // 0x06000FD5
            public virtual System.Void OnError(System.Exception error); // 0x06000FD6
            public virtual System.Void OnCompleted(); // 0x06000FD7
        }
    }

    // Token: 0x02000308 | TypeDefIndex: 14403
    internal class FrameTimeIntervalObservable`1 : Type#19472
    {
        Type#14551 source; // 0x04000885
        Type#28957 ignoreTimeScale; // 0x04000886
        public System.Void .ctor(Type#14550 source, System.Boolean ignoreTimeScale); // 0x06000FD8
        protected virtual System.IDisposable SubscribeCore(Type#15674 observer, System.IDisposable cancel); // 0x06000FD9

        // Token: 0x02000309 | TypeDefIndex: 14402
        private class FrameTimeInterval : Type#19527
        {
            Type#9732 parent; // 0x04000887
            Type#44806 lastTime; // 0x04000888
            public System.Void .ctor(Type#9731 parent, Type#15676 observer, System.IDisposable cancel); // 0x06000FDA
            public virtual System.Void OnNext(Type#3117 value); // 0x06000FDB
            public virtual System.Void OnError(System.Exception error); // 0x06000FDC
            public virtual System.Void OnCompleted(); // 0x06000FDD
        }
    }

    // Token: 0x0200030A | TypeDefIndex: 14405
    internal class FromCoroutineObservable`1 : Type#19387
    {
        Type#10863 coroutine; // 0x04000889
        public System.Void .ctor(Type#10862 coroutine); // 0x06000FDE
        protected virtual System.IDisposable SubscribeCore(Type#15282 observer, System.IDisposable cancel); // 0x06000FDF

        // Token: 0x0200030B | TypeDefIndex: 14404
        private class FromCoroutine : Type#19528
        {
            public System.Void .ctor(Type#15409 observer, System.IDisposable cancel); // 0x06000FE0
            public virtual System.Void OnNext(Type#3120 value); // 0x06000FE1
            public virtual System.Void OnError(System.Exception error); // 0x06000FE2
            public virtual System.Void OnCompleted(); // 0x06000FE3
        }
    }

    // Token: 0x0200030C | TypeDefIndex: 14407
    internal class FromMicroCoroutineObservable`1 : Type#19389
    {
        Type#10865 coroutine; // 0x0400088A
        Type#33536 frameCountType; // 0x0400088B
        public System.Void .ctor(Type#10864 coroutine, UniRx.FrameCountType frameCountType); // 0x06000FE4
        protected virtual System.IDisposable SubscribeCore(Type#15284 observer, System.IDisposable cancel); // 0x06000FE5

        // Token: 0x0200030D | TypeDefIndex: 14406
        private class FromMicroCoroutine : Type#19529
        {
            public System.Void .ctor(Type#15412 observer, System.IDisposable cancel); // 0x06000FE6
            public virtual System.Void OnNext(Type#3128 value); // 0x06000FE7
            public virtual System.Void OnError(System.Exception error); // 0x06000FE8
            public virtual System.Void OnCompleted(); // 0x06000FE9
        }
    }

    // Token: 0x0200030E | TypeDefIndex: 14410
    internal class RepeatUntilObservable`1 : Type#19398
    {
        Type#12199 sources; // 0x0400088C
        Type#15183 trigger; // 0x0400088D
        Type#33910 lifeTimeChecker; // 0x0400088E
        public System.Void .ctor(Type#12198 sources, Type#15182 trigger, UnityEngine.GameObject lifeTimeChecker); // 0x06000FEA
        protected virtual System.IDisposable SubscribeCore(Type#15312 observer, System.IDisposable cancel); // 0x06000FEB

        // Token: 0x0200030F | TypeDefIndex: 14409
        private class RepeatUntil : Type#19544
        {
            Type#21784 parent; // 0x0400088F
            Type#41090 gate; // 0x04000890
            Type#12722 e; // 0x04000891
            Type#44435 subscription; // 0x04000892
            Type#44828 schedule; // 0x04000893
            Type#27433 nextSelf; // 0x04000894
            Type#28949 isStopped; // 0x04000895
            Type#28949 isDisposed; // 0x04000896
            Type#28949 isFirstSubscribe; // 0x04000897
            Type#35652 stopper; // 0x04000898
            public System.Void .ctor(Type#21783 parent, Type#15452 observer, System.IDisposable cancel); // 0x06000FEC
            public System.IDisposable Run(); // 0x06000FED
            private System.Void RecursiveRun(System.Action self); // 0x06000FEE
            private static System.Collections.IEnumerator SubscribeAfterEndOfFrame(UniRx.SingleAssignmentDisposable d, Type#14732 source, Type#15452 observer, UnityEngine.GameObject lifeTimeChecker); // 0x06000FEF
            public virtual System.Void OnNext(Type#3372 value); // 0x06000FF0
            public virtual System.Void OnError(System.Exception error); // 0x06000FF1
            public virtual System.Void OnCompleted(); // 0x06000FF2
            private System.Void <Run>b__11_0(UniRx.Unit _); // 0x06000FF3
            private System.Void <Run>b__11_1(); // 0x06000FF4

            // Token: 0x02000310 | TypeDefIndex: 14408
            private sealed class <SubscribeAfterEndOfFrame>d__13 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000899
                Type#41085 <>2__current; // 0x0400089A
                Type#44829 d; // 0x0400089B
                Type#33908 lifeTimeChecker; // 0x0400089C
                Type#14740 source; // 0x0400089D
                Type#15529 observer; // 0x0400089E
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000124
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000125
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000FF5
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000FF6
                private virtual System.Boolean MoveNext(); // 0x06000FF7
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000FF8
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000FF9
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000FFA
            }
        }
    }

    // Token: 0x02000311 | TypeDefIndex: 14413
    internal class SampleFrameObservable`1 : Type#19400
    {
        Type#14596 source; // 0x0400089F
        Type#38110 frameCount; // 0x040008A0
        Type#33536 frameCountType; // 0x040008A1
        public System.Void .ctor(Type#14595 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000FFB
        protected virtual System.IDisposable SubscribeCore(Type#15316 observer, System.IDisposable cancel); // 0x06000FFC

        // Token: 0x02000312 | TypeDefIndex: 14412
        private class SampleFrame : Type#19546
        {
            Type#21849 parent; // 0x040008A2
            Type#41090 gate; // 0x040008A3
            Type#3389 latestValue; // 0x040008A4
            Type#28949 isUpdated; // 0x040008A5
            Type#28949 isCompleted; // 0x040008A6
            Type#44828 sourceSubscription; // 0x040008A7
            public System.Void .ctor(Type#21848 parent, Type#15457 observer, System.IDisposable cancel); // 0x06000FFD
            public System.IDisposable Run(); // 0x06000FFE
            private System.Void OnNextTick(System.Int64 _); // 0x06000FFF
            public virtual System.Void OnNext(Type#3388 value); // 0x06001000
            public virtual System.Void OnError(System.Exception error); // 0x06001001
            public virtual System.Void OnCompleted(); // 0x06001002

            // Token: 0x02000313 | TypeDefIndex: 14411
            private class SampleFrameTick : Type#15699
            {
                Type#21847 parent; // 0x040008A8
                public System.Void .ctor(Type#21846 parent); // 0x06001003
                public virtual System.Void OnCompleted(); // 0x06001004
                public virtual System.Void OnError(System.Exception error); // 0x06001005
                public virtual System.Void OnNext(System.Int64 _); // 0x06001006
            }
        }
    }

    // Token: 0x02000314 | TypeDefIndex: 14415
    internal class SubscribeOnMainThreadObservable`1 : Type#19410
    {
        Type#14631 source; // 0x040008A9
        Type#15168 subscribeTrigger; // 0x040008AA
        public System.Void .ctor(Type#14630 source, Type#15167 subscribeTrigger); // 0x06001007
        protected virtual System.IDisposable SubscribeCore(Type#15329 observer, System.IDisposable cancel); // 0x06001008

        // Token: 0x02000315 | TypeDefIndex: 14414
        private sealed class <>c
        {
            Type#5741 <>9; // 0x040008AB
            Type#7183 <>9__3_0; // 0x040008AC
            private static System.Void .cctor(); // 0x06001009
            public System.Void .ctor(); // 0x0600100A
            internal System.Void <SubscribeCore>b__3_0(System.Int64 _, Type#15489 o, UniRx.SerialDisposable disp, Type#14734 s); // 0x0600100B
        }
    }

    // Token: 0x02000316 | TypeDefIndex: 14418
    internal class ThrottleFirstFrameObservable`1 : Type#19418
    {
        Type#14648 source; // 0x040008AD
        Type#38110 frameCount; // 0x040008AE
        Type#33536 frameCountType; // 0x040008AF
        public System.Void .ctor(Type#14647 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x0600100C
        protected virtual System.IDisposable SubscribeCore(Type#15340 observer, System.IDisposable cancel); // 0x0600100D

        // Token: 0x02000317 | TypeDefIndex: 14417
        private class ThrottleFirstFrame : Type#19579
        {
            Type#22768 parent; // 0x040008B0
            Type#41090 gate; // 0x040008B1
            Type#28949 open; // 0x040008B2
            Type#44435 cancelable; // 0x040008B3
            Type#22769 tick; // 0x040008B4
            public System.Void .ctor(Type#22767 parent, Type#15502 observer, System.IDisposable cancel); // 0x0600100E
            public System.IDisposable Run(); // 0x0600100F
            private System.Void OnNext(); // 0x06001010
            public virtual System.Void OnNext(Type#3534 value); // 0x06001011
            public virtual System.Void OnError(System.Exception error); // 0x06001012
            public virtual System.Void OnCompleted(); // 0x06001013

            // Token: 0x02000318 | TypeDefIndex: 14416
            private class ThrottleFirstFrameTick : Type#15699
            {
                Type#22766 parent; // 0x040008B5
                public System.Void .ctor(Type#22765 parent); // 0x06001014
                public virtual System.Void OnCompleted(); // 0x06001015
                public virtual System.Void OnError(System.Exception error); // 0x06001016
                public virtual System.Void OnNext(System.Int64 _); // 0x06001017
            }
        }
    }

    // Token: 0x02000319 | TypeDefIndex: 14421
    internal class ThrottleFrameObservable`1 : Type#19420
    {
        Type#14652 source; // 0x040008B6
        Type#38110 frameCount; // 0x040008B7
        Type#33536 frameCountType; // 0x040008B8
        public System.Void .ctor(Type#14651 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06001018
        protected virtual System.IDisposable SubscribeCore(Type#15342 observer, System.IDisposable cancel); // 0x06001019

        // Token: 0x0200031A | TypeDefIndex: 14420
        private class ThrottleFrame : Type#19581
        {
            Type#22775 parent; // 0x040008B9
            Type#41090 gate; // 0x040008BA
            Type#3537 latestValue; // 0x040008BB
            Type#28949 hasValue; // 0x040008BC
            Type#44435 cancelable; // 0x040008BD
            Type#48224 id; // 0x040008BE
            public System.Void .ctor(Type#22774 parent, Type#15504 observer, System.IDisposable cancel); // 0x0600101A
            public System.IDisposable Run(); // 0x0600101B
            public virtual System.Void OnNext(Type#3536 value); // 0x0600101C
            public virtual System.Void OnError(System.Exception error); // 0x0600101D
            public virtual System.Void OnCompleted(); // 0x0600101E

            // Token: 0x0200031B | TypeDefIndex: 14419
            private class ThrottleFrameTick : Type#15699
            {
                Type#22773 parent; // 0x040008BF
                Type#48228 currentid; // 0x040008C0
                public System.Void .ctor(Type#22772 parent, System.UInt64 currentid); // 0x0600101F
                public virtual System.Void OnCompleted(); // 0x06001020
                public virtual System.Void OnError(System.Exception error); // 0x06001021
                public virtual System.Void OnNext(System.Int64 _); // 0x06001022
            }
        }
    }

    // Token: 0x0200031C | TypeDefIndex: 14424
    internal class TimeoutFrameObservable`1 : Type#19423
    {
        Type#14659 source; // 0x040008C1
        Type#38110 frameCount; // 0x040008C2
        Type#33536 frameCountType; // 0x040008C3
        public System.Void .ctor(Type#14658 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06001023
        protected virtual System.IDisposable SubscribeCore(Type#15346 observer, System.IDisposable cancel); // 0x06001024

        // Token: 0x0200031D | TypeDefIndex: 14423
        private class TimeoutFrame : Type#19585
        {
            Type#22799 parent; // 0x040008C4
            Type#41090 gate; // 0x040008C5
            Type#48224 objectId; // 0x040008C6
            Type#28949 isTimeout; // 0x040008C7
            Type#44828 sourceSubscription; // 0x040008C8
            Type#44435 timerSubscription; // 0x040008C9
            public System.Void .ctor(Type#22798 parent, Type#15509 observer, System.IDisposable cancel); // 0x06001025
            public System.IDisposable Run(); // 0x06001026
            private System.IDisposable RunTimer(System.UInt64 timerId); // 0x06001027
            public virtual System.Void OnNext(Type#3549 value); // 0x06001028
            public virtual System.Void OnError(System.Exception error); // 0x06001029
            public virtual System.Void OnCompleted(); // 0x0600102A

            // Token: 0x0200031E | TypeDefIndex: 14422
            private class TimeoutFrameTick : Type#15699
            {
                Type#22797 parent; // 0x040008CA
                Type#48228 timerId; // 0x040008CB
                public System.Void .ctor(Type#22796 parent, System.UInt64 timerId); // 0x0600102B
                public virtual System.Void OnCompleted(); // 0x0600102C
                public virtual System.Void OnError(System.Exception error); // 0x0600102D
                public virtual System.Void OnNext(System.Int64 _); // 0x0600102E
            }
        }
    }

}