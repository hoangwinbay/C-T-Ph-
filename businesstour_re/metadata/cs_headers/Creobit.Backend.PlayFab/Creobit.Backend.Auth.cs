// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.Auth
{
    // Token: 0x02000036 | TypeDefIndex: 19914
    public interface IPlayFabAuth : Creobit.Backend.Auth.IAuth
    {
        PlayFab.ClientModels.LoginResult LoginResult { get; set; } // 0x1700004C
        System.String TitleId { get; } // 0x1700004D
        PlayFab.ClientModels.LoginResult get_LoginResult(); // 0x060000F9
        System.Void set_LoginResult(PlayFab.ClientModels.LoginResult value); // 0x060000FA
        System.String get_TitleId(); // 0x060000FB
    }

    // Token: 0x02000037 | TypeDefIndex: 19915
    public sealed class PlayFabAuth : Creobit.Backend.Auth.IPlayFabAuth, Creobit.Backend.Auth.IAuth
    {
        Type#39547 <LoginResult>k__BackingField; // 0x04000073
        Type#45731 TitleId; // 0x04000074
        Type#35759 _exceptionHandler; // 0x04000075
        System.Boolean Creobit.Backend.Auth.IAuth.IsLoggedIn { get; } // 0x1700004E
        PlayFab.ClientModels.LoginResult LoginResult { get; set; } // 0x1700004F
        System.String Creobit.Backend.Auth.IPlayFabAuth.TitleId { get; } // 0x17000050
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x17000051
        private virtual System.Boolean Creobit.Backend.Auth.IAuth.get_IsLoggedIn(); // 0x060000FC
        private virtual System.Void Creobit.Backend.Auth.IAuth.Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x060000FD
        private virtual System.Void Creobit.Backend.Auth.IAuth.Logout(System.Action onComplete, System.Action onFailure); // 0x060000FE
        public virtual PlayFab.ClientModels.LoginResult get_LoginResult(); // 0x060000FF
        public virtual System.Void set_LoginResult(PlayFab.ClientModels.LoginResult value); // 0x06000100
        private virtual System.String Creobit.Backend.Auth.IPlayFabAuth.get_TitleId(); // 0x06000101
        public System.Void .ctor(System.String titleId); // 0x06000102
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x06000103
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x06000104
    }

    // Token: 0x02000038 | TypeDefIndex: 19916
    public abstract class PlayFabAuthDecorator : Creobit.Backend.Auth.IPlayFabAuth, Creobit.Backend.Auth.IAuth
    {
        Type#36640 PlayFabAuth; // 0x04000076
        PlayFab.ClientModels.LoginResult LoginResult { get; set; } // 0x17000052
        System.String TitleId { get; } // 0x17000053
        System.Boolean Creobit.Backend.Auth.IAuth.IsLoggedIn { get; } // 0x17000054
        protected System.Void .ctor(Creobit.Backend.Auth.IPlayFabAuth playFabAuth); // 0x06000105
        protected abstract System.Void Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x06000106
        public virtual PlayFab.ClientModels.LoginResult get_LoginResult(); // 0x06000107
        public virtual System.Void set_LoginResult(PlayFab.ClientModels.LoginResult value); // 0x06000108
        public virtual System.String get_TitleId(); // 0x06000109
        private virtual System.Boolean Creobit.Backend.Auth.IAuth.get_IsLoggedIn(); // 0x0600010A
        private virtual System.Void Creobit.Backend.Auth.IAuth.Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x0600010B
        private virtual System.Void Creobit.Backend.Auth.IAuth.Logout(System.Action onComplete, System.Action onFailure); // 0x0600010C
    }

}