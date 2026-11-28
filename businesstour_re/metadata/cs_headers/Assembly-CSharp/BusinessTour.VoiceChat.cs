// Assembly: Assembly-CSharp.dll

namespace BusinessTour.VoiceChat
{
    // Token: 0x02001485 | TypeDefIndex: 5252
    public interface IMicrophone
    {
        Type#15176 Amplitude { get; } // 0x170022D2
        Type#16426 IsRecording { get; } // 0x170022D3
        Type#15176 get_Amplitude(); // 0x06008746
        Type#16426 get_IsRecording(); // 0x06008747
        System.Void UpdateGain(System.Single amplitude); // 0x06008748
        System.Void UpdateSensitivity(System.Single amplitude); // 0x06008749
        System.Void SetDevice(System.String device); // 0x0600874A
        System.Void StartRecording(); // 0x0600874B
        System.Void StopRecording(); // 0x0600874C
    }

    // Token: 0x02001486 | TypeDefIndex: 5253
    public interface IReadOnlyVoiceChatService
    {
        System.Boolean IsAvailable { get; } // 0x170022D4
        Type#16426 Enabled { get; } // 0x170022D5
        Type#16431 Volume { get; } // 0x170022D6
        Type#16447 Mode { get; } // 0x170022D7
        Type#16442 SelectedMicrophone { get; } // 0x170022D8
        Type#16431 Gain { get; } // 0x170022D9
        Type#16431 Sensitivity { get; } // 0x170022DA
        Type#16426 WithoutMicrophone { get; } // 0x170022DB
        Type#16426 UIDisabled { get; } // 0x170022DC
        Type#16448 SpeakerMode { get; } // 0x170022DD
        Type#16411 Devices { get; } // 0x170022DE
        System.Boolean get_IsAvailable(); // 0x0600874D
        Type#16426 get_Enabled(); // 0x0600874E
        Type#16431 get_Volume(); // 0x0600874F
        Type#16447 get_Mode(); // 0x06008750
        Type#16442 get_SelectedMicrophone(); // 0x06008751
        Type#16431 get_Gain(); // 0x06008752
        Type#16431 get_Sensitivity(); // 0x06008753
        Type#16426 get_WithoutMicrophone(); // 0x06008754
        Type#16426 get_UIDisabled(); // 0x06008755
        Type#16448 get_SpeakerMode(); // 0x06008756
        Type#16411 get_Devices(); // 0x06008757
    }

    // Token: 0x02001487 | TypeDefIndex: 5254
    public interface IVoiceChatService : BusinessTour.VoiceChat.IReadOnlyVoiceChatService
    {
        System.Void SetEnabled(System.Boolean value); // 0x06008758
        System.Void SetVolume(BusinessTour.Decibell value); // 0x06008759
        System.Void SetMode(BusinessTour.VoiceChat.VoiceChatMode value); // 0x0600875A
        System.Void SetGain(BusinessTour.Decibell value); // 0x0600875B
        System.Void SetSensitivity(BusinessTour.Decibell value); // 0x0600875C
        System.Void SetUiDisabled(System.Boolean value); // 0x0600875D
        System.Void SetDevice(System.String device); // 0x0600875E
        System.Void SetNoMicrophone(System.Boolean value); // 0x0600875F
        System.Void TrackMutedPlayers(Type#12514 players); // 0x06008760
        Type#12514 GetMutedPlayers(); // 0x06008761
        System.Void ResetSpeakerMode(System.Boolean modeTwoWithTwo); // 0x06008762
        System.Void SwitchSpeakerMode(System.Boolean modeTwoWithTwo); // 0x06008763
        System.Void ChangeMutedStateForNetPlayer(System.String id, System.Boolean doMute, System.Boolean addToBlockList); // 0x06008764
        System.Boolean IsNetPlayerMutedByBlockList(System.String id); // 0x06008765
        System.Void ChangeMicrophoneState(); // 0x06008766
        System.Void ChangeMicrophoneState(System.Boolean enable); // 0x06008767
        System.Void ResetVoiceChatSettings(); // 0x06008768
        System.Void CheckPermissionOnLoad(); // 0x06008769
        System.Boolean CheckHasPermission(); // 0x0600876A
        System.Void DisplayEnableMicrophoneMessage(); // 0x0600876B
    }

    // Token: 0x02001488 | TypeDefIndex: 5255
    public interface IVoiceChatSubService
    {
        BusinessTour.VoiceChat.IMicrophone Microphone { get; } // 0x170022DF
        Type#16426 IsTransmitting { get; } // 0x170022E0
        Type#16426 TransmitEnabled { get; } // 0x170022E1
        BusinessTour.VoiceChat.IMicrophone get_Microphone(); // 0x0600876C
        Type#16426 get_IsTransmitting(); // 0x0600876D
        Type#16426 get_TransmitEnabled(); // 0x0600876E
        System.Void SetTransmition(System.Boolean enabled); // 0x0600876F
        System.Boolean CreateLocalSpeaker(System.String playerID); // 0x06008770
        Type#15140 ObserveRemoteSpeaker(System.String playerID); // 0x06008771
        System.Void ClearSpeakers(); // 0x06008772
        System.Void SwitchToTeamChat(); // 0x06008773
        System.Void SwitchToGlobalChat(); // 0x06008774
        System.Void MutePlayerByID(System.String id, System.Boolean mute); // 0x06008775
        System.Void Enable(); // 0x06008776
        System.Void Disable(); // 0x06008777
    }

    // Token: 0x02001489 | TypeDefIndex: 5256
    public abstract class CustomMicAmplifier`1 : Type#15879, System.IDisposable, BusinessTour.VoiceChat.ICustomMicAmplifier
    {
        System.Single AmplificationFactor { get; set; } // 0x170022E2
        public abstract Type#25536 Process(Type#25536 buf); // 0x06008778
        public abstract System.Single get_AmplificationFactor(); // 0x06008779
        public abstract System.Void set_AmplificationFactor(System.Single value); // 0x0600877A
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600877B
        protected System.Void .ctor(); // 0x0600877C
    }

    // Token: 0x0200148A | TypeDefIndex: 5257
    public class CustomMicAmplifierComponent : Photon.Voice.Unity.VoiceComponent
    {
        Type#44806 _amplificationFactor; // 0x04004199
        Type#35534 _micAmplifier; // 0x0400419A
        System.Single AmplificationFactor { get; set; } // 0x170022E3
        public System.Single get_AmplificationFactor(); // 0x0600877D
        public System.Void set_AmplificationFactor(System.Single value); // 0x0600877E
        public BusinessTour.VoiceChat.ICustomMicAmplifier CreateMicAmplifier(Photon.Voice.LocalVoice voice); // 0x0600877F
        public System.Void .ctor(); // 0x06008780
    }

    // Token: 0x0200148B | TypeDefIndex: 5258
    public class CustomMicAmplifierFloat : Type#7883
    {
        Type#44806 <AmplificationFactor>k__BackingField; // 0x0400419B
        System.Single AmplificationFactor { get; set; } // 0x170022E4
        public virtual Type#26652 Process(Type#26652 buf); // 0x06008781
        public virtual System.Single get_AmplificationFactor(); // 0x06008782
        public virtual System.Void set_AmplificationFactor(System.Single value); // 0x06008783
        public System.Void .ctor(); // 0x06008784
    }

    // Token: 0x0200148C | TypeDefIndex: 5259
    public class CustomMicAmplifierShort : Type#7882
    {
        Type#44806 <AmplificationFactor>k__BackingField; // 0x0400419C
        System.Single AmplificationFactor { get; set; } // 0x170022E5
        public virtual Type#26373 Process(Type#26373 buf); // 0x06008785
        public virtual System.Single get_AmplificationFactor(); // 0x06008786
        public virtual System.Void set_AmplificationFactor(System.Single value); // 0x06008787
        public System.Void .ctor(); // 0x06008788
    }

    // Token: 0x0200148D | TypeDefIndex: 5260
    public interface ICustomMicAmplifier
    {
        System.Single AmplificationFactor { get; set; } // 0x170022E6
        System.Single get_AmplificationFactor(); // 0x06008789
        System.Void set_AmplificationFactor(System.Single value); // 0x0600878A
    }

    // Token: 0x0200148E | TypeDefIndex: 5261
    public class PhotonVoiceCallbacks : UnityEngine.MonoBehaviour
    {
        Type#21591 _created; // 0x0400419D
        Type#21591 _removed; // 0x0400419E
        public Type#15170 ObserveCreated(); // 0x0600878B
        public Type#15170 ObserveRemoved(); // 0x0600878C
        public System.Void PhotonVoiceCreated(Photon.Voice.Unity.PhotonVoiceCreatedParams data); // 0x0600878D
        public System.Void PhotonVoiceRemoved(Photon.Voice.LocalVoice voice); // 0x0600878E
        public System.Void .ctor(); // 0x0600878F
    }

    // Token: 0x0200148F | TypeDefIndex: 5263
    public class PhotonMicrophone : BusinessTour.VoiceChat.IMicrophone, System.IDisposable
    {
        Type#30331 _disposables; // 0x0400419F
        Type#21626 _amplitude; // 0x040041A0
        Type#21606 _isRecording; // 0x040041A1
        Type#43217 _recorder; // 0x040041A2
        Type#42826 _voiceClient; // 0x040041A3
        Type#31017 _amplifier; // 0x040041A4
        Type#41973 _callbacks; // 0x040041A5
        Type#39424 _voice; // 0x040041A6
        Type#35652 _amplitudeObserver; // 0x040041A7
        Type#15176 Amplitude { get; } // 0x170022E7
        Type#16426 IsRecording { get; } // 0x170022E8
        public virtual Type#15176 get_Amplitude(); // 0x06008790
        public virtual Type#16426 get_IsRecording(); // 0x06008791
        public System.Void .ctor(Photon.Voice.Unity.Recorder recorder, Photon.Voice.PUN.PunVoiceClient voiceClient); // 0x06008792
        private System.Void OnVoiceRemoved(Photon.Voice.LocalVoice voice); // 0x06008793
        private System.Void OnVoiceCreated(Photon.Voice.LocalVoice voice); // 0x06008794
        private System.Void SetupVoice(Photon.Voice.LocalVoice voice); // 0x06008795
        private System.IDisposable ObserveAmplitude(Photon.Voice.LocalVoice voice); // 0x06008796
        public virtual System.Void StartRecording(); // 0x06008797
        public virtual System.Void StopRecording(); // 0x06008798
        public virtual System.Void SetDevice(System.String device); // 0x06008799
        public virtual System.Void UpdateGain(System.Single amplitude); // 0x0600879A
        public virtual System.Void UpdateSensitivity(System.Single amplitude); // 0x0600879B
        public virtual System.Void Dispose(); // 0x0600879C
        private System.Void <ObserveAmplitude>b__17_1(System.Single x); // 0x0600879D

        // Token: 0x02001490 | TypeDefIndex: 5262
        private sealed class <>c
        {
            Type#55642 <>9; // 0x040041A8
            Type#6228 <>9__13_0; // 0x040041A9
            Type#10750 <>9__17_0; // 0x040041AA
            private static System.Void .cctor(); // 0x0600879E
            public System.Void .ctor(); // 0x0600879F
            internal System.Void <.ctor>b__13_0(System.Boolean x); // 0x060087A0
            internal System.Single <ObserveAmplitude>b__17_0(ILevelMeter x); // 0x060087A1
        }
    }

    // Token: 0x02001491 | TypeDefIndex: 5266
    public class PhotonVoiceChatSubService : BusinessTour.Entity, BusinessTour.VoiceChat.IVoiceChatSubService, System.IDisposable
    {
        Type#38124 TEAM_INTEREST_GROUP_OFFSET; // 0x040041AB
        Type#35928 _events; // 0x040041AC
        Type#11059 _remoteSpeakers; // 0x040041AD
        Type#21602 _views; // 0x040041AE
        Type#21606 _isTransmitting; // 0x040041AF
        Type#21606 _transmitEnabled; // 0x040041B0
        Type#36934 _resources; // 0x040041B1
        Type#41921 _microphone; // 0x040041B2
        Type#43217 _recorder; // 0x040041B3
        Type#42826 _voiceClient; // 0x040041B4
        Type#28949 _enabled; // 0x040041B5
        BusinessTour.VoiceChat.IMicrophone Microphone { get; } // 0x170022E9
        Type#16426 IsTransmitting { get; } // 0x170022EA
        Type#16426 TransmitEnabled { get; } // 0x170022EB
        public virtual BusinessTour.VoiceChat.IMicrophone get_Microphone(); // 0x060087A2
        public virtual Type#16426 get_IsTransmitting(); // 0x060087A3
        public virtual Type#16426 get_TransmitEnabled(); // 0x060087A4
        public System.Void .ctor(BusinessTour.IContext context, ResourceManagement.IResourceManager resources, Photon.Voice.Unity.Recorder recorder); // 0x060087A5
        public virtual System.Void Enable(); // 0x060087A6
        public virtual System.Void Disable(); // 0x060087A7
        public virtual System.Void SetTransmition(System.Boolean enabled); // 0x060087A8
        public virtual System.Void SwitchToTeamChat(); // 0x060087A9
        public virtual System.Void SwitchToGlobalChat(); // 0x060087AA
        private System.Void SetInterestGroup(System.Byte interestGroup, System.String source); // 0x060087AB
        public virtual System.Void MutePlayerByID(System.String id, System.Boolean mute); // 0x060087AC
        public virtual Type#15140 ObserveRemoteSpeaker(System.String playerID); // 0x060087AD
        private System.Void MuteRemoteSpeakers(); // 0x060087AE
        private System.Void UnmuteRemoteSpeakers(); // 0x060087AF
        public virtual System.Void ClearSpeakers(); // 0x060087B0
        private Photon.Pun.PhotonView CreatePhotonView(); // 0x060087B1
        public System.Void CreateRemoteSpeaker(BusinessTour.GameplayEventData eventData); // 0x060087B2
        public virtual System.Boolean CreateLocalSpeaker(System.String playerID); // 0x060087B3
        private System.Void SendCreateRemoteSpeakerRequest(System.Int32 viewID, System.String playerID); // 0x060087B4
        public virtual System.Void Dispose(); // 0x060087B5
        private System.Boolean <.ctor>b__17_0(BusinessTour.GameplayEventData _); // 0x060087B6
        private System.Void <.ctor>b__17_4(System.Boolean x); // 0x060087B7

        // Token: 0x02001492 | TypeDefIndex: 5264
        private sealed class <>c
        {
            Type#55671 <>9; // 0x040041B6
            Type#6228 <>9__17_1; // 0x040041B7
            Type#6228 <>9__17_2; // 0x040041B8
            Type#10660 <>9__17_3; // 0x040041B9
            Type#6210 <>9__26_0; // 0x040041BA
            Type#6210 <>9__27_0; // 0x040041BB
            Type#10639 <>9__28_0; // 0x040041BC
            Type#6694 <>9__28_1; // 0x040041BD
            private static System.Void .cctor(); // 0x060087B8
            public System.Void .ctor(); // 0x060087B9
            internal System.Void <.ctor>b__17_1(System.Boolean x); // 0x060087BA
            internal System.Void <.ctor>b__17_2(System.Boolean x); // 0x060087BB
            internal System.Boolean <.ctor>b__17_3(Photon.Voice.Unity.Recorder x); // 0x060087BC
            internal System.Void <MuteRemoteSpeakers>b__26_0(UnityEngine.AudioSource x); // 0x060087BD
            internal System.Void <UnmuteRemoteSpeakers>b__27_0(UnityEngine.AudioSource x); // 0x060087BE
            internal System.Boolean <ClearSpeakers>b__28_0(Photon.Pun.PhotonView x); // 0x060087BF
            internal System.Void <ClearSpeakers>b__28_1(Photon.Pun.PhotonView x); // 0x060087C0
        }

        // Token: 0x02001493 | TypeDefIndex: 5265
        private sealed class <>c__DisplayClass25_0
        {
            Type#41975 <>4__this; // 0x040041BE
            Type#45727 playerID; // 0x040041BF
            public System.Void .ctor(); // 0x060087C1
            internal System.Boolean <ObserveRemoteSpeaker>b__0(System.Int32 x); // 0x060087C2
            internal UnityEngine.AudioSource <ObserveRemoteSpeaker>b__1(System.Int32 x); // 0x060087C3
        }
    }

    // Token: 0x02001494 | TypeDefIndex: 5267
    public enum VoiceChatMode
    {
        Type#38121 value__; // 0x040041C0
        Type#49352 VoiceActivity; // 0x040041C1
        Type#49352 PushToTalk; // 0x040041C2
    }

    // Token: 0x02001495 | TypeDefIndex: 5270
    public class VoiceChatService : BusinessTour.Entity, BusinessTour.VoiceChat.IVoiceChatService, BusinessTour.VoiceChat.IReadOnlyVoiceChatService, System.IDisposable
    {
        Type#38124 CHECK_MICROPHONE_THRESHOLD; // 0x040041C3
        Type#30331 _disposables; // 0x040041C4
        Type#21606 _enabled; // 0x040041C5
        Type#21610 _volume; // 0x040041C6
        Type#21638 _mode; // 0x040041C7
        Type#21629 _selectedMicrophone; // 0x040041C8
        Type#21610 _gain; // 0x040041C9
        Type#21610 _sensitivity; // 0x040041CA
        Type#21639 _speakerMode; // 0x040041CB
        Type#21606 _withoutMicrophone; // 0x040041CC
        Type#21606 _uiDisabled; // 0x040041CD
        Type#21579 _devices; // 0x040041CE
        Type#18334 _mutedUsers; // 0x040041CF
        Type#49345 _defs; // 0x040041D0
        Type#18502 _match1x1SpeakerModes; // 0x040041D1
        Type#18502 _match2x2SpeakerModes; // 0x040041D2
        Type#30757 _checkMicrophoneRoutine; // 0x040041D3
        Type#38101 _checkMicrophoneCounter; // 0x040041D4
        Type#16426 Enabled { get; } // 0x170022EC
        Type#16431 Volume { get; } // 0x170022ED
        Type#16447 Mode { get; } // 0x170022EE
        Type#16442 SelectedMicrophone { get; } // 0x170022EF
        Type#16431 Gain { get; } // 0x170022F0
        Type#16431 Sensitivity { get; } // 0x170022F1
        Type#16448 SpeakerMode { get; } // 0x170022F2
        Type#16426 WithoutMicrophone { get; } // 0x170022F3
        Type#16426 UIDisabled { get; } // 0x170022F4
        Type#16411 Devices { get; } // 0x170022F5
        System.Boolean IsAvailable { get; } // 0x170022F6
        public virtual Type#16426 get_Enabled(); // 0x060087C4
        public virtual Type#16431 get_Volume(); // 0x060087C5
        public virtual Type#16447 get_Mode(); // 0x060087C6
        public virtual Type#16442 get_SelectedMicrophone(); // 0x060087C7
        public virtual Type#16431 get_Gain(); // 0x060087C8
        public virtual Type#16431 get_Sensitivity(); // 0x060087C9
        public virtual Type#16448 get_SpeakerMode(); // 0x060087CA
        public virtual Type#16426 get_WithoutMicrophone(); // 0x060087CB
        public virtual Type#16426 get_UIDisabled(); // 0x060087CC
        public virtual Type#16411 get_Devices(); // 0x060087CD
        public virtual System.Boolean get_IsAvailable(); // 0x060087CE
        public System.Void .ctor(BusinessTour.IContext context, BusinessTour.Defs.VoiceChat.VoiceChatDefinition defs); // 0x060087CF
        public System.Void LoadValues(); // 0x060087D0
        public System.Void Initialize(); // 0x060087D1
        private System.Collections.IEnumerator CheckMicrophoneRoutine(); // 0x060087D2
        public virtual System.Boolean CheckHasPermission(); // 0x060087D3
        public virtual Type#12514 GetMutedPlayers(); // 0x060087D4
        public virtual System.Void TrackMutedPlayers(Type#12514 players); // 0x060087D5
        public virtual System.Void CheckPermissionOnLoad(); // 0x060087D6
        private System.Void OnPermissionStatusChange(System.Boolean permissionGranted); // 0x060087D7
        public virtual System.Void SetEnabled(System.Boolean value); // 0x060087D8
        public virtual System.Void SetVolume(BusinessTour.Decibell value); // 0x060087D9
        public virtual System.Void SetMode(BusinessTour.VoiceChat.VoiceChatMode value); // 0x060087DA
        public virtual System.Void SetDevice(System.String device); // 0x060087DB
        public virtual System.Void SetGain(BusinessTour.Decibell value); // 0x060087DC
        public virtual System.Void SetSensitivity(BusinessTour.Decibell value); // 0x060087DD
        public virtual System.Void SetUiDisabled(System.Boolean value); // 0x060087DE
        public virtual System.Void SetNoMicrophone(System.Boolean value); // 0x060087DF
        public virtual System.Void ResetSpeakerMode(System.Boolean modeTwoWithTwo); // 0x060087E0
        public virtual System.Void SwitchSpeakerMode(System.Boolean modeTwoWithTwo); // 0x060087E1
        public virtual System.Void ChangeMutedStateForNetPlayer(System.String id, System.Boolean doMute, System.Boolean addToBlockList); // 0x060087E2
        public virtual System.Boolean IsNetPlayerMutedByBlockList(System.String id); // 0x060087E3
        public virtual System.Void ChangeMicrophoneState(); // 0x060087E4
        public virtual System.Void DisplayEnableMicrophoneMessage(); // 0x060087E5
        public virtual System.Void ChangeMicrophoneState(System.Boolean enable); // 0x060087E6
        public virtual System.Void ResetVoiceChatSettings(); // 0x060087E7
        private System.Void SetSpeakerMode(Type#13774 speakerModes); // 0x060087E8
        private System.Void MicrophoneChangeDetected(System.Boolean causedByDeviceChange); // 0x060087E9
        private System.Void OnCurrentSpeakerModeChange(BusinessTour.VoiceChat.VoiceChatSpeakerMode value); // 0x060087EA
        private System.Boolean GetValueToSetInMicrophoneTransmission(); // 0x060087EB
        public virtual System.Void Dispose(); // 0x060087EC
        private System.Void <Initialize>b__42_0(System.Boolean x); // 0x060087ED
        private System.Boolean <Initialize>b__42_2(System.Boolean x); // 0x060087EE
        private System.Void <Initialize>b__42_3(System.Boolean x); // 0x060087EF
        private System.Boolean <Initialize>b__42_4(System.Boolean x); // 0x060087F0
        private System.Void <Initialize>b__42_5(System.Boolean x); // 0x060087F1
        private System.Void <Initialize>b__42_6(BusinessTour.Decibell x); // 0x060087F2
        private System.Void <Initialize>b__42_8(BusinessTour.VoiceChat.VoiceChatMode x); // 0x060087F3
        private System.Void <Initialize>b__42_10(BusinessTour.VoiceChat.VoiceChatMode x); // 0x060087F4
        private System.Void <Initialize>b__42_12(System.String x); // 0x060087F5
        private System.Void <Initialize>b__42_13(System.Boolean x); // 0x060087F6
        private System.Void <Initialize>b__42_15(System.Boolean x); // 0x060087F7
        private System.Void <Initialize>b__42_17(BusinessTour.Decibell x); // 0x060087F8
        private System.Void <Initialize>b__42_18(BusinessTour.Decibell x); // 0x060087F9
        private System.Void <Initialize>b__42_19(BusinessTour.Decibell x); // 0x060087FA
        private System.Void <Initialize>b__42_20(BusinessTour.Decibell x); // 0x060087FB
        private System.Void <MicrophoneChangeDetected>b__66_0(System.String x); // 0x060087FC
        private System.Void <MicrophoneChangeDetected>b__66_1(System.String x); // 0x060087FD

        // Token: 0x02001496 | TypeDefIndex: 5268
        private sealed class <>c
        {
            Type#58928 <>9; // 0x040041D5
            Type#6228 <>9__42_1; // 0x040041D6
            Type#6290 <>9__42_7; // 0x040041D7
            Type#6885 <>9__42_9; // 0x040041D8
            Type#6886 <>9__42_11; // 0x040041D9
            Type#6228 <>9__42_14; // 0x040041DA
            Type#6228 <>9__42_16; // 0x040041DB
            private static System.Void .cctor(); // 0x060087FE
            public System.Void .ctor(); // 0x060087FF
            internal System.Void <Initialize>b__42_1(System.Boolean x); // 0x06008800
            internal System.Void <Initialize>b__42_7(BusinessTour.Decibell x); // 0x06008801
            internal System.Void <Initialize>b__42_9(BusinessTour.VoiceChat.VoiceChatMode x); // 0x06008802
            internal System.Void <Initialize>b__42_11(BusinessTour.VoiceChat.VoiceChatSpeakerMode x); // 0x06008803
            internal System.Void <Initialize>b__42_14(System.Boolean x); // 0x06008804
            internal System.Void <Initialize>b__42_16(System.Boolean x); // 0x06008805
        }

        // Token: 0x02001497 | TypeDefIndex: 5269
        private sealed class <CheckMicrophoneRoutine>d__43 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040041DC
            Type#41085 <>2__current; // 0x040041DD
            Type#49355 <>4__this; // 0x040041DE
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170022F7
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170022F8
            public System.Void .ctor(System.Int32 <>1__state); // 0x06008806
            private virtual System.Void System.IDisposable.Dispose(); // 0x06008807
            private virtual System.Boolean MoveNext(); // 0x06008808
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06008809
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600880A
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600880B
        }
    }

    // Token: 0x02001498 | TypeDefIndex: 5271
    public class VoiceChatSpeakerData
    {
        Type#38101 <SpeakerID>k__BackingField; // 0x040041DF
        Type#45723 <PlayerID>k__BackingField; // 0x040041E0
        System.Int32 SpeakerID { get; set; } // 0x170022F9
        System.String PlayerID { get; set; } // 0x170022FA
        public System.Int32 get_SpeakerID(); // 0x0600880C
        private System.Void set_SpeakerID(System.Int32 value); // 0x0600880D
        public System.String get_PlayerID(); // 0x0600880E
        private System.Void set_PlayerID(System.String value); // 0x0600880F
        public System.Void .ctor(System.Int32 speakerID, System.String playerID); // 0x06008810
    }

    // Token: 0x02001499 | TypeDefIndex: 5272
    public enum VoiceChatSpeakerMode
    {
        Type#38121 value__; // 0x040041E1
        Type#49361 Disabled; // 0x040041E2
        Type#49361 Team; // 0x040041E3
        Type#49361 All; // 0x040041E4
        Type#49361 Enabled; // 0x040041E5
    }

}