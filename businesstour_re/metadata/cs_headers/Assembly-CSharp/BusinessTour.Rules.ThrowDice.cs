// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Rules.ThrowDice
{
    // Token: 0x020015A7 | TypeDefIndex: 5542
    public struct AfterThrowDiceRulesData
    {
        Type#28949 <PlayerCanMove>k__BackingField; // 0x040044F3
        BusinessTour.Rules.ThrowDice.AfterThrowDiceRulesData Default { get; } // 0x17002447
        System.Boolean PlayerCanMove { get; set; } // 0x17002448
        public static BusinessTour.Rules.ThrowDice.AfterThrowDiceRulesData get_Default(); // 0x06008D66
        public System.Boolean get_PlayerCanMove(); // 0x06008D67
        public System.Void set_PlayerCanMove(System.Boolean value); // 0x06008D68
    }

    // Token: 0x020015A8 | TypeDefIndex: 5543
    public interface IThrowDiceRule
    {
        System.Void GetData(BusinessTour.IDiceRollResult diceRollResult, Type#24437 data); // 0x06008D69
        System.Void ExecuteRule(BusinessTour.IDiceRollResult diceRollResult, Type#24437 data); // 0x06008D6A
    }

    // Token: 0x020015A9 | TypeDefIndex: 5544
    public class SendPlayerToJailIfTooManyEquals : BusinessTour.Rules.ThrowDice.IThrowDiceRule
    {
        Type#35181 _boardManager; // 0x040044F4
        Type#35186 _boardManagerEvents; // 0x040044F5
        Type#9912 _equalRollsInARowAllowed; // 0x040044F6
        BusinessTour.IPlayer CurrentPlayer { get; } // 0x17002449
        private BusinessTour.IPlayer get_CurrentPlayer(); // 0x06008D6B
        public System.Void .ctor(BusinessTour.IBoardManager boardManager, BusinessTour.IBoardManagerEvents boardManagerEvents, Type#9910 equalRollsAllowed); // 0x06008D6C
        public virtual System.Void GetData(BusinessTour.IDiceRollResult diceRollResult, Type#24437 data); // 0x06008D6D
        public virtual System.Void ExecuteRule(BusinessTour.IDiceRollResult diceRollResult, Type#24437 data); // 0x06008D6E
        private System.Boolean CheckCondition(); // 0x06008D6F
        private System.Boolean CheckSoftCondition(); // 0x06008D70
    }

    // Token: 0x020015AA | TypeDefIndex: 5545
    public class ThrowDiceAgainIfEquals : BusinessTour.Rules.ThrowDice.IThrowDiceRule
    {
        Type#35181 _boardManager; // 0x040044F7
        public System.Void .ctor(BusinessTour.IBoardManager boardManager); // 0x06008D71
        public virtual System.Void ExecuteRule(BusinessTour.IDiceRollResult roll, Type#24437 data); // 0x06008D72
        public virtual System.Void GetData(BusinessTour.IDiceRollResult diceRollResult, Type#24437 data); // 0x06008D73
    }

    // Token: 0x020015AB | TypeDefIndex: 5546
    public enum ThrowDiceRule
    {
        Type#38121 value__; // 0x040044F8
        Type#46798 ThrowDiceAgainIfEquals; // 0x040044F9
        Type#46798 SendPlayerToJailIfTooManyEquals; // 0x040044FA
    }

    // Token: 0x020015AC | TypeDefIndex: 5547
    public class ThrowDiceRulesFactory : Type#13458
    {
        Type#35181 _boardManager; // 0x040044FB
        Type#35186 _boardManagerEvents; // 0x040044FC
        Type#9912 _equalRollsInARowAllowed; // 0x040044FD
        public System.Void .ctor(BusinessTour.IBoardManager boardManager, BusinessTour.IBoardManagerEvents boardManagerEvents, Type#9910 equalRollsInARowAllowed); // 0x06008D74
        public virtual BusinessTour.Rules.ThrowDice.IThrowDiceRule Create(BusinessTour.Rules.ThrowDice.ThrowDiceRule rule); // 0x06008D75
    }

}