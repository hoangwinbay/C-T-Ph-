// Assembly: Assembly-CSharp.dll

namespace BusinessTour.League.Data
{
    // Token: 0x02001530 | TypeDefIndex: 5423
    public class CurrentLeaguesConfig : UnityEngine.ScriptableObject
    {
        Type#21991 _data; // 0x040043A9
        public BusinessTour.League.Data.LeagueViewData Get(System.String leagueID); // 0x06008B09
        public System.Void .ctor(); // 0x06008B0A
    }

    // Token: 0x02001531 | TypeDefIndex: 5424
    public class LeagueViewData : UnityEngine.ScriptableObject
    {
        Type#45723 _nameLocaleKey; // 0x040043AA
        Type#45723 <LeaguePrefabName>k__BackingField; // 0x040043AB
        Type#45260 <LastLeagueButtonImage>k__BackingField; // 0x040043AC
        Type#45260 <BackgroundImage>k__BackingField; // 0x040043AD
        Type#45260 <ScrollerImage>k__BackingField; // 0x040043AE
        Type#45260 <RewardsLine>k__BackingField; // 0x040043AF
        Type#45260 <SmallLineImage>k__BackingField; // 0x040043B0
        Type#45260 <BigLineImage>k__BackingField; // 0x040043B1
        Type#45260 <ClientPlayerDataBackground>k__BackingField; // 0x040043B2
        BusinessTour.LocaleKey NameLocaleKey { get; } // 0x17002393
        System.String LeaguePrefabName { get; set; } // 0x17002394
        UnityEngine.Sprite LastLeagueButtonImage { get; set; } // 0x17002395
        UnityEngine.Sprite BackgroundImage { get; set; } // 0x17002396
        UnityEngine.Sprite ScrollerImage { get; set; } // 0x17002397
        UnityEngine.Sprite RewardsLine { get; set; } // 0x17002398
        UnityEngine.Sprite SmallLineImage { get; set; } // 0x17002399
        UnityEngine.Sprite BigLineImage { get; set; } // 0x1700239A
        UnityEngine.Sprite ClientPlayerDataBackground { get; set; } // 0x1700239B
        public BusinessTour.LocaleKey get_NameLocaleKey(); // 0x06008B0B
        public System.String get_LeaguePrefabName(); // 0x06008B0C
        private System.Void set_LeaguePrefabName(System.String value); // 0x06008B0D
        public UnityEngine.Sprite get_LastLeagueButtonImage(); // 0x06008B0E
        private System.Void set_LastLeagueButtonImage(UnityEngine.Sprite value); // 0x06008B0F
        public UnityEngine.Sprite get_BackgroundImage(); // 0x06008B10
        private System.Void set_BackgroundImage(UnityEngine.Sprite value); // 0x06008B11
        public UnityEngine.Sprite get_ScrollerImage(); // 0x06008B12
        private System.Void set_ScrollerImage(UnityEngine.Sprite value); // 0x06008B13
        public UnityEngine.Sprite get_RewardsLine(); // 0x06008B14
        private System.Void set_RewardsLine(UnityEngine.Sprite value); // 0x06008B15
        public UnityEngine.Sprite get_SmallLineImage(); // 0x06008B16
        private System.Void set_SmallLineImage(UnityEngine.Sprite value); // 0x06008B17
        public UnityEngine.Sprite get_BigLineImage(); // 0x06008B18
        private System.Void set_BigLineImage(UnityEngine.Sprite value); // 0x06008B19
        public UnityEngine.Sprite get_ClientPlayerDataBackground(); // 0x06008B1A
        private System.Void set_ClientPlayerDataBackground(UnityEngine.Sprite value); // 0x06008B1B
        public System.Void .ctor(); // 0x06008B1C
    }

}