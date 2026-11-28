// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend
{
    // Token: 0x02000004 | TypeDefIndex: 20521
    public static class ConsumableExtensions
    {
        Type#38124 MillisecondsDelay; // 0x04000006
        public static System.Threading.Tasks.Task ConsumeAsync(Creobit.Backend.IConsumable self, System.UInt32 count); // 0x06000003

        // Token: 0x02000005 | TypeDefIndex: 20519
        private sealed class <>c__DisplayClass1_0
        {
            Type#19026 invokeResult; // 0x04000007
            public System.Void .ctor(); // 0x06000004
            internal System.Void <ConsumeAsync>b__0(); // 0x06000005
            internal System.Void <ConsumeAsync>b__1(); // 0x06000006
        }

        // Token: 0x02000006 | TypeDefIndex: 20520
        private struct <ConsumeAsync>d__1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000008
            Type#28172 <>t__builder; // 0x04000009
            Type#35450 self; // 0x0400000A
            Type#48197 count; // 0x0400000B
            Type#52149 <>8__1; // 0x0400000C
            Type#46319 <>u__1; // 0x0400000D
            private virtual System.Void MoveNext(); // 0x06000007
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000008
        }
    }

    // Token: 0x02000007 | TypeDefIndex: 20522
    public sealed class ExceptionHandler : Creobit.Backend.IExceptionHandler
    {
        Type#35761 Default; // 0x0400000E
        public virtual System.Void Process(System.Exception exception); // 0x06000009
        public System.Void .ctor(); // 0x0600000A
        private static System.Void .cctor(); // 0x0600000B
    }

    // Token: 0x02000008 | TypeDefIndex: 20525
    public static class GrantableExtensions
    {
        Type#38124 MillisecondsDelay; // 0x0400000F
        public static System.Threading.Tasks.Task GrantAsync(Creobit.Backend.IGrantable self, System.UInt32 count); // 0x0600000C

        // Token: 0x02000009 | TypeDefIndex: 20523
        private sealed class <>c__DisplayClass1_0
        {
            Type#19026 invokeResult; // 0x04000010
            public System.Void .ctor(); // 0x0600000D
            internal System.Void <GrantAsync>b__0(); // 0x0600000E
            internal System.Void <GrantAsync>b__1(); // 0x0600000F
        }

        // Token: 0x0200000A | TypeDefIndex: 20524
        private struct <GrantAsync>d__1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000011
            Type#28172 <>t__builder; // 0x04000012
            Type#36002 self; // 0x04000013
            Type#48197 count; // 0x04000014
            Type#53531 <>8__1; // 0x04000015
            Type#46319 <>u__1; // 0x04000016
            private virtual System.Void MoveNext(); // 0x06000010
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000011
        }
    }

    // Token: 0x0200000B | TypeDefIndex: 20526
    public interface IConsumable
    {
        System.Void Consume(System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000012
    }

    // Token: 0x0200000C | TypeDefIndex: 20527
    public interface ICountable
    {
        System.Int32 Count { get; } // 0x17000001
        System.Int32 get_Count(); // 0x06000013
    }

    // Token: 0x0200000D | TypeDefIndex: 20528
    public interface IExceptionHandler
    {
        System.Void Process(System.Exception exception); // 0x06000014
    }

    // Token: 0x0200000E | TypeDefIndex: 20529
    public interface IGrantable
    {
        System.Void Grant(System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000015
    }

    // Token: 0x0200000F | TypeDefIndex: 20530
    public interface IIdentifiable
    {
        System.String Id { get; } // 0x17000002
        System.String get_Id(); // 0x06000016
    }

    // Token: 0x02000010 | TypeDefIndex: 20531
    public interface IRefreshable
    {
        System.Void Refresh(System.Action onComplete, System.Action onFailure); // 0x06000017
    }

    // Token: 0x02000011 | TypeDefIndex: 20532
    public sealed class KeyAttribute : System.Attribute
    {
        Type#41092 Key; // 0x04000017
        public System.Void .ctor(System.Object key); // 0x06000018
    }

    // Token: 0x02000012 | TypeDefIndex: 20535
    public static class RefreshableExtensions
    {
        Type#38124 MillisecondsDelay; // 0x04000018
        public static System.Threading.Tasks.Task RefreshAsync(Creobit.Backend.IRefreshable self); // 0x06000019

        // Token: 0x02000013 | TypeDefIndex: 20533
        private sealed class <>c__DisplayClass1_0
        {
            Type#19026 invokeResult; // 0x04000019
            public System.Void .ctor(); // 0x0600001A
            internal System.Void <RefreshAsync>b__0(); // 0x0600001B
            internal System.Void <RefreshAsync>b__1(); // 0x0600001C
        }

        // Token: 0x02000014 | TypeDefIndex: 20534
        private struct <RefreshAsync>d__1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x0400001A
            Type#28172 <>t__builder; // 0x0400001B
            Type#36920 self; // 0x0400001C
            Type#56355 <>8__1; // 0x0400001D
            Type#46319 <>u__1; // 0x0400001E
            private virtual System.Void MoveNext(); // 0x0600001D
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x0600001E
        }
    }

    // Token: 0x02000015 | TypeDefIndex: 20536
    public sealed class SourceAttribute : System.Attribute
    {
        Type#28949 <Public>k__BackingField; // 0x0400001F
        Type#28949 <ReadOnly>k__BackingField; // 0x04000020
        System.Boolean Public { get; set; } // 0x17000003
        System.Boolean ReadOnly { get; set; } // 0x17000004
        public System.Boolean get_Public(); // 0x0600001F
        public System.Void set_Public(System.Boolean value); // 0x06000020
        public System.Boolean get_ReadOnly(); // 0x06000021
        public System.Void set_ReadOnly(System.Boolean value); // 0x06000022
        public System.Void .ctor(); // 0x06000023
    }

}