// Assembly: Assembly-CSharp.dll

namespace Creobit.Localization
{
    // Token: 0x020015C0 | TypeDefIndex: 5567
    internal class RtlPatternChooser
    {
        public static System.String GetPattern(System.String rtlLocale, System.String ltrLocale); // 0x06008DB4
        public System.Void .ctor(); // 0x06008DB5
    }

    // Token: 0x020015C1 | TypeDefIndex: 5568
    internal class TextAlignmentFlipper
    {
        Type#28949 _flipped; // 0x0400452F
        Type#46464 _text; // 0x04004530
        Type#8558 _ltrToRtlAnchorMap; // 0x04004531
        public System.Void .ctor(UnityEngine.UI.Text text); // 0x06008DB6
        public System.Void FlipAlignment(System.Boolean flip); // 0x06008DB7
        private static System.Void .cctor(); // 0x06008DB8
    }

}