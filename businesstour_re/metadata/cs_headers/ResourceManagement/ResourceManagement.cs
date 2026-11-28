// Assembly: ResourceManagement.dll

namespace ResourceManagement
{
    // Token: 0x0200000C | TypeDefIndex: 21126
    public class AssetBundlesHelper
    {
        Type#45744 AssetBundleManifestFileName; // 0x0400000F
        Type#45744 ManifestName; // 0x04000010
        Type#45744 EditorAssetsPath; // 0x04000011
        Type#45735 MainMenuBundle; // 0x04000012
        Type#45735 GlobalNavMapsBundle; // 0x04000013
        Type#45735 InputProviderBundle; // 0x04000014
        Type#45735 _btKidsBundle; // 0x04000015
        Type#45735 ButtonsBundleRegex; // 0x04000016
        Type#28060 BundlesManifest; // 0x04000017
        Type#8376 LoadedBundles; // 0x04000018
        Type#11092 BundlesRegexNotToUnload; // 0x04000019
        Type#11105 BundlesNotToUnload; // 0x0400001A
        Type#28067 AssetBundlesSource; // 0x0400001B
        private static System.Void .cctor(); // 0x06000017
        private static UnityEngine.AssetBundleManifest SearchManifestInLoaded(); // 0x06000018
        public static Type#154 LoadAsset(System.String path); // 0x06000019
        public static System.Void UnloadBundles(); // 0x0600001A
        private static UnityEngine.AssetBundle GetBundle(System.String path); // 0x0600001B
        private static System.String GetBundleName(System.String directory); // 0x0600001C
        private static System.Void LoadDependencies(System.String bundleName); // 0x0600001D
        private static Type#23617 AssetNameAndDirectory(System.String path); // 0x0600001E
        private static UnityEngine.AssetBundle LoadOrGetCachedBundle(System.String name); // 0x0600001F
        public static Type#25406 LoadAll(System.String path); // 0x06000020
        private static System.Boolean TypeIsComponent(System.Type type); // 0x06000021
        public System.Void .ctor(); // 0x06000022
        internal static System.Boolean <UnloadBundles>g__IsUnloadable|16_0(System.String bundle); // 0x06000023
        internal static System.Boolean <UnloadBundles>g__IsSprite|16_1(System.String bundle); // 0x06000024

        // Token: 0x0200000D | TypeDefIndex: 21124
        private sealed class <>c
        {
            Type#51437 <>9; // 0x0400001C
            private static System.Void .cctor(); // 0x06000025
            public System.Void .ctor(); // 0x06000026
            internal System.Boolean <.cctor>b__13_0(System.String bundle); // 0x06000027
        }

        // Token: 0x0200000E | TypeDefIndex: 21125
        private sealed class <>c__DisplayClass13_0
        {
            Type#45727 bundle; // 0x0400001D
            public System.Void .ctor(); // 0x06000028
            internal System.Boolean <.cctor>b__1(System.Text.RegularExpressions.Regex x); // 0x06000029
        }
    }

    // Token: 0x0200000F | TypeDefIndex: 21127
    public interface IResourceManager
    {
        Type#626 Load(System.String name); // 0x0600002A
        Type#25446 LoadAll(System.String name); // 0x0600002B
        System.Void UnloadBundles(); // 0x0600002C
    }

    // Token: 0x02000010 | TypeDefIndex: 21128
    public static class ResourceManagementConstants
    {
        Type#45747 BundlesPostfix; // 0x0400001E
        Type#45747 BundlesExtension; // 0x0400001F
        System.String BundlesFullPostfix { get; } // 0x17000002
        public static System.String get_BundlesFullPostfix(); // 0x0600002D
    }

    // Token: 0x02000011 | TypeDefIndex: 21130
    public sealed class ResourceManager : ResourceManagement.IResourceManager
    {
        Type#43695 _resourcesData; // 0x04000020
        public System.Void .ctor(); // 0x0600002E
        public static System.Void LoadAssetAsync(System.String path, Type#5924 onLoaded); // 0x0600002F
        public virtual Type#1497 Load(System.String path); // 0x06000030
        private static Type#1502 LoadAsset(System.String path, System.Boolean bundled); // 0x06000031
        private static Type#25479 LoadAllAssets(System.String path, System.Boolean bundled); // 0x06000032
        public static Type#1501 LoadAsset(System.String path); // 0x06000033
        public static Type#25478 LoadAllAssets(System.String path); // 0x06000034
        public virtual Type#25477 LoadAll(System.String path); // 0x06000035
        public virtual System.Void UnloadBundles(); // 0x06000036
        public static System.Void LogError(System.String message); // 0x06000037

        // Token: 0x02000012 | TypeDefIndex: 21129
        private sealed class <>c__DisplayClass2_0`1
        {
            Type#6008 onLoaded; // 0x04000021
            Type#45727 path; // 0x04000022
            Type#43680 resourceRequest; // 0x04000023
            public System.Void .ctor(); // 0x06000038
            internal System.Void <LoadAssetAsync>g__CheckAssetAndReturn|0(UnityEngine.AsyncOperation operation); // 0x06000039
        }
    }

    // Token: 0x02000013 | TypeDefIndex: 21131
    public class InternalResourcesData
    {
        Type#45727 relativePath; // 0x04000024
        Type#45727 resourceName; // 0x04000025
        Type#28953 isBundledResource; // 0x04000026
        public System.Void .ctor(); // 0x0600003A
    }

    // Token: 0x02000014 | TypeDefIndex: 21132
    public class ResourcesData : UnityEngine.ScriptableObject
    {
        Type#26407 _data; // 0x04000027
        Type#8436 _keyPath; // 0x04000028
        public System.Void Clear(); // 0x0600003B
        public System.Void Fill(Type#26406 data); // 0x0600003C
        public System.String GetResourceFullNameByShortName(System.String name); // 0x0600003D
        public System.Boolean ResourceIsBundled(System.String name); // 0x0600003E
        private ResourceManagement.InternalResourcesData GetResource(System.String key); // 0x0600003F
        private System.Void Initialize(); // 0x06000040
        public System.Void .ctor(); // 0x06000041
    }

}