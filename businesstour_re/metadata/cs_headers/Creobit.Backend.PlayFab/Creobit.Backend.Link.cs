// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.Link
{
    // Token: 0x02000025 | TypeDefIndex: 19897
    public interface IBasicLink
    {
        System.Boolean CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x060000AB
        System.Void Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x060000AC
        System.Void Unlink(System.Action onComplete, System.Action onFailure); // 0x060000AD
    }

    // Token: 0x02000026 | TypeDefIndex: 19898
    public interface IPlayFabLink : Creobit.Backend.Link.ILinkCode
    {
    }

    // Token: 0x02000027 | TypeDefIndex: 19899
    public enum LinkingError
    {
        Type#38121 value__; // 0x04000050
        Type#39194 CanceledByUser; // 0x04000051
        Type#39194 AlreadyLinked; // 0x04000052
        Type#39194 Other; // 0x04000053
    }

    // Token: 0x02000028 | TypeDefIndex: 19900
    public abstract class PlayfabLinkBasic : Creobit.Backend.Link.IBasicLink
    {
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; } // 0x17000036
        protected Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x060000AE
        protected abstract System.Boolean CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x060000AF
        protected abstract System.Void Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x060000B0
        protected abstract System.Void Unlink(System.Action onComplete, System.Action onFailure); // 0x060000B1
        private virtual System.Boolean Creobit.Backend.Link.IBasicLink.CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x060000B2
        private virtual System.Void Creobit.Backend.Link.IBasicLink.Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x060000B3
        private virtual System.Void Creobit.Backend.Link.IBasicLink.Unlink(System.Action onComplete, System.Action onFailure); // 0x060000B4
        protected System.Void .ctor(); // 0x060000B5
    }

}