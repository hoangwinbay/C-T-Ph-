// Assembly: Assembly-CSharp.dll

namespace BusinessTour.AntiCheat
{
    // Token: 0x020015B1 | TypeDefIndex: 5553
    public static class BasicGameStats
    {
        Type#44277 hasUnviewedItems; // 0x04004509
        Type#44277 gamesPlayed; // 0x0400450A
        Type#44277 gamesWon; // 0x0400450B
        Type#44277 gamesEnded; // 0x0400450C
        Type#44277 selectedDiceId; // 0x0400450D
        Type#44277 fishkiMaximumEver; // 0x0400450E
        Type#44277 firstTime; // 0x0400450F
        Type#44277 winsLineMonopoly; // 0x04004510
        Type#44277 winsTripleMonopoly; // 0x04004511
        Type#44277 winsResortMonopoly; // 0x04004512
        Type#44277 winsEnemiesBankrupt; // 0x04004513
        Type#44277 travelsDone; // 0x04004514
        Type#44277 blackoutsDone; // 0x04004515
        Type#44277 escapedJailFirstTry; // 0x04004516
        Type#44277 highestRentMultiplier; // 0x04004517
        Type#44277 threePairsInRowDone; // 0x04004518
        public static Type#18248 GetAllVauesList(); // 0x06008D7F
        private static System.Void ProcessDataFromPlayfabResult(Type#8522 resultData); // 0x06008D80
        public static System.Void SaveSpecificDataToPlayfab(System.String key, System.String value, System.Boolean isPublic); // 0x06008D81
        public static System.Void RemoveDataFromPlayfab(); // 0x06008D82
        private static System.Void HandleUpdateUserDataResult(PlayFab.ClientModels.UpdateUserDataResult result); // 0x06008D83
        private static System.Void SaveAllDataToPlayfab(); // 0x06008D84
        private static System.Void AddValue(Type#8491 dictionary, BusinessTour.AntiCheat.SecuredValueAsPlayerData value); // 0x06008D85
        private static System.Void SaveDataToPlayfab(Type#8491 dataDictionary, PlayFab.ClientModels.UserDataPermission permission); // 0x06008D86
        private static System.Void .cctor(); // 0x06008D87

        // Token: 0x020015B2 | TypeDefIndex: 5552
        private sealed class <>c
        {
            Type#51634 <>9; // 0x04004519
            Type#6871 <>9__19_0; // 0x0400451A
            Type#6698 <>9__19_1; // 0x0400451B
            Type#6871 <>9__23_0; // 0x0400451C
            Type#6698 <>9__23_1; // 0x0400451D
            private static System.Void .cctor(); // 0x06008D88
            public System.Void .ctor(); // 0x06008D89
            internal System.Void <RemoveDataFromPlayfab>b__19_0(PlayFab.ClientModels.UpdateUserDataResult result); // 0x06008D8A
            internal System.Void <RemoveDataFromPlayfab>b__19_1(PlayFab.PlayFabError error); // 0x06008D8B
            internal System.Void <SaveDataToPlayfab>b__23_0(PlayFab.ClientModels.UpdateUserDataResult result); // 0x06008D8C
            internal System.Void <SaveDataToPlayfab>b__23_1(PlayFab.PlayFabError error); // 0x06008D8D
        }
    }

    // Token: 0x020015B3 | TypeDefIndex: 5554
    public interface ISecuredValue`1
    {
        Type#2316 Get(); // 0x06008D8E
        System.String GetName(); // 0x06008D8F
    }

    // Token: 0x020015B4 | TypeDefIndex: 5555
    public interface ISecuredValueInt : Type#16450
    {
        System.Boolean Subtract(System.UInt32 changeValue, Type#27446 onFinish); // 0x06008D90
    }

    // Token: 0x020015B5 | TypeDefIndex: 5556
    public class SecuredValueSimple : BusinessTour.AntiCheat.ISecuredValueInt, Type#16450
    {
        Type#41235 value; // 0x0400451E
        public System.Void .ctor(System.UInt32 v); // 0x06008D91
        public virtual System.UInt32 Get(); // 0x06008D92
        public virtual System.String GetName(); // 0x06008D93
        public virtual System.Boolean Subtract(System.UInt32 changeValue, Type#27446 onFinish); // 0x06008D94
    }

    // Token: 0x020015B6 | TypeDefIndex: 5557
    public interface ISecuredValueFromInventory
    {
        System.Void UpdateFromInventory(PlayFab.ClientModels.GetUserInventoryResult result); // 0x06008D95
    }

    // Token: 0x020015B7 | TypeDefIndex: 5560
    public class SecuredValueAsInventoryItem : BusinessTour.AntiCheat.ISecuredValueInt, Type#16450, BusinessTour.AntiCheat.ISecuredValueFromInventory
    {
        Type#45723 itemId; // 0x0400451F
        Type#41235 value; // 0x04004520
        Type#45723 instanceId; // 0x04004521
        public System.Void .ctor(System.String itemId); // 0x06008D96
        public virtual System.UInt32 Get(); // 0x06008D97
        public virtual System.Boolean Subtract(System.UInt32 changeValue, Type#27446 onFinish); // 0x06008D98
        public virtual System.Void UpdateFromInventory(PlayFab.ClientModels.GetUserInventoryResult result); // 0x06008D99
        public virtual System.String GetName(); // 0x06008D9A
        internal System.Void UpdateFromPurchase(PlayFab.ClientModels.PurchaseItemResult result); // 0x06008D9B

        // Token: 0x020015B8 | TypeDefIndex: 5558
        private sealed class <>c
        {
            Type#56755 <>9; // 0x04004522
            Type#6698 <>9__5_1; // 0x04004523
            private static System.Void .cctor(); // 0x06008D9C
            public System.Void .ctor(); // 0x06008D9D
            internal System.Void <Subtract>b__5_1(PlayFab.PlayFabError error); // 0x06008D9E
        }

        // Token: 0x020015B9 | TypeDefIndex: 5559
        private sealed class <>c__DisplayClass5_0
        {
            Type#27436 onFinish; // 0x04004524
            public System.Void .ctor(); // 0x06008D9F
            internal System.Void <Subtract>b__0(PlayFab.ClientModels.ConsumeItemResult result); // 0x06008DA0
        }
    }

    // Token: 0x020015BA | TypeDefIndex: 5561
    public class SecuredValueAsPlayerData : BusinessTour.AntiCheat.ISecuredValueInt, Type#16450
    {
        Type#41235 _value; // 0x04004525
        Type#41235 _defaultValue; // 0x04004526
        Type#41227 _name; // 0x04004527
        Type#28949 _autosaveToPlayfab; // 0x04004528
        Type#28949 <IsPublic>k__BackingField; // 0x04004529
        System.Boolean IsPublic { get; set; } // 0x1700244A
        public System.Boolean get_IsPublic(); // 0x06008DA1
        private System.Void set_IsPublic(System.Boolean value); // 0x06008DA2
        public System.Void .ctor(System.UInt32 newValue, System.String newName, Type#28971 autosaveToPlayfab, Type#28971 isPublic); // 0x06008DA3
        public System.Void Set(System.UInt32 value, Type#28971 disableAutosave); // 0x06008DA4
        public virtual System.UInt32 Get(); // 0x06008DA5
        public virtual System.String GetName(); // 0x06008DA6
        public System.Boolean ChangeBy(System.Int32 changeValue); // 0x06008DA7
        public System.Void ResetToDefault(); // 0x06008DA8
        public virtual System.Boolean Subtract(System.UInt32 changeValue, Type#27446 onFinish); // 0x06008DA9
    }

}