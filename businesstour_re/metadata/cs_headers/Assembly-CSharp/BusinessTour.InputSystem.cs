// Assembly: Assembly-CSharp.dll

namespace BusinessTour.InputSystem
{
    // Token: 0x02001532 | TypeDefIndex: 5425
    public class DebugKeys
    {
        Type#36183 <Cheats>k__BackingField; // 0x040043B3
        BusinessTour.InputSystem.IKeyController Cheats { get; } // 0x1700239C
        public BusinessTour.InputSystem.IKeyController get_Cheats(); // 0x06008B1D
        public System.Void .ctor(DebugActions input); // 0x06008B1E
    }

    // Token: 0x02001533 | TypeDefIndex: 5426
    public class GlobalKeys
    {
        Type#36183 <Back>k__BackingField; // 0x040043B4
        BusinessTour.InputSystem.IKeyController Back { get; } // 0x1700239D
        public BusinessTour.InputSystem.IKeyController get_Back(); // 0x06008B1F
        public System.Void .ctor(GlobalActions input); // 0x06008B20
    }

    // Token: 0x02001534 | TypeDefIndex: 5427
    public class VoiceChatKeys
    {
        Type#36183 <PushToTalk>k__BackingField; // 0x040043B5
        Type#36183 <Mute>k__BackingField; // 0x040043B6
        BusinessTour.InputSystem.IKeyController PushToTalk { get; } // 0x1700239E
        BusinessTour.InputSystem.IKeyController Mute { get; } // 0x1700239F
        public BusinessTour.InputSystem.IKeyController get_PushToTalk(); // 0x06008B21
        public BusinessTour.InputSystem.IKeyController get_Mute(); // 0x06008B22
        public System.Void .ctor(VoiceChatActions input); // 0x06008B23
    }

    // Token: 0x02001535 | TypeDefIndex: 5428
    public interface IKeyController : System.IDisposable
    {
        Type#16442 Path { get; } // 0x170023A0
        Type#15182 Performed { get; } // 0x170023A1
        Type#15182 Started { get; } // 0x170023A2
        Type#15182 Cancelled { get; } // 0x170023A3
        Type#16442 get_Path(); // 0x06008B24
        Type#15182 get_Performed(); // 0x06008B25
        Type#15182 get_Started(); // 0x06008B26
        Type#15182 get_Cancelled(); // 0x06008B27
        System.Void Enable(); // 0x06008B28
        System.Void Disable(); // 0x06008B29
        System.Void Rebind(System.Action onComplete, System.Action onCanelled); // 0x06008B2A
        System.Void Reset(); // 0x06008B2B
        System.String ToDisplayString(); // 0x06008B2C
    }

    // Token: 0x02001536 | TypeDefIndex: 5429
    public interface IKeysController
    {
        BusinessTour.InputSystem.VoiceChatKeys VoiceChat { get; } // 0x170023A4
        BusinessTour.InputSystem.DebugKeys Debug { get; } // 0x170023A5
        BusinessTour.InputSystem.GlobalKeys Global { get; } // 0x170023A6
        BusinessTour.InputSystem.VoiceChatKeys get_VoiceChat(); // 0x06008B2D
        BusinessTour.InputSystem.DebugKeys get_Debug(); // 0x06008B2E
        BusinessTour.InputSystem.GlobalKeys get_Global(); // 0x06008B2F
        System.Void SaveBindings(); // 0x06008B30
    }

    // Token: 0x02001537 | TypeDefIndex: 5432
    public class KeyController : BusinessTour.InputSystem.IKeyController, System.IDisposable
    {
        Type#18337 _controlsExcluding; // 0x040043B7
        Type#18337 _cancelingThrough; // 0x040043B8
        Type#37788 _action; // 0x040043B9
        Type#21629 _path; // 0x040043BA
        Type#54023 _rebinding; // 0x040043BB
        Type#45723 _currentPath; // 0x040043BC
        UnityEngine.InputSystem.InputBinding Binding { get; } // 0x170023A7
        Type#16442 Path { get; } // 0x170023A8
        Type#15182 Performed { get; } // 0x170023A9
        Type#15182 Started { get; } // 0x170023AA
        Type#15182 Cancelled { get; } // 0x170023AB
        private UnityEngine.InputSystem.InputBinding get_Binding(); // 0x06008B31
        public virtual Type#16442 get_Path(); // 0x06008B32
        public virtual Type#15182 get_Performed(); // 0x06008B33
        public virtual Type#15182 get_Started(); // 0x06008B34
        public virtual Type#15182 get_Cancelled(); // 0x06008B35
        public System.Void .ctor(UnityEngine.InputSystem.InputAction action); // 0x06008B36
        private static UnityEngine.InputSystem.InputControl GetControl(); // 0x06008B37
        public static System.Void SetRebind(RebindActions rebind); // 0x06008B38
        public virtual System.Void Rebind(System.Action onComplete, System.Action onCanelled); // 0x06008B39
        private System.Void RebindCancel(System.Action callback); // 0x06008B3A
        private System.Void RebindComplete(System.Action onCompleted, System.Action onCancelled); // 0x06008B3B
        private System.Boolean HasSameBinding(); // 0x06008B3C
        private System.Void Clear(); // 0x06008B3D
        public virtual System.Void Reset(); // 0x06008B3E
        private System.String GetPath(); // 0x06008B3F
        public virtual System.String ToDisplayString(); // 0x06008B40
        public virtual System.String ToString(); // 0x06008B41
        public virtual System.Void Enable(); // 0x06008B42
        public virtual System.Void Disable(); // 0x06008B43
        public virtual System.Void Dispose(); // 0x06008B44
        private static System.Void .cctor(); // 0x06008B45
        private System.Void <get_Performed>b__11_0(Type#6897 x); // 0x06008B46
        private System.Void <get_Performed>b__11_1(Type#6897 x); // 0x06008B47
        private System.Void <get_Started>b__13_0(Type#6897 x); // 0x06008B48
        private System.Void <get_Started>b__13_1(Type#6897 x); // 0x06008B49
        private System.Void <get_Cancelled>b__15_0(Type#6897 x); // 0x06008B4A
        private System.Void <get_Cancelled>b__15_1(Type#6897 x); // 0x06008B4B
        private System.Void <.ctor>b__16_0(System.String x); // 0x06008B4C

        // Token: 0x02001538 | TypeDefIndex: 5430
        private sealed class <>c
        {
            Type#54433 <>9; // 0x040043BD
            Type#10757 <>9__11_2; // 0x040043BE
            Type#10757 <>9__13_2; // 0x040043BF
            Type#10757 <>9__15_2; // 0x040043C0
            Type#10544 <>9__18_0; // 0x040043C1
            Type#10544 <>9__18_1; // 0x040043C2
            private static System.Void .cctor(); // 0x06008B4D
            public System.Void .ctor(); // 0x06008B4E
            internal UniRx.Unit <get_Performed>b__11_2(CallbackContext x); // 0x06008B4F
            internal UniRx.Unit <get_Started>b__13_2(CallbackContext x); // 0x06008B50
            internal UniRx.Unit <get_Cancelled>b__15_2(CallbackContext x); // 0x06008B51
            internal System.String <SetRebind>b__18_0(UnityEngine.InputSystem.InputBinding x); // 0x06008B52
            internal System.String <SetRebind>b__18_1(UnityEngine.InputSystem.InputBinding x); // 0x06008B53
        }

        // Token: 0x02001539 | TypeDefIndex: 5431
        private sealed class <>c__DisplayClass19_0
        {
            Type#38685 <>4__this; // 0x040043C3
            Type#27436 onComplete; // 0x040043C4
            Type#27436 onCanelled; // 0x040043C5
            public System.Void .ctor(); // 0x06008B54
            internal System.Void <Rebind>b__0(System.String x); // 0x06008B55
            internal System.Void <Rebind>b__1(System.String x); // 0x06008B56
            internal System.Void <Rebind>b__2(RebindingOperation _); // 0x06008B57
            internal System.Void <Rebind>b__3(RebindingOperation _); // 0x06008B58
        }
    }

    // Token: 0x0200153A | TypeDefIndex: 5433
    public class KeysController : BusinessTour.InputSystem.IKeysController, System.IDisposable
    {
        Type#30331 _disposables; // 0x040043C6
        Type#16653 _rebinds; // 0x040043C7
        Type#38727 _input; // 0x040043C8
        Type#28949 _disposed; // 0x040043C9
        Type#49349 <VoiceChat>k__BackingField; // 0x040043CA
        Type#31434 <Debug>k__BackingField; // 0x040043CB
        Type#34325 <Global>k__BackingField; // 0x040043CC
        BusinessTour.InputSystem.VoiceChatKeys VoiceChat { get; } // 0x170023AC
        BusinessTour.InputSystem.DebugKeys Debug { get; } // 0x170023AD
        BusinessTour.InputSystem.GlobalKeys Global { get; } // 0x170023AE
        public virtual BusinessTour.InputSystem.VoiceChatKeys get_VoiceChat(); // 0x06008B59
        public virtual BusinessTour.InputSystem.DebugKeys get_Debug(); // 0x06008B5A
        public virtual BusinessTour.InputSystem.GlobalKeys get_Global(); // 0x06008B5B
        public System.Void .ctor(); // 0x06008B5C
        public virtual System.Void SaveBindings(); // 0x06008B5D
        public virtual System.Void Dispose(); // 0x06008B5E
    }

    // Token: 0x0200153B | TypeDefIndex: 5434
    public interface IPointerController
    {
        UnityEngine.Vector2 PointerPosition { get; } // 0x170023AF
        UnityEngine.Vector2 get_PointerPosition(); // 0x06008B5F
        Type#15185 ObservePointerUp(); // 0x06008B60
        Type#15185 ObservePointerDown(); // 0x06008B61
        Type#15185 ObservePointerTap(); // 0x06008B62
        Type#15185 ObservePointerDoubleTap(); // 0x06008B63
        Type#15185 ObservePointerPosition(); // 0x06008B64
        Type#15185 ObservePointerDrag(); // 0x06008B65
        Type#15185 ObserveUiDrag(); // 0x06008B66
        Type#15185 ObserveWorldDrag(); // 0x06008B67
        Type#15176 ObserveWorldZoom(); // 0x06008B68
        Type#15176 ObserveUiZoom(); // 0x06008B69
        Type#15174 ObserveTapOnObject(); // 0x06008B6A
        Type#15174 ObserveDoubleTapOnObject(); // 0x06008B6B
        Type#15182 ObserveTapOnSelectableUi(); // 0x06008B6C
        Type#15182 ObserveTapOnUI(); // 0x06008B6D
        Type#15182 ObserveDoubleTapOnUI(); // 0x06008B6E
        Type#15182 ObserveTapOnEmpty(); // 0x06008B6F
        Type#15182 ObserveDoubleTapOnEmpty(); // 0x06008B70
        Type#15127 ObserveUiDragOnObject(); // 0x06008B71
        Type#15126 ObserveUiZoomOnObject(); // 0x06008B72
    }

    // Token: 0x0200153C | TypeDefIndex: 5437
    public class PointerController : BusinessTour.InputSystem.IPointerController, System.IDisposable
    {
        Type#32758 _eventSystem; // 0x040043CD
        Type#43224 _screen; // 0x040043CE
        Type#30331 _disposables; // 0x040043CF
        Type#21635 _pointerPosition; // 0x040043D0
        Type#21592 _tapOnObject; // 0x040043D1
        Type#21592 _doubleTapOnObject; // 0x040043D2
        Type#21596 _pointerUp; // 0x040043D3
        Type#21596 _pointerDown; // 0x040043D4
        Type#21596 _pointerTap; // 0x040043D5
        Type#21596 _pointerDoubleTap; // 0x040043D6
        Type#21596 _pointerDrag; // 0x040043D7
        Type#21596 _uiDrag; // 0x040043D8
        Type#21582 _uiDragOnObject; // 0x040043D9
        Type#21596 _worldDrag; // 0x040043DA
        Type#21593 _uiZoom; // 0x040043DB
        Type#21581 _uiZoomOnObject; // 0x040043DC
        Type#21593 _worldZoom; // 0x040043DD
        Type#43102 _tapOnSelectableUi; // 0x040043DE
        Type#43102 _tapOnUI; // 0x040043DF
        Type#43102 _doubleTapOnUI; // 0x040043E0
        Type#43102 _tapOnEmpty; // 0x040043E1
        Type#43102 _doubleTapOnEmpty; // 0x040043E2
        Type#43224 _displayArea; // 0x040043E3
        Type#30757 _zoomDetection; // 0x040043E4
        Type#42373 _input; // 0x040043E5
        Type#55863 _getSceneCamera; // 0x040043E6
        Type#28949 _disposed; // 0x040043E7
        PointerActions Pointer { get; } // 0x170023B0
        TouchActions Touch { get; } // 0x170023B1
        UnityEngine.Vector2 PointerPosition { get; } // 0x170023B2
        private PointerActions get_Pointer(); // 0x06008B73
        private TouchActions get_Touch(); // 0x06008B74
        public virtual UnityEngine.Vector2 get_PointerPosition(); // 0x06008B75
        public System.Void .ctor(UnityEngine.EventSystems.EventSystem eventSystem, GetSceneCameraDelegate getSceneCameraDelegate); // 0x06008B76
        public System.Void Enable(); // 0x06008B77
        public virtual Type#15185 ObservePointerUp(); // 0x06008B78
        public virtual Type#15185 ObservePointerDown(); // 0x06008B79
        public virtual Type#15185 ObservePointerTap(); // 0x06008B7A
        public virtual Type#15185 ObservePointerDoubleTap(); // 0x06008B7B
        public virtual Type#15185 ObservePointerPosition(); // 0x06008B7C
        public virtual Type#15185 ObservePointerDrag(); // 0x06008B7D
        public virtual Type#15185 ObserveUiDrag(); // 0x06008B7E
        public virtual Type#15127 ObserveUiDragOnObject(); // 0x06008B7F
        public virtual Type#15185 ObserveWorldDrag(); // 0x06008B80
        public virtual Type#15176 ObserveWorldZoom(); // 0x06008B81
        public virtual Type#15176 ObserveUiZoom(); // 0x06008B82
        public virtual Type#15126 ObserveUiZoomOnObject(); // 0x06008B83
        public virtual Type#15174 ObserveTapOnObject(); // 0x06008B84
        public virtual Type#15174 ObserveDoubleTapOnObject(); // 0x06008B85
        public virtual Type#15182 ObserveTapOnSelectableUi(); // 0x06008B86
        public virtual Type#15182 ObserveTapOnUI(); // 0x06008B87
        public virtual Type#15182 ObserveDoubleTapOnUI(); // 0x06008B88
        public virtual Type#15182 ObserveTapOnEmpty(); // 0x06008B89
        public virtual Type#15182 ObserveDoubleTapOnEmpty(); // 0x06008B8A
        private System.Void OnTap(CallbackContext obj); // 0x06008B8B
        private System.Void OnDoubleTap(CallbackContext obj); // 0x06008B8C
        private System.Void OnPointerUp(CallbackContext obj); // 0x06008B8D
        private System.Void OnPointerDown(CallbackContext obj); // 0x06008B8E
        private System.Void OnPointerDrag(CallbackContext obj); // 0x06008B8F
        private System.Void OnPointerPosition(CallbackContext obj); // 0x06008B90
        private System.Void OnZoomStarted(CallbackContext obj); // 0x06008B91
        private System.Void OnZoomCanceled(CallbackContext obj); // 0x06008B92
        private System.Collections.IEnumerator DetectZoom(); // 0x06008B93
        private System.Void TriggerZoom(System.Single delta); // 0x06008B94
        private System.Boolean RaycastHitAtObject(Type#24782 hitInfo); // 0x06008B95
        private System.Boolean RaycastHitAtUI(Type#24784 clickedUi); // 0x06008B96
        public virtual System.Void Dispose(); // 0x06008B97

        // Token: 0x0200153D | TypeDefIndex: 5435
        public sealed class GetSceneCameraDelegate : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06008B98
            public virtual UnityEngine.Camera Invoke(); // 0x06008B99
            public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, System.Object object); // 0x06008B9A
            public virtual UnityEngine.Camera EndInvoke(System.IAsyncResult result); // 0x06008B9B
        }

        // Token: 0x0200153E | TypeDefIndex: 5436
        private sealed class <DetectZoom>d__63 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040043E8
            Type#41085 <>2__current; // 0x040043E9
            Type#42354 <>4__this; // 0x040043EA
            Type#49075 <primaryFingerPoint>5__2; // 0x040043EB
            Type#49075 <secondaryFingerPoint>5__3; // 0x040043EC
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170023B3
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170023B4
            public System.Void .ctor(System.Int32 <>1__state); // 0x06008B9C
            private virtual System.Void System.IDisposable.Dispose(); // 0x06008B9D
            private virtual System.Boolean MoveNext(); // 0x06008B9E
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06008B9F
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06008BA0
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06008BA1
        }
    }

}