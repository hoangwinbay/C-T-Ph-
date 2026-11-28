// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Defs
{
    // Token: 0x02001568 | TypeDefIndex: 5479
    public class CloudScriptsDefinition
    {
        Type#19132 <Default>k__BackingField; // 0x04004440
        Type#8430 _versions; // 0x04004441
        Type#19131 Default { get; set; } // 0x170023D8
        Type#16273 Versions { get; } // 0x170023D9
        public Type#19131 get_Default(); // 0x06008C29
        private System.Void set_Default(Type#19131 value); // 0x06008C2A
        public Type#16273 get_Versions(); // 0x06008C2B
        public System.Void .ctor(); // 0x06008C2C
    }

    // Token: 0x02001569 | TypeDefIndex: 5480
    public class DefData : BusinessTour.Defs.IReadOnlyDefs
    {
        Type#49180 <Versions>k__BackingField; // 0x04004442
        Type#39196 <Links>k__BackingField; // 0x04004443
        Type#49344 <VoiceChat>k__BackingField; // 0x04004444
        Type#43075 <RateWindow>k__BackingField; // 0x04004445
        Type#34824 <Honesty>k__BackingField; // 0x04004446
        Type#33902 <GameModifications>k__BackingField; // 0x04004447
        Type#46854 <OnlineStateCheckInterval>k__BackingField; // 0x04004448
        Type#46854 <ReconnectionTimeInterval>k__BackingField; // 0x04004449
        Type#38101 <DailyPassLength>k__BackingField; // 0x0400444A
        Type#40841 <NintendoSwitchProxy>k__BackingField; // 0x0400444B
        Type#40501 _multiplayer; // 0x0400444C
        Type#46854 <SavedRoomDataTTL>k__BackingField; // 0x0400444D
        BusinessTour.Defs.VersionsDefinition Versions { get; set; } // 0x170023DA
        BusinessTour.Defs.Links Links { get; set; } // 0x170023DB
        BusinessTour.Defs.VoiceChat.VoiceChatDefinition VoiceChat { get; set; } // 0x170023DC
        BusinessTour.Defs.RateWindowDefinition RateWindow { get; set; } // 0x170023DD
        BusinessTour.Defs.HonestyDefinition Honesty { get; set; } // 0x170023DE
        BusinessTour.Defs.GameModificationsCollection GameModifications { get; set; } // 0x170023DF
        System.TimeSpan OnlineStateCheckInterval { get; set; } // 0x170023E0
        System.TimeSpan ReconnectionTimeInterval { get; set; } // 0x170023E1
        System.Int32 DailyPassLength { get; set; } // 0x170023E2
        BusinessTour.Defs.NintendoSwitchProxyDefinition NintendoSwitchProxy { get; set; } // 0x170023E3
        BusinessTour.Defs.IMultiplayerCompatibility Multiplayer { get; } // 0x170023E4
        System.TimeSpan SavedRoomDataTTL { get; set; } // 0x170023E5
        public System.Void .ctor(); // 0x06008C2D
        public virtual BusinessTour.Defs.VersionsDefinition get_Versions(); // 0x06008C2E
        private System.Void set_Versions(BusinessTour.Defs.VersionsDefinition value); // 0x06008C2F
        public virtual BusinessTour.Defs.Links get_Links(); // 0x06008C30
        private System.Void set_Links(BusinessTour.Defs.Links value); // 0x06008C31
        public virtual BusinessTour.Defs.VoiceChat.VoiceChatDefinition get_VoiceChat(); // 0x06008C32
        private System.Void set_VoiceChat(BusinessTour.Defs.VoiceChat.VoiceChatDefinition value); // 0x06008C33
        public virtual BusinessTour.Defs.RateWindowDefinition get_RateWindow(); // 0x06008C34
        private System.Void set_RateWindow(BusinessTour.Defs.RateWindowDefinition value); // 0x06008C35
        public virtual BusinessTour.Defs.HonestyDefinition get_Honesty(); // 0x06008C36
        private System.Void set_Honesty(BusinessTour.Defs.HonestyDefinition value); // 0x06008C37
        public virtual BusinessTour.Defs.GameModificationsCollection get_GameModifications(); // 0x06008C38
        private System.Void set_GameModifications(BusinessTour.Defs.GameModificationsCollection value); // 0x06008C39
        public virtual System.TimeSpan get_OnlineStateCheckInterval(); // 0x06008C3A
        private System.Void set_OnlineStateCheckInterval(System.TimeSpan value); // 0x06008C3B
        public virtual System.TimeSpan get_ReconnectionTimeInterval(); // 0x06008C3C
        private System.Void set_ReconnectionTimeInterval(System.TimeSpan value); // 0x06008C3D
        public virtual System.Int32 get_DailyPassLength(); // 0x06008C3E
        private System.Void set_DailyPassLength(System.Int32 value); // 0x06008C3F
        public virtual BusinessTour.Defs.NintendoSwitchProxyDefinition get_NintendoSwitchProxy(); // 0x06008C40
        private System.Void set_NintendoSwitchProxy(BusinessTour.Defs.NintendoSwitchProxyDefinition value); // 0x06008C41
        public virtual BusinessTour.Defs.IMultiplayerCompatibility get_Multiplayer(); // 0x06008C42
        public virtual System.TimeSpan get_SavedRoomDataTTL(); // 0x06008C43
        private System.Void set_SavedRoomDataTTL(System.TimeSpan value); // 0x06008C44
    }

    // Token: 0x0200156A | TypeDefIndex: 5481
    public class GameModificationsCollection : Type#18086
    {
        public System.Void .ctor(); // 0x06008C45
    }

    // Token: 0x0200156B | TypeDefIndex: 5482
    public class HonestyDefinition
    {
        Type#28949 <CheckVariable>k__BackingField; // 0x0400444E
        Type#28949 <ResetVariable>k__BackingField; // 0x0400444F
        Type#28949 <PrefsGenuine>k__BackingField; // 0x04004450
        Type#28949 <PrefsOtherDevice>k__BackingField; // 0x04004451
        Type#28949 <Debugging>k__BackingField; // 0x04004452
        System.Boolean CheckVariable { get; set; } // 0x170023E6
        System.Boolean ResetVariable { get; set; } // 0x170023E7
        System.Boolean PrefsGenuine { get; set; } // 0x170023E8
        System.Boolean PrefsOtherDevice { get; set; } // 0x170023E9
        System.Boolean Debugging { get; set; } // 0x170023EA
        public System.Boolean get_CheckVariable(); // 0x06008C46
        private System.Void set_CheckVariable(System.Boolean value); // 0x06008C47
        public System.Boolean get_ResetVariable(); // 0x06008C48
        private System.Void set_ResetVariable(System.Boolean value); // 0x06008C49
        public System.Boolean get_PrefsGenuine(); // 0x06008C4A
        private System.Void set_PrefsGenuine(System.Boolean value); // 0x06008C4B
        public System.Boolean get_PrefsOtherDevice(); // 0x06008C4C
        private System.Void set_PrefsOtherDevice(System.Boolean value); // 0x06008C4D
        public System.Boolean get_Debugging(); // 0x06008C4E
        private System.Void set_Debugging(System.Boolean value); // 0x06008C4F
        public System.Void .ctor(); // 0x06008C50
    }

    // Token: 0x0200156C | TypeDefIndex: 5483
    public interface IReadOnlyDefs
    {
        BusinessTour.Defs.VersionsDefinition Versions { get; } // 0x170023EB
        BusinessTour.Defs.Links Links { get; } // 0x170023EC
        BusinessTour.Defs.RateWindowDefinition RateWindow { get; } // 0x170023ED
        BusinessTour.Defs.GameModificationsCollection GameModifications { get; } // 0x170023EE
        System.TimeSpan OnlineStateCheckInterval { get; } // 0x170023EF
        System.TimeSpan ReconnectionTimeInterval { get; } // 0x170023F0
        System.Int32 DailyPassLength { get; } // 0x170023F1
        BusinessTour.Defs.NintendoSwitchProxyDefinition NintendoSwitchProxy { get; } // 0x170023F2
        BusinessTour.Defs.HonestyDefinition Honesty { get; } // 0x170023F3
        BusinessTour.Defs.IMultiplayerCompatibility Multiplayer { get; } // 0x170023F4
        BusinessTour.Defs.VoiceChat.VoiceChatDefinition VoiceChat { get; } // 0x170023F5
        System.TimeSpan SavedRoomDataTTL { get; } // 0x170023F6
        BusinessTour.Defs.VersionsDefinition get_Versions(); // 0x06008C51
        BusinessTour.Defs.Links get_Links(); // 0x06008C52
        BusinessTour.Defs.RateWindowDefinition get_RateWindow(); // 0x06008C53
        BusinessTour.Defs.GameModificationsCollection get_GameModifications(); // 0x06008C54
        System.TimeSpan get_OnlineStateCheckInterval(); // 0x06008C55
        System.TimeSpan get_ReconnectionTimeInterval(); // 0x06008C56
        System.Int32 get_DailyPassLength(); // 0x06008C57
        BusinessTour.Defs.NintendoSwitchProxyDefinition get_NintendoSwitchProxy(); // 0x06008C58
        BusinessTour.Defs.HonestyDefinition get_Honesty(); // 0x06008C59
        BusinessTour.Defs.IMultiplayerCompatibility get_Multiplayer(); // 0x06008C5A
        BusinessTour.Defs.VoiceChat.VoiceChatDefinition get_VoiceChat(); // 0x06008C5B
        System.TimeSpan get_SavedRoomDataTTL(); // 0x06008C5C
    }

    // Token: 0x0200156D | TypeDefIndex: 5484
    public class LanguagedLink
    {
        Type#45723 <DefaultUrl>k__BackingField; // 0x04004453
        Type#8492 _overrides; // 0x04004454
        System.String DefaultUrl { get; set; } // 0x170023F7
        Type#16280 Overrides { get; } // 0x170023F8
        public System.String get_DefaultUrl(); // 0x06008C5D
        private System.Void set_DefaultUrl(System.String value); // 0x06008C5E
        public Type#16280 get_Overrides(); // 0x06008C5F
        public System.Void .ctor(); // 0x06008C60
    }

    // Token: 0x0200156E | TypeDefIndex: 5485
    public class Links
    {
        Type#45723 <DiscordUrl>k__BackingField; // 0x04004455
        Type#45723 <TermsOfUseUrl>k__BackingField; // 0x04004456
        Type#45723 <PrivacyPolicyUrl>k__BackingField; // 0x04004457
        Type#38792 <TiktokUrl>k__BackingField; // 0x04004458
        Type#38792 <YoutubeUrl>k__BackingField; // 0x04004459
        Type#8327 _storeLinks; // 0x0400445A
        System.String DiscordUrl { get; set; } // 0x170023F9
        System.String TermsOfUseUrl { get; set; } // 0x170023FA
        System.String PrivacyPolicyUrl { get; set; } // 0x170023FB
        BusinessTour.Defs.LanguagedLink TiktokUrl { get; set; } // 0x170023FC
        BusinessTour.Defs.LanguagedLink YoutubeUrl { get; set; } // 0x170023FD
        Type#16259 StoreLinks { get; } // 0x170023FE
        public System.String get_DiscordUrl(); // 0x06008C61
        private System.Void set_DiscordUrl(System.String value); // 0x06008C62
        public System.String get_TermsOfUseUrl(); // 0x06008C63
        private System.Void set_TermsOfUseUrl(System.String value); // 0x06008C64
        public System.String get_PrivacyPolicyUrl(); // 0x06008C65
        private System.Void set_PrivacyPolicyUrl(System.String value); // 0x06008C66
        public BusinessTour.Defs.LanguagedLink get_TiktokUrl(); // 0x06008C67
        private System.Void set_TiktokUrl(BusinessTour.Defs.LanguagedLink value); // 0x06008C68
        public BusinessTour.Defs.LanguagedLink get_YoutubeUrl(); // 0x06008C69
        private System.Void set_YoutubeUrl(BusinessTour.Defs.LanguagedLink value); // 0x06008C6A
        public Type#16259 get_StoreLinks(); // 0x06008C6B
        public System.Void .ctor(); // 0x06008C6C
    }

    // Token: 0x0200156F | TypeDefIndex: 5486
    public interface IMultiplayerCompatibility : Type#16280, Type#12289, System.Collections.IEnumerable, Type#16161
    {
    }

    // Token: 0x02001570 | TypeDefIndex: 5487
    public class MultiplayerCompatibility : Type#8491, BusinessTour.Defs.IMultiplayerCompatibility, Type#16280, Type#12289, System.Collections.IEnumerable, Type#16161
    {
        public System.Void .ctor(); // 0x06008C6D
    }

    // Token: 0x02001571 | TypeDefIndex: 5488
    public class NintendoSwitchProxyDefinition
    {
        Type#45723 <Products>k__BackingField; // 0x0400445B
        Type#45723 <Licenses>k__BackingField; // 0x0400445C
        Type#45723 <RmSubscriptions>k__BackingField; // 0x0400445D
        System.String Products { get; set; } // 0x170023FF
        System.String Licenses { get; set; } // 0x17002400
        System.String RmSubscriptions { get; set; } // 0x17002401
        public System.String get_Products(); // 0x06008C6E
        private System.Void set_Products(System.String value); // 0x06008C6F
        public System.String get_Licenses(); // 0x06008C70
        private System.Void set_Licenses(System.String value); // 0x06008C71
        public System.String get_RmSubscriptions(); // 0x06008C72
        private System.Void set_RmSubscriptions(System.String value); // 0x06008C73
        public System.Void .ctor(); // 0x06008C74
    }

    // Token: 0x02001572 | TypeDefIndex: 5489
    public class RateWindowDefinition
    {
        Type#38101 <GamesToNextShow>k__BackingField; // 0x0400445E
        Type#26668 <AllowedPlatforms>k__BackingField; // 0x0400445F
        System.Int32 GamesToNextShow { get; set; } // 0x17002402
        Type#26667 AllowedPlatforms { get; set; } // 0x17002403
        public System.Int32 get_GamesToNextShow(); // 0x06008C75
        private System.Void set_GamesToNextShow(System.Int32 value); // 0x06008C76
        public Type#26667 get_AllowedPlatforms(); // 0x06008C77
        private System.Void set_AllowedPlatforms(Type#26667 value); // 0x06008C78
        public System.Void .ctor(); // 0x06008C79
    }

    // Token: 0x02001573 | TypeDefIndex: 5490
    public class VersionsDefinition
    {
        Type#49182 <Default>k__BackingField; // 0x04004460
        Type#8328 _platforms; // 0x04004461
        BusinessTour.Defs.VersionsSupportDefinition Default { get; set; } // 0x17002404
        Type#16260 Platforms { get; } // 0x17002405
        public BusinessTour.Defs.VersionsSupportDefinition get_Default(); // 0x06008C7A
        private System.Void set_Default(BusinessTour.Defs.VersionsSupportDefinition value); // 0x06008C7B
        public Type#16260 get_Platforms(); // 0x06008C7C
        public System.Void .ctor(); // 0x06008C7D
    }

    // Token: 0x02001574 | TypeDefIndex: 5491
    public class VersionsSupportDefinition
    {
        Type#45723 <Minimal>k__BackingField; // 0x04004462
        Type#45723 <Current>k__BackingField; // 0x04004463
        System.String Minimal { get; set; } // 0x17002406
        System.String Current { get; set; } // 0x17002407
        public System.String get_Minimal(); // 0x06008C7E
        private System.Void set_Minimal(System.String value); // 0x06008C7F
        public System.String get_Current(); // 0x06008C80
        private System.Void set_Current(System.String value); // 0x06008C81
        public System.Void .ctor(); // 0x06008C82
    }

}