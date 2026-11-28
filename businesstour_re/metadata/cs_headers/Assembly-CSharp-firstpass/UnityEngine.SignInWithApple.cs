// Assembly: Assembly-CSharp-firstpass.dll

namespace UnityEngine.SignInWithApple
{
    // Token: 0x02000018 | TypeDefIndex: 13650
    public enum UserDetectionStatus
    {
        Type#38121 value__; // 0x040000B8
        Type#48784 LikelyReal; // 0x040000B9
        Type#48784 Unknown; // 0x040000BA
        Type#48784 Unsupported; // 0x040000BB
    }

    // Token: 0x02000019 | TypeDefIndex: 13651
    public enum UserCredentialState
    {
        Type#38121 value__; // 0x040000BC
        Type#48772 Revoked; // 0x040000BD
        Type#48772 Authorized; // 0x040000BE
        Type#48772 NotFound; // 0x040000BF
    }

    // Token: 0x0200001A | TypeDefIndex: 13652
    public struct UserInfo
    {
        Type#45727 userId; // 0x040000C0
        Type#45727 email; // 0x040000C1
        Type#45727 displayName; // 0x040000C2
        Type#45727 idToken; // 0x040000C3
        Type#45727 error; // 0x040000C4
        Type#48783 userDetectionStatus; // 0x040000C5
    }

    // Token: 0x0200001B | TypeDefIndex: 13653
    public class SignInWithAppleEvent : Type#23269
    {
        public System.Void .ctor(); // 0x0600017D
    }

    // Token: 0x0200001C | TypeDefIndex: 13662
    public class SignInWithApple : UnityEngine.MonoBehaviour
    {
        Type#56920 s_LoginCompletedCallback; // 0x040000C6
        Type#56920 s_CredentialStateCallback; // 0x040000C7
        Type#7788 s_EventQueue; // 0x040000C8
        Type#44770 onLogin; // 0x040000C9
        Type#44770 onCredentialState; // 0x040000CA
        Type#44770 onError; // 0x040000CB
        private static System.Void LoginCompletedCallback(System.Int32 result, Type#48813 info); // 0x0600017E
        private static System.Void GetCredentialStateCallback(Type#48771 state); // 0x0600017F
        public System.Void GetCredentialState(System.String userID); // 0x06000180
        public System.Void GetCredentialState(System.String userID, Callback callback); // 0x06000181
        private System.Void GetCredentialStateInternal(System.String userID); // 0x06000182
        public System.Void Login(); // 0x06000183
        public System.Void Login(Callback callback); // 0x06000184
        private System.Void LoginInternal(); // 0x06000185
        private System.Void TriggerOnLoginEvent(CallbackArgs args); // 0x06000186
        private System.Void TriggerCredentialStateEvent(CallbackArgs args); // 0x06000187
        private System.Void TriggerOnErrorEvent(CallbackArgs args); // 0x06000188
        public System.Void Update(); // 0x06000189
        private static System.Void UnitySignInWithApple_Login(System.IntPtr callback); // 0x0600018A
        private static System.Void UnitySignInWithApple_GetCredentialState(System.String userID, System.IntPtr callback); // 0x0600018B
        public System.Void .ctor(); // 0x0600018C
        private static System.Void .cctor(); // 0x0600018D

        // Token: 0x0200001D | TypeDefIndex: 13654
        public struct CallbackArgs
        {
            Type#48770 credentialState; // 0x040000CC
            Type#48812 userInfo; // 0x040000CD
            Type#45727 error; // 0x040000CE
        }

        // Token: 0x0200001E | TypeDefIndex: 13655
        public sealed class Callback : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x0600018E
            public virtual System.Void Invoke(CallbackArgs args); // 0x0600018F
            public virtual System.IAsyncResult BeginInvoke(CallbackArgs args, System.AsyncCallback callback, System.Object object); // 0x06000190
            public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000191
        }

        // Token: 0x0200001F | TypeDefIndex: 13656
        private sealed class LoginCompleted : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000192
            public virtual System.Void Invoke(System.Int32 result, UnityEngine.SignInWithApple.UserInfo info); // 0x06000193
            public virtual System.IAsyncResult BeginInvoke(System.Int32 result, UnityEngine.SignInWithApple.UserInfo info, System.AsyncCallback callback, System.Object object); // 0x06000194
            public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000195
        }

        // Token: 0x02000020 | TypeDefIndex: 13657
        private sealed class GetCredentialStateCompleted : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000196
            public virtual System.Void Invoke(UnityEngine.SignInWithApple.UserCredentialState state); // 0x06000197
            public virtual System.IAsyncResult BeginInvoke(UnityEngine.SignInWithApple.UserCredentialState state, System.AsyncCallback callback, System.Object object); // 0x06000198
            public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000199
        }

        // Token: 0x02000021 | TypeDefIndex: 13658
        private sealed class <>c__DisplayClass18_0
        {
            Type#44768 <>4__this; // 0x040000CF
            Type#56922 args; // 0x040000D0
            public System.Void .ctor(); // 0x0600019A
            internal System.Void <TriggerOnLoginEvent>b__0(); // 0x0600019B
        }

        // Token: 0x02000022 | TypeDefIndex: 13659
        private sealed class <>c__DisplayClass19_0
        {
            Type#44768 <>4__this; // 0x040000D1
            Type#56922 args; // 0x040000D2
            public System.Void .ctor(); // 0x0600019C
            internal System.Void <TriggerCredentialStateEvent>b__0(); // 0x0600019D
        }

        // Token: 0x02000023 | TypeDefIndex: 13660
        private sealed class <>c__DisplayClass20_0
        {
            Type#44768 <>4__this; // 0x040000D3
            Type#56922 args; // 0x040000D4
            public System.Void .ctor(); // 0x0600019E
            internal System.Void <TriggerOnErrorEvent>b__0(); // 0x0600019F
        }

        // Token: 0x02000024 | TypeDefIndex: 13661
        private sealed class <>c__DisplayClass8_0
        {
            Type#56919 callback; // 0x040000D5
            Type#56922 args; // 0x040000D6
            public System.Void .ctor(); // 0x060001A0
            internal System.Void <GetCredentialStateCallback>b__0(); // 0x060001A1
        }
    }

}