// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.Store
{
    // Token: 0x02000027 | TypeDefIndex: 20554
    public interface IPrice : Creobit.Backend.IIdentifiable
    {
        System.String CurrencyCode { get; } // 0x1700000D
        System.UInt32 Value { get; } // 0x1700000E
        System.String get_CurrencyCode(); // 0x06000058
        System.UInt32 get_Value(); // 0x06000059
        System.String GetRealMoneyTextPrice(); // 0x0600005A
        Creobit.Backend.Store.IPrice AddMultiplier(System.UInt32 multiplier); // 0x0600005B
    }

    // Token: 0x02000028 | TypeDefIndex: 20555
    public interface IProduct : Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
    }

    // Token: 0x02000029 | TypeDefIndex: 20556
    public interface IPurchasable
    {
        Creobit.Backend.Store.IPrice Price { get; } // 0x1700000F
        Creobit.Backend.Store.IPrice get_Price(); // 0x0600005C
        System.Void Purchase(System.Action onComplete, System.Action onFailure); // 0x0600005D
    }

    // Token: 0x0200002A | TypeDefIndex: 20557
    public interface IPurchasableItem : Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
    }

    // Token: 0x0200002B | TypeDefIndex: 20558
    public interface IRestorableStore : Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable
    {
        System.Void RestorePurchases(Type#6134 onComplete, System.Action onFailure); // 0x0600005E
    }

    // Token: 0x0200002C | TypeDefIndex: 20559
    public interface IStore : Creobit.Backend.IRefreshable
    {
        Type#12426 Products { get; } // 0x17000010
        Type#12433 Subscriptions { get; } // 0x17000011
        System.Boolean TransactionIsInProgress { get; } // 0x17000012
        System.String TaxText { get; } // 0x17000013
        Type#12426 get_Products(); // 0x0600005F
        Type#12433 get_Subscriptions(); // 0x06000060
        System.Boolean get_TransactionIsInProgress(); // 0x06000061
        System.String get_TaxText(); // 0x06000062
    }

    // Token: 0x0200002D | TypeDefIndex: 20560
    public interface ISubscription : Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#19066 ExpireDate { get; } // 0x17000014
        System.Boolean IsCanceled { get; } // 0x17000015
        System.Boolean IsExpired { get; } // 0x17000016
        System.Boolean IsSubscribed { get; } // 0x17000017
        System.Boolean IsIntroductoryOffer { get; } // 0x17000018
        Type#19131 TrialDuration { get; } // 0x17000019
        System.String Notice { get; } // 0x1700001A
        Type#19066 get_ExpireDate(); // 0x06000063
        System.Boolean get_IsCanceled(); // 0x06000064
        System.Boolean get_IsExpired(); // 0x06000065
        System.Boolean get_IsSubscribed(); // 0x06000066
        System.Boolean get_IsIntroductoryOffer(); // 0x06000067
        Type#19131 get_TrialDuration(); // 0x06000068
        System.String get_Notice(); // 0x06000069
    }

    // Token: 0x0200002E | TypeDefIndex: 20561
    public class NullStore : Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable
    {
        Type#12426 Products { get; } // 0x1700001B
        Type#12433 Subscriptions { get; } // 0x1700001C
        System.Boolean TransactionIsInProgress { get; } // 0x1700001D
        System.String TaxText { get; } // 0x1700001E
        public virtual Type#12426 get_Products(); // 0x0600006A
        public virtual Type#12433 get_Subscriptions(); // 0x0600006B
        public virtual System.Boolean get_TransactionIsInProgress(); // 0x0600006C
        public virtual System.String get_TaxText(); // 0x0600006D
        public virtual System.Void Refresh(System.Action onComplete, System.Action onFailure); // 0x0600006E
        public System.Void .ctor(); // 0x0600006F
    }

    // Token: 0x0200002F | TypeDefIndex: 20562
    public class Price : Creobit.Backend.Store.IPrice, Creobit.Backend.IIdentifiable
    {
        Type#45734 Id; // 0x04000049
        Type#45734 CurrencyCode; // 0x0400004A
        Type#48202 Value; // 0x0400004B
        System.String Creobit.Backend.IIdentifiable.Id { get; } // 0x1700001F
        System.String Creobit.Backend.Store.IPrice.CurrencyCode { get; } // 0x17000020
        System.UInt32 Creobit.Backend.Store.IPrice.Value { get; } // 0x17000021
        private virtual System.String Creobit.Backend.IIdentifiable.get_Id(); // 0x06000070
        private virtual System.String Creobit.Backend.Store.IPrice.get_CurrencyCode(); // 0x06000071
        private virtual System.UInt32 Creobit.Backend.Store.IPrice.get_Value(); // 0x06000072
        internal System.Void .ctor(System.String id, System.String currencyCode, System.UInt32 value); // 0x06000073
        public virtual Creobit.Backend.Store.IPrice AddMultiplier(System.UInt32 multiplier); // 0x06000074
        public virtual System.String ToString(); // 0x06000075
        public virtual System.String GetRealMoneyTextPrice(); // 0x06000076
    }

    // Token: 0x02000030 | TypeDefIndex: 20563
    public class Product : Creobit.Backend.Store.PurchasableItem, Creobit.Backend.Store.IProduct, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#7149 _purchaseDelegate; // 0x0400004C
        public System.Void .ctor(System.String id, Creobit.Backend.Store.IPrice price); // 0x06000077
        public virtual System.String ToString(); // 0x06000078
    }

    // Token: 0x02000031 | TypeDefIndex: 20564
    public abstract class PurchasableItem : Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#45733 Id; // 0x0400004D
        Type#36765 Price; // 0x0400004E
        Type#7151 _purchaseDelegate; // 0x0400004F
        Creobit.Backend.Store.IPrice Creobit.Backend.Store.IPurchasable.Price { get; } // 0x17000022
        System.String Creobit.Backend.IIdentifiable.Id { get; } // 0x17000023
        Type#7150 PurchaseDelegate { get; set; } // 0x17000024
        private virtual Creobit.Backend.Store.IPrice Creobit.Backend.Store.IPurchasable.get_Price(); // 0x06000079
        private virtual System.Void Creobit.Backend.Store.IPurchasable.Purchase(System.Action onComplete, System.Action onFailure); // 0x0600007A
        private virtual System.String Creobit.Backend.IIdentifiable.get_Id(); // 0x0600007B
        protected System.Void .ctor(System.String id, Creobit.Backend.Store.IPrice price); // 0x0600007C
        public Type#7150 get_PurchaseDelegate(); // 0x0600007D
        public System.Void set_PurchaseDelegate(Type#7150 value); // 0x0600007E
        private System.Void Purchase(Creobit.Backend.Store.IPurchasableItem product, System.Action onComplete, System.Action onFailure); // 0x0600007F
    }

    // Token: 0x02000032 | TypeDefIndex: 20565
    internal class Subscription : Creobit.Backend.Store.PurchasableItem, Creobit.Backend.Store.ISubscription, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#10529 _getExpireDateDelegate; // 0x04000050
        Type#10534 _isCanceledDelegate; // 0x04000051
        Type#10534 _isExpiredDelegate; // 0x04000052
        Type#10534 _isSubscribedDelegate; // 0x04000053
        Type#10532 _trialDurationDelegate; // 0x04000054
        Type#10534 _isTrialDelegate; // 0x04000055
        Type#19066 Creobit.Backend.Store.ISubscription.ExpireDate { get; } // 0x17000025
        System.Boolean Creobit.Backend.Store.ISubscription.IsCanceled { get; } // 0x17000026
        System.Boolean Creobit.Backend.Store.ISubscription.IsExpired { get; } // 0x17000027
        System.Boolean Creobit.Backend.Store.ISubscription.IsSubscribed { get; } // 0x17000028
        Type#19131 Creobit.Backend.Store.ISubscription.TrialDuration { get; } // 0x17000029
        System.Boolean Creobit.Backend.Store.ISubscription.IsIntroductoryOffer { get; } // 0x1700002A
        System.String Creobit.Backend.Store.ISubscription.Notice { get; } // 0x1700002B
        Type#10528 GetExpireDateDelegate { get; set; } // 0x1700002C
        Type#10533 IsCanceledDelegate { get; set; } // 0x1700002D
        Type#10533 IsExpiredDelegate { get; set; } // 0x1700002E
        Type#10533 IsSubscribedDelegate { get; set; } // 0x1700002F
        Type#10531 TrialDurationDelegate { get; set; } // 0x17000030
        Type#10533 IsTrialDelegate { get; set; } // 0x17000031
        public virtual System.String ToString(); // 0x06000080
        private virtual Type#19066 Creobit.Backend.Store.ISubscription.get_ExpireDate(); // 0x06000081
        private virtual System.Boolean Creobit.Backend.Store.ISubscription.get_IsCanceled(); // 0x06000082
        private virtual System.Boolean Creobit.Backend.Store.ISubscription.get_IsExpired(); // 0x06000083
        private virtual System.Boolean Creobit.Backend.Store.ISubscription.get_IsSubscribed(); // 0x06000084
        private virtual Type#19131 Creobit.Backend.Store.ISubscription.get_TrialDuration(); // 0x06000085
        private virtual System.Boolean Creobit.Backend.Store.ISubscription.get_IsIntroductoryOffer(); // 0x06000086
        private virtual System.String Creobit.Backend.Store.ISubscription.get_Notice(); // 0x06000087
        public System.Void .ctor(System.String id, Creobit.Backend.Store.IPrice price); // 0x06000088
        public Type#10528 get_GetExpireDateDelegate(); // 0x06000089
        public System.Void set_GetExpireDateDelegate(Type#10528 value); // 0x0600008A
        public Type#10533 get_IsCanceledDelegate(); // 0x0600008B
        public System.Void set_IsCanceledDelegate(Type#10533 value); // 0x0600008C
        public Type#10533 get_IsExpiredDelegate(); // 0x0600008D
        public System.Void set_IsExpiredDelegate(Type#10533 value); // 0x0600008E
        public Type#10533 get_IsSubscribedDelegate(); // 0x0600008F
        public System.Void set_IsSubscribedDelegate(Type#10533 value); // 0x06000090
        public Type#10531 get_TrialDurationDelegate(); // 0x06000091
        public System.Void set_TrialDurationDelegate(Type#10531 value); // 0x06000092
        public Type#10533 get_IsTrialDelegate(); // 0x06000093
        public System.Void set_IsTrialDelegate(Type#10533 value); // 0x06000094
        private Type#19066 GetExpireDate(Creobit.Backend.Store.ISubscription subscription); // 0x06000095
        private System.Boolean IsCanceled(Creobit.Backend.Store.ISubscription subscription); // 0x06000096
        private System.Boolean IsExpired(Creobit.Backend.Store.ISubscription subscription); // 0x06000097
        private System.Boolean IsSubscribed(Creobit.Backend.Store.ISubscription subscription); // 0x06000098
        private Type#19131 GetTrialDuration(Creobit.Backend.Store.ISubscription subscription); // 0x06000099
        private System.Boolean IsTrial(Creobit.Backend.Store.ISubscription subscription); // 0x0600009A
    }

}