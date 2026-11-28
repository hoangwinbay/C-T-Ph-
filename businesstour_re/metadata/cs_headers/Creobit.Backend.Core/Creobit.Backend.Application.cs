// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.Application
{
    // Token: 0x0200003E | TypeDefIndex: 20579
    public static class ApplicationDataExtensions
    {
        Type#38124 MillisecondsDelay; // 0x0400006F
        public static Type#22497 ReadAsync(Creobit.Backend.Application.IApplicationData self); // 0x060000C5

        // Token: 0x0200003F | TypeDefIndex: 20577
        private sealed class <>c__DisplayClass1_0`1
        {
            Type#2843 valueResult; // 0x04000070
            Type#19026 invokeResult; // 0x04000071
            public System.Void .ctor(); // 0x060000C6
            internal System.Void <ReadAsync>b__0(Type#2842 data); // 0x060000C7
            internal System.Void <ReadAsync>b__1(); // 0x060000C8
        }

        // Token: 0x02000040 | TypeDefIndex: 20578
        private struct <ReadAsync>d__1`1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000072
            Type#7352 <>t__builder; // 0x04000073
            Type#35072 self; // 0x04000074
            Type#5790 <>8__1; // 0x04000075
            Type#46319 <>u__1; // 0x04000076
            private virtual System.Void MoveNext(); // 0x060000C9
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x060000CA
        }
    }

    // Token: 0x02000041 | TypeDefIndex: 20580
    public interface IApplicationData
    {
        System.Void Read(Type#5883 onComplete, System.Action onFailure); // 0x060000CB
    }

}