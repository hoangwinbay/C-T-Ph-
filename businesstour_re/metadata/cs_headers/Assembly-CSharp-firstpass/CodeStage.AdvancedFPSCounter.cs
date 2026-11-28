// Assembly: Assembly-CSharp-firstpass.dll

namespace CodeStage.AdvancedFPSCounter
{
    // Token: 0x020003A2 | TypeDefIndex: 14556
    public class AFPSCounter : UnityEngine.MonoBehaviour
    {
        Type#45744 MENU_PATH; // 0x04000A1F
        Type#45744 COMPONENT_NAME; // 0x04000A20
        Type#45745 LOG_PREFIX; // 0x04000A21
        Type#29721 NEW_LINE; // 0x04000A22
        Type#29721 SPACE; // 0x04000A23
        Type#32997 fpsCounter; // 0x04000A24
        Type#39958 memoryCounter; // 0x04000A25
        Type#31810 deviceInfoCounter; // 0x04000A26
        Type#38680 hotKey; // 0x04000A27
        Type#28953 circleGesture; // 0x04000A28
        Type#28953 hotKeyCtrl; // 0x04000A29
        Type#28953 hotKeyShift; // 0x04000A2A
        Type#28953 hotKeyAlt; // 0x04000A2B
        Type#28949 keepAlive; // 0x04000A2C
        Type#29434 canvas; // 0x04000A2D
        Type#29444 canvasScaler; // 0x04000A2E
        Type#28949 externalCanvas; // 0x04000A2F
        Type#26122 labels; // 0x04000A30
        Type#38101 anchorsCount; // 0x04000A31
        Type#38101 cachedVSync; // 0x04000A32
        Type#38101 cachedFrameRate; // 0x04000A33
        Type#28949 inited; // 0x04000A34
        Type#18482 gesturePoints; // 0x04000A35
        Type#38101 gestureCount; // 0x04000A36
        Type#41465 operationMode; // 0x04000A37
        Type#28949 forceFrameRate; // 0x04000A38
        Type#38101 forcedFrameRate; // 0x04000A39
        Type#28949 background; // 0x04000A3A
        Type#30099 backgroundColor; // 0x04000A3B
        Type#38101 backgroundPadding; // 0x04000A3C
        Type#28949 shadow; // 0x04000A3D
        Type#30099 shadowColor; // 0x04000A3E
        Type#49075 shadowDistance; // 0x04000A3F
        Type#28949 outline; // 0x04000A40
        Type#30099 outlineColor; // 0x04000A41
        Type#49075 outlineDistance; // 0x04000A42
        Type#28949 autoScale; // 0x04000A43
        Type#44806 scaleFactor; // 0x04000A44
        Type#33360 labelsFont; // 0x04000A45
        Type#38101 fontSize; // 0x04000A46
        Type#44806 lineSpacing; // 0x04000A47
        Type#38101 countersSpacing; // 0x04000A48
        Type#49075 paddingOffset; // 0x04000A49
        Type#28949 pixelPerfect; // 0x04000A4A
        Type#38101 sortingOrder; // 0x04000A4B
        Type#27316 <Instance>k__BackingField; // 0x04000A4C
        System.Boolean KeepAlive { get; } // 0x17000141
        CodeStage.AdvancedFPSCounter.OperationMode OperationMode { get; set; } // 0x17000142
        System.Boolean ForceFrameRate { get; set; } // 0x17000143
        System.Int32 ForcedFrameRate { get; set; } // 0x17000144
        System.Boolean Background { get; set; } // 0x17000145
        UnityEngine.Color BackgroundColor { get; set; } // 0x17000146
        System.Int32 BackgroundPadding { get; set; } // 0x17000147
        System.Boolean Shadow { get; set; } // 0x17000148
        UnityEngine.Color ShadowColor { get; set; } // 0x17000149
        UnityEngine.Vector2 ShadowDistance { get; set; } // 0x1700014A
        System.Boolean Outline { get; set; } // 0x1700014B
        UnityEngine.Color OutlineColor { get; set; } // 0x1700014C
        UnityEngine.Vector2 OutlineDistance { get; set; } // 0x1700014D
        System.Boolean AutoScale { get; set; } // 0x1700014E
        System.Single ScaleFactor { get; set; } // 0x1700014F
        UnityEngine.Font LabelsFont { get; set; } // 0x17000150
        System.Int32 FontSize { get; set; } // 0x17000151
        System.Single LineSpacing { get; set; } // 0x17000152
        System.Int32 CountersSpacing { get; set; } // 0x17000153
        UnityEngine.Vector2 PaddingOffset { get; set; } // 0x17000154
        System.Boolean PixelPerfect { get; set; } // 0x17000155
        System.Int32 SortingOrder { get; set; } // 0x17000156
        CodeStage.AdvancedFPSCounter.AFPSCounter Instance { get; set; } // 0x17000157
        public System.Boolean get_KeepAlive(); // 0x0600127F
        public CodeStage.AdvancedFPSCounter.OperationMode get_OperationMode(); // 0x06001280
        public System.Void set_OperationMode(CodeStage.AdvancedFPSCounter.OperationMode value); // 0x06001281
        public System.Boolean get_ForceFrameRate(); // 0x06001282
        public System.Void set_ForceFrameRate(System.Boolean value); // 0x06001283
        public System.Int32 get_ForcedFrameRate(); // 0x06001284
        public System.Void set_ForcedFrameRate(System.Int32 value); // 0x06001285
        public System.Boolean get_Background(); // 0x06001286
        public System.Void set_Background(System.Boolean value); // 0x06001287
        public UnityEngine.Color get_BackgroundColor(); // 0x06001288
        public System.Void set_BackgroundColor(UnityEngine.Color value); // 0x06001289
        public System.Int32 get_BackgroundPadding(); // 0x0600128A
        public System.Void set_BackgroundPadding(System.Int32 value); // 0x0600128B
        public System.Boolean get_Shadow(); // 0x0600128C
        public System.Void set_Shadow(System.Boolean value); // 0x0600128D
        public UnityEngine.Color get_ShadowColor(); // 0x0600128E
        public System.Void set_ShadowColor(UnityEngine.Color value); // 0x0600128F
        public UnityEngine.Vector2 get_ShadowDistance(); // 0x06001290
        public System.Void set_ShadowDistance(UnityEngine.Vector2 value); // 0x06001291
        public System.Boolean get_Outline(); // 0x06001292
        public System.Void set_Outline(System.Boolean value); // 0x06001293
        public UnityEngine.Color get_OutlineColor(); // 0x06001294
        public System.Void set_OutlineColor(UnityEngine.Color value); // 0x06001295
        public UnityEngine.Vector2 get_OutlineDistance(); // 0x06001296
        public System.Void set_OutlineDistance(UnityEngine.Vector2 value); // 0x06001297
        public System.Boolean get_AutoScale(); // 0x06001298
        public System.Void set_AutoScale(System.Boolean value); // 0x06001299
        public System.Single get_ScaleFactor(); // 0x0600129A
        public System.Void set_ScaleFactor(System.Single value); // 0x0600129B
        public UnityEngine.Font get_LabelsFont(); // 0x0600129C
        public System.Void set_LabelsFont(UnityEngine.Font value); // 0x0600129D
        public System.Int32 get_FontSize(); // 0x0600129E
        public System.Void set_FontSize(System.Int32 value); // 0x0600129F
        public System.Single get_LineSpacing(); // 0x060012A0
        public System.Void set_LineSpacing(System.Single value); // 0x060012A1
        public System.Int32 get_CountersSpacing(); // 0x060012A2
        public System.Void set_CountersSpacing(System.Int32 value); // 0x060012A3
        public UnityEngine.Vector2 get_PaddingOffset(); // 0x060012A4
        public System.Void set_PaddingOffset(UnityEngine.Vector2 value); // 0x060012A5
        public System.Boolean get_PixelPerfect(); // 0x060012A6
        public System.Void set_PixelPerfect(System.Boolean value); // 0x060012A7
        public System.Int32 get_SortingOrder(); // 0x060012A8
        public System.Void set_SortingOrder(System.Int32 value); // 0x060012A9
        private System.Void .ctor(); // 0x060012AA
        public static CodeStage.AdvancedFPSCounter.AFPSCounter get_Instance(); // 0x060012AB
        private static System.Void set_Instance(CodeStage.AdvancedFPSCounter.AFPSCounter value); // 0x060012AC
        private static CodeStage.AdvancedFPSCounter.AFPSCounter GetOrCreateInstance(System.Boolean keepAlive); // 0x060012AD
        public static CodeStage.AdvancedFPSCounter.AFPSCounter AddToScene(); // 0x060012AE
        public static CodeStage.AdvancedFPSCounter.AFPSCounter AddToScene(System.Boolean keepAlive); // 0x060012AF
        public static System.Void Dispose(); // 0x060012B0
        internal static System.String Color32ToHex(UnityEngine.Color32 color); // 0x060012B1
        private static CodeStage.AdvancedFPSCounter.AFPSCounter CreateInScene(Type#28971 lookForExistingContainer); // 0x060012B2
        private System.Void Awake(); // 0x060012B3
        private System.Void Start(); // 0x060012B4
        private System.Void Update(); // 0x060012B5
        private System.Void OnLevelWasLoadedNew(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode); // 0x060012B6
        private System.Void OnLevelLoadedCallback(); // 0x060012B7
        private System.Void OnEnable(); // 0x060012B8
        private System.Void OnDisable(); // 0x060012B9
        private System.Void OnDestroy(); // 0x060012BA
        internal System.Void MakeDrawableLabelDirty(CodeStage.AdvancedFPSCounter.Labels.LabelAnchor anchor); // 0x060012BB
        internal System.Void UpdateTexts(); // 0x060012BC
        private System.Void ConfigureCanvas(); // 0x060012BD
        private System.Void ConfigureLabels(); // 0x060012BE
        private System.Void DisposeInternal(); // 0x060012BF
        private System.Void ProcessHotKey(); // 0x060012C0
        private System.Boolean CircleGestureMade(); // 0x060012C1
        private System.Void SwitchCounter(); // 0x060012C2
        private System.Void ActivateCounters(); // 0x060012C3
        private System.Void DeactivateCounters(); // 0x060012C4
        private System.Void RefreshForcedFrameRate(); // 0x060012C5
        private System.Void RefreshForcedFrameRate(System.Boolean disabling); // 0x060012C6
    }

    // Token: 0x020003A3 | TypeDefIndex: 14557
    public enum FPSLevel
    {
        Type#29253 value__; // 0x04000A4D
        Type#33000 Normal; // 0x04000A4E
        Type#33000 Warning; // 0x04000A4F
        Type#33000 Critical; // 0x04000A50
    }

    // Token: 0x020003A4 | TypeDefIndex: 14558
    public enum OperationMode
    {
        Type#29253 value__; // 0x04000A51
        Type#41466 Disabled; // 0x04000A52
        Type#41466 Background; // 0x04000A53
        Type#41466 Normal; // 0x04000A54
    }

    // Token: 0x020003A5 | TypeDefIndex: 14559
    internal class UIUtils
    {
        internal static System.Void ResetRectTransform(UnityEngine.RectTransform rectTransform); // 0x060012C7
        public System.Void .ctor(); // 0x060012C8
    }

    // Token: 0x020003A6 | TypeDefIndex: 14560
    public class WaitForSecondsUnscaled : UnityEngine.CustomYieldInstruction
    {
        Type#44814 waitTime; // 0x04000A55
        Type#44806 runUntil; // 0x04000A56
        System.Boolean keepWaiting { get; } // 0x17000158
        public virtual System.Boolean get_keepWaiting(); // 0x060012C9
        public System.Void Reset(); // 0x060012CA
        public System.Void .ctor(System.Single time); // 0x060012CB
    }

}