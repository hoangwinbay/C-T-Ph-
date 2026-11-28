// Assembly: Creobit.Backend.IosPlayFab.dll

namespace Creobit.Backend.Auth
{
    // Token: 0x02000007 | TypeDefIndex: 21403
    public sealed class IosDevicePlayFabAuth : Creobit.Backend.Auth.PlayFabAuthDecorator
    {
        public System.Void .ctor(Creobit.Backend.Auth.IPlayFabAuth playFabAuth); // 0x0600000D
        protected virtual System.Void Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x0600000E

        // Token: 0x02000008 | TypeDefIndex: 21402
        private sealed class <>c__DisplayClass1_0
        {
            Type#38416 <>4__this; // 0x0400000A
            Type#27436 onComplete; // 0x0400000B
            Type#27436 onFailure; // 0x0400000C
            public System.Void .ctor(); // 0x0600000F
            internal System.Void <Login>b__0(PlayFab.ClientModels.LoginResult result); // 0x06000010
            internal System.Void <Login>b__1(PlayFab.PlayFabError error); // 0x06000011
        }
    }

}