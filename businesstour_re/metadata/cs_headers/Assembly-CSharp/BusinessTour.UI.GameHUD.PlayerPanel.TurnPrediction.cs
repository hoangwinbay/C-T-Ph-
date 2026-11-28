// Assembly: Assembly-CSharp.dll

namespace BusinessTour.UI.GameHUD.PlayerPanel.TurnPrediction
{
    // Token: 0x020014A5 | TypeDefIndex: 5284
    public class ReactiveFixedSizedQueue : Type#21527
    {
        Type#38101 <Size>k__BackingField; // 0x04004205
        Type#21618 Count; // 0x04004206
        Type#31859 _objectToEnqueue; // 0x04004207
        System.Int32 Size { get; set; } // 0x1700230B
        System.Boolean IsThereObjectInStash { get; } // 0x1700230C
        BusinessTour.DiceRollRowController ObjectInStash { get; } // 0x1700230D
        public System.Int32 get_Size(); // 0x0600885F
        private System.Void set_Size(System.Int32 value); // 0x06008860
        public System.Boolean get_IsThereObjectInStash(); // 0x06008861
        public BusinessTour.DiceRollRowController get_ObjectInStash(); // 0x06008862
        public System.Void .ctor(System.Int32 size); // 0x06008863
        public System.Void Initialize(BusinessTour.DiceRollRowController obj); // 0x06008864
        public System.Boolean TryEnqueue(BusinessTour.DiceRollRowController obj); // 0x06008865
        public System.Void Dequeue(); // 0x06008866
        public System.Void ClearStash(); // 0x06008867
    }

}