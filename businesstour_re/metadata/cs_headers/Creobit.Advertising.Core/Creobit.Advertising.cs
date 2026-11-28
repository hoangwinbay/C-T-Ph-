// Assembly: Creobit.Advertising.Core.dll

namespace Creobit.Advertising
{
    // Token: 0x02000004 | TypeDefIndex: 21386
    public static class AdvertisementExtensions
    {
        Type#38124 MillisecondsDelay; // 0x04000006
        public static System.Threading.Tasks.Task PrepareAsync(Creobit.Advertising.IAdvertisement self); // 0x06000003

        // Token: 0x02000005 | TypeDefIndex: 21384
        private sealed class <>c__DisplayClass1_0
        {
            Type#19026 invokeResult; // 0x04000007
            public System.Void .ctor(); // 0x06000004
            internal System.Void <PrepareAsync>b__0(); // 0x06000005
            internal System.Void <PrepareAsync>b__1(); // 0x06000006
        }

        // Token: 0x02000006 | TypeDefIndex: 21385
        private struct <PrepareAsync>d__1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000008
            Type#28172 <>t__builder; // 0x04000009
            Type#35002 self; // 0x0400000A
            Type#51088 <>8__1; // 0x0400000B
            Type#46319 <>u__1; // 0x0400000C
            private virtual System.Void MoveNext(); // 0x06000007
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000008
        }
    }

    // Token: 0x02000007 | TypeDefIndex: 21387
    public interface IAdvertisement
    {
        System.String Id { get; } // 0x17000001
        System.Boolean IsReady { get; } // 0x17000002
        System.String get_Id(); // 0x06000009
        System.Boolean get_IsReady(); // 0x0600000A
        System.Void Prepare(System.Action onComplete, System.Action onFailure); // 0x0600000B
        System.Void Show(System.Action onComplete, System.Action onSkip, System.Action onFailure); // 0x0600000C
    }

    // Token: 0x02000008 | TypeDefIndex: 21388
    public interface IPromoter
    {
        Type#12383 Advertisements { get; } // 0x17000003
        event Type#6341 ExceptionDetected; // 0x14000001
        System.Void add_ExceptionDetected(Type#6341 value); // 0x0600000D
        System.Void remove_ExceptionDetected(Type#6341 value); // 0x0600000E
        Type#12383 get_Advertisements(); // 0x0600000F
        System.Void Initialize(System.Action onComplete, System.Action onFailure); // 0x06000010
    }

    // Token: 0x02000009 | TypeDefIndex: 21391
    public static class PromoterExtensions
    {
        Type#38124 MillisecondsDelay; // 0x0400000D
        public static System.Threading.Tasks.Task InitializeAsync(Creobit.Advertising.IPromoter self); // 0x06000011

        // Token: 0x0200000A | TypeDefIndex: 21389
        private sealed class <>c__DisplayClass1_0
        {
            Type#19026 invokeResult; // 0x0400000E
            Type#32787 invokeException; // 0x0400000F
            public System.Void .ctor(); // 0x06000012
            internal System.Void <InitializeAsync>b__0(); // 0x06000013
            internal System.Void <InitializeAsync>b__1(); // 0x06000014
            internal System.Void <InitializeAsync>g__OnExceptionDetected|2(System.Exception exception); // 0x06000015
        }

        // Token: 0x0200000B | TypeDefIndex: 21390
        private struct <InitializeAsync>d__1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000010
            Type#28172 <>t__builder; // 0x04000011
            Type#36812 self; // 0x04000012
            Type#56089 <>8__1; // 0x04000013
            Type#46319 <>u__1; // 0x04000014
            private virtual System.Void MoveNext(); // 0x06000016
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000017
        }
    }

    // Token: 0x0200000C | TypeDefIndex: 21392
    public sealed class SkipException : System.Exception
    {
        public System.Void .ctor(); // 0x06000018
    }

}