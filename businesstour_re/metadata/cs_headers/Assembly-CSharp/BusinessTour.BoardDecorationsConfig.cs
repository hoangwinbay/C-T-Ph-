// Assembly: Assembly-CSharp.dll

namespace BusinessTour.BoardDecorationsConfig
{
    // Token: 0x0200154C | TypeDefIndex: 5451
    public abstract class BaseDecorationsConfig`2 : UnityEngine.ScriptableObject
    {
        Type#16203 DecorationData { get; } // 0x170023C4
        protected abstract Type#16203 get_DecorationData(); // 0x06008BCC
        public System.Boolean TryGetDecorationData(Type#1936 decorationId, Type#24191 data); // 0x06008BCD
        protected System.Void .ctor(); // 0x06008BCE
    }

    // Token: 0x0200154D | TypeDefIndex: 5452
    public enum BoardDecorationBuilding
    {
        Type#38121 value__; // 0x0400440F
        Type#28911 Classic; // 0x04004410
        Type#28911 Fantasy; // 0x04004411
        Type#28911 Wonderland; // 0x04004412
    }

    // Token: 0x0200154E | TypeDefIndex: 5453
    public enum BoardDecorationMoney
    {
        Type#38121 value__; // 0x04004413
        Type#28916 DollarBills; // 0x04004414
        Type#28916 FantasyCoins; // 0x04004415
        Type#28916 WonderlandCards; // 0x04004416
        Type#28916 LegendOfAges; // 0x04004417
        Type#28916 Cruise; // 0x04004418
    }

    // Token: 0x0200154F | TypeDefIndex: 5455
    public class BuildingsDecorationsConfig : Type#7444
    {
        Type#51781 _buildingsDecorationsDict; // 0x04004419
        Type#16222 DecorationData { get; } // 0x170023C5
        protected virtual Type#16222 get_DecorationData(); // 0x06008BCF
        public System.Void .ctor(); // 0x06008BD0

        // Token: 0x02001550 | TypeDefIndex: 5454
        public class BuildingsDecorationsDict : Type#21940
        {
            public System.Void .ctor(); // 0x06008BD1
        }
    }

    // Token: 0x02001551 | TypeDefIndex: 5457
    public class MoneyDecorationsConfig : Type#7445
    {
        Type#54925 _moneyDecorationsDict; // 0x0400441A
        Type#16223 DecorationData { get; } // 0x170023C6
        protected virtual Type#16223 get_DecorationData(); // 0x06008BD2
        public System.Void .ctor(); // 0x06008BD3

        // Token: 0x02001552 | TypeDefIndex: 5456
        public class MoneyDecorationsDict : Type#21941
        {
            public System.Void .ctor(); // 0x06008BD4
        }
    }

    // Token: 0x02001553 | TypeDefIndex: 5458
    public class MoneyDecorationsData
    {
        Type#33905 _moneyPrefab; // 0x0400441B
        Type#33905 _cellSaleEffect; // 0x0400441C
        UnityEngine.GameObject MoneyPrefab { get; } // 0x170023C7
        UnityEngine.GameObject CellSaleEffect { get; } // 0x170023C8
        public UnityEngine.GameObject get_MoneyPrefab(); // 0x06008BD5
        public UnityEngine.GameObject get_CellSaleEffect(); // 0x06008BD6
        public System.Void .ctor(); // 0x06008BD7
    }

}