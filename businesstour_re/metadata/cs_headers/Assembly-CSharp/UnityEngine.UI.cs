// Assembly: Assembly-CSharp.dll

namespace UnityEngine.UI
{
    // Token: 0x02000129 | TypeDefIndex: 297
    public class BuisnessTourOutline : UnityEngine.UI.Outline
    {
        Type#34329 _globalSettings; // 0x0400038C
        Type#28949 _overrideGlobalSettings; // 0x0400038D
        Type#51789 _outlineDraw; // 0x0400038E
        UnityEngine.Color Color { get; } // 0x170000C3
        private UnityEngine.Color get_Color(); // 0x06000662
        private System.Void Start(); // 0x06000663
        public virtual System.Void ModifyMesh(UnityEngine.UI.VertexHelper vh); // 0x06000664
        private System.Void ApplyOutline(Type#18452 verts); // 0x06000665
        private System.Void ApplyShadowsToCorners(Type#18452 verts, System.Int32 startVertsCount); // 0x06000666
        private System.Void ApplyShadowsToAxes(Type#18452 verts, System.Int32 startVertsCount); // 0x06000667
        public System.Void .ctor(); // 0x06000668

        // Token: 0x0200012A | TypeDefIndex: 296
        private enum OutlineType
        {
            Type#38121 value__; // 0x0400038F
            Type#51790 Corners; // 0x04000390
            Type#51790 Axes; // 0x04000391
        }
    }

    // Token: 0x0200012B | TypeDefIndex: 298
    public class FlexibleCellSizeGridLayoutGroup : UnityEngine.UI.GridLayoutGroup
    {
        Type#43253 _parentFrame; // 0x04000392
        Type#44806 _horizontalPadding; // 0x04000393
        Type#44806 _verticalPadding; // 0x04000394
        Type#44806 _maxCellHeight; // 0x04000395
        public virtual System.Void SetLayoutHorizontal(); // 0x06000669
        public virtual System.Void SetLayoutVertical(); // 0x0600066A
        public System.Void .ctor(); // 0x0600066B
    }

    // Token: 0x0200012C | TypeDefIndex: 299
    public class LabelSlider : UnityEngine.UI.Slider
    {
        Type#46188 _text; // 0x04000396
        System.String Label { get; set; } // 0x170000C4
        public System.String get_Label(); // 0x0600066C
        public System.Void set_Label(System.String value); // 0x0600066D
        public System.Void SetLabelColor(UnityEngine.Color color); // 0x0600066E
        public System.Void .ctor(); // 0x0600066F
    }

    // Token: 0x0200012D | TypeDefIndex: 300
    public class LabelSliderWithValue : UnityEngine.UI.LabelSlider
    {
        Type#46188 _value; // 0x04000397
        public System.Void SetValueText(System.String value); // 0x06000670
        public System.Void TranslateValue(BusinessTour.IRxLocale locale); // 0x06000671
        public System.Void SetValueColor(UnityEngine.Color color); // 0x06000672
        public System.Void .ctor(); // 0x06000673
    }

    // Token: 0x0200012E | TypeDefIndex: 301
    public class LabelToggle : UnityEngine.UI.Toggle
    {
        Type#46188 _text; // 0x04000398
        System.String Label { get; set; } // 0x170000C5
        public System.String get_Label(); // 0x06000674
        public System.Void set_Label(System.String value); // 0x06000675
        public System.Void .ctor(); // 0x06000676
    }

    // Token: 0x0200012F | TypeDefIndex: 302
    public class LabelButton : UnityEngine.UI.Button
    {
        Type#46188 _text; // 0x04000399
        System.String Label { get; set; } // 0x170000C6
        UnityEngine.Color LabelColor { get; set; } // 0x170000C7
        public System.String get_Label(); // 0x06000677
        public System.Void set_Label(System.String value); // 0x06000678
        public UnityEngine.Color get_LabelColor(); // 0x06000679
        public System.Void set_LabelColor(UnityEngine.Color value); // 0x0600067A
        public System.Void .ctor(); // 0x0600067B
    }

    // Token: 0x02000130 | TypeDefIndex: 303
    public struct LabelButtonData
    {
        Type#27443 Clicked; // 0x0400039A
        Type#37002 Locale; // 0x0400039B
        public System.Void .ctor(BusinessTour.IRxLocale locale, System.Action onClick); // 0x0600067C
        public virtual System.Boolean Equals(System.Object obj); // 0x0600067D
        public virtual System.Int32 GetHashCode(); // 0x0600067E
        public static System.Boolean op_Equality(UnityEngine.UI.LabelButtonData left, UnityEngine.UI.LabelButtonData right); // 0x0600067F
        public static System.Boolean op_Inequality(UnityEngine.UI.LabelButtonData left, UnityEngine.UI.LabelButtonData right); // 0x06000680
    }

    // Token: 0x02000131 | TypeDefIndex: 305
    public class RebindButton : UnityEngine.UI.LabelButton
    {
        Type#46188 _key; // 0x0400039C
        System.String Key { get; set; } // 0x170000C8
        public System.String get_Key(); // 0x06000681
        public System.Void set_Key(System.String value); // 0x06000682
        public System.Void SetKeyColor(UnityEngine.Color color); // 0x06000683
        public System.Void SetKey(BusinessTour.InputSystem.IKeyController key); // 0x06000684
        public System.Void SetKey(System.String value); // 0x06000685
        public System.Void .ctor(); // 0x06000686

        // Token: 0x02000132 | TypeDefIndex: 304
        private sealed class <>c__DisplayClass5_0
        {
            Type#43191 <>4__this; // 0x0400039D
            Type#36182 key; // 0x0400039E
            public System.Void .ctor(); // 0x06000687
            internal System.Void <SetKey>b__0(System.String _); // 0x06000688
        }
    }

}