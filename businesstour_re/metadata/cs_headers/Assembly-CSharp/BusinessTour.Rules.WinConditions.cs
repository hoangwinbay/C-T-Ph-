// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Rules.WinConditions
{
    // Token: 0x02001597 | TypeDefIndex: 5530
    public class AllCellsOfTypesOwned_WinCondition : IWinCondition
    {
        Type#36274 LocationManager; // 0x040044C5
        Type#35181 BoardManager; // 0x040044C6
        Type#12354 IncludingTypes; // 0x040044C7
        Type#27440 WinCallback; // 0x040044C8
        Type#6542 AlmostWinCallback; // 0x040044C9
        public System.Void .ctor(BusinessTour.ILocationManager locationManager, BusinessTour.IBoardManager boardManager, BusinessTour.ICellsUpdateManager cellsUpdateManager, Type#12353 includingTypes, System.Action winCallback, Type#6540 almostWinCallback); // 0x06008D39
        private System.Void OnCellOwnershipUpdated(BusinessTour.ICell cell, BusinessTour.IPlayer owner, System.Boolean ownerChanged); // 0x06008D3A
        private System.Void CheckMonopoly(BusinessTour.ICell cell, BusinessTour.IPlayer owner); // 0x06008D3B

        // Token: 0x02001598 | TypeDefIndex: 5526
        private sealed class <>c
        {
            Type#51094 <>9; // 0x040044CA
            Type#10474 <>9__7_5; // 0x040044CB
            private static System.Void .cctor(); // 0x06008D3C
            public System.Void .ctor(); // 0x06008D3D
            internal System.Int32 <CheckMonopoly>b__7_5(BusinessTour.ICell any); // 0x06008D3E
        }

        // Token: 0x02001599 | TypeDefIndex: 5527
        private sealed class <>c__DisplayClass7_0
        {
            Type#27581 <>4__this; // 0x040044CC
            Type#36666 owner; // 0x040044CD
            public System.Void .ctor(); // 0x06008D3F
            internal System.Boolean <CheckMonopoly>b__0(BusinessTour.ICell cellItem); // 0x06008D40
            internal System.Boolean <CheckMonopoly>b__1(BusinessTour.ICell cellItem); // 0x06008D41
            internal System.Boolean <CheckMonopoly>b__3(BusinessTour.ICell any); // 0x06008D42
        }

        // Token: 0x0200159A | TypeDefIndex: 5528
        private sealed class <>c__DisplayClass7_1
        {
            Type#35277 cellItem; // 0x040044CE
            public System.Void .ctor(); // 0x06008D43
            internal System.Boolean <CheckMonopoly>b__2(BusinessTour.CellType type); // 0x06008D44
        }

        // Token: 0x0200159B | TypeDefIndex: 5529
        private sealed class <>c__DisplayClass7_2
        {
            Type#28953 isMonopoly; // 0x040044CF
            public System.Void .ctor(); // 0x06008D45
            internal System.Void <CheckMonopoly>b__4(BusinessTour.ICell any); // 0x06008D46
        }
    }

    // Token: 0x0200159C | TypeDefIndex: 5533
    public class LineMonopoly_WinCondition : IWinCondition
    {
        Type#36274 LocationManager; // 0x040044D0
        Type#12352 ExcludingSuits; // 0x040044D1
        Type#27440 WinCallback; // 0x040044D2
        Type#6542 AlmostWinCallback; // 0x040044D3
        public System.Void .ctor(BusinessTour.ICellsUpdateManager cellsUpdateManager, BusinessTour.ILocationManager locationManager, Type#12351 excludingSuits, System.Action winCallback, Type#6540 almostWinCallback); // 0x06008D47
        private System.Void OnCellOwnershipUpdated(BusinessTour.ICell cell, BusinessTour.IPlayer owner, System.Boolean ownerChanged); // 0x06008D48
        private System.Boolean CheckLineMonopoly(BusinessTour.ICell cell, BusinessTour.IPlayer owner); // 0x06008D49

        // Token: 0x0200159D | TypeDefIndex: 5531
        private sealed class <>c__DisplayClass6_0
        {
            Type#39120 <>4__this; // 0x040044D4
            Type#38105 currentLine; // 0x040044D5
            public System.Void .ctor(); // 0x06008D4A
            internal System.Boolean <CheckLineMonopoly>g__IsPartOfALine|0(BusinessTour.ICell any); // 0x06008D4B
        }

        // Token: 0x0200159E | TypeDefIndex: 5532
        private sealed class <>c__DisplayClass6_1
        {
            Type#35288 cellData; // 0x040044D6
            public System.Void .ctor(); // 0x06008D4C
            internal System.Boolean <CheckLineMonopoly>b__1(BusinessTour.CellSuit excluded); // 0x06008D4D
        }
    }

    // Token: 0x0200159F | TypeDefIndex: 5535
    public class OthersHaveBankrupted_WinCondition : IWinCondition
    {
        Type#35186 BoardManagerEvents; // 0x040044D7
        Type#36723 PlayersHolder; // 0x040044D8
        Type#36979 RoomSettings; // 0x040044D9
        Type#27440 WinCallback; // 0x040044DA
        public System.Void .ctor(BusinessTour.IBoardManagerEvents boardManagerEvents, BusinessTour.IPlayersHolder playersHolder, BusinessTour.IRoomSettings roomSettings, System.Action winCallback); // 0x06008D4E
        private System.Void OnOtherPlayerDisconnected(System.Object sender, BusinessTour.IRoomPlayerInfo e); // 0x06008D4F
        private System.Void OnPlayerBankrupted(System.Object sender, Type#23656 e); // 0x06008D50
        private System.Void CheckGameOverBankrupt(); // 0x06008D51
        private System.Boolean <CheckGameOverBankrupt>g__IsBankruptVictoryAchieved|7_0(Type#12423 bankrutPlayers); // 0x06008D52
        internal static System.Boolean <CheckGameOverBankrupt>g__IsInvalidPlayer|7_1(BusinessTour.IPlayer player); // 0x06008D53
        internal static System.Boolean <CheckGameOverBankrupt>g__HasBankruptTeam|7_2(Type#25759 bankruptGroups); // 0x06008D54

        // Token: 0x020015A0 | TypeDefIndex: 5534
        private sealed class <>c
        {
            Type#55510 <>9; // 0x040044DB
            Type#10510 <>9__7_3; // 0x040044DC
            private static System.Void .cctor(); // 0x06008D55
            public System.Void .ctor(); // 0x06008D56
            internal System.Int32 <CheckGameOverBankrupt>b__7_3(BusinessTour.IPlayer player); // 0x06008D57
        }
    }

    // Token: 0x020015A1 | TypeDefIndex: 5539
    public class TrippleMonopolyWinCondition : IWinCondition
    {
        Type#36274 LocationManager; // 0x040044DD
        Type#35181 BoardManager; // 0x040044DE
        Type#12352 ExcludingSuits; // 0x040044DF
        Type#38110 NumberOfTripplesToWin; // 0x040044E0
        Type#27440 WinCallback; // 0x040044E1
        Type#6542 AlmostWinCallback; // 0x040044E2
        public System.Void .ctor(BusinessTour.ILocationManager locationManager, BusinessTour.IBoardManager boardManager, BusinessTour.ICellsUpdateManager cellsUpdateManager, Type#12351 excludingSuits, System.Int32 numberOfTripplesToWin, System.Action winCallback, Type#6540 almostWinCallback); // 0x06008D58
        private System.Void OnCellOwnershipUpdated(BusinessTour.ICell cell, BusinessTour.IPlayer owner, System.Boolean ownerChanged); // 0x06008D59
        private System.Boolean CheckTrippleMonopoly(BusinessTour.ICell cell, BusinessTour.IPlayer owner); // 0x06008D5A

        // Token: 0x020015A2 | TypeDefIndex: 5536
        private sealed class <>c
        {
            Type#57923 <>9; // 0x040044E3
            Type#10471 <>9__8_1; // 0x040044E4
            Type#10231 <>9__8_2; // 0x040044E5
            private static System.Void .cctor(); // 0x06008D5B
            public System.Void .ctor(); // 0x06008D5C
            internal BusinessTour.CellSuit <CheckTrippleMonopoly>b__8_1(BusinessTour.ICell any); // 0x06008D5D
            internal BusinessTour.CellSuit <CheckTrippleMonopoly>b__8_2(Type#13506 group); // 0x06008D5E
        }

        // Token: 0x020015A3 | TypeDefIndex: 5537
        private sealed class <>c__DisplayClass8_0
        {
            Type#47309 <>4__this; // 0x040044E6
            Type#36666 owner; // 0x040044E7
            Type#10469 <>9__4; // 0x040044E8
            public System.Void .ctor(); // 0x06008D5F
            internal System.Boolean <CheckTrippleMonopoly>b__0(BusinessTour.ICell any); // 0x06008D60
            internal System.Boolean <CheckTrippleMonopoly>b__4(BusinessTour.ICell x); // 0x06008D61
        }

        // Token: 0x020015A4 | TypeDefIndex: 5538
        private sealed class <>c__DisplayClass8_1
        {
            Type#35277 any; // 0x040044E9
            public System.Void .ctor(); // 0x06008D62
            internal System.Boolean <CheckTrippleMonopoly>b__3(BusinessTour.CellSuit exclude); // 0x06008D63
        }
    }

    // Token: 0x020015A5 | TypeDefIndex: 5540
    public class WinConditionsFactory : Type#13463
    {
        Type#35304 CellsUpdateManager; // 0x040044EA
        Type#35181 BoardManager; // 0x040044EB
        Type#35186 BoardManagerEvents; // 0x040044EC
        Type#36274 LocationManager; // 0x040044ED
        public System.Void .ctor(BusinessTour.ICellsUpdateManager cellsUpdateManager, BusinessTour.IBoardManager boardManager, BusinessTour.IBoardManagerEvents boardManagerEvents, BusinessTour.ILocationManager locationManager); // 0x06008D64
        public virtual IWinCondition Create(BusinessTour.Rules.WinConditions.WinConditionType conditionType); // 0x06008D65
    }

    // Token: 0x020015A6 | TypeDefIndex: 5541
    public enum WinConditionType
    {
        Type#38121 value__; // 0x040044EE
        Type#49630 LineMonopolyExceptServices; // 0x040044EF
        Type#49630 TrippleMonopoly; // 0x040044F0
        Type#49630 ResortsMonopoly; // 0x040044F1
        Type#49630 OthersHaveBankrupted; // 0x040044F2
    }

}