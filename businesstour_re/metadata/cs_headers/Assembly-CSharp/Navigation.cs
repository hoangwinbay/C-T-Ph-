// Assembly: Assembly-CSharp.dll

namespace Navigation
{
    // Token: 0x02000133 | TypeDefIndex: 306
    public enum ActionType
    {
        Type#38121 value__; // 0x0400039F
        Type#27451 Move; // 0x040003A0
        Type#27451 ButtonClick; // 0x040003A1
        Type#27451 SwitchTab; // 0x040003A2
        Type#27451 ChangeSliderValue; // 0x040003A3
        Type#27451 ToggleClick; // 0x040003A4
        Type#27451 SwitchToRootNavmapInDirection; // 0x040003A5
        Type#27451 Scroll; // 0x040003A6
        Type#27451 SwitchToNavigationGroup; // 0x040003A7
        Type#27451 GetHome; // 0x040003A8
        Type#27451 FocusScrollviewToCurrentActiveElement; // 0x040003A9
        Type#27451 SwitchToNavigationMap; // 0x040003AA
        Type#27451 FindAndPerformFirstValidLink; // 0x040003AB
        Type#27451 FocusScrollViewToCurrentActiveOnOneDimensionLayoutGroup; // 0x040003AC
        Type#27451 SwitchChild; // 0x040003AD
        Type#27451 SwitchChildBlindly; // 0x040003AE
        Type#27451 GadgetButton; // 0x040003AF
        Type#27451 SwitchCardButton; // 0x040003B0
        Type#27451 Debug; // 0x040003B1
    }

    // Token: 0x02000134 | TypeDefIndex: 307
    public enum State
    {
        Type#38121 value__; // 0x040003B2
        Type#45499 Active; // 0x040003B3
        Type#45499 NotActive; // 0x040003B4
    }

    // Token: 0x02000135 | TypeDefIndex: 308
    public enum ActivateMode
    {
        Type#38121 value__; // 0x040003B5
        Type#27471 Single; // 0x040003B6
        Type#27471 Parallel; // 0x040003B7
    }

    // Token: 0x02000136 | TypeDefIndex: 309
    public interface IActivatableNavigation
    {
        UnityEngine.MonoBehaviour Mono { get; } // 0x170000C9
        System.Boolean IsActive { get; } // 0x170000CA
        event Type#6222 ActivityChanged; // 0x1400001E
        UnityEngine.MonoBehaviour get_Mono(); // 0x06000689
        System.Boolean get_IsActive(); // 0x0600068A
        System.Void add_ActivityChanged(Type#6222 value); // 0x0600068B
        System.Void remove_ActivityChanged(Type#6222 value); // 0x0600068C
        System.Void SetActive(); // 0x0600068D
        System.Void SetNotActive(); // 0x0600068E
        Navigation.NavigationMap GetNavMap(); // 0x0600068F
    }

    // Token: 0x02000137 | TypeDefIndex: 310
    public interface IActivatableSortingNavigation : Navigation.IActivatableNavigation
    {
        System.Int32 NavigationOrder { get; } // 0x170000CB
        System.Boolean IsParallelActivateMode { get; } // 0x170000CC
        event Type#6501 Destroyed; // 0x1400001F
        System.Void add_Destroyed(Type#6501 value); // 0x06000690
        System.Void remove_Destroyed(Type#6501 value); // 0x06000691
        System.Int32 get_NavigationOrder(); // 0x06000692
        System.Boolean get_IsParallelActivateMode(); // 0x06000693
        System.Boolean CanActivateWithOrder(System.Int32 targetOrder); // 0x06000694
        System.Boolean IsValid(); // 0x06000695
    }

    // Token: 0x02000138 | TypeDefIndex: 313
    public class InstantiatableLayoutElementsConnector : UnityEngine.MonoBehaviour
    {
        Type#26503 _inputKeys; // 0x040003B8
        Type#40722 _rootMap; // 0x040003B9
        Type#40703 _menuParent; // 0x040003BA
        Type#38851 _layout; // 0x040003BB
        Type#28949 _inverseDirections; // 0x040003BC
        Type#26998 _switchToRootNavmapOnMargins; // 0x040003BD
        Type#38101 _prevInstancesNumber; // 0x040003BE
        Type#18098 _instances; // 0x040003BF
        Type#31918 _nextDirection; // 0x040003C0
        Type#31918 _prevDirection; // 0x040003C1
        private System.Void Start(); // 0x06000696
        private System.Void SetDirections(); // 0x06000697
        private System.Collections.IEnumerator WaitForElementsInstantiation(); // 0x06000698
        private System.Void SetLinksOnMargins(); // 0x06000699
        private Navigation.NavigationLink CreateMarginalLink(MarginalLink marginalLink); // 0x0600069A
        private System.Boolean GetElements(); // 0x0600069B
        private System.Void SetMoveLinks(); // 0x0600069C
        public System.Void .ctor(); // 0x0600069D

        // Token: 0x02000139 | TypeDefIndex: 311
        private struct MarginalLink
        {
            Type#45723 <MapName>k__BackingField; // 0x040003C2
            Type#45723 <ElementName>k__BackingField; // 0x040003C3
            Type#37907 <InputEventType>k__BackingField; // 0x040003C4
            Type#31918 <Margin>k__BackingField; // 0x040003C5
            Type#28949 <ForbidNonInteractable>k__BackingField; // 0x040003C6
            System.String MapName { get; set; } // 0x170000CD
            System.String ElementName { get; set; } // 0x170000CE
            Navigation.InputEventType InputEventType { get; set; } // 0x170000CF
            Navigation.Direction Margin { get; set; } // 0x170000D0
            System.Boolean ForbidNonInteractable { get; set; } // 0x170000D1
            public System.String get_MapName(); // 0x0600069E
            private System.Void set_MapName(System.String value); // 0x0600069F
            public System.String get_ElementName(); // 0x060006A0
            private System.Void set_ElementName(System.String value); // 0x060006A1
            public Navigation.InputEventType get_InputEventType(); // 0x060006A2
            private System.Void set_InputEventType(Navigation.InputEventType value); // 0x060006A3
            public Navigation.Direction get_Margin(); // 0x060006A4
            private System.Void set_Margin(Navigation.Direction value); // 0x060006A5
            public System.Boolean get_ForbidNonInteractable(); // 0x060006A6
            private System.Void set_ForbidNonInteractable(System.Boolean value); // 0x060006A7
        }

        // Token: 0x0200013A | TypeDefIndex: 312
        private sealed class <WaitForElementsInstantiation>d__12 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040003C7
            Type#41085 <>2__current; // 0x040003C8
            Type#38059 <>4__this; // 0x040003C9
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000D2
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000D3
            public System.Void .ctor(System.Int32 <>1__state); // 0x060006A8
            private virtual System.Void System.IDisposable.Dispose(); // 0x060006A9
            private virtual System.Boolean MoveNext(); // 0x060006AA
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060006AB
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060006AC
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060006AD
        }
    }

    // Token: 0x0200013B | TypeDefIndex: 314
    public class ButtonClickAction : Navigation.NavigationAction
    {
        Type#33905 _buttonObject; // 0x040003CA
        Type#29177 _button; // 0x040003CB
        Type#28949 _forNsJoyconsOnly; // 0x040003CC
        public System.Void .ctor(UnityEngine.UI.Button button); // 0x060006AE
        public virtual System.Void Do(); // 0x060006AF
    }

    // Token: 0x0200013C | TypeDefIndex: 315
    public class ChangeSliderValueAction : Navigation.NavigationAction
    {
        Type#44945 _slider; // 0x040003CD
        Type#44806 _delta; // 0x040003CE
        Type#44806 _acceleration; // 0x040003CF
        Type#44806 _maxDelta; // 0x040003D0
        Type#44806 _lastCallTime; // 0x040003D1
        Type#44806 _curentDelta; // 0x040003D2
        public virtual System.Void Do(); // 0x060006B0
        public System.Void .ctor(); // 0x060006B1
    }

    // Token: 0x0200013D | TypeDefIndex: 316
    public class CompositeButtonClickAction : Navigation.ButtonClickAction
    {
        Type#37907 _additionalEvent; // 0x040003D3
        Type#28949 _additionalEventLock; // 0x040003D4
        Type#35652 _addtitionalEventTimer; // 0x040003D5
        public System.Void .ctor(UnityEngine.UI.Button button, Navigation.InputEventType additionalEvent); // 0x060006B2
        public virtual System.Void Initialize(Navigation.NavigationLink link, Navigation.IActivatableNavigation activityIndicator); // 0x060006B3
        public virtual System.Void Do(); // 0x060006B4
        private System.Void OnAddtitionalEvent(); // 0x060006B5
        private System.Void <OnAddtitionalEvent>b__6_0(System.Int64 _); // 0x060006B6
    }

    // Token: 0x0200013E | TypeDefIndex: 317
    public class DebugAction : Navigation.NavigationAction
    {
        Type#45723 _message; // 0x040003D6
        public virtual System.Void Do(); // 0x060006B7
        public System.Void .ctor(); // 0x060006B8
    }

    // Token: 0x0200013F | TypeDefIndex: 320
    public class DropdownSelectionAction : Navigation.NavigationAction
    {
        Type#45744 GAMEOBJECT_NAME_DROPDOWNLIST; // 0x040003D7
        Type#45744 GAMEOBJECT_NAME_VIEWPORT; // 0x040003D8
        Type#45744 GAMEOBJECT_NAME_CONTENT; // 0x040003D9
        Type#40703 _element; // 0x040003DA
        Type#32107 _dropdown; // 0x040003DB
        Type#52647 _actionType; // 0x040003DC
        public virtual System.Void Do(); // 0x060006B9
        private System.Void OnOpen(); // 0x060006BA
        private System.Void OnClose(); // 0x060006BB
        private System.Void OnFocusLost(System.Boolean isFocused); // 0x060006BC
        private System.Void ShowContent(); // 0x060006BD
        private System.Void HideContent(); // 0x060006BE
        private Navigation.NavigationElement GetContentNavigationElement(); // 0x060006BF
        public System.Void .ctor(); // 0x060006C0

        // Token: 0x02000140 | TypeDefIndex: 318
        public enum DropdownActionType
        {
            Type#38121 value__; // 0x040003DD
            Type#52648 Open; // 0x040003DE
            Type#52648 Close; // 0x040003DF
        }

        // Token: 0x02000141 | TypeDefIndex: 319
        private sealed class <>c__DisplayClass8_0
        {
            Type#40705 contentElement; // 0x040003E0
            public System.Void .ctor(); // 0x060006C1
            internal System.Void <OnOpen>b__0(System.Int64 _); // 0x060006C2
            internal System.Void <OnOpen>b__1(System.Int64 _); // 0x060006C3
        }
    }

    // Token: 0x02000142 | TypeDefIndex: 321
    public class EscapeClickAction : Navigation.NavigationAction
    {
        public virtual System.Void Do(); // 0x060006C4
        public System.Void .ctor(); // 0x060006C5
    }

    // Token: 0x02000143 | TypeDefIndex: 322
    public class FindAndPerformFirstValidLinkAction : Navigation.NavigationAction
    {
        Type#40703 _element; // 0x040003E1
        Type#55131 _actionType; // 0x040003E2
        public virtual System.Void Do(); // 0x060006C6
        public System.Void .ctor(); // 0x060006C7
    }

    // Token: 0x02000144 | TypeDefIndex: 323
    public class FindByNameAction : Navigation.NavigationAction
    {
        Type#45723 _mapName; // 0x040003E3
        Type#45723 _elementName; // 0x040003E4
        Type#28949 _forbidSwitchNonInteractable; // 0x040003E5
        Type#28949 _tryToClickButton; // 0x040003E6
        Type#40722 _map; // 0x040003E7
        public System.Void .ctor(System.String mapName, System.String elementName, System.Boolean forbidSwitchNonInteractable); // 0x060006C8
        public virtual System.Void Do(); // 0x060006C9
    }

    // Token: 0x02000145 | TypeDefIndex: 327
    public abstract class FocusScrollViewToCurrentActiveAbstractAction : Navigation.NavigationAction
    {
        Type#44822 EarlyQuitValue; // 0x040003E8
        Type#44822 LowThreshold; // 0x040003E9
        Type#40722 _map; // 0x040003EA
        Type#40703 _menuElement; // 0x040003EB
        Type#40703 _altElement; // 0x040003EC
        Type#44225 _scroll; // 0x040003ED
        Type#44806 _spacingWindowsContent; // 0x040003EE
        Type#28949 _doesNeedSmooth; // 0x040003EF
        Type#44806 _smoothSpeed; // 0x040003F0
        Type#28949 _doMaintainProportions; // 0x040003F1
        Type#28949 _doMoveOnlyOnEdge; // 0x040003F2
        Type#44806 _rowSizeToIgnore; // 0x040003F3
        Type#38101 _elementsOutOfLayout; // 0x040003F4
        Type#43253 _scrollTransform; // 0x040003F5
        Type#44806 _sizeAllScrollWindowContent; // 0x040003F6
        Type#44806 _scrollRectSize; // 0x040003F7
        Type#28949 _isInverse; // 0x040003F8
        Type#28408 _direction; // 0x040003F9
        UnityEngine.Transform ElementsRootTransform { get; } // 0x170000D4
        System.Int32 ColumnCount { get; } // 0x170000D5
        Type#26652 ElementsSizes { get; } // 0x170000D6
        UnityEngine.Transform MenuElementTransform { get; } // 0x170000D7
        System.Single NormalizedPosition { get; set; } // 0x170000D8
        UnityEngine.UI.ScrollRect Scroll { get; } // 0x170000D9
        protected abstract UnityEngine.Transform get_ElementsRootTransform(); // 0x060006CA
        protected abstract System.Int32 get_ColumnCount(); // 0x060006CB
        protected abstract Type#26652 get_ElementsSizes(); // 0x060006CC
        protected UnityEngine.Transform get_MenuElementTransform(); // 0x060006CD
        protected System.Single get_NormalizedPosition(); // 0x060006CE
        protected System.Void set_NormalizedPosition(System.Single value); // 0x060006CF
        protected UnityEngine.UI.ScrollRect get_Scroll(); // 0x060006D0
        protected System.Void .ctor(); // 0x060006D1
        protected System.Void .ctor(Navigation.NavigationMap map, Navigation.NavigationElement altElement, UnityEngine.UI.ScrollRect scroll, Type#44821 rowSizeToIgnore, Type#38122 elementsOutOfLayout, Type#28971 doMoveOnlyOnEdge, Type#44821 spacingWindowsContent, Type#28971 doMaintainProportions, Type#40706 menuElement); // 0x060006D2
        protected abstract System.Single CalculateNormalizedPositionWithProportions(System.Int32 index, Type#18209 menuRects); // 0x060006D3
        public virtual System.Void Initialize(Navigation.NavigationLink link, Navigation.IActivatableNavigation activityIndicator); // 0x060006D4
        public virtual System.Void Do(); // 0x060006D5
        private System.Collections.IEnumerator LateDo(); // 0x060006D6
        private System.Boolean TryGetMenuRects(Type#24287 elementsRects); // 0x060006D7
        protected System.Int32 GetElementsRootTransformActiveChildCount(); // 0x060006D8
        protected virtual System.Int32 GetSiblingIndexWithoutInactive(UnityEngine.Transform obj); // 0x060006D9
        private System.Single <LateDo>g__GetNewPositionOnEdges|36_0(Type#25016 ); // 0x060006DA

        // Token: 0x02000146 | TypeDefIndex: 324
        private sealed class <>c
        {
            Type#53163 <>9; // 0x040003FA
            Type#10611 <>9__37_0; // 0x040003FB
            Type#10613 <>9__37_1; // 0x040003FC
            private static System.Void .cctor(); // 0x060006DB
            public System.Void .ctor(); // 0x060006DC
            internal System.Boolean <TryGetMenuRects>b__37_0(Navigation.NavigationElement x); // 0x060006DD
            internal UnityEngine.RectTransform <TryGetMenuRects>b__37_1(Navigation.NavigationElement x); // 0x060006DE
        }

        // Token: 0x02000147 | TypeDefIndex: 325
        private struct <>c__DisplayClass36_0
        {
            Type#38105 elementRow; // 0x040003FD
            Type#33343 <>4__this; // 0x040003FE
            Type#44809 normalizedPos; // 0x040003FF
        }

        // Token: 0x02000148 | TypeDefIndex: 326
        private sealed class <LateDo>d__36 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000400
            Type#41085 <>2__current; // 0x04000401
            Type#33343 <>4__this; // 0x04000402
            Type#53165 <>8__1; // 0x04000403
            Type#44806 <newPosition>5__2; // 0x04000404
            Type#44806 <t>5__3; // 0x04000405
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000DA
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000DB
            public System.Void .ctor(System.Int32 <>1__state); // 0x060006DF
            private virtual System.Void System.IDisposable.Dispose(); // 0x060006E0
            private virtual System.Boolean MoveNext(); // 0x060006E1
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060006E2
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060006E3
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060006E4
        }
    }

    // Token: 0x02000149 | TypeDefIndex: 328
    public class FocusScrollViewToCurrentActiveElementOnGridAction : Navigation.FocusScrollViewToCurrentActiveAbstractAction
    {
        Type#34522 _grid; // 0x04000406
        Type#38101 _gridColumnsCount; // 0x04000407
        Type#38101 _gridRowsCount; // 0x04000408
        UnityEngine.Transform ElementsRootTransform { get; } // 0x170000DC
        System.Int32 ColumnCount { get; } // 0x170000DD
        Type#26652 ElementsSizes { get; } // 0x170000DE
        protected virtual UnityEngine.Transform get_ElementsRootTransform(); // 0x060006E5
        protected virtual System.Int32 get_ColumnCount(); // 0x060006E6
        protected virtual Type#26652 get_ElementsSizes(); // 0x060006E7
        protected virtual System.Single CalculateNormalizedPositionWithProportions(System.Int32 index, Type#18209 menuRects); // 0x060006E8
        public virtual System.Void Do(); // 0x060006E9
        public System.Void .ctor(); // 0x060006EA
    }

    // Token: 0x0200014A | TypeDefIndex: 330
    public class FocusScrollViewToCurrentActiveOnOneDimensionLayoutGroupAction : Navigation.FocusScrollViewToCurrentActiveAbstractAction
    {
        Type#38851 _layoutGroup; // 0x04000409
        Type#28949 _enableDeepSiblingsRecalculation; // 0x0400040A
        Type#43253 _scrollRect; // 0x0400040B
        Type#26653 _elementSizes; // 0x0400040C
        Type#44806 _totalSize; // 0x0400040D
        UnityEngine.Transform ElementsRootTransform { get; } // 0x170000DF
        System.Int32 ColumnCount { get; } // 0x170000E0
        Type#26652 ElementsSizes { get; } // 0x170000E1
        UnityEngine.RectTransform ScrollRect { get; } // 0x170000E2
        protected virtual UnityEngine.Transform get_ElementsRootTransform(); // 0x060006EB
        protected virtual System.Int32 get_ColumnCount(); // 0x060006EC
        protected virtual Type#26652 get_ElementsSizes(); // 0x060006ED
        private UnityEngine.RectTransform get_ScrollRect(); // 0x060006EE
        public System.Void .ctor(Navigation.NavigationMap map, Navigation.NavigationElement altElement, UnityEngine.UI.ScrollRect scroll, UnityEngine.UI.LayoutGroup layoutGroup, Type#44821 rowSizeToIgnore, Type#38122 elementsOutOfLayout, Type#28971 doMoveOnlyOnEdge, Type#44821 spacingWindowsContent, Type#28971 doMaintainProportions, Type#40706 menuElement); // 0x060006EF
        protected virtual System.Single CalculateNormalizedPositionWithProportions(System.Int32 index, Type#18209 menuRects); // 0x060006F0
        private System.Void InitElementSizes(); // 0x060006F1
        protected virtual System.Int32 GetSiblingIndexWithoutInactive(UnityEngine.Transform obj); // 0x060006F2
        private System.Void <InitElementSizes>g__SetLayoutElementsSizes|15_0(Type#10663 getSize, System.Single spacing); // 0x060006F3
        private System.Void <InitElementSizes>g__AddPadding|15_1(System.Int32 first, System.Int32 last); // 0x060006F4

        // Token: 0x0200014B | TypeDefIndex: 329
        private sealed class <>c
        {
            Type#53168 <>9; // 0x0400040E
            Type#10664 <>9__15_2; // 0x0400040F
            Type#10664 <>9__15_3; // 0x04000410
            private static System.Void .cctor(); // 0x060006F5
            public System.Void .ctor(); // 0x060006F6
            internal System.Single <InitElementSizes>b__15_2(UnityEngine.RectTransform x); // 0x060006F7
            internal System.Single <InitElementSizes>b__15_3(UnityEngine.RectTransform x); // 0x060006F8
        }
    }

    // Token: 0x0200014C | TypeDefIndex: 332
    public class GadgetButtonAction : Navigation.NavigationAction
    {
        Type#48110 _throwDiceUI; // 0x04000411
        Type#53328 _buttonName; // 0x04000412
        Type#33854 _source; // 0x04000413
        Type#8664 _buttonNames; // 0x04000414
        public virtual System.Void Initialize(Navigation.NavigationLink link, Navigation.IActivatableNavigation activityIndicator); // 0x060006F9
        public virtual System.Void Do(); // 0x060006FA
        public System.Void .ctor(); // 0x060006FB

        // Token: 0x0200014D | TypeDefIndex: 331
        private enum GadgetButtonNames
        {
            Type#38121 value__; // 0x04000415
            Type#53329 Odd; // 0x04000416
            Type#53329 Even; // 0x04000417
            Type#53329 Double; // 0x04000418
            Type#53329 Reroll; // 0x04000419
        }
    }

    // Token: 0x0200014E | TypeDefIndex: 333
    public class MoveAction : Navigation.NavigationAction
    {
        Type#40703 _nextElement; // 0x0400041A
        Type#28949 _allowNonInteractable; // 0x0400041B
        Type#55142 _order; // 0x0400041C
        Type#40718 _link; // 0x0400041D
        Type#38124 _moveLimit; // 0x0400041E
        public System.Void .ctor(Navigation.NavigationElement nextElement, Type#28971 allowNonInteractable); // 0x060006FC
        public virtual System.Void Initialize(Navigation.NavigationLink link, Navigation.IActivatableNavigation activityIndicator); // 0x060006FD
        public virtual System.Void Do(); // 0x060006FE
        private System.Void Move(Navigation.IActivatableNavigation from, Navigation.NavigationElement to, System.Int32 moveLimit); // 0x060006FF
    }

    // Token: 0x0200014F | TypeDefIndex: 334
    public abstract class NavigationAction
    {
        Type#34991 _activityIndicator; // 0x0400041F
        public virtual System.Void Initialize(Navigation.NavigationLink link, Navigation.IActivatableNavigation activityIndicator); // 0x06000700
        public abstract System.Void Do(); // 0x06000701
        protected System.Void .ctor(); // 0x06000702
    }

    // Token: 0x02000150 | TypeDefIndex: 337
    public class NavigationStateAction
    {
        Type#55162 _stateEvent; // 0x04000420
        Type#55159 _actionType; // 0x04000421
        Type#33846 _gadgetButtonAction; // 0x04000422
        Type#31425 _debugAction; // 0x04000423
        Type#44217 _scroll; // 0x04000424
        Type#33345 _focusScrollviewToCurrentActiveAction; // 0x04000425
        Type#33347 _focusScrollViewToCurrentActiveOnOneDimensionLayoutGroup; // 0x04000426
        Type#29185 _buttonClickAction; // 0x04000427
        Type#44359 _selectionAction; // 0x04000428
        Type#46045 _switchToNavmapAction; // 0x04000429
        Type#40447 _moveAction; // 0x0400042A
        Type#33203 _findByNameAction; // 0x0400042B
        Type#46043 _switchToNavigationGroup; // 0x0400042C
        Type#8667 _actions; // 0x0400042D
        Type#28949 isInitialized; // 0x0400042E
        public System.Void Initialize(Navigation.IActivatableNavigation activatableNavigation); // 0x06000703
        public System.Void DoActivateAction(); // 0x06000704
        public System.Void DoDisableAction(); // 0x06000705
        public static Navigation.NavigationStateAction CreateMoveAction(StateEvent stateEvent, Navigation.NavigationElement nextElement, Type#28971 allowNonInteractable); // 0x06000706
        public static Navigation.NavigationStateAction CreateSelectActon(StateEvent stateEvent, Navigation.NavigationElement nextElement); // 0x06000707
        public static Navigation.NavigationStateAction CreateFocusScrollViewToCurrentActiveOnOneDimensionLayoutGroup(StateEvent stateEvent, Navigation.NavigationMap map, Navigation.NavigationElement altElement, UnityEngine.UI.ScrollRect scroll, UnityEngine.UI.LayoutGroup layoutGroup, Type#44821 rowSizeToIgnore, Type#38122 elementsOutOfLayout, Type#28971 doMoveOnlyOnEdge, Type#44821 spacingWindowsContent, Type#28971 doMaintainProportions, Type#40706 menuElement); // 0x06000708
        public System.Void Destroy(); // 0x06000709
        public System.Void .ctor(); // 0x0600070A

        // Token: 0x02000151 | TypeDefIndex: 335
        public enum StateEvent
        {
            Type#38121 value__; // 0x0400042F
            Type#55163 Activate; // 0x04000430
            Type#55163 Disable; // 0x04000431
        }

        // Token: 0x02000152 | TypeDefIndex: 336
        public enum ActionType
        {
            Type#38121 value__; // 0x04000432
            Type#55160 GadgetButton; // 0x04000433
            Type#55160 Debug; // 0x04000434
            Type#55160 FocusScrollviewToCurrentActiveElement; // 0x04000435
            Type#55160 FocusScrollViewToCurrentActiveOnOneDimensionLayoutGroup; // 0x04000436
            Type#55160 ButtonClick; // 0x04000437
            Type#55160 Selection; // 0x04000438
            Type#55160 SwitchToNavmap; // 0x04000439
            Type#55160 Move; // 0x0400043A
            Type#55160 Scroll; // 0x0400043B
            Type#55160 FindByName; // 0x0400043C
            Type#55160 SwitchToNavigationGroup; // 0x0400043D
        }
    }

    // Token: 0x02000153 | TypeDefIndex: 338
    public class NavigationStateActionList
    {
        Type#26515 _links; // 0x0400043E
        public System.Void Initialize(Navigation.IActivatableNavigation activatableNavigation); // 0x0600070B
        public System.Void DoActivateActions(); // 0x0600070C
        public System.Void DoDisableActions(); // 0x0600070D
        public System.Void Destroy(); // 0x0600070E
        public System.Void Add(Type#26514 actions); // 0x0600070F
        public System.Void .ctor(); // 0x06000710
    }

    // Token: 0x02000154 | TypeDefIndex: 339
    public class ScrollAction : Navigation.NavigationAction
    {
        Type#44824 MIN_VALUE; // 0x0400043F
        Type#44824 MAX_VALUE; // 0x04000440
        Type#44243 _scroll; // 0x04000441
        Type#44806 _step; // 0x04000442
        public System.Void .ctor(UnityEngine.UI.Scrollbar scroll, System.Single step); // 0x06000711
        public virtual System.Void Do(); // 0x06000712
    }

    // Token: 0x02000155 | TypeDefIndex: 340
    public class SelectionAction : Navigation.NavigationAction
    {
        Type#40703 _element; // 0x04000443
        public System.Void .ctor(Navigation.NavigationElement nextElement); // 0x06000713
        public virtual System.Void Do(); // 0x06000714
    }

    // Token: 0x02000156 | TypeDefIndex: 341
    public class SwitchCardButtonAction : Navigation.NavigationAction
    {
        Type#47623 _cardViewUI; // 0x04000444
        public virtual System.Void Do(); // 0x06000715
        public System.Void .ctor(); // 0x06000716
    }

    // Token: 0x02000157 | TypeDefIndex: 342
    public abstract class SwitchChildBlindlyActionBase : Navigation.NavigationAction
    {
        Type#40704 _element; // 0x04000445
        Type#38103 _step; // 0x04000446
        Type#28951 _looped; // 0x04000447
        Type#28951 _forbidNonInteractable; // 0x04000448
        Type#33204 _onReachedMargin; // 0x04000449
        System.Boolean IsLooped { get; } // 0x170000E3
        protected virtual System.Boolean get_IsLooped(); // 0x06000717
        protected abstract Navigation.NavigationElement GetNextActiveElement(Navigation.NavigationElement currentElement); // 0x06000718
        protected virtual System.Void PostSwitchAction(Navigation.NavigationElement nextElement); // 0x06000719
        public virtual System.Void Do(); // 0x0600071A
        protected Type#23596 GetElementActiveChildCountAndIndex(Navigation.NavigationElement activeElement); // 0x0600071B
        protected System.Void DoOnReachedMarginAction(); // 0x0600071C
        protected virtual System.Int32 NextIndex(System.Int32 current); // 0x0600071D
        protected System.Void .ctor(); // 0x0600071E
    }

    // Token: 0x02000158 | TypeDefIndex: 346
    public class SwitchChildDynamicallyAction : Navigation.SwitchChildBlindlyActionBase
    {
        Type#28949 _isVertical; // 0x0400044A
        Type#28949 _isHorizontal; // 0x0400044B
        Type#28949 _needToFixScrollPosition; // 0x0400044C
        Type#32197 _dynamicScrollRect; // 0x0400044D
        Type#38101 _scrollSpeed; // 0x0400044E
        Type#17597 _cachedMenuItems; // 0x0400044F
        System.Boolean IsLooped { get; } // 0x170000E4
        protected virtual System.Boolean get_IsLooped(); // 0x0600071F
        protected virtual Navigation.NavigationElement GetNextActiveElement(Navigation.NavigationElement currentElement); // 0x06000720
        protected virtual System.Void PostSwitchAction(Navigation.NavigationElement nextElement); // 0x06000721
        private System.Void UpdateCacheIfNeeded(); // 0x06000722
        private System.Single VerticalSortDelegate(UnityEngine.RectTransform rect); // 0x06000723
        private System.Single HorizontalSortDelegate(UnityEngine.RectTransform rect); // 0x06000724
        public System.Void .ctor(); // 0x06000725

        // Token: 0x02000159 | TypeDefIndex: 343
        private sealed class <>c
        {
            Type#57434 <>9; // 0x04000450
            Type#10609 <>9__10_1; // 0x04000451
            private static System.Void .cctor(); // 0x06000726
            public System.Void .ctor(); // 0x06000727
            internal Type#23574 <UpdateCacheIfNeeded>b__10_1(Navigation.NavigationElement x); // 0x06000728
        }

        // Token: 0x0200015A | TypeDefIndex: 344
        private sealed class <>c__DisplayClass10_0
        {
            Type#16372 menuItems; // 0x04000452
            public System.Void .ctor(); // 0x06000729
            internal System.Boolean <UpdateCacheIfNeeded>b__0(Type#23574 x); // 0x0600072A
        }

        // Token: 0x0200015B | TypeDefIndex: 345
        private sealed class <>c__DisplayClass8_0
        {
            Type#46033 <>4__this; // 0x04000453
            Type#40705 currentElement; // 0x04000454
            public System.Void .ctor(); // 0x0600072B
            internal System.Single <GetNextActiveElement>b__0(Type#23574 x); // 0x0600072C
            internal System.Single <GetNextActiveElement>b__1(Type#23574 x); // 0x0600072D
            internal System.Boolean <GetNextActiveElement>b__2(Type#23574 x); // 0x0600072E
        }
    }

    // Token: 0x0200015C | TypeDefIndex: 350
    public class SwitchChildStaticallyAction : Navigation.SwitchChildBlindlyActionBase
    {
        Type#28949 _needToFixScrollPosition; // 0x04000455
        Type#28949 _getElementsFromMenuItem; // 0x04000456
        Type#40703 _menuItem; // 0x04000457
        Type#44225 _scroll; // 0x04000458
        Type#44806 _smoothSpeed; // 0x04000459
        Type#30757 _smoothingRoutine; // 0x0400045A
        protected virtual Navigation.NavigationElement GetNextActiveElement(Navigation.NavigationElement currentElement); // 0x0600072F
        protected virtual System.Void PostSwitchAction(Navigation.NavigationElement nextElement); // 0x06000730
        private System.Collections.IEnumerator SmoothScroll(Navigation.NavigationElement newActiveElement); // 0x06000731
        private Type#23596 GetElementActiveChildCountAndIndex(Navigation.NavigationElement activeElement); // 0x06000732
        public System.Void .ctor(); // 0x06000733
        internal static Type#23596 <GetElementActiveChildCountAndIndex>g__GetCountAndIndexFromGameObjects|9_1(Type#12379 children, Type#25093 ); // 0x06000734

        // Token: 0x0200015D | TypeDefIndex: 347
        private sealed class <>c
        {
            Type#57438 <>9; // 0x0400045B
            Type#10612 <>9__9_0; // 0x0400045C
            private static System.Void .cctor(); // 0x06000735
            public System.Void .ctor(); // 0x06000736
            internal UnityEngine.GameObject <GetElementActiveChildCountAndIndex>b__9_0(Navigation.NavigationElement x); // 0x06000737
        }

        // Token: 0x0200015E | TypeDefIndex: 348
        private struct <>c__DisplayClass9_0
        {
            Type#40705 activeElement; // 0x0400045D
        }

        // Token: 0x0200015F | TypeDefIndex: 349
        private sealed class <SmoothScroll>d__8 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400045E
            Type#41085 <>2__current; // 0x0400045F
            Type#46036 <>4__this; // 0x04000460
            Type#40705 newActiveElement; // 0x04000461
            Type#44806 <newPosition>5__2; // 0x04000462
            Type#44806 <t>5__3; // 0x04000463
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000E5
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000E6
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000738
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000739
            private virtual System.Boolean MoveNext(); // 0x0600073A
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600073B
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600073C
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600073D
        }
    }

    // Token: 0x02000160 | TypeDefIndex: 351
    public class SwitchTabAction : Navigation.NavigationAction
    {
        Type#48101 _tabsContainer; // 0x04000464
        Type#44331 _selectableObject; // 0x04000465
        public virtual System.Void Do(); // 0x0600073E
        public System.Void .ctor(); // 0x0600073F
    }

    // Token: 0x02000161 | TypeDefIndex: 352
    public class SwitchToNavigationGroup : Navigation.NavigationAction
    {
        Type#40715 _next; // 0x04000466
        Type#28949 _deactivateCurrentActive; // 0x04000467
        public virtual System.Void Do(); // 0x06000740
        public System.Void .ctor(); // 0x06000741
    }

    // Token: 0x02000162 | TypeDefIndex: 353
    public class SwitchToNavmapAction : Navigation.NavigationAction
    {
        Type#40722 _next; // 0x04000468
        public virtual System.Void Do(); // 0x06000742
        public System.Void .ctor(); // 0x06000743
    }

    // Token: 0x02000163 | TypeDefIndex: 354
    public class SwitchToRootNavmapInDirection : Navigation.NavigationAction
    {
        Type#40722 _from; // 0x04000469
        Type#31918 _direction; // 0x0400046A
        Type#28949 _fromElementInHierarchy; // 0x0400046B
        public System.Void .ctor(Navigation.NavigationMap sourceMap, Navigation.Direction direction, System.Boolean fromElementInHierarchy); // 0x06000744
        public virtual System.Void Do(); // 0x06000745
    }

    // Token: 0x02000164 | TypeDefIndex: 355
    public class ToggleClickAction : Navigation.NavigationAction
    {
        Type#46961 _toggle; // 0x0400046C
        public virtual System.Void Do(); // 0x06000746
        public System.Void .ctor(); // 0x06000747
    }

    // Token: 0x02000165 | TypeDefIndex: 357
    public class NavigationBoard : UnityEngine.MonoBehaviour, Navigation.IActivatableSortingNavigation, Navigation.IActivatableNavigation
    {
        Type#37959 _inputProvider; // 0x0400046D
        Type#27470 _activateMode; // 0x0400046E
        Type#38101 _sortingOrder; // 0x0400046F
        Type#18002 _activateWithOrders; // 0x04000470
        Type#26503 _controlType; // 0x04000471
        Type#45498 _state; // 0x04000472
        Type#36349 _mapView; // 0x04000473
        Type#38101 _currentTileId; // 0x04000474
        Type#38101 _lastCursorStep; // 0x04000475
        Type#6502 Destroyed; // 0x04000476
        Type#6223 ActivityChanged; // 0x04000477
        Type#6569 _inputCatched; // 0x04000478
        Type#8146 _controls; // 0x04000479
        UnityEngine.MonoBehaviour Navigation.IActivatableNavigation.Mono { get; } // 0x170000E7
        System.Int32 NavigationOrder { get; } // 0x170000E8
        System.Boolean IsActive { get; } // 0x170000E9
        System.Int32 CurentTileId { get; } // 0x170000EA
        System.Boolean IsGamepad { get; } // 0x170000EB
        System.Boolean IsParallelActivateMode { get; } // 0x170000EC
        event Type#6501 Destroyed; // 0x14000020
        event Type#6222 ActivityChanged; // 0x14000021
        private virtual UnityEngine.MonoBehaviour Navigation.IActivatableNavigation.get_Mono(); // 0x06000748
        private virtual Navigation.NavigationMap Navigation.IActivatableNavigation.GetNavMap(); // 0x06000749
        public virtual System.Int32 get_NavigationOrder(); // 0x0600074A
        public virtual System.Boolean get_IsActive(); // 0x0600074B
        public System.Int32 get_CurentTileId(); // 0x0600074C
        public System.Boolean get_IsGamepad(); // 0x0600074D
        public virtual System.Boolean get_IsParallelActivateMode(); // 0x0600074E
        public virtual System.Void add_Destroyed(Type#6501 value); // 0x0600074F
        public virtual System.Void remove_Destroyed(Type#6501 value); // 0x06000750
        public virtual System.Void add_ActivityChanged(Type#6222 value); // 0x06000751
        public virtual System.Void remove_ActivityChanged(Type#6222 value); // 0x06000752
        private System.Void Awake(); // 0x06000753
        private System.Void Initialize(); // 0x06000754
        private System.Void AddControls(); // 0x06000755
        public System.Void SetDefaultCellMoveControlType(); // 0x06000756
        public System.Void SetCellMoveControlType(Type#12483 controlType); // 0x06000757
        public virtual System.Void SetActive(); // 0x06000758
        public virtual System.Void SetNotActive(); // 0x06000759
        public System.Void SetViewMap(BusinessTour.IMapView mapView); // 0x0600075A
        public UnityEngine.Vector2 GetCursorPosition(); // 0x0600075B
        public System.Void MoveNextCursorPosition(); // 0x0600075C
        public System.Void SetNavigationOrder(System.Int32 order); // 0x0600075D
        public virtual System.Boolean CanActivateWithOrder(System.Int32 targetOrder); // 0x0600075E
        private System.Void CatchInput(Navigation.InputEventType inputType); // 0x0600075F
        private System.Void ValidateCursorPosition(); // 0x06000760
        private System.Void ChangeCursorPosition(Navigation.Direction direction); // 0x06000761
        private System.Void OnDestroy(); // 0x06000762
        public virtual System.Boolean IsValid(); // 0x06000763
        public System.Void .ctor(); // 0x06000764

        // Token: 0x02000166 | TypeDefIndex: 356
        private sealed class <>c__DisplayClass32_0
        {
            Type#37908 control; // 0x0400047A
            Type#40696 <>4__this; // 0x0400047B
            public System.Void .ctor(); // 0x06000765
            internal System.Void <AddControls>b__0(); // 0x06000766
        }
    }

    // Token: 0x02000167 | TypeDefIndex: 364
    public class NavigationElement : UnityEngine.MonoBehaviour, Navigation.IActivatableNavigation
    {
        Type#21627 _state; // 0x0400047C
        Type#28949 _inited; // 0x0400047D
        Type#28949 _needsMenuInitAgain; // 0x0400047E
        Type#38101 _lastActiveElementIndex; // 0x0400047F
        Type#30757 _refreshMenuItemsCoroutine; // 0x04000480
        Type#55142 _order; // 0x04000481
        Type#6223 ActivityChanged; // 0x04000482
        Type#6664 Destroyed; // 0x04000483
        Type#6664 EnabledChanged; // 0x04000484
        Type#37959 _inputProvider; // 0x04000485
        Type#36076 _inputModule; // 0x04000486
        Type#35652 _stateObserver; // 0x04000487
        Type#40722 <NavigationMap>k__BackingField; // 0x04000488
        Type#44331 _selectableObject; // 0x04000489
        Type#40703 _parent; // 0x0400048A
        Type#26635 _additionalSelectables; // 0x0400048B
        Type#28949 _isMenu; // 0x0400048C
        Type#28949 _lateActivationElements; // 0x0400048D
        Type#28949 _requireToFindMenuItemsInChildren; // 0x0400048E
        Type#28949 _clearMenuOnDisable; // 0x0400048F
        Type#28949 _ignoreMenuItemsValidation; // 0x04000490
        Type#26510 _menuElements; // 0x04000491
        Type#40740 _stateActionList; // 0x04000492
        Type#40720 _linksList; // 0x04000493
        Type#28949 _stopMoveIfDisabled; // 0x04000494
        Type#28949 _takePositionOnSwithingToOtherNavmap; // 0x04000495
        Type#28949 _doSetSelectedOnActive; // 0x04000496
        Type#28949 _saveLastSelectedElement; // 0x04000497
        UnityEngine.MonoBehaviour Navigation.IActivatableNavigation.Mono { get; } // 0x170000ED
        Navigation.NavigationMap NavigationMap { get; set; } // 0x170000EE
        Type#26512 Links { get; } // 0x170000EF
        Type#16441 State { get; } // 0x170000F0
        System.Boolean IsValidMenuState { get; } // 0x170000F1
        System.Boolean IsActive { get; } // 0x170000F2
        Type#16371 MenuElements { get; } // 0x170000F3
        System.Int32 MenuCount { get; } // 0x170000F4
        System.Boolean ApplyPositionOnSwithingToOtherNavmap { get; } // 0x170000F5
        System.Boolean StopMoveIfDisabled { get; set; } // 0x170000F6
        System.Boolean RequireToFindMenuItemsInChildren { get; set; } // 0x170000F7
        Type#12507 Selectables { get; } // 0x170000F8
        event Type#6222 ActivityChanged; // 0x14000022
        event Type#6663 Destroyed; // 0x14000023
        event Type#6663 EnabledChanged; // 0x14000024
        private virtual UnityEngine.MonoBehaviour Navigation.IActivatableNavigation.get_Mono(); // 0x06000767
        private virtual Navigation.NavigationMap Navigation.IActivatableNavigation.GetNavMap(); // 0x06000768
        public virtual System.Void add_ActivityChanged(Type#6222 value); // 0x06000769
        public virtual System.Void remove_ActivityChanged(Type#6222 value); // 0x0600076A
        public System.Void add_Destroyed(Type#6663 value); // 0x0600076B
        public System.Void remove_Destroyed(Type#6663 value); // 0x0600076C
        public System.Void add_EnabledChanged(Type#6663 value); // 0x0600076D
        public System.Void remove_EnabledChanged(Type#6663 value); // 0x0600076E
        public Navigation.NavigationMap get_NavigationMap(); // 0x0600076F
        private System.Void set_NavigationMap(Navigation.NavigationMap value); // 0x06000770
        public Type#26512 get_Links(); // 0x06000771
        public Type#16441 get_State(); // 0x06000772
        public System.Boolean get_IsValidMenuState(); // 0x06000773
        public virtual System.Boolean get_IsActive(); // 0x06000774
        public Type#16371 get_MenuElements(); // 0x06000775
        public System.Int32 get_MenuCount(); // 0x06000776
        public System.Boolean get_ApplyPositionOnSwithingToOtherNavmap(); // 0x06000777
        public System.Boolean get_StopMoveIfDisabled(); // 0x06000778
        public System.Void set_StopMoveIfDisabled(System.Boolean value); // 0x06000779
        public System.Boolean get_RequireToFindMenuItemsInChildren(); // 0x0600077A
        public System.Void set_RequireToFindMenuItemsInChildren(System.Boolean value); // 0x0600077B
        public Type#12507 get_Selectables(); // 0x0600077C
        public System.Void RefreshElements(); // 0x0600077D
        public System.Void SetParent(Navigation.NavigationElement parent, System.Boolean doInitParentMenu); // 0x0600077E
        public System.Void OnEnable(); // 0x0600077F
        public System.Void OnDisable(); // 0x06000780
        public System.Void FindeMenuItemsInChildern(); // 0x06000781
        public System.Void UpdateSelectable(); // 0x06000782
        private System.Void OnDestroy(); // 0x06000783
        private System.Collections.IEnumerator ActivateMenuElement(); // 0x06000784
        public System.Void Initialize(Navigation.InputProvider inputProvider, Navigation.NavigationMap map); // 0x06000785
        private System.Void Initialize(Navigation.InputProvider inputProvider, Navigation.NavigationMap map, Navigation.NavigationElement parent); // 0x06000786
        private System.Collections.IEnumerator CoroutineFindMenuItemsInChildren(); // 0x06000787
        private System.Boolean FindMenuItemsInChildren(); // 0x06000788
        private System.Void OnStateChanged(Navigation.State state); // 0x06000789
        private System.Collections.IEnumerator LateActivation(System.Int32 delay); // 0x0600078A
        public System.Void SetMenuElementsActivationOrder(Order order); // 0x0600078B
        public virtual System.Void SetActive(); // 0x0600078C
        private System.Void ActivateParents(); // 0x0600078D
        private System.Void Activate(); // 0x0600078E
        private System.Void SelectMenuElement(System.Int32 elementIndex); // 0x0600078F
        public virtual System.Void SetNotActive(); // 0x06000790
        private System.Void DeactivateParents(); // 0x06000791
        private System.Void Deactivate(); // 0x06000792
        private Navigation.NavigationElement GetFirstActiveMenuItem(); // 0x06000793
        private Navigation.NavigationElement GetValidAndInteractableMenuItem(Type#55143 order); // 0x06000794
        public System.Void SetSelected(System.Boolean selected); // 0x06000795
        public System.Boolean IsActiveInHierarchy(); // 0x06000796
        public System.Boolean IsInteractable(); // 0x06000797
        private System.Void InitializeMenuElements(Type#26509 elements, Navigation.NavigationMap map); // 0x06000798
        private System.Void OnMenuItemDestroyed(Navigation.NavigationElement element); // 0x06000799
        private System.Collections.IEnumerator RefreshMenuItems(); // 0x0600079A
        public System.Void AddAndInitMenuItems(Type#26509 newItems); // 0x0600079B
        public Navigation.MoveAction FindNextMoveForInput(Navigation.InputEventType inputEventType); // 0x0600079C
        public Navigation.SwitchToRootNavmapInDirection FindNextSwitchToNavmapActionForInput(Navigation.InputEventType inputEventType); // 0x0600079D
        public Navigation.FindByNameAction FindNextFindByNameForInput(Navigation.InputEventType inputEventType); // 0x0600079E
        public System.Void AddMoveLink(Navigation.NavigationElement to, Navigation.Direction direction, Type#28971 needInitializeLink, Type#28971 allowNonInteractable); // 0x0600079F
        public System.Void AddMoveLink(Navigation.NavigationElement to, Navigation.Direction direction, Navigation.MoveLinkInput moveLinkInputType, Type#28971 needInitializeLink, Type#28971 allowNonInteractable); // 0x060007A0
        public System.Void AddMoveLink(Navigation.NavigationElement to, Navigation.Direction direction, Navigation.MoveLinkInput moveLinkInputType, InputAvaliability inputAvaliability, Type#28971 needInitializeLink, Type#28971 allowNonInteractable); // 0x060007A1
        public System.Void OverwriteMoveLink(Navigation.NavigationElement to, Navigation.Direction direction, Navigation.MoveLinkInput moveLinkInputType, InputAvaliability inputAvaliability, Type#28971 needInitializeLink, Type#28971 allowNonInteractable); // 0x060007A2
        public System.Void AddLinks(System.Boolean needInitializeLink, Type#26512 links); // 0x060007A3
        public System.Void AddStateActions(Type#26514 actions); // 0x060007A4
        public System.Void RemoveMoveLinks(); // 0x060007A5
        public System.Void RemoveLink(ActionType actionType); // 0x060007A6
        public System.Void GetActiveHierarchyIndices(Type#21542 indices); // 0x060007A7
        public Navigation.NavigationElement GetElementInHierarchyIfValid(Type#21542 indices); // 0x060007A8
        public Navigation.NavigationElement GetActiveElementInHierarchy(); // 0x060007A9
        public Navigation.NavigationElement GetActiveElementInMenu(Order order); // 0x060007AA
        public System.Boolean TryGetMenuElements(Type#24255 menuElements); // 0x060007AB
        public Navigation.NavigationElement GetMenuElement(System.Int32 index); // 0x060007AC
        public System.Int32 GetMenuIndex(Navigation.NavigationElement elem); // 0x060007AD
        public Navigation.NavigationElement FindElementInMenu(Type#10610 predicate); // 0x060007AE
        public System.Boolean FindAndPerformFirstValidLink(ActionType actionType); // 0x060007AF
        public System.Void SetLastActiveElementIndex(Navigation.NavigationElement navigationElement); // 0x060007B0
        public System.Void SetInteractable(System.Boolean state); // 0x060007B1
        public System.Void SetSelectableObjectToNull(); // 0x060007B2
        public System.Void ClearMenuItems(); // 0x060007B3
        public System.Void .ctor(); // 0x060007B4
        internal static System.Void <SetSelected>g__SetSelection|86_0(UnityEngine.UI.Selectable s, System.Boolean isSelected); // 0x060007B5
        private System.Void <AddAndInitMenuItems>b__92_0(Navigation.NavigationElement x); // 0x060007B6

        // Token: 0x02000168 | TypeDefIndex: 358
        private sealed class <>c
        {
            Type#55114 <>9; // 0x04000498
            Type#10611 <>9__69_0; // 0x04000499
            Type#10611 <>9__84_0; // 0x0400049A
            Type#10611 <>9__85_0; // 0x0400049B
            Type#21340 <>9__104_0; // 0x0400049C
            Type#10611 <>9__106_0; // 0x0400049D
            Type#10611 <>9__107_0; // 0x0400049E
            Type#10611 <>9__107_1; // 0x0400049F
            private static System.Void .cctor(); // 0x060007B7
            public System.Void .ctor(); // 0x060007B8
            internal System.Boolean <ActivateMenuElement>b__69_0(Navigation.NavigationElement x); // 0x060007B9
            internal System.Boolean <GetFirstActiveMenuItem>b__84_0(Navigation.NavigationElement x); // 0x060007BA
            internal System.Boolean <GetValidAndInteractableMenuItem>b__85_0(Navigation.NavigationElement x); // 0x060007BB
            internal System.Boolean <GetActiveHierarchyIndices>b__104_0(Navigation.NavigationElement x); // 0x060007BC
            internal System.Boolean <GetActiveElementInHierarchy>b__106_0(Navigation.NavigationElement x); // 0x060007BD
            internal System.Boolean <GetActiveElementInMenu>b__107_0(Navigation.NavigationElement x); // 0x060007BE
            internal System.Boolean <GetActiveElementInMenu>b__107_1(Navigation.NavigationElement x); // 0x060007BF
        }

        // Token: 0x02000169 | TypeDefIndex: 359
        private sealed class <ActivateMenuElement>d__69 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040004A0
            Type#41085 <>2__current; // 0x040004A1
            Type#40705 <>4__this; // 0x040004A2
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000F9
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000FA
            public System.Void .ctor(System.Int32 <>1__state); // 0x060007C0
            private virtual System.Void System.IDisposable.Dispose(); // 0x060007C1
            private virtual System.Boolean MoveNext(); // 0x060007C2
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060007C3
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060007C4
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060007C5
        }

        // Token: 0x0200016A | TypeDefIndex: 360
        private sealed class <CoroutineFindMenuItemsInChildren>d__72 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040004A3
            Type#41085 <>2__current; // 0x040004A4
            Type#40705 <>4__this; // 0x040004A5
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000FB
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000FC
            public System.Void .ctor(System.Int32 <>1__state); // 0x060007C6
            private virtual System.Void System.IDisposable.Dispose(); // 0x060007C7
            private virtual System.Boolean MoveNext(); // 0x060007C8
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060007C9
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060007CA
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060007CB
        }

        // Token: 0x0200016B | TypeDefIndex: 361
        private sealed class <LateActivation>d__75 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040004A6
            Type#41085 <>2__current; // 0x040004A7
            Type#38105 delay; // 0x040004A8
            Type#40705 <>4__this; // 0x040004A9
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000FD
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000FE
            public System.Void .ctor(System.Int32 <>1__state); // 0x060007CC
            private virtual System.Void System.IDisposable.Dispose(); // 0x060007CD
            private virtual System.Boolean MoveNext(); // 0x060007CE
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060007CF
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060007D0
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060007D1
        }

        // Token: 0x0200016C | TypeDefIndex: 362
        private sealed class <RefreshMenuItems>d__91 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040004AA
            Type#41085 <>2__current; // 0x040004AB
            Type#40705 <>4__this; // 0x040004AC
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000FF
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000100
            public System.Void .ctor(System.Int32 <>1__state); // 0x060007D2
            private virtual System.Void System.IDisposable.Dispose(); // 0x060007D3
            private virtual System.Boolean MoveNext(); // 0x060007D4
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060007D5
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060007D6
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060007D7
        }

        // Token: 0x0200016D | TypeDefIndex: 363
        private sealed class <get_Selectables>d__61 : Type#12507, System.Collections.IEnumerable, Type#12865, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040004AD
            Type#44331 <>2__current; // 0x040004AE
            Type#38101 <>l__initialThreadId; // 0x040004AF
            Type#40705 <>4__this; // 0x040004B0
            Type#26635 <>7__wrap1; // 0x040004B1
            Type#38101 <>7__wrap2; // 0x040004B2
            UnityEngine.UI.Selectable System.Collections.Generic.IEnumerator<UnityEngine.UI.Selectable>.Current { get; } // 0x17000101
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000102
            public System.Void .ctor(System.Int32 <>1__state); // 0x060007D8
            private virtual System.Void System.IDisposable.Dispose(); // 0x060007D9
            private virtual System.Boolean MoveNext(); // 0x060007DA
            private virtual UnityEngine.UI.Selectable System.Collections.Generic.IEnumerator<UnityEngine.UI.Selectable>.get_Current(); // 0x060007DB
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060007DC
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060007DD
            private virtual Type#12865 System.Collections.Generic.IEnumerable<UnityEngine.UI.Selectable>.GetEnumerator(); // 0x060007DE
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060007DF
        }
    }

    // Token: 0x0200016E | TypeDefIndex: 366
    public class NavigationElementsMenuItemsConnector : UnityEngine.MonoBehaviour
    {
        Type#40703 _firstMenuRoot; // 0x040004B3
        Type#31918 _firstRootDirection; // 0x040004B4
        Type#40703 _secondMenuRoot; // 0x040004B5
        Type#31918 _secondRootDirection; // 0x040004B6
        private System.Void Start(); // 0x060007E0
        private System.Collections.IEnumerator WaitForMenuItemsAppear(); // 0x060007E1
        private System.Boolean AllMenusSetted(); // 0x060007E2
        private System.Void ConnectMenuItems(); // 0x060007E3
        public System.Void .ctor(); // 0x060007E4

        // Token: 0x0200016F | TypeDefIndex: 365
        private sealed class <WaitForMenuItemsAppear>d__5 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040004B7
            Type#41085 <>2__current; // 0x040004B8
            Type#40708 <>4__this; // 0x040004B9
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000103
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000104
            public System.Void .ctor(System.Int32 <>1__state); // 0x060007E5
            private virtual System.Void System.IDisposable.Dispose(); // 0x060007E6
            private virtual System.Boolean MoveNext(); // 0x060007E7
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060007E8
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060007E9
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060007EA
        }
    }

    // Token: 0x02000170 | TypeDefIndex: 368
    public class NavigationLink
    {
        Type#36076 _inputModule; // 0x040004BA
        Type#8666 _actions; // 0x040004BB
        Type#37907 _inputEventType; // 0x040004BC
        Type#55131 _actionType; // 0x040004BD
        Type#37830 _avaliableForInput; // 0x040004BE
        Type#40447 _moveAction; // 0x040004BF
        Type#29185 _buttonClickAction; // 0x040004C0
        Type#30324 _compositeButtonClickAction; // 0x040004C1
        Type#46041 _switchTabAction; // 0x040004C2
        Type#29692 _changeSliderValueAction; // 0x040004C3
        Type#46970 _toggleClickAction; // 0x040004C4
        Type#44217 _scrollAction; // 0x040004C5
        Type#31425 _debugAction; // 0x040004C6
        Type#46047 _swichNavmapToDirection; // 0x040004C7
        Type#46043 _switchToNavigationGroup; // 0x040004C8
        Type#34109 _getHomeAction; // 0x040004C9
        Type#33345 _focusScrollviewToCurrentActiveAction; // 0x040004CA
        Type#33347 _focusScrollViewToCurrentActiveOnOneDimensionLayoutGroup; // 0x040004CB
        Type#46045 _switchToNavmap; // 0x040004CC
        Type#33199 _findAndPerformFirstValidLinkAction; // 0x040004CD
        Type#46035 _switchChildStaticallyAction; // 0x040004CE
        Type#46032 _switchChildDynamicallyAction; // 0x040004CF
        Type#33846 _gadgetButtonAction; // 0x040004D0
        Type#46028 _switchCardButtonAction; // 0x040004D1
        Type#34236 _getPlayerProfileWindowAction; // 0x040004D2
        Type#33203 _findByNameAction; // 0x040004D3
        Type#44359 _selectionAction; // 0x040004D4
        Type#33201 _findByHierarchyIndices; // 0x040004D5
        Type#32120 _dropdownSelection; // 0x040004D6
        Type#32594 _escapeClickAction; // 0x040004D7
        Type#34990 _testElem; // 0x040004D8
        Navigation.InputEventType InputEvent { get; } // 0x17000105
        ActionType LinkActionType { get; } // 0x17000106
        Navigation.NavigationAction ActiveAction { get; } // 0x17000107
        Navigation.MoveAction GetMoveAction { get; } // 0x17000108
        public Navigation.InputEventType get_InputEvent(); // 0x060007EB
        public ActionType get_LinkActionType(); // 0x060007EC
        private Navigation.NavigationAction get_ActiveAction(); // 0x060007ED
        public System.Void Initialize(Navigation.IInputModule inputModule, Navigation.IActivatableNavigation currentElement); // 0x060007EE
        public System.Void EnableInputEvents(); // 0x060007EF
        public System.Void DisableInputEvents(); // 0x060007F0
        public System.Void Do(); // 0x060007F1
        protected virtual System.Void Finalize(); // 0x060007F2
        public Navigation.MoveAction get_GetMoveAction(); // 0x060007F3
        public Type#977 GetAction(ActionType actionType); // 0x060007F4
        public static Navigation.NavigationLink CreateMoveLink(Navigation.InputEventType inputEventType, Navigation.NavigationElement nextElement, Type#28971 allowNonInteractable); // 0x060007F5
        public static Navigation.NavigationLink CreateMoveLink(Navigation.InputEventType inputEventType, Navigation.NavigationElement nextElement, InputAvaliability avaliableForInput, Type#28971 allowNonInteractable); // 0x060007F6
        public static Navigation.NavigationLink CreateButtonClickLink(Navigation.InputEventType inputEventType, UnityEngine.UI.Button button); // 0x060007F7
        public static Navigation.NavigationLink CreateMoveToOtherNavmapInDirectionLink(Navigation.Direction direction, Navigation.NavigationMap source, Navigation.MoveLinkInput moveLinkInput, System.Boolean fromElementInHierarchy); // 0x060007F8
        public static Navigation.NavigationLink CreateFindByNameLink(System.String mapName, System.String elementName, Navigation.InputEventType inputEventType, System.Boolean forbidSwitchNonInteractable); // 0x060007F9
        public static Navigation.NavigationLink CreateFindByHierarchyIndices(System.String mapName, Type#26378 hierarchyIndices, Navigation.InputEventType inputEventType, System.Boolean forbidSwitchNonInteractable); // 0x060007FA
        public static Navigation.NavigationLink CreateFocusScrollViewOnOneDimensionalLayoutGroup(Navigation.InputEventType inputEventType, Navigation.NavigationMap map, Navigation.NavigationElement altElement, UnityEngine.UI.ScrollRect scroll, UnityEngine.UI.LayoutGroup layoutGroup, Type#44821 rowSizeToIgnore, Type#38122 elementsOutOfLayout, Type#28971 doMoveOnlyOnEdge, Type#44821 spacingWindowsContent, Type#28971 doMaintainProportions, Type#40706 menuElement); // 0x060007FB
        public static Navigation.NavigationLink CreateScroll(Navigation.InputEventType inputEventType, UnityEngine.UI.Scrollbar scroll, System.Single step); // 0x060007FC
        public System.Void .ctor(); // 0x060007FD

        // Token: 0x02000171 | TypeDefIndex: 367
        public enum ActionType
        {
            Type#38121 value__; // 0x040004D9
            Type#55133 Move; // 0x040004DA
            Type#55133 ButtonClick; // 0x040004DB
            Type#55133 SwitchTab; // 0x040004DC
            Type#55133 ChangeSliderValue; // 0x040004DD
            Type#55133 ToggleClick; // 0x040004DE
            Type#55133 SwitchToRootNavmapInDirection; // 0x040004DF
            Type#55133 Scroll; // 0x040004E0
            Type#55133 SwitchToNavigationGroup; // 0x040004E1
            Type#55133 GetHome; // 0x040004E2
            Type#55133 FocusScrollviewToCurrentActiveElement; // 0x040004E3
            Type#55133 SwitchToNavigationMap; // 0x040004E4
            Type#55133 FindAndPerformFirstValidLink; // 0x040004E5
            Type#55133 FocusScrollViewToCurrentActiveOnOneDimensionLayoutGroup; // 0x040004E6
            Type#55133 SwitchChildStatically; // 0x040004E7
            Type#55133 SwitchChildDynamically; // 0x040004E8
            Type#55133 GadgetButton; // 0x040004E9
            Type#55133 SwitchCardButton; // 0x040004EA
            Type#55133 GetPlayerProfileWindow; // 0x040004EB
            Type#55133 FindByName; // 0x040004EC
            Type#55133 Selection; // 0x040004ED
            Type#55133 FindByHierarchyIndices; // 0x040004EE
            Type#55133 DropdownSelection; // 0x040004EF
            Type#55133 CompositeButtonClick; // 0x040004F0
            Type#55133 EscapeClick; // 0x040004F1
            Type#55133 Debug; // 0x040004F2
        }
    }

    // Token: 0x02000172 | TypeDefIndex: 372
    public class NavigationLinksList
    {
        Type#26513 _links; // 0x040004F3
        Type#26512 Links { get; } // 0x17000109
        public Type#26512 get_Links(); // 0x060007FE
        public System.Void InitializeLinks(Navigation.IInputModule inputModule, Navigation.IActivatableNavigation activityIndicator); // 0x060007FF
        public Navigation.FindByNameAction FindNextFindByNameForInput(Navigation.InputEventType inputEventType); // 0x06000800
        public Navigation.MoveAction FindNextMoveForInput(Navigation.InputEventType inputEventType); // 0x06000801
        public Navigation.SwitchToRootNavmapInDirection FindNextSwitchToNavmapActionForInput(Navigation.InputEventType inputEventType); // 0x06000802
        private Type#978 FindActionForInput(Navigation.InputEventType inputEventType, ActionType actionType); // 0x06000803
        public System.Void EnableLinksInputEvents(Navigation.InputEventType inputEventType); // 0x06000804
        public System.Void EnableLinksInputEvents(ActionType actionType); // 0x06000805
        public System.Void EnableLinksInputEvents(); // 0x06000806
        public System.Void DisableLinksInputEvents(Navigation.InputEventType inputEventType); // 0x06000807
        public System.Void DisableLinksInputEvents(ActionType actionType); // 0x06000808
        public System.Void DisableLinksInputEvents(); // 0x06000809
        public System.Void ReplaceLinksOfType(ActionType type, Type#18101 newLinks); // 0x0600080A
        public System.Void RemoveLinksOfType(ActionType actionType, Navigation.InputEventType inputEventType); // 0x0600080B
        public System.Boolean ContainsLinksOfType(ActionType type); // 0x0600080C
        public System.Boolean ContainsEquivalentLink(Navigation.NavigationLink link); // 0x0600080D
        public System.Void AddNewLinks(Type#26512 links); // 0x0600080E
        public System.Boolean DoLinkOfType(ActionType type); // 0x0600080F
        private Navigation.NavigationLink GetLinkOfType(ActionType type); // 0x06000810
        public Type#18101 GetLinksOfType(Type#27008 types); // 0x06000811
        public System.Void .ctor(); // 0x06000812

        // Token: 0x02000173 | TypeDefIndex: 369
        private sealed class <>c__DisplayClass17_0
        {
            Type#40717 link; // 0x040004F4
            public System.Void .ctor(); // 0x06000813
            internal System.Boolean <ContainsEquivalentLink>b__0(Navigation.NavigationLink x); // 0x06000814
        }

        // Token: 0x02000174 | TypeDefIndex: 370
        private sealed class <>c__DisplayClass20_0
        {
            Type#55132 type; // 0x040004F5
            public System.Void .ctor(); // 0x06000815
            internal System.Boolean <GetLinkOfType>b__0(Navigation.NavigationLink x); // 0x06000816
        }

        // Token: 0x02000175 | TypeDefIndex: 371
        private sealed class <>c__DisplayClass21_0
        {
            Type#27009 types; // 0x040004F6
            public System.Void .ctor(); // 0x06000817
            internal System.Boolean <GetLinksOfType>b__0(Navigation.NavigationLink l); // 0x06000818
        }
    }

    // Token: 0x02000176 | TypeDefIndex: 378
    public class NavigationMap : UnityEngine.MonoBehaviour, Navigation.IActivatableSortingNavigation, Navigation.IActivatableNavigation
    {
        Type#21627 _state; // 0x040004F7
        Type#37960 _inputProvider; // 0x040004F8
        Type#26511 _elements; // 0x040004F9
        Type#28949 _activateInteractableOnly; // 0x040004FA
        Type#27470 _activateMode; // 0x040004FB
        Type#28949 _saveLastSelectedElement; // 0x040004FC
        Type#28949 _ignoreActivateClosest; // 0x040004FD
        Type#40720 _globalLinksActions; // 0x040004FE
        Type#26379 _activateWithOrders; // 0x040004FF
        Type#40722 _parallelGlobalMap; // 0x04000500
        Type#36076 _inputModule; // 0x04000501
        Type#37407 _layersNavigationController; // 0x04000502
        Type#6502 Destroyed; // 0x04000503
        Type#6223 ActivityChanged; // 0x04000504
        Type#6571 InputTypeChanged; // 0x04000505
        Type#28949 _inited; // 0x04000506
        Type#28951 _destroyed; // 0x04000507
        Type#35652 _stateObserver; // 0x04000508
        UnityEngine.MonoBehaviour Navigation.IActivatableNavigation.Mono { get; } // 0x1700010A
        Navigation.NavigationMap ParallelGlobalMap { get; } // 0x1700010B
        System.Boolean IgnoreActivateClosest { get; set; } // 0x1700010C
        System.Int32 NavigationOrder { get; } // 0x1700010D
        System.Boolean IsActive { get; } // 0x1700010E
        System.Boolean IsParallelActivateMode { get; } // 0x1700010F
        Navigation.InputProvider InputProvider { get; } // 0x17000110
        event Type#6501 Destroyed; // 0x14000025
        event Type#6222 ActivityChanged; // 0x14000026
        event Type#6570 InputTypeChanged; // 0x14000027
        private virtual UnityEngine.MonoBehaviour Navigation.IActivatableNavigation.get_Mono(); // 0x06000819
        private virtual Navigation.NavigationMap Navigation.IActivatableNavigation.GetNavMap(); // 0x0600081A
        public Navigation.NavigationMap get_ParallelGlobalMap(); // 0x0600081B
        public System.Boolean get_IgnoreActivateClosest(); // 0x0600081C
        public System.Void set_IgnoreActivateClosest(System.Boolean value); // 0x0600081D
        public virtual System.Int32 get_NavigationOrder(); // 0x0600081E
        public virtual System.Void add_Destroyed(Type#6501 value); // 0x0600081F
        public virtual System.Void remove_Destroyed(Type#6501 value); // 0x06000820
        public virtual System.Void add_ActivityChanged(Type#6222 value); // 0x06000821
        public virtual System.Void remove_ActivityChanged(Type#6222 value); // 0x06000822
        public System.Void add_InputTypeChanged(Type#6570 value); // 0x06000823
        public System.Void remove_InputTypeChanged(Type#6570 value); // 0x06000824
        public virtual System.Boolean get_IsActive(); // 0x06000825
        public virtual System.Boolean get_IsParallelActivateMode(); // 0x06000826
        public Navigation.InputProvider get_InputProvider(); // 0x06000827
        private System.Collections.IEnumerator Start(); // 0x06000828
        private System.Void OnDestroy(); // 0x06000829
        protected virtual System.Void Initialize(); // 0x0600082A
        private System.Void InitializeElements(Type#26509 elements); // 0x0600082B
        private System.Void OnStateInputChange(Navigation.InputType type); // 0x0600082C
        private System.Void OnStateChanged(Navigation.State state); // 0x0600082D
        public System.Void SetElementOnTopOfActivationHierarchy(Navigation.NavigationElement element); // 0x0600082E
        public virtual System.Void SetActive(); // 0x0600082F
        public virtual System.Void SetNotActive(); // 0x06000830
        public System.Void AddElements(Type#26509 elements); // 0x06000831
        private System.Void ClearElement(Navigation.NavigationElement element); // 0x06000832
        public System.Void RemoveElements(Type#18097 elementsToRemove); // 0x06000833
        private Navigation.NavigationElement FindElement(Type#10610 predicate); // 0x06000834
        public Navigation.NavigationElement GetFirstValidElement(); // 0x06000835
        public Navigation.NavigationElement GetActiveElement(Order order); // 0x06000836
        private Navigation.NavigationElement GetActiveElementInHierarchy(Order order); // 0x06000837
        public Navigation.NavigationElement GetFirstValidAndInteractableElement(); // 0x06000838
        protected System.Void SwitchActiveElement(Navigation.NavigationElement element); // 0x06000839
        public System.Boolean TrySwitchToFirstValidElement(); // 0x0600083A
        public System.Void RemoveAllEleventsWithoutActive(Navigation.NavigationElement main); // 0x0600083B
        public System.Boolean TrySwitchToFirstInteractableElement(); // 0x0600083C
        public System.Boolean TrySwitchToElement(System.String elementName, System.Boolean forbidSwitchNonInteractable); // 0x0600083D
        public System.Boolean TrySwitchToElement(System.Boolean forbidSwitchNonInteractable, Type#26378 elementsIndices); // 0x0600083E
        public System.Boolean TrySwitchToElement(Navigation.NavigationElement element); // 0x0600083F
        public virtual System.Boolean IsValid(); // 0x06000840
        public System.Void NavigateHome(); // 0x06000841
        public System.Void NavigatePlayerProfile(); // 0x06000842
        public virtual System.Boolean CanActivateWithOrder(System.Int32 targetOrder); // 0x06000843
        public System.Boolean SwitchToNavigationMap(Navigation.NavigationMap next); // 0x06000844
        public System.Void AddLinks(System.Boolean needInitializeLink, Type#26512 links); // 0x06000845
        public System.Void RemoveLink(ActionType actionType); // 0x06000846
        public System.Void EnableLinks(Navigation.InputEventType inputEventType); // 0x06000847
        public System.Void EnableLinks(ActionType actionType); // 0x06000848
        public System.Void DisableLinks(Navigation.InputEventType inputEventType); // 0x06000849
        public System.Void DisableLinks(ActionType actionType); // 0x0600084A
        public System.Boolean SwitchToNavigationMap(System.String mapName, Type#24739 map); // 0x0600084B
        public System.Void TrySwitchToOther(Navigation.Direction inDirection, System.Boolean fromElementWithHierarchy); // 0x0600084C
        public System.Void ActivateClosestElementTo(UnityEngine.Vector2 position); // 0x0600084D
        public UnityEngine.Vector2 CalculateElementsSummaryPosition(); // 0x0600084E
        public System.Boolean TryToApplySavedData(SavedData data); // 0x0600084F
        public SavedData GetSaveData(); // 0x06000850
        private Type#21542 GetActiveHierarchyIndices(); // 0x06000851
        public System.Void .ctor(); // 0x06000852
        private System.Boolean <GetActiveElement>b__55_0(Navigation.NavigationElement navElement); // 0x06000853

        // Token: 0x02000177 | TypeDefIndex: 373
        public enum Order
        {
            Type#38121 value__; // 0x04000509
            Type#55144 First; // 0x0400050A
            Type#55144 Last; // 0x0400050B
        }

        // Token: 0x02000178 | TypeDefIndex: 374
        public class SavedData
        {
            Type#45734 Name; // 0x0400050C
            Type#21545 SelectedInHierarchy; // 0x0400050D
            Type#40722 <Map>k__BackingField; // 0x0400050E
            System.Boolean MapWasDestroyed { get; } // 0x17000111
            Navigation.NavigationMap Map { get; set; } // 0x17000112
            public System.Boolean get_MapWasDestroyed(); // 0x06000854
            public Navigation.NavigationMap get_Map(); // 0x06000855
            private System.Void set_Map(Navigation.NavigationMap value); // 0x06000856
            public System.Void .ctor(System.String name, Type#21542 selectedElementHierarchyIndices, Navigation.NavigationMap mapReference); // 0x06000857
        }

        // Token: 0x02000179 | TypeDefIndex: 375
        private sealed class <>c
        {
            Type#55138 <>9; // 0x0400050F
            Type#10611 <>9__43_0; // 0x04000510
            Type#10611 <>9__50_0; // 0x04000511
            Type#10611 <>9__54_0; // 0x04000512
            Type#10611 <>9__57_0; // 0x04000513
            Type#21340 <>9__78_0; // 0x04000514
            Type#21340 <>9__78_1; // 0x04000515
            Type#21340 <>9__82_0; // 0x04000516
            private static System.Void .cctor(); // 0x06000858
            public System.Void .ctor(); // 0x06000859
            internal System.Boolean <Initialize>b__43_0(Navigation.NavigationElement x); // 0x0600085A
            internal System.Boolean <AddElements>b__50_0(Navigation.NavigationElement x); // 0x0600085B
            internal System.Boolean <GetFirstValidElement>b__54_0(Navigation.NavigationElement x); // 0x0600085C
            internal System.Boolean <GetFirstValidAndInteractableElement>b__57_0(Navigation.NavigationElement x); // 0x0600085D
            internal System.Boolean <ActivateClosestElementTo>b__78_0(Navigation.NavigationElement x); // 0x0600085E
            internal System.Boolean <ActivateClosestElementTo>b__78_1(Navigation.NavigationElement x); // 0x0600085F
            internal System.Boolean <GetActiveHierarchyIndices>b__82_0(Navigation.NavigationElement x); // 0x06000860
        }

        // Token: 0x0200017A | TypeDefIndex: 376
        private sealed class <>c__DisplayClass62_0
        {
            Type#45727 elementName; // 0x04000517
            public System.Void .ctor(); // 0x06000861
            internal System.Boolean <TrySwitchToElement>b__0(Navigation.NavigationElement x); // 0x06000862
        }

        // Token: 0x0200017B | TypeDefIndex: 377
        private sealed class <Start>d__41 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000518
            Type#41085 <>2__current; // 0x04000519
            Type#40723 <>4__this; // 0x0400051A
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000113
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000114
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000863
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000864
            private virtual System.Boolean MoveNext(); // 0x06000865
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000866
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000867
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000868
        }
    }

    // Token: 0x0200017C | TypeDefIndex: 381
    public class NavigationOnDynamicGrid : UnityEngine.MonoBehaviour
    {
        Type#26503 _inputKeys; // 0x0400051B
        Type#37830 _avaliableForInput; // 0x0400051C
        Type#40722 _map; // 0x0400051D
        Type#34522 _grid; // 0x0400051E
        Type#37959 _inputProvider; // 0x0400051F
        Type#32171 _staticElementsLinks; // 0x04000520
        Type#26113 _tryToSwitchNavmapOnMargins; // 0x04000521
        Type#28949 _fromElementInHierarchy; // 0x04000522
        Type#28949 _addElemsToNavmap; // 0x04000523
        Type#28949 _canJumpHigherRowOnRightStick; // 0x04000524
        Type#28949 _allowNonInteractable; // 0x04000525
        Type#28949 _moveLinksDuplicationOverwriting; // 0x04000526
        Type#38101 _gridColumnCount; // 0x04000527
        Type#18098 _trackedElements; // 0x04000528
        Type#30757 _current; // 0x04000529
        private System.Void Start(); // 0x06000869
        public System.Void BuildGrid(Type#38122 delay); // 0x0600086A
        private System.Void ActivateFirstValideElement(System.Boolean isActive); // 0x0600086B
        private System.Collections.IEnumerator CoroutineFindElements(Type#38122 delay); // 0x0600086C
        private System.Boolean FindElements(); // 0x0600086D
        private System.Void SetCommonMarginalLinks(Type#26509 elements); // 0x0600086E
        private System.Void SetMoveLinks(Type#26509 elements); // 0x0600086F
        private System.Void AddMoveLinkToElement(Navigation.NavigationElement elementFrom, Navigation.NavigationElement elementTo, Navigation.Direction direction); // 0x06000870
        private Navigation.NavigationElement GetGridArrayElementInDirection(Type#26509 array, System.Int32 sourceElementIndex, Navigation.Direction direction, System.Int32 columnCount); // 0x06000871
        private System.Void AddLinksToStaticElements(Type#26509 elements); // 0x06000872
        private Type#18097 GetMarginalElements(Type#26509 elements, Navigation.Direction margin); // 0x06000873
        private Type#18097 GetColumn(Type#26509 elements, System.Int32 columnIndex); // 0x06000874
        private Type#18097 GetRow(Type#26509 elements, System.Int32 rowIndex); // 0x06000875
        private System.Void OnDestroy(); // 0x06000876
        public System.Void .ctor(); // 0x06000877

        // Token: 0x0200017D | TypeDefIndex: 379
        private sealed class <>c
        {
            Type#55156 <>9; // 0x0400052A
            Type#10611 <>9__19_0; // 0x0400052B
            private static System.Void .cctor(); // 0x06000878
            public System.Void .ctor(); // 0x06000879
            internal System.Boolean <FindElements>b__19_0(Navigation.NavigationElement e); // 0x0600087A
        }

        // Token: 0x0200017E | TypeDefIndex: 380
        private sealed class <CoroutineFindElements>d__18 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400052C
            Type#41085 <>2__current; // 0x0400052D
            Type#38105 delay; // 0x0400052E
            Type#40735 <>4__this; // 0x0400052F
            Type#49411 <wait>5__2; // 0x04000530
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000115
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000116
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600087B
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600087C
            private virtual System.Boolean MoveNext(); // 0x0600087D
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600087E
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600087F
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000880
        }
    }

    // Token: 0x0200017F | TypeDefIndex: 382
    public class DynamicElementToStaticLinkingDictionary : Type#21959
    {
        public System.Void .ctor(); // 0x06000881
    }

    // Token: 0x02000180 | TypeDefIndex: 383
    public enum MoveLinkInput
    {
        Type#38121 value__; // 0x04000531
        Type#40455 LSS; // 0x04000532
        Type#40455 DPad; // 0x04000533
        Type#40455 RSS; // 0x04000534
    }

    // Token: 0x02000181 | TypeDefIndex: 384
    public class NavigationUtils
    {
        public static Navigation.Direction VectorToDirection(UnityEngine.Vector2 vector); // 0x06000882
        public static Navigation.InputEventType DirectionToInputEventType(Navigation.Direction direction, Navigation.MoveLinkInput moveLinkInput); // 0x06000883
        public static Navigation.Direction OppositeDirection(Navigation.Direction direction); // 0x06000884
        public static Type#979 GetClosestToPoint(Type#17478 elements, UnityEngine.Vector3 point); // 0x06000885
        public static Type#17479 GetComponentsInFirstGeneration(UnityEngine.Transform parent); // 0x06000886
        public static System.Void LogEnumerable(Type#11937 list, System.String head, Type#10019 elemStr); // 0x06000887
        public static System.Void LogEnumerable(Type#11936 list, System.String head); // 0x06000888
        public static System.Void InitCommonListNavigation(Type#26509 navElements, Navigation.NavigationMap navMap, Type#40706 topElement, Type#40706 bottomElement, Type#28971 switchToTopPanel); // 0x06000889
        public System.Void .ctor(); // 0x0600088A
    }

    // Token: 0x02000182 | TypeDefIndex: 385
    public enum Axis
    {
        Type#38121 value__; // 0x04000535
        Type#28409 Vertical; // 0x04000536
        Type#28409 Horizontal; // 0x04000537
    }

    // Token: 0x02000183 | TypeDefIndex: 386
    public enum Direction
    {
        Type#38121 value__; // 0x04000538
        Type#31919 Up; // 0x04000539
        Type#31919 Down; // 0x0400053A
        Type#31919 Left; // 0x0400053B
        Type#31919 Right; // 0x0400053C
    }

    // Token: 0x02000184 | TypeDefIndex: 387
    public class DirectionalController
    {
        Type#27433 _upAction; // 0x0400053D
        Type#27433 _downAction; // 0x0400053E
        Type#27433 _leftAction; // 0x0400053F
        Type#27433 _rightAction; // 0x04000540
        Type#44806 _axisBorder; // 0x04000541
        Type#44806 _moveDelay; // 0x04000542
        Type#44806 _curentSecondDelayUp; // 0x04000543
        Type#44806 _curentSecondDelayDown; // 0x04000544
        Type#44806 _curentSecondDelayLeft; // 0x04000545
        Type#44806 _curentSecondDelayRight; // 0x04000546
        Type#9934 _axisVertical; // 0x04000547
        Type#9934 _axisHorizontal; // 0x04000548
        public System.Void .ctor(Type#9933 axisVertical, Type#9933 axisHorizontal, System.Action upAction, System.Action downAction, System.Action leftAction, System.Action rightAction, System.Single axisBorder, Type#44821 moveDelay); // 0x0600088B
        public System.Void CheckInput(); // 0x0600088C
        private System.Void CheckVertical(System.Single axisVertical); // 0x0600088D
        private System.Void CheckHorizontal(System.Single axisHorizontal); // 0x0600088E
    }

    // Token: 0x02000185 | TypeDefIndex: 388
    public interface IInputAnalitics
    {
        System.Void SendActivateGamepadAnaliticsMassage(); // 0x0600088F
        System.Void SendUsedGamepadAnaliticsMassage(); // 0x06000890
        System.Void CancelUsedGamepadAnaliticsMassage(); // 0x06000891
    }

    // Token: 0x02000186 | TypeDefIndex: 390
    public class InputAnalitics : Navigation.IInputAnalitics
    {
        Type#45744 _firstSetGamepadInputKey; // 0x04000549
        Type#45744 _firstCheckGamepadUsedKey; // 0x0400054A
        Type#44822 _gamepadUsedAnaliticsTime; // 0x0400054B
        Type#35461 _context; // 0x0400054C
        Type#35486 _coroutineManager; // 0x0400054D
        Type#30757 _analiticsSendMessageCoroutine; // 0x0400054E
        public System.Void .ctor(BusinessTour.IContext context); // 0x06000892
        public virtual System.Void SendActivateGamepadAnaliticsMassage(); // 0x06000893
        public virtual System.Void SendUsedGamepadAnaliticsMassage(); // 0x06000894
        public virtual System.Void CancelUsedGamepadAnaliticsMassage(); // 0x06000895
        private System.Collections.IEnumerator GamepadUsedTimer(System.Single time); // 0x06000896

        // Token: 0x02000187 | TypeDefIndex: 389
        private sealed class <GamepadUsedTimer>d__10 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400054F
            Type#41085 <>2__current; // 0x04000550
            Type#44809 time; // 0x04000551
            Type#37824 <>4__this; // 0x04000552
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000117
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000118
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000897
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000898
            private virtual System.Boolean MoveNext(); // 0x06000899
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600089A
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600089B
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600089C
        }
    }

    // Token: 0x02000188 | TypeDefIndex: 391
    public static class InputAnaliticsCreator
    {
        public static Navigation.IInputAnalitics Create(BusinessTour.IContext context); // 0x0600089D
    }

    // Token: 0x02000189 | TypeDefIndex: 392
    public interface IInputModule
    {
        Navigation.InputType CurrentInput { get; } // 0x17000119
        PlayersInputAssociation PlayersInputAssociation { get; } // 0x1700011A
        BusinessTour.InputSystem.IKeysController Keys { get; } // 0x1700011B
        BusinessTour.InputSystem.IPointerController Pointer { get; } // 0x1700011C
        event Type#6570 StateChangeEvent; // 0x14000028
        event System.Action GamepadConnectedCountChangeEvent; // 0x14000029
        System.Void add_StateChangeEvent(Type#6570 value); // 0x0600089E
        System.Void remove_StateChangeEvent(Type#6570 value); // 0x0600089F
        System.Void add_GamepadConnectedCountChangeEvent(System.Action value); // 0x060008A0
        System.Void remove_GamepadConnectedCountChangeEvent(System.Action value); // 0x060008A1
        Navigation.InputType get_CurrentInput(); // 0x060008A2
        System.Boolean IsStandartInput(); // 0x060008A3
        System.Boolean StandartSelectButtonPressed(); // 0x060008A4
        System.Boolean WestButtonPressed(); // 0x060008A5
        System.Boolean RightStickButtonPressed(); // 0x060008A6
        System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x060008A7
        System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x060008A8
        System.Boolean TrySetStandartInput(); // 0x060008A9
        System.Boolean TrySetGamepadInput(System.Int32 slot); // 0x060008AA
        System.Void SetEnable(System.Boolean state); // 0x060008AB
        System.Void AssociateMasterPlayerWithGamepad(System.Int32 gamepadIndex); // 0x060008AC
        System.Void AssociatePlayerWithGamepad(System.Int32 playerIndex, System.Int32 gamepadIndex); // 0x060008AD
        System.Void ShowNativeControllersSettings(); // 0x060008AE
        Type#26072 GetControllersInfos(); // 0x060008AF
        System.Int32 GetControllersCount(); // 0x060008B0
        System.Int32 GetMainControllerIndex(); // 0x060008B1
        System.Int32 GetMainControllerSlot(); // 0x060008B2
        PlayersInputAssociation get_PlayersInputAssociation(); // 0x060008B3
        System.Boolean SecondaryGamepadStandartSelectButtonPressed(Type#24658 gamepadSlotId); // 0x060008B4
        BusinessTour.InputSystem.IKeysController get_Keys(); // 0x060008B5
        BusinessTour.InputSystem.IPointerController get_Pointer(); // 0x060008B6
    }

    // Token: 0x0200018A | TypeDefIndex: 393
    public interface IInputScheme
    {
        System.Boolean StandartSelectButtonPressed(); // 0x060008B7
        System.Boolean SouthButtonPressed(); // 0x060008B8
        System.Boolean EastButtonPressed(); // 0x060008B9
        System.Boolean WestButtonPressed(); // 0x060008BA
        System.Boolean NorthButtonPressed(); // 0x060008BB
        System.Boolean SouthButtonPressing(); // 0x060008BC
        System.Boolean EastButtonPressing(); // 0x060008BD
        System.Boolean WestButtonPressing(); // 0x060008BE
        System.Boolean NorthButtonPressing(); // 0x060008BF
        System.Boolean LeftBumperPressed(); // 0x060008C0
        System.Boolean RightBumperPressed(); // 0x060008C1
        System.Boolean StartButtonPressed(); // 0x060008C2
        System.Boolean BackButtonPressed(); // 0x060008C3
        System.Boolean LeftStickButtonPressed(); // 0x060008C4
        System.Boolean RightStickButtonPressed(); // 0x060008C5
        System.Single LeftStickVertical(); // 0x060008C6
        System.Single LeftStickHorizontal(); // 0x060008C7
        System.Single RightStickVertical(); // 0x060008C8
        System.Single RightStickHorizontal(); // 0x060008C9
        System.Boolean DPadLeft(); // 0x060008CA
        System.Boolean DPadRight(); // 0x060008CB
        System.Boolean DPadUp(); // 0x060008CC
        System.Boolean DPadDown(); // 0x060008CD
        System.Single DPadVertical(); // 0x060008CE
        System.Single DPadHorizontal(); // 0x060008CF
        System.Boolean LeftTriggerPressed(); // 0x060008D0
        System.Boolean RightTriggerPressed(); // 0x060008D1
        System.Boolean LeftTriggerIsPressing(); // 0x060008D2
        System.Boolean RightTriggerIsPressing(); // 0x060008D3
        System.Boolean LeftTriggerPressedAlternative(); // 0x060008D4
        System.Boolean RightTriggerPressedAlternative(); // 0x060008D5
    }

    // Token: 0x0200018B | TypeDefIndex: 394
    public enum InputEventType
    {
        Type#38121 value__; // 0x04000553
        Type#37909 SouthButtonPressed; // 0x04000554
        Type#37909 EastButtonPressed; // 0x04000555
        Type#37909 WestButtonPressed; // 0x04000556
        Type#37909 NorthButtonPressed; // 0x04000557
        Type#37909 DirectionalPadUp; // 0x04000558
        Type#37909 DirectionalPadDown; // 0x04000559
        Type#37909 DirectionalPadLeft; // 0x0400055A
        Type#37909 DirectionalPadRight; // 0x0400055B
        Type#37909 LeftBumperPressed; // 0x0400055C
        Type#37909 RightBumperPressed; // 0x0400055D
        Type#37909 LeftTriggerDown; // 0x0400055E
        Type#37909 RightTriggerDown; // 0x0400055F
        Type#37909 StartButtonPressed; // 0x04000560
        Type#37909 BackButtonPressed; // 0x04000561
        Type#37909 LeftStepStickUp; // 0x04000562
        Type#37909 LeftStepStickDown; // 0x04000563
        Type#37909 LeftStepStickLeft; // 0x04000564
        Type#37909 LeftStepStickRight; // 0x04000565
        Type#37909 RightStepStickUp; // 0x04000566
        Type#37909 RightStepStickDown; // 0x04000567
        Type#37909 RightStepStickLeft; // 0x04000568
        Type#37909 RightStepStickRight; // 0x04000569
        Type#37909 LeftStickUp; // 0x0400056A
        Type#37909 LeftStickDown; // 0x0400056B
        Type#37909 LeftStickLeft; // 0x0400056C
        Type#37909 LeftStickRight; // 0x0400056D
        Type#37909 RightStickUp; // 0x0400056E
        Type#37909 RightStickDown; // 0x0400056F
        Type#37909 RightStickLeft; // 0x04000570
        Type#37909 RightStickRight; // 0x04000571
        Type#37909 LeftStickButtonPressed; // 0x04000572
        Type#37909 RightStickButtonPressed; // 0x04000573
        Type#37909 DpadUpContinuous; // 0x04000574
        Type#37909 DpadDownContinuous; // 0x04000575
        Type#37909 DpadLeftContinuous; // 0x04000576
        Type#37909 DpadRightContinuous; // 0x04000577
        Type#37909 LeftTriggerPressing; // 0x04000578
        Type#37909 RightTriggerPressing; // 0x04000579
        Type#37909 LeftTriggerPressedJoyconZL; // 0x0400057A
        Type#37909 RightTriggerPressedJoyconZR; // 0x0400057B
        Type#37909 SouthButtonPressing; // 0x0400057C
        Type#37909 EastButtonPressing; // 0x0400057D
        Type#37909 WestButtonPressing; // 0x0400057E
        Type#37909 NorthButtonPressing; // 0x0400057F
    }

    // Token: 0x0200018C | TypeDefIndex: 398
    public sealed class InputModule : UnityEngine.EventSystems.BaseInputModule, Navigation.IInputModule
    {
        Type#6571 StateChangeEvent; // 0x04000580
        Type#27433 GamepadConnectedCountChangeEvent; // 0x04000581
        Type#28949 _isEnable; // 0x04000582
        Type#36447 _nativeInput; // 0x04000583
        Type#45442 _standartInput; // 0x04000584
        Type#37911 _inputEventsInvoker; // 0x04000585
        Type#33963 _gameplayEvents; // 0x04000586
        Type#37929 _inputHelpHintManager; // 0x04000587
        Type#37823 _inputAnalitics; // 0x04000588
        Type#42216 _playerInputDataSaver; // 0x04000589
        Type#28949 _isAutomaticInputChangeNeeded; // 0x0400058A
        Type#42296 <PlayersInputAssociation>k__BackingField; // 0x0400058B
        Type#36187 <Keys>k__BackingField; // 0x0400058C
        Type#36734 <Pointer>k__BackingField; // 0x0400058D
        Type#37991 <CurrentInput>k__BackingField; // 0x0400058E
        PlayersInputAssociation PlayersInputAssociation { get; set; } // 0x1700011D
        BusinessTour.InputSystem.IKeysController Keys { get; set; } // 0x1700011E
        BusinessTour.InputSystem.IPointerController Pointer { get; set; } // 0x1700011F
        Navigation.InputType CurrentInput { get; set; } // 0x17000120
        event Type#6570 StateChangeEvent; // 0x1400002A
        event System.Action GamepadConnectedCountChangeEvent; // 0x1400002B
        public virtual System.Void add_StateChangeEvent(Type#6570 value); // 0x060008D6
        public virtual System.Void remove_StateChangeEvent(Type#6570 value); // 0x060008D7
        public virtual System.Void add_GamepadConnectedCountChangeEvent(System.Action value); // 0x060008D8
        public virtual System.Void remove_GamepadConnectedCountChangeEvent(System.Action value); // 0x060008D9
        public virtual PlayersInputAssociation get_PlayersInputAssociation(); // 0x060008DA
        private System.Void set_PlayersInputAssociation(PlayersInputAssociation value); // 0x060008DB
        public virtual BusinessTour.InputSystem.IKeysController get_Keys(); // 0x060008DC
        private System.Void set_Keys(BusinessTour.InputSystem.IKeysController value); // 0x060008DD
        public virtual BusinessTour.InputSystem.IPointerController get_Pointer(); // 0x060008DE
        private System.Void set_Pointer(BusinessTour.InputSystem.IPointerController value); // 0x060008DF
        public virtual Navigation.InputType get_CurrentInput(); // 0x060008E0
        private System.Void set_CurrentInput(Navigation.InputType value); // 0x060008E1
        public virtual System.Boolean IsStandartInput(); // 0x060008E2
        public virtual Type#26072 GetControllersInfos(); // 0x060008E3
        public virtual System.Int32 GetControllersCount(); // 0x060008E4
        public virtual System.Int32 GetMainControllerIndex(); // 0x060008E5
        public virtual System.Int32 GetMainControllerSlot(); // 0x060008E6
        public virtual System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x060008E7
        public virtual System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x060008E8
        public virtual System.Void AssociateMasterPlayerWithGamepad(System.Int32 gamepadIndex); // 0x060008E9
        public virtual System.Void AssociatePlayerWithGamepad(System.Int32 playerIndex, System.Int32 gamepadIndex); // 0x060008EA
        public virtual System.Boolean StandartSelectButtonPressed(); // 0x060008EB
        public virtual System.Boolean WestButtonPressed(); // 0x060008EC
        public virtual System.Boolean RightStickButtonPressed(); // 0x060008ED
        public System.Boolean WasMouseButtonPressed(); // 0x060008EE
        public virtual System.Boolean SecondaryGamepadStandartSelectButtonPressed(Type#24658 gamepadSlotId); // 0x060008EF
        public System.Void Initialize(BusinessTour.Services services); // 0x060008F0
        public virtual System.Void SetEnable(System.Boolean state); // 0x060008F1
        public virtual System.Boolean TrySetStandartInput(); // 0x060008F2
        public virtual System.Boolean TrySetGamepadInput(Type#38122 slot); // 0x060008F3
        public virtual System.Void ShowNativeControllersSettings(); // 0x060008F4
        public virtual System.Void Process(); // 0x060008F5
        public virtual System.Boolean ShouldActivateModule(); // 0x060008F6
        public System.Void Update(); // 0x060008F7
        private System.Void AutomaticalySwitchInputType(); // 0x060008F8
        private System.Void InitializeStandartInput(); // 0x060008F9
        private System.Void InitializeGamepadInput(BusinessTour.IContext context); // 0x060008FA
        private System.Collections.IEnumerator LogControllers(); // 0x060008FB
        private System.Void OnNativeInput_InputConnectionChanged(System.Int32 index, System.Boolean connected); // 0x060008FC
        private System.Void LoadInputType(); // 0x060008FD
        private System.Void SetMasterToStandartInput(); // 0x060008FE
        private System.Void ChooseMasterGamepad(); // 0x060008FF
        private Navigation.InputType GetGamepadInputType(); // 0x06000900
        private System.Boolean CheckGamepadConnected(); // 0x06000901
        private System.Void SetStandartInputComponentsState(System.Boolean state); // 0x06000902
        private System.Boolean SendUpdateEventToSelectedObject(); // 0x06000903
        private System.Boolean ShouldIgnoreEventsOnNoFocus(); // 0x06000904
        public System.Void .ctor(); // 0x06000905

        // Token: 0x0200018D | TypeDefIndex: 395
        private sealed class <>c
        {
            Type#54201 <>9; // 0x0400058F
            Type#10390 <>9__33_0; // 0x04000590
            Type#21322 <>9__60_0; // 0x04000591
            private static System.Void .cctor(); // 0x06000906
            public System.Void .ctor(); // 0x06000907
            internal System.Boolean <GetControllersCount>b__33_0(ControllerInfo x); // 0x06000908
            internal System.Boolean <ChooseMasterGamepad>b__60_0(ControllerInfo x); // 0x06000909
        }

        // Token: 0x0200018E | TypeDefIndex: 396
        private sealed class <>c__DisplayClass45_0
        {
            Type#44580 services; // 0x04000592
            public System.Void .ctor(); // 0x0600090A
            internal UnityEngine.Camera <Initialize>b__0(); // 0x0600090B
        }

        // Token: 0x0200018F | TypeDefIndex: 397
        private sealed class <LogControllers>d__56 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000593
            Type#41085 <>2__current; // 0x04000594
            Type#37951 <>4__this; // 0x04000595
            Type#44806 <time>5__2; // 0x04000596
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000121
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000122
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600090C
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600090D
            private virtual System.Boolean MoveNext(); // 0x0600090E
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600090F
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000910
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000911
        }
    }

    // Token: 0x02000190 | TypeDefIndex: 399
    public enum InputType
    {
        Type#38121 value__; // 0x04000597
        Type#37992 Standart; // 0x04000598
        Type#37992 Gamepad; // 0x04000599
        Type#37992 PlaystationController; // 0x0400059A
    }

    // Token: 0x02000191 | TypeDefIndex: 400
    public class InputProvider : UnityEngine.ScriptableObject
    {
        Type#36076 <InputModule>k__BackingField; // 0x0400059B
        Type#37406 <LayersNavigationController>k__BackingField; // 0x0400059C
        Type#40695 _board; // 0x0400059D
        Navigation.IInputModule InputModule { get; set; } // 0x17000123
        IUILayersNavigationController LayersNavigationController { get; set; } // 0x17000124
        Navigation.NavigationBoard CurrentBoard { get; } // 0x17000125
        System.Boolean CurentNavigationBoardIsActive { get; } // 0x17000126
        public Navigation.IInputModule get_InputModule(); // 0x06000912
        private System.Void set_InputModule(Navigation.IInputModule value); // 0x06000913
        public IUILayersNavigationController get_LayersNavigationController(); // 0x06000914
        private System.Void set_LayersNavigationController(IUILayersNavigationController value); // 0x06000915
        public Navigation.NavigationBoard get_CurrentBoard(); // 0x06000916
        public System.Void InitializeInputModule(Navigation.IInputModule inputModule); // 0x06000917
        public System.Void InitializeLayersNavigationController(IUILayersNavigationController layersNavigationController); // 0x06000918
        public System.Boolean get_CurentNavigationBoardIsActive(); // 0x06000919
        public System.Void SetCurentNavigationBoard(Navigation.NavigationBoard board); // 0x0600091A
        public UnityEngine.Vector2 GetGamepadCursorPosition(); // 0x0600091B
        public System.Void MoveNextCursorPosition(); // 0x0600091C
        public System.Int32 GetCurentTileCursorId(); // 0x0600091D
        public System.Void .ctor(); // 0x0600091E
    }

    // Token: 0x02000192 | TypeDefIndex: 401
    public class NullInputAnalitics : Navigation.IInputAnalitics
    {
        public virtual System.Void CancelUsedGamepadAnaliticsMassage(); // 0x0600091F
        public virtual System.Void SendActivateGamepadAnaliticsMassage(); // 0x06000920
        public virtual System.Void SendUsedGamepadAnaliticsMassage(); // 0x06000921
        public System.Void .ctor(); // 0x06000922
    }

    // Token: 0x02000193 | TypeDefIndex: 402
    public class PlayerInputDataSaver
    {
        Type#45744 _inputTypeKey; // 0x0400059E
        public System.Void SaveInputType(Navigation.InputType currentInput); // 0x06000923
        public System.String LoadInputType(); // 0x06000924
        public System.Void .ctor(); // 0x06000925
    }

    // Token: 0x02000194 | TypeDefIndex: 403
    public class TriggerController : UnityEngine.MonoBehaviour
    {
        Type#45723 _axisName; // 0x0400059F
        Type#27433 _action; // 0x040005A0
        Type#44806 _moveDelay; // 0x040005A1
        Type#44806 _axisBorder; // 0x040005A2
        Type#44806 _curentSecondDelayUp; // 0x040005A3
        Type#9934 _axis; // 0x040005A4
        public System.Void .ctor(Type#9933 axis, System.Action action, System.Single axisBorder, Type#44821 moveDelay); // 0x06000926
        public System.Void CheckInput(); // 0x06000927
        private System.Void CheckAxis(System.Single axisVertical); // 0x06000928
    }

    // Token: 0x02000195 | TypeDefIndex: 404
    public sealed class MoveLinkHint : UnityEngine.MonoBehaviour
    {
        Type#26362 _hints; // 0x040005A5
        public System.Void Show(System.Boolean isVisible); // 0x06000929
        public System.Void .ctor(); // 0x0600092A
    }

}