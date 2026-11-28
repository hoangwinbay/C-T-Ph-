// Assembly: Creobit.Backend.Unity.dll

namespace Creobit.Backend.Store
{
    // Token: 0x02000004 | TypeDefIndex: 20267
    internal struct AppleJson
    {
        Type#45723 numberOfUnits; // 0x04000006
        Type#45723 unit; // 0x04000007
        Type#19131 TrialDuration { get; } // 0x17000001
        public Type#19131 get_TrialDuration(); // 0x06000003
        private System.Int32 GetUnitDuration(); // 0x06000004
    }

    // Token: 0x02000005 | TypeDefIndex: 20268
    public interface IUnityProduct : Creobit.Backend.Store.IProduct, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        UnityEngine.Purchasing.Product NativeProduct { get; } // 0x17000002
        UnityEngine.Purchasing.Product get_NativeProduct(); // 0x06000005
    }

    // Token: 0x02000006 | TypeDefIndex: 20269
    public interface IUnityStore : Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable
    {
        Type#12309 ProductMap { get; } // 0x17000003
        Type#12312 SubscriptionMap { get; } // 0x17000004
        Type#12309 get_ProductMap(); // 0x06000006
        Type#12312 get_SubscriptionMap(); // 0x06000007
    }

    // Token: 0x02000007 | TypeDefIndex: 20270
    public interface IUnitySubscription : Creobit.Backend.Store.ISubscription, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        UnityEngine.Purchasing.Product NativeProduct { get; } // 0x17000005
        UnityEngine.Purchasing.Product get_NativeProduct(); // 0x06000008
    }

    // Token: 0x02000008 | TypeDefIndex: 20271
    internal sealed class UnityProduct : Creobit.Backend.Store.Product, Creobit.Backend.Store.IUnityProduct, Creobit.Backend.Store.IProduct, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#42580 <NativeProduct>k__BackingField; // 0x04000008
        UnityEngine.Purchasing.Product Creobit.Backend.Store.IUnityProduct.NativeProduct { get; } // 0x17000006
        UnityEngine.Purchasing.Product NativeProduct { get; set; } // 0x17000007
        private virtual UnityEngine.Purchasing.Product Creobit.Backend.Store.IUnityProduct.get_NativeProduct(); // 0x06000009
        public System.Void .ctor(System.String id, Creobit.Backend.Store.IPrice price); // 0x0600000A
        public UnityEngine.Purchasing.Product get_NativeProduct(); // 0x0600000B
        public System.Void set_NativeProduct(UnityEngine.Purchasing.Product value); // 0x0600000C
    }

    // Token: 0x02000009 | TypeDefIndex: 20287
    public abstract class UnityStore : Creobit.Backend.Store.IUnityStore, Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable, Creobit.Backend.Store.IRestorableStore
    {
        Type#21540 RestoredPurchases; // 0x04000009
        Type#13732 _products; // 0x0400000A
        Type#58609 _storeListener; // 0x0400000B
        Type#13734 _subscription; // 0x0400000C
        Type#12310 _productMap; // 0x0400000D
        Type#12313 _subscriptionMap; // 0x0400000E
        Type#35759 _exceptionHandler; // 0x0400000F
        Type#28949 _transactionInProgress; // 0x04000010
        Type#45723 _pendingSubscriptionNativeProductId; // 0x04000011
        Type#6709 _pendingSubscriptionCompleteAsSuccess; // 0x04000012
        Type#8497 AppleJwsByTransactionId; // 0x04000013
        Type#35777 <ExtensionProvider>k__BackingField; // 0x04000014
        Type#37176 <StoreController>k__BackingField; // 0x04000015
        System.String TaxText { get; } // 0x17000008
        Type#12309 Creobit.Backend.Store.IUnityStore.ProductMap { get; } // 0x17000009
        Type#12312 Creobit.Backend.Store.IUnityStore.SubscriptionMap { get; } // 0x1700000A
        Type#12426 Creobit.Backend.Store.IStore.Products { get; } // 0x1700000B
        Type#12433 Creobit.Backend.Store.IStore.Subscriptions { get; } // 0x1700000C
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x1700000D
        UnityEngine.Purchasing.IExtensionProvider ExtensionProvider { get; set; } // 0x1700000E
        Type#12309 ProductMap { get; set; } // 0x1700000F
        Type#13731 Products { get; set; } // 0x17000010
        UnityEngine.Purchasing.IStoreController StoreController { get; set; } // 0x17000011
        Type#12312 SubscriptionMap { get; set; } // 0x17000012
        Type#13733 Subscriptions { get; set; } // 0x17000013
        System.Boolean TransactionIsInProgress { get; } // 0x17000014
        public virtual System.String get_TaxText(); // 0x0600000D
        public static System.Boolean TryTakeAppleJwsReceipt(System.String transactionId, Type#24856 jwsReceiptData); // 0x0600000E
        private virtual Type#12309 Creobit.Backend.Store.IUnityStore.get_ProductMap(); // 0x0600000F
        private virtual Type#12312 Creobit.Backend.Store.IUnityStore.get_SubscriptionMap(); // 0x06000010
        private virtual Type#12426 Creobit.Backend.Store.IStore.get_Products(); // 0x06000011
        private virtual Type#12433 Creobit.Backend.Store.IStore.get_Subscriptions(); // 0x06000012
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x06000013
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x06000014
        protected UnityEngine.Purchasing.IExtensionProvider get_ExtensionProvider(); // 0x06000015
        private System.Void set_ExtensionProvider(UnityEngine.Purchasing.IExtensionProvider value); // 0x06000016
        public Type#12309 get_ProductMap(); // 0x06000017
        public System.Void set_ProductMap(Type#12309 value); // 0x06000018
        private Type#13731 get_Products(); // 0x06000019
        private System.Void set_Products(Type#13731 value); // 0x0600001A
        protected UnityEngine.Purchasing.IStoreController get_StoreController(); // 0x0600001B
        private System.Void set_StoreController(UnityEngine.Purchasing.IStoreController value); // 0x0600001C
        public Type#12312 get_SubscriptionMap(); // 0x0600001D
        public System.Void set_SubscriptionMap(Type#12312 value); // 0x0600001E
        private Type#13733 get_Subscriptions(); // 0x0600001F
        private System.Void set_Subscriptions(Type#13733 value); // 0x06000020
        public virtual System.Boolean get_TransactionIsInProgress(); // 0x06000021
        private virtual System.Void Creobit.Backend.IRefreshable.Refresh(System.Action onComplete, System.Action onFailure); // 0x06000022
        private virtual System.Void Creobit.Backend.Store.IRestorableStore.RestorePurchases(Type#6134 onComplete, System.Action onFailure); // 0x06000023
        private System.Void RestorePurchase(System.Object sender, ProcessPurchaseEventArgs eventArgs); // 0x06000024
        private System.Void TryCompletePendingSubscriptionFromRestoredReceipt(System.String nativeProductId, UnityEngine.Purchasing.Product nativeProduct); // 0x06000025
        private System.Void BeginPendingPurchaseEntitlementCheck(UnityEngine.Purchasing.Product nativeProduct); // 0x06000026
        private static System.Boolean TryGetSubscriptionInfo(UnityEngine.Purchasing.Product nativeProduct, Type#24879 subscriptionInfo); // 0x06000027
        private static System.Boolean IsActivelySubscribedFromParsedReceipt(UnityEngine.Purchasing.Product nativeProduct); // 0x06000028
        private static System.Boolean IsStoreEntitledStatus(Type#19091 status); // 0x06000029
        private System.Void ClearPendingSubscriptionPurchase(); // 0x0600002A
        protected virtual UnityEngine.Purchasing.ConfigurationBuilder CreateConfigurationBuilder(); // 0x0600002B
        private Type#19066 GetExpireDate(Creobit.Backend.Store.ISubscription subscription); // 0x0600002C
        private System.Boolean IsCanceled(Creobit.Backend.Store.ISubscription subscription); // 0x0600002D
        private System.Boolean IsExpired(Creobit.Backend.Store.ISubscription subscription); // 0x0600002E
        private System.Boolean IsSubscribed(Creobit.Backend.Store.ISubscription subscription); // 0x0600002F
        private Type#19131 GetTrialDuration(Creobit.Backend.Store.ISubscription subscription, System.String nativeProductId); // 0x06000030
        private System.Boolean IsTrial(Creobit.Backend.Store.ISubscription subscription, System.String nativeProductId); // 0x06000031
        private Type#12328 GetAppleReceipts(System.String nativeProductId); // 0x06000032
        private System.Void PurchaseProduct(Creobit.Backend.Store.IPurchasableItem purchasableItem, System.Action onComplete, System.Action onFailure); // 0x06000033
        private System.Void PurchaseSubscription(Creobit.Backend.Store.IPurchasableItem subscription, System.Action onComplete, System.Action onFailure); // 0x06000034
        private static System.Boolean IsAlreadyOwnedFailure(UnityEngine.Purchasing.PurchaseFailureReason reason); // 0x06000035
        private System.Void UpdateProducts(); // 0x06000036
        private System.Void UpdateSubscriptions(); // 0x06000037
        protected System.Void .ctor(); // 0x06000038
        private static System.Void .cctor(); // 0x06000039
        private Type#17967 <UpdateProducts>g__CreateProducts|67_0(); // 0x0600003A
        private Type#17974 <UpdateSubscriptions>g__CreateSubscriptions|68_0(); // 0x0600003B

        // Token: 0x0200000A | TypeDefIndex: 20273
        private sealed class StoreListener : UnityEngine.Purchasing.IStoreListener
        {
            Type#9515 Initialized; // 0x04000016
            Type#9512 InitializeFailed; // 0x04000017
            Type#9521 PurchaseFailed; // 0x04000018
            Type#9518 ProcessPurchase; // 0x04000019
            event Type#9514 Initialized; // 0x14000001
            event Type#9511 InitializeFailed; // 0x14000002
            event Type#9520 PurchaseFailed; // 0x14000003
            event Type#9517 ProcessPurchase; // 0x14000004
            private virtual System.Void UnityEngine.Purchasing.IStoreListener.OnInitialized(UnityEngine.Purchasing.IStoreController controller, UnityEngine.Purchasing.IExtensionProvider provider); // 0x0600003C
            private virtual System.Void UnityEngine.Purchasing.IStoreListener.OnInitializeFailed(UnityEngine.Purchasing.InitializationFailureReason reason); // 0x0600003D
            private virtual System.Void UnityEngine.Purchasing.IStoreListener.OnInitializeFailed(UnityEngine.Purchasing.InitializationFailureReason reason, System.String error); // 0x0600003E
            private virtual System.Void UnityEngine.Purchasing.IStoreListener.OnPurchaseFailed(UnityEngine.Purchasing.Product product, UnityEngine.Purchasing.PurchaseFailureReason reason); // 0x0600003F
            private virtual UnityEngine.Purchasing.PurchaseProcessingResult UnityEngine.Purchasing.IStoreListener.ProcessPurchase(UnityEngine.Purchasing.PurchaseEventArgs purchaseEventArgs); // 0x06000040
            private static System.Void TryCaptureAppleJwsReceipt(UnityEngine.Purchasing.Product product); // 0x06000041
            private static UnityEngine.Purchasing.PendingOrder FindPendingOrder(UnityEngine.Purchasing.Product product); // 0x06000042
            private System.Boolean ValidatePurchase(UnityEngine.Purchasing.PurchaseEventArgs args); // 0x06000043
            public System.Void add_Initialized(Type#9514 value); // 0x06000044
            public System.Void remove_Initialized(Type#9514 value); // 0x06000045
            public System.Void add_InitializeFailed(Type#9511 value); // 0x06000046
            public System.Void remove_InitializeFailed(Type#9511 value); // 0x06000047
            public System.Void add_PurchaseFailed(Type#9520 value); // 0x06000048
            public System.Void remove_PurchaseFailed(Type#9520 value); // 0x06000049
            public System.Void add_ProcessPurchase(Type#9517 value); // 0x0600004A
            public System.Void remove_ProcessPurchase(Type#9517 value); // 0x0600004B
            public System.Void .ctor(); // 0x0600004C

            // Token: 0x0200000B | TypeDefIndex: 20272
            private sealed class <>c
            {
                Type#59793 <>9; // 0x0400001A
                Type#9516 <>9__20_0; // 0x0400001B
                Type#9513 <>9__20_1; // 0x0400001C
                Type#9522 <>9__20_2; // 0x0400001D
                Type#9519 <>9__20_3; // 0x0400001E
                private static System.Void .cctor(); // 0x0600004D
                public System.Void .ctor(); // 0x0600004E
                internal System.Void <.ctor>b__20_0(System.Object <p0>, InitializedEventArgs <p1>); // 0x0600004F
                internal System.Void <.ctor>b__20_1(System.Object <p0>, InitializeFailedEventArgs <p1>); // 0x06000050
                internal System.Void <.ctor>b__20_2(System.Object <p0>, PurchaseFailedEventArgs <p1>); // 0x06000051
                internal System.Void <.ctor>b__20_3(System.Object <p0>, ProcessPurchaseEventArgs <p1>); // 0x06000052
            }
        }

        // Token: 0x0200000C | TypeDefIndex: 20274
        private sealed class InitializedEventArgs : System.EventArgs
        {
            Type#35778 ExtensionProvider; // 0x0400001F
            Type#37177 StoreController; // 0x04000020
            public System.Void .ctor(UnityEngine.Purchasing.IStoreController controller, UnityEngine.Purchasing.IExtensionProvider provider); // 0x06000053
        }

        // Token: 0x0200000D | TypeDefIndex: 20275
        private sealed class InitializeFailedEventArgs : System.EventArgs
        {
            Type#37737 InitializationFailureReason; // 0x04000021
            public System.Void .ctor(UnityEngine.Purchasing.InitializationFailureReason reason); // 0x06000054
        }

        // Token: 0x0200000E | TypeDefIndex: 20276
        private sealed class ProcessPurchaseEventArgs : System.EventArgs
        {
            Type#42583 NativeProduct; // 0x04000022
            public System.Void .ctor(UnityEngine.Purchasing.Product nativeProduct); // 0x06000055
        }

        // Token: 0x0200000F | TypeDefIndex: 20277
        private sealed class PurchaseFailedEventArgs : System.EventArgs
        {
            Type#42583 NativeProduct; // 0x04000023
            Type#42853 PurchaseFailureReason; // 0x04000024
            public System.Void .ctor(UnityEngine.Purchasing.Product product, UnityEngine.Purchasing.PurchaseFailureReason reason); // 0x06000056
        }

        // Token: 0x02000010 | TypeDefIndex: 20278
        private sealed class <>c
        {
            Type#58594 <>9; // 0x04000025
            Type#10349 <>9__62_0; // 0x04000026
            private static System.Void .cctor(); // 0x06000057
            public System.Void .ctor(); // 0x06000058
            internal System.Boolean <IsTrial>b__62_0(UnityEngine.Purchasing.Security.AppleInAppPurchaseReceipt receipt); // 0x06000059
        }

        // Token: 0x02000011 | TypeDefIndex: 20279
        private sealed class <>c__DisplayClass47_0
        {
            Type#48436 <>4__this; // 0x04000027
            Type#27436 onComplete; // 0x04000028
            Type#27436 onFailure; // 0x04000029
            public System.Void .ctor(); // 0x0600005A
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__OnInitialized|0(System.Object sender, InitializedEventArgs eventArgs); // 0x0600005B
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__OnInitializeFailed|1(System.Object sender, InitializeFailedEventArgs eventArgs); // 0x0600005C
        }

        // Token: 0x02000012 | TypeDefIndex: 20280
        private sealed class <>c__DisplayClass49_0
        {
            Type#45727 productId; // 0x0400002A
            public System.Void .ctor(); // 0x0600005D
            internal System.Boolean <RestorePurchase>b__0(Creobit.Backend.Store.IProduct x); // 0x0600005E
            internal System.Boolean <RestorePurchase>b__1(Creobit.Backend.Store.ISubscription x); // 0x0600005F
        }

        // Token: 0x02000013 | TypeDefIndex: 20281
        private sealed class <>c__DisplayClass51_0
        {
            Type#45727 expectedId; // 0x0400002B
            Type#36851 purchaseService; // 0x0400002C
            Type#48436 <>4__this; // 0x0400002D
            Type#42581 nativeProduct; // 0x0400002E
            public System.Void .ctor(); // 0x06000060
            internal System.Void <BeginPendingPurchaseEntitlementCheck>g__OnEntitlement|0(UnityEngine.Purchasing.Entitlement entitlement); // 0x06000061
        }

        // Token: 0x02000014 | TypeDefIndex: 20282
        private sealed class <>c__DisplayClass63_0
        {
            Type#45727 nativeProductId; // 0x0400002F
            public System.Void .ctor(); // 0x06000062
            internal System.Boolean <GetAppleReceipts>b__0(UnityEngine.Purchasing.Security.AppleInAppPurchaseReceipt receipt); // 0x06000063
        }

        // Token: 0x02000015 | TypeDefIndex: 20283
        private sealed class <>c__DisplayClass64_0
        {
            Type#48436 <>4__this; // 0x04000030
            Type#36838 purchasableItem; // 0x04000031
            Type#27436 onComplete; // 0x04000032
            Type#27436 onFailure; // 0x04000033
            public System.Void .ctor(); // 0x06000064
            internal System.Void <PurchaseProduct>g__OnProcessPurchase|0(System.Object sender, ProcessPurchaseEventArgs eventArgs); // 0x06000065
            internal System.Void <PurchaseProduct>g__OnPurchaseFailed|1(System.Object sender, PurchaseFailedEventArgs eventArgs); // 0x06000066
        }

        // Token: 0x02000016 | TypeDefIndex: 20284
        private sealed class <>c__DisplayClass65_0
        {
            Type#28953 lostFocusDuringPurchase; // 0x04000034
            Type#28953 isCompleted; // 0x04000035
            Type#28953 entitlementRefreshInFlight; // 0x04000036
            Type#36851 purchaseServiceForRefresh; // 0x04000037
            Type#6687 onPurchasesFetched; // 0x04000038
            Type#6719 onPurchasesFetchFailed; // 0x04000039
            Type#28953 failAfterEntitlementRetriesExhausted; // 0x0400003A
            Type#6331 onCheckEntitlement; // 0x0400003B
            Type#37428 unitySubscription; // 0x0400003C
            Type#38105 entitlementCheckAttemptsRemaining; // 0x0400003D
            Type#36838 subscription; // 0x0400003E
            Type#48436 <>4__this; // 0x0400003F
            Type#27436 onComplete; // 0x04000040
            Type#27436 onFailure; // 0x04000041
            Type#44404 <>9__18; // 0x04000042
            public System.Void .ctor(); // 0x06000067
            internal System.Void <PurchaseSubscription>g__OnFocusChanged|0(System.Boolean hasFocus); // 0x06000068
            internal System.Void <PurchaseSubscription>b__18(System.Object __); // 0x06000069
            internal System.Void <PurchaseSubscription>g__ContinuePurchaseAfterFocusIfStillPending|1(); // 0x0600006A
            internal System.Void <PurchaseSubscription>g__RequestPurchasesFetchAfterFocus|2(); // 0x0600006B
            internal System.Void <PurchaseSubscription>b__19(UnityEngine.Purchasing.Orders _); // 0x0600006C
            internal System.Void <PurchaseSubscription>b__20(UnityEngine.Purchasing.PurchasesFetchFailureDescription failure); // 0x0600006D
            internal System.Void <PurchaseSubscription>g__OnPurchasesFetchFinished|3(); // 0x0600006E
            internal System.Void <PurchaseSubscription>g__RequestEntitlementCheckAfterFocus|4(); // 0x0600006F
            internal System.Void <PurchaseSubscription>b__21(UnityEngine.Purchasing.Entitlement entitlement); // 0x06000070
            internal System.Void <PurchaseSubscription>g__FinishAfterEntitlementCheck|5(UnityEngine.Purchasing.Entitlement entitlement); // 0x06000071
            internal System.Void <PurchaseSubscription>g__UnsubscribePurchasesFetchHandlers|6(); // 0x06000072
            internal System.Void <PurchaseSubscription>g__UnsubscribeEntitlementCheckHandler|7(); // 0x06000073
            internal System.Void <PurchaseSubscription>g__UnsubscribeEntitlementRefresh|8(); // 0x06000074
            internal System.Boolean <PurchaseSubscription>g__TryCompleteAsAlreadyOwned|9(); // 0x06000075
            internal System.Void <PurchaseSubscription>g__BeginUnknownFailureRetries|10(); // 0x06000076
            internal System.Void <PurchaseSubscription>g__OnProcessPurchase|11(System.Object sender, ProcessPurchaseEventArgs eventArgs); // 0x06000077
            internal System.Void <PurchaseSubscription>g__OnPurchaseFailed|12(System.Object sender, PurchaseFailedEventArgs eventArgs); // 0x06000078
            internal System.Void <PurchaseSubscription>g__RefreshNativeProductFromStore|13(); // 0x06000079
            internal System.Void <PurchaseSubscription>g__CompleteAsSuccess|14(Type#42584 purchasedNativeProduct); // 0x0600007A
            internal System.Void <PurchaseSubscription>g__CompleteAsFailure|15(System.Boolean invokeExceptionHandler, Type#19188 failureReason); // 0x0600007B
            internal System.Void <PurchaseSubscription>g__UnsubscribePurchaseCallbacks|16(); // 0x0600007C
        }

        // Token: 0x02000017 | TypeDefIndex: 20285
        private sealed class <>c__DisplayClass65_1
        {
            Type#46057 context; // 0x04000043
            Type#58601 CS$<>8__locals1; // 0x04000044
            public System.Void .ctor(); // 0x0600007D
            internal System.Void <PurchaseSubscription>b__17(System.Object _); // 0x0600007E
        }

        // Token: 0x02000018 | TypeDefIndex: 20286
        private sealed class <>c__DisplayClass68_0
        {
            Type#45727 NativeProductId; // 0x04000045
            Type#48436 <>4__this; // 0x04000046
            public System.Void .ctor(); // 0x0600007F
            internal Type#19131 <UpdateSubscriptions>b__1(Creobit.Backend.Store.ISubscription item); // 0x06000080
            internal System.Boolean <UpdateSubscriptions>b__2(Creobit.Backend.Store.ISubscription item); // 0x06000081
        }
    }

    // Token: 0x02000019 | TypeDefIndex: 20288
    public static class UnityStoreExtensions
    {
        public static System.String FindNativeProductId(Creobit.Backend.Store.IUnityStore self, System.String productId); // 0x06000082
        public static System.String FindProductId(Creobit.Backend.Store.IUnityStore self, System.String nativeProductId); // 0x06000083
    }

    // Token: 0x0200001A | TypeDefIndex: 20289
    internal sealed class UnitySubscription : Creobit.Backend.Store.Subscription, Creobit.Backend.Store.IUnitySubscription, Creobit.Backend.Store.ISubscription, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#42580 <NativeProduct>k__BackingField; // 0x04000047
        UnityEngine.Purchasing.Product NativeProduct { get; set; } // 0x17000015
        public virtual UnityEngine.Purchasing.Product get_NativeProduct(); // 0x06000084
        public System.Void set_NativeProduct(UnityEngine.Purchasing.Product value); // 0x06000085
        public System.Void .ctor(System.String id, Creobit.Backend.Store.IPrice price); // 0x06000086
    }

}