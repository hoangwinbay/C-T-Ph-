// Assembly: Assembly-CSharp-firstpass.dll

namespace CodeStage.AdvancedFPSCounter.Labels
{
    // Token: 0x020003A8 | TypeDefIndex: 14562
    internal class DrawableLabel
    {
        Type#33906 container; // 0x04000A59
        Type#38753 anchor; // 0x04000A5A
        Type#45752 newText; // 0x04000A5B
        Type#28950 dirty; // 0x04000A5C
        Type#33905 labelGameObject; // 0x04000A5D
        Type#43253 labelTransform; // 0x04000A5E
        Type#30608 labelFitter; // 0x04000A5F
        Type#34834 labelGroup; // 0x04000A60
        Type#33905 uiTextGameObject; // 0x04000A61
        Type#46461 uiText; // 0x04000A62
        Type#33360 font; // 0x04000A63
        Type#38101 fontSize; // 0x04000A64
        Type#44806 lineSpacing; // 0x04000A65
        Type#49075 pixelOffset; // 0x04000A66
        Type#38760 background; // 0x04000A67
        Type#37626 backgroundImage; // 0x04000A68
        Type#38760 shadow; // 0x04000A69
        Type#44717 shadowComponent; // 0x04000A6A
        Type#38760 outline; // 0x04000A6B
        Type#41557 outlineComponent; // 0x04000A6C
        internal System.Void .ctor(UnityEngine.GameObject container, CodeStage.AdvancedFPSCounter.Labels.LabelAnchor anchor, LabelEffect background, LabelEffect shadow, LabelEffect outline, UnityEngine.Font font, System.Int32 fontSize, System.Single lineSpacing, UnityEngine.Vector2 pixelOffset); // 0x060012CF
        internal System.Void CheckAndUpdate(); // 0x060012D0
        internal System.Void Clear(); // 0x060012D1
        internal System.Void Dispose(); // 0x060012D2
        internal System.Void ChangeFont(UnityEngine.Font labelsFont); // 0x060012D3
        internal System.Void ChangeFontSize(System.Int32 newSize); // 0x060012D4
        internal System.Void ChangeOffset(UnityEngine.Vector2 newPixelOffset); // 0x060012D5
        internal System.Void ChangeLineSpacing(System.Single newValueLineSpacing); // 0x060012D6
        internal System.Void ChangeBackground(System.Boolean enabled); // 0x060012D7
        internal System.Void ChangeBackgroundColor(UnityEngine.Color color); // 0x060012D8
        public System.Void ChangeBackgroundPadding(System.Int32 backgroundPadding); // 0x060012D9
        internal System.Void ChangeShadow(System.Boolean enabled); // 0x060012DA
        internal System.Void ChangeShadowColor(UnityEngine.Color color); // 0x060012DB
        internal System.Void ChangeShadowDistance(UnityEngine.Vector2 distance); // 0x060012DC
        internal System.Void ChangeOutline(System.Boolean enabled); // 0x060012DD
        internal System.Void ChangeOutlineColor(UnityEngine.Color color); // 0x060012DE
        internal System.Void ChangeOutlineDistance(UnityEngine.Vector2 distance); // 0x060012DF
        private System.Void UpdateTextPosition(); // 0x060012E0
        private System.Void NormalizeOffset(); // 0x060012E1
        private System.Void ApplyBackground(); // 0x060012E2
        private System.Void ApplyShadow(); // 0x060012E3
        private System.Void ApplyOutline(); // 0x060012E4
        private System.Void ApplyFont(); // 0x060012E5
    }

    // Token: 0x020003A9 | TypeDefIndex: 14563
    public enum LabelAnchor
    {
        Type#29253 value__; // 0x04000A6D
        Type#38755 UpperLeft; // 0x04000A6E
        Type#38755 UpperRight; // 0x04000A6F
        Type#38755 LowerLeft; // 0x04000A70
        Type#38755 LowerRight; // 0x04000A71
        Type#38755 UpperCenter; // 0x04000A72
        Type#38755 LowerCenter; // 0x04000A73
    }

}