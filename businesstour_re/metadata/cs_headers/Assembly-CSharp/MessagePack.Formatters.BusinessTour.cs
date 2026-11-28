// Assembly: Assembly-CSharp.dll

namespace MessagePack.Formatters.BusinessTour
{
    // Token: 0x0200037B | TypeDefIndex: 890
    public sealed class EscapeIslandStrategyFormatter : Type#13934, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.EscapeIslandStrategy value, MessagePack.IFormatterResolver formatterResolver); // 0x0600108B
        public virtual BusinessTour.EscapeIslandStrategy Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600108C
        public System.Void .ctor(); // 0x0600108D
    }

    // Token: 0x0200037C | TypeDefIndex: 891
    public sealed class PayStrategyFormatter : Type#13963, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.PayStrategy value, MessagePack.IFormatterResolver formatterResolver); // 0x0600108E
        public virtual BusinessTour.PayStrategy Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600108F
        public System.Void .ctor(); // 0x06001090
    }

    // Token: 0x0200037D | TypeDefIndex: 892
    public sealed class PlayerStateFormatter : Type#13967, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.PlayerState value, MessagePack.IFormatterResolver formatterResolver); // 0x06001091
        public virtual BusinessTour.PlayerState Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001092
        public System.Void .ctor(); // 0x06001093
    }

    // Token: 0x0200037E | TypeDefIndex: 893
    public sealed class SmileFormatter : Type#13983, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.Smile value, MessagePack.IFormatterResolver formatterResolver); // 0x06001094
        public virtual BusinessTour.Smile Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001095
        public System.Void .ctor(); // 0x06001096
    }

    // Token: 0x0200037F | TypeDefIndex: 894
    public sealed class BoardDecorationBuildingFormatter : Type#13914, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding value, MessagePack.IFormatterResolver formatterResolver); // 0x06001097
        public virtual BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001098
        public System.Void .ctor(); // 0x06001099
    }

    // Token: 0x02000380 | TypeDefIndex: 895
    public sealed class BoardDecorationMoneyFormatter : Type#13915, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.BoardDecorationsConfig.BoardDecorationMoney value, MessagePack.IFormatterResolver formatterResolver); // 0x0600109A
        public virtual BusinessTour.BoardDecorationsConfig.BoardDecorationMoney Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600109B
        public System.Void .ctor(); // 0x0600109C
    }

    // Token: 0x02000381 | TypeDefIndex: 896
    public sealed class PlayerColorFormatter : Type#13965, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.PlayerColor value, MessagePack.IFormatterResolver formatterResolver); // 0x0600109D
        public virtual BusinessTour.PlayerColor Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600109E
        public System.Void .ctor(); // 0x0600109F
    }

    // Token: 0x02000382 | TypeDefIndex: 897
    public sealed class IDiceRollResultFormatter : Type#13945, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#8320 typeToKeyAndJumpMap; // 0x040008DA
        Type#8215 keyToJumpMap; // 0x040008DB
        public System.Void .ctor(); // 0x060010A0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.IDiceRollResult value, MessagePack.IFormatterResolver formatterResolver); // 0x060010A1
        public virtual BusinessTour.IDiceRollResult Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010A2
    }

    // Token: 0x02000383 | TypeDefIndex: 898
    public sealed class ThrowSmileMessageFormatter : Type#13992, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008DC
        Type#25877 ____stringByteKeys; // 0x040008DD
        public System.Void .ctor(); // 0x060010A3
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.ThrowSmileMessage value, MessagePack.IFormatterResolver formatterResolver); // 0x060010A4
        public virtual BusinessTour.ThrowSmileMessage Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010A5
    }

    // Token: 0x02000384 | TypeDefIndex: 899
    public sealed class BlackoutTurnDecisionFormatter : Type#13913, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008DE
        Type#25877 ____stringByteKeys; // 0x040008DF
        public System.Void .ctor(); // 0x060010A6
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.BlackoutTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010A7
        public virtual BusinessTour.BlackoutTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010A8
    }

    // Token: 0x02000385 | TypeDefIndex: 900
    public sealed class BuyCityTurnDecisionFormatter : Type#13919, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008E0
        Type#25877 ____stringByteKeys; // 0x040008E1
        public System.Void .ctor(); // 0x060010A9
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.BuyCityTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010AA
        public virtual BusinessTour.BuyCityTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010AB
    }

    // Token: 0x02000386 | TypeDefIndex: 901
    public sealed class BuyHotelTurnDecisionFormatter : Type#13920, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008E2
        Type#25877 ____stringByteKeys; // 0x040008E3
        public System.Void .ctor(); // 0x060010AC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.BuyHotelTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010AD
        public virtual BusinessTour.BuyHotelTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010AE
    }

    // Token: 0x02000387 | TypeDefIndex: 902
    public sealed class BuyResortTurnDecisionFormatter : Type#13921, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008E4
        Type#25877 ____stringByteKeys; // 0x040008E5
        public System.Void .ctor(); // 0x060010AF
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.BuyResortTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010B0
        public virtual BusinessTour.BuyResortTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010B1
    }

    // Token: 0x02000388 | TypeDefIndex: 903
    public sealed class AppliedGadgetFormatter : Type#13910, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008E6
        Type#25877 ____stringByteKeys; // 0x040008E7
        public System.Void .ctor(); // 0x060010B2
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.AppliedGadget value, MessagePack.IFormatterResolver formatterResolver); // 0x060010B3
        public virtual BusinessTour.AppliedGadget Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010B4
    }

    // Token: 0x02000389 | TypeDefIndex: 904
    public sealed class CardTurnDecisionFormatter : Type#13923, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008E8
        Type#25877 ____stringByteKeys; // 0x040008E9
        public System.Void .ctor(); // 0x060010B5
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.CardTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010B6
        public virtual BusinessTour.CardTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010B7
    }

    // Token: 0x0200038A | TypeDefIndex: 905
    public sealed class EarthquakeTurnDecisionFormatter : Type#13933, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008EA
        Type#25877 ____stringByteKeys; // 0x040008EB
        public System.Void .ctor(); // 0x060010B8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.EarthquakeTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010B9
        public virtual BusinessTour.EarthquakeTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010BA
    }

    // Token: 0x0200038B | TypeDefIndex: 906
    public sealed class EscapeIslandTurnDecisionFormatter : Type#13935, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008EC
        Type#25877 ____stringByteKeys; // 0x040008ED
        public System.Void .ctor(); // 0x060010BB
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.EscapeIslandTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010BC
        public virtual BusinessTour.EscapeIslandTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010BD
    }

    // Token: 0x0200038C | TypeDefIndex: 907
    public sealed class ForceSellTurnDecisionFormatter : Type#13936, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008EE
        Type#25877 ____stringByteKeys; // 0x040008EF
        public System.Void .ctor(); // 0x060010BE
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.ForceSellTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010BF
        public virtual BusinessTour.ForceSellTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010C0
    }

    // Token: 0x0200038D | TypeDefIndex: 908
    public sealed class PayTurnDecisionFormatter : Type#13964, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008F0
        Type#25877 ____stringByteKeys; // 0x040008F1
        public System.Void .ctor(); // 0x060010C1
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.PayTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010C2
        public virtual BusinessTour.PayTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010C3
    }

    // Token: 0x0200038E | TypeDefIndex: 909
    public sealed class PlayerForRoyalGiftTurnDecisionFormatter : Type#13966, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008F2
        Type#25877 ____stringByteKeys; // 0x040008F3
        public System.Void .ctor(); // 0x060010C4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.PlayerForRoyalGiftTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010C5
        public virtual BusinessTour.PlayerForRoyalGiftTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010C6
    }

    // Token: 0x0200038F | TypeDefIndex: 910
    public sealed class GivePlayerCardTurnDecisionFormatter : Type#13937, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008F4
        Type#25877 ____stringByteKeys; // 0x040008F5
        public System.Void .ctor(); // 0x060010C7
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.GivePlayerCardTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010C8
        public virtual BusinessTour.GivePlayerCardTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010C9
    }

    // Token: 0x02000390 | TypeDefIndex: 911
    public sealed class RepurchaseTurnDecisionFormatter : Type#13974, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008F6
        Type#25877 ____stringByteKeys; // 0x040008F7
        public System.Void .ctor(); // 0x060010CA
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.RepurchaseTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010CB
        public virtual BusinessTour.RepurchaseTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010CC
    }

    // Token: 0x02000391 | TypeDefIndex: 912
    public sealed class RoyalGiftTurnDecisionFormatter : Type#13976, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008F8
        Type#25877 ____stringByteKeys; // 0x040008F9
        public System.Void .ctor(); // 0x060010CD
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.RoyalGiftTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010CE
        public virtual BusinessTour.RoyalGiftTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010CF
    }

    // Token: 0x02000392 | TypeDefIndex: 913
    public sealed class SabotageTurnDecisionFormatter : Type#13979, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008FA
        Type#25877 ____stringByteKeys; // 0x040008FB
        public System.Void .ctor(); // 0x060010D0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.SabotageTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010D1
        public virtual BusinessTour.SabotageTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010D2
    }

    // Token: 0x02000393 | TypeDefIndex: 914
    public sealed class ShieldTurnDecisionFormatter : Type#13981, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008FC
        Type#25877 ____stringByteKeys; // 0x040008FD
        public System.Void .ctor(); // 0x060010D3
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.ShieldTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010D4
        public virtual BusinessTour.ShieldTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010D5
    }

    // Token: 0x02000394 | TypeDefIndex: 915
    public sealed class ThrowDiceTurnDecisionFormatter : Type#13991, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x040008FE
        Type#25877 ____stringByteKeys; // 0x040008FF
        public System.Void .ctor(); // 0x060010D6
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.ThrowDiceTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010D7
        public virtual BusinessTour.ThrowDiceTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010D8
    }

    // Token: 0x02000395 | TypeDefIndex: 916
    public sealed class TournamentTurnDecisionFormatter : Type#13995, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000900
        Type#25877 ____stringByteKeys; // 0x04000901
        public System.Void .ctor(); // 0x060010D9
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.TournamentTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010DA
        public virtual BusinessTour.TournamentTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010DB
    }

    // Token: 0x02000396 | TypeDefIndex: 917
    public sealed class TeaPartyTurnDecisionFormatter : Type#13990, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000902
        Type#25877 ____stringByteKeys; // 0x04000903
        public System.Void .ctor(); // 0x060010DC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.TeaPartyTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010DD
        public virtual BusinessTour.TeaPartyTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010DE
    }

    // Token: 0x02000397 | TypeDefIndex: 918
    public sealed class TravelTurnDecisionFormatter : Type#13997, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000904
        Type#25877 ____stringByteKeys; // 0x04000905
        public System.Void .ctor(); // 0x060010DF
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.TravelTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010E0
        public virtual BusinessTour.TravelTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010E1
    }

    // Token: 0x02000398 | TypeDefIndex: 919
    public sealed class RandomTravelTurnDecisionFormatter : Type#13969, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000906
        Type#25877 ____stringByteKeys; // 0x04000907
        public System.Void .ctor(); // 0x060010E2
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.RandomTravelTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010E3
        public virtual BusinessTour.RandomTravelTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010E4
    }

    // Token: 0x02000399 | TypeDefIndex: 920
    public sealed class RoomPlayerInfoFormatter : Type#13975, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000908
        Type#25877 ____stringByteKeys; // 0x04000909
        public System.Void .ctor(); // 0x060010E5
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.RoomPlayerInfo value, MessagePack.IFormatterResolver formatterResolver); // 0x060010E6
        public virtual BusinessTour.RoomPlayerInfo Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010E7
    }

    // Token: 0x0200039A | TypeDefIndex: 921
    public sealed class SwapDataFormatter : Type#13989, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x0400090A
        Type#25877 ____stringByteKeys; // 0x0400090B
        public System.Void .ctor(); // 0x060010E8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.SwapData value, MessagePack.IFormatterResolver formatterResolver); // 0x060010E9
        public virtual BusinessTour.SwapData Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010EA
    }

    // Token: 0x0200039B | TypeDefIndex: 922
    public sealed class UpdatePlayerDataFormatter : Type#14001, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x0400090C
        Type#25877 ____stringByteKeys; // 0x0400090D
        public System.Void .ctor(); // 0x060010EB
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.UpdatePlayerData value, MessagePack.IFormatterResolver formatterResolver); // 0x060010EC
        public virtual BusinessTour.UpdatePlayerData Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010ED
    }

    // Token: 0x0200039C | TypeDefIndex: 923
    public sealed class HUDSmilesSender_SmileMessageFormatter : Type#13984, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x0400090E
        Type#25877 ____stringByteKeys; // 0x0400090F
        public System.Void .ctor(); // 0x060010EE
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.SmileMessage value, MessagePack.IFormatterResolver formatterResolver); // 0x060010EF
        public virtual BusinessTour.SmileMessage Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010F0
    }

    // Token: 0x0200039D | TypeDefIndex: 924
    public sealed class PlayerDecisionContainerSerializableFormatter : Type#13980, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000910
        Type#25877 ____stringByteKeys; // 0x04000911
        public System.Void .ctor(); // 0x060010F1
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.SerializablePlayerDecisionContainer value, MessagePack.IFormatterResolver formatterResolver); // 0x060010F2
        public virtual BusinessTour.SerializablePlayerDecisionContainer Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010F3
    }

    // Token: 0x0200039E | TypeDefIndex: 925
    public sealed class DiceRollResultFormatter : Type#13931, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000912
        Type#25877 ____stringByteKeys; // 0x04000913
        public System.Void .ctor(); // 0x060010F4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.DiceRollResult value, MessagePack.IFormatterResolver formatterResolver); // 0x060010F5
        public virtual BusinessTour.DiceRollResult Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010F6
    }

    // Token: 0x0200039F | TypeDefIndex: 926
    public sealed class HistoryContainerFormatter : Type#13944, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000914
        Type#25877 ____stringByteKeys; // 0x04000915
        public System.Void .ctor(); // 0x060010F7
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.HistoryContainer value, MessagePack.IFormatterResolver formatterResolver); // 0x060010F8
        public virtual BusinessTour.HistoryContainer Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010F9
    }

    // Token: 0x020003A0 | TypeDefIndex: 927
    public sealed class UpgradeCityTurnDecisionFormatter : Type#14002, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000916
        Type#25877 ____stringByteKeys; // 0x04000917
        public System.Void .ctor(); // 0x060010FA
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.UpgradeCityTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010FB
        public virtual BusinessTour.UpgradeCityTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010FC
    }

    // Token: 0x020003A1 | TypeDefIndex: 928
    public sealed class RogueTrapTurnDecisionFormatter : Type#13996, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x04000918
        Type#25877 ____stringByteKeys; // 0x04000919
        public System.Void .ctor(); // 0x060010FD
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.TrapTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x060010FE
        public virtual BusinessTour.TrapTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x060010FF
    }

    // Token: 0x020003A2 | TypeDefIndex: 929
    public sealed class StartCellTurnDecisionFormatter : Type#13985, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x0400091A
        Type#25877 ____stringByteKeys; // 0x0400091B
        public System.Void .ctor(); // 0x06001100
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.StartCellTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x06001101
        public virtual BusinessTour.StartCellTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001102
    }

    // Token: 0x020003A3 | TypeDefIndex: 930
    public sealed class UpgradeRandomCityTurnDecisionFormatter : Type#14003, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28368 ____keyMapping; // 0x0400091C
        Type#25877 ____stringByteKeys; // 0x0400091D
        public System.Void .ctor(); // 0x06001103
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, BusinessTour.UpgradeRandomCityTurnDecision value, MessagePack.IFormatterResolver formatterResolver); // 0x06001104
        public virtual BusinessTour.UpgradeRandomCityTurnDecision Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001105
    }

}