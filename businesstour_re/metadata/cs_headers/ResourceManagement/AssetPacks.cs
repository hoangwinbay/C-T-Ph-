// Assembly: ResourceManagement.dll

namespace AssetPacks
{
    // Token: 0x02000004 | TypeDefIndex: 21118
    public class AssetBundlesBelongingInfo : UnityEngine.ScriptableObject
    {
        Type#17666 _info; // 0x04000006
        Type#8491 HashedInfo { get; } // 0x17000001
        private Type#8491 get_HashedInfo(); // 0x06000003
        public System.Void Add(System.String bundleName, System.String packName); // 0x06000004
        public System.String GetPackName(System.String bundleName); // 0x06000005
        public System.Void Clear(); // 0x06000006
        public System.Void .ctor(); // 0x06000007

        // Token: 0x02000005 | TypeDefIndex: 21116
        private sealed class <>c
        {
            Type#51434 <>9; // 0x04000007
            Type#10357 <>9__2_0; // 0x04000008
            Type#10357 <>9__2_1; // 0x04000009
            private static System.Void .cctor(); // 0x06000008
            public System.Void .ctor(); // 0x06000009
            internal System.String <get_HashedInfo>b__2_0(AssetPacks.BelongingInfo info); // 0x0600000A
            internal System.String <get_HashedInfo>b__2_1(AssetPacks.BelongingInfo info); // 0x0600000B
        }

        // Token: 0x02000006 | TypeDefIndex: 21117
        private sealed class <>c__DisplayClass3_0
        {
            Type#45727 bundleName; // 0x0400000A
            public System.Void .ctor(); // 0x0600000C
            internal System.Boolean <Add>b__0(AssetPacks.BelongingInfo info); // 0x0600000D
        }
    }

    // Token: 0x02000007 | TypeDefIndex: 21119
    public class BelongingInfo
    {
        Type#45727 BundleName; // 0x0400000B
        Type#45727 PackName; // 0x0400000C
        public System.Void .ctor(); // 0x0600000E
    }

    // Token: 0x02000008 | TypeDefIndex: 21120
    public abstract class AssetBundlesSource
    {
        public abstract UnityEngine.AssetBundle GetBundle(System.String name); // 0x0600000F
        protected System.Void .ctor(); // 0x06000010
    }

    // Token: 0x02000009 | TypeDefIndex: 21121
    public class AssetBundlesSourceFactory
    {
        Type#45744 BUNDLES_BELONGING_INFO_RESOURCE_NAME; // 0x0400000D
        public AssetPacks.AssetBundlesSource Create(); // 0x06000011
        public System.Void .ctor(); // 0x06000012
    }

    // Token: 0x0200000A | TypeDefIndex: 21122
    public class ExternalFolderBundlesSource : AssetPacks.AssetBundlesSource
    {
        Type#45731 BundlesFolder; // 0x0400000E
        public virtual UnityEngine.AssetBundle GetBundle(System.String name); // 0x06000013
        public System.Void .ctor(); // 0x06000014
    }

    // Token: 0x0200000B | TypeDefIndex: 21123
    public class StreamingAssetsBundlesSource : AssetPacks.AssetBundlesSource
    {
        public virtual UnityEngine.AssetBundle GetBundle(System.String name); // 0x06000015
        public System.Void .ctor(); // 0x06000016
    }

}