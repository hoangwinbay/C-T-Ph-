// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.Inventory
{
    // Token: 0x02000029 | TypeDefIndex: 19901
    public interface IPlayFabInventory : Creobit.Backend.Inventory.IInventory, Creobit.Backend.IRefreshable
    {
        System.String CatalogVersion { get; } // 0x17000037
        Type#12312 ItemMap { get; } // 0x17000038
        Creobit.Backend.User.IPlayFabUser User { get; } // 0x17000039
        Creobit.Backend.Wallet.IPlayFabWallet Wallet { get; } // 0x1700003A
        System.String get_CatalogVersion(); // 0x060000B6
        Type#12312 get_ItemMap(); // 0x060000B7
        Creobit.Backend.User.IPlayFabUser get_User(); // 0x060000B8
        Creobit.Backend.Wallet.IPlayFabWallet get_Wallet(); // 0x060000B9
    }

    // Token: 0x0200002A | TypeDefIndex: 19902
    public interface IPlayFabItem : Creobit.Backend.Inventory.IItem, Creobit.Backend.IConsumable, Creobit.Backend.ICountable, Creobit.Backend.IGrantable, Creobit.Backend.IIdentifiable
    {
        PlayFab.ClientModels.CatalogItem CatalogItem { get; } // 0x1700003B
        PlayFab.ClientModels.ItemInstance ItemInstance { get; } // 0x1700003C
        PlayFab.ClientModels.CatalogItem get_CatalogItem(); // 0x060000BA
        PlayFab.ClientModels.ItemInstance get_ItemInstance(); // 0x060000BB
    }

    // Token: 0x0200002B | TypeDefIndex: 19911
    public sealed class PlayFabInventory : Creobit.Backend.Inventory.IPlayFabInventory, Creobit.Backend.Inventory.IInventory, Creobit.Backend.IRefreshable
    {
        Type#45731 CatalogVersion; // 0x04000054
        Type#36658 User; // 0x04000055
        Type#36661 Wallet; // 0x04000056
        Type#13691 _catalogItems; // 0x04000057
        Type#11779 _itemInstances; // 0x04000058
        Type#13720 _items; // 0x04000059
        Type#35759 _exceptionHandler; // 0x0400005A
        Type#12313 _itemMap; // 0x0400005B
        Type#36642 _playFabErrorHandler; // 0x0400005C
        Type#12407 Creobit.Backend.Inventory.IInventory.Items { get; } // 0x1700003D
        System.String Creobit.Backend.Inventory.IPlayFabInventory.CatalogVersion { get; } // 0x1700003E
        Type#12312 Creobit.Backend.Inventory.IPlayFabInventory.ItemMap { get; } // 0x1700003F
        Creobit.Backend.User.IPlayFabUser Creobit.Backend.Inventory.IPlayFabInventory.User { get; } // 0x17000040
        Creobit.Backend.Wallet.IPlayFabWallet Creobit.Backend.Inventory.IPlayFabInventory.Wallet { get; } // 0x17000041
        Type#13690 CatalogItems { get; set; } // 0x17000042
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x17000043
        Type#11778 ItemInstances { get; set; } // 0x17000044
        Type#12312 ItemMap { get; set; } // 0x17000045
        Type#13719 Items { get; set; } // 0x17000046
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x17000047
        private virtual System.Void Creobit.Backend.IRefreshable.Refresh(System.Action onComplete, System.Action onFailure); // 0x060000BC
        private virtual Type#12407 Creobit.Backend.Inventory.IInventory.get_Items(); // 0x060000BD
        private virtual System.String Creobit.Backend.Inventory.IPlayFabInventory.get_CatalogVersion(); // 0x060000BE
        private virtual Type#12312 Creobit.Backend.Inventory.IPlayFabInventory.get_ItemMap(); // 0x060000BF
        private virtual Creobit.Backend.User.IPlayFabUser Creobit.Backend.Inventory.IPlayFabInventory.get_User(); // 0x060000C0
        private virtual Creobit.Backend.Wallet.IPlayFabWallet Creobit.Backend.Inventory.IPlayFabInventory.get_Wallet(); // 0x060000C1
        public System.Void .ctor(System.String catalogVersion, Creobit.Backend.User.IPlayFabUser user, Creobit.Backend.Wallet.IPlayFabWallet wallet); // 0x060000C2
        private Type#13690 get_CatalogItems(); // 0x060000C3
        private System.Void set_CatalogItems(Type#13690 value); // 0x060000C4
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x060000C5
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x060000C6
        private Type#11778 get_ItemInstances(); // 0x060000C7
        private System.Void set_ItemInstances(Type#11778 value); // 0x060000C8
        public Type#12312 get_ItemMap(); // 0x060000C9
        public System.Void set_ItemMap(Type#12312 value); // 0x060000CA
        private Type#13719 get_Items(); // 0x060000CB
        private System.Void set_Items(Type#13719 value); // 0x060000CC
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x060000CD
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x060000CE
        private System.Void Consume(Creobit.Backend.Inventory.IItem item, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x060000CF
        private System.Void Grant(Creobit.Backend.Inventory.IItem item, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x060000D0
        internal System.Void UpdateItems(); // 0x060000D1
        internal System.Void UpdatePlayFabItems(Type#12459 itemInstances); // 0x060000D2
        private Type#17942 <UpdateItems>g__CreateItems|41_0(); // 0x060000D3
        private Type#17926 <UpdateItems>g__CreateBundledCurrencies|41_1(PlayFab.ClientModels.CatalogItem catalogItem); // 0x060000D4
        private System.Void <UpdateItems>g__Cache|41_8(Type#11798 virtualCurrency, Type#25070 ); // 0x060000D5
        private Type#17942 <UpdateItems>g__CreateBundledItems|41_2(PlayFab.ClientModels.CatalogItem catalogItem); // 0x060000D6
        private System.Void <UpdateItems>g__Cache|41_9(Type#18327 itemIds, Type#25071 ); // 0x060000D7

        // Token: 0x0200002C | TypeDefIndex: 19903
        private sealed class <>c
        {
            Type#55700 <>9; // 0x0400005D
            Type#10571 <>9__0_6; // 0x0400005E
            Type#10702 <>9__41_10; // 0x0400005F
            Type#10241 <>9__41_11; // 0x04000060
            Type#10240 <>9__41_12; // 0x04000061
            private static System.Void .cctor(); // 0x060000D8
            public System.Void .ctor(); // 0x060000D9
            internal System.String <Creobit.Backend.IRefreshable.Refresh>b__0_6(PlayFab.ClientModels.ItemInstance x); // 0x060000DA
            internal System.String <UpdateItems>b__41_10(System.String x); // 0x060000DB
            internal System.String <UpdateItems>b__41_11(Type#13515 x); // 0x060000DC
            internal System.Int32 <UpdateItems>b__41_12(Type#13515 y); // 0x060000DD
        }

        // Token: 0x0200002D | TypeDefIndex: 19904
        private sealed class <>c__DisplayClass0_0
        {
            Type#42091 <>4__this; // 0x04000062
            Type#27436 onFailure; // 0x04000063
            Type#27436 onComplete; // 0x04000064
            public System.Void .ctor(); // 0x060000DE
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__GetCatalogItems|0(); // 0x060000DF
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__2(PlayFab.ClientModels.GetCatalogItemsResult result); // 0x060000E0
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__3(PlayFab.PlayFabError error); // 0x060000E1
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__GetUserInventory|1(); // 0x060000E2
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__4(PlayFab.ClientModels.GetPlayerCombinedInfoResult result); // 0x060000E3
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__5(PlayFab.PlayFabError error); // 0x060000E4
        }

        // Token: 0x0200002E | TypeDefIndex: 19905
        private sealed class <>c__DisplayClass39_0
        {
            Type#42091 <>4__this; // 0x04000065
            Type#27436 onComplete; // 0x04000066
            Type#27436 onFailure; // 0x04000067
            public System.Void .ctor(); // 0x060000E5
            internal System.Void <Consume>b__1(PlayFab.PlayFabError error); // 0x060000E6
        }

        // Token: 0x0200002F | TypeDefIndex: 19906
        private sealed class <>c__DisplayClass39_1
        {
            Type#38448 itemInstance; // 0x04000068
            Type#55703 CS$<>8__locals1; // 0x04000069
            public System.Void .ctor(); // 0x060000E7
            internal System.Void <Consume>b__0(PlayFab.ClientModels.ConsumeItemResult result); // 0x060000E8
        }

        // Token: 0x02000030 | TypeDefIndex: 19907
        private sealed class <>c__DisplayClass41_0
        {
            Type#45727 PlayFabItemId; // 0x0400006A
            Type#45727 ItemId; // 0x0400006B
            Type#10489 <>9__6; // 0x0400006C
            public System.Void .ctor(); // 0x060000E9
            internal System.Boolean <UpdateItems>b__3(PlayFab.ClientModels.CatalogItem x); // 0x060000EA
            internal System.Boolean <UpdateItems>b__4(PlayFab.ClientModels.ItemInstance x); // 0x060000EB
            internal System.Boolean <UpdateItems>b__6(Creobit.Backend.Inventory.IItem x); // 0x060000EC
            internal System.Boolean <UpdateItems>b__7(Creobit.Backend.Inventory.IItem x); // 0x060000ED
        }

        // Token: 0x02000031 | TypeDefIndex: 19908
        private sealed class <>c__DisplayClass41_1
        {
            Type#38448 itemInstance; // 0x0400006D
            public System.Void .ctor(); // 0x060000EE
            internal System.Boolean <UpdateItems>b__5(Creobit.Backend.Inventory.PlayFabItem x); // 0x060000EF
        }

        // Token: 0x02000032 | TypeDefIndex: 19909
        private struct <>c__DisplayClass41_2
        {
            Type#17927 bundledCurrencies; // 0x0400006E
        }

        // Token: 0x02000033 | TypeDefIndex: 19910
        private struct <>c__DisplayClass41_3
        {
            Type#29518 catalogItem; // 0x0400006F
            Type#17943 bundledItems; // 0x04000070
        }
    }

    // Token: 0x02000034 | TypeDefIndex: 19912
    public static class PlayFabInventoryExtensions
    {
        public static System.String FindItemId(Creobit.Backend.Inventory.IPlayFabInventory self, System.String playFabItemId); // 0x060000F0
        public static System.String FindPlayFabItemId(Creobit.Backend.Inventory.IPlayFabInventory self, System.String itemId); // 0x060000F1
    }

    // Token: 0x02000035 | TypeDefIndex: 19913
    internal sealed class PlayFabItem : Creobit.Backend.Inventory.Item, Creobit.Backend.Inventory.IPlayFabItem, Creobit.Backend.Inventory.IItem, Creobit.Backend.IConsumable, Creobit.Backend.ICountable, Creobit.Backend.IGrantable, Creobit.Backend.IIdentifiable
    {
        Type#29517 <CatalogItem>k__BackingField; // 0x04000071
        Type#38447 <ItemInstance>k__BackingField; // 0x04000072
        PlayFab.ClientModels.CatalogItem Creobit.Backend.Inventory.IPlayFabItem.CatalogItem { get; } // 0x17000048
        PlayFab.ClientModels.ItemInstance Creobit.Backend.Inventory.IPlayFabItem.ItemInstance { get; } // 0x17000049
        PlayFab.ClientModels.CatalogItem CatalogItem { get; set; } // 0x1700004A
        PlayFab.ClientModels.ItemInstance ItemInstance { get; set; } // 0x1700004B
        private virtual PlayFab.ClientModels.CatalogItem Creobit.Backend.Inventory.IPlayFabItem.get_CatalogItem(); // 0x060000F2
        private virtual PlayFab.ClientModels.ItemInstance Creobit.Backend.Inventory.IPlayFabItem.get_ItemInstance(); // 0x060000F3
        public System.Void .ctor(System.String id); // 0x060000F4
        public PlayFab.ClientModels.CatalogItem get_CatalogItem(); // 0x060000F5
        public System.Void set_CatalogItem(PlayFab.ClientModels.CatalogItem value); // 0x060000F6
        public PlayFab.ClientModels.ItemInstance get_ItemInstance(); // 0x060000F7
        public System.Void set_ItemInstance(PlayFab.ClientModels.ItemInstance value); // 0x060000F8
    }

}