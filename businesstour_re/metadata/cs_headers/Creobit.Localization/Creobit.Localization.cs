// Assembly: Creobit.Localization.dll

namespace Creobit.Localization
{
    // Token: 0x02000004 | TypeDefIndex: 21201
    public abstract class AssetLoader : UnityEngine.ScriptableObject
    {
        public abstract Type#155 Load(System.String path); // 0x06000003
        protected System.Void .ctor(); // 0x06000004
    }

    // Token: 0x02000005 | TypeDefIndex: 21202
    public sealed class AssetLoaderResources : Creobit.Localization.AssetLoader
    {
        Type#45723 _prefixPath; // 0x04000006
        public virtual Type#156 Load(System.String path); // 0x06000005
        public System.Void .ctor(); // 0x06000006
    }

    // Token: 0x02000006 | TypeDefIndex: 21203
    public interface ILocalizationData
    {
        Type#12514 Languages { get; } // 0x17000001
        Type#12514 get_Languages(); // 0x06000007
        System.String GetString(System.String key, System.String language); // 0x06000008
        System.Void InitLanguage(System.String language); // 0x06000009
        System.Void InitLanguageAsync(System.Action onLoaded); // 0x0600000A
    }

    // Token: 0x02000007 | TypeDefIndex: 21204
    public interface ILocalizationSystem
    {
        Type#12514 SupportedLanguages { get; } // 0x17000002
        System.String DefaultLanguage { get; set; } // 0x17000003
        System.String CurrentLanguage { get; set; } // 0x17000004
        event System.EventHandler LocalizationUpdated; // 0x14000001
        System.Void add_LocalizationUpdated(System.EventHandler value); // 0x0600000B
        System.Void remove_LocalizationUpdated(System.EventHandler value); // 0x0600000C
        Type#12514 get_SupportedLanguages(); // 0x0600000D
        System.String get_DefaultLanguage(); // 0x0600000E
        System.Void set_DefaultLanguage(System.String value); // 0x0600000F
        System.String get_CurrentLanguage(); // 0x06000010
        System.Void set_CurrentLanguage(System.String value); // 0x06000011
        System.String GetString(System.String key, Type#28971 ignoreSubstitutionsLocalization, Type#26702 substitutions); // 0x06000012
    }

    // Token: 0x02000008 | TypeDefIndex: 21205
    public class LanguagesKeyValue
    {
        Type#45723 _id; // 0x04000007
        Type#18328 _values; // 0x04000008
        System.String Id { get; } // 0x17000005
        Type#12514 Values { get; } // 0x17000006
        public System.String get_Id(); // 0x06000013
        public Type#12514 get_Values(); // 0x06000014
        public System.Void .ctor(System.String id, Type#12514 values); // 0x06000015
        public System.String GetValue(System.Int32 index); // 0x06000016
        public System.Void RemoveAt(System.Int32 index); // 0x06000017
    }

    // Token: 0x02000009 | TypeDefIndex: 21207
    public class LocalizationData : Creobit.Localization.ILocalizationData
    {
        Type#45744 PATH_LANGUAGES_JSON; // 0x04000009
        Type#45739 LocalesPath; // 0x0400000A
        Type#26711 _languages; // 0x0400000B
        Type#45723 _currentLanguage; // 0x0400000C
        Type#8492 _data; // 0x0400000D
        Type#12514 Languages { get; } // 0x17000007
        public virtual Type#12514 get_Languages(); // 0x06000018
        public System.Void .ctor(); // 0x06000019
        public System.Void .ctor(System.String language); // 0x0600001A
        public virtual System.Void InitLanguageAsync(System.Action onLoaded); // 0x0600001B
        public virtual System.Void InitLanguage(System.String language); // 0x0600001C
        public virtual System.String GetString(System.String key, System.String language); // 0x0600001D
        private static System.Void .cctor(); // 0x0600001E

        // Token: 0x0200000A | TypeDefIndex: 21206
        private sealed class <>c__DisplayClass9_0
        {
            Type#39455 <>4__this; // 0x0400000E
            Type#27436 onLoaded; // 0x0400000F
            public System.Void .ctor(); // 0x0600001F
            internal System.Void <InitLanguageAsync>g__OnAssetLoaded|0(UnityEngine.TextAsset asset); // 0x06000020
        }
    }

    // Token: 0x0200000B | TypeDefIndex: 21209
    public sealed class LocalizationSystem : Creobit.Localization.ILocalizationSystem
    {
        Type#32680 LocalizationUpdated; // 0x04000010
        Type#36266 _localizationData; // 0x04000011
        Type#45723 _defaultLanguage; // 0x04000012
        Type#45723 _currentLanguage; // 0x04000013
        Type#12514 SupportedLanguages { get; } // 0x17000008
        System.String DefaultLanguage { get; set; } // 0x17000009
        System.String CurrentLanguage { get; set; } // 0x1700000A
        event System.EventHandler LocalizationUpdated; // 0x14000002
        public virtual System.Void add_LocalizationUpdated(System.EventHandler value); // 0x06000021
        public virtual System.Void remove_LocalizationUpdated(System.EventHandler value); // 0x06000022
        public virtual Type#12514 get_SupportedLanguages(); // 0x06000023
        public virtual System.String get_DefaultLanguage(); // 0x06000024
        public virtual System.Void set_DefaultLanguage(System.String value); // 0x06000025
        public virtual System.String get_CurrentLanguage(); // 0x06000026
        public virtual System.Void set_CurrentLanguage(System.String value); // 0x06000027
        public System.Void .ctor(Creobit.Localization.ILocalizationData localizationData, System.String defaultLanguage); // 0x06000028
        public virtual System.String GetString(System.String key, Type#28971 ignoreSubstitutionsLocalization, Type#26702 substitutions); // 0x06000029
        private System.String FindString(System.String key); // 0x0600002A

        // Token: 0x0200000C | TypeDefIndex: 21208
        private sealed class <>c
        {
            Type#54699 <>9; // 0x04000014
            Type#32683 <>9__14_0; // 0x04000015
            private static System.Void .cctor(); // 0x0600002B
            public System.Void .ctor(); // 0x0600002C
            internal System.Void <.ctor>b__14_0(System.Object <p0>, System.EventArgs <p1>); // 0x0600002D
        }
    }

    // Token: 0x0200000D | TypeDefIndex: 21210
    public abstract class Localizer : UnityEngine.MonoBehaviour
    {
        Type#36269 LocalizationSystem; // 0x04000016
        Type#45723 _key; // 0x04000017
        Type#26703 _substitutions; // 0x04000018
        Type#28949 _ignoreSubstitutionsLocalization; // 0x04000019
        System.String Key { get; set; } // 0x1700000B
        public System.String get_Key(); // 0x0600002E
        public System.Void set_Key(System.String value); // 0x0600002F
        private System.Void Start(); // 0x06000030
        private System.Void OnEnable(); // 0x06000031
        private System.Void OnDestroy(); // 0x06000032
        protected abstract System.Void UpdateValue(System.String value); // 0x06000033
        private System.Void OnLocalizationUpdated(System.Object sender, System.EventArgs eventArgs); // 0x06000034
        protected System.Void .ctor(); // 0x06000035
    }

    // Token: 0x0200000E | TypeDefIndex: 21211
    public sealed class LocalizerAudioSource : Creobit.Localization.Localizer
    {
        Type#28304 _audioSource; // 0x0400001A
        Type#28077 _assetsLoader; // 0x0400001B
        private System.Void Awake(); // 0x06000036
        private System.Void Reset(); // 0x06000037
        protected virtual System.Void UpdateValue(System.String value); // 0x06000038
        public System.Void .ctor(); // 0x06000039
    }

    // Token: 0x0200000F | TypeDefIndex: 21212
    public sealed class LocalizerImage : Creobit.Localization.Localizer
    {
        Type#37626 _image; // 0x0400001C
        Type#28077 _assetsLoader; // 0x0400001D
        private System.Void Awake(); // 0x0600003A
        private System.Void Reset(); // 0x0600003B
        protected virtual System.Void UpdateValue(System.String value); // 0x0600003C
        public System.Void .ctor(); // 0x0600003D
    }

    // Token: 0x02000010 | TypeDefIndex: 21213
    public sealed class LocalizerText : Creobit.Localization.Localizer
    {
        Type#46461 _text; // 0x0400001E
        Type#28949 _isUpperCase; // 0x0400001F
        private System.Void Awake(); // 0x0600003E
        private System.Void Reset(); // 0x0600003F
        protected virtual System.Void UpdateValue(System.String value); // 0x06000040
        public System.Void .ctor(); // 0x06000041
    }

    // Token: 0x02000011 | TypeDefIndex: 21214
    public sealed class LocalizerTextMeshPro : Creobit.Localization.Localizer
    {
        Type#46588 _text; // 0x04000020
        private System.Void Awake(); // 0x06000042
        protected virtual System.Void UpdateValue(System.String value); // 0x06000043
        public System.Void .ctor(); // 0x06000044
    }

    // Token: 0x02000012 | TypeDefIndex: 21215
    public sealed class LocalizerTextMeshProUGUI : Creobit.Localization.Localizer
    {
        Type#46590 _text; // 0x04000021
        private System.Void Awake(); // 0x06000045
        private System.Void Reset(); // 0x06000046
        protected virtual System.Void UpdateValue(System.String value); // 0x06000047
        public System.Void .ctor(); // 0x06000048
    }

    // Token: 0x02000013 | TypeDefIndex: 21216
    public class TurkishProcessor
    {
        public System.String ProcessString(System.String incomingText); // 0x06000049
        public System.Void .ctor(); // 0x0600004A
    }

}