// Assembly: Creobit.Adverising.Dummy.dll

namespace Creobit.Advertising
{
    // Token: 0x02000004 | TypeDefIndex: 21373
    public sealed class AdvertisementDummy : Creobit.Advertising.IAdvertisement
    {
        Type#45734 Id; // 0x04000006
        Type#45734 Tag; // 0x04000007
        Type#28949 <IsReady>k__BackingField; // 0x04000008
        System.String Creobit.Advertising.IAdvertisement.Id { get; } // 0x17000001
        System.Boolean Creobit.Advertising.IAdvertisement.IsReady { get; } // 0x17000002
        System.Boolean IsReady { get; set; } // 0x17000003
        public virtual System.String ToString(); // 0x06000003
        private virtual System.String Creobit.Advertising.IAdvertisement.get_Id(); // 0x06000004
        private virtual System.Boolean Creobit.Advertising.IAdvertisement.get_IsReady(); // 0x06000005
        private virtual System.Void Creobit.Advertising.IAdvertisement.Prepare(System.Action onComplete, System.Action onFailure); // 0x06000006
        private virtual System.Void Creobit.Advertising.IAdvertisement.Show(System.Action onComplete, System.Action onSkip, System.Action onFailure); // 0x06000007
        public System.Void .ctor(System.String id, System.String tag); // 0x06000008
        private System.Boolean get_IsReady(); // 0x06000009
        private System.Void set_IsReady(System.Boolean value); // 0x0600000A
    }

    // Token: 0x02000005 | TypeDefIndex: 21374
    public interface IAdvertisementDummy
    {
        Creobit.Advertising.IPromoterDummy Promoter { get; } // 0x17000004
        System.String Tag { get; } // 0x17000005
        Creobit.Advertising.IPromoterDummy get_Promoter(); // 0x0600000B
        System.String get_Tag(); // 0x0600000C
    }

    // Token: 0x02000006 | TypeDefIndex: 21375
    public interface IPromoterDummy
    {
        Creobit.Advertising.PromoterConfigurationDummy Configuration { get; } // 0x17000006
        Creobit.Advertising.PromoterConfigurationDummy get_Configuration(); // 0x0600000D
    }

    // Token: 0x02000007 | TypeDefIndex: 21376
    public sealed class PromoterConfigurationDummy
    {
        Type#12313 _advertisementMap; // 0x04000009
        Type#12312 AdvertisementMap { get; set; } // 0x17000007
        public Type#12312 get_AdvertisementMap(); // 0x0600000E
        public System.Void set_AdvertisementMap(Type#12312 value); // 0x0600000F
        public System.Void .ctor(); // 0x06000010
    }

    // Token: 0x02000008 | TypeDefIndex: 21377
    public sealed class PromoterDummy : Creobit.Advertising.IPromoter
    {
        Type#6342 ExceptionDetected; // 0x0400000A
        Type#42680 Configuration; // 0x0400000B
        Type#13675 _advertisements; // 0x0400000C
        Type#12383 Creobit.Advertising.IPromoter.Advertisements { get; } // 0x17000008
        Type#13674 Advertisements { get; set; } // 0x17000009
        event Type#6341 ExceptionDetected; // 0x14000001
        public virtual System.Void add_ExceptionDetected(Type#6341 value); // 0x06000011
        public virtual System.Void remove_ExceptionDetected(Type#6341 value); // 0x06000012
        private virtual Type#12383 Creobit.Advertising.IPromoter.get_Advertisements(); // 0x06000013
        private virtual System.Void Creobit.Advertising.IPromoter.Initialize(System.Action onComplete, System.Action onFailure); // 0x06000014
        public System.Void .ctor(Creobit.Advertising.PromoterConfigurationDummy configuration); // 0x06000015
        private Type#13674 get_Advertisements(); // 0x06000016
        private System.Void set_Advertisements(Type#13674 value); // 0x06000017
        internal System.Void RaiseExceptionDetected(System.Exception exception); // 0x06000018
        private System.Void UpdateAdvertisements(); // 0x06000019
        private Type#17630 <UpdateAdvertisements>g__CreateAdvertisements|13_0(); // 0x0600001A
    }

}