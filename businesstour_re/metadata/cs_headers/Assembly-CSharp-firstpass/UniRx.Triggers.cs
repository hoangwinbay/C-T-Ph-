// Assembly: Assembly-CSharp-firstpass.dll

namespace UniRx.Triggers
{
    // Token: 0x0200016E | TypeDefIndex: 13992
    public class ObservableAnimatorTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22330 onAnimatorIK; // 0x0400041F
        Type#22336 onAnimatorMove; // 0x04000420
        private System.Void OnAnimatorIK(System.Int32 layerIndex); // 0x06000900
        public Type#15166 OnAnimatorIKAsObservable(); // 0x06000901
        private System.Void OnAnimatorMove(); // 0x06000902
        public Type#15182 OnAnimatorMoveAsObservable(); // 0x06000903
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000904
        public System.Void .ctor(); // 0x06000905
    }

    // Token: 0x0200016F | TypeDefIndex: 13993
    public class ObservableBeginDragTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IBeginDragHandler
    {
        Type#22334 onBeginDrag; // 0x04000421
        private virtual System.Void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000906
        public Type#15172 OnBeginDragAsObservable(); // 0x06000907
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000908
        public System.Void .ctor(); // 0x06000909
    }

    // Token: 0x02000170 | TypeDefIndex: 13994
    public class ObservableCancelTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.ICancelHandler
    {
        Type#22320 onCancel; // 0x04000422
        private virtual System.Void UnityEngine.EventSystems.ICancelHandler.OnCancel(UnityEngine.EventSystems.BaseEventData eventData); // 0x0600090A
        public Type#15142 OnCancelAsObservable(); // 0x0600090B
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600090C
        public System.Void .ctor(); // 0x0600090D
    }

    // Token: 0x02000171 | TypeDefIndex: 13995
    public class ObservableCanvasGroupChangedTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 onCanvasGroupChanged; // 0x04000423
        private System.Void OnCanvasGroupChanged(); // 0x0600090E
        public Type#15182 OnCanvasGroupChangedAsObservable(); // 0x0600090F
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000910
        public System.Void .ctor(); // 0x06000911
    }

    // Token: 0x02000172 | TypeDefIndex: 13996
    public class ObservableCollision2DTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22326 onCollisionEnter2D; // 0x04000424
        Type#22326 onCollisionExit2D; // 0x04000425
        Type#22326 onCollisionStay2D; // 0x04000426
        private System.Void OnCollisionEnter2D(UnityEngine.Collision2D coll); // 0x06000912
        public Type#15150 OnCollisionEnter2DAsObservable(); // 0x06000913
        private System.Void OnCollisionExit2D(UnityEngine.Collision2D coll); // 0x06000914
        public Type#15150 OnCollisionExit2DAsObservable(); // 0x06000915
        private System.Void OnCollisionStay2D(UnityEngine.Collision2D coll); // 0x06000916
        public Type#15150 OnCollisionStay2DAsObservable(); // 0x06000917
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000918
        public System.Void .ctor(); // 0x06000919
    }

    // Token: 0x02000173 | TypeDefIndex: 13997
    public class ObservableCollisionTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22325 onCollisionEnter; // 0x04000427
        Type#22325 onCollisionExit; // 0x04000428
        Type#22325 onCollisionStay; // 0x04000429
        private System.Void OnCollisionEnter(UnityEngine.Collision collision); // 0x0600091A
        public Type#15149 OnCollisionEnterAsObservable(); // 0x0600091B
        private System.Void OnCollisionExit(UnityEngine.Collision collisionInfo); // 0x0600091C
        public Type#15149 OnCollisionExitAsObservable(); // 0x0600091D
        private System.Void OnCollisionStay(UnityEngine.Collision collisionInfo); // 0x0600091E
        public Type#15149 OnCollisionStayAsObservable(); // 0x0600091F
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000920
        public System.Void .ctor(); // 0x06000921
    }

    // Token: 0x02000174 | TypeDefIndex: 13998
    public class ObservableDeselectTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IDeselectHandler
    {
        Type#22320 onDeselect; // 0x0400042A
        private virtual System.Void UnityEngine.EventSystems.IDeselectHandler.OnDeselect(UnityEngine.EventSystems.BaseEventData eventData); // 0x06000922
        public Type#15142 OnDeselectAsObservable(); // 0x06000923
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000924
        public System.Void .ctor(); // 0x06000925
    }

    // Token: 0x02000175 | TypeDefIndex: 13999
    public class ObservableDestroyTrigger : UnityEngine.MonoBehaviour
    {
        Type#28949 calledDestroy; // 0x0400042B
        Type#22336 onDestroy; // 0x0400042C
        Type#30329 disposablesOnDestroy; // 0x0400042D
        Type#28949 <IsMonitoredActivate>k__BackingField; // 0x0400042E
        Type#28949 <IsActivated>k__BackingField; // 0x0400042F
        System.Boolean IsMonitoredActivate { get; set; } // 0x17000101
        System.Boolean IsActivated { get; set; } // 0x17000102
        System.Boolean IsCalledOnDestroy { get; } // 0x17000103
        internal System.Boolean get_IsMonitoredActivate(); // 0x06000926
        internal System.Void set_IsMonitoredActivate(System.Boolean value); // 0x06000927
        public System.Boolean get_IsActivated(); // 0x06000928
        private System.Void set_IsActivated(System.Boolean value); // 0x06000929
        public System.Boolean get_IsCalledOnDestroy(); // 0x0600092A
        private System.Void Awake(); // 0x0600092B
        private System.Void OnDestroy(); // 0x0600092C
        public Type#15182 OnDestroyAsObservable(); // 0x0600092D
        public System.Void ForceRaiseOnDestroy(); // 0x0600092E
        public System.Void AddDisposableOnDestroy(System.IDisposable disposable); // 0x0600092F
        public System.Void .ctor(); // 0x06000930
    }

    // Token: 0x02000176 | TypeDefIndex: 14000
    public class ObservableDragTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IDragHandler
    {
        Type#22334 onDrag; // 0x04000430
        private virtual System.Void UnityEngine.EventSystems.IDragHandler.OnDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000931
        public Type#15172 OnDragAsObservable(); // 0x06000932
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000933
        public System.Void .ctor(); // 0x06000934
    }

    // Token: 0x02000177 | TypeDefIndex: 14001
    public class ObservableDropTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IDropHandler
    {
        Type#22334 onDrop; // 0x04000431
        private virtual System.Void UnityEngine.EventSystems.IDropHandler.OnDrop(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000935
        public Type#15172 OnDropAsObservable(); // 0x06000936
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000937
        public System.Void .ctor(); // 0x06000938
    }

    // Token: 0x02000178 | TypeDefIndex: 14002
    public class ObservableEnableTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 onEnable; // 0x04000432
        Type#22336 onDisable; // 0x04000433
        private System.Void OnEnable(); // 0x06000939
        public Type#15182 OnEnableAsObservable(); // 0x0600093A
        private System.Void OnDisable(); // 0x0600093B
        public Type#15182 OnDisableAsObservable(); // 0x0600093C
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600093D
        public System.Void .ctor(); // 0x0600093E
    }

    // Token: 0x02000179 | TypeDefIndex: 14003
    public class ObservableEndDragTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IEndDragHandler
    {
        Type#22334 onEndDrag; // 0x04000434
        private virtual System.Void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600093F
        public Type#15172 OnEndDragAsObservable(); // 0x06000940
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000941
        public System.Void .ctor(); // 0x06000942
    }

    // Token: 0x0200017A | TypeDefIndex: 14004
    public class ObservableEventTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler, UnityEngine.EventSystems.IPointerClickHandler, UnityEngine.EventSystems.IBeginDragHandler, UnityEngine.EventSystems.IInitializePotentialDragHandler, UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IEndDragHandler, UnityEngine.EventSystems.IDropHandler, UnityEngine.EventSystems.IScrollHandler, UnityEngine.EventSystems.IUpdateSelectedHandler, UnityEngine.EventSystems.ISelectHandler, UnityEngine.EventSystems.IDeselectHandler, UnityEngine.EventSystems.IMoveHandler, UnityEngine.EventSystems.ISubmitHandler, UnityEngine.EventSystems.ICancelHandler
    {
        Type#22320 onDeselect; // 0x04000435
        Type#22319 onMove; // 0x04000436
        Type#22334 onPointerDown; // 0x04000437
        Type#22334 onPointerEnter; // 0x04000438
        Type#22334 onPointerExit; // 0x04000439
        Type#22334 onPointerUp; // 0x0400043A
        Type#22320 onSelect; // 0x0400043B
        Type#22334 onPointerClick; // 0x0400043C
        Type#22320 onSubmit; // 0x0400043D
        Type#22334 onDrag; // 0x0400043E
        Type#22334 onBeginDrag; // 0x0400043F
        Type#22334 onEndDrag; // 0x04000440
        Type#22334 onDrop; // 0x04000441
        Type#22320 onUpdateSelected; // 0x04000442
        Type#22334 onInitializePotentialDrag; // 0x04000443
        Type#22320 onCancel; // 0x04000444
        Type#22334 onScroll; // 0x04000445
        private virtual System.Void UnityEngine.EventSystems.IDeselectHandler.OnDeselect(UnityEngine.EventSystems.BaseEventData eventData); // 0x06000943
        public Type#15142 OnDeselectAsObservable(); // 0x06000944
        private virtual System.Void UnityEngine.EventSystems.IMoveHandler.OnMove(UnityEngine.EventSystems.AxisEventData eventData); // 0x06000945
        public Type#15141 OnMoveAsObservable(); // 0x06000946
        private virtual System.Void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000947
        public Type#15172 OnPointerDownAsObservable(); // 0x06000948
        private virtual System.Void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000949
        public Type#15172 OnPointerEnterAsObservable(); // 0x0600094A
        private virtual System.Void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600094B
        public Type#15172 OnPointerExitAsObservable(); // 0x0600094C
        private virtual System.Void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600094D
        public Type#15172 OnPointerUpAsObservable(); // 0x0600094E
        private virtual System.Void UnityEngine.EventSystems.ISelectHandler.OnSelect(UnityEngine.EventSystems.BaseEventData eventData); // 0x0600094F
        public Type#15142 OnSelectAsObservable(); // 0x06000950
        private virtual System.Void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000951
        public Type#15172 OnPointerClickAsObservable(); // 0x06000952
        private virtual System.Void UnityEngine.EventSystems.ISubmitHandler.OnSubmit(UnityEngine.EventSystems.BaseEventData eventData); // 0x06000953
        public Type#15142 OnSubmitAsObservable(); // 0x06000954
        private virtual System.Void UnityEngine.EventSystems.IDragHandler.OnDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000955
        public Type#15172 OnDragAsObservable(); // 0x06000956
        private virtual System.Void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000957
        public Type#15172 OnBeginDragAsObservable(); // 0x06000958
        private virtual System.Void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000959
        public Type#15172 OnEndDragAsObservable(); // 0x0600095A
        private virtual System.Void UnityEngine.EventSystems.IDropHandler.OnDrop(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600095B
        public Type#15172 OnDropAsObservable(); // 0x0600095C
        private virtual System.Void UnityEngine.EventSystems.IUpdateSelectedHandler.OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData); // 0x0600095D
        public Type#15142 OnUpdateSelectedAsObservable(); // 0x0600095E
        private virtual System.Void UnityEngine.EventSystems.IInitializePotentialDragHandler.OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600095F
        public Type#15172 OnInitializePotentialDragAsObservable(); // 0x06000960
        private virtual System.Void UnityEngine.EventSystems.ICancelHandler.OnCancel(UnityEngine.EventSystems.BaseEventData eventData); // 0x06000961
        public Type#15142 OnCancelAsObservable(); // 0x06000962
        private virtual System.Void UnityEngine.EventSystems.IScrollHandler.OnScroll(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000963
        public Type#15172 OnScrollAsObservable(); // 0x06000964
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000965
        public System.Void .ctor(); // 0x06000966
    }

    // Token: 0x0200017B | TypeDefIndex: 14005
    public class ObservableFixedUpdateTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 fixedUpdate; // 0x04000446
        private System.Void FixedUpdate(); // 0x06000967
        public Type#15182 FixedUpdateAsObservable(); // 0x06000968
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000969
        public System.Void .ctor(); // 0x0600096A
    }

    // Token: 0x0200017C | TypeDefIndex: 14006
    public class ObservableInitializePotentialDragTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IInitializePotentialDragHandler
    {
        Type#22334 onInitializePotentialDrag; // 0x04000447
        private virtual System.Void UnityEngine.EventSystems.IInitializePotentialDragHandler.OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600096B
        public Type#15172 OnInitializePotentialDragAsObservable(); // 0x0600096C
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600096D
        public System.Void .ctor(); // 0x0600096E
    }

    // Token: 0x0200017D | TypeDefIndex: 14007
    public class ObservableJointTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22335 onJointBreak; // 0x04000448
        Type#22332 onJointBreak2D; // 0x04000449
        private System.Void OnJointBreak(System.Single breakForce); // 0x0600096F
        public Type#15176 OnJointBreakAsObservable(); // 0x06000970
        private System.Void OnJointBreak2D(UnityEngine.Joint2D brokenJoint); // 0x06000971
        public Type#15169 OnJointBreak2DAsObservable(); // 0x06000972
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000973
        public System.Void .ctor(); // 0x06000974
    }

    // Token: 0x0200017E | TypeDefIndex: 14008
    public class ObservableLateUpdateTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 lateUpdate; // 0x0400044A
        private System.Void LateUpdate(); // 0x06000975
        public Type#15182 LateUpdateAsObservable(); // 0x06000976
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000977
        public System.Void .ctor(); // 0x06000978
    }

    // Token: 0x0200017F | TypeDefIndex: 14009
    public class ObservableMoveTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IMoveHandler
    {
        Type#22319 onMove; // 0x0400044B
        private virtual System.Void UnityEngine.EventSystems.IMoveHandler.OnMove(UnityEngine.EventSystems.AxisEventData eventData); // 0x06000979
        public Type#15141 OnMoveAsObservable(); // 0x0600097A
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600097B
        public System.Void .ctor(); // 0x0600097C
    }

    // Token: 0x02000180 | TypeDefIndex: 14010
    public class ObservableParticleTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22328 onParticleCollision; // 0x0400044C
        Type#22336 onParticleTrigger; // 0x0400044D
        private System.Void OnParticleCollision(UnityEngine.GameObject other); // 0x0600097D
        public Type#15157 OnParticleCollisionAsObservable(); // 0x0600097E
        private System.Void OnParticleTrigger(); // 0x0600097F
        public Type#15182 OnParticleTriggerAsObservable(); // 0x06000980
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000981
        public System.Void .ctor(); // 0x06000982
    }

    // Token: 0x02000181 | TypeDefIndex: 14011
    public class ObservablePointerClickTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerClickHandler
    {
        Type#22334 onPointerClick; // 0x0400044E
        private virtual System.Void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000983
        public Type#15172 OnPointerClickAsObservable(); // 0x06000984
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000985
        public System.Void .ctor(); // 0x06000986
    }

    // Token: 0x02000182 | TypeDefIndex: 14012
    public class ObservablePointerDownTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerDownHandler
    {
        Type#22334 onPointerDown; // 0x0400044F
        private virtual System.Void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000987
        public Type#15172 OnPointerDownAsObservable(); // 0x06000988
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000989
        public System.Void .ctor(); // 0x0600098A
    }

    // Token: 0x02000183 | TypeDefIndex: 14013
    public class ObservablePointerEnterTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerEnterHandler
    {
        Type#22334 onPointerEnter; // 0x04000450
        private virtual System.Void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600098B
        public Type#15172 OnPointerEnterAsObservable(); // 0x0600098C
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600098D
        public System.Void .ctor(); // 0x0600098E
    }

    // Token: 0x02000184 | TypeDefIndex: 14014
    public class ObservablePointerExitTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerExitHandler
    {
        Type#22334 onPointerExit; // 0x04000451
        private virtual System.Void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600098F
        public Type#15172 OnPointerExitAsObservable(); // 0x06000990
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000991
        public System.Void .ctor(); // 0x06000992
    }

    // Token: 0x02000185 | TypeDefIndex: 14015
    public class ObservablePointerUpTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        Type#22334 onPointerUp; // 0x04000452
        private virtual System.Void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData); // 0x06000993
        public Type#15172 OnPointerUpAsObservable(); // 0x06000994
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000995
        public System.Void .ctor(); // 0x06000996
    }

    // Token: 0x02000186 | TypeDefIndex: 14016
    public class ObservableRectTransformTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 onRectTransformDimensionsChange; // 0x04000453
        Type#22336 onRectTransformRemoved; // 0x04000454
        private System.Void OnRectTransformDimensionsChange(); // 0x06000997
        public Type#15182 OnRectTransformDimensionsChangeAsObservable(); // 0x06000998
        private System.Void OnRectTransformRemoved(); // 0x06000999
        public Type#15182 OnRectTransformRemovedAsObservable(); // 0x0600099A
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600099B
        public System.Void .ctor(); // 0x0600099C
    }

    // Token: 0x02000187 | TypeDefIndex: 14017
    public class ObservableScrollTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IScrollHandler
    {
        Type#22334 onScroll; // 0x04000455
        private virtual System.Void UnityEngine.EventSystems.IScrollHandler.OnScroll(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600099D
        public Type#15172 OnScrollAsObservable(); // 0x0600099E
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x0600099F
        public System.Void .ctor(); // 0x060009A0
    }

    // Token: 0x02000188 | TypeDefIndex: 14018
    public class ObservableSelectTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.ISelectHandler
    {
        Type#22320 onSelect; // 0x04000456
        private virtual System.Void UnityEngine.EventSystems.ISelectHandler.OnSelect(UnityEngine.EventSystems.BaseEventData eventData); // 0x060009A1
        public Type#15142 OnSelectAsObservable(); // 0x060009A2
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x060009A3
        public System.Void .ctor(); // 0x060009A4
    }

    // Token: 0x02000189 | TypeDefIndex: 14021
    public class ObservableStateMachineTrigger : UnityEngine.StateMachineBehaviour
    {
        Type#22338 onStateExit; // 0x04000457
        Type#22338 onStateEnter; // 0x04000458
        Type#22338 onStateIK; // 0x04000459
        Type#22338 onStateUpdate; // 0x0400045A
        Type#22339 onStateMachineEnter; // 0x0400045B
        Type#22339 onStateMachineExit; // 0x0400045C
        public virtual System.Void OnStateExit(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, System.Int32 layerIndex); // 0x060009A5
        public Type#15191 OnStateExitAsObservable(); // 0x060009A6
        public virtual System.Void OnStateEnter(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, System.Int32 layerIndex); // 0x060009A7
        public Type#15191 OnStateEnterAsObservable(); // 0x060009A8
        public virtual System.Void OnStateIK(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, System.Int32 layerIndex); // 0x060009A9
        public Type#15191 OnStateIKAsObservable(); // 0x060009AA
        public virtual System.Void OnStateUpdate(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, System.Int32 layerIndex); // 0x060009AB
        public Type#15191 OnStateUpdateAsObservable(); // 0x060009AC
        public virtual System.Void OnStateMachineEnter(UnityEngine.Animator animator, System.Int32 stateMachinePathHash); // 0x060009AD
        public Type#15192 OnStateMachineEnterAsObservable(); // 0x060009AE
        public virtual System.Void OnStateMachineExit(UnityEngine.Animator animator, System.Int32 stateMachinePathHash); // 0x060009AF
        public Type#15192 OnStateMachineExitAsObservable(); // 0x060009B0
        public System.Void .ctor(); // 0x060009B1

        // Token: 0x0200018A | TypeDefIndex: 14019
        public class OnStateInfo
        {
            Type#27785 <Animator>k__BackingField; // 0x0400045D
            Type#27794 <StateInfo>k__BackingField; // 0x0400045E
            Type#38101 <LayerIndex>k__BackingField; // 0x0400045F
            UnityEngine.Animator Animator { get; set; } // 0x17000104
            UnityEngine.AnimatorStateInfo StateInfo { get; set; } // 0x17000105
            System.Int32 LayerIndex { get; set; } // 0x17000106
            public UnityEngine.Animator get_Animator(); // 0x060009B2
            private System.Void set_Animator(UnityEngine.Animator value); // 0x060009B3
            public UnityEngine.AnimatorStateInfo get_StateInfo(); // 0x060009B4
            private System.Void set_StateInfo(UnityEngine.AnimatorStateInfo value); // 0x060009B5
            public System.Int32 get_LayerIndex(); // 0x060009B6
            private System.Void set_LayerIndex(System.Int32 value); // 0x060009B7
            public System.Void .ctor(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, System.Int32 layerIndex); // 0x060009B8
        }

        // Token: 0x0200018B | TypeDefIndex: 14020
        public class OnStateMachineInfo
        {
            Type#27785 <Animator>k__BackingField; // 0x04000460
            Type#38101 <StateMachinePathHash>k__BackingField; // 0x04000461
            UnityEngine.Animator Animator { get; set; } // 0x17000107
            System.Int32 StateMachinePathHash { get; set; } // 0x17000108
            public UnityEngine.Animator get_Animator(); // 0x060009B9
            private System.Void set_Animator(UnityEngine.Animator value); // 0x060009BA
            public System.Int32 get_StateMachinePathHash(); // 0x060009BB
            private System.Void set_StateMachinePathHash(System.Int32 value); // 0x060009BC
            public System.Void .ctor(UnityEngine.Animator animator, System.Int32 stateMachinePathHash); // 0x060009BD
        }
    }

    // Token: 0x0200018C | TypeDefIndex: 14022
    public class ObservableSubmitTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.ISubmitHandler
    {
        Type#22320 onSubmit; // 0x04000462
        private virtual System.Void UnityEngine.EventSystems.ISubmitHandler.OnSubmit(UnityEngine.EventSystems.BaseEventData eventData); // 0x060009BE
        public Type#15142 OnSubmitAsObservable(); // 0x060009BF
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x060009C0
        public System.Void .ctor(); // 0x060009C1
    }

    // Token: 0x0200018D | TypeDefIndex: 14023
    public class ObservableTransformChangedTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 onBeforeTransformParentChanged; // 0x04000463
        Type#22336 onTransformParentChanged; // 0x04000464
        Type#22336 onTransformChildrenChanged; // 0x04000465
        private System.Void OnBeforeTransformParentChanged(); // 0x060009C2
        public Type#15182 OnBeforeTransformParentChangedAsObservable(); // 0x060009C3
        private System.Void OnTransformParentChanged(); // 0x060009C4
        public Type#15182 OnTransformParentChangedAsObservable(); // 0x060009C5
        private System.Void OnTransformChildrenChanged(); // 0x060009C6
        public Type#15182 OnTransformChildrenChangedAsObservable(); // 0x060009C7
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x060009C8
        public System.Void .ctor(); // 0x060009C9
    }

    // Token: 0x0200018E | TypeDefIndex: 14024
    public class ObservableTrigger2DTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22324 onTriggerEnter2D; // 0x04000466
        Type#22324 onTriggerExit2D; // 0x04000467
        Type#22324 onTriggerStay2D; // 0x04000468
        private System.Void OnTriggerEnter2D(UnityEngine.Collider2D other); // 0x060009CA
        public Type#15148 OnTriggerEnter2DAsObservable(); // 0x060009CB
        private System.Void OnTriggerExit2D(UnityEngine.Collider2D other); // 0x060009CC
        public Type#15148 OnTriggerExit2DAsObservable(); // 0x060009CD
        private System.Void OnTriggerStay2D(UnityEngine.Collider2D other); // 0x060009CE
        public Type#15148 OnTriggerStay2DAsObservable(); // 0x060009CF
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x060009D0
        public System.Void .ctor(); // 0x060009D1
    }

    // Token: 0x0200018F | TypeDefIndex: 14025
    public abstract class ObservableTriggerBase : UnityEngine.MonoBehaviour
    {
        Type#28949 calledAwake; // 0x04000469
        Type#22336 awake; // 0x0400046A
        Type#28949 calledStart; // 0x0400046B
        Type#22336 start; // 0x0400046C
        Type#28949 calledDestroy; // 0x0400046D
        Type#22336 onDestroy; // 0x0400046E
        private System.Void Awake(); // 0x060009D2
        public Type#15182 AwakeAsObservable(); // 0x060009D3
        private System.Void Start(); // 0x060009D4
        public Type#15182 StartAsObservable(); // 0x060009D5
        private System.Void OnDestroy(); // 0x060009D6
        public Type#15182 OnDestroyAsObservable(); // 0x060009D7
        protected abstract System.Void RaiseOnCompletedOnDestroy(); // 0x060009D8
        protected System.Void .ctor(); // 0x060009D9
    }

    // Token: 0x02000190 | TypeDefIndex: 14026
    public static class ObservableTriggerExtensions
    {
        public static Type#15166 OnAnimatorIKAsObservable(UnityEngine.Component component); // 0x060009DA
        public static Type#15182 OnAnimatorMoveAsObservable(UnityEngine.Component component); // 0x060009DB
        public static Type#15150 OnCollisionEnter2DAsObservable(UnityEngine.Component component); // 0x060009DC
        public static Type#15150 OnCollisionExit2DAsObservable(UnityEngine.Component component); // 0x060009DD
        public static Type#15150 OnCollisionStay2DAsObservable(UnityEngine.Component component); // 0x060009DE
        public static Type#15149 OnCollisionEnterAsObservable(UnityEngine.Component component); // 0x060009DF
        public static Type#15149 OnCollisionExitAsObservable(UnityEngine.Component component); // 0x060009E0
        public static Type#15149 OnCollisionStayAsObservable(UnityEngine.Component component); // 0x060009E1
        public static Type#15182 OnDestroyAsObservable(UnityEngine.Component component); // 0x060009E2
        public static Type#15182 OnEnableAsObservable(UnityEngine.Component component); // 0x060009E3
        public static Type#15182 OnDisableAsObservable(UnityEngine.Component component); // 0x060009E4
        public static Type#15182 FixedUpdateAsObservable(UnityEngine.Component component); // 0x060009E5
        public static Type#15182 LateUpdateAsObservable(UnityEngine.Component component); // 0x060009E6
        public static Type#15148 OnTriggerEnter2DAsObservable(UnityEngine.Component component); // 0x060009E7
        public static Type#15148 OnTriggerExit2DAsObservable(UnityEngine.Component component); // 0x060009E8
        public static Type#15148 OnTriggerStay2DAsObservable(UnityEngine.Component component); // 0x060009E9
        public static Type#15147 OnTriggerEnterAsObservable(UnityEngine.Component component); // 0x060009EA
        public static Type#15147 OnTriggerExitAsObservable(UnityEngine.Component component); // 0x060009EB
        public static Type#15147 OnTriggerStayAsObservable(UnityEngine.Component component); // 0x060009EC
        public static Type#15182 UpdateAsObservable(UnityEngine.Component component); // 0x060009ED
        public static Type#15182 OnBecameInvisibleAsObservable(UnityEngine.Component component); // 0x060009EE
        public static Type#15182 OnBecameVisibleAsObservable(UnityEngine.Component component); // 0x060009EF
        public static Type#15182 OnBeforeTransformParentChangedAsObservable(UnityEngine.Component component); // 0x060009F0
        public static Type#15182 OnTransformParentChangedAsObservable(UnityEngine.Component component); // 0x060009F1
        public static Type#15182 OnTransformChildrenChangedAsObservable(UnityEngine.Component component); // 0x060009F2
        public static Type#15182 OnCanvasGroupChangedAsObservable(UnityEngine.Component component); // 0x060009F3
        public static Type#15182 OnRectTransformDimensionsChangeAsObservable(UnityEngine.Component component); // 0x060009F4
        public static Type#15182 OnRectTransformRemovedAsObservable(UnityEngine.Component component); // 0x060009F5
        public static Type#15142 OnDeselectAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009F6
        public static Type#15141 OnMoveAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009F7
        public static Type#15172 OnPointerDownAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009F8
        public static Type#15172 OnPointerEnterAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009F9
        public static Type#15172 OnPointerExitAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009FA
        public static Type#15172 OnPointerUpAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009FB
        public static Type#15142 OnSelectAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009FC
        public static Type#15172 OnPointerClickAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009FD
        public static Type#15142 OnSubmitAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009FE
        public static Type#15172 OnDragAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x060009FF
        public static Type#15172 OnBeginDragAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A00
        public static Type#15172 OnEndDragAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A01
        public static Type#15172 OnDropAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A02
        public static Type#15142 OnUpdateSelectedAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A03
        public static Type#15172 OnInitializePotentialDragAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A04
        public static Type#15142 OnCancelAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A05
        public static Type#15172 OnScrollAsObservable(UnityEngine.EventSystems.UIBehaviour component); // 0x06000A06
        public static Type#15157 OnParticleCollisionAsObservable(UnityEngine.Component component); // 0x06000A07
        public static Type#15182 OnParticleTriggerAsObservable(UnityEngine.Component component); // 0x06000A08
        public static Type#15166 OnAnimatorIKAsObservable(UnityEngine.GameObject gameObject); // 0x06000A09
        public static Type#15182 OnAnimatorMoveAsObservable(UnityEngine.GameObject gameObject); // 0x06000A0A
        public static Type#15150 OnCollisionEnter2DAsObservable(UnityEngine.GameObject gameObject); // 0x06000A0B
        public static Type#15150 OnCollisionExit2DAsObservable(UnityEngine.GameObject gameObject); // 0x06000A0C
        public static Type#15150 OnCollisionStay2DAsObservable(UnityEngine.GameObject gameObject); // 0x06000A0D
        public static Type#15149 OnCollisionEnterAsObservable(UnityEngine.GameObject gameObject); // 0x06000A0E
        public static Type#15149 OnCollisionExitAsObservable(UnityEngine.GameObject gameObject); // 0x06000A0F
        public static Type#15149 OnCollisionStayAsObservable(UnityEngine.GameObject gameObject); // 0x06000A10
        public static Type#15182 OnDestroyAsObservable(UnityEngine.GameObject gameObject); // 0x06000A11
        public static Type#15182 OnEnableAsObservable(UnityEngine.GameObject gameObject); // 0x06000A12
        public static Type#15182 OnDisableAsObservable(UnityEngine.GameObject gameObject); // 0x06000A13
        public static Type#15182 FixedUpdateAsObservable(UnityEngine.GameObject gameObject); // 0x06000A14
        public static Type#15182 LateUpdateAsObservable(UnityEngine.GameObject gameObject); // 0x06000A15
        public static Type#15148 OnTriggerEnter2DAsObservable(UnityEngine.GameObject gameObject); // 0x06000A16
        public static Type#15148 OnTriggerExit2DAsObservable(UnityEngine.GameObject gameObject); // 0x06000A17
        public static Type#15148 OnTriggerStay2DAsObservable(UnityEngine.GameObject gameObject); // 0x06000A18
        public static Type#15147 OnTriggerEnterAsObservable(UnityEngine.GameObject gameObject); // 0x06000A19
        public static Type#15147 OnTriggerExitAsObservable(UnityEngine.GameObject gameObject); // 0x06000A1A
        public static Type#15147 OnTriggerStayAsObservable(UnityEngine.GameObject gameObject); // 0x06000A1B
        public static Type#15182 UpdateAsObservable(UnityEngine.GameObject gameObject); // 0x06000A1C
        public static Type#15182 OnBecameInvisibleAsObservable(UnityEngine.GameObject gameObject); // 0x06000A1D
        public static Type#15182 OnBecameVisibleAsObservable(UnityEngine.GameObject gameObject); // 0x06000A1E
        public static Type#15182 OnBeforeTransformParentChangedAsObservable(UnityEngine.GameObject gameObject); // 0x06000A1F
        public static Type#15182 OnTransformParentChangedAsObservable(UnityEngine.GameObject gameObject); // 0x06000A20
        public static Type#15182 OnTransformChildrenChangedAsObservable(UnityEngine.GameObject gameObject); // 0x06000A21
        public static Type#15182 OnCanvasGroupChangedAsObservable(UnityEngine.GameObject gameObject); // 0x06000A22
        public static Type#15182 OnRectTransformDimensionsChangeAsObservable(UnityEngine.GameObject gameObject); // 0x06000A23
        public static Type#15182 OnRectTransformRemovedAsObservable(UnityEngine.GameObject gameObject); // 0x06000A24
        public static Type#15157 OnParticleCollisionAsObservable(UnityEngine.GameObject gameObject); // 0x06000A25
        public static Type#15182 OnParticleTriggerAsObservable(UnityEngine.GameObject gameObject); // 0x06000A26
        private static Type#1360 GetOrAddComponent(UnityEngine.GameObject gameObject); // 0x06000A27
    }

    // Token: 0x02000191 | TypeDefIndex: 14027
    public class ObservableTriggerTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22323 onTriggerEnter; // 0x0400046F
        Type#22323 onTriggerExit; // 0x04000470
        Type#22323 onTriggerStay; // 0x04000471
        private System.Void OnTriggerEnter(UnityEngine.Collider other); // 0x06000A28
        public Type#15147 OnTriggerEnterAsObservable(); // 0x06000A29
        private System.Void OnTriggerExit(UnityEngine.Collider other); // 0x06000A2A
        public Type#15147 OnTriggerExitAsObservable(); // 0x06000A2B
        private System.Void OnTriggerStay(UnityEngine.Collider other); // 0x06000A2C
        public Type#15147 OnTriggerStayAsObservable(); // 0x06000A2D
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000A2E
        public System.Void .ctor(); // 0x06000A2F
    }

    // Token: 0x02000192 | TypeDefIndex: 14028
    public class ObservableUpdateSelectedTrigger : UniRx.Triggers.ObservableTriggerBase, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IUpdateSelectedHandler
    {
        Type#22320 onUpdateSelected; // 0x04000472
        private virtual System.Void UnityEngine.EventSystems.IUpdateSelectedHandler.OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData); // 0x06000A30
        public Type#15142 OnUpdateSelectedAsObservable(); // 0x06000A31
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000A32
        public System.Void .ctor(); // 0x06000A33
    }

    // Token: 0x02000193 | TypeDefIndex: 14029
    public class ObservableUpdateTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 update; // 0x04000473
        private System.Void Update(); // 0x06000A34
        public Type#15182 UpdateAsObservable(); // 0x06000A35
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000A36
        public System.Void .ctor(); // 0x06000A37
    }

    // Token: 0x02000194 | TypeDefIndex: 14030
    public class ObservableVisibleTrigger : UniRx.Triggers.ObservableTriggerBase
    {
        Type#22336 onBecameInvisible; // 0x04000474
        Type#22336 onBecameVisible; // 0x04000475
        private System.Void OnBecameInvisible(); // 0x06000A38
        public Type#15182 OnBecameInvisibleAsObservable(); // 0x06000A39
        private System.Void OnBecameVisible(); // 0x06000A3A
        public Type#15182 OnBecameVisibleAsObservable(); // 0x06000A3B
        protected virtual System.Void RaiseOnCompletedOnDestroy(); // 0x06000A3C
        public System.Void .ctor(); // 0x06000A3D
    }

}