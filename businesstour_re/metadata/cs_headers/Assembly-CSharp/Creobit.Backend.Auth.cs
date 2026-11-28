// Assembly: Assembly-CSharp.dll

namespace Creobit.Backend.Auth
{
    // Token: 0x020015DB | TypeDefIndex: 5595
    public sealed class CustomPlayfabAuth : Creobit.Backend.Auth.PlayFabAuthDecorator
    {
        Type#45731 CustomId; // 0x0400456F
        public System.Void .ctor(Creobit.Backend.Auth.IPlayFabAuth playFabAuth, System.String customId); // 0x06008E24
        protected virtual System.Void Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x06008E25

        // Token: 0x020015DC | TypeDefIndex: 5594
        private sealed class <>c__DisplayClass2_0
        {
            Type#31024 <>4__this; // 0x04004570
            Type#27436 onComplete; // 0x04004571
            Type#27436 onFailure; // 0x04004572
            public System.Void .ctor(); // 0x06008E26
            internal System.Void <Login>b__0(PlayFab.ClientModels.LoginResult result); // 0x06008E27
            internal System.Void <Login>b__1(PlayFab.PlayFabError error); // 0x06008E28
        }
    }

    // Token: 0x020015DD | TypeDefIndex: 5596
    public interface IOpenIdProvider
    {
        System.String Id { get; } // 0x17002456
        System.String get_Id(); // 0x06008E29
        System.Void RequestToken(Type#6799 onObtained, Type#28971 forceRefresh); // 0x06008E2A
    }

    // Token: 0x020015DE | TypeDefIndex: 5600
    public sealed class OpenIdPlayFabAuth : Creobit.Backend.Auth.PlayFabAuthDecorator
    {
        Type#36543 OpenIdProvider; // 0x04004573
        public System.Void .ctor(Creobit.Backend.Auth.IPlayFabAuth playFabAuth, Creobit.Backend.Auth.IOpenIdProvider openIdProvider); // 0x06008E2B
        protected virtual System.Void Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x06008E2C
        private System.Void Login(System.String idToken, System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x06008E2D

        // Token: 0x020015DF | TypeDefIndex: 5597
        private sealed class <>c__DisplayClass2_0
        {
            Type#27436 onComplete; // 0x04004574
            Type#27436 onFailure; // 0x04004575
            Type#41426 <>4__this; // 0x04004576
            Type#28953 doCreateAccount; // 0x04004577
            public System.Void .ctor(); // 0x06008E2E
            internal System.Void <Login>b__0(); // 0x06008E2F
            internal System.Void <Login>g__TryLoginWithOpenId|1(System.Boolean forceRefreshToken, System.Action success, System.Action failure); // 0x06008E30
        }

        // Token: 0x020015E0 | TypeDefIndex: 5598
        private sealed class <>c__DisplayClass2_1
        {
            Type#27436 success; // 0x04004578
            Type#27436 failure; // 0x04004579
            Type#55457 CS$<>8__locals1; // 0x0400457A
            public System.Void .ctor(); // 0x06008E31
            internal System.Void <Login>b__2(System.String token); // 0x06008E32
        }

        // Token: 0x020015E1 | TypeDefIndex: 5599
        private sealed class <>c__DisplayClass3_0
        {
            Type#41426 <>4__this; // 0x0400457B
            Type#27436 onComplete; // 0x0400457C
            Type#27436 onFailure; // 0x0400457D
            public System.Void .ctor(); // 0x06008E33
            internal System.Void <Login>g__OnSucces|0(PlayFab.ClientModels.LoginResult result); // 0x06008E34
            internal System.Void <Login>g__OnError|1(PlayFab.PlayFabError error); // 0x06008E35
        }
    }

    // Token: 0x020015E2 | TypeDefIndex: 5601
    public static class NativeDeviceService
    {
        public static System.Boolean IsSignInWithAppleSupported(); // 0x06008E36
    }

    // Token: 0x020015E3 | TypeDefIndex: 5606
    public sealed class AppleOpenIdProvider : Creobit.Backend.Auth.IOpenIdProvider
    {
        Type#51199 _appleCredentials; // 0x0400457E
        Type#44767 _signInWithApple; // 0x0400457F
        Type#51201 _appleCacher; // 0x04004580
        Type#45731 <Id>k__BackingField; // 0x04004581
        UnityEngine.SignInWithApple.SignInWithApple SignInWithApple { get; } // 0x17002457
        System.String Id { get; } // 0x17002458
        public System.Void .ctor(System.String id); // 0x06008E37
        private UnityEngine.SignInWithApple.SignInWithApple get_SignInWithApple(); // 0x06008E38
        private System.Void OnSingedInWithApple(CallbackArgs args, Type#6799 onObtained); // 0x06008E39
        public virtual System.String get_Id(); // 0x06008E3A
        private virtual System.Void Creobit.Backend.Auth.IOpenIdProvider.RequestToken(Type#6799 onObtained, Type#28971 forceRefresh); // 0x06008E3B
        private System.Void CheckCredentialStatus(Type#6222 onStatusCallback); // 0x06008E3C

        // Token: 0x020015E4 | TypeDefIndex: 5602
        private struct AppleCredentials
        {
            Type#45734 UserId; // 0x04004582
            Type#45734 Token; // 0x04004583
            public System.Void .ctor(System.String userId, System.String token); // 0x06008E3D
            public System.Boolean IsNull(); // 0x06008E3E
            public virtual System.String ToString(); // 0x06008E3F
        }

        // Token: 0x020015E5 | TypeDefIndex: 5603
        private class AppleIdCacher
        {
            Type#45723 _prefsKey; // 0x04004584
            public System.Void Save(AppleCredentials creds); // 0x06008E40
            public AppleCredentials Load(); // 0x06008E41
            private System.String ExtractValue(ExternalJson.JsonObject data, System.String key); // 0x06008E42
            public System.Void .ctor(); // 0x06008E43
        }

        // Token: 0x020015E6 | TypeDefIndex: 5604
        private sealed class <>c__DisplayClass11_0
        {
            Type#6801 onObtained; // 0x04004585
            Type#27868 <>4__this; // 0x04004586
            public System.Void .ctor(); // 0x06008E44
            internal System.Void <Creobit.Backend.Auth.IOpenIdProvider.RequestToken>b__0(System.Boolean loggedIn); // 0x06008E45
            internal System.Void <Creobit.Backend.Auth.IOpenIdProvider.RequestToken>g__SignIn|1(); // 0x06008E46
            internal System.Void <Creobit.Backend.Auth.IOpenIdProvider.RequestToken>b__2(CallbackArgs args); // 0x06008E47
        }

        // Token: 0x020015E7 | TypeDefIndex: 5605
        private sealed class <>c__DisplayClass12_0
        {
            Type#27868 <>4__this; // 0x04004587
            Type#23231 onErrorCallback; // 0x04004588
            Type#6225 onStatusCallback; // 0x04004589
            public System.Void .ctor(); // 0x06008E48
            internal System.Void <CheckCredentialStatus>b__0(CallbackArgs args); // 0x06008E49
            internal System.Void <CheckCredentialStatus>b__1(CallbackArgs args); // 0x06008E4A
        }
    }

    // Token: 0x020015E8 | TypeDefIndex: 5607
    public static class RegisteredPlayfabOpenIdProviders
    {
        Type#45735 _apple; // 0x0400458A
        System.String Apple { get; } // 0x17002459
        System.String EpicGames { get; } // 0x1700245A
        public static System.String get_Apple(); // 0x06008E4B
        public static System.String get_EpicGames(); // 0x06008E4C
        private static System.Void .cctor(); // 0x06008E4D
    }

}