// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Rules
{
    // Token: 0x0200158F | TypeDefIndex: 5518
    public interface IEditableRulesConfig : BusinessTour.Rules.IRulesConfig
    {
        Type#12521 ThrowDiceRules { get; set; } // 0x17002421
        Type#12475 MapModifyRules { get; set; } // 0x17002422
        Type#12537 WinConditions { get; set; } // 0x17002423
        BusinessTour.Rules.IRulesSettings GeneralSettings { get; set; } // 0x17002424
        BusinessTour.IDefaultGameModeSettings DefaultGameModeSettings { get; set; } // 0x17002425
        Type#12521 get_ThrowDiceRules(); // 0x06008CFD
        System.Void set_ThrowDiceRules(Type#12521 value); // 0x06008CFE
        Type#12475 get_MapModifyRules(); // 0x06008CFF
        System.Void set_MapModifyRules(Type#12475 value); // 0x06008D00
        Type#12537 get_WinConditions(); // 0x06008D01
        System.Void set_WinConditions(Type#12537 value); // 0x06008D02
        BusinessTour.Rules.IRulesSettings get_GeneralSettings(); // 0x06008D03
        System.Void set_GeneralSettings(BusinessTour.Rules.IRulesSettings value); // 0x06008D04
        BusinessTour.IDefaultGameModeSettings get_DefaultGameModeSettings(); // 0x06008D05
        System.Void set_DefaultGameModeSettings(BusinessTour.IDefaultGameModeSettings value); // 0x06008D06
    }

    // Token: 0x02001590 | TypeDefIndex: 5519
    public interface IRulesConfig
    {
        Type#12521 ThrowDiceRules { get; } // 0x17002426
        Type#12475 MapModifyRules { get; } // 0x17002427
        Type#12537 WinConditions { get; } // 0x17002428
        BusinessTour.Rules.IRulesSettings GeneralSettings { get; } // 0x17002429
        BusinessTour.IDefaultGameModeSettings DefaultGameModeSettings { get; } // 0x1700242A
        Type#12521 get_ThrowDiceRules(); // 0x06008D07
        Type#12475 get_MapModifyRules(); // 0x06008D08
        Type#12537 get_WinConditions(); // 0x06008D09
        BusinessTour.Rules.IRulesSettings get_GeneralSettings(); // 0x06008D0A
        BusinessTour.IDefaultGameModeSettings get_DefaultGameModeSettings(); // 0x06008D0B
    }

    // Token: 0x02001591 | TypeDefIndex: 5520
    public interface IRulesReciever
    {
        BusinessTour.Rules.IRulesConfig RulesConfig { get; } // 0x1700242B
        BusinessTour.Rules.IRulesConfig get_RulesConfig(); // 0x06008D0C
    }

    // Token: 0x02001592 | TypeDefIndex: 5521
    public class RulesConfig : UnityEngine.ScriptableObject, BusinessTour.Rules.IEditableRulesConfig, BusinessTour.Rules.IRulesConfig
    {
        Type#18410 _throwDiceRules; // 0x040044B3
        Type#18054 _mapModifyers; // 0x040044B4
        Type#18509 _winConditions; // 0x040044B5
        Type#43897 _generalSettings; // 0x040044B6
        Type#31550 _defaultGameSettings; // 0x040044B7
        Type#12521 ThrowDiceRules { get; set; } // 0x1700242C
        Type#12475 MapModifyRules { get; set; } // 0x1700242D
        Type#12537 WinConditions { get; set; } // 0x1700242E
        BusinessTour.Rules.IRulesSettings GeneralSettings { get; set; } // 0x1700242F
        BusinessTour.IDefaultGameModeSettings DefaultGameModeSettings { get; set; } // 0x17002430
        public virtual Type#12521 get_ThrowDiceRules(); // 0x06008D0D
        public virtual System.Void set_ThrowDiceRules(Type#12521 value); // 0x06008D0E
        public virtual Type#12475 get_MapModifyRules(); // 0x06008D0F
        public virtual System.Void set_MapModifyRules(Type#12475 value); // 0x06008D10
        public virtual Type#12537 get_WinConditions(); // 0x06008D11
        public virtual System.Void set_WinConditions(Type#12537 value); // 0x06008D12
        public virtual BusinessTour.Rules.IRulesSettings get_GeneralSettings(); // 0x06008D13
        public virtual System.Void set_GeneralSettings(BusinessTour.Rules.IRulesSettings value); // 0x06008D14
        public virtual BusinessTour.IDefaultGameModeSettings get_DefaultGameModeSettings(); // 0x06008D15
        public virtual System.Void set_DefaultGameModeSettings(BusinessTour.IDefaultGameModeSettings value); // 0x06008D16
        public static BusinessTour.Rules.RulesConfig CreateCopy(BusinessTour.Rules.IRulesConfig config); // 0x06008D17
        public System.Void .ctor(); // 0x06008D18
    }

    // Token: 0x02001593 | TypeDefIndex: 5522
    public class RulesReciever : BusinessTour.Entity, BusinessTour.Rules.IRulesReciever
    {
        Type#36989 <RulesConfig>k__BackingField; // 0x040044B8
        BusinessTour.Rules.IRulesConfig RulesConfig { get; set; } // 0x17002431
        public virtual BusinessTour.Rules.IRulesConfig get_RulesConfig(); // 0x06008D19
        private System.Void set_RulesConfig(BusinessTour.Rules.IRulesConfig value); // 0x06008D1A
        public System.Void .ctor(BusinessTour.IContext context, BusinessTour.IRoomSettings roomSettings); // 0x06008D1B
    }

    // Token: 0x02001594 | TypeDefIndex: 5523
    public class DefaultGameModeSettings : BusinessTour.IDefaultGameModeSettings
    {
        Type#28949 _modeTwoWithTwo; // 0x040044B9
        Type#33932 _gameTimeMode; // 0x040044BA
        Type#33876 _gadgetsMode; // 0x040044BB
        System.Boolean ModeTwoWithTwo { get; set; } // 0x17002432
        BusinessTour.GameTimeMode TimeMode { get; set; } // 0x17002433
        BusinessTour.GadgetsMode GadgetsMode { get; set; } // 0x17002434
        public virtual System.Boolean get_ModeTwoWithTwo(); // 0x06008D1C
        public virtual System.Void set_ModeTwoWithTwo(System.Boolean value); // 0x06008D1D
        public virtual BusinessTour.GameTimeMode get_TimeMode(); // 0x06008D1E
        public virtual System.Void set_TimeMode(BusinessTour.GameTimeMode value); // 0x06008D1F
        public virtual BusinessTour.GadgetsMode get_GadgetsMode(); // 0x06008D20
        public virtual System.Void set_GadgetsMode(BusinessTour.GadgetsMode value); // 0x06008D21
        public System.Void .ctor(System.Boolean modeTwoWithTwo, BusinessTour.GameTimeMode gameTimeMode, BusinessTour.GadgetsMode gadgetsMode); // 0x06008D22
        public System.Void .ctor(BusinessTour.IDefaultGameModeSettings other); // 0x06008D23
    }

    // Token: 0x02001595 | TypeDefIndex: 5524
    public interface IRulesSettings
    {
        System.Int32 FestivalCount { get; } // 0x17002435
        System.UInt32 PlayerStartingMoney { get; } // 0x17002436
        System.UInt32 PlayersLapMoney { get; } // 0x17002437
        Type#16233 RewardsForOwnedCellsOnLap { get; } // 0x17002438
        System.UInt32 MaxTournamentModifier { get; } // 0x17002439
        System.Boolean CanBuildHotelsDirectly { get; } // 0x1700243A
        System.Boolean CanJailedPlayersReceiveRent { get; } // 0x1700243B
        System.Boolean CanCardsForcePay { get; } // 0x1700243C
        System.Boolean CanBotsBuild { get; } // 0x1700243D
        System.Int32 get_FestivalCount(); // 0x06008D24
        System.UInt32 get_PlayerStartingMoney(); // 0x06008D25
        System.UInt32 get_PlayersLapMoney(); // 0x06008D26
        Type#16233 get_RewardsForOwnedCellsOnLap(); // 0x06008D27
        System.UInt32 get_MaxTournamentModifier(); // 0x06008D28
        System.Boolean get_CanBuildHotelsDirectly(); // 0x06008D29
        System.Boolean get_CanJailedPlayersReceiveRent(); // 0x06008D2A
        System.Boolean get_CanCardsForcePay(); // 0x06008D2B
        System.Boolean get_CanBotsBuild(); // 0x06008D2C
    }

    // Token: 0x02001596 | TypeDefIndex: 5525
    public class RulesSettings : BusinessTour.Rules.IRulesSettings
    {
        Type#38101 _festivalCount; // 0x040044BC
        Type#48194 _playerStartingMoney; // 0x040044BD
        Type#48194 _playersLapMoney; // 0x040044BE
        Type#29637 _rewardsForOwnedCellsOnLap; // 0x040044BF
        Type#48194 _maxTournamentModifier; // 0x040044C0
        Type#28949 _canBuildHotelsDirectly; // 0x040044C1
        Type#28949 _canJailedPlayersReceiveRent; // 0x040044C2
        Type#28949 _canCardsForcePay; // 0x040044C3
        Type#28949 _canBotsBuild; // 0x040044C4
        System.Int32 FestivalCount { get; } // 0x1700243E
        System.UInt32 PlayerStartingMoney { get; } // 0x1700243F
        System.UInt32 PlayersLapMoney { get; } // 0x17002440
        Type#16233 RewardsForOwnedCellsOnLap { get; } // 0x17002441
        System.UInt32 MaxTournamentModifier { get; } // 0x17002442
        System.Boolean CanBuildHotelsDirectly { get; } // 0x17002443
        System.Boolean CanJailedPlayersReceiveRent { get; } // 0x17002444
        System.Boolean CanCardsForcePay { get; } // 0x17002445
        System.Boolean CanBotsBuild { get; } // 0x17002446
        public virtual System.Int32 get_FestivalCount(); // 0x06008D2D
        public virtual System.UInt32 get_PlayerStartingMoney(); // 0x06008D2E
        public virtual System.UInt32 get_PlayersLapMoney(); // 0x06008D2F
        public virtual Type#16233 get_RewardsForOwnedCellsOnLap(); // 0x06008D30
        public virtual System.UInt32 get_MaxTournamentModifier(); // 0x06008D31
        public virtual System.Boolean get_CanBuildHotelsDirectly(); // 0x06008D32
        public virtual System.Boolean get_CanJailedPlayersReceiveRent(); // 0x06008D33
        public virtual System.Boolean get_CanCardsForcePay(); // 0x06008D34
        public virtual System.Boolean get_CanBotsBuild(); // 0x06008D35
        private System.Void .ctor(); // 0x06008D36
        public System.Void .ctor(BusinessTour.Rules.IRulesSettings settings); // 0x06008D37
        public System.Void .ctor(System.Int32 festivalCount, System.UInt32 playerStartingMoney, System.UInt32 playersLapMoney, Type#16233 rewardsForOwnedCellsOnLap, System.UInt32 maxTournamentModifier, System.Boolean canBuildHotelsDirectly, System.Boolean canJailedPlayersReceiveRent, System.Boolean canCardsForcePay, System.Boolean canBotsBuild); // 0x06008D38
    }

}