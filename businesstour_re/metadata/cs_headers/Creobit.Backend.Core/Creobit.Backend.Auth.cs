// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.Auth
{
    // Token: 0x02000038 | TypeDefIndex: 20575
    public static class AuthExtensions
    {
        Type#38124 MillisecondsDelay; // 0x04000061
        public static System.Void Login(Creobit.Backend.Auth.IAuth self, System.Action onComplete, System.Action onFailure); // 0x060000B5
        public static System.Threading.Tasks.Task LoginAsync(Creobit.Backend.Auth.IAuth self, Type#28971 doCreateAccount); // 0x060000B6
        public static System.Threading.Tasks.Task LogoutAsync(Creobit.Backend.Auth.IAuth self); // 0x060000B7

        // Token: 0x02000039 | TypeDefIndex: 20571
        private sealed class <>c__DisplayClass2_0
        {
            Type#19026 invokeResult; // 0x04000062
            public System.Void .ctor(); // 0x060000B8
            internal System.Void <LoginAsync>b__0(); // 0x060000B9
            internal System.Void <LoginAsync>b__1(); // 0x060000BA
        }

        // Token: 0x0200003A | TypeDefIndex: 20572
        private sealed class <>c__DisplayClass3_0
        {
            Type#19026 invokeResult; // 0x04000063
            public System.Void .ctor(); // 0x060000BB
            internal System.Void <LogoutAsync>b__0(); // 0x060000BC
            internal System.Void <LogoutAsync>b__1(); // 0x060000BD
        }

        // Token: 0x0200003B | TypeDefIndex: 20573
        private struct <LoginAsync>d__2 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000064
            Type#28172 <>t__builder; // 0x04000065
            Type#35114 self; // 0x04000066
            Type#28953 doCreateAccount; // 0x04000067
            Type#51527 <>8__1; // 0x04000068
            Type#46319 <>u__1; // 0x04000069
            private virtual System.Void MoveNext(); // 0x060000BE
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x060000BF
        }

        // Token: 0x0200003C | TypeDefIndex: 20574
        private struct <LogoutAsync>d__3 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x0400006A
            Type#28172 <>t__builder; // 0x0400006B
            Type#35114 self; // 0x0400006C
            Type#51529 <>8__1; // 0x0400006D
            Type#46319 <>u__1; // 0x0400006E
            private virtual System.Void MoveNext(); // 0x060000C0
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x060000C1
        }
    }

    // Token: 0x0200003D | TypeDefIndex: 20576
    public interface IAuth
    {
        System.Boolean IsLoggedIn { get; } // 0x1700003F
        System.Boolean get_IsLoggedIn(); // 0x060000C2
        System.Void Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x060000C3
        System.Void Logout(System.Action onComplete, System.Action onFailure); // 0x060000C4
    }

}