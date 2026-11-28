// Assembly: Assembly-CSharp.dll

namespace GAFInternal.Core
{
    // Token: 0x020003B9 | TypeDefIndex: 955
    public class GAFMovieClipInternal`1 : GAFInternal.Core.GAFBaseClip, GAFInternal.Core.IGAFMovieClip, GAFInternal.Core.IGAFBaseClip
    {
        Type#38101 m_ClipVersion; // 0x04000964
        Type#38101 m_SequenceIndex; // 0x04000965
        Type#2199 m_ObjectsManager; // 0x04000966
        Type#28949 m_IsPlaying; // 0x04000967
        Type#28949 m_ContiniousPlaying; // 0x04000968
        Type#28949 m_IsFirstFrame; // 0x04000969
        Type#44806 m_Stopwatch; // 0x0400096A
        Type#44806 m_StoredTime; // 0x0400096B
        Type#44806 m_PreviouseUpdateTime; // 0x0400096C
        Type#48194 m_TargetFrame; // 0x0400096D
        Type#6518 on_start_play; // 0x0400096E
        Type#6518 on_stop_play; // 0x0400096F
        Type#6518 on_goto; // 0x04000970
        Type#6518 on_sequence_change; // 0x04000971
        Type#6518 on_clear; // 0x04000972
        System.UInt32 currentSequenceIndex { get; set; } // 0x170001A0
        GAFInternal.Data.GAFSequenceData currentSequence { get; } // 0x170001A1
        event Type#6517 on_start_play; // 0x1400002F
        event Type#6517 on_stop_play; // 0x14000030
        event Type#6517 on_goto; // 0x14000031
        event Type#6517 on_sequence_change; // 0x14000032
        event Type#6517 on_clear; // 0x14000033
        public virtual System.Void play(); // 0x060011DF
        public virtual System.Void pause(); // 0x060011E0
        public virtual System.Void stop(); // 0x060011E1
        public virtual System.Void gotoAndStop(System.UInt32 _FrameNumber); // 0x060011E2
        public virtual System.Void gotoAndPlay(System.UInt32 _FrameNumber); // 0x060011E3
        public virtual System.String sequenceIndexToName(System.UInt32 _Index); // 0x060011E4
        public virtual System.UInt32 sequenceNameToIndex(System.String _Name); // 0x060011E5
        public virtual System.Void setSequence(System.String _SequenceName, System.Boolean _PlayImmediately); // 0x060011E6
        public virtual System.Void setDefaultSequence(System.Boolean _PlayImmediately); // 0x060011E7
        public virtual System.UInt32 getCurrentSequenceIndex(); // 0x060011E8
        public virtual System.UInt32 getCurrentFrameNumber(); // 0x060011E9
        public virtual System.UInt32 getFramesCount(); // 0x060011EA
        public virtual GAFInternal.Core.GAFWrapMode getAnimationWrapMode(); // 0x060011EB
        public virtual System.Void setAnimationWrapMode(GAFInternal.Core.GAFWrapMode _Mode); // 0x060011EC
        public virtual System.Boolean isPlaying(); // 0x060011ED
        public virtual System.Single duration(); // 0x060011EE
        public System.Void add_on_start_play(Type#6517 value); // 0x060011EF
        public System.Void remove_on_start_play(Type#6517 value); // 0x060011F0
        public System.Void add_on_stop_play(Type#6517 value); // 0x060011F1
        public System.Void remove_on_stop_play(Type#6517 value); // 0x060011F2
        public System.Void add_on_goto(Type#6517 value); // 0x060011F3
        public System.Void remove_on_goto(Type#6517 value); // 0x060011F4
        public System.Void add_on_sequence_change(Type#6517 value); // 0x060011F5
        public System.Void remove_on_sequence_change(Type#6517 value); // 0x060011F6
        public System.Void add_on_clear(Type#6517 value); // 0x060011F7
        public System.Void remove_on_clear(Type#6517 value); // 0x060011F8
        public virtual System.Void initialize(GAFInternal.Assets.GAFAnimationAssetInternal _Asset, System.Int32 _TimelineID); // 0x060011F9
        public virtual System.Void reload(); // 0x060011FA
        public System.Void cacheAllStates(); // 0x060011FB
        protected virtual System.Void setState(Type#24580 _State, Type#8624 _Objects); // 0x060011FC
        public virtual GAFInternal.Objects.IGAFObject getObject(System.UInt32 _ID); // 0x060011FD
        public virtual System.Int32 getObjectsCount(); // 0x060011FE
        public virtual System.Void clear(System.Boolean destroyChildren); // 0x060011FF
        public virtual System.Void cleanView(); // 0x06001200
        public System.UInt32 get_currentSequenceIndex(); // 0x06001201
        protected System.Void set_currentSequenceIndex(System.UInt32 value); // 0x06001202
        public GAFInternal.Data.GAFSequenceData get_currentSequence(); // 0x06001203
        private System.Void FixedUpdate(); // 0x06001204
        private System.Void Update(); // 0x06001205
        protected virtual System.Void Start(); // 0x06001206
        private System.Void OnDestroy(); // 0x06001207
        private System.Void OnApplicationFocus(System.Boolean _FocusStatus); // 0x06001208
        private System.Void OnApplicationPause(System.Boolean _PauseStatus); // 0x06001209
        private System.Void EditorUpdate(); // 0x0600120A
        private System.Void OnUpdate(System.Single _TimeDelta); // 0x0600120B
        private System.Void updateToFrame(System.UInt32 _FrameNumber, System.Boolean _RefreshStates); // 0x0600120C
        private System.Void objManagerUpdateToFrame(System.UInt32 _FrameNumber, System.Boolean _RefreshStates); // 0x0600120D
        private System.Void setPlaying(System.Boolean _IsPlay); // 0x0600120E
        public virtual System.Void onTransformChanged(TransformType _Type); // 0x0600120F
        public virtual System.Void onGeometryChanged(); // 0x06001210
        public virtual System.Void onVisibilityChanged(); // 0x06001211
        public virtual System.Void onColorChanged(); // 0x06001212
        public virtual System.Void onMaskingChanged(); // 0x06001213
        private System.Void upgrade(); // 0x06001214
        public System.Void .ctor(); // 0x06001215
        private virtual System.Void GAFInternal.Core.IGAFBaseClip.removeTrigger(System.Int32 _ID); // 0x06001216
        private virtual System.Void GAFInternal.Core.IGAFBaseClip.removeAllTriggers(System.UInt32 _FrameNumber); // 0x06001217
        private virtual System.Void GAFInternal.Core.IGAFBaseClip.removeAllTriggers(); // 0x06001218

        // Token: 0x020003BA | TypeDefIndex: 952
        private sealed class <>c__DisplayClass16_0
        {
            Type#45727 _Name; // 0x04000973
            public System.Void .ctor(); // 0x06001219
            internal System.Boolean <sequenceNameToIndex>b__0(GAFInternal.Data.GAFSequenceData __sequence); // 0x0600121A
        }

        // Token: 0x020003BB | TypeDefIndex: 953
        private sealed class <>c__DisplayClass61_0
        {
            Type#33708 tempFrame; // 0x04000974
            Type#21362 <>9__0; // 0x04000975
            public System.Void .ctor(); // 0x0600121B
            internal System.Boolean <OnUpdate>b__0(FrameAudioData x); // 0x0600121C
        }

        // Token: 0x020003BC | TypeDefIndex: 954
        private sealed class <>c__DisplayClass61_1
        {
            Type#33754 soundEvent; // 0x04000976
            public System.Void .ctor(); // 0x0600121D
            internal System.Boolean <OnUpdate>b__1(AudioData x); // 0x0600121E
        }
    }

}