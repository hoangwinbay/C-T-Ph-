// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Rules.MapModify
{
    // Token: 0x020015AD | TypeDefIndex: 5548
    public enum MapModifyRule
    {
        Type#38121 value__; // 0x040044FE
        Type#39736 Festivales; // 0x040044FF
    }

    // Token: 0x020015AE | TypeDefIndex: 5550
    public class FestivaleMapModifyer : BusinessTour.IMapModifyerRule
    {
        Type#35181 BoardManager; // 0x04004500
        Type#36274 LocationManager; // 0x04004501
        Type#43031 Randomizer; // 0x04004502
        Type#38110 FestivalesCount; // 0x04004503
        public System.Void .ctor(BusinessTour.IBoardManager boardManager, BusinessTour.ILocationManager locationManager, System.Random randomizer, System.Int32 festivalesCount); // 0x06008D76
        public virtual System.Void Initialize(); // 0x06008D77
        private Type#26378 ChooseRandomFestivalCells(System.Int32 festivalsCount); // 0x06008D78
        private System.Boolean IsFestivalCell(BusinessTour.ICell cell); // 0x06008D79

        // Token: 0x020015AF | TypeDefIndex: 5549
        private sealed class <>c
        {
            Type#53071 <>9; // 0x04004504
            Type#10563 <>9__5_0; // 0x04004505
            private static System.Void .cctor(); // 0x06008D7A
            public System.Void .ctor(); // 0x06008D7B
            internal System.Object <Initialize>b__5_0(System.Int32 x); // 0x06008D7C
        }
    }

    // Token: 0x020015B0 | TypeDefIndex: 5551
    public class MapModifyRulesFactory : Type#13440
    {
        Type#35181 BoardManager; // 0x04004506
        Type#35894 GameConfig; // 0x04004507
        Type#43031 Randomizer; // 0x04004508
        public System.Void .ctor(BusinessTour.IBoardManager boardManager, BusinessTour.IGameConfig gameConfig, System.Random randomizer); // 0x06008D7D
        public virtual BusinessTour.IMapModifyerRule Create(BusinessTour.Rules.MapModify.MapModifyRule mapModifyer); // 0x06008D7E
    }

}