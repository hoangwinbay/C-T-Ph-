// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.Wallet
{
    // Token: 0x02000016 | TypeDefIndex: 20537
    internal sealed class Currency : Creobit.Backend.Wallet.ICurrency, Creobit.Backend.IConsumable, Creobit.Backend.ICountable, Creobit.Backend.IGrantable, Creobit.Backend.IIdentifiable
    {
        Type#45731 Id; // 0x04000021
        Type#7174 _consumeDelegate; // 0x04000022
        Type#7174 _grantDelegate; // 0x04000023
        Type#38101 <Count>k__BackingField; // 0x04000024
        System.Int32 Creobit.Backend.ICountable.Count { get; } // 0x17000005
        System.String Creobit.Backend.IIdentifiable.Id { get; } // 0x17000006
        Type#7173 ConsumeDelegate { get; set; } // 0x17000007
        System.Int32 Count { get; set; } // 0x17000008
        Type#7173 GrantDelegate { get; set; } // 0x17000009
        public virtual System.String ToString(); // 0x06000024
        private virtual System.Void Creobit.Backend.IConsumable.Consume(System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000025
        private virtual System.Int32 Creobit.Backend.ICountable.get_Count(); // 0x06000026
        private virtual System.Void Creobit.Backend.IGrantable.Grant(System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000027
        private virtual System.String Creobit.Backend.IIdentifiable.get_Id(); // 0x06000028
        public System.Void .ctor(System.String id); // 0x06000029
        public Type#7173 get_ConsumeDelegate(); // 0x0600002A
        public System.Void set_ConsumeDelegate(Type#7173 value); // 0x0600002B
        public System.Int32 get_Count(); // 0x0600002C
        public System.Void set_Count(System.Int32 value); // 0x0600002D
        public Type#7173 get_GrantDelegate(); // 0x0600002E
        public System.Void set_GrantDelegate(Type#7173 value); // 0x0600002F
        private System.Void Consume(Creobit.Backend.Wallet.ICurrency currency, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000030
        private System.Void Grant(Creobit.Backend.Wallet.ICurrency currency, System.UInt32 count, System.Action onComplete, System.Action onFailure); // 0x06000031
    }

    // Token: 0x02000017 | TypeDefIndex: 20538
    public interface ICurrency : Creobit.Backend.IConsumable, Creobit.Backend.ICountable, Creobit.Backend.IGrantable, Creobit.Backend.IIdentifiable
    {
    }

    // Token: 0x02000018 | TypeDefIndex: 20539
    public interface IWallet : Creobit.Backend.IRefreshable
    {
        Type#12394 Currencies { get; } // 0x1700000A
        Type#12394 get_Currencies(); // 0x06000032
    }

}