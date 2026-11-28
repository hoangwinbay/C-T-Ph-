// Assembly: Creobit.Backend.PlayFab.dll

namespace Creobit.Backend.Application
{
    // Token: 0x02000039 | TypeDefIndex: 19917
    public interface IPlayFabApplicationData : Creobit.Backend.Application.IApplicationData
    {
    }

    // Token: 0x0200003A | TypeDefIndex: 19920
    public sealed class PlayFabApplicationData : Creobit.Backend.Application.IPlayFabApplicationData, Creobit.Backend.Application.IApplicationData
    {
        Type#8570 Accessors; // 0x04000077
        Type#11079 MethodInfos; // 0x04000078
        Type#35759 _exceptionHandler; // 0x04000079
        Type#36642 _playFabErrorHandler; // 0x0400007A
        Creobit.Backend.IExceptionHandler ExceptionHandler { get; set; } // 0x17000055
        Creobit.Backend.IPlayFabErrorHandler PlayFabErrorHandler { get; set; } // 0x17000056
        private virtual System.Void Creobit.Backend.Application.IApplicationData.Read(Type#5917 onComplete, System.Action onFailure); // 0x0600010D
        public Creobit.Backend.IExceptionHandler get_ExceptionHandler(); // 0x0600010E
        public System.Void set_ExceptionHandler(Creobit.Backend.IExceptionHandler value); // 0x0600010F
        public Creobit.Backend.IPlayFabErrorHandler get_PlayFabErrorHandler(); // 0x06000110
        public System.Void set_PlayFabErrorHandler(Creobit.Backend.IPlayFabErrorHandler value); // 0x06000111
        private Type#17622 CreateAccessors(System.Type type); // 0x06000112
        private Type#1405 DeserializeData(Type#11791 inputData); // 0x06000113
        private Type#12322 GetAccessors(System.Type type); // 0x06000114
        private Type#18327 GetDataKeys(); // 0x06000115
        public System.Void .ctor(); // 0x06000116
        private System.Void <CreateAccessors>g__CacheProperties|11_0(Type#25069 ); // 0x06000117

        // Token: 0x0200003B | TypeDefIndex: 19918
        private sealed class <>c__DisplayClass0_0`1
        {
            Type#42045 <>4__this; // 0x0400007B
            Type#6003 onComplete; // 0x0400007C
            Type#27436 onFailure; // 0x0400007D
            public System.Void .ctor(); // 0x06000118
            internal System.Void <Creobit.Backend.Application.IApplicationData.Read>b__0(PlayFab.ClientModels.GetTitleDataResult result); // 0x06000119
            internal System.Void <Creobit.Backend.Application.IApplicationData.Read>b__1(PlayFab.PlayFabError error); // 0x0600011A
        }

        // Token: 0x0200003C | TypeDefIndex: 19919
        private struct <>c__DisplayClass11_0
        {
            Type#47435 type; // 0x0400007E
            Type#42045 <>4__this; // 0x0400007F
            Type#17623 accessors; // 0x04000080
        }
    }

}