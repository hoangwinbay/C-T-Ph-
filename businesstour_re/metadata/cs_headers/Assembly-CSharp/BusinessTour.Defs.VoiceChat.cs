// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Defs.VoiceChat
{
    // Token: 0x02001575 | TypeDefIndex: 5492
    public struct VoiceChatDbRange
    {
        Type#31477 <Min>k__BackingField; // 0x04004464
        Type#31477 <Max>k__BackingField; // 0x04004465
        BusinessTour.Decibell Min { get; set; } // 0x17002408
        BusinessTour.Decibell Max { get; set; } // 0x17002409
        public BusinessTour.Decibell get_Min(); // 0x06008C83
        private System.Void set_Min(BusinessTour.Decibell value); // 0x06008C84
        public BusinessTour.Decibell get_Max(); // 0x06008C85
        private System.Void set_Max(BusinessTour.Decibell value); // 0x06008C86
    }

    // Token: 0x02001576 | TypeDefIndex: 5493
    public class VoiceChatDefaultsDefinition
    {
        Type#28949 <Enabled>k__BackingField; // 0x04004466
        Type#28949 <UiDisabled>k__BackingField; // 0x04004467
        Type#28949 <WithoutMicrophone>k__BackingField; // 0x04004468
        Type#49351 <Mode>k__BackingField; // 0x04004469
        Type#31477 <Gain>k__BackingField; // 0x0400446A
        Type#31477 <Sensitivity>k__BackingField; // 0x0400446B
        Type#31477 <Volume>k__BackingField; // 0x0400446C
        System.Boolean Enabled { get; set; } // 0x1700240A
        System.Boolean UiDisabled { get; set; } // 0x1700240B
        System.Boolean WithoutMicrophone { get; set; } // 0x1700240C
        BusinessTour.VoiceChat.VoiceChatMode Mode { get; set; } // 0x1700240D
        BusinessTour.Decibell Gain { get; set; } // 0x1700240E
        BusinessTour.Decibell Sensitivity { get; set; } // 0x1700240F
        BusinessTour.Decibell Volume { get; set; } // 0x17002410
        public System.Boolean get_Enabled(); // 0x06008C87
        private System.Void set_Enabled(System.Boolean value); // 0x06008C88
        public System.Boolean get_UiDisabled(); // 0x06008C89
        private System.Void set_UiDisabled(System.Boolean value); // 0x06008C8A
        public System.Boolean get_WithoutMicrophone(); // 0x06008C8B
        private System.Void set_WithoutMicrophone(System.Boolean value); // 0x06008C8C
        public BusinessTour.VoiceChat.VoiceChatMode get_Mode(); // 0x06008C8D
        private System.Void set_Mode(BusinessTour.VoiceChat.VoiceChatMode value); // 0x06008C8E
        public BusinessTour.Decibell get_Gain(); // 0x06008C8F
        private System.Void set_Gain(BusinessTour.Decibell value); // 0x06008C90
        public BusinessTour.Decibell get_Sensitivity(); // 0x06008C91
        private System.Void set_Sensitivity(BusinessTour.Decibell value); // 0x06008C92
        public BusinessTour.Decibell get_Volume(); // 0x06008C93
        private System.Void set_Volume(BusinessTour.Decibell value); // 0x06008C94
        public System.Void .ctor(); // 0x06008C95
    }

    // Token: 0x02001577 | TypeDefIndex: 5494
    public class VoiceChatDefinition
    {
        Type#49340 <Gain>k__BackingField; // 0x0400446D
        Type#49340 <Sensitivity>k__BackingField; // 0x0400446E
        Type#49340 <Volume>k__BackingField; // 0x0400446F
        Type#49342 <Defaults>k__BackingField; // 0x04004470
        Type#25959 _platforms; // 0x04004471
        BusinessTour.Defs.VoiceChat.VoiceChatDbRange Gain { get; set; } // 0x17002411
        BusinessTour.Defs.VoiceChat.VoiceChatDbRange Sensitivity { get; set; } // 0x17002412
        BusinessTour.Defs.VoiceChat.VoiceChatDbRange Volume { get; set; } // 0x17002413
        BusinessTour.Defs.VoiceChat.VoiceChatDefaultsDefinition Defaults { get; set; } // 0x17002414
        System.Boolean IsAvailable { get; } // 0x17002415
        public BusinessTour.Defs.VoiceChat.VoiceChatDbRange get_Gain(); // 0x06008C96
        private System.Void set_Gain(BusinessTour.Defs.VoiceChat.VoiceChatDbRange value); // 0x06008C97
        public BusinessTour.Defs.VoiceChat.VoiceChatDbRange get_Sensitivity(); // 0x06008C98
        private System.Void set_Sensitivity(BusinessTour.Defs.VoiceChat.VoiceChatDbRange value); // 0x06008C99
        public BusinessTour.Defs.VoiceChat.VoiceChatDbRange get_Volume(); // 0x06008C9A
        private System.Void set_Volume(BusinessTour.Defs.VoiceChat.VoiceChatDbRange value); // 0x06008C9B
        public BusinessTour.Defs.VoiceChat.VoiceChatDefaultsDefinition get_Defaults(); // 0x06008C9C
        private System.Void set_Defaults(BusinessTour.Defs.VoiceChat.VoiceChatDefaultsDefinition value); // 0x06008C9D
        public System.Boolean get_IsAvailable(); // 0x06008C9E
        public System.Void .ctor(); // 0x06008C9F
    }

}