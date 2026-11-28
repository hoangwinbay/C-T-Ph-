// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.User
{
    // Token: 0x02000010 | TypeDefIndex: 19876
    public interface IPlayFabUser : Creobit.Backend.User.IUser
    {
        System.String Id { get; } // 0x17000010
        System.Boolean IsNewlyCreated { get; } // 0x17000011
        System.String get_Id(); // 0x06000038
        System.Boolean get_IsNewlyCreated(); // 0x06000039
    }

    // Token: 0x02000011 | TypeDefIndex: 19877
    public interface IPlayFabUserData : Creobit.Backend.User.IUserData
    {
    }

    // Token: 0x02000012 | TypeDefIndex: 19882
    public sealed class PlayFabUser : Creobit.Backend.User.IPlayFabUser, Creobit.Backend.User.IUser
    {
        Type#38124 MAX_RETRY_COUNT; // 0x0400001C
        Type#36640 PlayFabAuth; // 0x0400001D
        Type#35759 _exceptionHandler; // 0x0400001E
        Type#36642 _playFabErrorHandler; // 0x0400001F
        System.String Creobit.Backend.User.IUser.AvatarUrl { get; } // 0x17000012
        System.String Creobit.Backend.User.IUser.Name { get; } // 0x17000013
        System.String Creobit.Backend.User.IPlayFabUser.Id { get; } // 0x17000014
        System.Boolean Creobit.Backend.User.IPlayFabUser.IsNewlyCreated { get; } // 0x17000015
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x17000016
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x17000017
        PlayFab.ClientModels.LoginResult LoginResult { get; } // 0x17000018
        PlayFab.ClientModels.UserTitleInfo TitleInfo { get; } // 0x17000019
        private virtual System.String Creobit.Backend.User.IUser.get_AvatarUrl(); // 0x0600003A
        private virtual System.String Creobit.Backend.User.IUser.get_Name(); // 0x0600003B
        private virtual System.Void Creobit.Backend.User.IUser.Refresh(System.Action onComplete, System.Action onFailure); // 0x0600003C
        private virtual System.Void Creobit.Backend.User.IUser.SetAvatarUrl(System.String avatarUrl, System.Action onComplete, System.Action onFailure); // 0x0600003D
        private virtual System.Void Creobit.Backend.User.IUser.SetName(System.String name, System.Action onComplete, System.Action onFailure); // 0x0600003E
        private virtual System.String Creobit.Backend.User.IPlayFabUser.get_Id(); // 0x0600003F
        private virtual System.Boolean Creobit.Backend.User.IPlayFabUser.get_IsNewlyCreated(); // 0x06000040
        public System.Void .ctor(Creobit.Backend.Auth.IPlayFabAuth playFabAuth); // 0x06000041
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x06000042
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x06000043
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x06000044
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x06000045
        private PlayFab.ClientModels.LoginResult get_LoginResult(); // 0x06000046
        private PlayFab.ClientModels.UserTitleInfo get_TitleInfo(); // 0x06000047

        // Token: 0x02000013 | TypeDefIndex: 19878
        private sealed class <>c
        {
            Type#55721 <>9; // 0x04000020
            Type#27439 <>9__6_3; // 0x04000021
            private static System.Void .cctor(); // 0x06000048
            public System.Void .ctor(); // 0x06000049
            internal System.Void <Creobit.Backend.User.IUser.SetAvatarUrl>b__6_3(); // 0x0600004A
        }

        // Token: 0x02000014 | TypeDefIndex: 19879
        private sealed class <>c__DisplayClass5_0
        {
            Type#42126 <>4__this; // 0x04000022
            Type#27436 onComplete; // 0x04000023
            Type#27436 onFailure; // 0x04000024
            public System.Void .ctor(); // 0x0600004B
            internal System.Void <Creobit.Backend.User.IUser.Refresh>b__0(PlayFab.ClientModels.GetPlayerCombinedInfoResult result); // 0x0600004C
            internal System.Void <Creobit.Backend.User.IUser.Refresh>b__1(PlayFab.PlayFabError error); // 0x0600004D
        }

        // Token: 0x02000015 | TypeDefIndex: 19880
        private sealed class <>c__DisplayClass6_0
        {
            Type#45727 avatarUrl; // 0x04000025
            Type#42126 <>4__this; // 0x04000026
            Type#27436 onComplete; // 0x04000027
            Type#38105 retryCount; // 0x04000028
            Type#27436 onFailure; // 0x04000029
            public System.Void .ctor(); // 0x0600004E
            internal System.Void <Creobit.Backend.User.IUser.SetAvatarUrl>g__UpdateAvatarUrl|0(); // 0x0600004F
            internal System.Void <Creobit.Backend.User.IUser.SetAvatarUrl>b__1(PlayFab.ClientModels.EmptyResponse result); // 0x06000050
            internal System.Void <Creobit.Backend.User.IUser.SetAvatarUrl>b__2(PlayFab.PlayFabError error); // 0x06000051
        }

        // Token: 0x02000016 | TypeDefIndex: 19881
        private sealed class <>c__DisplayClass7_0
        {
            Type#42126 <>4__this; // 0x0400002A
            Type#27436 onComplete; // 0x0400002B
            Type#27436 onFailure; // 0x0400002C
            public System.Void .ctor(); // 0x06000052
            internal System.Void <Creobit.Backend.User.IUser.SetName>b__0(PlayFab.ClientModels.UpdateUserTitleDisplayNameResult result); // 0x06000053
            internal System.Void <Creobit.Backend.User.IUser.SetName>b__1(PlayFab.PlayFabError error); // 0x06000054
        }
    }

    // Token: 0x02000017 | TypeDefIndex: 19886
    public sealed class PlayFabUserData : Creobit.Backend.User.IPlayFabUserData, Creobit.Backend.User.IUserData
    {
        Type#8570 Accessors; // 0x0400002D
        Type#11079 MethodInfos; // 0x0400002E
        Type#35759 _exceptionHandler; // 0x0400002F
        Type#36642 _playFabErrorHandler; // 0x04000030
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x1700001A
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x1700001B
        private virtual System.Void Creobit.Backend.User.IUserData.Read(Type#5921 onComplete, System.Action onFailure); // 0x06000055
        private virtual System.Void Creobit.Backend.User.IUserData.Write(System.Object data, System.Action onComplete, System.Action onFailure); // 0x06000056
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x06000057
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x06000058
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x06000059
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x0600005A
        private Type#17622 CreateAccessors(System.Type type); // 0x0600005B
        private Type#1413 DeserializeData(Type#11800 inputData); // 0x0600005C
        private System.Boolean IsPublic(System.Type type); // 0x0600005D
        private System.Boolean IsReadOnly(System.Type type); // 0x0600005E
        private Type#8491 SerializeData(System.Object inputData, System.Type type); // 0x0600005F
        private Type#12322 GetAccessors(System.Type type); // 0x06000060
        private Type#18327 GetDataKeys(); // 0x06000061
        public System.Void .ctor(); // 0x06000062
        private System.Void <CreateAccessors>g__CacheProperties|12_0(Type#25072 ); // 0x06000063
        internal static System.String <SerializeData>g__Convert|16_0(System.Object value, System.TypeCode typeCode); // 0x06000064

        // Token: 0x02000018 | TypeDefIndex: 19883
        private sealed class <>c__DisplayClass0_0`1
        {
            Type#42128 <>4__this; // 0x04000031
            Type#6005 onComplete; // 0x04000032
            Type#27436 onFailure; // 0x04000033
            public System.Void .ctor(); // 0x06000065
            internal System.Void <Creobit.Backend.User.IUserData.Read>b__0(PlayFab.ClientModels.GetUserDataResult result); // 0x06000066
            internal System.Void <Creobit.Backend.User.IUserData.Read>b__1(PlayFab.PlayFabError error); // 0x06000067
            internal System.Void <Creobit.Backend.User.IUserData.Read>b__2(PlayFab.ClientModels.GetUserDataResult result); // 0x06000068
            internal System.Void <Creobit.Backend.User.IUserData.Read>b__3(PlayFab.PlayFabError error); // 0x06000069
        }

        // Token: 0x02000019 | TypeDefIndex: 19884
        private struct <>c__DisplayClass12_0
        {
            Type#47435 type; // 0x04000034
            Type#42128 <>4__this; // 0x04000035
            Type#17623 accessors; // 0x04000036
        }

        // Token: 0x0200001A | TypeDefIndex: 19885
        private sealed class <>c__DisplayClass1_0
        {
            Type#27436 onComplete; // 0x04000037
            Type#42128 <>4__this; // 0x04000038
            Type#27436 onFailure; // 0x04000039
            public System.Void .ctor(); // 0x0600006A
            internal System.Void <Creobit.Backend.User.IUserData.Write>b__0(PlayFab.ClientModels.UpdateUserDataResult result); // 0x0600006B
            internal System.Void <Creobit.Backend.User.IUserData.Write>b__1(PlayFab.PlayFabError error); // 0x0600006C
        }
    }

}