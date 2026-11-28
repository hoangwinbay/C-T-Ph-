// Assembly: Assembly-CSharp.dll

namespace PatternMasters.Input
{
    // Token: 0x020003A4 | TypeDefIndex: 939
    public class KeysInput : UnityEngine.InputSystem.IInputActionCollection2, UnityEngine.InputSystem.IInputActionCollection, Type#12439, System.Collections.IEnumerable, System.IDisposable
    {
        Type#37796 <asset>k__BackingField; // 0x0400091E
        Type#37800 m_Rebind; // 0x0400091F
        Type#18577 m_RebindActionsCallbackInterfaces; // 0x04000920
        Type#37788 m_Rebind_CancelingThrough; // 0x04000921
        Type#37788 m_Rebind_ControlsExcluding; // 0x04000922
        Type#37800 m_VoiceChat; // 0x04000923
        Type#18578 m_VoiceChatActionsCallbackInterfaces; // 0x04000924
        Type#37788 m_VoiceChat_PushToTalk; // 0x04000925
        Type#37788 m_VoiceChat_Mute; // 0x04000926
        Type#37800 m_Debug; // 0x04000927
        Type#18575 m_DebugActionsCallbackInterfaces; // 0x04000928
        Type#37788 m_Debug_Cheats; // 0x04000929
        Type#37800 m_Global; // 0x0400092A
        Type#18576 m_GlobalActionsCallbackInterfaces; // 0x0400092B
        Type#37788 m_Global_Back; // 0x0400092C
        Type#38101 m_KeyboardSchemeIndex; // 0x0400092D
        Type#38101 m_GamepadSchemeIndex; // 0x0400092E
        Type#38101 m_TouchSchemeIndex; // 0x0400092F
        UnityEngine.InputSystem.InputActionAsset asset { get; } // 0x1700015D
        Type#19118 bindingMask { get; set; } // 0x1700015E
        Type#19009 devices { get; set; } // 0x1700015F
        Type#21660 controlSchemes { get; } // 0x17000160
        Type#12441 bindings { get; } // 0x17000161
        RebindActions Rebind { get; } // 0x17000162
        VoiceChatActions VoiceChat { get; } // 0x17000163
        DebugActions Debug { get; } // 0x17000164
        GlobalActions Global { get; } // 0x17000165
        UnityEngine.InputSystem.InputControlScheme KeyboardScheme { get; } // 0x17000166
        UnityEngine.InputSystem.InputControlScheme GamepadScheme { get; } // 0x17000167
        UnityEngine.InputSystem.InputControlScheme TouchScheme { get; } // 0x17000168
        public UnityEngine.InputSystem.InputActionAsset get_asset(); // 0x06001106
        public System.Void .ctor(); // 0x06001107
        protected virtual System.Void Finalize(); // 0x06001108
        public virtual System.Void Dispose(); // 0x06001109
        public virtual Type#19118 get_bindingMask(); // 0x0600110A
        public virtual System.Void set_bindingMask(Type#19118 value); // 0x0600110B
        public virtual Type#19009 get_devices(); // 0x0600110C
        public virtual System.Void set_devices(Type#19009 value); // 0x0600110D
        public virtual Type#21660 get_controlSchemes(); // 0x0600110E
        public virtual System.Boolean Contains(UnityEngine.InputSystem.InputAction action); // 0x0600110F
        public virtual Type#12833 GetEnumerator(); // 0x06001110
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06001111
        public virtual System.Void Enable(); // 0x06001112
        public virtual System.Void Disable(); // 0x06001113
        public virtual Type#12441 get_bindings(); // 0x06001114
        public virtual UnityEngine.InputSystem.InputAction FindAction(System.String actionNameOrId, Type#28971 throwIfNotFound); // 0x06001115
        public virtual System.Int32 FindBinding(UnityEngine.InputSystem.InputBinding bindingMask, Type#24636 action); // 0x06001116
        public RebindActions get_Rebind(); // 0x06001117
        public VoiceChatActions get_VoiceChat(); // 0x06001118
        public DebugActions get_Debug(); // 0x06001119
        public GlobalActions get_Global(); // 0x0600111A
        public UnityEngine.InputSystem.InputControlScheme get_KeyboardScheme(); // 0x0600111B
        public UnityEngine.InputSystem.InputControlScheme get_GamepadScheme(); // 0x0600111C
        public UnityEngine.InputSystem.InputControlScheme get_TouchScheme(); // 0x0600111D

        // Token: 0x020003A5 | TypeDefIndex: 931
        public struct RebindActions
        {
            Type#38727 m_Wrapper; // 0x04000930
            UnityEngine.InputSystem.InputAction CancelingThrough { get; } // 0x17000169
            UnityEngine.InputSystem.InputAction ControlsExcluding { get; } // 0x1700016A
            System.Boolean enabled { get; } // 0x1700016B
            public System.Void .ctor(PatternMasters.Input.KeysInput wrapper); // 0x0600111E
            public UnityEngine.InputSystem.InputAction get_CancelingThrough(); // 0x0600111F
            public UnityEngine.InputSystem.InputAction get_ControlsExcluding(); // 0x06001120
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x06001121
            public System.Void Enable(); // 0x06001122
            public System.Void Disable(); // 0x06001123
            public System.Boolean get_enabled(); // 0x06001124
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(RebindActions set); // 0x06001125
            public System.Void AddCallbacks(IRebindActions instance); // 0x06001126
            private System.Void UnregisterCallbacks(IRebindActions instance); // 0x06001127
            public System.Void RemoveCallbacks(IRebindActions instance); // 0x06001128
            public System.Void SetCallbacks(IRebindActions instance); // 0x06001129
        }

        // Token: 0x020003A6 | TypeDefIndex: 932
        public struct VoiceChatActions
        {
            Type#38727 m_Wrapper; // 0x04000931
            UnityEngine.InputSystem.InputAction PushToTalk { get; } // 0x1700016C
            UnityEngine.InputSystem.InputAction Mute { get; } // 0x1700016D
            System.Boolean enabled { get; } // 0x1700016E
            public System.Void .ctor(PatternMasters.Input.KeysInput wrapper); // 0x0600112A
            public UnityEngine.InputSystem.InputAction get_PushToTalk(); // 0x0600112B
            public UnityEngine.InputSystem.InputAction get_Mute(); // 0x0600112C
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x0600112D
            public System.Void Enable(); // 0x0600112E
            public System.Void Disable(); // 0x0600112F
            public System.Boolean get_enabled(); // 0x06001130
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(VoiceChatActions set); // 0x06001131
            public System.Void AddCallbacks(IVoiceChatActions instance); // 0x06001132
            private System.Void UnregisterCallbacks(IVoiceChatActions instance); // 0x06001133
            public System.Void RemoveCallbacks(IVoiceChatActions instance); // 0x06001134
            public System.Void SetCallbacks(IVoiceChatActions instance); // 0x06001135
        }

        // Token: 0x020003A7 | TypeDefIndex: 933
        public struct DebugActions
        {
            Type#38727 m_Wrapper; // 0x04000932
            UnityEngine.InputSystem.InputAction Cheats { get; } // 0x1700016F
            System.Boolean enabled { get; } // 0x17000170
            public System.Void .ctor(PatternMasters.Input.KeysInput wrapper); // 0x06001136
            public UnityEngine.InputSystem.InputAction get_Cheats(); // 0x06001137
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x06001138
            public System.Void Enable(); // 0x06001139
            public System.Void Disable(); // 0x0600113A
            public System.Boolean get_enabled(); // 0x0600113B
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(DebugActions set); // 0x0600113C
            public System.Void AddCallbacks(IDebugActions instance); // 0x0600113D
            private System.Void UnregisterCallbacks(IDebugActions instance); // 0x0600113E
            public System.Void RemoveCallbacks(IDebugActions instance); // 0x0600113F
            public System.Void SetCallbacks(IDebugActions instance); // 0x06001140
        }

        // Token: 0x020003A8 | TypeDefIndex: 934
        public struct GlobalActions
        {
            Type#38727 m_Wrapper; // 0x04000933
            UnityEngine.InputSystem.InputAction Back { get; } // 0x17000171
            System.Boolean enabled { get; } // 0x17000172
            public System.Void .ctor(PatternMasters.Input.KeysInput wrapper); // 0x06001141
            public UnityEngine.InputSystem.InputAction get_Back(); // 0x06001142
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x06001143
            public System.Void Enable(); // 0x06001144
            public System.Void Disable(); // 0x06001145
            public System.Boolean get_enabled(); // 0x06001146
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(GlobalActions set); // 0x06001147
            public System.Void AddCallbacks(IGlobalActions instance); // 0x06001148
            private System.Void UnregisterCallbacks(IGlobalActions instance); // 0x06001149
            public System.Void RemoveCallbacks(IGlobalActions instance); // 0x0600114A
            public System.Void SetCallbacks(IGlobalActions instance); // 0x0600114B
        }

        // Token: 0x020003A9 | TypeDefIndex: 935
        public interface IRebindActions
        {
            System.Void OnCancelingThrough(CallbackContext context); // 0x0600114C
            System.Void OnControlsExcluding(CallbackContext context); // 0x0600114D
        }

        // Token: 0x020003AA | TypeDefIndex: 936
        public interface IVoiceChatActions
        {
            System.Void OnPushToTalk(CallbackContext context); // 0x0600114E
            System.Void OnMute(CallbackContext context); // 0x0600114F
        }

        // Token: 0x020003AB | TypeDefIndex: 937
        public interface IDebugActions
        {
            System.Void OnCheats(CallbackContext context); // 0x06001150
        }

        // Token: 0x020003AC | TypeDefIndex: 938
        public interface IGlobalActions
        {
            System.Void OnBack(CallbackContext context); // 0x06001151
        }
    }

    // Token: 0x020003AD | TypeDefIndex: 948
    public class PointerInput : UnityEngine.InputSystem.IInputActionCollection2, UnityEngine.InputSystem.IInputActionCollection, Type#12439, System.Collections.IEnumerable, System.IDisposable
    {
        Type#37796 <asset>k__BackingField; // 0x04000934
        Type#37800 m_Pointer; // 0x04000935
        Type#18594 m_PointerActionsCallbackInterfaces; // 0x04000936
        Type#37788 m_Pointer_Position; // 0x04000937
        Type#37788 m_Pointer_Up; // 0x04000938
        Type#37788 m_Pointer_Down; // 0x04000939
        Type#37788 m_Pointer_Drag; // 0x0400093A
        Type#37788 m_Pointer_Zoom; // 0x0400093B
        Type#37788 m_Pointer_Tap; // 0x0400093C
        Type#37788 m_Pointer_Doubletap; // 0x0400093D
        Type#37800 m_Touch; // 0x0400093E
        Type#18595 m_TouchActionsCallbackInterfaces; // 0x0400093F
        Type#37788 m_Touch_PrimaryFingerPosition; // 0x04000940
        Type#37788 m_Touch_SecondaryFingerPosition; // 0x04000941
        Type#37788 m_Touch_SecondaryTouchContact; // 0x04000942
        Type#37800 m_UI; // 0x04000943
        Type#18596 m_UIActionsCallbackInterfaces; // 0x04000944
        Type#37788 m_UI_Navigate; // 0x04000945
        Type#37788 m_UI_Submit; // 0x04000946
        Type#37788 m_UI_Cancel; // 0x04000947
        Type#37788 m_UI_Point; // 0x04000948
        Type#37788 m_UI_Click; // 0x04000949
        Type#37788 m_UI_ScrollWheel; // 0x0400094A
        Type#37788 m_UI_MiddleClick; // 0x0400094B
        Type#37788 m_UI_RightClick; // 0x0400094C
        Type#37788 m_UI_TrackedDevicePosition; // 0x0400094D
        Type#37788 m_UI_TrackedDeviceOrientation; // 0x0400094E
        Type#37800 m_Mouse; // 0x0400094F
        Type#18593 m_MouseActionsCallbackInterfaces; // 0x04000950
        Type#37788 m_Mouse_Zoom; // 0x04000951
        Type#37788 m_Mouse_LeftButton; // 0x04000952
        Type#37788 m_Mouse_LeftButtonDrag; // 0x04000953
        Type#37788 m_Mouse_RightButton; // 0x04000954
        Type#37788 m_Mouse_RightButtonDrag; // 0x04000955
        UnityEngine.InputSystem.InputActionAsset asset { get; } // 0x17000173
        Type#19118 bindingMask { get; set; } // 0x17000174
        Type#19009 devices { get; set; } // 0x17000175
        Type#21660 controlSchemes { get; } // 0x17000176
        Type#12441 bindings { get; } // 0x17000177
        PointerActions Pointer { get; } // 0x17000178
        TouchActions Touch { get; } // 0x17000179
        UIActions UI { get; } // 0x1700017A
        MouseActions Mouse { get; } // 0x1700017B
        public UnityEngine.InputSystem.InputActionAsset get_asset(); // 0x06001152
        public System.Void .ctor(); // 0x06001153
        protected virtual System.Void Finalize(); // 0x06001154
        public virtual System.Void Dispose(); // 0x06001155
        public virtual Type#19118 get_bindingMask(); // 0x06001156
        public virtual System.Void set_bindingMask(Type#19118 value); // 0x06001157
        public virtual Type#19009 get_devices(); // 0x06001158
        public virtual System.Void set_devices(Type#19009 value); // 0x06001159
        public virtual Type#21660 get_controlSchemes(); // 0x0600115A
        public virtual System.Boolean Contains(UnityEngine.InputSystem.InputAction action); // 0x0600115B
        public virtual Type#12833 GetEnumerator(); // 0x0600115C
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x0600115D
        public virtual System.Void Enable(); // 0x0600115E
        public virtual System.Void Disable(); // 0x0600115F
        public virtual Type#12441 get_bindings(); // 0x06001160
        public virtual UnityEngine.InputSystem.InputAction FindAction(System.String actionNameOrId, Type#28971 throwIfNotFound); // 0x06001161
        public virtual System.Int32 FindBinding(UnityEngine.InputSystem.InputBinding bindingMask, Type#24636 action); // 0x06001162
        public PointerActions get_Pointer(); // 0x06001163
        public TouchActions get_Touch(); // 0x06001164
        public UIActions get_UI(); // 0x06001165
        public MouseActions get_Mouse(); // 0x06001166

        // Token: 0x020003AE | TypeDefIndex: 940
        public struct PointerActions
        {
            Type#42373 m_Wrapper; // 0x04000956
            UnityEngine.InputSystem.InputAction Position { get; } // 0x1700017C
            UnityEngine.InputSystem.InputAction Up { get; } // 0x1700017D
            UnityEngine.InputSystem.InputAction Down { get; } // 0x1700017E
            UnityEngine.InputSystem.InputAction Drag { get; } // 0x1700017F
            UnityEngine.InputSystem.InputAction Zoom { get; } // 0x17000180
            UnityEngine.InputSystem.InputAction Tap { get; } // 0x17000181
            UnityEngine.InputSystem.InputAction Doubletap { get; } // 0x17000182
            System.Boolean enabled { get; } // 0x17000183
            public System.Void .ctor(PatternMasters.Input.PointerInput wrapper); // 0x06001167
            public UnityEngine.InputSystem.InputAction get_Position(); // 0x06001168
            public UnityEngine.InputSystem.InputAction get_Up(); // 0x06001169
            public UnityEngine.InputSystem.InputAction get_Down(); // 0x0600116A
            public UnityEngine.InputSystem.InputAction get_Drag(); // 0x0600116B
            public UnityEngine.InputSystem.InputAction get_Zoom(); // 0x0600116C
            public UnityEngine.InputSystem.InputAction get_Tap(); // 0x0600116D
            public UnityEngine.InputSystem.InputAction get_Doubletap(); // 0x0600116E
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x0600116F
            public System.Void Enable(); // 0x06001170
            public System.Void Disable(); // 0x06001171
            public System.Boolean get_enabled(); // 0x06001172
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(PointerActions set); // 0x06001173
            public System.Void AddCallbacks(IPointerActions instance); // 0x06001174
            private System.Void UnregisterCallbacks(IPointerActions instance); // 0x06001175
            public System.Void RemoveCallbacks(IPointerActions instance); // 0x06001176
            public System.Void SetCallbacks(IPointerActions instance); // 0x06001177
        }

        // Token: 0x020003AF | TypeDefIndex: 941
        public struct TouchActions
        {
            Type#42373 m_Wrapper; // 0x04000957
            UnityEngine.InputSystem.InputAction PrimaryFingerPosition { get; } // 0x17000184
            UnityEngine.InputSystem.InputAction SecondaryFingerPosition { get; } // 0x17000185
            UnityEngine.InputSystem.InputAction SecondaryTouchContact { get; } // 0x17000186
            System.Boolean enabled { get; } // 0x17000187
            public System.Void .ctor(PatternMasters.Input.PointerInput wrapper); // 0x06001178
            public UnityEngine.InputSystem.InputAction get_PrimaryFingerPosition(); // 0x06001179
            public UnityEngine.InputSystem.InputAction get_SecondaryFingerPosition(); // 0x0600117A
            public UnityEngine.InputSystem.InputAction get_SecondaryTouchContact(); // 0x0600117B
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x0600117C
            public System.Void Enable(); // 0x0600117D
            public System.Void Disable(); // 0x0600117E
            public System.Boolean get_enabled(); // 0x0600117F
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(TouchActions set); // 0x06001180
            public System.Void AddCallbacks(ITouchActions instance); // 0x06001181
            private System.Void UnregisterCallbacks(ITouchActions instance); // 0x06001182
            public System.Void RemoveCallbacks(ITouchActions instance); // 0x06001183
            public System.Void SetCallbacks(ITouchActions instance); // 0x06001184
        }

        // Token: 0x020003B0 | TypeDefIndex: 942
        public struct UIActions
        {
            Type#42373 m_Wrapper; // 0x04000958
            UnityEngine.InputSystem.InputAction Navigate { get; } // 0x17000188
            UnityEngine.InputSystem.InputAction Submit { get; } // 0x17000189
            UnityEngine.InputSystem.InputAction Cancel { get; } // 0x1700018A
            UnityEngine.InputSystem.InputAction Point { get; } // 0x1700018B
            UnityEngine.InputSystem.InputAction Click { get; } // 0x1700018C
            UnityEngine.InputSystem.InputAction ScrollWheel { get; } // 0x1700018D
            UnityEngine.InputSystem.InputAction MiddleClick { get; } // 0x1700018E
            UnityEngine.InputSystem.InputAction RightClick { get; } // 0x1700018F
            UnityEngine.InputSystem.InputAction TrackedDevicePosition { get; } // 0x17000190
            UnityEngine.InputSystem.InputAction TrackedDeviceOrientation { get; } // 0x17000191
            System.Boolean enabled { get; } // 0x17000192
            public System.Void .ctor(PatternMasters.Input.PointerInput wrapper); // 0x06001185
            public UnityEngine.InputSystem.InputAction get_Navigate(); // 0x06001186
            public UnityEngine.InputSystem.InputAction get_Submit(); // 0x06001187
            public UnityEngine.InputSystem.InputAction get_Cancel(); // 0x06001188
            public UnityEngine.InputSystem.InputAction get_Point(); // 0x06001189
            public UnityEngine.InputSystem.InputAction get_Click(); // 0x0600118A
            public UnityEngine.InputSystem.InputAction get_ScrollWheel(); // 0x0600118B
            public UnityEngine.InputSystem.InputAction get_MiddleClick(); // 0x0600118C
            public UnityEngine.InputSystem.InputAction get_RightClick(); // 0x0600118D
            public UnityEngine.InputSystem.InputAction get_TrackedDevicePosition(); // 0x0600118E
            public UnityEngine.InputSystem.InputAction get_TrackedDeviceOrientation(); // 0x0600118F
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x06001190
            public System.Void Enable(); // 0x06001191
            public System.Void Disable(); // 0x06001192
            public System.Boolean get_enabled(); // 0x06001193
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(UIActions set); // 0x06001194
            public System.Void AddCallbacks(IUIActions instance); // 0x06001195
            private System.Void UnregisterCallbacks(IUIActions instance); // 0x06001196
            public System.Void RemoveCallbacks(IUIActions instance); // 0x06001197
            public System.Void SetCallbacks(IUIActions instance); // 0x06001198
        }

        // Token: 0x020003B1 | TypeDefIndex: 943
        public struct MouseActions
        {
            Type#42373 m_Wrapper; // 0x04000959
            UnityEngine.InputSystem.InputAction Zoom { get; } // 0x17000193
            UnityEngine.InputSystem.InputAction LeftButton { get; } // 0x17000194
            UnityEngine.InputSystem.InputAction LeftButtonDrag { get; } // 0x17000195
            UnityEngine.InputSystem.InputAction RightButton { get; } // 0x17000196
            UnityEngine.InputSystem.InputAction RightButtonDrag { get; } // 0x17000197
            System.Boolean enabled { get; } // 0x17000198
            public System.Void .ctor(PatternMasters.Input.PointerInput wrapper); // 0x06001199
            public UnityEngine.InputSystem.InputAction get_Zoom(); // 0x0600119A
            public UnityEngine.InputSystem.InputAction get_LeftButton(); // 0x0600119B
            public UnityEngine.InputSystem.InputAction get_LeftButtonDrag(); // 0x0600119C
            public UnityEngine.InputSystem.InputAction get_RightButton(); // 0x0600119D
            public UnityEngine.InputSystem.InputAction get_RightButtonDrag(); // 0x0600119E
            public UnityEngine.InputSystem.InputActionMap Get(); // 0x0600119F
            public System.Void Enable(); // 0x060011A0
            public System.Void Disable(); // 0x060011A1
            public System.Boolean get_enabled(); // 0x060011A2
            public static UnityEngine.InputSystem.InputActionMap op_Implicit(MouseActions set); // 0x060011A3
            public System.Void AddCallbacks(IMouseActions instance); // 0x060011A4
            private System.Void UnregisterCallbacks(IMouseActions instance); // 0x060011A5
            public System.Void RemoveCallbacks(IMouseActions instance); // 0x060011A6
            public System.Void SetCallbacks(IMouseActions instance); // 0x060011A7
        }

        // Token: 0x020003B2 | TypeDefIndex: 944
        public interface IPointerActions
        {
            System.Void OnPosition(CallbackContext context); // 0x060011A8
            System.Void OnUp(CallbackContext context); // 0x060011A9
            System.Void OnDown(CallbackContext context); // 0x060011AA
            System.Void OnDrag(CallbackContext context); // 0x060011AB
            System.Void OnZoom(CallbackContext context); // 0x060011AC
            System.Void OnTap(CallbackContext context); // 0x060011AD
            System.Void OnDoubletap(CallbackContext context); // 0x060011AE
        }

        // Token: 0x020003B3 | TypeDefIndex: 945
        public interface ITouchActions
        {
            System.Void OnPrimaryFingerPosition(CallbackContext context); // 0x060011AF
            System.Void OnSecondaryFingerPosition(CallbackContext context); // 0x060011B0
            System.Void OnSecondaryTouchContact(CallbackContext context); // 0x060011B1
        }

        // Token: 0x020003B4 | TypeDefIndex: 946
        public interface IUIActions
        {
            System.Void OnNavigate(CallbackContext context); // 0x060011B2
            System.Void OnSubmit(CallbackContext context); // 0x060011B3
            System.Void OnCancel(CallbackContext context); // 0x060011B4
            System.Void OnPoint(CallbackContext context); // 0x060011B5
            System.Void OnClick(CallbackContext context); // 0x060011B6
            System.Void OnScrollWheel(CallbackContext context); // 0x060011B7
            System.Void OnMiddleClick(CallbackContext context); // 0x060011B8
            System.Void OnRightClick(CallbackContext context); // 0x060011B9
            System.Void OnTrackedDevicePosition(CallbackContext context); // 0x060011BA
            System.Void OnTrackedDeviceOrientation(CallbackContext context); // 0x060011BB
        }

        // Token: 0x020003B5 | TypeDefIndex: 947
        public interface IMouseActions
        {
            System.Void OnZoom(CallbackContext context); // 0x060011BC
            System.Void OnLeftButton(CallbackContext context); // 0x060011BD
            System.Void OnLeftButtonDrag(CallbackContext context); // 0x060011BE
            System.Void OnRightButton(CallbackContext context); // 0x060011BF
            System.Void OnRightButtonDrag(CallbackContext context); // 0x060011C0
        }
    }

}