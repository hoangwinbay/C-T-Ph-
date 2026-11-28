// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Offers
{
    // Token: 0x020014B4 | TypeDefIndex: 5305
    public class OfferButtonView : UnityEngine.MonoBehaviour
    {
        Type#37626 _image; // 0x04004238
        Type#37626 _imageHightlightning; // 0x04004239
        Type#29177 _button; // 0x0400423A
        Type#46188 _timerText; // 0x0400423B
        Type#43253 _root; // 0x0400423C
        Type#44806 _showPositionX; // 0x0400423D
        Type#44806 _hidePositionX; // 0x0400423E
        Type#44806 _showPositionY; // 0x0400423F
        Type#44806 _hidePositionY; // 0x04004240
        Type#44806 _moveSpeed; // 0x04004241
        Type#45723 _localeKeyTimerDays; // 0x04004242
        Type#45723 _localeKeyTimerHours; // 0x04004243
        Type#45723 _localeKeyTimerMinutes; // 0x04004244
        Type#36999 _lastRxLocale; // 0x04004245
        Type#30757 _moveRoutine; // 0x04004246
        internal System.Void Initialize(BusinessTour.Offers.OfferButtonViewModel model, BusinessTour.ICoroutineManager coroutineManager); // 0x060088AF
        private System.Void SetPreview(UnityEngine.Sprite preview); // 0x060088B0
        private System.Void SetTimerText(System.TimeSpan timeLeft); // 0x060088B1
        private BusinessTour.IRxLocale GetRxLocaleByTimespan(System.TimeSpan timspan); // 0x060088B2
        private System.Collections.IEnumerator ShowRoutine(); // 0x060088B3
        private System.Collections.IEnumerator HideRoutine(); // 0x060088B4
        private System.Collections.IEnumerator MoveRoutineX(System.Single positionX); // 0x060088B5
        private System.Collections.IEnumerator MoveRoutineY(System.Single positionY); // 0x060088B6
        public System.Void .ctor(); // 0x060088B7
        private System.Void <SetTimerText>b__17_0(System.String value); // 0x060088B8
        private BusinessTour.IRxLocale <GetRxLocaleByTimespan>g__GetRxLocale|18_0(BusinessTour.LocaleKey key, System.Int32 xxx, System.Int32 yyy); // 0x060088B9

        // Token: 0x020014B5 | TypeDefIndex: 5299
        private sealed class <>c
        {
            Type#55406 <>9; // 0x04004247
            Type#10358 <>9__15_2; // 0x04004248
            Type#10358 <>9__15_4; // 0x04004249
            Type#10503 <>9__15_6; // 0x0400424A
            private static System.Void .cctor(); // 0x060088BA
            public System.Void .ctor(); // 0x060088BB
            internal System.Boolean <Initialize>b__15_2(System.Boolean x); // 0x060088BC
            internal System.Boolean <Initialize>b__15_4(System.Boolean x); // 0x060088BD
            internal System.Boolean <Initialize>b__15_6(BusinessTour.Offers.IOfferPreset x); // 0x060088BE
        }

        // Token: 0x020014B6 | TypeDefIndex: 5300
        private sealed class <>c__DisplayClass15_0
        {
            Type#41317 <>4__this; // 0x0400424B
            Type#35487 coroutineManager; // 0x0400424C
            Type#41320 model; // 0x0400424D
            public System.Void .ctor(); // 0x060088BF
            internal System.Boolean <Initialize>b__0(System.Boolean x); // 0x060088C0
            internal System.Void <Initialize>b__1(System.Boolean x); // 0x060088C1
            internal System.Void <Initialize>b__3(System.Boolean x); // 0x060088C2
            internal System.Void <Initialize>b__5(System.Boolean x); // 0x060088C3
            internal System.Void <Initialize>b__7(BusinessTour.Offers.IOfferPreset x); // 0x060088C4
        }

        // Token: 0x020014B7 | TypeDefIndex: 5301
        private sealed class <HideRoutine>d__20 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400424E
            Type#41085 <>2__current; // 0x0400424F
            Type#41317 <>4__this; // 0x04004250
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700231C
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700231D
            public System.Void .ctor(System.Int32 <>1__state); // 0x060088C5
            private virtual System.Void System.IDisposable.Dispose(); // 0x060088C6
            private virtual System.Boolean MoveNext(); // 0x060088C7
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060088C8
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060088C9
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060088CA
        }

        // Token: 0x020014B8 | TypeDefIndex: 5302
        private sealed class <MoveRoutineX>d__21 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04004251
            Type#41085 <>2__current; // 0x04004252
            Type#44809 positionX; // 0x04004253
            Type#41317 <>4__this; // 0x04004254
            Type#49075 <targetPosition>5__2; // 0x04004255
            Type#44806 <t>5__3; // 0x04004256
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700231E
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700231F
            public System.Void .ctor(System.Int32 <>1__state); // 0x060088CB
            private virtual System.Void System.IDisposable.Dispose(); // 0x060088CC
            private virtual System.Boolean MoveNext(); // 0x060088CD
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060088CE
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060088CF
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060088D0
        }

        // Token: 0x020014B9 | TypeDefIndex: 5303
        private sealed class <MoveRoutineY>d__22 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04004257
            Type#41085 <>2__current; // 0x04004258
            Type#41317 <>4__this; // 0x04004259
            Type#44809 positionY; // 0x0400425A
            Type#49075 <targetPosition>5__2; // 0x0400425B
            Type#44806 <t>5__3; // 0x0400425C
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002320
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002321
            public System.Void .ctor(System.Int32 <>1__state); // 0x060088D1
            private virtual System.Void System.IDisposable.Dispose(); // 0x060088D2
            private virtual System.Boolean MoveNext(); // 0x060088D3
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060088D4
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060088D5
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060088D6
        }

        // Token: 0x020014BA | TypeDefIndex: 5304
        private sealed class <ShowRoutine>d__19 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400425D
            Type#41085 <>2__current; // 0x0400425E
            Type#41317 <>4__this; // 0x0400425F
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002322
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002323
            public System.Void .ctor(System.Int32 <>1__state); // 0x060088D7
            private virtual System.Void System.IDisposable.Dispose(); // 0x060088D8
            private virtual System.Boolean MoveNext(); // 0x060088D9
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060088DA
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060088DB
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060088DC
        }
    }

    // Token: 0x020014BB | TypeDefIndex: 5311
    internal class OfferButtonViewModel : System.IDisposable
    {
        Type#30331 _disposables; // 0x04004260
        Type#21606 _isEnabled; // 0x04004261
        Type#21632 _timer; // 0x04004262
        Type#21615 _offer; // 0x04004263
        Type#26538 _slotPriority; // 0x04004264
        Type#16597 _uiManager; // 0x04004265
        Type#36934 _resources; // 0x04004266
        Type#16216 _items; // 0x04004267
        Type#36530 _service; // 0x04004268
        Type#35488 _coroutineManager; // 0x04004269
        Type#30757 _coroutine; // 0x0400426A
        Type#27433 _onOfferClosed; // 0x0400426B
        Type#35652 _timerObserver; // 0x0400426C
        Type#16426 IsEnabled { get; } // 0x17002324
        Type#16443 Timer { get; } // 0x17002325
        Type#16434 Offer { get; } // 0x17002326
        public Type#16426 get_IsEnabled(); // 0x060088DD
        public Type#16443 get_Timer(); // 0x060088DE
        public Type#16434 get_Offer(); // 0x060088DF
        public System.Void .ctor(BusinessTour.Entity services, BusinessTour.Offers.PlacingID placing); // 0x060088E0
        public BusinessTour.Offers.OfferButtonViewModel OnClosed(System.Action callback); // 0x060088E1
        public System.Void Hide(); // 0x060088E2
        public System.Void Show(BusinessTour.Offers.IOfferPreset offer); // 0x060088E3
        public UnityEngine.Sprite GetPreview(BusinessTour.Offers.IOfferPreset offer); // 0x060088E4
        public System.Void ShowOffer(); // 0x060088E5
        public virtual System.Void Dispose(); // 0x060088E6
        private System.Collections.IEnumerator <ShowOffer>g__WaitForRequest|24_0(); // 0x060088E7
        private System.Boolean <ShowOffer>b__24_1(); // 0x060088E8

        // Token: 0x020014BC | TypeDefIndex: 5306
        private sealed class <<ShowOffer>g__WaitForRequest|24_0>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400426D
            Type#41085 <>2__current; // 0x0400426E
            Type#41320 <>4__this; // 0x0400426F
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002327
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002328
            public System.Void .ctor(System.Int32 <>1__state); // 0x060088E9
            private virtual System.Void System.IDisposable.Dispose(); // 0x060088EA
            private virtual System.Boolean MoveNext(); // 0x060088EB
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060088EC
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060088ED
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060088EE
        }

        // Token: 0x020014BD | TypeDefIndex: 5307
        private sealed class <>c
        {
            Type#55414 <>9; // 0x04004270
            Type#10503 <>9__19_0; // 0x04004271
            Type#10503 <>9__19_2; // 0x04004272
            Type#10503 <>9__19_5; // 0x04004273
            Type#10503 <>9__19_8; // 0x04004274
            Type#10491 <>9__23_1; // 0x04004275
            private static System.Void .cctor(); // 0x060088EF
            public System.Void .ctor(); // 0x060088F0
            internal System.Boolean <.ctor>b__19_0(BusinessTour.Offers.IOfferPreset x); // 0x060088F1
            internal System.Boolean <.ctor>b__19_2(BusinessTour.Offers.IOfferPreset x); // 0x060088F2
            internal System.Boolean <.ctor>b__19_5(BusinessTour.Offers.IOfferPreset x); // 0x060088F3
            internal System.Boolean <.ctor>b__19_8(BusinessTour.Offers.IOfferPreset x); // 0x060088F4
            internal System.Boolean <GetPreview>b__23_1(BusinessTour.IItemDefinition x); // 0x060088F5
        }

        // Token: 0x020014BE | TypeDefIndex: 5308
        private sealed class <>c__DisplayClass19_0
        {
            Type#41320 <>4__this; // 0x04004276
            Type#42009 placing; // 0x04004277
            public System.Void .ctor(); // 0x060088F6
            internal System.Void <.ctor>b__1(BusinessTour.Offers.IOfferPreset x); // 0x060088F7
            internal System.Boolean <.ctor>b__3(BusinessTour.Offers.IOfferPreset x); // 0x060088F8
            internal System.Void <.ctor>b__4(BusinessTour.Offers.IOfferPreset x); // 0x060088F9
            internal System.Boolean <.ctor>b__6(BusinessTour.Offers.IOfferPreset x); // 0x060088FA
            internal System.Void <.ctor>b__7(BusinessTour.Offers.IOfferPreset x); // 0x060088FB
            internal System.Void <.ctor>b__9(BusinessTour.Offers.IOfferPreset x); // 0x060088FC
        }

        // Token: 0x020014BF | TypeDefIndex: 5309
        private sealed class <>c__DisplayClass22_0
        {
            Type#41320 <>4__this; // 0x04004278
            Type#36525 offer; // 0x04004279
            public System.Void .ctor(); // 0x060088FD
            internal System.Void <Show>b__0(System.Int64 _); // 0x060088FE
        }

        // Token: 0x020014C0 | TypeDefIndex: 5310
        private sealed class <>c__DisplayClass23_0
        {
            Type#45727 skinID; // 0x0400427A
            public System.Void .ctor(); // 0x060088FF
            internal BusinessTour.IItemDefinition <GetPreview>b__0(Type#11646 x); // 0x06008900
        }
    }

    // Token: 0x020014C1 | TypeDefIndex: 5312
    public interface IOfferPreset
    {
        System.String ID { get; } // 0x17002329
        System.String ProductForDiscount { get; } // 0x1700232A
        System.String ProductForPurchase { get; } // 0x1700232B
        System.DateTime EndsAt { get; } // 0x1700232C
        System.TimeSpan TimeLeft { get; } // 0x1700232D
        System.Boolean IsEmpty { get; } // 0x1700232E
        System.String get_ID(); // 0x06008901
        System.String get_ProductForDiscount(); // 0x06008902
        System.String get_ProductForPurchase(); // 0x06008903
        System.DateTime get_EndsAt(); // 0x06008904
        System.TimeSpan get_TimeLeft(); // 0x06008905
        System.Boolean get_IsEmpty(); // 0x06008906
        System.Boolean CheckScreenIsExcluded(BusinessTour.Offers.PlacingID placing); // 0x06008907
        Type#26290 GetContent(); // 0x06008908
        BusinessTour.Offers.IOfferSlotContent GetContent(BusinessTour.Offers.OfferSlot slot); // 0x06008909
    }

    // Token: 0x020014C2 | TypeDefIndex: 5313
    internal class OfferPreset : BusinessTour.Offers.IOfferPreset
    {
        Type#41352 _slots; // 0x0400427B
        Type#18155 _excludedScreens; // 0x0400427C
        Type#31357 <EndsAt>k__BackingField; // 0x0400427D
        Type#45723 <ID>k__BackingField; // 0x0400427E
        Type#45723 <ProductForDiscount>k__BackingField; // 0x0400427F
        Type#45723 <ProductForPurchase>k__BackingField; // 0x04004280
        System.DateTime EndsAt { get; set; } // 0x1700232F
        System.String ID { get; set; } // 0x17002330
        System.String ProductForDiscount { get; set; } // 0x17002331
        System.String ProductForPurchase { get; set; } // 0x17002332
        System.TimeSpan TimeLeft { get; } // 0x17002333
        System.Boolean IsEmpty { get; } // 0x17002334
        public virtual System.DateTime get_EndsAt(); // 0x0600890A
        private System.Void set_EndsAt(System.DateTime value); // 0x0600890B
        public virtual System.String get_ID(); // 0x0600890C
        private System.Void set_ID(System.String value); // 0x0600890D
        public virtual System.String get_ProductForDiscount(); // 0x0600890E
        private System.Void set_ProductForDiscount(System.String value); // 0x0600890F
        public virtual System.String get_ProductForPurchase(); // 0x06008910
        private System.Void set_ProductForPurchase(System.String value); // 0x06008911
        public virtual System.TimeSpan get_TimeLeft(); // 0x06008912
        public virtual System.Boolean get_IsEmpty(); // 0x06008913
        protected System.Void .ctor(); // 0x06008914
        public virtual System.Boolean CheckScreenIsExcluded(BusinessTour.Offers.PlacingID placing); // 0x06008915
        public virtual BusinessTour.Offers.IOfferSlotContent GetContent(BusinessTour.Offers.OfferSlot slot); // 0x06008916
        public virtual Type#26290 GetContent(); // 0x06008917
    }

    // Token: 0x020014C3 | TypeDefIndex: 5314
    public enum OfferRank
    {
        Type#38121 value__; // 0x04004281
        Type#41344 Undefined; // 0x04004282
        Type#41344 RankOne; // 0x04004283
        Type#41344 RankTwo; // 0x04004284
        Type#41344 RankThree; // 0x04004285
    }

    // Token: 0x020014C4 | TypeDefIndex: 5315
    public enum OfferSlot
    {
        Type#38121 value__; // 0x04004286
        Type#41346 Undefined; // 0x04004287
        Type#41346 Slot1; // 0x04004288
        Type#41346 Slot2; // 0x04004289
        Type#41346 Slot3; // 0x0400428A
        Type#41346 Slot4; // 0x0400428B
        Type#41346 Slot5; // 0x0400428C
        Type#41346 Slot6; // 0x0400428D
    }

    // Token: 0x020014C5 | TypeDefIndex: 5316
    public interface IOfferSlotContent
    {
        System.Boolean IsEmpty { get; } // 0x17002335
        System.String ItemID { get; } // 0x17002336
        System.UInt64 Amount { get; } // 0x17002337
        System.UInt32 Multiplier { get; } // 0x17002338
        System.Boolean get_IsEmpty(); // 0x06008918
        System.String get_ItemID(); // 0x06008919
        System.UInt64 get_Amount(); // 0x0600891A
        System.UInt32 get_Multiplier(); // 0x0600891B
        System.Object ToLootboxRawContent(); // 0x0600891C
    }

    // Token: 0x020014C6 | TypeDefIndex: 5317
    internal class OfferSlotContent : BusinessTour.Offers.IOfferSlotContent
    {
        Type#45723 <ItemID>k__BackingField; // 0x0400428E
        Type#48224 <Amount>k__BackingField; // 0x0400428F
        Type#48194 <Multiplier>k__BackingField; // 0x04004290
        System.String ItemID { get; set; } // 0x17002339
        System.UInt64 Amount { get; set; } // 0x1700233A
        System.UInt32 Multiplier { get; set; } // 0x1700233B
        System.Boolean IsEmpty { get; } // 0x1700233C
        BusinessTour.Offers.IOfferSlotContent Empty { get; } // 0x1700233D
        public virtual System.String get_ItemID(); // 0x0600891D
        private System.Void set_ItemID(System.String value); // 0x0600891E
        public virtual System.UInt64 get_Amount(); // 0x0600891F
        private System.Void set_Amount(System.UInt64 value); // 0x06008920
        public virtual System.UInt32 get_Multiplier(); // 0x06008921
        private System.Void set_Multiplier(System.UInt32 value); // 0x06008922
        public virtual System.Boolean get_IsEmpty(); // 0x06008923
        public static BusinessTour.Offers.IOfferSlotContent get_Empty(); // 0x06008924
        public System.Void .ctor(System.String itemID, System.UInt64 amount); // 0x06008925
        public virtual System.Object ToLootboxRawContent(); // 0x06008926
    }

    // Token: 0x020014C7 | TypeDefIndex: 5318
    internal class OfferSlotsCollection : Type#8296
    {
        public System.Void .ctor(); // 0x06008927
    }

    // Token: 0x020014C8 | TypeDefIndex: 5319
    public interface IOffersService
    {
        Type#16434 Offer { get; } // 0x1700233E
        System.Boolean RequestInProcess { get; } // 0x1700233F
        Type#16434 get_Offer(); // 0x06008928
        System.Boolean get_RequestInProcess(); // 0x06008929
        System.Void DropActive(); // 0x0600892A
        System.Void RequestActive(); // 0x0600892B
        System.Void RequestActive(System.Action onSuccess, System.Action onFailure); // 0x0600892C
        System.Void Purchase(BusinessTour.Offers.IOfferPreset preset, System.Action onSuccess, System.Action onFailure); // 0x0600892D
        System.Void Exchange(System.String offerID, System.Action onSuccess, System.Action onFailure, BusinessTour.CloudScript cloudScriptToUse); // 0x0600892E
        System.Void ExchangeExisting(System.Action callback); // 0x0600892F
        System.Void ExchangeExisting(System.Action onExchanged, System.Action onNotExchanged); // 0x06008930
    }

    // Token: 0x020014C9 | TypeDefIndex: 5325
    internal class OffersService : BusinessTour.Entity, BusinessTour.Offers.IOffersService, System.IDisposable
    {
        Type#45735 _legacyLastPurchaseOfferTryID; // 0x04004291
        Type#45735 _lastPurchaseOfferTryID; // 0x04004292
        Type#21615 _offer; // 0x04004293
        Type#21615 _purchasingOffer; // 0x04004294
        Type#46859 _failureUpdatePeriod; // 0x04004295
        Type#35652 _updateTimer; // 0x04004296
        Type#28949 _requestInProcess; // 0x04004297
        Type#16434 Offer { get; } // 0x17002340
        System.Boolean RequestInProcess { get; } // 0x17002341
        public virtual Type#16434 get_Offer(); // 0x06008931
        public virtual System.Boolean get_RequestInProcess(); // 0x06008932
        public System.Void .ctor(BusinessTour.IContext context); // 0x06008933
        public virtual System.Void DropActive(); // 0x06008934
        public System.Void DropPurchasingCache(); // 0x06008935
        public virtual System.Void RequestActive(); // 0x06008936
        public virtual System.Void RequestActive(System.Action onSuccess, System.Action onFailure); // 0x06008937
        public virtual System.Void Purchase(BusinessTour.Offers.IOfferPreset offer, System.Action onSuccess, System.Action onFailure); // 0x06008938
        public virtual System.Void Exchange(System.String offerID, System.Action onSuccess, System.Action onFailure, BusinessTour.CloudScript cloudScriptToUse); // 0x06008939
        public virtual System.Void ExchangeExisting(System.Action callback); // 0x0600893A
        public virtual System.Void ExchangeExisting(System.Action onExchanged, System.Action onNotExchanged); // 0x0600893B
        public virtual System.Void Dispose(); // 0x0600893C
        private static System.Void .cctor(); // 0x0600893D
        private System.Void <.ctor>b__11_0(System.Object sender, System.Boolean focus); // 0x0600893E
        private BusinessTour.IGameService <>n__0(); // 0x0600893F
        private Creobit.Backend.Store.IStore <>n__1(); // 0x06008940
        private BusinessTour.IRewardsDisplayer <>n__2(); // 0x06008941
        private BusinessTour.ICurrencyDataProvider <>n__3(); // 0x06008942
        private BusinessTour.IItemsDataProvider <>n__4(); // 0x06008943

        // Token: 0x020014CA | TypeDefIndex: 5320
        private sealed class <>c__DisplayClass15_0
        {
            Type#41359 <>4__this; // 0x04004298
            Type#27436 onSuccess; // 0x04004299
            Type#27436 onFailure; // 0x0400429A
            Type#27436 <>9__4; // 0x0400429B
            public System.Void .ctor(); // 0x06008944
            internal System.Void <RequestActive>g__OnSuccess|0(System.String json); // 0x06008945
            internal System.Void <RequestActive>b__3(System.Int64 _); // 0x06008946
            internal System.Void <RequestActive>b__4(); // 0x06008947
            internal System.Void <RequestActive>g__OnFailure|1(System.String error); // 0x06008948
            internal System.Void <RequestActive>b__5(System.Int64 _); // 0x06008949
            internal System.Void <RequestActive>g__OnFailureWithCallback|2(System.String error); // 0x0600894A
        }

        // Token: 0x020014CB | TypeDefIndex: 5321
        private sealed class <>c__DisplayClass16_0
        {
            Type#27436 onSuccess; // 0x0400429C
            Type#36525 offer; // 0x0400429D
            Type#41359 <>4__this; // 0x0400429E
            Type#27436 onFailure; // 0x0400429F
            public System.Void .ctor(); // 0x0600894B
            internal System.Void <Purchase>g__OnOfferExchanged|0(); // 0x0600894C
            internal System.Void <Purchase>g__OnOfferNotExchanged|1(); // 0x0600894D
            internal System.Boolean <Purchase>b__2(Creobit.Backend.Store.IProduct product); // 0x0600894E
            internal System.Void <Purchase>b__3(); // 0x0600894F
        }

        // Token: 0x020014CC | TypeDefIndex: 5322
        private sealed class <>c__DisplayClass17_0
        {
            Type#45727 offerID; // 0x040042A0
            Type#41359 <>4__this; // 0x040042A1
            Type#27436 onSuccess; // 0x040042A2
            Type#27436 onFailure; // 0x040042A3
            public System.Void .ctor(); // 0x06008950
            internal System.Void <Exchange>g__OnSuccess|0(System.String json); // 0x06008951
            internal System.Void <Exchange>g__OnFailure|1(System.String error); // 0x06008952
        }

        // Token: 0x020014CD | TypeDefIndex: 5323
        private sealed class <>c__DisplayClass19_0
        {
            Type#41359 <>4__this; // 0x040042A4
            Type#27436 onExchanged; // 0x040042A5
            Type#27436 onNotExchanged; // 0x040042A6
            public System.Void .ctor(); // 0x06008953
            internal System.Void <ExchangeExisting>g__OnPlayerDataRecieved|0(System.String userId, Type#8491 data); // 0x06008954
            internal System.Void <ExchangeExisting>g__OnOfferExchanged|3(); // 0x06008955
            internal System.Void <ExchangeExisting>g__OnOfferNotExchanged|4(); // 0x06008956
            internal System.Void <ExchangeExisting>g__OnUserDataRequestFailed|1(System.String error); // 0x06008957
        }

        // Token: 0x020014CE | TypeDefIndex: 5324
        private sealed class <>c__DisplayClass19_1
        {
            Type#8493 data; // 0x040042A7
            Type#55431 CS$<>8__locals1; // 0x040042A8
            public System.Void .ctor(); // 0x06008958
            internal System.Void <ExchangeExisting>g__CheckDefaultOffer|2(); // 0x06008959
        }
    }

    // Token: 0x020014CF | TypeDefIndex: 5326
    public enum PlacingID
    {
        Type#38121 value__; // 0x040042A9
        Type#42010 Undefined; // 0x040042AA
        Type#42010 SoloLobby; // 0x040042AB
        Type#42010 MainMenu; // 0x040042AC
        Type#42010 Tournament; // 0x040042AD
        Type#42010 CharacterCollection; // 0x040042AE
    }

    // Token: 0x020014D0 | TypeDefIndex: 5327
    public enum ContentType
    {
        Type#38121 value__; // 0x040042AF
        Type#30610 Undefined; // 0x040042B0
        Type#30610 Character; // 0x040042B1
        Type#30610 Dice; // 0x040042B2
        Type#30610 Emoji; // 0x040042B3
        Type#30610 Background; // 0x040042B4
        Type#30610 Lootbox; // 0x040042B5
    }

    // Token: 0x020014D1 | TypeDefIndex: 5328
    public class OfferAvatarView : UnityEngine.MonoBehaviour
    {
        Type#46188 _title; // 0x040042B6
        Type#37626 _avatar; // 0x040042B7
        public System.Void SetImage(UnityEngine.Sprite sprite); // 0x0600895A
        public System.Void SetTitle(BusinessTour.IRxLocale locale); // 0x0600895B
        public System.Void .ctor(); // 0x0600895C
        private System.Void <SetTitle>b__3_0(System.String x); // 0x0600895D
    }

    // Token: 0x020014D2 | TypeDefIndex: 5329
    public class OfferLargeBackgroundPreview : Type#19346
    {
        Type#37626 _image; // 0x040042B8
        public virtual System.Void Initialize(BusinessTour.Offers.OfferLargeBackgroundItemData data); // 0x0600895E
        public System.Void .ctor(); // 0x0600895F
    }

    // Token: 0x020014D3 | TypeDefIndex: 5330
    public class OfferLargeBackgroundItemData : BusinessTour.Offers.OfferLargeItemData
    {
        Type#45264 Preview; // 0x040042B9
        BusinessTour.Offers.ContentType Type { get; } // 0x17002342
        public virtual BusinessTour.Offers.ContentType get_Type(); // 0x06008960
        public System.Void .ctor(UnityEngine.Sprite preview); // 0x06008961
    }

    // Token: 0x020014D4 | TypeDefIndex: 5331
    public class OfferLargeCharacterPreview : Type#19347
    {
        Type#41314 _avatar; // 0x040042BA
        Type#47189 _root; // 0x040042BB
        Type#29434 _canvas; // 0x040042BC
        Type#38101 _orderOffset; // 0x040042BD
        public virtual System.Void Initialize(BusinessTour.Offers.OfferLargeCharacterItemData data); // 0x06008962
        public System.Void .ctor(); // 0x06008963
    }

    // Token: 0x020014D5 | TypeDefIndex: 5332
    public class OfferLargeCharacterItemData : BusinessTour.Offers.OfferLargeItemData
    {
        Type#35327 Character; // 0x040042BE
        Type#45264 Avatar; // 0x040042BF
        Type#37002 Name; // 0x040042C0
        BusinessTour.Offers.ContentType Type { get; } // 0x17002343
        public virtual BusinessTour.Offers.ContentType get_Type(); // 0x06008964
        public System.Void .ctor(UnityEngine.Sprite avatar, BusinessTour.IRxLocale name, BusinessTour.ICharacterView character); // 0x06008965
    }

    // Token: 0x020014D6 | TypeDefIndex: 5338
    public class OfferLargeDicePreview : Type#19348
    {
        Type#44806 _restTime; // 0x040042C1
        Type#55424 _dices; // 0x040042C2
        Type#29434 _canvas; // 0x040042C3
        Type#38101 _orderOffset; // 0x040042C4
        Type#17778 _animations; // 0x040042C5
        Type#26673 _animation; // 0x040042C6
        public virtual System.Void Initialize(BusinessTour.Offers.OfferLargeDiceItemData data); // 0x06008966
        protected virtual System.Void OnShowed(); // 0x06008967
        private System.Collections.IEnumerator DoAnimationRoutine(); // 0x06008968
        private System.Collections.IEnumerator DoThrowDiceRoutine(); // 0x06008969
        public System.Void .ctor(); // 0x0600896A

        // Token: 0x020014D7 | TypeDefIndex: 5333
        public class DicesCollection : Type#21958
        {
            public System.Void .ctor(); // 0x0600896B
        }

        // Token: 0x020014D8 | TypeDefIndex: 5334
        private sealed class <>c__DisplayClass10_0
        {
            Type#41327 <>4__this; // 0x040042C7
            Type#38105 completedAnimationsCount; // 0x040042C8
            public System.Void .ctor(); // 0x0600896C
            internal System.Void <DoThrowDiceRoutine>b__0(BusinessTour.DiceAnimation animation); // 0x0600896D
            internal System.Boolean <DoThrowDiceRoutine>b__1(); // 0x0600896E
        }

        // Token: 0x020014D9 | TypeDefIndex: 5335
        private sealed class <>c__DisplayClass10_1
        {
            Type#31840 animation; // 0x040042C9
            Type#55419 CS$<>8__locals1; // 0x040042CA
            Type#47405 <>9__3; // 0x040042CB
            public System.Void .ctor(); // 0x0600896F
            internal System.Void <DoThrowDiceRoutine>b__2(); // 0x06008970
            internal System.Void <DoThrowDiceRoutine>b__3(); // 0x06008971
        }

        // Token: 0x020014DA | TypeDefIndex: 5336
        private sealed class <DoAnimationRoutine>d__9 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040042CC
            Type#41085 <>2__current; // 0x040042CD
            Type#41327 <>4__this; // 0x040042CE
            Type#49420 <tmp>5__2; // 0x040042CF
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002344
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002345
            public System.Void .ctor(System.Int32 <>1__state); // 0x06008972
            private virtual System.Void System.IDisposable.Dispose(); // 0x06008973
            private virtual System.Boolean MoveNext(); // 0x06008974
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06008975
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06008976
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06008977
        }

        // Token: 0x020014DB | TypeDefIndex: 5337
        private sealed class <DoThrowDiceRoutine>d__10 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040042D0
            Type#41085 <>2__current; // 0x040042D1
            Type#41327 <>4__this; // 0x040042D2
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002346
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002347
            public System.Void .ctor(System.Int32 <>1__state); // 0x06008978
            private virtual System.Void System.IDisposable.Dispose(); // 0x06008979
            private virtual System.Boolean MoveNext(); // 0x0600897A
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600897B
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600897C
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600897D
        }
    }

    // Token: 0x020014DC | TypeDefIndex: 5339
    public class OfferLargeDiceItemData : BusinessTour.Offers.OfferLargeItemData
    {
        Type#26676 AnimationSprites; // 0x040042D3
        Type#33911 TailEffect; // 0x040042D4
        Type#33911 EndEffect; // 0x040042D5
        BusinessTour.Offers.ContentType Type { get; } // 0x17002348
        public virtual BusinessTour.Offers.ContentType get_Type(); // 0x0600897E
        public System.Void .ctor(Type#26672 animation, UnityEngine.GameObject tail, UnityEngine.GameObject end); // 0x0600897F
    }

    // Token: 0x020014DD | TypeDefIndex: 5340
    public class OfferLargeEmojiPreview : Type#19349
    {
        Type#37626 _preview; // 0x040042D6
        public virtual System.Void Initialize(BusinessTour.Offers.OfferLargeEmojiItemData data); // 0x06008980
        public System.Void .ctor(); // 0x06008981
    }

    // Token: 0x020014DE | TypeDefIndex: 5341
    public class OfferLargeEmojiItemData : BusinessTour.Offers.OfferLargeItemData
    {
        Type#45264 Preview; // 0x040042D7
        BusinessTour.Offers.ContentType Type { get; } // 0x17002349
        public virtual BusinessTour.Offers.ContentType get_Type(); // 0x06008982
        public System.Void .ctor(UnityEngine.Sprite preview); // 0x06008983
    }

    // Token: 0x020014DF | TypeDefIndex: 5342
    public abstract class OfferLargeItemPreview : UnityEngine.MonoBehaviour
    {
        public abstract System.Void Show(BusinessTour.Offers.OfferLargeItemData data); // 0x06008984
        protected System.Void .ctor(); // 0x06008985
    }

    // Token: 0x020014E0 | TypeDefIndex: 5343
    public abstract class OfferLargeItemPreview`1 : BusinessTour.Offers.OfferLargeItemPreview
    {
        public virtual System.Void Show(BusinessTour.Offers.OfferLargeItemData data); // 0x06008986
        public abstract System.Void Initialize(Type#2475 data); // 0x06008987
        protected virtual System.Void OnShowed(); // 0x06008988
        protected System.Void .ctor(); // 0x06008989
    }

    // Token: 0x020014E1 | TypeDefIndex: 5345
    public class OfferLargeItemView : Type#19351
    {
        Type#55426 _previews; // 0x040042D8
        protected virtual System.Void InitializeView(BusinessTour.Offers.OfferLargeItemData data); // 0x0600898A
        public System.Void .ctor(); // 0x0600898B

        // Token: 0x020014E2 | TypeDefIndex: 5344
        public class PreviewsCollection : Type#21957
        {
            public System.Void .ctor(); // 0x0600898C
        }
    }

    // Token: 0x020014E3 | TypeDefIndex: 5346
    public abstract class OfferLargeItemData : BusinessTour.Offers.IOfferSlotData
    {
        BusinessTour.Offers.ContentType Type { get; } // 0x1700234A
        public abstract BusinessTour.Offers.ContentType get_Type(); // 0x0600898D
        protected System.Void .ctor(); // 0x0600898E
    }

    // Token: 0x020014E4 | TypeDefIndex: 5347
    public class OfferLargeLootboxPreview : Type#19350
    {
        Type#37626 _image; // 0x040042D9
        public virtual System.Void Initialize(BusinessTour.Offers.OfferLargeLootboxItemData data); // 0x0600898F
        public System.Void .ctor(); // 0x06008990
    }

    // Token: 0x020014E5 | TypeDefIndex: 5348
    public class OfferLargeLootboxItemData : BusinessTour.Offers.OfferLargeItemData
    {
        Type#45264 Preview; // 0x040042DA
        BusinessTour.Offers.ContentType Type { get; } // 0x1700234B
        public virtual BusinessTour.Offers.ContentType get_Type(); // 0x06008991
        public System.Void .ctor(UnityEngine.Sprite preview); // 0x06008992
    }

    // Token: 0x020014E6 | TypeDefIndex: 5349
    public class OfferPriceOnlyView : UnityEngine.MonoBehaviour
    {
        Type#46188 _price; // 0x040042DB
        public System.Void Show(Creobit.Backend.Store.IPrice price); // 0x06008993
        public System.Void Hide(); // 0x06008994
        public System.Void .ctor(); // 0x06008995
    }

    // Token: 0x020014E7 | TypeDefIndex: 5350
    public class OfferPriceView : UnityEngine.MonoBehaviour
    {
        Type#41338 _priceOnly; // 0x040042DC
        Type#41342 _priceWithDiscount; // 0x040042DD
        public System.Void Show(Creobit.Backend.Store.IPrice newPrice, Creobit.Backend.Store.IPrice oldPrice); // 0x06008996
        public System.Void Hide(); // 0x06008997
        public System.Void .ctor(); // 0x06008998
    }

    // Token: 0x020014E8 | TypeDefIndex: 5351
    public class OfferPriceWithDiscountView : UnityEngine.MonoBehaviour
    {
        Type#46188 _newPrice; // 0x040042DE
        Type#46188 _oldPrice; // 0x040042DF
        Type#31946 _discount; // 0x040042E0
        public System.Void Show(Creobit.Backend.Store.IPrice newPrice, Creobit.Backend.Store.IPrice oldPrice); // 0x06008999
        public System.Void Hide(); // 0x0600899A
        public System.Void .ctor(); // 0x0600899B
    }

    // Token: 0x020014E9 | TypeDefIndex: 5352
    internal class OfferSlotDataFactory
    {
        Type#36934 _resources; // 0x040042E1
        Type#35332 _charactersProvider; // 0x040042E2
        public System.Void .ctor(BusinessTour.Entity services); // 0x0600899C
        public BusinessTour.Offers.IOfferSlotData Create(BusinessTour.IItemDefinition item, BusinessTour.Offers.IOfferSlotContent content); // 0x0600899D
    }

    // Token: 0x020014EA | TypeDefIndex: 5353
    public interface IOfferSlotData
    {
    }

    // Token: 0x020014EB | TypeDefIndex: 5354
    public abstract class OfferSlotViewBase : UnityEngine.MonoBehaviour
    {
        Type#29177 _button; // 0x040042E3
        public System.Void ClearBind(System.Action callback); // 0x0600899E
        public abstract System.Void Show(BusinessTour.Offers.IOfferSlotData data); // 0x0600899F
        public abstract System.Void Hide(); // 0x060089A0
        protected System.Void .ctor(); // 0x060089A1
    }

    // Token: 0x020014EC | TypeDefIndex: 5355
    public abstract class OfferSlotViewBase`1 : BusinessTour.Offers.OfferSlotViewBase
    {
        protected abstract System.Void InitializeView(Type#2476 data); // 0x060089A2
        public System.Void Show(Type#2476 data); // 0x060089A3
        public virtual System.Void Show(BusinessTour.Offers.IOfferSlotData data); // 0x060089A4
        public virtual System.Void Hide(); // 0x060089A5
        protected System.Void .ctor(); // 0x060089A6
    }

    // Token: 0x020014ED | TypeDefIndex: 5356
    public class OfferSmallItemView : Type#19352
    {
        Type#40513 _multiplier; // 0x040042E4
        Type#46188 _amount; // 0x040042E5
        Type#37626 _icon; // 0x040042E6
        protected virtual System.Void InitializeView(BusinessTour.Offers.OfferSmallItemData data); // 0x060089A7
        public System.Void .ctor(); // 0x060089A8
    }

    // Token: 0x020014EE | TypeDefIndex: 5357
    public class OfferSmallItemData : BusinessTour.Offers.IOfferSlotData
    {
        Type#48229 Amount; // 0x040042E7
        Type#45264 Preview; // 0x040042E8
        Type#48202 Multiplier; // 0x040042E9
        public System.Void .ctor(System.UInt64 amount, UnityEngine.Sprite preview, System.UInt32 multiplier); // 0x060089A9
    }

    // Token: 0x020014EF | TypeDefIndex: 5363
    public class UIOfferWindowController : Type#23199
    {
        Type#16216 _items; // 0x040042EA
        Type#36524 _offer; // 0x040042EB
        Type#47919 _view; // 0x040042EC
        Type#28949 _purchaseInProgress; // 0x040042ED
        Type#30329 _disposables; // 0x040042EE
        Type#39442 <LocaleKeyTryLater>k__BackingField; // 0x040042EF
        Type#39442 <LocaleKeyButtonOk>k__BackingField; // 0x040042F0
        Type#39442 <LocaleKeyButtonBuy>k__BackingField; // 0x040042F1
        Type#39442 <LocaleKeyTitle>k__BackingField; // 0x040042F2
        System.String ViewPrefabName { get; } // 0x1700234C
        BusinessTour.LocaleKey LocaleKeyTryLater { get; } // 0x1700234D
        BusinessTour.LocaleKey LocaleKeyButtonOk { get; } // 0x1700234E
        BusinessTour.LocaleKey LocaleKeyButtonBuy { get; } // 0x1700234F
        BusinessTour.LocaleKey LocaleKeyTitle { get; } // 0x17002350
        protected virtual System.String get_ViewPrefabName(); // 0x060089AA
        protected virtual BusinessTour.LocaleKey get_LocaleKeyTryLater(); // 0x060089AB
        protected virtual BusinessTour.LocaleKey get_LocaleKeyButtonOk(); // 0x060089AC
        protected virtual BusinessTour.LocaleKey get_LocaleKeyButtonBuy(); // 0x060089AD
        protected virtual BusinessTour.LocaleKey get_LocaleKeyTitle(); // 0x060089AE
        public System.Void .ctor(BusinessTour.IContext context); // 0x060089AF
        public virtual System.Void Initialize(Type#16579 binder, Type#26517 args); // 0x060089B0
        private System.Void ShowItemPreview(BusinessTour.IItemDefinition definition); // 0x060089B1
        protected virtual System.Void Purchase(); // 0x060089B2
        public System.Void Dispose(); // 0x060089B3
        public virtual System.Void Close(); // 0x060089B4
        private System.Void <Initialize>b__20_1(BusinessTour.Offers.IOfferPreset x); // 0x060089B5
        private BusinessTour.IItemDefinition <Initialize>b__20_7(System.String x); // 0x060089B6
        private System.Boolean <Purchase>b__22_0(Creobit.Backend.Store.IProduct x); // 0x060089B7
        private System.Void <Purchase>b__22_1(); // 0x060089B8
        private System.Void <Purchase>b__22_2(); // 0x060089B9
        private System.Void <Purchase>g__OnSuccessfulPurchase|22_3(); // 0x060089BA
        private System.Void <Purchase>g__OnPurchaseFailed|22_4(); // 0x060089BB
        private System.Collections.IEnumerator <Purchase>g__DoInformPurchaseFailedRoutine|22_5(); // 0x060089BC
        private System.Boolean <Purchase>b__22_6(); // 0x060089BD

        // Token: 0x020014F0 | TypeDefIndex: 5358
        private sealed class <<Purchase>g__DoInformPurchaseFailedRoutine|22_5>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040042F3
            Type#41085 <>2__current; // 0x040042F4
            Type#47914 <>4__this; // 0x040042F5
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002351
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002352
            public System.Void .ctor(System.Int32 <>1__state); // 0x060089BE
            private virtual System.Void System.IDisposable.Dispose(); // 0x060089BF
            private virtual System.Boolean MoveNext(); // 0x060089C0
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060089C1
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060089C2
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060089C3
        }

        // Token: 0x020014F1 | TypeDefIndex: 5359
        private sealed class <>c
        {
            Type#58313 <>9; // 0x040042F6
            Type#10503 <>9__20_0; // 0x040042F7
            Type#10504 <>9__20_4; // 0x040042F8
            Type#10505 <>9__20_5; // 0x040042F9
            Type#10702 <>9__20_6; // 0x040042FA
            private static System.Void .cctor(); // 0x060089C4
            public System.Void .ctor(); // 0x060089C5
            internal System.Boolean <Initialize>b__20_0(BusinessTour.Offers.IOfferPreset x); // 0x060089C6
            internal System.Boolean <Initialize>b__20_4(BusinessTour.Offers.IOfferSlotContent x); // 0x060089C7
            internal System.String <Initialize>b__20_5(BusinessTour.Offers.IOfferSlotContent x); // 0x060089C8
            internal System.String <Initialize>b__20_6(System.String x); // 0x060089C9
        }

        // Token: 0x020014F2 | TypeDefIndex: 5360
        private sealed class <>c__DisplayClass20_0
        {
            Type#36525 offer; // 0x040042FB
            Type#47914 <>4__this; // 0x040042FC
            public System.Void .ctor(); // 0x060089CA
            internal System.Boolean <Initialize>b__2(Creobit.Backend.Store.IProduct x); // 0x060089CB
            internal System.Boolean <Initialize>b__3(Creobit.Backend.Store.IProduct x); // 0x060089CC
        }

        // Token: 0x020014F3 | TypeDefIndex: 5361
        private sealed class <>c__DisplayClass20_1
        {
            Type#45727 x; // 0x040042FD
            public System.Void .ctor(); // 0x060089CD
            internal System.Boolean <Initialize>b__8(Type#11646 d); // 0x060089CE
        }

        // Token: 0x020014F4 | TypeDefIndex: 5362
        private sealed class <>c__DisplayClass20_2
        {
            Type#36135 item; // 0x040042FE
            Type#58315 CS$<>8__locals1; // 0x040042FF
            public System.Void .ctor(); // 0x060089CF
            internal System.Void <Initialize>b__9(); // 0x060089D0
        }
    }

    // Token: 0x020014F5 | TypeDefIndex: 5364
    public static class UIOfferWindowControllersFactory
    {
        public static BusinessTour.Offers.UIOfferWindowController Create(BusinessTour.IContext context); // 0x060089D1
    }

    // Token: 0x020014F6 | TypeDefIndex: 5365
    public class UIOfferWindowController_NS : BusinessTour.Offers.UIOfferWindowController
    {
        public System.Void .ctor(BusinessTour.IContext context); // 0x060089D2
    }

    // Token: 0x020014F7 | TypeDefIndex: 5366
    public class UIOfferWindowController_PS4 : BusinessTour.Offers.UIOfferWindowController
    {
        public System.Void .ctor(BusinessTour.IContext context); // 0x060089D3
    }

    // Token: 0x020014F8 | TypeDefIndex: 5368
    public class UIOfferWindowView : BusinessTour.UIWindowCommonView
    {
        Type#46188 _title; // 0x04004300
        Type#46188 _taxDisclamer; // 0x04004301
        Type#41340 _price; // 0x04004302
        Type#58319 _slots; // 0x04004303
        Type#38757 <PurchaseButton>k__BackingField; // 0x04004304
        UnityEngine.UI.LabelButton PurchaseButton { get; set; } // 0x17002353
        public UnityEngine.UI.LabelButton get_PurchaseButton(); // 0x060089D4
        private System.Void set_PurchaseButton(UnityEngine.UI.LabelButton value); // 0x060089D5
        public System.Void SetTitle(BusinessTour.IRxLocale title); // 0x060089D6
        public System.Void SetTaxDisclamer(System.String text); // 0x060089D7
        public System.Void SetPrice(Creobit.Backend.Store.IPrice newPrice, Creobit.Backend.Store.IPrice oldPrice); // 0x060089D8
        public System.Void BindSlot(BusinessTour.Offers.OfferSlot slot, System.Action callback); // 0x060089D9
        public System.Void ShowSlot(BusinessTour.Offers.OfferSlot slot, BusinessTour.Offers.IOfferSlotData data); // 0x060089DA
        public System.Void HideSlot(BusinessTour.Offers.OfferSlot slot); // 0x060089DB
        public System.Void .ctor(); // 0x060089DC
        private System.Void <SetTitle>b__9_0(System.String x); // 0x060089DD

        // Token: 0x020014F9 | TypeDefIndex: 5367
        public class OfferSlots : Type#21977
        {
            public System.Void .ctor(); // 0x060089DE
        }
    }

}