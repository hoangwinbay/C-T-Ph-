// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.Store
{
    // Token: 0x0200001B | TypeDefIndex: 19887
    public interface IPlayFabPrice : Creobit.Backend.Store.IPrice, Creobit.Backend.IIdentifiable
    {
        System.String VirtualCurrencyId { get; } // 0x1700001C
        System.String get_VirtualCurrencyId(); // 0x0600006D
    }

    // Token: 0x0200001C | TypeDefIndex: 19888
    public interface IPlayFabProduct : Creobit.Backend.Store.IProduct, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        PlayFab.ClientModels.CatalogItem CatalogItem { get; } // 0x1700001D
        PlayFab.ClientModels.StoreItem StoreItem { get; } // 0x1700001E
        PlayFab.ClientModels.CatalogItem get_CatalogItem(); // 0x0600006E
        PlayFab.ClientModels.StoreItem get_StoreItem(); // 0x0600006F
    }

    // Token: 0x0200001D | TypeDefIndex: 19889
    public interface IPlayFabStore : Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable
    {
        System.String CatalogVersion { get; } // 0x1700001F
        Type#12312 PriceMap { get; } // 0x17000020
        Type#12312 ProductMap { get; } // 0x17000021
        System.String StoreId { get; } // 0x17000022
        System.String get_CatalogVersion(); // 0x06000070
        Type#12312 get_PriceMap(); // 0x06000071
        Type#12312 get_ProductMap(); // 0x06000072
        System.String get_StoreId(); // 0x06000073
        PlayFab.ClientModels.CatalogItem GetRawItem(System.String playfabItemId); // 0x06000074
    }

    // Token: 0x0200001E | TypeDefIndex: 19890
    internal sealed class PlayFabPrice : Creobit.Backend.Store.Price, Creobit.Backend.Store.IPlayFabPrice, Creobit.Backend.Store.IPrice, Creobit.Backend.IIdentifiable
    {
        Type#45731 VirtualCurrencyId; // 0x0400003A
        System.String Creobit.Backend.Store.IPlayFabPrice.VirtualCurrencyId { get; } // 0x17000023
        private virtual System.String Creobit.Backend.Store.IPlayFabPrice.get_VirtualCurrencyId(); // 0x06000075
        public System.Void .ctor(System.String id, System.String currencyCode, System.UInt32 value, System.String virtualCurrencyId); // 0x06000076
        public virtual Creobit.Backend.Store.IPrice AddMultiplier(System.UInt32 multiplier); // 0x06000077
    }

    // Token: 0x0200001F | TypeDefIndex: 19891
    internal sealed class PlayFabProduct : Creobit.Backend.Store.Product, Creobit.Backend.Store.IPlayFabProduct, Creobit.Backend.Store.IProduct, Creobit.Backend.Store.IPurchasableItem, Creobit.Backend.Store.IPurchasable, Creobit.Backend.IIdentifiable
    {
        Type#29519 CatalogItem; // 0x0400003B
        Type#45620 StoreItem; // 0x0400003C
        PlayFab.ClientModels.CatalogItem Creobit.Backend.Store.IPlayFabProduct.CatalogItem { get; } // 0x17000024
        PlayFab.ClientModels.StoreItem Creobit.Backend.Store.IPlayFabProduct.StoreItem { get; } // 0x17000025
        private virtual PlayFab.ClientModels.CatalogItem Creobit.Backend.Store.IPlayFabProduct.get_CatalogItem(); // 0x06000078
        private virtual PlayFab.ClientModels.StoreItem Creobit.Backend.Store.IPlayFabProduct.get_StoreItem(); // 0x06000079
        public System.Void .ctor(System.String id, Creobit.Backend.Store.IPrice price, PlayFab.ClientModels.CatalogItem catalogItem, PlayFab.ClientModels.StoreItem storeItem); // 0x0600007A
    }

    // Token: 0x02000020 | TypeDefIndex: 19896
    public class PlayFabStore : Creobit.Backend.Store.IPlayFabStore, Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable
    {
        Type#45734 CatalogVersion; // 0x0400003D
        Type#45734 StoreId; // 0x0400003E
        Type#13691 _catalogItems; // 0x0400003F
        Type#13732 _products; // 0x04000040
        Type#13765 _storeItems; // 0x04000041
        Type#13734 _subscriptions; // 0x04000042
        Type#12313 _priceMap; // 0x04000043
        Type#12313 _productMap; // 0x04000044
        Type#35759 _exceptionHandler; // 0x04000045
        Type#36642 _playFabErrorHandler; // 0x04000046
        Type#28949 <TransactionIsInProgress>k__BackingField; // 0x04000047
        Type#12426 Creobit.Backend.Store.IStore.Products { get; } // 0x17000026
        Type#12433 Creobit.Backend.Store.IStore.Subscriptions { get; } // 0x17000027
        System.String Creobit.Backend.Store.IPlayFabStore.CatalogVersion { get; } // 0x17000028
        Type#12312 Creobit.Backend.Store.IPlayFabStore.PriceMap { get; } // 0x17000029
        Type#12312 Creobit.Backend.Store.IPlayFabStore.ProductMap { get; } // 0x1700002A
        System.String Creobit.Backend.Store.IPlayFabStore.StoreId { get; } // 0x1700002B
        System.Boolean TransactionIsInProgress { get; set; } // 0x1700002C
        Type#13690 CatalogItems { get; set; } // 0x1700002D
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x1700002E
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x1700002F
        Type#12312 PriceMap { get; set; } // 0x17000030
        Type#12312 ProductMap { get; set; } // 0x17000031
        Type#13731 Products { get; set; } // 0x17000032
        Type#13764 StoreItems { get; set; } // 0x17000033
        Type#13733 Subscriptions { get; set; } // 0x17000034
        System.String TaxText { get; } // 0x17000035
        private virtual Type#12426 Creobit.Backend.Store.IStore.get_Products(); // 0x0600007B
        private virtual Type#12433 Creobit.Backend.Store.IStore.get_Subscriptions(); // 0x0600007C
        private virtual System.String Creobit.Backend.Store.IPlayFabStore.get_CatalogVersion(); // 0x0600007D
        private virtual Type#12312 Creobit.Backend.Store.IPlayFabStore.get_PriceMap(); // 0x0600007E
        private virtual Type#12312 Creobit.Backend.Store.IPlayFabStore.get_ProductMap(); // 0x0600007F
        private virtual System.String Creobit.Backend.Store.IPlayFabStore.get_StoreId(); // 0x06000080
        public virtual System.Boolean get_TransactionIsInProgress(); // 0x06000081
        protected System.Void set_TransactionIsInProgress(System.Boolean value); // 0x06000082
        public System.Void .ctor(System.String catalogVersion, System.String storeId); // 0x06000083
        private Type#13690 get_CatalogItems(); // 0x06000084
        private System.Void set_CatalogItems(Type#13690 value); // 0x06000085
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x06000086
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x06000087
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x06000088
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x06000089
        public Type#12312 get_PriceMap(); // 0x0600008A
        public System.Void set_PriceMap(Type#12312 value); // 0x0600008B
        public Type#12312 get_ProductMap(); // 0x0600008C
        public System.Void set_ProductMap(Type#12312 value); // 0x0600008D
        private Type#13731 get_Products(); // 0x0600008E
        private System.Void set_Products(Type#13731 value); // 0x0600008F
        private Type#13764 get_StoreItems(); // 0x06000090
        private System.Void set_StoreItems(Type#13764 value); // 0x06000091
        private Type#13733 get_Subscriptions(); // 0x06000092
        private System.Void set_Subscriptions(Type#13733 value); // 0x06000093
        public virtual System.String get_TaxText(); // 0x06000094
        protected virtual System.Void PurchaseViaRealCurrency(Creobit.Backend.Store.IPurchasableItem purchasableItem, System.Action onComplete, System.Action onFailure); // 0x06000095
        private virtual PlayFab.ClientModels.CatalogItem Creobit.Backend.Store.IPlayFabStore.GetRawItem(System.String playfabId); // 0x06000096
        protected virtual System.Void PurchaseViaVirtualCurrency(Creobit.Backend.Store.IPurchasableItem purchasableItem, System.Action onComplete, System.Action onFailure); // 0x06000097
        private System.Void UpdateProducts(); // 0x06000098
        private virtual System.Void Creobit.Backend.IRefreshable.Refresh(System.Action onComplete, System.Action onFailure); // 0x06000099
        private Type#17967 <UpdateProducts>g__CreateProducts|56_0(); // 0x0600009A

        // Token: 0x02000021 | TypeDefIndex: 19892
        private sealed class <>c__DisplayClass54_0
        {
            Type#45727 playfabId; // 0x04000048
            public System.Void .ctor(); // 0x0600009B
            internal System.Boolean <Creobit.Backend.Store.IPlayFabStore.GetRawItem>b__0(PlayFab.ClientModels.CatalogItem x); // 0x0600009C
        }

        // Token: 0x02000022 | TypeDefIndex: 19893
        private sealed class <>c__DisplayClass55_0
        {
            Type#27436 onComplete; // 0x04000049
            Type#42122 <>4__this; // 0x0400004A
            Type#27436 onFailure; // 0x0400004B
            public System.Void .ctor(); // 0x0600009D
            internal System.Void <PurchaseViaVirtualCurrency>b__0(PlayFab.ClientModels.PurchaseItemResult result); // 0x0600009E
            internal System.Void <PurchaseViaVirtualCurrency>b__1(PlayFab.PlayFabError error); // 0x0600009F
            internal System.Void <PurchaseViaVirtualCurrency>g__Finish|2(System.Action callback); // 0x060000A0
        }

        // Token: 0x02000023 | TypeDefIndex: 19894
        private sealed class <>c__DisplayClass56_0
        {
            Type#45727 PlayFabItemId; // 0x0400004C
            public System.Void .ctor(); // 0x060000A1
            internal System.Boolean <UpdateProducts>b__1(PlayFab.ClientModels.CatalogItem x); // 0x060000A2
            internal System.Boolean <UpdateProducts>b__2(PlayFab.ClientModels.StoreItem x); // 0x060000A3
        }

        // Token: 0x02000024 | TypeDefIndex: 19895
        private sealed class <>c__DisplayClass57_0
        {
            Type#42122 <>4__this; // 0x0400004D
            Type#27436 onFailure; // 0x0400004E
            Type#27436 onComplete; // 0x0400004F
            public System.Void .ctor(); // 0x060000A4
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__GetCatalogItems|0(); // 0x060000A5
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__2(PlayFab.ClientModels.GetCatalogItemsResult result); // 0x060000A6
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__3(PlayFab.PlayFabError error); // 0x060000A7
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__GetStoreItems|1(); // 0x060000A8
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__4(PlayFab.ClientModels.GetStoreItemsResult result); // 0x060000A9
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__5(PlayFab.PlayFabError error); // 0x060000AA
        }
    }

}