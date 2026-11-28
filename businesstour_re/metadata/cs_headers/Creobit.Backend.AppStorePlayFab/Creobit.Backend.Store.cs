// Assembly: Creobit.Backend.AppStorePlayFab.dll

namespace Creobit.Backend.Store
{
    // Token: 0x02000004 | TypeDefIndex: 21288
    public sealed class AppStorePlayFabStore : Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable, Creobit.Backend.Store.IRestorableStore
    {
        Type#35045 AppStoreStore; // 0x04000006
        Type#36656 PlayFabStore; // 0x04000007
        Type#35759 _exceptionHandler; // 0x04000008
        Type#36642 _playFabErrorHandler; // 0x04000009
        Type#28949 <TransactionInProgress>k__BackingField; // 0x0400000A
        System.String TaxText { get; } // 0x17000001
        System.Boolean TransactionInProgress { get; set; } // 0x17000002
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x17000003
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x17000004
        System.Boolean TransactionIsInProgress { get; } // 0x17000005
        Type#12426 Creobit.Backend.Store.IStore.Products { get; } // 0x17000006
        Type#12433 Creobit.Backend.Store.IStore.Subscriptions { get; } // 0x17000007
        public virtual System.String get_TaxText(); // 0x06000003
        public System.Boolean get_TransactionInProgress(); // 0x06000004
        private System.Void set_TransactionInProgress(System.Boolean value); // 0x06000005
        public System.Void .ctor(Creobit.Backend.Store.IPlayFabStore playFabStore, Creobit.Backend.Store.IAppStoreStore appStoreStore); // 0x06000006
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x06000007
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x06000008
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x06000009
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x0600000A
        public virtual System.Boolean get_TransactionIsInProgress(); // 0x0600000B
        private virtual Type#12426 Creobit.Backend.Store.IStore.get_Products(); // 0x0600000C
        private virtual Type#12433 Creobit.Backend.Store.IStore.get_Subscriptions(); // 0x0600000D
        private virtual System.Void Creobit.Backend.Store.IRestorableStore.RestorePurchases(Type#6134 onComplete, System.Action onFailure); // 0x0600000E
        private virtual System.Void Creobit.Backend.IRefreshable.Refresh(System.Action onComplete, System.Action onFailure); // 0x0600000F
        private System.Void OverridePurchaseDelegate(Creobit.Backend.Store.Product product); // 0x06000010
        private System.Void ValidatePurchase(Creobit.Backend.Store.IPurchasableItem purchasableItem, System.Action onComplete, System.Action onFailure); // 0x06000011
        private System.Void FinishTransaction(System.Action callback); // 0x06000012

        // Token: 0x02000005 | TypeDefIndex: 21279
        private sealed class <>c__DisplayClass23_0
        {
            Type#6135 onComplete; // 0x0400000B
            Type#21539 restoredItems; // 0x0400000C
            Type#27436 onFailure; // 0x0400000D
            Type#27844 <>4__this; // 0x0400000E
            public System.Void .ctor(); // 0x06000013
            internal System.Void <Creobit.Backend.Store.IRestorableStore.RestorePurchases>g__OnAppstorePurchasesReceived|0(Type#21538 itemsQueue); // 0x06000014
        }

        // Token: 0x02000006 | TypeDefIndex: 21280
        private sealed class <>c__DisplayClass23_1
        {
            Type#21539 itemsQueue; // 0x0400000F
            Type#51176 CS$<>8__locals1; // 0x04000010
            public System.Void .ctor(); // 0x06000015
            internal System.Void <Creobit.Backend.Store.IRestorableStore.RestorePurchases>g__TryRestoreNextItem|1(); // 0x06000016
            internal System.Void <Creobit.Backend.Store.IRestorableStore.RestorePurchases>g__OnItemValidated|2(Creobit.Backend.Store.IPurchasableItem item, System.Boolean isSuccess); // 0x06000017
        }

        // Token: 0x02000007 | TypeDefIndex: 21281
        private sealed class <>c__DisplayClass23_2
        {
            Type#36838 nextItem; // 0x04000011
            Type#51178 CS$<>8__locals2; // 0x04000012
            public System.Void .ctor(); // 0x06000018
            internal System.Void <Creobit.Backend.Store.IRestorableStore.RestorePurchases>b__3(); // 0x06000019
            internal System.Void <Creobit.Backend.Store.IRestorableStore.RestorePurchases>b__4(); // 0x0600001A
        }

        // Token: 0x02000008 | TypeDefIndex: 21282
        private sealed class <>c__DisplayClass24_0
        {
            Type#27844 <>4__this; // 0x04000013
            Type#27436 onFailure; // 0x04000014
            Type#27436 onComplete; // 0x04000015
            public System.Void .ctor(); // 0x0600001B
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>b__0(); // 0x0600001C
            internal System.Void <Creobit.Backend.IRefreshable.Refresh>g__OnComplete|1(); // 0x0600001D
        }

        // Token: 0x02000009 | TypeDefIndex: 21283
        private sealed class <>c__DisplayClass25_0
        {
            Type#27844 <>4__this; // 0x04000016
            Type#7152 purchaseDelegate; // 0x04000017
            public System.Void .ctor(); // 0x0600001E
            internal System.Void <OverridePurchaseDelegate>g__Purchase|0(Creobit.Backend.Store.IPurchasableItem unityProduct, System.Action onComplete, System.Action onFailure); // 0x0600001F
        }

        // Token: 0x0200000A | TypeDefIndex: 21284
        private sealed class <>c__DisplayClass25_1
        {
            Type#36838 unityProduct; // 0x04000018
            Type#27436 onComplete; // 0x04000019
            Type#27436 onFailure; // 0x0400001A
            Type#51182 CS$<>8__locals1; // 0x0400001B
            public System.Void .ctor(); // 0x06000020
            internal System.Void <OverridePurchaseDelegate>b__1(); // 0x06000021
            internal System.Void <OverridePurchaseDelegate>b__2(); // 0x06000022
        }

        // Token: 0x0200000B | TypeDefIndex: 21285
        private sealed class <>c__DisplayClass26_0
        {
            Type#27844 <>4__this; // 0x0400001C
            Type#27436 onComplete; // 0x0400001D
            Type#27436 onFailure; // 0x0400001E
            public System.Void .ctor(); // 0x06000023
            internal System.Void <ValidatePurchase>b__0(PlayFab.ClientModels.ValidateIOSReceiptResult result); // 0x06000024
            internal System.Void <ValidatePurchase>b__1(PlayFab.PlayFabError error); // 0x06000025
        }

        // Token: 0x0200000C | TypeDefIndex: 21286
        private sealed class <Creobit-Backend-Store-IStore-get_Products>d__20 : Type#12426, System.Collections.IEnumerable, Type#12828, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400001F
            Type#36779 <>2__current; // 0x04000020
            Type#38101 <>l__initialThreadId; // 0x04000021
            Type#27844 <>4__this; // 0x04000022
            Type#12829 <>7__wrap1; // 0x04000023
            Creobit.Backend.Store.IProduct System.Collections.Generic.IEnumerator<Creobit.Backend.Store.IProduct>.Current { get; } // 0x17000008
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000009
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000026
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000027
            private virtual System.Boolean MoveNext(); // 0x06000028
            private System.Void <>m__Finally1(); // 0x06000029
            private System.Void <>m__Finally2(); // 0x0600002A
            private virtual Creobit.Backend.Store.IProduct System.Collections.Generic.IEnumerator<Creobit.Backend.Store.IProduct>.get_Current(); // 0x0600002B
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600002C
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600002D
            private virtual Type#12828 System.Collections.Generic.IEnumerable<Creobit.Backend.Store.IProduct>.GetEnumerator(); // 0x0600002E
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x0600002F
        }

        // Token: 0x0200000D | TypeDefIndex: 21287
        private sealed class <Creobit-Backend-Store-IStore-get_Subscriptions>d__22 : Type#12433, System.Collections.IEnumerable, Type#12831, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000024
            Type#37245 <>2__current; // 0x04000025
            Type#38101 <>l__initialThreadId; // 0x04000026
            Type#27844 <>4__this; // 0x04000027
            Type#12832 <>7__wrap1; // 0x04000028
            Creobit.Backend.Store.ISubscription System.Collections.Generic.IEnumerator<Creobit.Backend.Store.ISubscription>.Current { get; } // 0x1700000A
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700000B
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000030
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000031
            private virtual System.Boolean MoveNext(); // 0x06000032
            private System.Void <>m__Finally1(); // 0x06000033
            private System.Void <>m__Finally2(); // 0x06000034
            private virtual Creobit.Backend.Store.ISubscription System.Collections.Generic.IEnumerator<Creobit.Backend.Store.ISubscription>.get_Current(); // 0x06000035
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000036
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000037
            private virtual Type#12831 System.Collections.Generic.IEnumerable<Creobit.Backend.Store.ISubscription>.GetEnumerator(); // 0x06000038
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000039
        }
    }

}