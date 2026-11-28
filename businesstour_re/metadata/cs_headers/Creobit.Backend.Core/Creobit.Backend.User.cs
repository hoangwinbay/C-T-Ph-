// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.User
{
    // Token: 0x02000019 | TypeDefIndex: 20540
    public interface IUser
    {
        System.String AvatarUrl { get; } // 0x1700000B
        System.String Name { get; } // 0x1700000C
        System.String get_AvatarUrl(); // 0x06000033
        System.String get_Name(); // 0x06000034
        System.Void Refresh(System.Action onComplete, System.Action onFailure); // 0x06000035
        System.Void SetAvatarUrl(System.String avatarUrl, System.Action onComplete, System.Action onFailure); // 0x06000036
        System.Void SetName(System.String name, System.Action onComplete, System.Action onFailure); // 0x06000037
    }

    // Token: 0x0200001A | TypeDefIndex: 20541
    public interface IUserData
    {
        System.Void Read(Type#5885 onComplete, System.Action onFailure); // 0x06000038
        System.Void Write(System.Object data, System.Action onComplete, System.Action onFailure); // 0x06000039
    }

    // Token: 0x0200001B | TypeDefIndex: 20546
    public static class UserDataExtensions
    {
        Type#38124 MillisecondsDelay; // 0x04000025
        public static Type#22544 ReadAsync(Creobit.Backend.User.IUserData self); // 0x0600003A
        public static System.Threading.Tasks.Task WriteAsync(Creobit.Backend.User.IUserData self, System.Object data); // 0x0600003B

        // Token: 0x0200001C | TypeDefIndex: 20542
        private sealed class <>c__DisplayClass1_0`1
        {
            Type#3607 valueResult; // 0x04000026
            Type#19026 invokeResult; // 0x04000027
            public System.Void .ctor(); // 0x0600003C
            internal System.Void <ReadAsync>b__0(Type#3606 data); // 0x0600003D
            internal System.Void <ReadAsync>b__1(); // 0x0600003E
        }

        // Token: 0x0200001D | TypeDefIndex: 20543
        private sealed class <>c__DisplayClass2_0
        {
            Type#19026 invokeResult; // 0x04000028
            public System.Void .ctor(); // 0x0600003F
            internal System.Void <WriteAsync>b__0(); // 0x06000040
            internal System.Void <WriteAsync>b__1(); // 0x06000041
        }

        // Token: 0x0200001E | TypeDefIndex: 20544
        private struct <ReadAsync>d__1`1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000029
            Type#7359 <>t__builder; // 0x0400002A
            Type#37439 self; // 0x0400002B
            Type#5791 <>8__1; // 0x0400002C
            Type#46319 <>u__1; // 0x0400002D
            private virtual System.Void MoveNext(); // 0x06000042
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000043
        }

        // Token: 0x0200001F | TypeDefIndex: 20545
        private struct <WriteAsync>d__2 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x0400002E
            Type#28172 <>t__builder; // 0x0400002F
            Type#37439 self; // 0x04000030
            Type#41088 data; // 0x04000031
            Type#58733 <>8__1; // 0x04000032
            Type#46319 <>u__1; // 0x04000033
            private virtual System.Void MoveNext(); // 0x06000044
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000045
        }
    }

    // Token: 0x02000020 | TypeDefIndex: 20553
    public static class UserExtensions
    {
        Type#38124 MillisecondsDelay; // 0x04000034
        public static System.Threading.Tasks.Task RefreshAsync(Creobit.Backend.User.IUser self); // 0x06000046
        public static System.Threading.Tasks.Task SetAvatarUrlAsync(Creobit.Backend.User.IUser self, System.String avatarUrl); // 0x06000047
        public static System.Threading.Tasks.Task SetNameAsync(Creobit.Backend.User.IUser self, System.String name); // 0x06000048

        // Token: 0x02000021 | TypeDefIndex: 20547
        private sealed class <>c__DisplayClass1_0
        {
            Type#19026 invokeResult; // 0x04000035
            public System.Void .ctor(); // 0x06000049
            internal System.Void <RefreshAsync>b__0(); // 0x0600004A
            internal System.Void <RefreshAsync>b__1(); // 0x0600004B
        }

        // Token: 0x02000022 | TypeDefIndex: 20548
        private sealed class <>c__DisplayClass2_0
        {
            Type#19026 invokeResult; // 0x04000036
            public System.Void .ctor(); // 0x0600004C
            internal System.Void <SetAvatarUrlAsync>b__0(); // 0x0600004D
            internal System.Void <SetAvatarUrlAsync>b__1(); // 0x0600004E
        }

        // Token: 0x02000023 | TypeDefIndex: 20549
        private sealed class <>c__DisplayClass3_0
        {
            Type#19026 invokeResult; // 0x04000037
            public System.Void .ctor(); // 0x0600004F
            internal System.Void <SetNameAsync>b__0(); // 0x06000050
            internal System.Void <SetNameAsync>b__1(); // 0x06000051
        }

        // Token: 0x02000024 | TypeDefIndex: 20550
        private struct <RefreshAsync>d__1 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000038
            Type#28172 <>t__builder; // 0x04000039
            Type#37437 self; // 0x0400003A
            Type#58737 <>8__1; // 0x0400003B
            Type#46319 <>u__1; // 0x0400003C
            private virtual System.Void MoveNext(); // 0x06000052
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000053
        }

        // Token: 0x02000025 | TypeDefIndex: 20551
        private struct <SetAvatarUrlAsync>d__2 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x0400003D
            Type#28172 <>t__builder; // 0x0400003E
            Type#37437 self; // 0x0400003F
            Type#45727 avatarUrl; // 0x04000040
            Type#58739 <>8__1; // 0x04000041
            Type#46319 <>u__1; // 0x04000042
            private virtual System.Void MoveNext(); // 0x06000054
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000055
        }

        // Token: 0x02000026 | TypeDefIndex: 20552
        private struct <SetNameAsync>d__3 : System.Runtime.CompilerServices.IAsyncStateMachine
        {
            Type#38105 <>1__state; // 0x04000043
            Type#28172 <>t__builder; // 0x04000044
            Type#37437 self; // 0x04000045
            Type#45727 name; // 0x04000046
            Type#58741 <>8__1; // 0x04000047
            Type#46319 <>u__1; // 0x04000048
            private virtual System.Void MoveNext(); // 0x06000056
            private virtual System.Void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine); // 0x06000057
        }
    }

}