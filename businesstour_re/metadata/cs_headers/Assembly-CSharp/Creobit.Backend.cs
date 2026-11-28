// Assembly: Assembly-CSharp.dll

namespace Creobit.Backend
{
    // Token: 0x020015C2 | TypeDefIndex: 5572
    public sealed class CompositeAccount : BusinessTour.Entity, Creobit.Backend.IAccountManager, Creobit.Backend.IAccountManagement, Creobit.Backend.Auth.IPlayFabAuth, Creobit.Backend.Auth.IAuth, Creobit.Backend.Link.IBasicLink
    {
        Type#16220 AuthenticationMethods; // 0x04004532
        Type#34962 _currentAccount; // 0x04004533
        Creobit.Backend.IAccountManagement Creobit.Backend.IAccountManager.Default { get; } // 0x1700244B
        Type#12323 Creobit.Backend.IAccountManager.Supported { get; } // 0x1700244C
        Creobit.Backend.Auth.IPlayFabAuth Creobit.Backend.IAccountManagement.Auth { get; } // 0x1700244D
        Creobit.Backend.Link.IBasicLink Creobit.Backend.IAccountManagement.Link { get; } // 0x1700244E
        PlayFab.ClientModels.LoginResult Creobit.Backend.Auth.IPlayFabAuth.LoginResult { get; set; } // 0x1700244F
        System.String Creobit.Backend.Auth.IPlayFabAuth.TitleId { get; } // 0x17002450
        System.Boolean Creobit.Backend.Auth.IAuth.IsLoggedIn { get; } // 0x17002451
        public System.Void .ctor(BusinessTour.IContext context, Type#16219 authenticationMethods); // 0x06008DB9
        private System.Void OnAccountTypeChanged(System.Object sender, BusinessTour.AccountType type); // 0x06008DBA
        private Creobit.Backend.IAccountManagement GetAccountManagenent(BusinessTour.AccountType type); // 0x06008DBB
        private System.Void RequestAccountType(Type#6189 handler); // 0x06008DBC
        private System.Void Login(BusinessTour.AccountType type, System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x06008DBD
        private virtual Creobit.Backend.IAccountManagement Creobit.Backend.IAccountManager.get_Default(); // 0x06008DBE
        private virtual Type#12323 Creobit.Backend.IAccountManager.get_Supported(); // 0x06008DBF
        private virtual Creobit.Backend.IAccountManagement Creobit.Backend.IAccountManager.Get(BusinessTour.AccountType type); // 0x06008DC0
        private virtual Creobit.Backend.Auth.IPlayFabAuth Creobit.Backend.IAccountManagement.get_Auth(); // 0x06008DC1
        private virtual Creobit.Backend.Link.IBasicLink Creobit.Backend.IAccountManagement.get_Link(); // 0x06008DC2
        private virtual PlayFab.ClientModels.LoginResult Creobit.Backend.Auth.IPlayFabAuth.get_LoginResult(); // 0x06008DC3
        private virtual System.Void Creobit.Backend.Auth.IPlayFabAuth.set_LoginResult(PlayFab.ClientModels.LoginResult value); // 0x06008DC4
        private virtual System.String Creobit.Backend.Auth.IPlayFabAuth.get_TitleId(); // 0x06008DC5
        private virtual System.Boolean Creobit.Backend.Auth.IAuth.get_IsLoggedIn(); // 0x06008DC6
        private virtual System.Void Creobit.Backend.Auth.IAuth.Login(System.Boolean doCreateAccount, System.Action onComplete, System.Action onFailure); // 0x06008DC7
        private virtual System.Void Creobit.Backend.Auth.IAuth.Logout(System.Action onComplete, System.Action onFailure); // 0x06008DC8
        private virtual System.Boolean Creobit.Backend.Link.IBasicLink.CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x06008DC9
        private virtual System.Void Creobit.Backend.Link.IBasicLink.Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x06008DCA
        private virtual System.Void Creobit.Backend.Link.IBasicLink.Unlink(System.Action onComplete, System.Action onFailure); // 0x06008DCB

        // Token: 0x020015C3 | TypeDefIndex: 5569
        private sealed class <>c
        {
            Type#52094 <>9; // 0x04004534
            Type#10340 <>9__5_0; // 0x04004535
            private static System.Void .cctor(); // 0x06008DCC
            public System.Void .ctor(); // 0x06008DCD
            internal BusinessTour.AccountType <RequestAccountType>b__5_0(BusinessTour.AccountType item); // 0x06008DCE
        }

        // Token: 0x020015C4 | TypeDefIndex: 5570
        private sealed class <>c__DisplayClass23_0
        {
            Type#30321 <>4__this; // 0x04004536
            Type#28953 doCreateAccount; // 0x04004537
            Type#27436 onComplete; // 0x04004538
            Type#27436 onFailure; // 0x04004539
            public System.Void .ctor(); // 0x06008DCF
            internal System.Void <Creobit.Backend.Auth.IAuth.Login>b__0(BusinessTour.AccountType type); // 0x06008DD0
        }

        // Token: 0x020015C5 | TypeDefIndex: 5571
        private sealed class <>c__DisplayClass6_0
        {
            Type#30321 <>4__this; // 0x0400453A
            Type#27403 type; // 0x0400453B
            Type#34963 account; // 0x0400453C
            Type#27436 onComplete; // 0x0400453D
            Type#27436 onFailure; // 0x0400453E
            public System.Void .ctor(); // 0x06008DD1
            internal System.Void <Login>g__OnSuccess|0(); // 0x06008DD2
            internal System.Void <Login>g__OnAccountSwitched|1(BusinessTour.AccountSwitcherResult result); // 0x06008DD3
        }
    }

    // Token: 0x020015C6 | TypeDefIndex: 5573
    public interface IAccountManager
    {
        Creobit.Backend.IAccountManagement Default { get; } // 0x17002452
        Type#12323 Supported { get; } // 0x17002453
        Creobit.Backend.IAccountManagement get_Default(); // 0x06008DD4
        Type#12323 get_Supported(); // 0x06008DD5
        Creobit.Backend.IAccountManagement Get(BusinessTour.AccountType type); // 0x06008DD6
    }

}