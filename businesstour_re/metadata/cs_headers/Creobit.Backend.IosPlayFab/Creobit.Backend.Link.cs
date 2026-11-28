// Assembly: Creobit.Backend.IosPlayFab.dll

namespace Creobit.Backend.Link
{
    // Token: 0x02000004 | TypeDefIndex: 21401
    public sealed class IosDevicePlayFabLink : Creobit.Backend.Link.IBasicLink
    {
        private virtual System.Boolean Creobit.Backend.Link.IBasicLink.CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x06000003
        private virtual System.Void Creobit.Backend.Link.IBasicLink.Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x06000004
        private virtual System.Void Creobit.Backend.Link.IBasicLink.Unlink(System.Action onComplete, System.Action onFailure); // 0x06000005
        public System.Void .ctor(); // 0x06000006

        // Token: 0x02000005 | TypeDefIndex: 21399
        private sealed class <>c__DisplayClass1_0
        {
            Type#27436 onComplete; // 0x04000006
            Type#6617 onFailure; // 0x04000007
            public System.Void .ctor(); // 0x06000007
            internal System.Void <Creobit.Backend.Link.IBasicLink.Link>b__0(PlayFab.ClientModels.LinkIOSDeviceIDResult result); // 0x06000008
            internal System.Void <Creobit.Backend.Link.IBasicLink.Link>b__1(PlayFab.PlayFabError error); // 0x06000009
        }

        // Token: 0x02000006 | TypeDefIndex: 21400
        private sealed class <>c__DisplayClass2_0
        {
            Type#27436 onComplete; // 0x04000008
            Type#27436 onFailure; // 0x04000009
            public System.Void .ctor(); // 0x0600000A
            internal System.Void <Creobit.Backend.Link.IBasicLink.Unlink>b__0(PlayFab.ClientModels.UnlinkIOSDeviceIDResult result); // 0x0600000B
            internal System.Void <Creobit.Backend.Link.IBasicLink.Unlink>b__1(PlayFab.PlayFabError error); // 0x0600000C
        }
    }

}