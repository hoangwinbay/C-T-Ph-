// Assembly: Assembly-CSharp.dll

namespace BusinessTour.SeedCalculator.Tests
{
    // Token: 0x020014A6 | TypeDefIndex: 5285
    public class SeedByRoomIdCalculatorFromString : BusinessTour.ISeedCalculator
    {
        Type#19178 _seed; // 0x04004208
        Type#45723 _roomName; // 0x04004209
        public System.Void .ctor(System.String roomName); // 0x06008868
        public virtual System.Int32 Calculate(); // 0x06008869
        public static System.Void SetConstantSeed(CodeStage.AntiCheat.ObscuredTypes.ObscuredInt seed); // 0x0600886A
        public static System.Void ResetConstantSeed(); // 0x0600886B
    }

}