// Assembly: Assembly-CSharp-firstpass.dll

namespace CodeStage.AdvancedFPSCounter.CountersData
{
    // Token: 0x020003AA | TypeDefIndex: 14564
    public abstract class BaseCounterData
    {
        Type#45746 BOLD_START; // 0x04000A74
        Type#45746 BOLD_END; // 0x04000A75
        Type#45746 ITALIC_START; // 0x04000A76
        Type#45746 ITALIC_END; // 0x04000A77
        Type#45752 text; // 0x04000A78
        Type#28950 dirty; // 0x04000A79
        Type#27315 main; // 0x04000A7A
        Type#45725 colorCached; // 0x04000A7B
        Type#28951 inited; // 0x04000A7C
        Type#28951 enabled; // 0x04000A7D
        Type#38754 anchor; // 0x04000A7E
        Type#30101 color; // 0x04000A7F
        Type#33399 style; // 0x04000A80
        Type#45725 extraText; // 0x04000A81
        System.Boolean Enabled { get; set; } // 0x17000159
        CodeStage.AdvancedFPSCounter.Labels.LabelAnchor Anchor { get; set; } // 0x1700015A
        UnityEngine.Color Color { get; set; } // 0x1700015B
        UnityEngine.FontStyle Style { get; set; } // 0x1700015C
        System.String ExtraText { get; set; } // 0x1700015D
        public System.Boolean get_Enabled(); // 0x060012E6
        public System.Void set_Enabled(System.Boolean value); // 0x060012E7
        public CodeStage.AdvancedFPSCounter.Labels.LabelAnchor get_Anchor(); // 0x060012E8
        public System.Void set_Anchor(CodeStage.AdvancedFPSCounter.Labels.LabelAnchor value); // 0x060012E9
        public UnityEngine.Color get_Color(); // 0x060012EA
        public System.Void set_Color(UnityEngine.Color value); // 0x060012EB
        public UnityEngine.FontStyle get_Style(); // 0x060012EC
        public System.Void set_Style(UnityEngine.FontStyle value); // 0x060012ED
        public System.String get_ExtraText(); // 0x060012EE
        public System.Void set_ExtraText(System.String value); // 0x060012EF
        public System.Void Refresh(); // 0x060012F0
        internal virtual System.Void UpdateValue(); // 0x060012F1
        internal abstract System.Void UpdateValue(System.Boolean force); // 0x060012F2
        internal System.Void Init(CodeStage.AdvancedFPSCounter.AFPSCounter reference); // 0x060012F3
        internal System.Void Dispose(); // 0x060012F4
        internal virtual System.Void Activate(); // 0x060012F5
        internal virtual System.Void Deactivate(); // 0x060012F6
        protected virtual System.Void PerformInitActions(); // 0x060012F7
        protected virtual System.Void PerformActivationActions(); // 0x060012F8
        protected virtual System.Void PerformDeActivationActions(); // 0x060012F9
        protected abstract System.Boolean HasData(); // 0x060012FA
        protected abstract System.Void CacheCurrentColor(); // 0x060012FB
        protected System.Void ApplyTextStyles(); // 0x060012FC
        protected System.Void .ctor(); // 0x060012FD
    }

    // Token: 0x020003AB | TypeDefIndex: 14565
    public abstract class UpdatebleCounterData : CodeStage.AdvancedFPSCounter.CountersData.BaseCounterData
    {
        Type#30758 updateCoroutine; // 0x04000A82
        Type#49425 cachedWaitForSecondsUnscaled; // 0x04000A83
        Type#44808 updateInterval; // 0x04000A84
        System.Single UpdateInterval { get; set; } // 0x1700015E
        public System.Single get_UpdateInterval(); // 0x060012FE
        public System.Void set_UpdateInterval(System.Single value); // 0x060012FF
        protected virtual System.Void PerformInitActions(); // 0x06001300
        protected virtual System.Void PerformActivationActions(); // 0x06001301
        protected virtual System.Void PerformDeActivationActions(); // 0x06001302
        protected abstract System.Collections.IEnumerator UpdateCounter(); // 0x06001303
        private System.Void StartUpdateCoroutine(); // 0x06001304
        private System.Void StoptUpdateCoroutine(); // 0x06001305
        private System.Void CacheWaitForSeconds(); // 0x06001306
        protected System.Void .ctor(); // 0x06001307
    }

    // Token: 0x020003AC | TypeDefIndex: 14566
    public class DeviceInfoCounterData : CodeStage.AdvancedFPSCounter.CountersData.BaseCounterData
    {
        Type#28949 platform; // 0x04000A85
        Type#28949 cpuModel; // 0x04000A86
        Type#28949 gpuModel; // 0x04000A87
        Type#28949 gpuApi; // 0x04000A88
        Type#28949 gpuSpec; // 0x04000A89
        Type#28949 ramSize; // 0x04000A8A
        Type#28949 screenData; // 0x04000A8B
        Type#28949 deviceModel; // 0x04000A8C
        Type#45723 <LastValue>k__BackingField; // 0x04000A8D
        System.Boolean Platform { get; set; } // 0x1700015F
        System.Boolean CpuModel { get; set; } // 0x17000160
        System.Boolean GpuModel { get; set; } // 0x17000161
        System.Boolean GpuApi { get; set; } // 0x17000162
        System.Boolean GpuSpec { get; set; } // 0x17000163
        System.Boolean RamSize { get; set; } // 0x17000164
        System.Boolean ScreenData { get; set; } // 0x17000165
        System.Boolean DeviceModel { get; set; } // 0x17000166
        System.String LastValue { get; set; } // 0x17000167
        public System.Boolean get_Platform(); // 0x06001308
        public System.Void set_Platform(System.Boolean value); // 0x06001309
        public System.Boolean get_CpuModel(); // 0x0600130A
        public System.Void set_CpuModel(System.Boolean value); // 0x0600130B
        public System.Boolean get_GpuModel(); // 0x0600130C
        public System.Void set_GpuModel(System.Boolean value); // 0x0600130D
        public System.Boolean get_GpuApi(); // 0x0600130E
        public System.Void set_GpuApi(System.Boolean value); // 0x0600130F
        public System.Boolean get_GpuSpec(); // 0x06001310
        public System.Void set_GpuSpec(System.Boolean value); // 0x06001311
        public System.Boolean get_RamSize(); // 0x06001312
        public System.Void set_RamSize(System.Boolean value); // 0x06001313
        public System.Boolean get_ScreenData(); // 0x06001314
        public System.Void set_ScreenData(System.Boolean value); // 0x06001315
        public System.Boolean get_DeviceModel(); // 0x06001316
        public System.Void set_DeviceModel(System.Boolean value); // 0x06001317
        public System.String get_LastValue(); // 0x06001318
        private System.Void set_LastValue(System.String value); // 0x06001319
        internal System.Void .ctor(); // 0x0600131A
        internal virtual System.Void UpdateValue(System.Boolean force); // 0x0600131B
        protected virtual System.Boolean HasData(); // 0x0600131C
        protected virtual System.Void CacheCurrentColor(); // 0x0600131D
    }

    // Token: 0x020003AD | TypeDefIndex: 14568
    public class FPSCounterData : CodeStage.AdvancedFPSCounter.CountersData.UpdatebleCounterData
    {
        Type#45744 COLOR_TEXT_START; // 0x04000A8E
        Type#45744 COLOR_TEXT_END; // 0x04000A8F
        Type#45744 FPS_TEXT_START; // 0x04000A90
        Type#45744 MS_TEXT_START; // 0x04000A91
        Type#45744 MS_TEXT_END; // 0x04000A92
        Type#45744 MIN_TEXT_START; // 0x04000A93
        Type#45744 MAX_TEXT_START; // 0x04000A94
        Type#45744 AVG_TEXT_START; // 0x04000A95
        Type#45744 RENDER_TEXT_START; // 0x04000A96
        Type#38105 warningLevelValue; // 0x04000A97
        Type#38105 criticalLevelValue; // 0x04000A98
        Type#28953 resetAverageOnNewScene; // 0x04000A99
        Type#28953 resetMinMaxOnNewScene; // 0x04000A9A
        Type#38105 minMaxIntervalsToSkip; // 0x04000A9B
        Type#6355 OnFPSLevelChange; // 0x04000A9C
        Type#44807 newValue; // 0x04000A9D
        Type#45723 colorCachedMs; // 0x04000A9E
        Type#45723 colorCachedMin; // 0x04000A9F
        Type#45723 colorCachedMax; // 0x04000AA0
        Type#45723 colorCachedAvg; // 0x04000AA1
        Type#45723 colorCachedRender; // 0x04000AA2
        Type#45723 colorWarningCached; // 0x04000AA3
        Type#45723 colorWarningCachedMs; // 0x04000AA4
        Type#45723 colorWarningCachedMin; // 0x04000AA5
        Type#45723 colorWarningCachedMax; // 0x04000AA6
        Type#45723 colorWarningCachedAvg; // 0x04000AA7
        Type#45723 colorCriticalCached; // 0x04000AA8
        Type#45723 colorCriticalCachedMs; // 0x04000AA9
        Type#45723 colorCriticalCachedMin; // 0x04000AAA
        Type#45723 colorCriticalCachedMax; // 0x04000AAB
        Type#45723 colorCriticalCachedAvg; // 0x04000AAC
        Type#38101 currentAverageSamples; // 0x04000AAD
        Type#44806 currentAverageRaw; // 0x04000AAE
        Type#26653 accumulatedAverageSamples; // 0x04000AAF
        Type#38101 minMaxIntervalsSkipped; // 0x04000AB0
        Type#44806 renderTimeBank; // 0x04000AB1
        Type#38101 previousFrameCount; // 0x04000AB2
        Type#28949 milliseconds; // 0x04000AB3
        Type#28949 average; // 0x04000AB4
        Type#28949 averageMilliseconds; // 0x04000AB5
        Type#28949 averageNewLine; // 0x04000AB6
        Type#38101 averageSamples; // 0x04000AB7
        Type#28949 minMax; // 0x04000AB8
        Type#28949 minMaxMilliseconds; // 0x04000AB9
        Type#28949 minMaxNewLine; // 0x04000ABA
        Type#28949 minMaxTwoLines; // 0x04000ABB
        Type#28949 render; // 0x04000ABC
        Type#28949 renderNewLine; // 0x04000ABD
        Type#28949 renderAutoAdd; // 0x04000ABE
        Type#30099 colorWarning; // 0x04000ABF
        Type#30099 colorCritical; // 0x04000AC0
        Type#30101 colorRender; // 0x04000AC1
        Type#38101 <LastValue>k__BackingField; // 0x04000AC2
        Type#44806 <LastMillisecondsValue>k__BackingField; // 0x04000AC3
        Type#44806 <LastRenderValue>k__BackingField; // 0x04000AC4
        Type#38101 <LastAverageValue>k__BackingField; // 0x04000AC5
        Type#44806 <LastAverageMillisecondsValue>k__BackingField; // 0x04000AC6
        Type#38101 <LastMinimumValue>k__BackingField; // 0x04000AC7
        Type#38101 <LastMaximumValue>k__BackingField; // 0x04000AC8
        Type#44806 <LastMinMillisecondsValue>k__BackingField; // 0x04000AC9
        Type#44806 <LastMaxMillisecondsValue>k__BackingField; // 0x04000ACA
        Type#32999 <CurrentFpsLevel>k__BackingField; // 0x04000ACB
        System.Boolean Milliseconds { get; set; } // 0x17000168
        System.Boolean Average { get; set; } // 0x17000169
        System.Boolean AverageMilliseconds { get; set; } // 0x1700016A
        System.Boolean AverageNewLine { get; set; } // 0x1700016B
        System.Int32 AverageSamples { get; set; } // 0x1700016C
        System.Boolean MinMax { get; set; } // 0x1700016D
        System.Boolean MinMaxMilliseconds { get; set; } // 0x1700016E
        System.Boolean MinMaxNewLine { get; set; } // 0x1700016F
        System.Boolean MinMaxTwoLines { get; set; } // 0x17000170
        System.Boolean Render { get; set; } // 0x17000171
        System.Boolean RenderNewLine { get; set; } // 0x17000172
        System.Boolean RenderAutoAdd { get; set; } // 0x17000173
        UnityEngine.Color ColorWarning { get; set; } // 0x17000174
        UnityEngine.Color ColorCritical { get; set; } // 0x17000175
        UnityEngine.Color ColorRender { get; set; } // 0x17000176
        System.Int32 LastValue { get; set; } // 0x17000177
        System.Single LastMillisecondsValue { get; set; } // 0x17000178
        System.Single LastRenderValue { get; set; } // 0x17000179
        System.Int32 LastAverageValue { get; set; } // 0x1700017A
        System.Single LastAverageMillisecondsValue { get; set; } // 0x1700017B
        System.Int32 LastMinimumValue { get; set; } // 0x1700017C
        System.Int32 LastMaximumValue { get; set; } // 0x1700017D
        System.Single LastMinMillisecondsValue { get; set; } // 0x1700017E
        System.Single LastMaxMillisecondsValue { get; set; } // 0x1700017F
        CodeStage.AdvancedFPSCounter.FPSLevel CurrentFpsLevel { get; set; } // 0x17000180
        event Type#6354 OnFPSLevelChange; // 0x14000001
        public System.Void add_OnFPSLevelChange(Type#6354 value); // 0x0600131E
        public System.Void remove_OnFPSLevelChange(Type#6354 value); // 0x0600131F
        public System.Boolean get_Milliseconds(); // 0x06001320
        public System.Void set_Milliseconds(System.Boolean value); // 0x06001321
        public System.Boolean get_Average(); // 0x06001322
        public System.Void set_Average(System.Boolean value); // 0x06001323
        public System.Boolean get_AverageMilliseconds(); // 0x06001324
        public System.Void set_AverageMilliseconds(System.Boolean value); // 0x06001325
        public System.Boolean get_AverageNewLine(); // 0x06001326
        public System.Void set_AverageNewLine(System.Boolean value); // 0x06001327
        public System.Int32 get_AverageSamples(); // 0x06001328
        public System.Void set_AverageSamples(System.Int32 value); // 0x06001329
        public System.Boolean get_MinMax(); // 0x0600132A
        public System.Void set_MinMax(System.Boolean value); // 0x0600132B
        public System.Boolean get_MinMaxMilliseconds(); // 0x0600132C
        public System.Void set_MinMaxMilliseconds(System.Boolean value); // 0x0600132D
        public System.Boolean get_MinMaxNewLine(); // 0x0600132E
        public System.Void set_MinMaxNewLine(System.Boolean value); // 0x0600132F
        public System.Boolean get_MinMaxTwoLines(); // 0x06001330
        public System.Void set_MinMaxTwoLines(System.Boolean value); // 0x06001331
        public System.Boolean get_Render(); // 0x06001332
        public System.Void set_Render(System.Boolean value); // 0x06001333
        public System.Boolean get_RenderNewLine(); // 0x06001334
        public System.Void set_RenderNewLine(System.Boolean value); // 0x06001335
        public System.Boolean get_RenderAutoAdd(); // 0x06001336
        public System.Void set_RenderAutoAdd(System.Boolean value); // 0x06001337
        public UnityEngine.Color get_ColorWarning(); // 0x06001338
        public System.Void set_ColorWarning(UnityEngine.Color value); // 0x06001339
        public UnityEngine.Color get_ColorCritical(); // 0x0600133A
        public System.Void set_ColorCritical(UnityEngine.Color value); // 0x0600133B
        public UnityEngine.Color get_ColorRender(); // 0x0600133C
        public System.Void set_ColorRender(UnityEngine.Color value); // 0x0600133D
        public System.Int32 get_LastValue(); // 0x0600133E
        private System.Void set_LastValue(System.Int32 value); // 0x0600133F
        public System.Single get_LastMillisecondsValue(); // 0x06001340
        private System.Void set_LastMillisecondsValue(System.Single value); // 0x06001341
        public System.Single get_LastRenderValue(); // 0x06001342
        private System.Void set_LastRenderValue(System.Single value); // 0x06001343
        public System.Int32 get_LastAverageValue(); // 0x06001344
        private System.Void set_LastAverageValue(System.Int32 value); // 0x06001345
        public System.Single get_LastAverageMillisecondsValue(); // 0x06001346
        private System.Void set_LastAverageMillisecondsValue(System.Single value); // 0x06001347
        public System.Int32 get_LastMinimumValue(); // 0x06001348
        private System.Void set_LastMinimumValue(System.Int32 value); // 0x06001349
        public System.Int32 get_LastMaximumValue(); // 0x0600134A
        private System.Void set_LastMaximumValue(System.Int32 value); // 0x0600134B
        public System.Single get_LastMinMillisecondsValue(); // 0x0600134C
        private System.Void set_LastMinMillisecondsValue(System.Single value); // 0x0600134D
        public System.Single get_LastMaxMillisecondsValue(); // 0x0600134E
        private System.Void set_LastMaxMillisecondsValue(System.Single value); // 0x0600134F
        public CodeStage.AdvancedFPSCounter.FPSLevel get_CurrentFpsLevel(); // 0x06001350
        private System.Void set_CurrentFpsLevel(CodeStage.AdvancedFPSCounter.FPSLevel value); // 0x06001351
        internal System.Void .ctor(); // 0x06001352
        public System.Void ResetAverage(); // 0x06001353
        public System.Void ResetMinMax(Type#28971 withoutUpdate); // 0x06001354
        internal System.Void OnLevelLoadedCallback(); // 0x06001355
        internal System.Void AddRenderTime(System.Single time); // 0x06001356
        internal virtual System.Void UpdateValue(System.Boolean force); // 0x06001357
        protected virtual System.Void PerformActivationActions(); // 0x06001358
        protected virtual System.Void PerformDeActivationActions(); // 0x06001359
        protected virtual System.Collections.IEnumerator UpdateCounter(); // 0x0600135A
        protected virtual System.Boolean HasData(); // 0x0600135B
        protected virtual System.Void CacheCurrentColor(); // 0x0600135C
        protected System.Void CacheWarningColor(); // 0x0600135D
        protected System.Void CacheCriticalColor(); // 0x0600135E
        private System.Single GetAverageFromAccumulatedSamples(); // 0x0600135F
        private static System.Void TryToAddRenderRecorder(); // 0x06001360
        private static System.Void TryToRemoveRenderRecorder(); // 0x06001361

        // Token: 0x020003AE | TypeDefIndex: 14567
        private sealed class <UpdateCounter>d__147 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000ACC
            Type#41085 <>2__current; // 0x04000ACD
            Type#32997 <>4__this; // 0x04000ACE
            Type#44806 <previousUpdateTime>5__2; // 0x04000ACF
            Type#38101 <previousUpdateFrames>5__3; // 0x04000AD0
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000181
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000182
            public System.Void .ctor(System.Int32 <>1__state); // 0x06001362
            private virtual System.Void System.IDisposable.Dispose(); // 0x06001363
            private virtual System.Boolean MoveNext(); // 0x06001364
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06001365
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06001366
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06001367
        }
    }

    // Token: 0x020003AF | TypeDefIndex: 14570
    public class MemoryCounterData : CodeStage.AdvancedFPSCounter.CountersData.UpdatebleCounterData
    {
        Type#38156 MEMORY_DIVIDER; // 0x04000AD1
        Type#45744 TEXT_START; // 0x04000AD2
        Type#45744 LINE_START_TOTAL; // 0x04000AD3
        Type#45744 LINE_START_ALLOCATED; // 0x04000AD4
        Type#45744 LINE_START_MONO; // 0x04000AD5
        Type#45744 LINE_END; // 0x04000AD6
        Type#45744 TEXT_END; // 0x04000AD7
        Type#28949 precise; // 0x04000AD8
        Type#28949 total; // 0x04000AD9
        Type#28949 allocated; // 0x04000ADA
        Type#28949 monoUsage; // 0x04000ADB
        Type#38140 <LastTotalValue>k__BackingField; // 0x04000ADC
        Type#38140 <LastAllocatedValue>k__BackingField; // 0x04000ADD
        Type#38140 <LastMonoValue>k__BackingField; // 0x04000ADE
        System.Boolean Precise { get; set; } // 0x17000183
        System.Boolean Total { get; set; } // 0x17000184
        System.Boolean Allocated { get; set; } // 0x17000185
        System.Boolean MonoUsage { get; set; } // 0x17000186
        System.Int64 LastTotalValue { get; set; } // 0x17000187
        System.Int64 LastAllocatedValue { get; set; } // 0x17000188
        System.Int64 LastMonoValue { get; set; } // 0x17000189
        public System.Boolean get_Precise(); // 0x06001368
        public System.Void set_Precise(System.Boolean value); // 0x06001369
        public System.Boolean get_Total(); // 0x0600136A
        public System.Void set_Total(System.Boolean value); // 0x0600136B
        public System.Boolean get_Allocated(); // 0x0600136C
        public System.Void set_Allocated(System.Boolean value); // 0x0600136D
        public System.Boolean get_MonoUsage(); // 0x0600136E
        public System.Void set_MonoUsage(System.Boolean value); // 0x0600136F
        public System.Int64 get_LastTotalValue(); // 0x06001370
        private System.Void set_LastTotalValue(System.Int64 value); // 0x06001371
        public System.Int64 get_LastAllocatedValue(); // 0x06001372
        private System.Void set_LastAllocatedValue(System.Int64 value); // 0x06001373
        public System.Int64 get_LastMonoValue(); // 0x06001374
        private System.Void set_LastMonoValue(System.Int64 value); // 0x06001375
        internal System.Void .ctor(); // 0x06001376
        internal virtual System.Void UpdateValue(System.Boolean force); // 0x06001377
        protected virtual System.Void PerformActivationActions(); // 0x06001378
        protected virtual System.Void PerformDeActivationActions(); // 0x06001379
        protected virtual System.Collections.IEnumerator UpdateCounter(); // 0x0600137A
        protected virtual System.Boolean HasData(); // 0x0600137B
        protected virtual System.Void CacheCurrentColor(); // 0x0600137C

        // Token: 0x020003B0 | TypeDefIndex: 14569
        private sealed class <UpdateCounter>d__39 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000ADF
            Type#41085 <>2__current; // 0x04000AE0
            Type#39958 <>4__this; // 0x04000AE1
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700018A
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700018B
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600137D
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600137E
            private virtual System.Boolean MoveNext(); // 0x0600137F
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06001380
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06001381
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06001382
        }
    }

}