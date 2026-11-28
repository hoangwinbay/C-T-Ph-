// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend
{
    // Token: 0x02000004 | TypeDefIndex: 19864
    internal sealed class Accessor
    {
        Type#38674 KeyAttribute; // 0x04000006
        Type#42730 PropertyInfo; // 0x04000007
        System.String Key { get; } // 0x17000001
        System.TypeCode TypeCode { get; } // 0x17000002
        public virtual System.String ToString(); // 0x06000003
        public System.Void .ctor(System.Reflection.PropertyInfo propertyInfo, Creobit.Backend.KeyAttribute keyAttribute); // 0x06000004
        public System.String get_Key(); // 0x06000005
        public System.TypeCode get_TypeCode(); // 0x06000006
        public System.Object GetValue(System.Object instance); // 0x06000007
        public System.Void SetValue(System.Object instance, System.Object value); // 0x06000008
    }

    // Token: 0x02000005 | TypeDefIndex: 19865
    public sealed class AccountManagement : Creobit.Backend.IAccountManagement
    {
        Type#36640 <Auth>k__BackingField; // 0x04000008
        Type#35139 <Link>k__BackingField; // 0x04000009
        Creobit.Backend.Auth.IPlayFabAuth Auth { get; } // 0x17000003
        Creobit.Backend.Link.IBasicLink Link { get; } // 0x17000004
        public virtual Creobit.Backend.Auth.IPlayFabAuth get_Auth(); // 0x06000009
        public virtual Creobit.Backend.Link.IBasicLink get_Link(); // 0x0600000A
        public System.Void .ctor(Creobit.Backend.Auth.IPlayFabAuth auth, Creobit.Backend.Link.IBasicLink link); // 0x0600000B
    }

    // Token: 0x02000006 | TypeDefIndex: 19866
    public interface IAccountManagement
    {
        Creobit.Backend.Auth.IPlayFabAuth Auth { get; } // 0x17000005
        Creobit.Backend.Link.IBasicLink Link { get; } // 0x17000006
        Creobit.Backend.Auth.IPlayFabAuth get_Auth(); // 0x0600000C
        Creobit.Backend.Link.IBasicLink get_Link(); // 0x0600000D
    }

    // Token: 0x02000007 | TypeDefIndex: 19867
    public interface IPlayFabErrorHandler
    {
        System.Void Process(PlayFab.PlayFabError error); // 0x0600000E
    }

    // Token: 0x02000008 | TypeDefIndex: 19868
    public sealed class PlayFabErrorHandler : Creobit.Backend.IPlayFabErrorHandler
    {
        Type#42073 Default; // 0x0400000A
        Type#6696 OnError; // 0x0400000B
        event Type#6695 OnError; // 0x14000001
        public System.Void add_OnError(Type#6695 value); // 0x0600000F
        public System.Void remove_OnError(Type#6695 value); // 0x06000010
        public virtual System.Void Process(PlayFab.PlayFabError error); // 0x06000011
        public System.Void .ctor(); // 0x06000012
        private static System.Void .cctor(); // 0x06000013
    }

}