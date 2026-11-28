// Assembly: Assembly-CSharp.dll

namespace BusinessTour.VoiceChatControls
{
    // Token: 0x0200149A | TypeDefIndex: 5273
    public abstract class BasePlayerVoiceChatControlsView : UnityEngine.MonoBehaviour
    {
        Type#29177 _speakerButton; // 0x040041E6
        Type#37626 _speakerImage; // 0x040041E7
        Type#22002 _speakerSprites; // 0x040041E8
        UnityEngine.UI.Button SpeakerButton { get; } // 0x170022FB
        UnityEngine.UI.Image SpeakerImage { get; } // 0x170022FC
        public UnityEngine.UI.Button get_SpeakerButton(); // 0x06008811
        public UnityEngine.UI.Image get_SpeakerImage(); // 0x06008812
        public System.Void SetSpeakerButtonImage(BusinessTour.VoiceChat.VoiceChatSpeakerMode speakerMode); // 0x06008813
        protected System.Void .ctor(); // 0x06008814
    }

    // Token: 0x0200149B | TypeDefIndex: 5274
    public class ButtonWithHoldEvent : UnityEngine.MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        Type#27433 _onButtonDown; // 0x040041E9
        Type#27433 _onButtonUp; // 0x040041EA
        public System.Void ClearOnDown(); // 0x06008815
        public System.Void BindOnDown(System.Action callback); // 0x06008816
        public System.Void ClearBindOnDown(System.Action callback); // 0x06008817
        public System.Void ClearOnUp(); // 0x06008818
        public System.Void BindOnUp(System.Action callback); // 0x06008819
        public System.Void ClearBindOnUp(System.Action callback); // 0x0600881A
        public virtual System.Void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600881B
        public virtual System.Void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600881C
        public System.Void .ctor(); // 0x0600881D
    }

    // Token: 0x0200149C | TypeDefIndex: 5275
    public interface IVoiceChatControlsController
    {
        System.Void Initialize(); // 0x0600881E
    }

    // Token: 0x0200149D | TypeDefIndex: 5276
    public class LocalPlayerVoiceChatControlsController : BusinessTour.Entity, BusinessTour.VoiceChatControls.IVoiceChatControlsController
    {
        Type#21606 _showVoiceChatControls; // 0x040041EB
        Type#39413 _view; // 0x040041EC
        Type#36667 _player; // 0x040041ED
        Type#15178 MicrophoneHotkey { get; } // 0x170022FD
        Type#15178 SpeakerHotkey { get; } // 0x170022FE
        Type#16448 SpeakerMode { get; } // 0x170022FF
        Type#16447 ChatMode { get; } // 0x17002300
        Type#16426 WithoutMicrophone { get; } // 0x17002301
        System.Boolean ShowTooltip { get; } // 0x17002302
        private Type#15178 get_MicrophoneHotkey(); // 0x0600881F
        private Type#15178 get_SpeakerHotkey(); // 0x06008820
        private Type#16448 get_SpeakerMode(); // 0x06008821
        private Type#16447 get_ChatMode(); // 0x06008822
        private Type#16426 get_WithoutMicrophone(); // 0x06008823
        private System.Boolean get_ShowTooltip(); // 0x06008824
        public System.Void .ctor(BusinessTour.IContext context, BusinessTour.IPlayer player, BusinessTour.VoiceChatControls.LocalPlayerVoiceChatControlsView view); // 0x06008825
        public virtual System.Void Initialize(); // 0x06008826
        private System.Void UpdateMicrophoneImage(); // 0x06008827
        private System.Void OnPushToTalkStarted(); // 0x06008828
        private System.Void OnPushToTalkCanceled(); // 0x06008829
        private System.Void OnMutePerformed(); // 0x0600882A
        public System.Void OnMicrophonePefrormed(); // 0x0600882B
        private System.Void UpdateShowVoiceChatControls(); // 0x0600882C
        private System.String <get_MicrophoneHotkey>b__4_0(System.String x); // 0x0600882D
        private System.String <get_SpeakerHotkey>b__6_0(System.String x); // 0x0600882E
        private System.Void <Initialize>b__16_0(UniRx.Unit _); // 0x0600882F
        private System.Void <Initialize>b__16_1(UniRx.Unit _); // 0x06008830
        private System.Void <Initialize>b__16_2(UniRx.Unit _); // 0x06008831
        private System.Void <Initialize>b__16_3(UniRx.Unit _); // 0x06008832
        private System.Void <Initialize>b__16_4(System.Boolean x); // 0x06008833
        private System.Void <Initialize>b__16_5(System.Boolean x); // 0x06008834
        private System.Void <Initialize>b__16_6(System.Boolean x); // 0x06008835
        private System.Void <Initialize>b__16_7(System.Boolean x); // 0x06008836
        private System.Void <Initialize>b__16_8(BusinessTour.VoiceChat.VoiceChatSpeakerMode x); // 0x06008837
        private System.Void <Initialize>b__16_9(System.Boolean x); // 0x06008838
        private System.Void <Initialize>b__16_10(System.Boolean x); // 0x06008839
        private System.Void <Initialize>b__16_11(BusinessTour.VoiceChat.VoiceChatMode x); // 0x0600883A
        private System.Void <Initialize>b__16_12(); // 0x0600883B
    }

    // Token: 0x0200149E | TypeDefIndex: 5277
    public class LocalPlayerVoiceChatControlsView : BusinessTour.VoiceChatControls.BasePlayerVoiceChatControlsView
    {
        Type#29177 _microphoneButton; // 0x040041EE
        Type#37626 _microphoneImage; // 0x040041EF
        Type#46188 _microphoneHotkey; // 0x040041F0
        Type#46188 _speakerHotkey; // 0x040041F1
        Type#22000 _microphoneSprites; // 0x040041F2
        Type#43253 _microphoneContainer; // 0x040041F3
        Type#22001 _microphoneContainerSize; // 0x040041F4
        Type#29208 _triggerButton; // 0x040041F5
        Type#47706 _tooltip; // 0x040041F6
        UnityEngine.UI.Button MicrophoneButton { get; } // 0x17002303
        TMPro.TMP_Text MicrophoneHotkey { get; } // 0x17002304
        TMPro.TMP_Text SpeakerHotkey { get; } // 0x17002305
        BusinessTour.VoiceChatControls.ButtonWithHoldEvent TriggerButton { get; } // 0x17002306
        BusinessTour.UIEnableMicrophoneTooltipView Tooltip { get; } // 0x17002307
        public UnityEngine.UI.Button get_MicrophoneButton(); // 0x0600883C
        public TMPro.TMP_Text get_MicrophoneHotkey(); // 0x0600883D
        public TMPro.TMP_Text get_SpeakerHotkey(); // 0x0600883E
        public BusinessTour.VoiceChatControls.ButtonWithHoldEvent get_TriggerButton(); // 0x0600883F
        public BusinessTour.UIEnableMicrophoneTooltipView get_Tooltip(); // 0x06008840
        public System.Void SetMicrophoneButtonImage(BusinessTour.VoiceChat.VoiceChatMode voiceChatMode, System.Boolean isActive); // 0x06008841
        public System.Void .ctor(); // 0x06008842
    }

    // Token: 0x0200149F | TypeDefIndex: 5278
    public class RemotePlayerVoiceChatControlsController : BusinessTour.Entity, BusinessTour.VoiceChatControls.IVoiceChatControlsController
    {
        Type#21639 _currentSpeakerMode; // 0x040041F7
        Type#21606 _mutedByGlobalMute; // 0x040041F8
        Type#21606 _showVoiceChatControls; // 0x040041F9
        Type#43446 _view; // 0x040041FA
        Type#36667 _player; // 0x040041FB
        System.String PlayerID { get; } // 0x17002308
        private System.String get_PlayerID(); // 0x06008843
        public System.Void .ctor(BusinessTour.IContext context, BusinessTour.IPlayer player, BusinessTour.VoiceChatControls.RemotePlayerVoiceChatControlsView view); // 0x06008844
        public virtual System.Void Initialize(); // 0x06008845
        private System.Void UpdateShowVoiceChatControls(); // 0x06008846
        private System.Void OnCurrentSpeakerModeChange(BusinessTour.VoiceChat.VoiceChatSpeakerMode newMode); // 0x06008847
        public System.Void UpdateSpeakerMode(); // 0x06008848
        public System.Void ChangeSpeakerMode(); // 0x06008849
        private System.Void <Initialize>b__8_0(System.Boolean x); // 0x0600884A
        private System.Void <Initialize>b__8_1(System.Boolean x); // 0x0600884B
        private System.Void <Initialize>b__8_2(System.Boolean x); // 0x0600884C
        private System.Void <Initialize>b__8_3(System.Boolean x); // 0x0600884D
    }

    // Token: 0x020014A0 | TypeDefIndex: 5279
    public class RemotePlayerVoiceChatControlsView : BusinessTour.VoiceChatControls.BasePlayerVoiceChatControlsView
    {
        public System.Void .ctor(); // 0x0600884E
    }

    // Token: 0x020014A1 | TypeDefIndex: 5281
    public static class VoiceChatControlsUtilities
    {
        public static System.Boolean IsNetPlayerSingleInRoom(BusinessTour.IGameplayManager gameplayManager); // 0x0600884F

        // Token: 0x020014A2 | TypeDefIndex: 5280
        private sealed class <>c
        {
            Type#58924 <>9; // 0x040041FC
            Type#10508 <>9__0_0; // 0x040041FD
            private static System.Void .cctor(); // 0x06008850
            public System.Void .ctor(); // 0x06008851
            internal System.Boolean <IsNetPlayerSingleInRoom>b__0_0(BusinessTour.IPlayer player); // 0x06008852
        }
    }

}