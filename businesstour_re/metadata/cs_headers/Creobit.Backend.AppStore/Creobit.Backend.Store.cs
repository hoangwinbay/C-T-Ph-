// Assembly: Creobit.Backend.AppStore.dll

namespace Creobit.Backend.Store
{
    // Token: 0x02000004 | TypeDefIndex: 21460
    public sealed class AppStoreStore : Creobit.Backend.Store.UnityStore, Creobit.Backend.Store.IAppStoreStore, Creobit.Backend.Store.IUnityStore, Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable, Creobit.Backend.Store.IRestorableStore
    {
        UnityEngine.Purchasing.IAppleExtensions Creobit.Backend.Store.IAppStoreStore.AppleExtensions { get; } // 0x17000001
        private virtual UnityEngine.Purchasing.IAppleExtensions Creobit.Backend.Store.IAppStoreStore.get_AppleExtensions(); // 0x06000003
        public System.Void .ctor(); // 0x06000004
    }

    // Token: 0x02000005 | TypeDefIndex: 21461
    public interface IAppStoreStore : Creobit.Backend.Store.IUnityStore, Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable, Creobit.Backend.Store.IRestorableStore
    {
        UnityEngine.Purchasing.IAppleExtensions AppleExtensions { get; } // 0x17000002
        UnityEngine.Purchasing.IAppleExtensions get_AppleExtensions(); // 0x06000005
    }

}