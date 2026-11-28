// Assembly: Assembly-CSharp.dll

namespace StoreArabicSupport
{
    // Token: 0x02000105 | TypeDefIndex: 260
    public class ArabicFixer : BusinessTour.IRtlTextFixer
    {
        Type#38124 DefaultLength; // 0x040002EC
        Type#29720 IgnoreChar; // 0x040002ED
        Type#29720 Hyphen; // 0x040002EE
        Type#29720 NonBreakingHyphen; // 0x040002EF
        Type#29720 FigureDash; // 0x040002F0
        Type#29720 EnDash; // 0x040002F1
        Type#29720 EmDash; // 0x040002F2
        Type#38101 _arrayLength; // 0x040002F3
        Type#38101 _stringLength; // 0x040002F4
        Type#25945 _isArabic; // 0x040002F5
        Type#26007 _lettersOrigin; // 0x040002F6
        Type#26007 _lettersFinal; // 0x040002F7
        Type#25945 _specialSymbol; // 0x040002F8
        Type#17714 _arabicList; // 0x040002F9
        Type#17714 _nonArabicList; // 0x040002FA
        Type#26011 _specials; // 0x040002FB
        Type#8096 _pairedSymbols; // 0x040002FC
        private System.Void PreFix(System.String originString); // 0x0600056E
        public virtual System.String Fix(System.String originString); // 0x0600056F
        private System.Void FlushNonArabic(); // 0x06000570
        private System.Void AddToArabicListByIndex(System.Int32 i); // 0x06000571
        private System.Void AddToNonArabicListByIndex(System.Int32 i); // 0x06000572
        private System.Void AddToArabicList(System.Int32 i, System.Char c); // 0x06000573
        private System.Void AddToNonArabicList(System.Int32 i, System.Char c); // 0x06000574
        private System.Boolean HasConvertedEnvironment(System.Int32 idx, System.String str); // 0x06000575
        private System.Boolean HasNonArabicBorder(System.Int32 idx, Type#26006 arr); // 0x06000576
        private System.Boolean HasArabicBorder(System.Int32 idx, Type#26006 arr); // 0x06000577
        private System.Boolean IsNextLetterArabic(System.Int32 idx, Type#26006 arr, Type#24658 distance); // 0x06000578
        private System.Boolean IsPreviousLetterArabic(System.Int32 idx, Type#26006 arr, Type#24658 distance); // 0x06000579
        private System.Boolean IsNearestCharNotArabic(System.Int32 idx, Type#26006 arr, System.Boolean equalsVal); // 0x0600057A
        internal System.Boolean IsLeadingLetter(Type#26006 letters, System.Int32 index); // 0x0600057B
        internal System.Boolean IsFinishingLetter(Type#26006 letters, System.Int32 index); // 0x0600057C
        internal System.Boolean IsMiddleLetter(Type#26006 letters, System.Int32 index); // 0x0600057D
        public System.Void .ctor(); // 0x0600057E
        private static System.Void .cctor(); // 0x0600057F
    }

}