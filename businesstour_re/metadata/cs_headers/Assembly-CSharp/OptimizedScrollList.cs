// Assembly: Assembly-CSharp.dll

namespace OptimizedScrollList
{
    // Token: 0x02000106 | TypeDefIndex: 261
    public enum ScrollDirection
    {
        Type#38121 value__; // 0x040002FD
        Type#44223 NONE; // 0x040002FE
        Type#44223 LEFT; // 0x040002FF
        Type#44223 RIGHT; // 0x04000300
        Type#44223 UP; // 0x04000301
        Type#44223 DOWN; // 0x04000302
    }

    // Token: 0x02000107 | TypeDefIndex: 267
    public class DynamicScroll`2
    {
        Type#44824 CONTENT_OFFSET_FIXER_LIMIT; // 0x04000303
        Type#21284 ObjectPool; // 0x04000304
        Type#44809 Spacing; // 0x04000305
        Type#28953 CentralizeOnStop; // 0x04000306
        Type#6881 OnDragEvent; // 0x04000307
        Type#23263 OnBeginDragEvent; // 0x04000308
        Type#23263 OnEndDragEvent; // 0x04000309
        Type#49216 _verticalLayoutGroup; // 0x0400030A
        Type#34834 _horizontalLayoutGroup; // 0x0400030B
        Type#34522 _gridLayoutGroup; // 0x0400030C
        Type#30608 _contentSizeFitter; // 0x0400030D
        Type#28949 _isVertical; // 0x0400030E
        Type#28949 _isHorizontal; // 0x0400030F
        Type#28949 _isDragging; // 0x04000310
        Type#38101 _maxAllowedIndex; // 0x04000311
        Type#44222 _lastInvalidDirections; // 0x04000312
        Type#56711 _movementType; // 0x04000313
        Type#28949 _isScrollingEnabled; // 0x04000314
        Type#49075 _newAnchoredPosition; // 0x04000315
        Type#49075 _scrollVelocity; // 0x04000316
        Type#49075 _lastPos; // 0x04000317
        Type#49075 _clampedPosition; // 0x04000318
        Type#13602 _infoList; // 0x04000319
        Type#47400 _forceMoveTween; // 0x0400031A
        Type#35652 _timer; // 0x0400031B
        Type#32197 <ScrollRect>k__BackingField; // 0x0400031C
        Type#4164 <CentralizedObject>k__BackingField; // 0x0400031D
        Type#13601 RawDataList { get; } // 0x170000A6
        OptimizedScrollList.DynamicScrollRect ScrollRect { get; set; } // 0x170000A7
        Type#4163 CentralizedObject { get; set; } // 0x170000A8
        System.Int32 MaxAllowedIndex { get; set; } // 0x170000A9
        public Type#13601 get_RawDataList(); // 0x06000580
        public OptimizedScrollList.DynamicScrollRect get_ScrollRect(); // 0x06000581
        private System.Void set_ScrollRect(OptimizedScrollList.DynamicScrollRect value); // 0x06000582
        public Type#4163 get_CentralizedObject(); // 0x06000583
        private System.Void set_CentralizedObject(Type#4163 value); // 0x06000584
        private System.Int32 get_MaxAllowedIndex(); // 0x06000585
        private System.Void set_MaxAllowedIndex(System.Int32 value); // 0x06000586
        public System.Void Initialize(OptimizedScrollList.DynamicScrollRect scrollRect); // 0x06000587
        public System.Void Initiate(OptimizedScrollList.DynamicScrollRect scrollRect, Type#13601 infoList, System.Int32 startIndex, UnityEngine.GameObject objReference, Type#28971 createMoreIfNeeded, Type#19138 forceAmount); // 0x06000588
        private System.Void SetCentralizedObject(); // 0x06000589
        public System.Void ChangeList(Type#13601 infoList, Type#38122 startIndex, Type#28971 resetContentPosition); // 0x0600058A
        private System.Void CreateList(System.Int32 startIndex); // 0x0600058B
        public System.Void RefreshPosition(); // 0x0600058C
        public System.Void ResetGrid(); // 0x0600058D
        private System.Void OnScrollRectEnabled(UniRx.Unit unit); // 0x0600058E
        private System.Void OnScroll(UnityEngine.Vector2 pos); // 0x0600058F
        private System.Void ResetAdditionalContent(); // 0x06000590
        private System.Void OnBeginDrag(UnityEngine.EventSystems.PointerEventData pointData); // 0x06000591
        private System.Void OnEndDrag(UnityEngine.EventSystems.PointerEventData pointData); // 0x06000592
        private System.Void OnStopMoving(UnityEngine.EventSystems.PointerEventData arg0); // 0x06000593
        private System.Void ApplyOffsetIfNeeded(); // 0x06000594
        private System.Void StopScrollAndChangeContentPosition(UnityEngine.Vector2 pos); // 0x06000595
        private OptimizedScrollList.ScrollDirection LimitScroll(); // 0x06000596
        public System.Boolean CanMove(OptimizedScrollList.ScrollDirection directions); // 0x06000597
        public System.Void ToggleScroll(System.Boolean active); // 0x06000598
        private System.Void UpdateObjectsCentralizedPosition(); // 0x06000599
        private System.Void SetElementActive(Type#4163 element, System.Boolean isActive); // 0x0600059A
        private System.Void SetListToIndex(System.Int32 index); // 0x0600059B
        public System.Void MoveToIndex(System.Int32 index, Type#19210 totalTime, Type#19210 timePerElement); // 0x0600059C
        public Type#4163 GetCentralizedObject(); // 0x0600059D
        public Type#4163 GetLowest(); // 0x0600059E
        public Type#4163 GetHighest(); // 0x0600059F
        public Type#16321 GetAllObjects(); // 0x060005A0
        public System.Void ResetContentPosition(); // 0x060005A1
        public System.Void ShowOnlyTopElements(System.Int32 index); // 0x060005A2
        public System.Void ShowAllElements(); // 0x060005A3
        public System.Void HideAllElements(); // 0x060005A4
        public System.Void Dispose(); // 0x060005A5
        private System.Void UpdateScrollEnableState(); // 0x060005A6
        public System.Void .ctor(); // 0x060005A7
        private System.Void <Initiate>b__39_0(Type#4163 x); // 0x060005A8
        private System.Void <ResetGrid>b__44_0(System.Int64 x); // 0x060005A9
        internal static System.Void <ResetGrid>g__SetGridActive|44_1(UnityEngine.Behaviour grid, System.Boolean isActive); // 0x060005AA
        private System.Void <OnScroll>g__ResetObjects|46_0(Type#24221 ); // 0x060005AB
        private System.Void <ResetAdditionalContent>g__ResetContent|47_0(UnityEngine.RectTransform content, System.Boolean isFirst); // 0x060005AC

        // Token: 0x02000108 | TypeDefIndex: 262
        private sealed class <>c
        {
            Type#5759 <>9; // 0x0400031E
            Type#10205 <>9__44_2; // 0x0400031F
            Type#10205 <>9__44_3; // 0x04000320
            private static System.Void .cctor(); // 0x060005AD
            public System.Void .ctor(); // 0x060005AE
            internal System.Boolean <ResetGrid>b__44_2(Type#4408 y); // 0x060005AF
            internal System.Boolean <ResetGrid>b__44_3(Type#4408 y); // 0x060005B0
        }

        // Token: 0x02000109 | TypeDefIndex: 263
        private sealed class <>c__DisplayClass43_0
        {
            Type#38105 index; // 0x04000321
            Type#21319 <>9__0; // 0x04000322
            public System.Void .ctor(); // 0x060005B1
            internal System.Boolean <RefreshPosition>b__0(Type#4409 x); // 0x060005B2
        }

        // Token: 0x0200010A | TypeDefIndex: 264
        private struct <>c__DisplayClass46_0
        {
            Type#4411 lowestObj; // 0x04000323
            Type#8739 <>4__this; // 0x04000324
            Type#43255 lowestRect; // 0x04000325
            Type#4411 highestObj; // 0x04000326
            Type#43255 highestRect; // 0x04000327
        }

        // Token: 0x0200010B | TypeDefIndex: 265
        private sealed class <>c__DisplayClass51_0
        {
            Type#49078 objAnchoredPos; // 0x04000328
            Type#44809 v; // 0x04000329
            public System.Void .ctor(); // 0x060005B3
            internal System.Void <ApplyOffsetIfNeeded>b__0(Type#4412 x); // 0x060005B4
        }

        // Token: 0x0200010C | TypeDefIndex: 266
        private sealed class <>c__DisplayClass51_1
        {
            Type#49078 objAnchoredPos; // 0x0400032A
            Type#44809 v; // 0x0400032B
            public System.Void .ctor(); // 0x060005B5
            internal System.Void <ApplyOffsetIfNeeded>b__1(Type#4413 x); // 0x060005B6
        }
    }

    // Token: 0x0200010D | TypeDefIndex: 268
    public abstract class DynamicScrollObject`1 : OptimizedScrollList.PoolingObject, OptimizedScrollList.IScrollItem, System.IComparable
    {
        Type#27435 refreshListAction; // 0x0400032C
        Type#43254 rectTransform; // 0x0400032D
        Type#38101 <CurrentIndex>k__BackingField; // 0x0400032E
        Type#28949 <IsCentralized>k__BackingField; // 0x0400032F
        Type#49075 <PositionInViewport>k__BackingField; // 0x04000330
        Type#49075 <DistanceFromCenter>k__BackingField; // 0x04000331
        System.Single CurrentHeight { get; set; } // 0x170000AA
        System.Single CurrentWidth { get; set; } // 0x170000AB
        System.Int32 CurrentIndex { get; set; } // 0x170000AC
        System.Boolean IsCentralized { get; set; } // 0x170000AD
        UnityEngine.Vector2 PositionInViewport { get; set; } // 0x170000AE
        UnityEngine.Vector2 DistanceFromCenter { get; set; } // 0x170000AF
        UnityEngine.RectTransform RectTransform { get; } // 0x170000B0
        public virtual System.Single get_CurrentHeight(); // 0x060005B7
        public virtual System.Void set_CurrentHeight(System.Single value); // 0x060005B8
        public virtual System.Single get_CurrentWidth(); // 0x060005B9
        public virtual System.Void set_CurrentWidth(System.Single value); // 0x060005BA
        public virtual System.Int32 get_CurrentIndex(); // 0x060005BB
        public virtual System.Void set_CurrentIndex(System.Int32 value); // 0x060005BC
        public System.Boolean get_IsCentralized(); // 0x060005BD
        private System.Void set_IsCentralized(System.Boolean value); // 0x060005BE
        public UnityEngine.Vector2 get_PositionInViewport(); // 0x060005BF
        private System.Void set_PositionInViewport(UnityEngine.Vector2 value); // 0x060005C0
        public UnityEngine.Vector2 get_DistanceFromCenter(); // 0x060005C1
        private System.Void set_DistanceFromCenter(UnityEngine.Vector2 value); // 0x060005C2
        public virtual UnityEngine.RectTransform get_RectTransform(); // 0x060005C3
        public virtual System.Void Reset(); // 0x060005C4
        public virtual System.Void UpdateScrollObject(Type#2096 item, System.Int32 index); // 0x060005C5
        public virtual System.Void SetRefreshListAction(System.Action action); // 0x060005C6
        public virtual System.Void SetPositionInViewport(UnityEngine.Vector2 position, UnityEngine.Vector2 distanceFromCenter); // 0x060005C7
        public virtual System.Void OnObjectIsCentralized(); // 0x060005C8
        public virtual System.Void OnObjectIsNotCentralized(); // 0x060005C9
        public virtual System.Int32 CompareTo(System.Object obj); // 0x060005CA
        public virtual System.Void ResetSize(); // 0x060005CB
        protected System.Void .ctor(); // 0x060005CC
    }

    // Token: 0x0200010E | TypeDefIndex: 269
    public class DynamicScrollRectEvent : Type#23262
    {
        public System.Void .ctor(); // 0x060005CD
    }

    // Token: 0x0200010F | TypeDefIndex: 274
    public class DynamicScrollRect : UnityEngine.UI.ScrollRect
    {
        Type#44822 TimeToHoldVelocity; // 0x04000332
        Type#43253 _startAdditionalContent; // 0x04000333
        Type#43253 _endAdditionalContent; // 0x04000334
        Type#44245 horizontalScrollbar; // 0x04000335
        Type#44245 verticalScrollbar; // 0x04000336
        Type#32201 onEndDrag; // 0x04000337
        Type#32201 onBeginDrag; // 0x04000338
        Type#32201 onStopMoving; // 0x04000339
        Type#56712 RealMovementType; // 0x0400033A
        Type#28953 NeedElasticReturn; // 0x0400033B
        Type#49078 ClampedPosition; // 0x0400033C
        Type#28949 _isDragging; // 0x0400033D
        Type#28949 _isWaitingToStop; // 0x0400033E
        Type#28949 _isScrollTotalSizeRelevant; // 0x0400033F
        Type#44806 _cachedScrollTotalSize; // 0x04000340
        Type#49075 _pointerStartLocalCursor; // 0x04000341
        Type#30757 _scrollingCoroutine; // 0x04000342
        Type#38101 <MaxAllowedIndex>k__BackingField; // 0x04000343
        Type#49075 <FillObjectSize>k__BackingField; // 0x04000344
        System.Int32 MaxAllowedIndex { get; set; } // 0x170000B1
        UnityEngine.Vector2 FillObjectSize { get; set; } // 0x170000B2
        UnityEngine.RectTransform EndAdditionalContent { get; } // 0x170000B3
        UnityEngine.RectTransform StartAdditionalContent { get; } // 0x170000B4
        System.Single ScrollTotalSize { get; } // 0x170000B5
        protected System.Int32 get_MaxAllowedIndex(); // 0x060005CE
        public System.Void set_MaxAllowedIndex(System.Int32 value); // 0x060005CF
        protected UnityEngine.Vector2 get_FillObjectSize(); // 0x060005D0
        public System.Void set_FillObjectSize(UnityEngine.Vector2 value); // 0x060005D1
        public UnityEngine.RectTransform get_EndAdditionalContent(); // 0x060005D2
        public UnityEngine.RectTransform get_StartAdditionalContent(); // 0x060005D3
        protected System.Single get_ScrollTotalSize(); // 0x060005D4
        protected virtual System.Void Awake(); // 0x060005D5
        private System.Collections.IEnumerator PreventInitialMovement(); // 0x060005D6
        public virtual System.Void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x060005D7
        public virtual System.Void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x060005D8
        public virtual System.Void OnDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x060005D9
        public System.Void SetCurrentActiveOjbect(UnityEngine.GameObject obj, System.Int32 step); // 0x060005DA
        private System.Single RubberDelta(System.Single overStretching, System.Single viewSize); // 0x060005DB
        protected virtual System.Void Update(); // 0x060005DC
        protected virtual System.Void LateUpdate(); // 0x060005DD
        protected virtual System.Void AdjustScrollbars(); // 0x060005DE
        private Type#23596 GetScrollbarHandle(); // 0x060005DF
        private System.Void AdjustContentForScrollbar(System.Single scrollbarValue); // 0x060005E0
        private System.Single CalculateScrollTotalSize(); // 0x060005E1
        private System.Void OnMovementStop(); // 0x060005E2
        private System.Void EnsureLayoutHasRebuilt(); // 0x060005E3
        private UnityEngine.Vector2 CalculateOffset(UnityEngine.Vector2 delta); // 0x060005E4
        internal UnityEngine.Vector2 InternalCalculateOffset(Type#24475 viewBounds, Type#24934 delta); // 0x060005E5
        public System.Void .ctor(); // 0x060005E6
        private System.Void <AdjustScrollbars>g__AdjustScrollBar|40_0(UnityEngine.UI.Scrollbar scrollbar, ScrollbarVisibility visibility); // 0x060005E7

        // Token: 0x02000110 | TypeDefIndex: 270
        private sealed class <>c
        {
            Type#52728 <>9; // 0x04000345
            Type#10664 <>9__36_4; // 0x04000346
            Type#10664 <>9__36_5; // 0x04000347
            private static System.Void .cctor(); // 0x060005E8
            public System.Void .ctor(); // 0x060005E9
            internal System.Single <SetCurrentActiveOjbect>b__36_4(UnityEngine.RectTransform x); // 0x060005EA
            internal System.Single <SetCurrentActiveOjbect>b__36_5(UnityEngine.RectTransform x); // 0x060005EB
        }

        // Token: 0x02000111 | TypeDefIndex: 272
        private sealed class <>c__DisplayClass36_0
        {
            Type#18211 parentsChain; // 0x04000348
            Type#43255 currentRect; // 0x04000349
            Type#32198 <>4__this; // 0x0400034A
            Type#38105 step; // 0x0400034B
            Type#27436 moveScrollDelegate; // 0x0400034C
            Type#9853 isFinishedDelegate; // 0x0400034D
            public System.Void .ctor(); // 0x060005EC
            internal System.Boolean <SetCurrentActiveOjbect>b__0(); // 0x060005ED
            internal System.Boolean <SetCurrentActiveOjbect>b__1(); // 0x060005EE
            internal System.Void <SetCurrentActiveOjbect>b__2(); // 0x060005EF
            internal System.Collections.IEnumerator <SetCurrentActiveOjbect>g__FixPositionCoroutine|3(); // 0x060005F0

            // Token: 0x02000112 | TypeDefIndex: 271
            private sealed class <<SetCurrentActiveOjbect>g__FixPositionCoroutine|3>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x0400034E
                Type#41085 <>2__current; // 0x0400034F
                Type#52730 <>4__this; // 0x04000350
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000B6
                System.Object System.Collections.IEnumerator.Current { get; } // 0x170000B7
                public System.Void .ctor(System.Int32 <>1__state); // 0x060005F1
                private virtual System.Void System.IDisposable.Dispose(); // 0x060005F2
                private virtual System.Boolean MoveNext(); // 0x060005F3
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060005F4
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060005F5
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060005F6
            }
        }

        // Token: 0x02000113 | TypeDefIndex: 273
        private sealed class <PreventInitialMovement>d__32 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000351
            Type#41085 <>2__current; // 0x04000352
            Type#32198 <>4__this; // 0x04000353
            Type#44806 <timePassed>5__2; // 0x04000354
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000B8
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000B9
            public System.Void .ctor(System.Int32 <>1__state); // 0x060005F7
            private virtual System.Void System.IDisposable.Dispose(); // 0x060005F8
            private virtual System.Boolean MoveNext(); // 0x060005F9
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060005FA
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060005FB
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060005FC
        }
    }

    // Token: 0x02000114 | TypeDefIndex: 275
    public interface IScrollItem
    {
        System.Int32 CurrentIndex { get; set; } // 0x170000BA
        UnityEngine.RectTransform RectTransform { get; } // 0x170000BB
        System.Void Reset(); // 0x060005FD
        System.Int32 get_CurrentIndex(); // 0x060005FE
        System.Void set_CurrentIndex(System.Int32 value); // 0x060005FF
        UnityEngine.RectTransform get_RectTransform(); // 0x06000600
    }

    // Token: 0x02000115 | TypeDefIndex: 276
    public interface IPooling
    {
        System.String objectName { get; } // 0x170000BC
        System.Boolean isUsing { get; set; } // 0x170000BD
        System.String get_objectName(); // 0x06000601
        System.Boolean get_isUsing(); // 0x06000602
        System.Void set_isUsing(System.Boolean value); // 0x06000603
        System.Void OnCollect(); // 0x06000604
        System.Void OnRelease(); // 0x06000605
    }

    // Token: 0x02000116 | TypeDefIndex: 280
    public class Pooling`1 : Type#17515
    {
        Type#19268 OnObjectCreationCallBack; // 0x04000355
        Type#28953 createMoreIfNeeded; // 0x04000356
        Type#47189 _parent; // 0x04000357
        Type#49107 _startPos; // 0x04000358
        Type#33905 _referenceObject; // 0x04000359
        event Type#19267 OnObjectCreationCallBack; // 0x1400001A
        public System.Void add_OnObjectCreationCallBack(Type#19267 value); // 0x06000606
        public System.Void remove_OnObjectCreationCallBack(Type#19267 value); // 0x06000607
        public Type#21283 Initialize(UnityEngine.GameObject refObject, UnityEngine.Transform parent); // 0x06000608
        public Type#21283 Initialize(System.Int32 amount, UnityEngine.GameObject refObject, UnityEngine.Transform parent, Type#28971 startState); // 0x06000609
        public Type#21283 Initialize(System.Int32 amount, UnityEngine.GameObject refObject, UnityEngine.Transform parent, UnityEngine.Vector3 worldPos, Type#28971 startState); // 0x0600060A
        public Type#2502 Collect(Type#47194 parent, Type#19249 position, Type#28971 localPosition); // 0x0600060B
        public System.Void ReleaseAllUsingObjects(); // 0x0600060C
        public System.Void ReleaseAllWithState(System.Boolean active); // 0x0600060D
        public System.Void Release(Type#2502 obj); // 0x0600060E
        public Type#17515 GetAllWithState(System.Boolean active); // 0x0600060F
        private Type#2502 CreateObject(Type#47194 parent, Type#19249 position); // 0x06000610
        public System.Void .ctor(); // 0x06000611

        // Token: 0x02000117 | TypeDefIndex: 277
        public sealed class ObjectCreationCallback : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000612
            public virtual System.Void Invoke(Type#3324 obj); // 0x06000613
            public virtual System.IAsyncResult BeginInvoke(Type#3324 obj, System.AsyncCallback callback, System.Object object); // 0x06000614
            public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000615
        }

        // Token: 0x02000118 | TypeDefIndex: 278
        private sealed class <>c
        {
            Type#5734 <>9; // 0x0400035A
            Type#21317 <>9__11_0; // 0x0400035B
            private static System.Void .cctor(); // 0x06000616
            public System.Void .ctor(); // 0x06000617
            internal System.Boolean <Collect>b__11_0(Type#3322 x); // 0x06000618
        }

        // Token: 0x02000119 | TypeDefIndex: 279
        private sealed class <>c__DisplayClass15_0
        {
            Type#28953 active; // 0x0400035C
            public System.Void .ctor(); // 0x06000619
            internal System.Boolean <GetAllWithState>b__0(Type#3323 x); // 0x0600061A
        }
    }

    // Token: 0x0200011A | TypeDefIndex: 281
    public abstract class PoolingObject : UnityEngine.MonoBehaviour, OptimizedScrollList.IPooling
    {
        Type#28949 <isUsing>k__BackingField; // 0x0400035D
        System.String objectName { get; } // 0x170000BE
        System.Boolean isUsing { get; set; } // 0x170000BF
        public virtual System.String get_objectName(); // 0x0600061B
        public virtual System.Boolean get_isUsing(); // 0x0600061C
        public virtual System.Void set_isUsing(System.Boolean value); // 0x0600061D
        public virtual System.Void OnCollect(); // 0x0600061E
        public virtual System.Void OnRelease(); // 0x0600061F
        protected System.Void .ctor(); // 0x06000620
    }

}