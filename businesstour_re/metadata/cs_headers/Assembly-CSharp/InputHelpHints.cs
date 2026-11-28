// Assembly: Assembly-CSharp.dll

namespace InputHelpHints
{
    // Token: 0x0200011B | TypeDefIndex: 282
    public class InputHelpHintManager
    {
        Type#21620 _currentInput; // 0x0400035E
        Type#16435 CurrentInput { get; } // 0x170000C0
        InputHelpHints.Platform CurrentPlatform { get; } // 0x170000C1
        public static Type#16435 get_CurrentInput(); // 0x06000621
        private InputHelpHints.Platform get_CurrentPlatform(); // 0x06000622
        public System.Void UpdateInput(Navigation.InputType val); // 0x06000623
        public System.Void .ctor(); // 0x06000624
        private static System.Void .cctor(); // 0x06000625
    }

    // Token: 0x0200011C | TypeDefIndex: 283
    public enum Platform
    {
        Type#38121 value__; // 0x0400035F
        Type#42014 Unknown; // 0x04000360
        Type#42014 Windows; // 0x04000361
        Type#42014 NintendoSwitch; // 0x04000362
        Type#42014 PlayStation4; // 0x04000363
        Type#42014 OSX; // 0x04000364
        Type#42014 XboxOne; // 0x04000365
    }

    // Token: 0x0200011D | TypeDefIndex: 284
    public enum InputHelpHintVariant
    {
        Type#38121 value__; // 0x04000366
        Type#37932 Mouse; // 0x04000367
        Type#37932 Gamepad; // 0x04000368
        Type#37932 PlaystationController; // 0x04000369
        Type#37932 NS_Normal; // 0x0400036A
        Type#37932 NS_Left; // 0x0400036B
        Type#37932 NS_Right; // 0x0400036C
    }

}