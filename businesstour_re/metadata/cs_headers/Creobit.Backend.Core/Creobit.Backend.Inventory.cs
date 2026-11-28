// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.Inventory
{
    // Token: 0x02000035 | TypeDefIndex: 20568
    public interface IInventory : Creobit.Backend.IRefreshable
    {
        Type#12407 Items { get; } // 0x17000033
        Type#12407 get_Items(); // 0x0600009E
    }

    // Token: 0x02000036 | TypeDefIndex: 20569
    public interface IItem : Creobit.Backend.IConsumable, Creobit.Backend.ICountable, Creobit.Backend.IGrantable, Creobit.Backend.IIdentifiable
    {
        Type#12394 BundledCurrencies { get; } // 0x17000034
        Type#12407 BundledItems { get; } // 0x17000035
        Type#12394 get_BundledCurrencies(); // 0x0600009F
        Type#12407 get_BundledItems(); // 0x060000A0
    }

    // Token: 0x02000037 | TypeDefIndex: 20570
    internal class Item : Creobit.Backend.Inventory.IItem, Creobit.Backend.IConsumable, Creobit.Backend.ICountable, Creobit.Backend.IGrantable, Creobit.Backend.IIdentifiable
    {
        Type#45731 Id; // 0x0400005B
        Type#13710 _bundledCurrencies; // 0x0400005C
        Type#13720 _bundledItems; // 0x0400005D
        Type#7176 _consumeDelegate; // 0x0400005E
        Type#7176 _grantDelegate; // 0x0400005F
        Type#38101 <Count>k__BackingField; // 0x04000060
        System.Int32 Creobit.Backend.ICountable.Count { get; } // 0x17000036
        System.String Creobit.Backend.IIdentifiable.Id { get; } // 0x17000037
        Type#12394 Creobit.Backend.Inventory.IItem.BundledCurrencies { get; } // 0x17000038
        Type#12407 Creobit.Backend.Inventory.IItem.BundledItems { get; } // 0x17000039
        Type#7175 ConsumeDelegate { get; set; } // 0x1700003A
        Type#13709 BundledCurrencies { get; set; } // 0x1700003B
        Type#13719 BundledItems { get; set; } // 0x1700003C
        System.Int32 Count { get; set; } // 0x1700003D
        Type#7175 GrantDelegate { get; set; } // 0x1700003E
        public virtual System.String ToString(); // 0x060000A1
        private virtual System.Void Creobit.Backend.IConsumable.Consume(System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x060000A2
        private virtual System.Int32 Creobit.Backend.ICountable.get_Count(); // 0x060000A3
        private virtual System.Void Creobit.Backend.IGrantable.Grant(System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x060000A4
        private virtual System.String Creobit.Backend.IIdentifiable.get_Id(); // 0x060000A5
        private virtual Type#12394 Creobit.Backend.Inventory.IItem.get_BundledCurrencies(); // 0x060000A6
        private virtual Type#12407 Creobit.Backend.Inventory.IItem.get_BundledItems(); // 0x060000A7
        public System.Void .ctor(System.String id); // 0x060000A8
        public Type#7175 get_ConsumeDelegate(); // 0x060000A9
        public System.Void set_ConsumeDelegate(Type#7175 value); // 0x060000AA
        public Type#13709 get_BundledCurrencies(); // 0x060000AB
        public System.Void set_BundledCurrencies(Type#13709 value); // 0x060000AC
        public Type#13719 get_BundledItems(); // 0x060000AD
        public System.Void set_BundledItems(Type#13719 value); // 0x060000AE
        public System.Int32 get_Count(); // 0x060000AF
        public System.Void set_Count(System.Int32 value); // 0x060000B0
        public Type#7175 get_GrantDelegate(); // 0x060000B1
        public System.Void set_GrantDelegate(Type#7175 value); // 0x060000B2
        private System.Void Consume(Creobit.Backend.Inventory.IItem item, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x060000B3
        private System.Void Grant(Creobit.Backend.Inventory.IItem item, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x060000B4
    }

}