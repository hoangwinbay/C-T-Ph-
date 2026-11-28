// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.Wallet
{
    // Token: 0x02000009 | TypeDefIndex: 19869
    public interface IPlayFabWallet : Creobit.Backend.Wallet.IWallet, Creobit.Backend.IRefreshable
    {
        Type#12312 CurrencyMap { get; } // 0x17000007
        Type#12312 get_CurrencyMap(); // 0x06000014
    }

    // Token: 0x0200000A | TypeDefIndex: 19874
    public sealed class PlayFabWallet : Creobit.Backend.Wallet.IPlayFabWallet, Creobit.Backend.Wallet.IWallet, Creobit.Backend.IRefreshable
    {
        Type#13710 _currencies; // 0x0400000C
        Type#11777 _virtualCurrencies; // 0x0400000D
        Type#11804 _virtualCurrencyRechargeTimes; // 0x0400000E
        Type#12313 _currencyMap; // 0x0400000F
        Type#35759 _exceptionHandler; // 0x04000010
        Type#36642 _playFabErrorHandler; // 0x04000011
        Type#12394 Creobit.Backend.Wallet.IWallet.Currencies { get; } // 0x17000008
        Type#12312 Creobit.Backend.Wallet.IPlayFabWallet.CurrencyMap { get; } // 0x17000009
        Type#13709 Currencies { get; set; } // 0x1700000A
        Type#12312 CurrencyMap { get; set; } // 0x1700000B
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x1700000C
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x1700000D
        Type#11776 VirtualCurrencies { get; set; } // 0x1700000E
        Type#11803 VirtualCurrencyRechargeTimes { get; set; } // 0x1700000F
        public virtual System.String ToString(); // 0x06000015
        private virtual System.Void Creobit.Backend.IRefreshable.Refresh(System.Action onComplete, System.Action onFailure); // 0x06000016
        private virtual Type#12394 Creobit.Backend.Wallet.IWallet.get_Currencies(); // 0x06000017
        private virtual Type#12312 Creobit.Backend.Wallet.IPlayFabWallet.get_CurrencyMap(); // 0x06000018
        private Type#13709 get_Currencies(); // 0x06000019
        private System.Void set_Currencies(Type#13709 value); // 0x0600001A
        public Type#12312 get_CurrencyMap(); // 0x0600001B
        public System.Void set_CurrencyMap(Type#12312 value); // 0x0600001C
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x0600001D
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x0600001E
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x0600001F
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x06000020
        private Type#11776 get_VirtualCurrencies(); // 0x06000021
        private System.Void set_VirtualCurrencies(Type#11776 value); // 0x06000022
        private Type#11803 get_VirtualCurrencyRechargeTimes(); // 0x06000023
        private System.Void set_VirtualCurrencyRechargeTimes(Type#11803 value); // 0x06000024
        private System.Void Consume(Creobit.Backend.Wallet.ICurrency currency, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000025
        private System.Void Grant(Creobit.Backend.Wallet.ICurrency currency, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000026
        private System.Void UpdateCurrencies(); // 0x06000027
        internal System.Void UpdatePlayFabVirtualCurrency(System.String virtualCurrencyId, System.Int32 count); // 0x06000028
        public System.Void .ctor(); // 0x06000029
        private Type#17926 <UpdateCurrencies>g__CreateCurrencies|32_0(); // 0x0600002A

        // Token: 0x0200000B | TypeDefIndex: 19870
        private sealed class <>c__DisplayClass1_0
        {
            Type#42132 <>4__this; // 0x04000012
            Type#27436 onComplete; // 0x04000013
            Type#27436 onFailure; // 0x04000014
            public System.Void .ctor(); // 0x0600002B
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__0(PlayFab.ClientModels.GetPlayerCombinedInfoResult result); // 0x0600002C
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__1(PlayFab.PlayFabError error); // 0x0600002D
        }

        // Token: 0x0200000C | TypeDefIndex: 19871
        private sealed class <>c__DisplayClass30_0
        {
            Type#42132 <>4__this; // 0x04000015
            Type#27436 onComplete; // 0x04000016
            Type#27436 onFailure; // 0x04000017
            public System.Void .ctor(); // 0x0600002E
            internal System.Void <Consume>b__0(PlayFab.ClientModels.ModifyUserVirtualCurrencyResult result); // 0x0600002F
            internal System.Void <Consume>b__1(PlayFab.PlayFabError error); // 0x06000030
        }

        // Token: 0x0200000D | TypeDefIndex: 19872
        private sealed class <>c__DisplayClass31_0
        {
            Type#42132 <>4__this; // 0x04000018
            Type#27436 onComplete; // 0x04000019
            Type#27436 onFailure; // 0x0400001A
            public System.Void .ctor(); // 0x06000031
            internal System.Void <Grant>b__0(PlayFab.ClientModels.ModifyUserVirtualCurrencyResult result); // 0x06000032
            internal System.Void <Grant>b__1(PlayFab.PlayFabError error); // 0x06000033
        }

        // Token: 0x0200000E | TypeDefIndex: 19873
        private sealed class <>c__DisplayClass32_0
        {
            Type#45727 CurrencyId; // 0x0400001B
            public System.Void .ctor(); // 0x06000034
            internal System.Boolean <UpdateCurrencies>b__1(Creobit.Backend.Wallet.ICurrency x); // 0x06000035
        }
    }

    // Token: 0x0200000F | TypeDefIndex: 19875
    public static class PlayFabWalletExtensions
    {
        public static System.String FindCurrencyId(Creobit.Backend.Wallet.IPlayFabWallet self, System.String playFabVirtualCurrencyId); // 0x06000036
        public static System.String FindPlayFabVirtualCurrencyId(Creobit.Backend.Wallet.IPlayFabWallet self, System.String currencyId); // 0x06000037
    }

}