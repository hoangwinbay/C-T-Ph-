// Assembly: Assembly-CSharp.dll

// Token: 0x02000001 | TypeDefIndex: 0
internal class <Module>
{
}

// Token: 0x02000002 | TypeDefIndex: 1
internal sealed class <>f__AnonymousType0`2
{
    Type#1876 <Label>i__Field; // 0x04000001
    Type#4087 <Attr>i__Field; // 0x04000002
    Type#1875 Label { get; } // 0x17000001
    Type#4086 Attr { get; } // 0x17000002
    public Type#1875 get_Label(); // 0x06000001
    public Type#4086 get_Attr(); // 0x06000002
    public System.Void .ctor(Type#1875 Label, Type#4086 Attr); // 0x06000003
    public virtual System.Boolean Equals(System.Object value); // 0x06000004
    public virtual System.Int32 GetHashCode(); // 0x06000005
    public virtual System.String ToString(); // 0x06000006
}

// Token: 0x02000003 | TypeDefIndex: 2
public class ConsoleRescaler : UnityEngine.MonoBehaviour
{
    private System.Void Awake(); // 0x06000007
    public System.Void .ctor(); // 0x06000008
}

// Token: 0x02000004 | TypeDefIndex: 3
public static class AvatarSourceCreator
{
    public static BusinessTour.INativeAvatarSource Create(BusinessTour.IContext context, BusinessTour.IGameService gameService); // 0x06000009
}

// Token: 0x02000005 | TypeDefIndex: 4
public class DisplayBuilding2DAnimationEvents : UnityEngine.MonoBehaviour
{
    Type#27433 Assembled; // 0x04000003
    Type#27433 Disassembled; // 0x04000004
    event System.Action Assembled; // 0x14000001
    event System.Action Disassembled; // 0x14000002
    public System.Void add_Assembled(System.Action value); // 0x0600000A
    public System.Void remove_Assembled(System.Action value); // 0x0600000B
    public System.Void add_Disassembled(System.Action value); // 0x0600000C
    public System.Void remove_Disassembled(System.Action value); // 0x0600000D
    private System.Void OnAssembled(); // 0x0600000E
    private System.Void OnDisassembled(); // 0x0600000F
    public System.Void .ctor(); // 0x06000010
}

// Token: 0x02000006 | TypeDefIndex: 5
public static class ByteArrayExtensions
{
    public static Type#25965 NoEndNullsByteArray(Type#25965 byteArray); // 0x06000011
}

// Token: 0x02000007 | TypeDefIndex: 6
public interface ISerializedSkinItemDefinition
{
    System.String ItemId { get; } // 0x17000003
    System.String ItemNumber { get; } // 0x17000004
    System.String get_ItemId(); // 0x06000012
    System.String get_ItemNumber(); // 0x06000013
}

// Token: 0x02000008 | TypeDefIndex: 8
public class UIWindowRandomTravelEscapeView : BusinessTour.UIWindowCommonView
{
    Type#45744 LOCALIZATION_KEY_ACCEPT; // 0x04000005
    Type#45744 LOCALIZATION_KEY_PAY; // 0x04000006
    Type#46461 _header; // 0x04000007
    Type#29177 _payButton; // 0x04000008
    Type#29177 _acceptTravelButton; // 0x04000009
    Type#46461 _payButtonText; // 0x0400000A
    Type#46461 _acceptTravelButtonText; // 0x0400000B
    private System.Void InitRxLocale(UnityEngine.UI.Text text, BusinessTour.LocaleKey key, Type#26517 args); // 0x06000014
    public virtual System.Void BindInteractiveUIElements(Type#16579 binder, Type#38122 id); // 0x06000015
    public System.Void InitTextRxLocales(BusinessTour.LocaleKey headerkey, System.UInt32 jailbreakPrice); // 0x06000016
    public System.Void EnablePayButton(System.Boolean isEnabled); // 0x06000017
    public System.Void .ctor(); // 0x06000018

    // Token: 0x02000009 | TypeDefIndex: 7
    private sealed class <>c__DisplayClass7_0
    {
        Type#46463 text; // 0x0400000C
        public System.Void .ctor(); // 0x06000019
        internal System.Void <InitRxLocale>b__0(System.String value); // 0x0600001A
    }
}

// Token: 0x0200000A | TypeDefIndex: 16
public class JSONObject : System.Collections.IEnumerable
{
    Type#38124 MAX_DEPTH; // 0x0400000D
    Type#45744 INFINITY; // 0x0400000E
    Type#45744 NEGINFINITY; // 0x0400000F
    Type#45744 NaN; // 0x04000010
    Type#26017 WHITESPACE; // 0x04000011
    Type#54384 type; // 0x04000012
    Type#18020 list; // 0x04000013
    Type#18331 keys; // 0x04000014
    Type#45727 str; // 0x04000015
    Type#44809 n; // 0x04000016
    Type#28953 useInt; // 0x04000017
    Type#38143 i; // 0x04000018
    Type#28953 b; // 0x04000019
    Type#44822 maxFrameTime; // 0x0400001A
    Type#45580 printWatch; // 0x0400001B
    System.Boolean isContainer { get; } // 0x17000005
    System.Int32 Count { get; } // 0x17000006
    System.Single f { get; } // 0x17000007
    JSONObject nullJO { get; } // 0x17000008
    JSONObject obj { get; } // 0x17000009
    JSONObject arr { get; } // 0x1700000A
    System.Boolean IsNumber { get; } // 0x1700000B
    System.Boolean IsNull { get; } // 0x1700000C
    System.Boolean IsString { get; } // 0x1700000D
    System.Boolean IsBool { get; } // 0x1700000E
    System.Boolean IsArray { get; } // 0x1700000F
    System.Boolean IsObject { get; } // 0x17000010
    JSONObject Item { get; set; } // 0x17000011
    JSONObject Item { get; set; } // 0x17000012
    public System.Boolean get_isContainer(); // 0x0600001B
    public System.Int32 get_Count(); // 0x0600001C
    public System.Single get_f(); // 0x0600001D
    public static JSONObject get_nullJO(); // 0x0600001E
    public static JSONObject get_obj(); // 0x0600001F
    public static JSONObject get_arr(); // 0x06000020
    public System.Void .ctor(Type t); // 0x06000021
    public System.Void .ctor(System.Boolean b); // 0x06000022
    public System.Void .ctor(System.Single f); // 0x06000023
    public System.Void .ctor(System.Int32 i); // 0x06000024
    public System.Void .ctor(System.Int64 l); // 0x06000025
    public System.Void .ctor(Type#8491 dic); // 0x06000026
    public System.Void .ctor(Type#8441 dic); // 0x06000027
    public System.Void .ctor(AddJSONContents content); // 0x06000028
    public System.Void .ctor(Type#26414 objs); // 0x06000029
    public static JSONObject StringObject(System.String val); // 0x0600002A
    public System.Void Absorb(JSONObject obj); // 0x0600002B
    public static JSONObject Create(); // 0x0600002C
    public static JSONObject Create(Type t); // 0x0600002D
    public static JSONObject Create(System.Boolean val); // 0x0600002E
    public static JSONObject Create(System.Single val); // 0x0600002F
    public static JSONObject Create(System.Int32 val); // 0x06000030
    public static JSONObject Create(System.Int64 val); // 0x06000031
    public static JSONObject CreateStringObject(System.String val); // 0x06000032
    public static JSONObject CreateBakedObject(System.String val); // 0x06000033
    public static JSONObject Create(System.String val, Type#38122 maxDepth, Type#28971 storeExcessLevels, Type#28971 strict); // 0x06000034
    public static JSONObject Create(AddJSONContents content); // 0x06000035
    public static JSONObject Create(Type#8491 dic); // 0x06000036
    public System.Void .ctor(); // 0x06000037
    public System.Void .ctor(System.String str, Type#38122 maxDepth, Type#28971 storeExcessLevels, Type#28971 strict); // 0x06000038
    private System.Void Parse(System.String str, Type#38122 maxDepth, Type#28971 storeExcessLevels, Type#28971 strict); // 0x06000039
    public System.Boolean get_IsNumber(); // 0x0600003A
    public System.Boolean get_IsNull(); // 0x0600003B
    public System.Boolean get_IsString(); // 0x0600003C
    public System.Boolean get_IsBool(); // 0x0600003D
    public System.Boolean get_IsArray(); // 0x0600003E
    public System.Boolean get_IsObject(); // 0x0600003F
    public System.Void Add(System.Boolean val); // 0x06000040
    public System.Void Add(System.Single val); // 0x06000041
    public System.Void Add(System.Int32 val); // 0x06000042
    public System.Void Add(System.String str); // 0x06000043
    public System.Void Add(AddJSONContents content); // 0x06000044
    public System.Void Add(JSONObject obj); // 0x06000045
    public System.Void AddField(System.String name, System.Boolean val); // 0x06000046
    public System.Void AddField(System.String name, System.Single val); // 0x06000047
    public System.Void AddField(System.String name, System.Int32 val); // 0x06000048
    public System.Void AddField(System.String name, System.Int64 val); // 0x06000049
    public System.Void AddField(System.String name, AddJSONContents content); // 0x0600004A
    public System.Void AddField(System.String name, System.String val); // 0x0600004B
    public System.Void AddField(System.String name, JSONObject obj); // 0x0600004C
    public System.Void SetField(System.String name, System.String val); // 0x0600004D
    public System.Void SetField(System.String name, System.Boolean val); // 0x0600004E
    public System.Void SetField(System.String name, System.Single val); // 0x0600004F
    public System.Void SetField(System.String name, System.Int32 val); // 0x06000050
    public System.Void SetField(System.String name, JSONObject obj); // 0x06000051
    public System.Void RemoveField(System.String name); // 0x06000052
    public System.Boolean GetField(Type#24474 field, System.String name, System.Boolean fallback); // 0x06000053
    public System.Boolean GetField(Type#24473 field, System.String name, Type#54381 fail); // 0x06000054
    public System.Boolean GetField(Type#24835 field, System.String name, System.Single fallback); // 0x06000055
    public System.Boolean GetField(Type#24834 field, System.String name, Type#54381 fail); // 0x06000056
    public System.Boolean GetField(Type#24658 field, System.String name, System.Int32 fallback); // 0x06000057
    public System.Boolean GetField(Type#24656 field, System.String name, Type#54381 fail); // 0x06000058
    public System.Boolean GetField(Type#24661 field, System.String name, System.Int64 fallback); // 0x06000059
    public System.Boolean GetField(Type#24921 field, System.String name, System.UInt64 fallback); // 0x0600005A
    public System.Boolean GetField(Type#24659 field, System.String name, Type#54381 fail); // 0x0600005B
    public System.Boolean GetField(Type#24920 field, System.String name, Type#54381 fail); // 0x0600005C
    public System.Boolean GetField(Type#24919 field, System.String name, System.UInt32 fallback); // 0x0600005D
    public System.Boolean GetField(Type#24918 field, System.String name, Type#54381 fail); // 0x0600005E
    public System.Boolean GetField(Type#24856 field, System.String name, System.String fallback); // 0x0600005F
    public System.Boolean GetField(Type#24854 field, System.String name, Type#54381 fail); // 0x06000060
    public System.Void GetField(System.String name, GetFieldResponse response, Type#54381 fail); // 0x06000061
    public JSONObject GetField(System.String name); // 0x06000062
    public System.Boolean HasFields(Type#26702 names); // 0x06000063
    public System.Boolean HasField(System.String name); // 0x06000064
    public System.Void Clear(); // 0x06000065
    public JSONObject Copy(); // 0x06000066
    public System.Void Merge(JSONObject obj); // 0x06000067
    private static System.Void MergeRecur(JSONObject left, JSONObject right); // 0x06000068
    public System.Void Bake(); // 0x06000069
    public System.Collections.IEnumerable BakeAsync(); // 0x0600006A
    public System.String Print(Type#28971 pretty); // 0x0600006B
    public Type#12514 PrintAsync(Type#28971 pretty); // 0x0600006C
    private System.Collections.IEnumerable StringifyAsync(System.Int32 depth, System.Text.StringBuilder builder, Type#28971 pretty); // 0x0600006D
    private System.Void Stringify(System.Int32 depth, System.Text.StringBuilder builder, Type#28971 pretty); // 0x0600006E
    public static UnityEngine.WWWForm op_Implicit(JSONObject obj); // 0x0600006F
    public JSONObject get_Item(System.Int32 index); // 0x06000070
    public System.Void set_Item(System.Int32 index, JSONObject value); // 0x06000071
    public JSONObject get_Item(System.String index); // 0x06000072
    public System.Void set_Item(System.String index, JSONObject value); // 0x06000073
    public virtual System.String ToString(); // 0x06000074
    public System.String ToString(System.Boolean pretty); // 0x06000075
    public Type#8491 ToDictionary(); // 0x06000076
    public static System.Boolean op_Implicit(JSONObject o); // 0x06000077
    private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000078
    public JSONObjectEnumer GetEnumerator(); // 0x06000079
    private static System.Void .cctor(); // 0x0600007A

    // Token: 0x0200000B | TypeDefIndex: 9
    public enum Type
    {
        Type#38121 value__; // 0x0400001C
        Type#54385 NULL; // 0x0400001D
        Type#54385 STRING; // 0x0400001E
        Type#54385 NUMBER; // 0x0400001F
        Type#54385 OBJECT; // 0x04000020
        Type#54385 ARRAY; // 0x04000021
        Type#54385 BOOL; // 0x04000022
        Type#54385 BAKED; // 0x04000023
    }

    // Token: 0x0200000C | TypeDefIndex: 10
    public sealed class AddJSONContents : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x0600007B
        public virtual System.Void Invoke(JSONObject self); // 0x0600007C
        public virtual System.IAsyncResult BeginInvoke(JSONObject self, System.AsyncCallback callback, System.Object object); // 0x0600007D
        public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x0600007E
    }

    // Token: 0x0200000D | TypeDefIndex: 11
    public sealed class FieldNotFound : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x0600007F
        public virtual System.Void Invoke(System.String name); // 0x06000080
        public virtual System.IAsyncResult BeginInvoke(System.String name, System.AsyncCallback callback, System.Object object); // 0x06000081
        public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000082
    }

    // Token: 0x0200000E | TypeDefIndex: 12
    public sealed class GetFieldResponse : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000083
        public virtual System.Void Invoke(JSONObject obj); // 0x06000084
        public virtual System.IAsyncResult BeginInvoke(JSONObject obj, System.AsyncCallback callback, System.Object object); // 0x06000085
        public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000086
    }

    // Token: 0x0200000F | TypeDefIndex: 13
    private sealed class <BakeAsync>d__108 : Type#12489, System.Collections.IEnumerable, Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000024
        Type#41085 <>2__current; // 0x04000025
        Type#38101 <>l__initialThreadId; // 0x04000026
        Type#38487 <>4__this; // 0x04000027
        Type#12868 <>7__wrap1; // 0x04000028
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000013
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000014
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000087
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000088
        private virtual System.Boolean MoveNext(); // 0x06000089
        private System.Void <>m__Finally1(); // 0x0600008A
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600008B
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600008C
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600008D
        private virtual Type#12861 System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator(); // 0x0600008E
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x0600008F
    }

    // Token: 0x02000010 | TypeDefIndex: 14
    private sealed class <PrintAsync>d__110 : Type#12514, System.Collections.IEnumerable, Type#12867, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000029
        Type#45723 <>2__current; // 0x0400002A
        Type#38101 <>l__initialThreadId; // 0x0400002B
        Type#38487 <>4__this; // 0x0400002C
        Type#28949 pretty; // 0x0400002D
        Type#28953 <>3__pretty; // 0x0400002E
        Type#45751 <builder>5__2; // 0x0400002F
        Type#35725 <>7__wrap2; // 0x04000030
        System.String System.Collections.Generic.IEnumerator<System.String>.Current { get; } // 0x17000015
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000016
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000090
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000091
        private virtual System.Boolean MoveNext(); // 0x06000092
        private System.Void <>m__Finally1(); // 0x06000093
        private virtual System.String System.Collections.Generic.IEnumerator<System.String>.get_Current(); // 0x06000094
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000095
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000096
        private virtual Type#12867 System.Collections.Generic.IEnumerable<System.String>.GetEnumerator(); // 0x06000097
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000098
    }

    // Token: 0x02000011 | TypeDefIndex: 15
    private sealed class <StringifyAsync>d__113 : Type#12489, System.Collections.IEnumerable, Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000031
        Type#41085 <>2__current; // 0x04000032
        Type#38101 <>l__initialThreadId; // 0x04000033
        Type#38101 depth; // 0x04000034
        Type#38105 <>3__depth; // 0x04000035
        Type#38487 <>4__this; // 0x04000036
        Type#45751 builder; // 0x04000037
        Type#45754 <>3__builder; // 0x04000038
        Type#28949 pretty; // 0x04000039
        Type#28953 <>3__pretty; // 0x0400003A
        Type#38101 <i>5__2; // 0x0400003B
        Type#35725 <>7__wrap2; // 0x0400003C
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000017
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000018
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000099
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600009A
        private virtual System.Boolean MoveNext(); // 0x0600009B
        private System.Void <>m__Finally1(); // 0x0600009C
        private System.Void <>m__Finally2(); // 0x0600009D
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600009E
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600009F
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060000A0
        private virtual Type#12861 System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator(); // 0x060000A1
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060000A2
    }
}

// Token: 0x02000012 | TypeDefIndex: 17
public class JSONObjectEnumer : System.Collections.IEnumerator
{
    Type#38487 _jobj; // 0x0400003D
    Type#38101 position; // 0x0400003E
    System.Object System.Collections.IEnumerator.Current { get; } // 0x17000019
    JSONObject Current { get; } // 0x1700001A
    public System.Void .ctor(JSONObject jsonObject); // 0x060000A3
    public virtual System.Boolean MoveNext(); // 0x060000A4
    public virtual System.Void Reset(); // 0x060000A5
    private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060000A6
    public JSONObject get_Current(); // 0x060000A7
}

// Token: 0x02000013 | TypeDefIndex: 18
public static class JSONTemplates
{
    Type#11082 touched; // 0x0400003F
    public static JSONObject TOJSON(System.Object obj); // 0x060000A8
    public static UnityEngine.Vector2 ToVector2(JSONObject obj); // 0x060000A9
    public static JSONObject FromVector2(UnityEngine.Vector2 v); // 0x060000AA
    public static JSONObject FromVector3(UnityEngine.Vector3 v); // 0x060000AB
    public static UnityEngine.Vector3 ToVector3(JSONObject obj); // 0x060000AC
    public static JSONObject FromVector4(UnityEngine.Vector4 v); // 0x060000AD
    public static UnityEngine.Vector4 ToVector4(JSONObject obj); // 0x060000AE
    public static JSONObject FromMatrix4x4(UnityEngine.Matrix4x4 m); // 0x060000AF
    public static UnityEngine.Matrix4x4 ToMatrix4x4(JSONObject obj); // 0x060000B0
    public static JSONObject FromQuaternion(UnityEngine.Quaternion q); // 0x060000B1
    public static UnityEngine.Quaternion ToQuaternion(JSONObject obj); // 0x060000B2
    public static JSONObject FromColor(UnityEngine.Color c); // 0x060000B3
    public static UnityEngine.Color ToColor(JSONObject obj); // 0x060000B4
    public static JSONObject FromLayerMask(UnityEngine.LayerMask l); // 0x060000B5
    public static UnityEngine.LayerMask ToLayerMask(JSONObject obj); // 0x060000B6
    public static JSONObject FromRect(UnityEngine.Rect r); // 0x060000B7
    public static UnityEngine.Rect ToRect(JSONObject obj); // 0x060000B8
    public static JSONObject FromRectOffset(UnityEngine.RectOffset r); // 0x060000B9
    public static UnityEngine.RectOffset ToRectOffset(JSONObject obj); // 0x060000BA
    public static UnityEngine.AnimationCurve ToAnimationCurve(JSONObject obj); // 0x060000BB
    public static JSONObject FromAnimationCurve(UnityEngine.AnimationCurve a); // 0x060000BC
    public static UnityEngine.Keyframe ToKeyframe(JSONObject obj); // 0x060000BD
    public static JSONObject FromKeyframe(UnityEngine.Keyframe k); // 0x060000BE
    private static System.Void .cctor(); // 0x060000BF
}

// Token: 0x02000014 | TypeDefIndex: 19
public class AchievementNull : IAchievement
{
    System.String SteamName { get; } // 0x1700001B
    UnityEngine.Sprite Icon { get; } // 0x1700001C
    Type#8491 GetCloudPresentation { get; } // 0x1700001D
    System.Boolean IsUnlocked { get; } // 0x1700001E
    System.String AchievementName { get; } // 0x1700001F
    System.String AchievementProgressName { get; } // 0x17000020
    BusinessTour.AchievementGroup eGroup { get; } // 0x17000021
    System.Boolean IsProgresseable { get; } // 0x17000022
    System.Int32 MaxProgress { get; } // 0x17000023
    System.Int32 CurrentProgress { get; set; } // 0x17000024
    public System.String get_SteamName(); // 0x060000C0
    public virtual UnityEngine.Sprite get_Icon(); // 0x060000C1
    public virtual Type#8491 get_GetCloudPresentation(); // 0x060000C2
    public virtual System.Boolean get_IsUnlocked(); // 0x060000C3
    public virtual System.String get_AchievementName(); // 0x060000C4
    public virtual System.String get_AchievementProgressName(); // 0x060000C5
    public virtual BusinessTour.AchievementGroup get_eGroup(); // 0x060000C6
    public virtual System.Boolean get_IsProgresseable(); // 0x060000C7
    public virtual System.Int32 get_MaxProgress(); // 0x060000C8
    public virtual System.Int32 get_CurrentProgress(); // 0x060000C9
    public virtual System.Void set_CurrentProgress(System.Int32 value); // 0x060000CA
    public virtual BusinessTour.IRxLocale GetNameRxLocale(); // 0x060000CB
    public virtual BusinessTour.IRxLocale GetDescriptionRxLocale(); // 0x060000CC
    public System.Void .ctor(); // 0x060000CD
}

// Token: 0x02000015 | TypeDefIndex: 20
public interface IAchievement
{
    System.String AchievementName { get; } // 0x17000025
    System.String AchievementProgressName { get; } // 0x17000026
    Type#8491 GetCloudPresentation { get; } // 0x17000027
    System.Boolean IsUnlocked { get; } // 0x17000028
    System.Boolean IsProgresseable { get; } // 0x17000029
    System.Int32 MaxProgress { get; } // 0x1700002A
    System.Int32 CurrentProgress { get; set; } // 0x1700002B
    UnityEngine.Sprite Icon { get; } // 0x1700002C
    BusinessTour.AchievementGroup eGroup { get; } // 0x1700002D
    System.String get_AchievementName(); // 0x060000CE
    System.String get_AchievementProgressName(); // 0x060000CF
    Type#8491 get_GetCloudPresentation(); // 0x060000D0
    System.Boolean get_IsUnlocked(); // 0x060000D1
    System.Boolean get_IsProgresseable(); // 0x060000D2
    System.Int32 get_MaxProgress(); // 0x060000D3
    System.Int32 get_CurrentProgress(); // 0x060000D4
    System.Void set_CurrentProgress(System.Int32 value); // 0x060000D5
    UnityEngine.Sprite get_Icon(); // 0x060000D6
    BusinessTour.AchievementGroup get_eGroup(); // 0x060000D7
    BusinessTour.IRxLocale GetNameRxLocale(); // 0x060000D8
    BusinessTour.IRxLocale GetDescriptionRxLocale(); // 0x060000D9
}

// Token: 0x02000016 | TypeDefIndex: 21
public interface ISubscriptionAnalyticsModule
{
    System.Void OnSubscriptionPurchased(); // 0x060000DA
}

// Token: 0x02000017 | TypeDefIndex: 22
public class AppQuitWrapper
{
    public static System.Void Quit(); // 0x060000DB
    public System.Void .ctor(); // 0x060000DC
}

// Token: 0x02000018 | TypeDefIndex: 23
public interface IBlockPlayersService
{
    System.Boolean HasBlockedPlayers { get; } // 0x1700002E
    Type#26702 BlockedPlayers { get; } // 0x1700002F
    Type#16394 MutedPlayers { get; } // 0x17000030
    event Type#9189 PlayersProfilesReceived; // 0x14000003
    System.Void add_PlayersProfilesReceived(Type#9189 value); // 0x060000DD
    System.Void remove_PlayersProfilesReceived(Type#9189 value); // 0x060000DE
    System.Boolean get_HasBlockedPlayers(); // 0x060000DF
    Type#26702 get_BlockedPlayers(); // 0x060000E0
    Type#16394 get_MutedPlayers(); // 0x060000E1
    System.String GetSqlCommandValue(); // 0x060000E2
    System.Void BlockPlayer(System.String playerId); // 0x060000E3
    System.Void UnblockPlayer(System.String playerId); // 0x060000E4
    System.Void SaveMutedPlayers(Type#12514 playerIds); // 0x060000E5
    System.Void RequestPlayersProfiles(); // 0x060000E6
    System.Void Initialize(Type#27446 onSuccess); // 0x060000E7
}

// Token: 0x02000019 | TypeDefIndex: 25
public class BoardCellsSeeker : IBoardCellsSeeker
{
    Type#36273 _locationManager; // 0x04000040
    public System.Void .ctor(BusinessTour.ILocationManager locationManager); // 0x060000E8
    public virtual BusinessTour.ICell GetCell(Type#10468 condition); // 0x060000E9
    public virtual BusinessTour.ICell GetCell(BusinessTour.CellType cellType); // 0x060000EA
    public virtual BusinessTour.ICell GetCell(System.Int32 cellId); // 0x060000EB

    // Token: 0x0200001A | TypeDefIndex: 24
    private sealed class <>c__DisplayClass3_0
    {
        Type#29634 cellType; // 0x04000041
        public System.Void .ctor(); // 0x060000EC
        internal System.Boolean <GetCell>b__0(BusinessTour.ICell cell); // 0x060000ED
    }
}

// Token: 0x0200001B | TypeDefIndex: 26
public class BoardCommandsManager : IBoardCommandsFacade, ICellCommandsExecutor
{
    Type#35407 _commandsQueue; // 0x04000042
    Type#35283 _cellCommandsExecutor; // 0x04000043
    Type#29579 _cellCommands; // 0x04000044
    Type#29577 _cellCommandFactory; // 0x04000045
    public System.Void .ctor(BusinessTour.IContext context, BusinessTour.CellCommandFactory cellCommandsFactory); // 0x060000EE
    public virtual System.Void InitializeCellCommands(Type#26239 cells, BusinessTour.IPricesConfig pricesConfig, BusinessTour.IPlayerMover playerMover); // 0x060000EF
    public virtual System.Void ExecuteOnNextTick(BusinessTour.ICommand command); // 0x060000F0
    public virtual System.Void ExecuteAfterTurn(System.Int32 cellID, BusinessTour.IPlayer player); // 0x060000F1
    public virtual System.Void ExecuteBeforeTurn(System.Int32 cellID, BusinessTour.IPlayer player); // 0x060000F2
    public virtual System.Void ExecutePassCell(System.Int32 cellID, BusinessTour.IPlayer player); // 0x060000F3
    public virtual System.Void ReinitializeCurrentCommand(Type#12423 players); // 0x060000F4
    public virtual System.Void EnqueueCommandDecorator(Type#23617 key, Type#10477 decoratorCreator); // 0x060000F5
    public virtual System.Void Release(); // 0x060000F6
}

// Token: 0x0200001C | TypeDefIndex: 27
public class BoardTurnCounter
{
    Type#48194 _currentTurn; // 0x04000046
    System.UInt32 CurrentTurn { get; } // 0x17000031
    public System.UInt32 get_CurrentTurn(); // 0x060000F7
    public System.Void .ctor(); // 0x060000F8
    public System.Void IncreaseTurnNumber(); // 0x060000F9
}

// Token: 0x0200001D | TypeDefIndex: 29
public class CellCommandsContainer`1
{
    Type#17501 _beforeTurn; // 0x04000047
    Type#17501 _afterTurn; // 0x04000048
    Type#17501 _passCell; // 0x04000049
    Type#11967 BeforeTurn { get; } // 0x17000032
    Type#11967 AfterTurn { get; } // 0x17000033
    Type#11967 PassCell { get; } // 0x17000034
    public Type#11967 get_BeforeTurn(); // 0x060000FA
    public Type#11967 get_AfterTurn(); // 0x060000FB
    public Type#11967 get_PassCell(); // 0x060000FC
    public System.Void AddBeforeTurn(Type#1979 command); // 0x060000FD
    public System.Void RemoveBeforeTurn(System.String key); // 0x060000FE
    public System.Void RemoveBeforeTurn(Type#1979 command); // 0x060000FF
    public System.Void AddAfterTurn(Type#1979 command); // 0x06000100
    public System.Void RemoveAfterTurn(System.String key); // 0x06000101
    public System.Void RemoveAfterTurn(Type#1979 command); // 0x06000102
    public System.Void AddPassCell(Type#1979 command); // 0x06000103
    public System.Void RemovePassCell(System.String key); // 0x06000104
    public System.Void RemovePassCell(Type#1979 command); // 0x06000105
    private System.Void Remove(System.String key, Type#17500 collection); // 0x06000106
    private System.Void Remove(Type#1979 command, Type#17500 collection); // 0x06000107
    public System.Void .ctor(); // 0x06000108

    // Token: 0x0200001E | TypeDefIndex: 28
    private sealed class <>c__DisplayClass18_0
    {
        Type#45727 key; // 0x0400004A
        public System.Void .ctor(); // 0x06000109
        internal System.Boolean <Remove>b__0(Type#2926 command); // 0x0600010A
    }
}

// Token: 0x0200001F | TypeDefIndex: 30
public class CellCommandsExecutor : ICellCommandsExecutor
{
    Type#35281 CellCommands; // 0x0400004B
    Type#35407 CommandsQueue; // 0x0400004C
    Type#8063 CommandDecorators; // 0x0400004D
    public System.Void .ctor(BusinessTour.ICellCommands cellCommands, ICommandsQueue commandsQueue); // 0x0600010B
    public virtual System.Void ExecuteBeforeTurn(System.Int32 cellID, BusinessTour.IPlayer player); // 0x0600010C
    public virtual System.Void ExecuteAfterTurn(System.Int32 cellID, BusinessTour.IPlayer player); // 0x0600010D
    public virtual System.Void ExecutePassCell(System.Int32 cellID, BusinessTour.IPlayer player); // 0x0600010E
    private Type#12392 ProcessDecorators(System.String playerId, Type#12392 commands); // 0x0600010F
    public virtual System.Void EnqueueCommandDecorator(Type#23617 key, Type#10477 decoratorCreator); // 0x06000110
    private Type#7581 GetCellCommandsContainer(System.Int32 cellId); // 0x06000111
    private System.Void Execute(Type#12392 commands); // 0x06000112
}

// Token: 0x02000020 | TypeDefIndex: 31
public interface IBoardCellsSeeker
{
    BusinessTour.ICell GetCell(Type#10468 condotion); // 0x06000113
    BusinessTour.ICell GetCell(BusinessTour.CellType cellType); // 0x06000114
    BusinessTour.ICell GetCell(System.Int32 cellId); // 0x06000115
}

// Token: 0x02000021 | TypeDefIndex: 32
public interface IBoardCommandsFacade : ICellCommandsExecutor
{
    System.Void InitializeCellCommands(Type#26239 cells, BusinessTour.IPricesConfig pricesConfig, BusinessTour.IPlayerMover playerMover); // 0x06000116
    System.Void ExecuteOnNextTick(BusinessTour.ICommand command); // 0x06000117
    System.Void ReinitializeCurrentCommand(Type#12423 players); // 0x06000118
    System.Void Release(); // 0x06000119
}

// Token: 0x02000022 | TypeDefIndex: 33
public interface ICellCommandsExecutor
{
    System.Void ExecuteAfterTurn(System.Int32 cellID, BusinessTour.IPlayer player); // 0x0600011A
    System.Void ExecuteBeforeTurn(System.Int32 cellID, BusinessTour.IPlayer player); // 0x0600011B
    System.Void ExecutePassCell(System.Int32 cellID, BusinessTour.IPlayer player); // 0x0600011C
    System.Void EnqueueCommandDecorator(Type#23617 key, Type#10477 decoratorCreator); // 0x0600011D
}

// Token: 0x02000023 | TypeDefIndex: 34
public interface ICommandsQueue
{
    BusinessTour.ICommand CurrentActive { get; } // 0x17000035
    BusinessTour.ICommand get_CurrentActive(); // 0x0600011E
    System.Void AddCommand(BusinessTour.ICommand command); // 0x0600011F
    System.Void Release(); // 0x06000120
}

// Token: 0x02000024 | TypeDefIndex: 35
public interface IWinCondition
{
}

// Token: 0x02000025 | TypeDefIndex: 36
public class BTKidsSwitcher : UnityEngine.MonoBehaviour
{
    Type#28949 _isActive; // 0x0400004E
    private System.Void Awake(); // 0x06000121
    public System.Void .ctor(); // 0x06000122
}

// Token: 0x02000026 | TypeDefIndex: 37
public class DummyPermissionChecker : BusinessTour.Permissions.IPermissionsChecker
{
    Type#16297 _permissionStatus; // 0x0400004F
    Type#16296 PermissionStatus { get; } // 0x17000036
    public virtual Type#16296 get_PermissionStatus(); // 0x06000123
    public virtual System.Boolean CheckPermission(BusinessTour.Permissions.UserPermissions permission, Type#28971 nativeOnly); // 0x06000124
    public virtual System.Void CheckPermissionAsync(BusinessTour.Permissions.UserPermissions permission, Type#6222 onSuccess, System.Action onFailed); // 0x06000125
    public System.Void .ctor(); // 0x06000126
}

// Token: 0x02000027 | TypeDefIndex: 39
public class WaitCommand : BusinessTour.Command
{
    Type#35728 Instruction; // 0x04000050
    Type#50411 YieldInstruction; // 0x04000051
    public System.Void .ctor(BusinessTour.IContext context, UnityEngine.YieldInstruction yieldInstruction); // 0x06000127
    public System.Void .ctor(BusinessTour.IContext context, System.Collections.IEnumerator instruction); // 0x06000128
    protected virtual System.Void OnExecute(Type#26530 args); // 0x06000129
    private System.Collections.IEnumerator Wait(); // 0x0600012A

    // Token: 0x02000028 | TypeDefIndex: 38
    private sealed class <Wait>d__5 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000052
        Type#41085 <>2__current; // 0x04000053
        Type#49404 <>4__this; // 0x04000054
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000037
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000038
        public System.Void .ctor(System.Int32 <>1__state); // 0x0600012B
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600012C
        private virtual System.Boolean MoveNext(); // 0x0600012D
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600012E
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600012F
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000130
    }
}

// Token: 0x02000029 | TypeDefIndex: 40
public class BuildingsSkinsSerializedDefinition : UnityEngine.MonoBehaviour
{
    public System.Void .ctor(); // 0x06000131
}

// Token: 0x0200002A | TypeDefIndex: 42
public class FontsFixerText : UnityEngine.MonoBehaviour
{
    Type#46461 _text; // 0x04000055
    Type#53181 _fornts; // 0x04000056
    private System.Void Start(); // 0x06000132
    public System.Void .ctor(); // 0x06000133

    // Token: 0x0200002B | TypeDefIndex: 41
    public class FontsDictionary : Type#21996
    {
        public System.Void .ctor(); // 0x06000134
    }
}

// Token: 0x0200002C | TypeDefIndex: 44
public class FontsFixerTMPro : UnityEngine.MonoBehaviour
{
    Type#46188 _text; // 0x04000057
    Type#53179 _fornts; // 0x04000058
    private System.Void Awake(); // 0x06000135
    public System.Void .ctor(); // 0x06000136

    // Token: 0x0200002D | TypeDefIndex: 43
    public class FontsDictionary : Type#21997
    {
        public System.Void .ctor(); // 0x06000137
    }
}

// Token: 0x0200002E | TypeDefIndex: 46
public abstract class BaseFPSCounter : UnityEngine.MonoBehaviour
{
    Type#44822 TimeInterval; // 0x04000059
    Type#49412 WaitPeriod; // 0x0400005A
    Type#9455 FPSChanged; // 0x0400005B
    Type#32682 CoroutineRestartNeeded; // 0x0400005C
    Type#28954 _isCoroutineActive; // 0x0400005D
    Type#30757 _activeCoroutine; // 0x0400005E
    Type#44806 _timePassed; // 0x0400005F
    Type#38101 _framesCounted; // 0x04000060
    protected abstract System.Void OnFPSChanged(System.Object sender, System.Int32 fps); // 0x06000138
    private System.Void Awake(); // 0x06000139
    private System.Void OnDestroy(); // 0x0600013A
    private System.Void OnCoroutineRestartNeeded(System.Object sender, System.EventArgs e); // 0x0600013B
    private System.Collections.IEnumerator CountCoroutine(); // 0x0600013C
    private System.Void TimeIntervalReached(); // 0x0600013D
    protected System.Void .ctor(); // 0x0600013E

    // Token: 0x0200002F | TypeDefIndex: 45
    private sealed class <CountCoroutine>d__12 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000061
        Type#41085 <>2__current; // 0x04000062
        Type#28524 <>4__this; // 0x04000063
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000039
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700003A
        public System.Void .ctor(System.Int32 <>1__state); // 0x0600013F
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000140
        private virtual System.Boolean MoveNext(); // 0x06000141
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000142
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000143
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000144
    }
}

// Token: 0x02000030 | TypeDefIndex: 47
public class FPSLogger : BaseFPSCounter
{
    Type#38101 _minimalFpsForWriting; // 0x04000064
    protected virtual System.Void OnFPSChanged(System.Object sender, System.Int32 fps); // 0x06000145
    public System.Void .ctor(); // 0x06000146
}

// Token: 0x02000031 | TypeDefIndex: 48
public class FPSVisualizer : BaseFPSCounter
{
    Type#46188 _fps; // 0x04000065
    protected virtual System.Void OnFPSChanged(System.Object sender, System.Int32 fps); // 0x06000147
    public System.Void .ctor(); // 0x06000148
}

// Token: 0x02000032 | TypeDefIndex: 49
public class ISharedUsageEventHolder : UnityEngine.MonoBehaviour
{
    private System.Void Start(); // 0x06000149
    private System.Void Update(); // 0x0600014A
    public System.Void .ctor(); // 0x0600014B
}

// Token: 0x02000033 | TypeDefIndex: 51
public class StackableGameobjects
{
    Type#49107 _originOffset; // 0x04000066
    Type#49107 _objectsDistances; // 0x04000067
    Type#28949 _setRenderingOrder; // 0x04000068
    Type#38101 _renderingOrderStart; // 0x04000069
    Type#38101 _renderingOrderStep; // 0x0400006A
    Type#26190 _objects; // 0x0400006B
    Type#26681 _objectsRenderers; // 0x0400006C
    public System.Void Init(Type#26189 stackable); // 0x0600014C
    private System.Void SortObjectsByHierarchy(); // 0x0600014D
    public System.Void Refresh(); // 0x0600014E
    public System.Void .ctor(); // 0x0600014F

    // Token: 0x02000034 | TypeDefIndex: 50
    private sealed class <>c
    {
        Type#57231 <>9; // 0x0400006D
        Type#10435 <>9__7_0; // 0x0400006E
        private static System.Void .cctor(); // 0x06000150
        public System.Void .ctor(); // 0x06000151
        internal UnityEngine.SpriteRenderer <Init>b__7_0(UnityEngine.GameObject x); // 0x06000152
    }
}

// Token: 0x02000035 | TypeDefIndex: 52
public class PlayersColorsConfig : UnityEngine.ScriptableObject
{
    public System.Void .ctor(); // 0x06000153
}

// Token: 0x02000036 | TypeDefIndex: 53
public class StartCellEffectDict : Type#21952
{
    public System.Void .ctor(); // 0x06000154
}

// Token: 0x02000037 | TypeDefIndex: 54
public class StartCellEffectsConfig : UnityEngine.ScriptableObject
{
    Type#29620 DefaultSkin; // 0x0400006F
    Type#45467 _effectUpgradeRandomCityConfig; // 0x04000070
    Type#45467 _effectUpgradeChosenCityConfig; // 0x04000071
    Type#45467 _effectThrowDiceExtraConfig; // 0x04000072
    public StartCellEffectViewConfig GetViewConfig(BusinessTour.StartCellEffectType effectType, BusinessTour.CellSkin skin); // 0x06000155
    public System.Void .ctor(); // 0x06000156
}

// Token: 0x02000038 | TypeDefIndex: 55
public class StartCellEffectViewConfig : UnityEngine.ScriptableObject
{
    Type#45723 _effectIcon; // 0x04000073
    Type#45723 _effectTitle; // 0x04000074
    Type#45723 _effectDescription; // 0x04000075
    System.String Icon { get; } // 0x1700003B
    BusinessTour.LocaleKey TitleLocaleKey { get; } // 0x1700003C
    BusinessTour.LocaleKey DescriptionLocaleKey { get; } // 0x1700003D
    public System.String get_Icon(); // 0x06000157
    public BusinessTour.LocaleKey get_TitleLocaleKey(); // 0x06000158
    public BusinessTour.LocaleKey get_DescriptionLocaleKey(); // 0x06000159
    public System.Void .ctor(); // 0x0600015A
}

// Token: 0x02000039 | TypeDefIndex: 56
public sealed class NullAchievementManager : BusinessTour.IAchievementManager
{
    Type#9375 AchievementsObtained; // 0x04000076
    Type#9467 InitializeResult; // 0x04000077
    event Type#9374 AchievementsObtained; // 0x14000004
    event Type#9466 InitializeResult; // 0x14000005
    public virtual System.Void add_AchievementsObtained(Type#9374 value); // 0x0600015B
    public virtual System.Void remove_AchievementsObtained(Type#9374 value); // 0x0600015C
    public virtual System.Void add_InitializeResult(Type#9466 value); // 0x0600015D
    public virtual System.Void remove_InitializeResult(Type#9466 value); // 0x0600015E
    public virtual IAchievement GetAchievementByID(System.String id); // 0x0600015F
    public virtual System.Void Load(); // 0x06000160
    public virtual System.Void SetAchievementGroupProgress(BusinessTour.AchievementGroup achievementGroup, Type#38122 deltaProgress); // 0x06000161
    public System.Void .ctor(); // 0x06000162
}

// Token: 0x0200003A | TypeDefIndex: 57
public interface ISkinItemCustomData
{
    System.String Rarity { get; } // 0x1700003E
    System.String ItemType { get; } // 0x1700003F
    System.String get_Rarity(); // 0x06000163
    System.String get_ItemType(); // 0x06000164
}

// Token: 0x0200003B | TypeDefIndex: 58
public interface IPlayerDataReader
{
    event System.EventHandler PlayerDataReceived; // 0x14000006
    System.Void add_PlayerDataReceived(System.EventHandler value); // 0x06000165
    System.Void remove_PlayerDataReceived(System.EventHandler value); // 0x06000166
    Type#18327 GetData(); // 0x06000167
    System.Void RequestData(); // 0x06000168
}

// Token: 0x0200003C | TypeDefIndex: 59
public interface ITrialPremiumProvider
{
    System.Boolean CanUsePlayfabTrial { get; } // 0x17000040
    System.Boolean get_CanUsePlayfabTrial(); // 0x06000169
    System.Void TryUseTrialPremium(Type#6230 callback); // 0x0600016A
    System.Void MarkTrialAsUsed(Type#6222 callback); // 0x0600016B
    System.Void RequestTrialStateFromServer(System.Action callback); // 0x0600016C
}

// Token: 0x0200003D | TypeDefIndex: 62
public static class PremiumInfoProviderCreator
{
    Type#45744 PLATFORM_KEY; // 0x04000078
    Type#41164 _isOpenedPremiumEnabled; // 0x04000079
    public static System.Void RequestOpenedPremiumStatus(BusinessTour.IGameService gameService); // 0x0600016D
    public static BusinessTour.IPremiumInfoProvider Create(BusinessTour.IContext context, BusinessTour.IItemsDataProviderExpiringOverTime itemProvider); // 0x0600016E
    private static System.Void .cctor(); // 0x0600016F
    internal static System.Void <RequestOpenedPremiumStatus>g__OnSuccess|2_2(System.String response); // 0x06000170

    // Token: 0x0200003E | TypeDefIndex: 60
    private sealed class <>c
    {
        Type#56027 <>9; // 0x0400007A
        Type#6803 <>9__2_3; // 0x0400007B
        private static System.Void .cctor(); // 0x06000171
        public System.Void .ctor(); // 0x06000172
        internal System.Void <RequestOpenedPremiumStatus>b__2_3(System.String e); // 0x06000173
    }

    // Token: 0x0200003F | TypeDefIndex: 61
    private sealed class <>c__DisplayClass2_0
    {
        Type#35905 gameService; // 0x0400007C
        public System.Void .ctor(); // 0x06000174
        internal System.Void <RequestOpenedPremiumStatus>g__OnLoginDone|0(System.Object sender, BusinessTour.Reason reason); // 0x06000175
        internal System.Void <RequestOpenedPremiumStatus>g__RequestPremiumType|1(); // 0x06000176
    }
}

// Token: 0x02000040 | TypeDefIndex: 65
internal class Crypto
{
    Type#29257 SHIFT; // 0x0400007D
    Type#29257 COUNT_BIT; // 0x0400007E
    Type#38127 SPLIT_COUNT; // 0x0400007F
    public static System.String Encrypt(System.String str); // 0x06000177
    public static System.String Decrypt(System.String str); // 0x06000178
    private static System.Byte Shr(System.Byte a, System.Byte s); // 0x06000179
    private static System.Byte Shl(System.Byte a, System.Byte s); // 0x0600017A
    private static Type#26702 Split(System.String str, System.Int32 chunkSize); // 0x0600017B
    public System.Void .ctor(); // 0x0600017C

    // Token: 0x02000041 | TypeDefIndex: 63
    private sealed class <>c
    {
        Type#52244 <>9; // 0x04000080
        Type#10685 <>9__4_0; // 0x04000081
        private static System.Void .cctor(); // 0x0600017D
        public System.Void .ctor(); // 0x0600017E
        internal System.Byte <Decrypt>b__4_0(System.String t); // 0x0600017F
    }

    // Token: 0x02000042 | TypeDefIndex: 64
    private sealed class <>c__DisplayClass7_0
    {
        Type#45727 str; // 0x04000082
        Type#38105 chunkSize; // 0x04000083
        public System.Void .ctor(); // 0x06000180
        internal System.String <Split>b__0(System.Int32 i); // 0x06000181
    }
}

// Token: 0x02000043 | TypeDefIndex: 66
public static class HelperUtils
{
    internal static BusinessTour.PlayerColor GetColor(BusinessTour.PlayerColor playerColor); // 0x06000182
}

// Token: 0x02000044 | TypeDefIndex: 67
public interface IFastReconnector
{
    System.Boolean Reconnecting { get; } // 0x17000041
    event System.Action FastReconnectFailed; // 0x14000007
    System.Void add_FastReconnectFailed(System.Action value); // 0x06000183
    System.Void remove_FastReconnectFailed(System.Action value); // 0x06000184
    System.Boolean get_Reconnecting(); // 0x06000185
    System.Void TryFastReconnect(System.Action success, System.Action fail); // 0x06000186
    System.Void TryFastReconnect(System.Action onFailure); // 0x06000187
}

// Token: 0x02000045 | TypeDefIndex: 68
public interface IMultiplayerPermissionsValidator
{
    System.Void Validate(System.Action onSuccess, System.Action onFailure); // 0x06000188
}

// Token: 0x02000046 | TypeDefIndex: 69
public interface IInvitesConditionsChecker
{
    System.Void CheckCanAcceptInvite(System.Action onSuccess, System.Action onFail); // 0x06000189
}

// Token: 0x02000047 | TypeDefIndex: 70
public interface IInvitesHandler
{
    IInvitesListener InvitesListener { get; } // 0x17000042
    System.String LastInviteRoomId { get; } // 0x17000043
    IInvitesListener get_InvitesListener(); // 0x0600018A
    System.String get_LastInviteRoomId(); // 0x0600018B
    System.Void JoinRoomById(System.String id); // 0x0600018C
    System.String ParseInviteKeyToRoomId(System.String key); // 0x0600018D
    System.Void StartListenToInvites(); // 0x0600018E
    System.Void InvokeInviteTrigger(System.String roomKey); // 0x0600018F
    System.Void CheckCanAcceptInvite(System.Action onSuccess, System.Action onFailure); // 0x06000190
    System.Void ResetLastInviteRoomId(); // 0x06000191
    System.Void RequestPlayfabInvites(Type#6175 onSuccess, Type#6799 onFailure); // 0x06000192
    System.Void RejectPlayfabInvite(BusinessTour.PlayfabInviteData inviteData); // 0x06000193
}

// Token: 0x02000048 | TypeDefIndex: 71
public interface IInvitesListener
{
    event Type#6799 InviteTriggered; // 0x14000008
    System.Void StartListen(); // 0x06000194
    System.Void add_InviteTriggered(Type#6799 value); // 0x06000195
    System.Void remove_InviteTriggered(Type#6799 value); // 0x06000196
}

// Token: 0x02000049 | TypeDefIndex: 72
public interface IObjectPools
{
    Type#617 GetObject(System.String path); // 0x06000197
    System.Void ReleaseObject(Type#618 obj, System.String path); // 0x06000198
}

// Token: 0x0200004A | TypeDefIndex: 73
public class NotMirroredView : BusinessTour.ElementView
{
    Type#33905 _notMirroredElement; // 0x04000084
    public virtual System.Void Scale(UnityEngine.Vector3 scale); // 0x06000199
    public System.Void .ctor(); // 0x0600019A
}

// Token: 0x0200004B | TypeDefIndex: 74
public class SortingOrderComponent : UnityEngine.MonoBehaviour
{
    Type#45723 _layerName; // 0x04000085
    Type#38101 _order; // 0x04000086
    private System.Void Awake(); // 0x0600019B
    public System.Void .ctor(); // 0x0600019C
}

// Token: 0x0200004C | TypeDefIndex: 75
public class DynamicNavigationGroup : NavigationGroup
{
    public virtual System.Boolean SwitchToGroup(); // 0x0600019D
    public System.Void .ctor(); // 0x0600019E
}

// Token: 0x0200004D | TypeDefIndex: 77
public class ElementsDeactivationTrackingNavigationMap : Navigation.NavigationMap
{
    Type#28949 _enabled; // 0x04000087
    private System.Void Update(); // 0x0600019F
    private System.Void TurnOn(); // 0x060001A0
    private System.Void TurnOff(); // 0x060001A1
    protected virtual System.Void Initialize(); // 0x060001A2
    private System.Void OnElementEnabledChanged(Navigation.NavigationElement element); // 0x060001A3
    private System.Void HandleElementsGameObjectsDeactivation(); // 0x060001A4
    public virtual System.Boolean IsValid(); // 0x060001A5
    public System.Void .ctor(); // 0x060001A6
    private System.Void <TurnOn>b__2_1(Navigation.NavigationElement x); // 0x060001A7
    private System.Void <TurnOff>b__3_1(Navigation.NavigationElement x); // 0x060001A8

    // Token: 0x0200004E | TypeDefIndex: 76
    private sealed class <>c
    {
        Type#52807 <>9; // 0x04000088
        Type#10611 <>9__2_0; // 0x04000089
        Type#10611 <>9__3_0; // 0x0400008A
        Type#10611 <>9__6_0; // 0x0400008B
        private static System.Void .cctor(); // 0x060001A9
        public System.Void .ctor(); // 0x060001AA
        internal System.Boolean <TurnOn>b__2_0(Navigation.NavigationElement x); // 0x060001AB
        internal System.Boolean <TurnOff>b__3_0(Navigation.NavigationElement x); // 0x060001AC
        internal System.Boolean <HandleElementsGameObjectsDeactivation>b__6_0(Navigation.NavigationElement x); // 0x060001AD
    }
}

// Token: 0x0200004F | TypeDefIndex: 78
public interface IUILayersNavigationController
{
    event Type#6501 MapActivated; // 0x14000009
    System.Void add_MapActivated(Type#6501 value); // 0x060001AE
    System.Void remove_MapActivated(Type#6501 value); // 0x060001AF
    System.Void AddMap(Navigation.NavigationMap map); // 0x060001B0
    System.Void RemoveMap(Navigation.NavigationMap map); // 0x060001B1
    System.Void ResetMapSavedData(Navigation.NavigationMap map); // 0x060001B2
    System.Void StartToTrackAvaliableNavigationMaps(); // 0x060001B3
    System.Boolean MoveToOtherNavMap(Navigation.IActivatableNavigation from, Navigation.Direction direction, Type#28971 activateClosest); // 0x060001B4
    System.Boolean SwitchNavigationMap(System.String mapName, Type#24739 map); // 0x060001B5
    System.Boolean SwitchNavigationMap(Navigation.IActivatableSortingNavigation map); // 0x060001B6
    System.Void RemoveNavigationMap(Navigation.IActivatableSortingNavigation map); // 0x060001B7
    System.Void SetCanBackHomeState(System.Boolean state); // 0x060001B8
    System.Boolean RefreshMapsSelection(); // 0x060001B9
    System.Void NavigateHome(); // 0x060001BA
    System.Void NavigatePlayerProfile(); // 0x060001BB
}

// Token: 0x02000050 | TypeDefIndex: 80
public class ButtonClickFirstActiveAction : Navigation.NavigationAction
{
    Type#25960 _buttons; // 0x0400008C
    public virtual System.Void Do(); // 0x060001BC
    public System.Void .ctor(); // 0x060001BD

    // Token: 0x02000051 | TypeDefIndex: 79
    private sealed class <>c
    {
        Type#51825 <>9; // 0x0400008D
        Type#10361 <>9__1_0; // 0x0400008E
        private static System.Void .cctor(); // 0x060001BE
        public System.Void .ctor(); // 0x060001BF
        internal System.Boolean <Do>b__1_0(UnityEngine.UI.Button x); // 0x060001C0
    }
}

// Token: 0x02000052 | TypeDefIndex: 81
public class FindByHierarchyIndices : Navigation.NavigationAction
{
    Type#45723 _mapName; // 0x0400008F
    Type#26379 _hierarchyIndices; // 0x04000090
    Type#28949 _forbidSwitchNonInteractable; // 0x04000091
    public System.Void .ctor(System.String mapName, Type#26378 hierarchyIndices, System.Boolean forbidSwitchNonInteractable); // 0x060001C1
    public virtual System.Void Do(); // 0x060001C2
}

// Token: 0x02000053 | TypeDefIndex: 82
public class GetHomeAction : Navigation.NavigationAction
{
    Type#40722 _currentMap; // 0x04000092
    public virtual System.Void Do(); // 0x060001C3
    public System.Void .ctor(); // 0x060001C4
}

// Token: 0x02000054 | TypeDefIndex: 83
public class GetPlayerProfileWindowAction : Navigation.NavigationAction
{
    Type#40722 _currentMap; // 0x04000093
    public virtual System.Void Do(); // 0x060001C5
    public System.Void .ctor(); // 0x060001C6
}

// Token: 0x02000055 | TypeDefIndex: 85
public class NavigationGroup : UnityEngine.MonoBehaviour
{
    Type#18099 _groupElements; // 0x04000094
    public virtual System.Boolean SwitchToGroup(); // 0x060001C7
    public Navigation.NavigationElement GetValid(); // 0x060001C8
    public System.Void .ctor(); // 0x060001C9

    // Token: 0x02000056 | TypeDefIndex: 84
    private sealed class <>c
    {
        Type#55129 <>9; // 0x04000095
        Type#10611 <>9__2_0; // 0x04000096
        private static System.Void .cctor(); // 0x060001CA
        public System.Void .ctor(); // 0x060001CB
        internal System.Boolean <GetValid>b__2_0(Navigation.NavigationElement x); // 0x060001CC
    }
}

// Token: 0x02000057 | TypeDefIndex: 87
public class WindowBuyCityTutorialKostyl : UnityEngine.MonoBehaviour
{
    Type#26510 _buttons; // 0x04000097
    Type#40703 _buyButton; // 0x04000098
    Type#40703 _closeButton; // 0x04000099
    Type#37959 _inputProvider; // 0x0400009A
    Type#37926 _hintDisplayer; // 0x0400009B
    Type#40703 _active; // 0x0400009C
    public System.Void ActivateModeTutorialInit(); // 0x060001CD
    private System.Void OnInputModuleStateChangeEvent(Navigation.InputType obj); // 0x060001CE
    public System.Void ActivateModeTutorialStep1(); // 0x060001CF
    public System.Void ActivateModeTutorialStep2(); // 0x060001D0
    private System.Void SetElementsActivity(); // 0x060001D1
    private System.Void OnDestroy(); // 0x060001D2
    public System.Void .ctor(); // 0x060001D3

    // Token: 0x02000058 | TypeDefIndex: 86
    private sealed class <>c
    {
        Type#59063 <>9; // 0x0400009D
        Type#6665 <>9__10_0; // 0x0400009E
        private static System.Void .cctor(); // 0x060001D4
        public System.Void .ctor(); // 0x060001D5
        internal System.Void <SetElementsActivity>b__10_0(Navigation.NavigationElement x); // 0x060001D6
    }
}

// Token: 0x02000059 | TypeDefIndex: 88
public sealed class ElementSelectionEffectHook : UnityEngine.MonoBehaviour
{
    Type#40703 _element; // 0x0400009F
    Type#29157 _selectionEffect; // 0x040000A0
    Type#25957 _additionalSelectionEffects; // 0x040000A1
    private System.Void Start(); // 0x060001D7
    private System.Void OnElementActivityChanged(System.Boolean active); // 0x060001D8
    private System.Void SetEffectActive(UnityEngine.UI.BuisnessTourOutline effect, System.Boolean active); // 0x060001D9
    public System.Void TurnSelectionOff(); // 0x060001DA
    public System.Void .ctor(); // 0x060001DB
}

// Token: 0x0200005A | TypeDefIndex: 89
public class GlobalSelectionOutlineSettings : UnityEngine.ScriptableObject
{
    Type#30099 _outlineColor; // 0x040000A2
    Type#39869 _customOutlineMaterial; // 0x040000A3
    UnityEngine.Color OutlineColor { get; } // 0x17000044
    UnityEngine.Material CustomOutlineMaterial { get; } // 0x17000045
    public UnityEngine.Color get_OutlineColor(); // 0x060001DC
    public UnityEngine.Material get_CustomOutlineMaterial(); // 0x060001DD
    public System.Void .ctor(); // 0x060001DE
}

// Token: 0x0200005B | TypeDefIndex: 90
public static class UnityGridLayoutExtension
{
    public static System.Int32 GetColumnsCount(UnityEngine.UI.GridLayoutGroup grid); // 0x060001DF
    public static System.Int32 GetRowsCount(UnityEngine.UI.GridLayoutGroup grid); // 0x060001E0
}

// Token: 0x0200005C | TypeDefIndex: 91
public enum AssetBundlesTarget
{
    Type#38121 value__; // 0x040000A4
    Type#28070 NoTarget; // 0x040000A5
    Type#28070 iPhone; // 0x040000A6
    Type#28070 BB10; // 0x040000A7
    Type#28070 MetroPlayer; // 0x040000A8
    Type#28070 StandaloneOSX; // 0x040000A9
    Type#28070 StandaloneOSXUniversal; // 0x040000AA
    Type#28070 StandaloneOSXIntel; // 0x040000AB
    Type#28070 StandaloneWindows; // 0x040000AC
    Type#28070 WebPlayer; // 0x040000AD
    Type#28070 WebPlayerStreamed; // 0x040000AE
    Type#28070 iOS; // 0x040000AF
    Type#28070 PS3; // 0x040000B0
    Type#28070 XBOX360; // 0x040000B1
    Type#28070 Android; // 0x040000B2
    Type#28070 StandaloneLinux; // 0x040000B3
    Type#28070 StandaloneWindows64; // 0x040000B4
    Type#28070 WebGL; // 0x040000B5
    Type#28070 WSAPlayer; // 0x040000B6
    Type#28070 StandaloneLinux64; // 0x040000B7
    Type#28070 StandaloneLinuxUniversal; // 0x040000B8
    Type#28070 WP8Player; // 0x040000B9
    Type#28070 StandaloneOSXIntel64; // 0x040000BA
    Type#28070 BlackBerry; // 0x040000BB
    Type#28070 Tizen; // 0x040000BC
    Type#28070 PSP2; // 0x040000BD
    Type#28070 PS4; // 0x040000BE
    Type#28070 PSM; // 0x040000BF
    Type#28070 XboxOne; // 0x040000C0
    Type#28070 SamsungTV; // 0x040000C1
    Type#28070 N3DS; // 0x040000C2
    Type#28070 WiiU; // 0x040000C3
    Type#28070 tvOS; // 0x040000C4
    Type#28070 Switch; // 0x040000C5
    Type#28070 Lumin; // 0x040000C6
    Type#28070 Stadia; // 0x040000C7
    Type#28070 CloudRendering; // 0x040000C8
}

// Token: 0x0200005D | TypeDefIndex: 92
public class ControllerInfo : IControllerInfo
{
    Type#45731 <Name>k__BackingField; // 0x040000C9
    Type#28957 <IsValid>k__BackingField; // 0x040000CA
    Type#38110 <DeviceId>k__BackingField; // 0x040000CB
    System.String Name { get; } // 0x17000046
    System.Boolean IsValid { get; } // 0x17000047
    System.Int32 DeviceId { get; } // 0x17000048
    public virtual System.String get_Name(); // 0x060001E1
    public virtual System.Boolean get_IsValid(); // 0x060001E2
    public System.Int32 get_DeviceId(); // 0x060001E3
    public System.Void .ctor(System.String name, System.Boolean isValid); // 0x060001E4
    public System.Void .ctor(System.String name, System.Boolean isValid, System.Int32 deviceId); // 0x060001E5
}

// Token: 0x0200005E | TypeDefIndex: 93
public struct ControllerState
{
    Type#36086 InputScheme; // 0x040000CC
    Type#28960 IsActive; // 0x040000CD
    Type#28960 IsMain; // 0x040000CE
    public System.Void .ctor(Navigation.IInputScheme scheme, System.Boolean isActive, System.Boolean isMain); // 0x060001E6
}

// Token: 0x0200005F | TypeDefIndex: 94
public class GamepadSlot
{
    Type#28953 IsValid; // 0x040000CF
    Type#28953 IsActive; // 0x040000D0
    Type#38105 DeviceId; // 0x040000D1
    Type#45727 Name; // 0x040000D2
    Type#36085 InputScheme; // 0x040000D3
    public System.Void .ctor(); // 0x060001E7
}

// Token: 0x02000060 | TypeDefIndex: 98
public class GamepadInputSystem : INativeInput
{
    Type#7023 InputConnectionChanged; // 0x040000D4
    Type#17876 _slots; // 0x040000D5
    Type#38101 _mainGamepadIndex; // 0x040000D6
    System.Int32 ControllersCount { get; } // 0x17000049
    System.Int32 ValidControllersCount { get; } // 0x1700004A
    event Type#7022 InputConnectionChanged; // 0x1400000A
    public virtual System.Int32 get_ControllersCount(); // 0x060001E8
    public virtual System.Int32 get_ValidControllersCount(); // 0x060001E9
    public virtual System.Void add_InputConnectionChanged(Type#7022 value); // 0x060001EA
    public virtual System.Void remove_InputConnectionChanged(Type#7022 value); // 0x060001EB
    public System.Void .ctor(); // 0x060001EC
    public virtual System.Boolean ControllerIsValid(System.Int32 index); // 0x060001ED
    public virtual Type#26072 GetControllersInfo(); // 0x060001EE
    public virtual ControllerState GetControllerState(System.Int32 index); // 0x060001EF
    public virtual System.Int32 GetMainControllerIndex(); // 0x060001F0
    public virtual System.Void SetControllerActive(System.Int32 index); // 0x060001F1
    public virtual System.Void SetControllerAsMain(System.Int32 index); // 0x060001F2
    public virtual System.Boolean StandartSelectButtonPressed(); // 0x060001F3
    public virtual System.Boolean SecondaryGamepadStandartSelectButtonPressed(Type#24658 gamepadSlotId); // 0x060001F4
    public virtual System.Boolean WestButtonPressed(); // 0x060001F5
    public virtual System.Boolean RightStickButtonPressed(); // 0x060001F6
    public virtual System.Void SwitchToMainPlayer(); // 0x060001F7
    public virtual System.Void UpdateControllersStates(); // 0x060001F8

    // Token: 0x02000061 | TypeDefIndex: 95
    private sealed class <>c
    {
        Type#53414 <>9; // 0x040000D7
        Type#10436 <>9__3_0; // 0x040000D8
        Type#10436 <>9__16_0; // 0x040000D9
        Type#10436 <>9__17_0; // 0x040000DA
        Type#10436 <>9__18_0; // 0x040000DB
        Type#10436 <>9__19_0; // 0x040000DC
        Type#10436 <>9__21_2; // 0x040000DD
        private static System.Void .cctor(); // 0x060001F9
        public System.Void .ctor(); // 0x060001FA
        internal System.Boolean <get_ValidControllersCount>b__3_0(GamepadSlot s); // 0x060001FB
        internal System.Boolean <StandartSelectButtonPressed>b__16_0(GamepadSlot x); // 0x060001FC
        internal System.Boolean <SecondaryGamepadStandartSelectButtonPressed>b__17_0(GamepadSlot x); // 0x060001FD
        internal System.Boolean <WestButtonPressed>b__18_0(GamepadSlot x); // 0x060001FE
        internal System.Boolean <RightStickButtonPressed>b__19_0(GamepadSlot x); // 0x060001FF
        internal System.Boolean <UpdateControllersStates>b__21_2(GamepadSlot x); // 0x06000200
    }

    // Token: 0x02000062 | TypeDefIndex: 96
    private sealed class <>c__DisplayClass21_0
    {
        Type#33951 currentSlot; // 0x040000DE
        public System.Void .ctor(); // 0x06000201
        internal System.Boolean <UpdateControllersStates>b__0(UnityEngine.InputSystem.Gamepad x); // 0x06000202
    }

    // Token: 0x02000063 | TypeDefIndex: 97
    private sealed class <>c__DisplayClass21_1
    {
        Type#33943 currentGamepad; // 0x040000DF
        public System.Void .ctor(); // 0x06000203
        internal System.Boolean <UpdateControllersStates>b__1(GamepadSlot x); // 0x06000204
    }
}

// Token: 0x02000064 | TypeDefIndex: 101
public class GameplayEvents
{
    Type#6104 GameplayCreated; // 0x040000E0
    Type#27433 GameplayReleased; // 0x040000E1
    Type#6541 ActivePlayerChanged; // 0x040000E2
    Type#27433 NativeInputSettingsRequested; // 0x040000E3
    Type#6553 RoomWasBeenCreated; // 0x040000E4
    Type#35461 _context; // 0x040000E5
    Type#35486 _coroutineManager; // 0x040000E6
    Type#37153 _startupManager; // 0x040000E7
    Type#30757 _delaydGameplayCreatedEventInvoker; // 0x040000E8
    BusinessTour.IGameplayManager GameplayManager { get; } // 0x1700004B
    event Type#6103 GameplayCreated; // 0x1400000B
    event System.Action GameplayReleased; // 0x1400000C
    event Type#6540 ActivePlayerChanged; // 0x1400000D
    event System.Action NativeInputSettingsRequested; // 0x1400000E
    event Type#6552 RoomWasBeenCreated; // 0x1400000F
    public System.Void add_GameplayCreated(Type#6103 value); // 0x06000205
    public System.Void remove_GameplayCreated(Type#6103 value); // 0x06000206
    public System.Void add_GameplayReleased(System.Action value); // 0x06000207
    public System.Void remove_GameplayReleased(System.Action value); // 0x06000208
    public System.Void add_ActivePlayerChanged(Type#6540 value); // 0x06000209
    public System.Void remove_ActivePlayerChanged(Type#6540 value); // 0x0600020A
    public System.Void add_NativeInputSettingsRequested(System.Action value); // 0x0600020B
    public System.Void remove_NativeInputSettingsRequested(System.Action value); // 0x0600020C
    public System.Void add_RoomWasBeenCreated(Type#6552 value); // 0x0600020D
    public System.Void remove_RoomWasBeenCreated(Type#6552 value); // 0x0600020E
    private BusinessTour.IGameplayManager get_GameplayManager(); // 0x0600020F
    public System.Void .ctor(BusinessTour.IContext context); // 0x06000210
    public System.Void RequestNativeInputSettings(); // 0x06000211
    private System.Collections.IEnumerator LateInit(); // 0x06000212
    private System.Void OnRoomWasBeenCreated(System.Object sender, System.EventArgs e); // 0x06000213
    private System.Void OnGameplayCreated(System.Object sender, System.EventArgs e); // 0x06000214
    private System.Collections.IEnumerator DelayedGameplayCreated(); // 0x06000215
    private System.Void GameplayManager_Released(System.Object sender, System.EventArgs e); // 0x06000216
    private System.Void Unsubscribe(); // 0x06000217
    private System.Void OnBoardManagerCreated(System.Object sender, System.EventArgs e); // 0x06000218
    private System.Void BoardManagerEvents_ActivePlayerChanged(System.Object sender, Type#23659 e); // 0x06000219
    private System.Boolean <DelayedGameplayCreated>b__26_0(); // 0x0600021A

    // Token: 0x02000065 | TypeDefIndex: 99
    private sealed class <DelayedGameplayCreated>d__26 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x040000E9
        Type#41085 <>2__current; // 0x040000EA
        Type#33964 <>4__this; // 0x040000EB
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700004C
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700004D
        public System.Void .ctor(System.Int32 <>1__state); // 0x0600021B
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600021C
        private virtual System.Boolean MoveNext(); // 0x0600021D
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600021E
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600021F
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000220
    }

    // Token: 0x02000066 | TypeDefIndex: 100
    private sealed class <LateInit>d__23 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x040000EC
        Type#41085 <>2__current; // 0x040000ED
        Type#33964 <>4__this; // 0x040000EE
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700004E
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700004F
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000221
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000222
        private virtual System.Boolean MoveNext(); // 0x06000223
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000224
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000225
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000226
    }
}

// Token: 0x02000067 | TypeDefIndex: 102
public interface IControllerInfo
{
    System.String Name { get; } // 0x17000050
    System.Boolean IsValid { get; } // 0x17000051
    System.String get_Name(); // 0x06000227
    System.Boolean get_IsValid(); // 0x06000228
}

// Token: 0x02000068 | TypeDefIndex: 103
public interface IInputEventsInvoker
{
    System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputAvaliability); // 0x06000229
    System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputAvaliability); // 0x0600022A
    System.Void RaiseValidInputEvents(); // 0x0600022B
}

// Token: 0x02000069 | TypeDefIndex: 104
public interface IInputValidator
{
    event Type#7022 ControllerConnectionChanged; // 0x14000010
    System.Void add_ControllerConnectionChanged(Type#7022 value); // 0x0600022C
    System.Void remove_ControllerConnectionChanged(Type#7022 value); // 0x0600022D
    System.Boolean ControllerIsValid(System.Int32 controllerIndex); // 0x0600022E
}

// Token: 0x0200006A | TypeDefIndex: 105
public interface IInputVariant
{
    InputPlatform InputType { get; } // 0x17000052
    InputPlatform get_InputType(); // 0x0600022F
    System.Boolean StandartSelectButtonPressed(); // 0x06000230
    System.Boolean SouthButtonPressed(); // 0x06000231
    System.Boolean EastButtonPressed(); // 0x06000232
    System.Boolean WestButtonPressed(); // 0x06000233
    System.Boolean NorthButtonPressed(); // 0x06000234
    System.Boolean LeftBumperPressed(); // 0x06000235
    System.Boolean RightBumperPressed(); // 0x06000236
    System.Boolean StartButtonPressed(); // 0x06000237
    System.Boolean BackButtonPressed(); // 0x06000238
    System.Boolean LeftStickButtonPressed(); // 0x06000239
    System.Boolean RightStickButtonPressed(); // 0x0600023A
    System.Single LeftStickHorizontal(); // 0x0600023B
    System.Single LeftStickVertical(); // 0x0600023C
    System.Single RightStickHorizontal(); // 0x0600023D
    System.Single RightStickVertical(); // 0x0600023E
    System.Single DPadHorizontal(); // 0x0600023F
    System.Single DPadVertical(); // 0x06000240
    System.Single LeftTrigger(); // 0x06000241
    System.Single RightTrigger(); // 0x06000242
}

// Token: 0x0200006B | TypeDefIndex: 106
public enum InputPlatform
{
    Type#38121 value__; // 0x040000EF
    Type#37955 NintendoSwitch; // 0x040000F0
}

// Token: 0x0200006C | TypeDefIndex: 107
public interface INativeInput
{
    System.Int32 ControllersCount { get; } // 0x17000053
    System.Int32 ValidControllersCount { get; } // 0x17000054
    event Type#7022 InputConnectionChanged; // 0x14000011
    System.Void add_InputConnectionChanged(Type#7022 value); // 0x06000243
    System.Void remove_InputConnectionChanged(Type#7022 value); // 0x06000244
    System.Void UpdateControllersStates(); // 0x06000245
    System.Boolean ControllerIsValid(System.Int32 index); // 0x06000246
    System.Void SetControllerActive(System.Int32 index); // 0x06000247
    System.Void SetControllerAsMain(System.Int32 index); // 0x06000248
    System.Int32 GetMainControllerIndex(); // 0x06000249
    System.Void SwitchToMainPlayer(); // 0x0600024A
    System.Boolean StandartSelectButtonPressed(); // 0x0600024B
    System.Boolean WestButtonPressed(); // 0x0600024C
    System.Boolean RightStickButtonPressed(); // 0x0600024D
    System.Boolean SecondaryGamepadStandartSelectButtonPressed(Type#24658 gamepadSlotId); // 0x0600024E
    System.Int32 get_ControllersCount(); // 0x0600024F
    System.Int32 get_ValidControllersCount(); // 0x06000250
    ControllerState GetControllerState(System.Int32 index); // 0x06000251
    Type#26072 GetControllersInfo(); // 0x06000252
}

// Token: 0x0200006D | TypeDefIndex: 108
public interface INativeInputController
{
    event Type#6581 InputConnectionChanged; // 0x14000012
    System.Void add_InputConnectionChanged(Type#6581 value); // 0x06000253
    System.Void remove_InputConnectionChanged(Type#6581 value); // 0x06000254
    System.Void Update(); // 0x06000255
    System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x06000256
    System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x06000257
    System.Boolean ControllerIsValid(System.Int32 index); // 0x06000258
    System.Void SetControllerActive(System.Int32 index); // 0x06000259
    System.Void SetControllerAsMain(System.Int32 index); // 0x0600025A
    System.Void SwitchToMainPlayer(); // 0x0600025B
    System.Boolean StandartSelectButtonPressed(); // 0x0600025C
    Type#26072 GetControllersInfo(); // 0x0600025D
}

// Token: 0x0200006E | TypeDefIndex: 109
public class InputCheck
{
    Type#10487 _input; // 0x040000F1
    public System.Void .ctor(Type#10486 input); // 0x0600025E
    public virtual System.Boolean IsInput(Navigation.IInputScheme scheme); // 0x0600025F
}

// Token: 0x0200006F | TypeDefIndex: 110
public class InputCheckRestrictedByTime : InputCheck
{
    Type#44822 MinPeriod; // 0x040000F2
    Type#44806 _lastInvokation; // 0x040000F3
    public System.Void .ctor(Type#10486 input); // 0x06000260
    public virtual System.Boolean IsInput(Navigation.IInputScheme scheme); // 0x06000261
}

// Token: 0x02000070 | TypeDefIndex: 111
public struct InputConfig
{
    Type#44816 AxisBorder; // 0x040000F4
    public System.Void .ctor(System.Single axisBorder); // 0x06000262
}

// Token: 0x02000071 | TypeDefIndex: 112
public class InputEventsInvoker : IInputEventsInvoker
{
    Type#37945 _inputMap; // 0x040000F5
    Type#36447 _nativeInput; // 0x040000F6
    public System.Void .ctor(INativeInput nativeInputController, InputConfig config); // 0x06000263
    public virtual System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputAvaliability); // 0x06000264
    public virtual System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputAvaliability); // 0x06000265
    public virtual System.Void RaiseValidInputEvents(); // 0x06000266
    private System.Void IterateThroughAllControllers(Type#6257 onEachControllerAction); // 0x06000267
    private System.Void <RaiseValidInputEvents>b__5_0(ControllerState state); // 0x06000268
}

// Token: 0x02000072 | TypeDefIndex: 116
public class InputMap
{
    Type#8147 _inputCheckMap; // 0x040000F7
    Type#8145 _mainConrollerOnlyInputEvents; // 0x040000F8
    Type#8145 _commonInputEvents; // 0x040000F9
    Type#37844 _config; // 0x040000FA
    public System.Void .ctor(InputConfig config); // 0x06000269
    private System.Void CreateMaps(); // 0x0600026A
    public System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability avaliability); // 0x0600026B
    private System.Void AddEvent(Navigation.InputEventType type, System.Action action, Type#8144 events); // 0x0600026C
    public System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability hierarchy); // 0x0600026D
    private System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, Type#8144 events); // 0x0600026E
    private System.Void ApplyToEvents(Type#6074 action, InputAvaliability inputAvaliability); // 0x0600026F
    public System.Void CheckInputs(Navigation.IInputScheme scheme, System.Boolean isMainController, System.Boolean isActive); // 0x06000270
    private System.Void TryInvokeEvent(Navigation.InputEventType eventType, Type#8144 events); // 0x06000271
    private System.Boolean CheckAxisMin(System.Single axisValue); // 0x06000272
    private System.Boolean CheckAxisMax(System.Single axisValue); // 0x06000273
    private System.Boolean <CreateMaps>b__5_12(Navigation.IInputScheme scheme); // 0x06000274
    private System.Boolean <CreateMaps>b__5_13(Navigation.IInputScheme scheme); // 0x06000275
    private System.Boolean <CreateMaps>b__5_14(Navigation.IInputScheme scheme); // 0x06000276
    private System.Boolean <CreateMaps>b__5_15(Navigation.IInputScheme scheme); // 0x06000277
    private System.Boolean <CreateMaps>b__5_20(Navigation.IInputScheme scheme); // 0x06000278
    private System.Boolean <CreateMaps>b__5_21(Navigation.IInputScheme scheme); // 0x06000279
    private System.Boolean <CreateMaps>b__5_22(Navigation.IInputScheme scheme); // 0x0600027A
    private System.Boolean <CreateMaps>b__5_23(Navigation.IInputScheme scheme); // 0x0600027B
    private System.Boolean <CreateMaps>b__5_24(Navigation.IInputScheme scheme); // 0x0600027C
    private System.Boolean <CreateMaps>b__5_25(Navigation.IInputScheme scheme); // 0x0600027D
    private System.Boolean <CreateMaps>b__5_26(Navigation.IInputScheme scheme); // 0x0600027E
    private System.Boolean <CreateMaps>b__5_27(Navigation.IInputScheme scheme); // 0x0600027F
    private System.Boolean <CreateMaps>b__5_28(Navigation.IInputScheme scheme); // 0x06000280
    private System.Boolean <CreateMaps>b__5_29(Navigation.IInputScheme scheme); // 0x06000281
    private System.Boolean <CreateMaps>b__5_30(Navigation.IInputScheme scheme); // 0x06000282
    private System.Boolean <CreateMaps>b__5_31(Navigation.IInputScheme scheme); // 0x06000283
    private System.Boolean <CreateMaps>b__5_32(Navigation.IInputScheme scheme); // 0x06000284
    private System.Boolean <CreateMaps>b__5_33(Navigation.IInputScheme scheme); // 0x06000285
    private System.Boolean <CreateMaps>b__5_34(Navigation.IInputScheme scheme); // 0x06000286
    private System.Boolean <CreateMaps>b__5_35(Navigation.IInputScheme scheme); // 0x06000287

    // Token: 0x02000073 | TypeDefIndex: 113
    private sealed class <>c
    {
        Type#54197 <>9; // 0x040000FB
        Type#10488 <>9__5_0; // 0x040000FC
        Type#10488 <>9__5_1; // 0x040000FD
        Type#10488 <>9__5_2; // 0x040000FE
        Type#10488 <>9__5_3; // 0x040000FF
        Type#10488 <>9__5_4; // 0x04000100
        Type#10488 <>9__5_5; // 0x04000101
        Type#10488 <>9__5_6; // 0x04000102
        Type#10488 <>9__5_7; // 0x04000103
        Type#10488 <>9__5_8; // 0x04000104
        Type#10488 <>9__5_9; // 0x04000105
        Type#10488 <>9__5_10; // 0x04000106
        Type#10488 <>9__5_11; // 0x04000107
        Type#10488 <>9__5_16; // 0x04000108
        Type#10488 <>9__5_17; // 0x04000109
        Type#10488 <>9__5_18; // 0x0400010A
        Type#10488 <>9__5_19; // 0x0400010B
        Type#10488 <>9__5_36; // 0x0400010C
        Type#10488 <>9__5_37; // 0x0400010D
        Type#10488 <>9__5_38; // 0x0400010E
        Type#10488 <>9__5_39; // 0x0400010F
        Type#10488 <>9__5_40; // 0x04000110
        Type#10488 <>9__5_41; // 0x04000111
        Type#10488 <>9__5_42; // 0x04000112
        Type#10488 <>9__5_43; // 0x04000113
        private static System.Void .cctor(); // 0x06000288
        public System.Void .ctor(); // 0x06000289
        internal System.Boolean <CreateMaps>b__5_0(Navigation.IInputScheme scheme); // 0x0600028A
        internal System.Boolean <CreateMaps>b__5_1(Navigation.IInputScheme scheme); // 0x0600028B
        internal System.Boolean <CreateMaps>b__5_2(Navigation.IInputScheme scheme); // 0x0600028C
        internal System.Boolean <CreateMaps>b__5_3(Navigation.IInputScheme scheme); // 0x0600028D
        internal System.Boolean <CreateMaps>b__5_4(Navigation.IInputScheme scheme); // 0x0600028E
        internal System.Boolean <CreateMaps>b__5_5(Navigation.IInputScheme scheme); // 0x0600028F
        internal System.Boolean <CreateMaps>b__5_6(Navigation.IInputScheme scheme); // 0x06000290
        internal System.Boolean <CreateMaps>b__5_7(Navigation.IInputScheme scheme); // 0x06000291
        internal System.Boolean <CreateMaps>b__5_8(Navigation.IInputScheme scheme); // 0x06000292
        internal System.Boolean <CreateMaps>b__5_9(Navigation.IInputScheme scheme); // 0x06000293
        internal System.Boolean <CreateMaps>b__5_10(Navigation.IInputScheme scheme); // 0x06000294
        internal System.Boolean <CreateMaps>b__5_11(Navigation.IInputScheme scheme); // 0x06000295
        internal System.Boolean <CreateMaps>b__5_16(Navigation.IInputScheme scheme); // 0x06000296
        internal System.Boolean <CreateMaps>b__5_17(Navigation.IInputScheme scheme); // 0x06000297
        internal System.Boolean <CreateMaps>b__5_18(Navigation.IInputScheme scheme); // 0x06000298
        internal System.Boolean <CreateMaps>b__5_19(Navigation.IInputScheme scheme); // 0x06000299
        internal System.Boolean <CreateMaps>b__5_36(Navigation.IInputScheme scheme); // 0x0600029A
        internal System.Boolean <CreateMaps>b__5_37(Navigation.IInputScheme scheme); // 0x0600029B
        internal System.Boolean <CreateMaps>b__5_38(Navigation.IInputScheme scheme); // 0x0600029C
        internal System.Boolean <CreateMaps>b__5_39(Navigation.IInputScheme scheme); // 0x0600029D
        internal System.Boolean <CreateMaps>b__5_40(Navigation.IInputScheme scheme); // 0x0600029E
        internal System.Boolean <CreateMaps>b__5_41(Navigation.IInputScheme scheme); // 0x0600029F
        internal System.Boolean <CreateMaps>b__5_42(Navigation.IInputScheme scheme); // 0x060002A0
        internal System.Boolean <CreateMaps>b__5_43(Navigation.IInputScheme scheme); // 0x060002A1
    }

    // Token: 0x02000074 | TypeDefIndex: 114
    private sealed class <>c__DisplayClass6_0
    {
        Type#37946 <>4__this; // 0x04000114
        Type#37908 type; // 0x04000115
        Type#27436 action; // 0x04000116
        public System.Void .ctor(); // 0x060002A2
        internal System.Void <AddEvent>b__0(Type#8144 events); // 0x060002A3
    }

    // Token: 0x02000075 | TypeDefIndex: 115
    private sealed class <>c__DisplayClass8_0
    {
        Type#37946 <>4__this; // 0x04000117
        Type#37908 type; // 0x04000118
        Type#27436 action; // 0x04000119
        public System.Void .ctor(); // 0x060002A4
        internal System.Void <RemoveEvent>b__0(Type#8144 events); // 0x060002A5
    }
}

// Token: 0x02000076 | TypeDefIndex: 117
public enum InputAvaliability
{
    Type#38121 value__; // 0x0400011A
    Type#37831 All; // 0x0400011B
    Type#37831 MainContollerOnly; // 0x0400011C
}

// Token: 0x02000077 | TypeDefIndex: 118
public class InputScheme : Navigation.IInputScheme
{
    Type#33942 _gamepad; // 0x0400011D
    public System.Void .ctor(UnityEngine.InputSystem.Gamepad gamepad); // 0x060002A6
    public virtual System.Boolean StandartSelectButtonPressed(); // 0x060002A7
    public virtual System.Boolean SouthButtonPressed(); // 0x060002A8
    public virtual System.Boolean EastButtonPressed(); // 0x060002A9
    public virtual System.Boolean WestButtonPressed(); // 0x060002AA
    public virtual System.Boolean NorthButtonPressed(); // 0x060002AB
    public virtual System.Boolean SouthButtonPressing(); // 0x060002AC
    public virtual System.Boolean EastButtonPressing(); // 0x060002AD
    public virtual System.Boolean WestButtonPressing(); // 0x060002AE
    public virtual System.Boolean NorthButtonPressing(); // 0x060002AF
    public virtual System.Boolean LeftBumperPressed(); // 0x060002B0
    public virtual System.Boolean RightBumperPressed(); // 0x060002B1
    public virtual System.Boolean StartButtonPressed(); // 0x060002B2
    public virtual System.Boolean BackButtonPressed(); // 0x060002B3
    public virtual System.Boolean LeftStickButtonPressed(); // 0x060002B4
    public virtual System.Boolean RightStickButtonPressed(); // 0x060002B5
    public virtual System.Boolean DPadLeft(); // 0x060002B6
    public virtual System.Boolean DPadRight(); // 0x060002B7
    public virtual System.Boolean DPadUp(); // 0x060002B8
    public virtual System.Boolean DPadDown(); // 0x060002B9
    public virtual System.Boolean LeftTriggerPressed(); // 0x060002BA
    public virtual System.Boolean RightTriggerPressed(); // 0x060002BB
    public virtual System.Boolean LeftTriggerIsPressing(); // 0x060002BC
    public virtual System.Boolean RightTriggerIsPressing(); // 0x060002BD
    public virtual System.Boolean LeftTriggerPressedAlternative(); // 0x060002BE
    public virtual System.Boolean RightTriggerPressedAlternative(); // 0x060002BF
    public virtual System.Single LeftStickVertical(); // 0x060002C0
    public virtual System.Single LeftStickHorizontal(); // 0x060002C1
    public virtual System.Single RightStickVertical(); // 0x060002C2
    public virtual System.Single RightStickHorizontal(); // 0x060002C3
    public virtual System.Single DPadVertical(); // 0x060002C4
    public virtual System.Single DPadHorizontal(); // 0x060002C5
}

// Token: 0x02000078 | TypeDefIndex: 120
public class InputValidator : IInputValidator
{
    Type#7023 ControllerConnectionChanged; // 0x0400011E
    Type#35486 _coroutineManager; // 0x0400011F
    Type#36447 _nativeInputController; // 0x04000120
    Type#8180 _reconnectionCoroutines; // 0x04000121
    Type#44822 ReconnectDelay; // 0x04000122
    event Type#7022 ControllerConnectionChanged; // 0x14000013
    public virtual System.Void add_ControllerConnectionChanged(Type#7022 value); // 0x060002C6
    public virtual System.Void remove_ControllerConnectionChanged(Type#7022 value); // 0x060002C7
    public System.Void .ctor(BusinessTour.ICoroutineManager coroutineManager, INativeInput nativeInputController); // 0x060002C8
    private System.Void OnInputConnectionChanged(System.Int32 controllerIndex, System.Boolean connected); // 0x060002C9
    private System.Collections.IEnumerator ReconnectCoroutine(System.Int32 controllerIndex); // 0x060002CA
    public virtual System.Boolean ControllerIsValid(System.Int32 controllerIndex); // 0x060002CB

    // Token: 0x02000079 | TypeDefIndex: 119
    private sealed class <ReconnectCoroutine>d__9 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000123
        Type#41085 <>2__current; // 0x04000124
        Type#38018 <>4__this; // 0x04000125
        Type#38105 controllerIndex; // 0x04000126
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000055
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000056
        public System.Void .ctor(System.Int32 <>1__state); // 0x060002CC
        private virtual System.Void System.IDisposable.Dispose(); // 0x060002CD
        private virtual System.Boolean MoveNext(); // 0x060002CE
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060002CF
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060002D0
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060002D1
    }
}

// Token: 0x0200007A | TypeDefIndex: 121
public class IPlatformInput
{
    Type#35722 <Schemes>k__BackingField; // 0x04000127
    System.Collections.IEnumerable Schemes { get; } // 0x17000057
    public System.Collections.IEnumerable get_Schemes(); // 0x060002D2
    public System.Void .ctor(); // 0x060002D3
}

// Token: 0x0200007B | TypeDefIndex: 122
public static class NativeInputCreator
{
    Type#36448 NativeInput; // 0x04000128
    public static INativeInput CreateNativeInput(GameplayEvents events, InputHelpHints.InputHelpHintManager hintsManager, BusinessTour.ICoroutineManager coroutineManager, Navigation.InputModule inputModule); // 0x060002D4
}

// Token: 0x0200007C | TypeDefIndex: 126
public class PlayersInputAssociation
{
    Type#8212 _association; // 0x04000129
    Type#37950 _inputModule; // 0x0400012A
    Type#36447 _nativeInput; // 0x0400012B
    Type#38101 <CurrentActiveSlot>k__BackingField; // 0x0400012C
    Type#36093 _inputValidator; // 0x0400012D
    Type#36977 _roomSettings; // 0x0400012E
    Type#23558 _masterPlayerAssociation; // 0x0400012F
    Type#18592 _currentRoomAssociation; // 0x04000130
    Type#35486 _coroutineManager; // 0x04000131
    Type#27433 RoomAssociationUpdated; // 0x04000132
    System.Int32 CurrentActiveSlot { get; set; } // 0x17000058
    Type#12554 ControllersAssociation { get; } // 0x17000059
    event System.Action RoomAssociationUpdated; // 0x14000014
    public System.Int32 get_CurrentActiveSlot(); // 0x060002D5
    private System.Void set_CurrentActiveSlot(System.Int32 value); // 0x060002D6
    public Type#12554 get_ControllersAssociation(); // 0x060002D7
    public System.Void add_RoomAssociationUpdated(System.Action value); // 0x060002D8
    public System.Void remove_RoomAssociationUpdated(System.Action value); // 0x060002D9
    public System.Void .ctor(GameplayEvents gameplayEvents, Navigation.InputModule inputModule, INativeInput nativeInput, IInputValidator inputValidator, BusinessTour.ICoroutineManager coroutineManager); // 0x060002DA
    private System.Void OnGameplayCreated(Type#12423 players); // 0x060002DB
    private System.Void OnRoomWasBeenCreated(BusinessTour.IRoomSettings settings); // 0x060002DC
    private System.Collections.IEnumerator DelayedOnRoomCreated(); // 0x060002DD
    private System.Boolean IsMyHotseat(System.String myID, BusinessTour.IRoomPlayerInfo player); // 0x060002DE
    private System.Void OnPlayersUpdated(System.Object sender, System.EventArgs e); // 0x060002DF
    private System.Void AssociateMasterToSlotInCurrentRoom(System.Int32 slot); // 0x060002E0
    private System.Void OnGameplayReleased(); // 0x060002E1
    private System.Void OnControllerConnectionChanged(System.Int32 controllerChangedConnectionIndex, System.Boolean connected); // 0x060002E2
    public System.Void SetAssociation(System.Int32 playerSlot, System.Int32 gamepadIndex); // 0x060002E3
    public System.Void AssociateMasterPlayerWithGamepad(System.Int32 gamepadIndex); // 0x060002E4
    private System.Void SetAssociationInternal(System.Int32 playerSlot, System.Int32 gamepadIndex); // 0x060002E5
    private System.Int32 GetPlayerSlot(BusinessTour.IPlayer player); // 0x060002E6
    private System.Void BoardManagerEvents_ActivePlayerChanged(BusinessTour.IPlayer activePlayer); // 0x060002E7
    private System.Void SwitchToSlot(System.Int32 slot); // 0x060002E8
    private System.Int32 GetControllerIndexForSlot(System.Int32 slot); // 0x060002E9
    private System.Int32 <GetControllerIndexForSlot>g__TryGetMainIndex|32_0(); // 0x060002EA

    // Token: 0x0200007D | TypeDefIndex: 123
    public class Player
    {
        Type#38105 Slot; // 0x04000133
        Type#38105 ControllerIndex; // 0x04000134
        Type#28953 Deactivated; // 0x04000135
        public System.Void .ctor(); // 0x060002EB
    }

    // Token: 0x0200007E | TypeDefIndex: 124
    private sealed class <DelayedOnRoomCreated>d__20 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000136
        Type#41085 <>2__current; // 0x04000137
        Type#42297 <>4__this; // 0x04000138
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700005A
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700005B
        public System.Void .ctor(System.Int32 <>1__state); // 0x060002EC
        private virtual System.Void System.IDisposable.Dispose(); // 0x060002ED
        private virtual System.Boolean MoveNext(); // 0x060002EE
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060002EF
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060002F0
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060002F1
    }

    // Token: 0x0200007F | TypeDefIndex: 125
    private sealed class <get_ControllersAssociation>d__12 : Type#12554, System.Collections.IEnumerable, Type#12888, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000139
        Type#55819 <>2__current; // 0x0400013A
        Type#38101 <>l__initialThreadId; // 0x0400013B
        Type#42297 <>4__this; // 0x0400013C
        Type#9026 <>7__wrap1; // 0x0400013D
        Player System.Collections.Generic.IEnumerator<PlayersInputAssociation.Player>.Current { get; } // 0x1700005C
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700005D
        public System.Void .ctor(System.Int32 <>1__state); // 0x060002F2
        private virtual System.Void System.IDisposable.Dispose(); // 0x060002F3
        private virtual System.Boolean MoveNext(); // 0x060002F4
        private System.Void <>m__Finally1(); // 0x060002F5
        private virtual Player System.Collections.Generic.IEnumerator<PlayersInputAssociation.Player>.get_Current(); // 0x060002F6
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060002F7
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060002F8
        private virtual Type#12888 System.Collections.Generic.IEnumerable<PlayersInputAssociation.Player>.GetEnumerator(); // 0x060002F9
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060002FA
    }
}

// Token: 0x02000080 | TypeDefIndex: 127
public static class IInputModuleExtension
{
    public static System.Boolean IsStandartInput(Navigation.IInputModule inputModule); // 0x060002FB
}

// Token: 0x02000081 | TypeDefIndex: 129
public class CompositeNetworkAccessor : INativeNetworkAccessor, Type#12417, System.Collections.IEnumerable
{
    Type#17955 NetworkAccessors; // 0x0400013E
    System.Boolean IsNetworkAvaliable { get; } // 0x1700005E
    public virtual System.Boolean get_IsNetworkAvaliable(); // 0x060002FC
    public virtual Type#12823 GetEnumerator(); // 0x060002FD
    private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060002FE
    public System.Void Add(INativeNetworkAccessor networkAccessor); // 0x060002FF
    public System.Void .ctor(); // 0x06000300

    // Token: 0x02000082 | TypeDefIndex: 128
    private sealed class <>c
    {
        Type#52109 <>9; // 0x0400013F
        Type#10502 <>9__2_0; // 0x04000140
        private static System.Void .cctor(); // 0x06000301
        public System.Void .ctor(); // 0x06000302
        internal System.Boolean <get_IsNetworkAvaliable>b__2_0(INativeNetworkAccessor x); // 0x06000303
    }
}

// Token: 0x02000083 | TypeDefIndex: 132
public class ExternalNetworkAccessor : BusinessTour.Entity, INativeNetworkAccessor
{
    Type#38124 Timeout; // 0x04000141
    Type#11076 SuccessCodes; // 0x04000142
    Type#50411 WaitBetweenPings; // 0x04000143
    Type#50411 WaitForAnswer; // 0x04000144
    Type#16396 PingAddresses; // 0x04000145
    Type#28949 <IsNetworkAvaliable>k__BackingField; // 0x04000146
    System.Boolean IsNetworkAvaliable { get; set; } // 0x1700005F
    public virtual System.Boolean get_IsNetworkAvaliable(); // 0x06000304
    private System.Void set_IsNetworkAvaliable(System.Boolean value); // 0x06000305
    public System.Void .ctor(BusinessTour.IContext context); // 0x06000306
    private System.Collections.IEnumerator StartPinging(); // 0x06000307
    private System.Boolean IsResponseValid(UnityEngine.Networking.UnityWebRequest request); // 0x06000308

    // Token: 0x02000084 | TypeDefIndex: 130
    private sealed class <>c__DisplayClass10_0
    {
        Type#45754 str; // 0x04000147
        public System.Void .ctor(); // 0x06000309
        internal System.Void <StartPinging>b__0(UnityEngine.Networking.UnityWebRequestAsyncOperation x); // 0x0600030A
    }

    // Token: 0x02000085 | TypeDefIndex: 131
    private sealed class <StartPinging>d__10 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000148
        Type#41085 <>2__current; // 0x04000149
        Type#32975 <>4__this; // 0x0400014A
        Type#18459 <operations>5__2; // 0x0400014B
        Type#12868 <>7__wrap2; // 0x0400014C
        Type#48463 <operation>5__4; // 0x0400014D
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000060
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000061
        public System.Void .ctor(System.Int32 <>1__state); // 0x0600030B
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600030C
        private virtual System.Boolean MoveNext(); // 0x0600030D
        private System.Void <>m__Finally1(); // 0x0600030E
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600030F
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000310
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000311
    }
}

// Token: 0x02000086 | TypeDefIndex: 133
public interface INativeNetworkAccessor
{
    System.Boolean IsNetworkAvaliable { get; } // 0x17000062
    System.Boolean get_IsNetworkAvaliable(); // 0x06000312
}

// Token: 0x02000087 | TypeDefIndex: 134
public class NullNativeNetworkAccessor : INativeNetworkAccessor
{
    System.Boolean IsNetworkAvaliable { get; } // 0x17000063
    public virtual System.Boolean get_IsNetworkAvaliable(); // 0x06000313
    public System.Void .ctor(); // 0x06000314
}

// Token: 0x02000088 | TypeDefIndex: 135
public interface INintendoSwitchAuth : Creobit.Backend.Auth.IAuth
{
}

// Token: 0x02000089 | TypeDefIndex: 136
public interface INintendoSwitchStore : Creobit.Backend.Store.IStore, Creobit.Backend.IRefreshable
{
}

// Token: 0x0200008A | TypeDefIndex: 137
public interface INintendoSwitchUser : Creobit.Backend.User.IUser
{
}

// Token: 0x0200008B | TypeDefIndex: 138
public class StandaloneGamepadInputScheme : Navigation.IInputScheme
{
    Type#38113 Index; // 0x0400014E
    Type#28949 <IsActive>k__BackingField; // 0x0400014F
    System.Boolean IsActive { get; set; } // 0x17000064
    public System.Boolean get_IsActive(); // 0x06000315
    public System.Void set_IsActive(System.Boolean value); // 0x06000316
    public System.Void .ctor(System.Int32 index); // 0x06000317
    public virtual System.Boolean StandartSelectButtonPressed(); // 0x06000318
    public virtual System.Boolean SouthButtonPressed(); // 0x06000319
    public virtual System.Boolean EastButtonPressed(); // 0x0600031A
    public virtual System.Boolean WestButtonPressed(); // 0x0600031B
    public virtual System.Boolean NorthButtonPressed(); // 0x0600031C
    public virtual System.Boolean SouthButtonPressing(); // 0x0600031D
    public virtual System.Boolean EastButtonPressing(); // 0x0600031E
    public virtual System.Boolean WestButtonPressing(); // 0x0600031F
    public virtual System.Boolean NorthButtonPressing(); // 0x06000320
    public virtual System.Boolean LeftBumperPressed(); // 0x06000321
    public virtual System.Boolean RightBumperPressed(); // 0x06000322
    public virtual System.Boolean StartButtonPressed(); // 0x06000323
    public virtual System.Boolean BackButtonPressed(); // 0x06000324
    public virtual System.Boolean LeftStickButtonPressed(); // 0x06000325
    public virtual System.Boolean RightStickButtonPressed(); // 0x06000326
    public virtual System.Single LeftStickHorizontal(); // 0x06000327
    public virtual System.Single LeftStickVertical(); // 0x06000328
    public virtual System.Single RightStickHorizontal(); // 0x06000329
    public virtual System.Single RightStickVertical(); // 0x0600032A
    public virtual System.Single DPadHorizontal(); // 0x0600032B
    public virtual System.Single DPadVertical(); // 0x0600032C
    public System.Single LeftTrigger(); // 0x0600032D
    public System.Single RightTrigger(); // 0x0600032E
    public virtual System.Boolean DPadLeft(); // 0x0600032F
    public virtual System.Boolean DPadRight(); // 0x06000330
    public virtual System.Boolean DPadUp(); // 0x06000331
    public virtual System.Boolean DPadDown(); // 0x06000332
    public virtual System.Boolean LeftTriggerPressed(); // 0x06000333
    public virtual System.Boolean RightTriggerPressed(); // 0x06000334
    public virtual System.Boolean LeftTriggerIsPressing(); // 0x06000335
    public virtual System.Boolean RightTriggerIsPressing(); // 0x06000336
    public virtual System.Boolean LeftTriggerPressedAlternative(); // 0x06000337
    public virtual System.Boolean RightTriggerPressedAlternative(); // 0x06000338
}

// Token: 0x0200008C | TypeDefIndex: 140
public class StandaloneInputManagerInput : INativeInput
{
    Type#18309 _gamepads; // 0x04000150
    Type#7023 InputConnectionChanged; // 0x04000151
    Type#26703 _gamepadNames; // 0x04000152
    Type#38101 _mainGamepadIndex; // 0x04000153
    System.Int32 ControllersCount { get; } // 0x17000065
    System.Int32 ValidControllersCount { get; } // 0x17000066
    event Type#7022 InputConnectionChanged; // 0x14000015
    public virtual System.Void add_InputConnectionChanged(Type#7022 value); // 0x06000339
    public virtual System.Void remove_InputConnectionChanged(Type#7022 value); // 0x0600033A
    public virtual System.Int32 get_ControllersCount(); // 0x0600033B
    public virtual System.Int32 get_ValidControllersCount(); // 0x0600033C
    public System.Void .ctor(); // 0x0600033D
    public virtual System.Void SwitchToMainPlayer(); // 0x0600033E
    public virtual System.Void SetControllerActive(System.Int32 index); // 0x0600033F
    public virtual System.Void SetControllerAsMain(System.Int32 index); // 0x06000340
    public virtual System.Int32 GetMainControllerIndex(); // 0x06000341
    public virtual System.Void UpdateControllersStates(); // 0x06000342
    public virtual System.Boolean ControllerIsValid(System.Int32 index); // 0x06000343
    public virtual Type#26072 GetControllersInfo(); // 0x06000344
    public System.Boolean ControllerIsMain(System.Int32 index); // 0x06000345
    public Type#26276 ControllersSchemes(); // 0x06000346
    public virtual ControllerState GetControllerState(System.Int32 index); // 0x06000347
    public System.Void ShowNativeControllersSettings(); // 0x06000348
    public virtual System.Boolean RightStickButtonPressed(); // 0x06000349
    public virtual System.Boolean StandartSelectButtonPressed(); // 0x0600034A
    public virtual System.Boolean WestButtonPressed(); // 0x0600034B
    public virtual System.Boolean SecondaryGamepadStandartSelectButtonPressed(Type#24658 gamepadSlotId); // 0x0600034C

    // Token: 0x0200008D | TypeDefIndex: 139
    private sealed class <>c
    {
        Type#57233 <>9; // 0x04000154
        Type#10679 <>9__22_0; // 0x04000155
        Type#10679 <>9__23_0; // 0x04000156
        Type#10679 <>9__24_0; // 0x04000157
        private static System.Void .cctor(); // 0x0600034D
        public System.Void .ctor(); // 0x0600034E
        internal System.Boolean <RightStickButtonPressed>b__22_0(StandaloneGamepadInputScheme x); // 0x0600034F
        internal System.Boolean <StandartSelectButtonPressed>b__23_0(StandaloneGamepadInputScheme x); // 0x06000350
        internal System.Boolean <WestButtonPressed>b__24_0(StandaloneGamepadInputScheme x); // 0x06000351
    }
}

// Token: 0x0200008E | TypeDefIndex: 142
public class StandaloneInputManagerInputController : INativeInputController
{
    Type#37945 _mainInputMap; // 0x04000158
    Type#18309 _gamepads; // 0x04000159
    Type#6582 InputConnectionChanged; // 0x0400015A
    Type#6582 InputValideConnectionCountChanged; // 0x0400015B
    Type#38101 _lastValideConnectionCount; // 0x0400015C
    Type#26703 _gamepadNames; // 0x0400015D
    Type#38101 _mainGamepadIndex; // 0x0400015E
    event Type#6581 InputConnectionChanged; // 0x14000016
    event Type#6581 InputValideConnectionCountChanged; // 0x14000017
    public virtual System.Void add_InputConnectionChanged(Type#6581 value); // 0x06000352
    public virtual System.Void remove_InputConnectionChanged(Type#6581 value); // 0x06000353
    public System.Void add_InputValideConnectionCountChanged(Type#6581 value); // 0x06000354
    public System.Void remove_InputValideConnectionCountChanged(Type#6581 value); // 0x06000355
    public System.Void .ctor(InputConfig config); // 0x06000356
    public virtual System.Void AddEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x06000357
    public virtual System.Void RemoveEvent(Navigation.InputEventType type, System.Action action, InputAvaliability inputHierarchy); // 0x06000358
    public virtual System.Void SwitchToMainPlayer(); // 0x06000359
    public virtual System.Void SetControllerActive(System.Int32 index); // 0x0600035A
    public virtual System.Void Update(); // 0x0600035B
    private System.Void CheckValideConnectionCountChanged(); // 0x0600035C
    public virtual System.Void SetControllerAsMain(System.Int32 index); // 0x0600035D
    private System.Void CheckDisconnect(); // 0x0600035E
    public virtual System.Boolean ControllerIsValid(System.Int32 index); // 0x0600035F
    public virtual System.Boolean StandartSelectButtonPressed(); // 0x06000360
    public virtual Type#26072 GetControllersInfo(); // 0x06000361

    // Token: 0x0200008F | TypeDefIndex: 141
    private sealed class <>c
    {
        Type#57235 <>9; // 0x0400015F
        Type#10679 <>9__21_0; // 0x04000160
        private static System.Void .cctor(); // 0x06000362
        public System.Void .ctor(); // 0x06000363
        internal System.Boolean <StandartSelectButtonPressed>b__21_0(StandaloneGamepadInputScheme x); // 0x06000364
    }
}

// Token: 0x02000090 | TypeDefIndex: 143
public class OpenedPremiumInfoProvider : BusinessTour.IPremiumInfoProvider
{
    Type#9227 PremiumStatusRecieved; // 0x04000161
    CodeStage.AntiCheat.ObscuredTypes.ObscuredBool IsAlwaysActive { get; } // 0x17000067
    event Type#9226 PremiumStatusRecieved; // 0x14000018
    public virtual System.Void add_PremiumStatusRecieved(Type#9226 value); // 0x06000365
    public virtual System.Void remove_PremiumStatusRecieved(Type#9226 value); // 0x06000366
    public virtual CodeStage.AntiCheat.ObscuredTypes.ObscuredBool get_IsAlwaysActive(); // 0x06000367
    public virtual System.Void RequestPremiumStatusFromCache(); // 0x06000368
    public virtual System.Void RequestPremiumStatusFromPlayfab(); // 0x06000369
    public virtual System.Void TryRequestPremiumStatusFromCache(); // 0x0600036A
    private System.Void InvokeRecieved(); // 0x0600036B
    public System.Void .ctor(); // 0x0600036C
}

// Token: 0x02000091 | TypeDefIndex: 145
public class Consumable
{
    Type#45727 lang; // 0x04000162
    Type#26940 consumables; // 0x04000163
    public System.Void .ctor(); // 0x0600036D

    // Token: 0x02000092 | TypeDefIndex: 144
    public class Item
    {
        Type#45727 consumable_id; // 0x04000164
        Type#45727 name; // 0x04000165
        Type#45727 description; // 0x04000166
        Type#45727 disclaimer; // 0x04000167
        public System.Void .ctor(); // 0x0600036E
    }
}

// Token: 0x02000093 | TypeDefIndex: 147
public class ConsumableItem
{
    Type#45741 consumable_id; // 0x04000168
    Type#45727 lang; // 0x04000169
    Type#45727 inc_tax_message; // 0x0400016A
    Type#38105 length; // 0x0400016B
    Type#38105 offset; // 0x0400016C
    Type#38105 total; // 0x0400016D
    Type#26941 consumable_items; // 0x0400016E
    public System.Void .ctor(); // 0x0600036F

    // Token: 0x02000094 | TypeDefIndex: 146
    public class Item
    {
        Type#45727 item_id; // 0x0400016F
        Type#45727 name; // 0x04000170
        Type#48226 ns_uid; // 0x04000171
        Type#42493 price; // 0x04000172
        public System.Void .ctor(); // 0x06000370
    }
}

// Token: 0x02000095 | TypeDefIndex: 149
public class Course
{
    Type#45727 lang; // 0x04000173
    Type#26944 courses; // 0x04000174
    public System.Void .ctor(); // 0x06000371

    // Token: 0x02000096 | TypeDefIndex: 148
    public class Item
    {
        Type#45727 id; // 0x04000175
        Type#45727 name; // 0x04000176
        Type#45727 description; // 0x04000177
        Type#45727 disclaimer; // 0x04000178
        public System.Void .ctor(); // 0x06000372
    }
}

// Token: 0x02000097 | TypeDefIndex: 153
public class CourseItem
{
    Type#45741 course_id; // 0x04000179
    Type#45727 lang; // 0x0400017A
    Type#45727 automatic_renewal_notice; // 0x0400017B
    Type#38105 length; // 0x0400017C
    Type#38105 offset; // 0x0400017D
    Type#38105 total; // 0x0400017E
    Type#26945 course_items; // 0x0400017F
    public System.Void .ctor(); // 0x06000373

    // Token: 0x02000098 | TypeDefIndex: 150
    public class Item
    {
        Type#48226 ns_uid; // 0x04000180
        Type#38105 grant_minutes; // 0x04000181
        Type#38105 grant_months; // 0x04000182
        Type#38105 max_purchase_count; // 0x04000183
        Type#52228 automatic_renewal; // 0x04000184
        Type#26946 item_tags; // 0x04000185
        public System.Void .ctor(); // 0x06000374
    }

    // Token: 0x02000099 | TypeDefIndex: 151
    public class AutomaticRenewal
    {
        Type#38105 grant_minutes; // 0x04000186
        Type#38105 grant_months; // 0x04000187
        public System.Void .ctor(); // 0x06000375
    }

    // Token: 0x0200009A | TypeDefIndex: 152
    public class ItemTags
    {
        Type#45727 key; // 0x04000188
        Type#45727 value; // 0x04000189
        public System.Void .ctor(); // 0x06000376
    }
}

// Token: 0x0200009B | TypeDefIndex: 154
public class CourseLicense
{
    Type#28953 active; // 0x0400018A
    Type#45727 nsa_id; // 0x0400018B
    Type#38143 start_datetime; // 0x0400018C
    Type#38143 expiration_datetime; // 0x0400018D
    Type#38105 reserved_minutes; // 0x0400018E
    Type#28953 auto_billing_applied; // 0x0400018F
    Type#28953 Temporary; // 0x04000190
    public System.Void .ctor(); // 0x06000377
}

// Token: 0x0200009C | TypeDefIndex: 155
public interface INativePurchasesCompleter
{
    System.Void CheckAndCompletePurchases(System.Action onSuccess, System.Action onFailure, System.Boolean failureIfNoPurchases, System.Boolean showSpinner); // 0x06000378
}

// Token: 0x0200009D | TypeDefIndex: 156
public class NullNativePurchasesCompleter : INativePurchasesCompleter
{
    public virtual System.Void CheckAndCompletePurchases(System.Action onSuccess, System.Action onFailure, System.Boolean failureIfNoPurchases, System.Boolean showSpinner); // 0x06000379
    public System.Void .ctor(); // 0x0600037A
}

// Token: 0x0200009E | TypeDefIndex: 157
public class NSPrice : Creobit.Backend.Store.IPrice, Creobit.Backend.IIdentifiable
{
    Type#45723 <CurrencyCode>k__BackingField; // 0x04000191
    Type#45723 <Id>k__BackingField; // 0x04000192
    Type#44806 _value; // 0x04000193
    Type#45723 _formattedValue; // 0x04000194
    System.String CurrencyCode { get; set; } // 0x17000068
    System.UInt32 Value { get; } // 0x17000069
    System.String Id { get; set; } // 0x1700006A
    public virtual System.String get_CurrencyCode(); // 0x0600037B
    private System.Void set_CurrencyCode(System.String value); // 0x0600037C
    public virtual System.UInt32 get_Value(); // 0x0600037D
    public virtual System.String get_Id(); // 0x0600037E
    private System.Void set_Id(System.String value); // 0x0600037F
    public System.Void .ctor(System.String currency, System.Single value, System.String formattedValue); // 0x06000380
    public virtual Creobit.Backend.Store.IPrice AddMultiplier(System.UInt32 multiplier); // 0x06000381
    public virtual System.String GetRealMoneyTextPrice(); // 0x06000382
}

// Token: 0x0200009F | TypeDefIndex: 158
public class Price
{
    Type#45727 sales_status; // 0x04000195
    Type#43418 regular_price; // 0x04000196
    Type#31944 discount_price; // 0x04000197
    public System.Void .ctor(); // 0x06000383
}

// Token: 0x020000A0 | TypeDefIndex: 159
public class RegularPrice
{
    Type#45727 currency; // 0x04000198
    Type#45727 formatted_value; // 0x04000199
    Type#44809 raw_value; // 0x0400019A
    public System.Void .ctor(); // 0x06000384
}

// Token: 0x020000A1 | TypeDefIndex: 160
public class DiscountPrice
{
    Type#45727 currency; // 0x0400019B
    Type#45727 formatted_value; // 0x0400019C
    Type#38105 raw_value; // 0x0400019D
    Type#45727 start_datetime; // 0x0400019E
    Type#45727 end_datetime; // 0x0400019F
    public System.Void .ctor(); // 0x06000385
}

// Token: 0x020000A2 | TypeDefIndex: 161
public class PricesResponse
{
    Type#45727 lang; // 0x040001A0
    Type#45727 inc_tax_message; // 0x040001A1
    Type#38105 length; // 0x040001A2
    Type#26568 prices; // 0x040001A3
    public System.Void .ctor(); // 0x06000386
}

// Token: 0x020000A3 | TypeDefIndex: 162
public class PriceItem
{
    Type#48226 ns_uid; // 0x040001A4
    Type#42493 price; // 0x040001A5
    public System.Void .ctor(); // 0x06000387
}

// Token: 0x020000A4 | TypeDefIndex: 163
public static class StringExtensions
{
    public static System.String ClampLenght(System.String self, System.Int32 maxLenght); // 0x06000388
    public static System.String ToBold(System.String self); // 0x06000389
    public static System.String ToItalic(System.String self); // 0x0600038A
    public static System.String Highlight(System.String self, Type#45742 xmlColor, Type#28971 toBold); // 0x0600038B
    public static System.String Highlight(System.String self, UnityEngine.Color color, Type#28971 toBold); // 0x0600038C
    private static System.String WrapInTag(System.String self, System.String openTag, System.String closeTag); // 0x0600038D
    public static System.String Remove(System.String self, Type#26702 remove); // 0x0600038E
    public static System.Boolean IsNullOrEmpty(System.String self); // 0x0600038F
    public static System.Boolean IsNotNullOrEmpty(System.String self); // 0x06000390
    public static System.String ToBase64(System.String decoded); // 0x06000391
    public static System.String FromBase64(System.String encoded); // 0x06000392
}

// Token: 0x020000A5 | TypeDefIndex: 164
public class NullMultiplayerPermissionsValidator : IMultiplayerPermissionsValidator
{
    public virtual System.Void Validate(System.Action onSuccess, System.Action onFailure); // 0x06000393
    public System.Void .ctor(); // 0x06000394
}

// Token: 0x020000A6 | TypeDefIndex: 165
public class PlatformSwitchTrigger : UnityEngine.MonoBehaviour
{
    public System.Void .ctor(); // 0x06000395
}

// Token: 0x020000A7 | TypeDefIndex: 166
public interface IPSNAuth : Creobit.Backend.Auth.IAuth
{
    System.Void SetPSNAuthCallback(Type#7075 authCallback); // 0x06000396
    System.Void GetAuthCode(); // 0x06000397
}

// Token: 0x020000A8 | TypeDefIndex: 168
public class PlaystationPurchasesCompleter : INativePurchasesCompleter
{
    Type#45731 CatalogVersionP; // 0x040001A6
    public System.Void .ctor(BusinessTour.IContext context, System.String catalogVersion); // 0x06000398
    public virtual System.Void CheckAndCompletePurchases(System.Action onSuccess, System.Action onFailure, System.Boolean failureIfNoPurchases, System.Boolean showSpinner); // 0x06000399

    // Token: 0x020000A9 | TypeDefIndex: 167
    private sealed class <>c__DisplayClass2_0
    {
        Type#27436 onSuccess; // 0x040001A7
        Type#27436 onFailure; // 0x040001A8
        public System.Void .ctor(); // 0x0600039A
        internal System.Void <CheckAndCompletePurchases>b__0(PlayFab.ClientModels.ConsumePSNEntitlementsResult result); // 0x0600039B
        internal System.Void <CheckAndCompletePurchases>b__1(PlayFab.PlayFabError error); // 0x0600039C
    }
}

// Token: 0x020000AA | TypeDefIndex: 171
public class RunningText : UnityEngine.UI.BaseMeshEffect
{
    Type#11093 _instances; // 0x040001A9
    Type#49139 _cornersPositions; // 0x040001AA
    Type#18453 _verts; // 0x040001AB
    Type#29434 _canvas; // 0x040001AC
    Type#43253 _rect; // 0x040001AD
    Type#46461 _text; // 0x040001AE
    Type#30757 _initCoroutine; // 0x040001AF
    UnityEngine.Canvas Canvas { get; } // 0x1700006B
    private UnityEngine.Canvas get_Canvas(); // 0x0600039D
    protected virtual System.Void OnEnable(); // 0x0600039E
    protected System.Void StarInit(); // 0x0600039F
    protected virtual System.Void OnDisable(); // 0x060003A0
    private System.Collections.IEnumerator WaitAndInit(); // 0x060003A1
    private System.Void Init(); // 0x060003A2
    private System.Void SetCorners(); // 0x060003A3
    public virtual System.Void ModifyMesh(UnityEngine.UI.VertexHelper vh); // 0x060003A4
    protected virtual System.Void OnDestroy(); // 0x060003A5
    public System.Void ForceRefresh(); // 0x060003A6
    public System.Void Refresh(); // 0x060003A7
    public static System.Void RefreshAll(); // 0x060003A8
    public System.Void .ctor(); // 0x060003A9
    private static System.Void .cctor(); // 0x060003AA
    private System.Collections.IEnumerator <Refresh>g__RefreshCoroutine|18_0(); // 0x060003AB

    // Token: 0x020000AB | TypeDefIndex: 169
    private sealed class <<Refresh>g__RefreshCoroutine|18_0>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x040001B0
        Type#41085 <>2__current; // 0x040001B1
        Type#43905 <>4__this; // 0x040001B2
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700006C
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700006D
        public System.Void .ctor(System.Int32 <>1__state); // 0x060003AC
        private virtual System.Void System.IDisposable.Dispose(); // 0x060003AD
        private virtual System.Boolean MoveNext(); // 0x060003AE
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003AF
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003B0
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003B1
    }

    // Token: 0x020000AC | TypeDefIndex: 170
    private sealed class <WaitAndInit>d__12 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x040001B3
        Type#41085 <>2__current; // 0x040001B4
        Type#43905 <>4__this; // 0x040001B5
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700006E
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700006F
        public System.Void .ctor(System.Int32 <>1__state); // 0x060003B2
        private virtual System.Void System.IDisposable.Dispose(); // 0x060003B3
        private virtual System.Boolean MoveNext(); // 0x060003B4
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003B5
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003B6
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003B7
    }
}

// Token: 0x020000AD | TypeDefIndex: 172
public static class DataSaver
{
    Type#35805 _fileHandler; // 0x040001B6
    Type#36714 _playerPrefs; // 0x040001B7
    Type#28954 <NeedSave>k__BackingField; // 0x040001B8
    System.Boolean NeedSave { get; set; } // 0x17000070
    System.String PersistentDataPath { get; } // 0x17000071
    public static System.Boolean get_NeedSave(); // 0x060003B8
    private static System.Void set_NeedSave(System.Boolean value); // 0x060003B9
    public static System.String get_PersistentDataPath(); // 0x060003BA
    public static IPlayerPrefs CreatePlayerPrefs(); // 0x060003BB
    public static IFileHandler CreateFileHandler(); // 0x060003BC
    public static System.Void SetNeedSave(); // 0x060003BD
    public static System.Int32 GetInt(System.String key); // 0x060003BE
    public static System.Int32 GetInt(System.String key, System.Int32 defaultValue); // 0x060003BF
    public static System.Void SetInt(System.String key, System.Int32 value); // 0x060003C0
    public static System.String GetString(System.String key); // 0x060003C1
    public static System.String GetString(System.String key, System.String defaultValue); // 0x060003C2
    public static System.Void SetString(System.String key, System.String value); // 0x060003C3
    public static System.Single GetFloat(System.String key); // 0x060003C4
    public static System.Single GetFloat(System.String key, System.Single defaultValue); // 0x060003C5
    public static System.Void SetFloat(System.String key, System.Single value); // 0x060003C6
    public static System.Boolean HasKey(System.String key); // 0x060003C7
    public static System.Void Save(); // 0x060003C8
    public static System.Void DeleteKey(System.String key); // 0x060003C9
    public static System.Void DeleteAll(); // 0x060003CA
    public static System.Boolean DirectoryExists(System.String path); // 0x060003CB
    public static System.Void CreateDirectory(System.String path); // 0x060003CC
    public static System.Void DeleteDirectory(System.String path); // 0x060003CD
    public static System.Boolean FileExists(System.String path); // 0x060003CE
    public static System.Void DeleteFile(System.String path); // 0x060003CF
    public static System.String ReadAllText(System.String path); // 0x060003D0
    public static Type#25965 ReadAllBytes(System.String path); // 0x060003D1
    public static System.Void WriteAllText(System.String path, System.String content); // 0x060003D2
    public static System.Void WriteAllBytes(System.String path, Type#25965 content); // 0x060003D3
    private static System.Void .cctor(); // 0x060003D4
}

// Token: 0x020000AE | TypeDefIndex: 173
public class DefaultFileHandler : IFileHandler
{
    System.String PersistentDataPath { get; } // 0x17000072
    public virtual System.String get_PersistentDataPath(); // 0x060003D5
    public virtual System.Boolean FileExists(System.String path); // 0x060003D6
    public virtual System.Void DeleteFile(System.String path); // 0x060003D7
    public virtual System.String ReadAllText(System.String path); // 0x060003D8
    public virtual Type#25965 ReadAllBytes(System.String path); // 0x060003D9
    public virtual System.Void WriteAllText(System.String path, System.String content); // 0x060003DA
    public virtual System.Void WriteAllBytes(System.String path, Type#25965 content); // 0x060003DB
    public virtual System.Boolean DirectoryExists(System.String path); // 0x060003DC
    public virtual System.Void CreateDirectory(System.String path); // 0x060003DD
    public virtual System.Void DeleteDirectory(System.String path); // 0x060003DE
    public System.Void .ctor(); // 0x060003DF
}

// Token: 0x020000AF | TypeDefIndex: 174
public interface IFileHandler
{
    System.String PersistentDataPath { get; } // 0x17000073
    System.String get_PersistentDataPath(); // 0x060003E0
    System.Boolean FileExists(System.String path); // 0x060003E1
    System.Void DeleteFile(System.String path); // 0x060003E2
    System.String ReadAllText(System.String path); // 0x060003E3
    Type#25965 ReadAllBytes(System.String path); // 0x060003E4
    System.Void WriteAllText(System.String path, System.String content); // 0x060003E5
    System.Void WriteAllBytes(System.String path, Type#25965 content); // 0x060003E6
    System.Boolean DirectoryExists(System.String path); // 0x060003E7
    System.Void CreateDirectory(System.String path); // 0x060003E8
    System.Void DeleteDirectory(System.String path); // 0x060003E9
}

// Token: 0x020000B0 | TypeDefIndex: 175
public interface IPlayerPrefs
{
    System.Int32 GetInt(System.String key); // 0x060003EA
    System.Int32 GetInt(System.String key, System.Int32 defaultValue); // 0x060003EB
    System.Void SetInt(System.String key, System.Int32 value); // 0x060003EC
    System.String GetString(System.String key); // 0x060003ED
    System.String GetString(System.String key, System.String defaultValue); // 0x060003EE
    System.Void SetString(System.String key, System.String value); // 0x060003EF
    System.Single GetFloat(System.String key); // 0x060003F0
    System.Single GetFloat(System.String key, System.Single defaultValue); // 0x060003F1
    System.Void SetFloat(System.String key, System.Single value); // 0x060003F2
    System.Boolean HasKey(System.String key); // 0x060003F3
    System.Void Save(); // 0x060003F4
    System.Void DeleteAll(); // 0x060003F5
    System.Void DeleteKey(System.String key); // 0x060003F6
}

// Token: 0x020000B1 | TypeDefIndex: 176
public class ObscuredPlayerPrefs : IPlayerPrefs
{
    public virtual System.Int32 GetInt(System.String key); // 0x060003F7
    public virtual System.Int32 GetInt(System.String key, System.Int32 defaultValue); // 0x060003F8
    public virtual System.Void SetInt(System.String key, System.Int32 value); // 0x060003F9
    public virtual System.String GetString(System.String key); // 0x060003FA
    public virtual System.String GetString(System.String key, System.String defaultValue); // 0x060003FB
    public virtual System.Void SetString(System.String key, System.String value); // 0x060003FC
    public virtual System.Single GetFloat(System.String key); // 0x060003FD
    public virtual System.Single GetFloat(System.String key, System.Single defaultValue); // 0x060003FE
    public virtual System.Void SetFloat(System.String key, System.Single value); // 0x060003FF
    public virtual System.Boolean HasKey(System.String key); // 0x06000400
    public virtual System.Void Save(); // 0x06000401
    public virtual System.Void DeleteAll(); // 0x06000402
    public virtual System.Void DeleteKey(System.String key); // 0x06000403
    public System.Void .ctor(); // 0x06000404
}

// Token: 0x020000B2 | TypeDefIndex: 177
public class UnityPlayerPrefs : IPlayerPrefs
{
    public virtual System.Int32 GetInt(System.String key); // 0x06000405
    public virtual System.Int32 GetInt(System.String key, System.Int32 defaultValue); // 0x06000406
    public virtual System.Void SetInt(System.String key, System.Int32 value); // 0x06000407
    public virtual System.String GetString(System.String key); // 0x06000408
    public virtual System.String GetString(System.String key, System.String defaultValue); // 0x06000409
    public virtual System.Void SetString(System.String key, System.String value); // 0x0600040A
    public virtual System.Single GetFloat(System.String key); // 0x0600040B
    public virtual System.Single GetFloat(System.String key, System.Single defaultValue); // 0x0600040C
    public virtual System.Void SetFloat(System.String key, System.Single value); // 0x0600040D
    public virtual System.Boolean HasKey(System.String key); // 0x0600040E
    public virtual System.Void Save(); // 0x0600040F
    public virtual System.Void DeleteAll(); // 0x06000410
    public virtual System.Void DeleteKey(System.String key); // 0x06000411
    public System.Void .ctor(); // 0x06000412
}

// Token: 0x020000B3 | TypeDefIndex: 180
public abstract class SerializableDictionaryBase
{
    protected System.Void .ctor(); // 0x06000413

    // Token: 0x020000B4 | TypeDefIndex: 178
    public abstract class Storage
    {
        protected System.Void .ctor(); // 0x06000414
    }

    // Token: 0x020000B5 | TypeDefIndex: 179
    protected class Dictionary`2 : Type#8041
    {
        public System.Void .ctor(); // 0x06000415
        public System.Void .ctor(Type#11694 dict); // 0x06000416
        public System.Void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x06000417
    }
}

// Token: 0x020000B6 | TypeDefIndex: 181
public abstract class SerializableDictionaryBase`3 : SerializableDictionaryBase, Type#11685, Type#11309, Type#12233, System.Collections.IEnumerable, Type#16208, Type#16119, System.Collections.IDictionary, System.Collections.ICollection, UnityEngine.ISerializationCallbackReceiver, System.Runtime.Serialization.IDeserializationCallback, System.Runtime.Serialization.ISerializable
{
    Type#8005 m_dict; // 0x040001B9
    Type#25607 m_keys; // 0x040001BA
    Type#25723 m_values; // 0x040001BB
    Type#11256 Keys { get; } // 0x17000074
    Type#11288 Values { get; } // 0x17000075
    System.Int32 Count { get; } // 0x17000076
    System.Boolean IsReadOnly { get; } // 0x17000077
    Type#4288 Item { get; set; } // 0x17000078
    System.Boolean IsFixedSize { get; } // 0x17000079
    System.Collections.ICollection System.Collections.IDictionary.Keys { get; } // 0x1700007A
    System.Collections.ICollection System.Collections.IDictionary.Values { get; } // 0x1700007B
    System.Boolean IsSynchronized { get; } // 0x1700007C
    System.Object SyncRoot { get; } // 0x1700007D
    Type#12030 System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys { get; } // 0x1700007E
    Type#12146 System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values { get; } // 0x1700007F
    System.Object Item { get; set; } // 0x17000080
    public System.Void .ctor(); // 0x06000418
    public System.Void .ctor(Type#11685 dict); // 0x06000419
    protected abstract System.Void SetValue(Type#25722 storage, System.Int32 i, Type#4288 value); // 0x0600041A
    protected abstract Type#4288 GetValue(Type#25722 storage, System.Int32 i); // 0x0600041B
    public System.Void CopyFrom(Type#11685 dict); // 0x0600041C
    public virtual System.Void OnAfterDeserialize(); // 0x0600041D
    public virtual System.Void OnBeforeSerialize(); // 0x0600041E
    public virtual Type#11256 get_Keys(); // 0x0600041F
    public virtual Type#11288 get_Values(); // 0x06000420
    public virtual System.Int32 get_Count(); // 0x06000421
    public virtual System.Boolean get_IsReadOnly(); // 0x06000422
    public virtual Type#4288 get_Item(Type#2581 key); // 0x06000423
    public virtual System.Void set_Item(Type#2581 key, Type#4288 value); // 0x06000424
    public virtual System.Void Add(Type#2581 key, Type#4288 value); // 0x06000425
    public virtual System.Boolean ContainsKey(Type#2581 key); // 0x06000426
    public virtual System.Boolean Remove(Type#2581 key); // 0x06000427
    public virtual System.Boolean TryGetValue(Type#2581 key, Type#24209 value); // 0x06000428
    public virtual System.Void Add(Type#16989 item); // 0x06000429
    public virtual System.Void Clear(); // 0x0600042A
    public virtual System.Boolean Contains(Type#16989 item); // 0x0600042B
    public virtual System.Void CopyTo(Type#25801 array, System.Int32 arrayIndex); // 0x0600042C
    public virtual System.Boolean Remove(Type#16989 item); // 0x0600042D
    public virtual Type#12743 GetEnumerator(); // 0x0600042E
    private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x0600042F
    public virtual System.Boolean get_IsFixedSize(); // 0x06000430
    private virtual System.Collections.ICollection System.Collections.IDictionary.get_Keys(); // 0x06000431
    private virtual System.Collections.ICollection System.Collections.IDictionary.get_Values(); // 0x06000432
    public virtual System.Boolean get_IsSynchronized(); // 0x06000433
    public virtual System.Object get_SyncRoot(); // 0x06000434
    private virtual Type#12030 System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys(); // 0x06000435
    private virtual Type#12146 System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values(); // 0x06000436
    public virtual System.Object get_Item(System.Object key); // 0x06000437
    public virtual System.Void set_Item(System.Object key, System.Object value); // 0x06000438
    public virtual System.Void Add(System.Object key, System.Object value); // 0x06000439
    public virtual System.Boolean Contains(System.Object key); // 0x0600043A
    private virtual System.Collections.IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator(); // 0x0600043B
    public virtual System.Void Remove(System.Object key); // 0x0600043C
    public virtual System.Void CopyTo(System.Array array, System.Int32 index); // 0x0600043D
    public virtual System.Void OnDeserialization(System.Object sender); // 0x0600043E
    protected System.Void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x0600043F
    public virtual System.Void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x06000440
}

// Token: 0x020000B7 | TypeDefIndex: 183
public static class SerializableDictionary
{

    // Token: 0x020000B8 | TypeDefIndex: 182
    public class Storage`1 : Storage
    {
        Type#3417 data; // 0x040001BC
        public System.Void .ctor(); // 0x06000441
    }
}

// Token: 0x020000B9 | TypeDefIndex: 184
public class SerializableDictionary`2 : Type#21936
{
    public System.Void .ctor(); // 0x06000442
    public System.Void .ctor(Type#11686 dict); // 0x06000443
    protected System.Void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x06000444
    protected virtual Type#4289 GetValue(Type#25712 storage, System.Int32 i); // 0x06000445
    protected virtual System.Void SetValue(Type#25712 storage, System.Int32 i, Type#4289 value); // 0x06000446
}

// Token: 0x020000BA | TypeDefIndex: 185
public class SerializableDictionary`3 : Type#21937
{
    public System.Void .ctor(); // 0x06000447
    public System.Void .ctor(Type#11687 dict); // 0x06000448
    protected System.Void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x06000449
    protected virtual Type#4290 GetValue(Type#25724 storage, System.Int32 i); // 0x0600044A
    protected virtual System.Void SetValue(Type#25724 storage, System.Int32 i, Type#4290 value); // 0x0600044B
}

// Token: 0x020000BB | TypeDefIndex: 188
public abstract class SerializableHashSetBase
{
    protected System.Void .ctor(); // 0x0600044C

    // Token: 0x020000BC | TypeDefIndex: 186
    public abstract class Storage
    {
        protected System.Void .ctor(); // 0x0600044D
    }

    // Token: 0x020000BD | TypeDefIndex: 187
    protected class HashSet`1 : Type#11055
    {
        public System.Void .ctor(); // 0x0600044E
        public System.Void .ctor(Type#16475 set); // 0x0600044F
        public System.Void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x06000450
    }
}

// Token: 0x020000BE | TypeDefIndex: 189
public abstract class SerializableHashSet`1 : SerializableHashSetBase, Type#16472, Type#11257, Type#12031, System.Collections.IEnumerable, UnityEngine.ISerializationCallbackReceiver, System.Runtime.Serialization.IDeserializationCallback, System.Runtime.Serialization.ISerializable
{
    Type#11045 m_hashSet; // 0x040001BD
    Type#25609 m_keys; // 0x040001BE
    System.Int32 Count { get; } // 0x17000081
    System.Boolean IsReadOnly { get; } // 0x17000082
    public System.Void .ctor(); // 0x06000451
    public System.Void .ctor(Type#16472 set); // 0x06000452
    public System.Void CopyFrom(Type#16472 set); // 0x06000453
    public virtual System.Void OnAfterDeserialize(); // 0x06000454
    public virtual System.Void OnBeforeSerialize(); // 0x06000455
    public virtual System.Int32 get_Count(); // 0x06000456
    public virtual System.Boolean get_IsReadOnly(); // 0x06000457
    public virtual System.Boolean Add(Type#2584 item); // 0x06000458
    public virtual System.Void ExceptWith(Type#12031 other); // 0x06000459
    public virtual System.Void IntersectWith(Type#12031 other); // 0x0600045A
    public virtual System.Boolean IsProperSubsetOf(Type#12031 other); // 0x0600045B
    public virtual System.Boolean IsProperSupersetOf(Type#12031 other); // 0x0600045C
    public virtual System.Boolean IsSubsetOf(Type#12031 other); // 0x0600045D
    public virtual System.Boolean IsSupersetOf(Type#12031 other); // 0x0600045E
    public virtual System.Boolean Overlaps(Type#12031 other); // 0x0600045F
    public virtual System.Boolean SetEquals(Type#12031 other); // 0x06000460
    public virtual System.Void SymmetricExceptWith(Type#12031 other); // 0x06000461
    public virtual System.Void UnionWith(Type#12031 other); // 0x06000462
    private virtual System.Void System.Collections.Generic.ICollection<T>.Add(Type#2584 item); // 0x06000463
    public virtual System.Void Clear(); // 0x06000464
    public virtual System.Boolean Contains(Type#2584 item); // 0x06000465
    public virtual System.Void CopyTo(Type#25608 array, System.Int32 arrayIndex); // 0x06000466
    public virtual System.Boolean Remove(Type#2584 item); // 0x06000467
    public virtual Type#12595 GetEnumerator(); // 0x06000468
    private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000469
    public virtual System.Void OnDeserialization(System.Object sender); // 0x0600046A
    protected System.Void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x0600046B
    public virtual System.Void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x0600046C
}

// Token: 0x020000BF | TypeDefIndex: 190
public class SetImageDirtyOnEnable : UnityEngine.MonoBehaviour
{
    Type#37626 _image; // 0x040001BF
    private System.Void OnEnable(); // 0x0600046D
    public System.Void .ctor(); // 0x0600046E
}

// Token: 0x020000C0 | TypeDefIndex: 191
public class SimpleSpritesheetAnimation : UnityEngine.MonoBehaviour
{
    Type#26674 sprites; // 0x040001C0
    Type#44809 framerate; // 0x040001C1
    Type#45311 _spriteRenderer; // 0x040001C2
    Type#44806 _lastUpdTime; // 0x040001C3
    Type#38101 _currFrame; // 0x040001C4
    private System.Void Update(); // 0x0600046F
    public System.Void .ctor(); // 0x06000470
}

// Token: 0x020000C1 | TypeDefIndex: 192
public sealed class SteamAchievementsServiceProvider : BusinessTour.IAchievementsServiceProvider
{
    Type#9467 RequestStatsResult; // 0x040001C5
    Type#45731 _customID; // 0x040001C6
    System.Boolean IsProgressRequestedFromPlayfabAndNeedToWait { get; } // 0x17000083
    event Type#9466 RequestStatsResult; // 0x14000019
    public virtual System.Void add_RequestStatsResult(Type#9466 value); // 0x06000471
    public virtual System.Void remove_RequestStatsResult(Type#9466 value); // 0x06000472
    public virtual System.Boolean get_IsProgressRequestedFromPlayfabAndNeedToWait(); // 0x06000473
    public System.Void .ctor(System.String customID); // 0x06000474
    public virtual System.Void UnlockAchievement(System.String key); // 0x06000475
    public virtual System.Boolean IsAchievementUnlocked(System.String key); // 0x06000476
    public virtual System.Void SetAchievementProgress(System.String statName, System.Int32 progress, System.Int32 maxProgress); // 0x06000477
    public virtual System.Boolean TryGetAchievementProgress(System.String statName, Type#24658 value); // 0x06000478
    public virtual System.Void RequestCurrentStats(); // 0x06000479
}

// Token: 0x020000C2 | TypeDefIndex: 195
public class InputLocaleConfig : UnityEngine.ScriptableObject
{
    Type#26364 _data; // 0x040001C7
    public System.Boolean TryGetGamepadLocaleKey(BusinessTour.LocaleKey key, Type#24704 alternativeKey, Type#24407 replacements); // 0x0600047A
    public System.Boolean TryGetTouchLocaleKey(BusinessTour.LocaleKey key, Type#24704 alternativeKey); // 0x0600047B
    public System.Void .ctor(); // 0x0600047C

    // Token: 0x020000C3 | TypeDefIndex: 193
    private sealed class <>c__DisplayClass1_0
    {
        Type#39441 key; // 0x040001C8
        public System.Void .ctor(); // 0x0600047D
        internal System.Boolean <TryGetGamepadLocaleKey>b__0(InputLocaleConfigData d); // 0x0600047E
    }

    // Token: 0x020000C4 | TypeDefIndex: 194
    private sealed class <>c__DisplayClass2_0
    {
        Type#39441 key; // 0x040001C9
        public System.Void .ctor(); // 0x0600047F
        internal System.Boolean <TryGetTouchLocaleKey>b__0(InputLocaleConfigData d); // 0x06000480
    }
}

// Token: 0x020000C5 | TypeDefIndex: 196
public class InputLocaleConfigData
{
    Type#45727 Key; // 0x040001CA
    Type#45727 TouchKey; // 0x040001CB
    Type#45727 GamepadKey; // 0x040001CC
    Type#37967 _inputReplacements; // 0x040001CD
    public BusinessTour.LocaleKey GetGamepadKey(); // 0x06000481
    public BusinessTour.LocaleKey GetTouchKey(); // 0x06000482
    public Type#26517 GetReplacements(); // 0x06000483
    private LocaleInput ToLocaleInput(InputHelpHints.InputHelpHintVariant inputHelpHintVariant); // 0x06000484
    public System.Void .ctor(); // 0x06000485
    internal static System.Object <GetReplacements>g__ReplacementsSelector|6_0(System.String possibleKey); // 0x06000486
}

// Token: 0x020000C6 | TypeDefIndex: 197
public class InputReplacementsDictionary : Type#21975
{
    public System.Void .ctor(); // 0x06000487
}

// Token: 0x020000C7 | TypeDefIndex: 198
public class Substututions
{
    Type#26707 Replacements; // 0x040001CE
    public System.Void .ctor(); // 0x06000488
}

// Token: 0x020000C8 | TypeDefIndex: 199
public enum LocaleInput
{
    Type#38121 value__; // 0x040001CF
    Type#39438 PC; // 0x040001D0
    Type#39438 NintendoSwitch_Full; // 0x040001D1
    Type#39438 NintendoSwitch_JoyLeft; // 0x040001D2
    Type#39438 NintendoSwitch_JoyRight; // 0x040001D3
    Type#39438 PlayStation; // 0x040001D4
    Type#39438 Xbox; // 0x040001D5
}

// Token: 0x020000C9 | TypeDefIndex: 200
public class CanvasSortingLayerSetter : UnityEngine.MonoBehaviour
{
    Type#29434 _canvas; // 0x040001D6
    Type#45723 _layerName; // 0x040001D7
    private System.Void Start(); // 0x06000489
    public System.Void .ctor(); // 0x0600048A
}

// Token: 0x020000CA | TypeDefIndex: 201
public abstract class InventoryItemData
{
    Type#38103 _quantity; // 0x040001D8
    System.Boolean IsAvailable { get; } // 0x17000084
    System.Int32 Quantity { get; set; } // 0x17000085
    UnityEngine.Sprite Preview { get; } // 0x17000086
    BusinessTour.LocaleKey KeyHeader { get; } // 0x17000087
    BusinessTour.LocaleKey KeyDescription { get; } // 0x17000088
    public virtual System.Boolean get_IsAvailable(); // 0x0600048B
    public virtual System.Int32 get_Quantity(); // 0x0600048C
    protected virtual System.Void set_Quantity(System.Int32 value); // 0x0600048D
    public abstract UnityEngine.Sprite get_Preview(); // 0x0600048E
    public abstract BusinessTour.LocaleKey get_KeyHeader(); // 0x0600048F
    public abstract BusinessTour.LocaleKey get_KeyDescription(); // 0x06000490
    protected System.Void .ctor(); // 0x06000491
}

// Token: 0x020000CB | TypeDefIndex: 202
public interface IInitiable`1
{
    System.Void Init(Type#2272 parameter); // 0x06000492
}

// Token: 0x020000CC | TypeDefIndex: 203
public class ColorMaskedImage : UnityEngine.MonoBehaviour
{
    Type#37626 _image; // 0x040001D9
    Type#39869 _material; // 0x040001DA
    public System.Void SetColor(UnityEngine.Color color); // 0x06000493
    public System.Void SetSprite(UnityEngine.Sprite sprite, UnityEngine.Texture2D mask); // 0x06000494
    private System.Void OnDestroy(); // 0x06000495
    public System.Void .ctor(); // 0x06000496
}

// Token: 0x020000CD | TypeDefIndex: 204
public class ColorMaskedImagesContainer : UnityEngine.MonoBehaviour
{
    Type#26046 _images; // 0x040001DB
    public System.Void SetColor(UnityEngine.Color color); // 0x06000497
    public System.Void SetSprite(UnityEngine.Sprite sprite, UnityEngine.Texture2D mask); // 0x06000498
    public System.Void .ctor(); // 0x06000499
}

// Token: 0x020000CE | TypeDefIndex: 206
public class ConsolesPlatformIconsHolder : UnityEngine.MonoBehaviour
{
    Type#52146 _platformIcons; // 0x040001DC
    private System.Void Awake(); // 0x0600049A
    private BusinessTour.SocialType GetSocialType(UnityEngine.RuntimePlatform platform); // 0x0600049B
    public System.Void SetPlatformIcon(BusinessTour.SocialType socialType); // 0x0600049C
    public System.Void SetPlatformIcon(UnityEngine.RuntimePlatform platform); // 0x0600049D
    public System.Void SetPlatformIcon(Type#11387 linkedPlatforms); // 0x0600049E
    public System.Void ResetIcons(); // 0x0600049F
    public System.Void .ctor(); // 0x060004A0

    // Token: 0x020000CF | TypeDefIndex: 205
    public class PlatformIconsDict : Type#21987
    {
        public System.Void .ctor(); // 0x060004A1
    }
}

// Token: 0x020000D0 | TypeDefIndex: 207
public class ControlMenuPanel : UnityEngine.MonoBehaviour
{
    Type#29177 _controlButton; // 0x040001DD
    Type#46461 _labelText; // 0x040001DE
    UnityEngine.UI.Button ControlButton { get; } // 0x17000089
    public UnityEngine.UI.Button get_ControlButton(); // 0x060004A2
    public System.Void SetPanelLabelText(System.String text); // 0x060004A3
    public System.Void SetPanelLabelByRxLocale(BusinessTour.LocaleKey localeKey); // 0x060004A4
    public System.Void .ctor(); // 0x060004A5
}

// Token: 0x020000D1 | TypeDefIndex: 209
public class InputHelpHint : UnityEngine.MonoBehaviour
{
    Type#38127 UndefinedInput; // 0x040001DF
    Type#18571 _hintVariantsList; // 0x040001E0
    Type#8195 _hintVariantsDict; // 0x040001E1
    Type#38101 _currentVariant; // 0x040001E2
    Type#28949 _inited; // 0x040001E3
    Type#28949 _isActiveState; // 0x040001E4
    Type#8194 _hintVariants { get; } // 0x1700008A
    private Type#8194 get__hintVariants(); // 0x060004A6
    private System.Void Awake(); // 0x060004A7
    private System.Void DisableAllVariants(); // 0x060004A8
    private System.Void Init(); // 0x060004A9
    private System.Void InitDictionary(); // 0x060004AA
    private System.Void SetCurrentVariant(System.Int32 inputEnum); // 0x060004AB
    private System.Void OnInputChanged(System.Int32 inputEnum); // 0x060004AC
    public System.Void SetStateCurrentHint(System.Boolean state); // 0x060004AD
    private System.Void SetStateCurrentHitn_Internal(System.Boolean state); // 0x060004AE
    public System.Void .ctor(); // 0x060004AF

    // Token: 0x020000D2 | TypeDefIndex: 208
    public struct HelpHintObject
    {
        Type#37931 variantType; // 0x040001E5
        Type#33908 hintGameObject; // 0x040001E6
    }
}

// Token: 0x020000D3 | TypeDefIndex: 212
public class InputHelpHintDisplayer : UnityEngine.MonoBehaviour
{
    Type#40703 _objectToBind; // 0x040001E7
    Type#40722 _alternativeObjectToBind; // 0x040001E8
    Type#17997 _inputHints; // 0x040001E9
    Type#34990 _binded; // 0x040001EA
    Type#28949 _currentState; // 0x040001EB
    private System.Void Awake(); // 0x060004B0
    private System.Void Initialize(Navigation.IActivatableNavigation activatable); // 0x060004B1
    public System.Void SetInputHints(System.Boolean active); // 0x060004B2
    public System.Void AddInputHint(InputHelpHint hint); // 0x060004B3
    private System.Void InputTypeChangeHandler(Navigation.InputType type); // 0x060004B4
    private System.Void OnDestroy(); // 0x060004B5
    private System.Void OnEnable(); // 0x060004B6
    private System.Void OnDisable(); // 0x060004B7
    public System.Void .ctor(); // 0x060004B8

    // Token: 0x020000D4 | TypeDefIndex: 210
    private sealed class <>c
    {
        Type#54169 <>9; // 0x040001EC
        Type#10550 <>9__7_0; // 0x040001ED
        private static System.Void .cctor(); // 0x060004B9
        public System.Void .ctor(); // 0x060004BA
        internal System.Boolean <SetInputHints>b__7_0(InputHelpHint x); // 0x060004BB
    }

    // Token: 0x020000D5 | TypeDefIndex: 211
    private sealed class <>c__DisplayClass7_0
    {
        Type#28953 active; // 0x040001EE
        public System.Void .ctor(); // 0x060004BC
        internal System.Void <SetInputHints>b__1(InputHelpHint x); // 0x060004BD
    }
}

// Token: 0x020000D6 | TypeDefIndex: 213
public class InputHelpHintEnableLink : UnityEngine.MonoBehaviour
{
    Type#33905 _targetHint; // 0x040001EF
    private System.Void OnEnable(); // 0x060004BE
    private System.Void OnDisable(); // 0x060004BF
    public System.Void .ctor(); // 0x060004C0
}

// Token: 0x020000D7 | TypeDefIndex: 214
public class InputMoveGraphHintDisplayer : UnityEngine.MonoBehaviour
{
    Type#40703 _objectToBind; // 0x040001F0
    Type#26510 _objectsToMove; // 0x040001F1
    Type#17997 _inputHints; // 0x040001F2
    Type#37953 _lastActivated; // 0x040001F3
    private System.Void Awake(); // 0x060004C1
    private System.Void OnObjectActivityChanged(System.Boolean active); // 0x060004C2
    private System.Void SetInputHints(System.Boolean active); // 0x060004C3
    private System.Void SetHintsActive(System.Boolean active); // 0x060004C4
    public System.Void SetActive(System.Boolean active); // 0x060004C5
    private System.Void OnEnable(); // 0x060004C6
    private System.Void OnDisable(); // 0x060004C7
    private System.Void OnDestroy(); // 0x060004C8
    public System.Void .ctor(); // 0x060004C9
}

// Token: 0x020000D8 | TypeDefIndex: 215
public class InputFieldScrollbarVisibilityController : UnityEngine.MonoBehaviour
{
    Type#46143 _inputField; // 0x040001F4
    Type#47189 _caretTransformParent; // 0x040001F5
    Type#43253 _caretTransform; // 0x040001F6
    Type#33905 _scrollBar; // 0x040001F7
    private System.Void Start(); // 0x060004CA
    private System.Void OnInputFieldTextChanged(System.String newText); // 0x060004CB
    public System.Void .ctor(); // 0x060004CC
}

// Token: 0x020000D9 | TypeDefIndex: 216
public class HighBetPanel : UnityEngine.MonoBehaviour
{
    Type#47189 _container; // 0x040001F8
    Type#29177 _createButton; // 0x040001F9
    Type#29177 _joinButton; // 0x040001FA
    Type#38101 _minItemCount; // 0x040001FB
    public System.Void Bind(Type#16579 binder, System.Int32 id); // 0x060004CD
    public System.Void .ctor(); // 0x060004CE
}

// Token: 0x020000DA | TypeDefIndex: 218
public class RoomInfoView : UnityEngine.MonoBehaviour
{
    Type#45260 _normal; // 0x040001FC
    Type#45260 _selected; // 0x040001FD
    Type#37626 _fastGameImage; // 0x040001FE
    Type#37626 _twoOntwoImage; // 0x040001FF
    Type#37626 _noGadgetImage; // 0x04000200
    Type#33905 _betContainer; // 0x04000201
    Type#33905 _playersContainer; // 0x04000202
    Type#46461 _betText; // 0x04000203
    Type#17987 _playerImages; // 0x04000204
    Type#45260 _activePlayerSprite; // 0x04000205
    Type#45260 _nonActivePlayerSprite; // 0x04000206
    Type#37626 _backgroundImage; // 0x04000207
    Type#44806 _backgroundAlpha; // 0x04000208
    Type#29177 _selectButton; // 0x04000209
    Type#30099 _color; // 0x0400020A
    Type#28949 <IsEmpty>k__BackingField; // 0x0400020B
    System.Boolean IsEmpty { get; set; } // 0x1700008B
    public System.Boolean get_IsEmpty(); // 0x060004CF
    public System.Void set_IsEmpty(System.Boolean value); // 0x060004D0
    public System.Void Initialize(BusinessTour.IRoom room, Type#6799 onSelect); // 0x060004D1
    public System.Void Initialize(); // 0x060004D2
    public System.Void SetBackgroundAlpha(System.Int32 index); // 0x060004D3
    public System.Void SetInteractable(System.Boolean interactable); // 0x060004D4
    public System.Void Select(System.Boolean isSelected); // 0x060004D5
    public System.Void .ctor(); // 0x060004D6

    // Token: 0x020000DB | TypeDefIndex: 217
    private sealed class <>c__DisplayClass19_0
    {
        Type#6801 onSelect; // 0x0400020C
        Type#36964 room; // 0x0400020D
        public System.Void .ctor(); // 0x060004D7
        internal System.Void <Initialize>b__0(); // 0x060004D8
    }
}

// Token: 0x020000DC | TypeDefIndex: 221
public sealed class NavigatableDropdown : UnityEngine.UI.Dropdown
{
    Type#44822 MAX_DELAY; // 0x0400020E
    Type#18100 NavigationElements; // 0x0400020F
    Type#44225 _scrollRect; // 0x04000210
    Type#30757 _coroutine; // 0x04000211
    protected virtual DropdownItem CreateItem(DropdownItem itemTemplate); // 0x060004D9
    protected virtual UnityEngine.GameObject CreateDropdownList(UnityEngine.GameObject template); // 0x060004DA
    protected virtual System.Void OnDestroy(); // 0x060004DB
    public System.Void .ctor(); // 0x060004DC
    private System.Collections.IEnumerator <CreateItem>g__SetElementActiveRoutine|4_0(); // 0x060004DD

    // Token: 0x020000DD | TypeDefIndex: 219
    private sealed class <<CreateItem>g__SetElementActiveRoutine|4_0>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000212
        Type#41085 <>2__current; // 0x04000213
        Type#40689 <>4__this; // 0x04000214
        Type#44806 <time>5__2; // 0x04000215
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700008C
        System.Object System.Collections.IEnumerator.Current { get; } // 0x1700008D
        public System.Void .ctor(System.Int32 <>1__state); // 0x060004DE
        private virtual System.Void System.IDisposable.Dispose(); // 0x060004DF
        private virtual System.Boolean MoveNext(); // 0x060004E0
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060004E1
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060004E2
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060004E3
    }

    // Token: 0x020000DE | TypeDefIndex: 220
    private sealed class <>c
    {
        Type#55102 <>9; // 0x04000216
        Type#10611 <>9__4_2; // 0x04000217
        Type#6665 <>9__4_1; // 0x04000218
        private static System.Void .cctor(); // 0x060004E4
        public System.Void .ctor(); // 0x060004E5
        internal System.Boolean <CreateItem>b__4_2(Navigation.NavigationElement x); // 0x060004E6
        internal System.Void <CreateItem>b__4_1(Navigation.NavigationElement element); // 0x060004E7
    }
}

// Token: 0x020000DF | TypeDefIndex: 222
public class SplashItem
{
    Type#46688 _logo; // 0x04000219
    Type#49075 _size; // 0x0400021A
    Type#49075 _factor; // 0x0400021B
    Type#30099 _backgroundColor; // 0x0400021C
    UnityEngine.Texture2D Logo { get; } // 0x1700008E
    UnityEngine.Color BackgroundColor { get; } // 0x1700008F
    System.Single Width { get; } // 0x17000090
    System.Single Height { get; } // 0x17000091
    UnityEngine.Vector2 Factor { get; } // 0x17000092
    public UnityEngine.Texture2D get_Logo(); // 0x060004E8
    public UnityEngine.Color get_BackgroundColor(); // 0x060004E9
    public System.Void .ctor(UnityEngine.Texture2D logo, UnityEngine.Color backgroundColor); // 0x060004EA
    public System.Single get_Width(); // 0x060004EB
    public System.Single get_Height(); // 0x060004EC
    public UnityEngine.Vector2 get_Factor(); // 0x060004ED
}

// Token: 0x020000E0 | TypeDefIndex: 224
public class SpriteChangeOnPlatform : UnityEngine.MonoBehaviour
{
    Type#57189 _sprites; // 0x0400021D
    Type#37626 _image; // 0x0400021E
    private System.Void Start(); // 0x060004EE
    public System.Void .ctor(); // 0x060004EF

    // Token: 0x020000E1 | TypeDefIndex: 223
    public class PlatformSpritesDictionary : Type#21984
    {
        public System.Void .ctor(); // 0x060004F0
    }
}

// Token: 0x020000E2 | TypeDefIndex: 225
internal enum IsolatedArabicLetters
{
    Type#38121 value__; // 0x0400021F
    Type#38436 Hamza; // 0x04000220
    Type#38436 Alef; // 0x04000221
    Type#38436 AlefHamza; // 0x04000222
    Type#38436 WawHamza; // 0x04000223
    Type#38436 AlefMaksoor; // 0x04000224
    Type#38436 AlefMaksora; // 0x04000225
    Type#38436 HamzaNabera; // 0x04000226
    Type#38436 Ba; // 0x04000227
    Type#38436 Ta; // 0x04000228
    Type#38436 Tha2; // 0x04000229
    Type#38436 Jeem; // 0x0400022A
    Type#38436 H7aa; // 0x0400022B
    Type#38436 Khaa2; // 0x0400022C
    Type#38436 Dal; // 0x0400022D
    Type#38436 Thal; // 0x0400022E
    Type#38436 Ra2; // 0x0400022F
    Type#38436 Zeen; // 0x04000230
    Type#38436 Seen; // 0x04000231
    Type#38436 Sheen; // 0x04000232
    Type#38436 S9a; // 0x04000233
    Type#38436 Dha; // 0x04000234
    Type#38436 T6a; // 0x04000235
    Type#38436 T6ha; // 0x04000236
    Type#38436 Ain; // 0x04000237
    Type#38436 Gain; // 0x04000238
    Type#38436 Fa; // 0x04000239
    Type#38436 Gaf; // 0x0400023A
    Type#38436 Kaf; // 0x0400023B
    Type#38436 Lam; // 0x0400023C
    Type#38436 Meem; // 0x0400023D
    Type#38436 Noon; // 0x0400023E
    Type#38436 Ha; // 0x0400023F
    Type#38436 Waw; // 0x04000240
    Type#38436 Ya; // 0x04000241
    Type#38436 AlefMad; // 0x04000242
    Type#38436 TaMarboota; // 0x04000243
    Type#38436 PersianPe; // 0x04000244
    Type#38436 PersianChe; // 0x04000245
    Type#38436 PersianZe; // 0x04000246
    Type#38436 PersianGaf; // 0x04000247
    Type#38436 PersianGaf2; // 0x04000248
}

// Token: 0x020000E3 | TypeDefIndex: 226
internal enum GeneralArabicLetters
{
    Type#38121 value__; // 0x04000249
    Type#33984 Hamza; // 0x0400024A
    Type#33984 Alef; // 0x0400024B
    Type#33984 AlefHamza; // 0x0400024C
    Type#33984 WawHamza; // 0x0400024D
    Type#33984 AlefMaksoor; // 0x0400024E
    Type#33984 AlefMagsora; // 0x0400024F
    Type#33984 HamzaNabera; // 0x04000250
    Type#33984 Ba; // 0x04000251
    Type#33984 Ta; // 0x04000252
    Type#33984 Tha2; // 0x04000253
    Type#33984 Jeem; // 0x04000254
    Type#33984 H7aa; // 0x04000255
    Type#33984 Khaa2; // 0x04000256
    Type#33984 Dal; // 0x04000257
    Type#33984 Thal; // 0x04000258
    Type#33984 Ra2; // 0x04000259
    Type#33984 Zeen; // 0x0400025A
    Type#33984 Seen; // 0x0400025B
    Type#33984 Sheen; // 0x0400025C
    Type#33984 S9a; // 0x0400025D
    Type#33984 Dha; // 0x0400025E
    Type#33984 T6a; // 0x0400025F
    Type#33984 T6ha; // 0x04000260
    Type#33984 Ain; // 0x04000261
    Type#33984 Gain; // 0x04000262
    Type#33984 Fa; // 0x04000263
    Type#33984 Gaf; // 0x04000264
    Type#33984 Kaf; // 0x04000265
    Type#33984 Lam; // 0x04000266
    Type#33984 Meem; // 0x04000267
    Type#33984 Noon; // 0x04000268
    Type#33984 Ha; // 0x04000269
    Type#33984 Waw; // 0x0400026A
    Type#33984 Ya; // 0x0400026B
    Type#33984 AlefMad; // 0x0400026C
    Type#33984 TaMarboota; // 0x0400026D
    Type#33984 PersianPe; // 0x0400026E
    Type#33984 PersianChe; // 0x0400026F
    Type#33984 PersianZe; // 0x04000270
    Type#33984 PersianGaf; // 0x04000271
    Type#33984 PersianGaf2; // 0x04000272
}

// Token: 0x020000E4 | TypeDefIndex: 227
internal class ArabicMapping
{
    Type#38105 from; // 0x04000273
    Type#38105 to; // 0x04000274
    public System.Void .ctor(System.Int32 from, System.Int32 to); // 0x060004F1
}

// Token: 0x020000E5 | TypeDefIndex: 228
internal class ArabicTable
{
    Type#17640 mapList; // 0x04000275
    Type#27927 arabicMapper; // 0x04000276
    ArabicTable ArabicMapper { get; } // 0x17000093
    private System.Void .ctor(); // 0x060004F2
    internal static ArabicTable get_ArabicMapper(); // 0x060004F3
    internal System.Int32 Convert(System.Int32 toBeConverted); // 0x060004F4
}

// Token: 0x020000E6 | TypeDefIndex: 229
public class CharComparer : Type#12985
{
    public virtual System.Boolean Equals(System.Char x, System.Char y); // 0x060004F5
    public virtual System.Int32 GetHashCode(System.Char obj); // 0x060004F6
    public System.Void .ctor(); // 0x060004F7
}

// Token: 0x020000E7 | TypeDefIndex: 230
public class TextGradient : UnityEngine.UI.BaseMeshEffect
{
    Type#30102 topColor; // 0x04000277
    Type#30102 bottomColor; // 0x04000278
    Type#30102 leftColor; // 0x04000279
    Type#30102 rightColor; // 0x0400027A
    Type#27738 _curveHorizontal; // 0x0400027B
    Type#18453 vertices; // 0x0400027C
    Type#26851 corners; // 0x0400027D
    public virtual System.Void ModifyMesh(UnityEngine.UI.VertexHelper vh); // 0x060004F8
    public System.Void .ctor(); // 0x060004F9
}

// Token: 0x020000E8 | TypeDefIndex: 231
public class UIOverlayedColorController
{
    Type#44822 OVERLAY_COLOR_RATE_AVALIABLE_STATE; // 0x0400027E
    Type#44822 OVERLAY_COLOR_RATE_UNAVALIABLE_STATE; // 0x0400027F
    Type#38101 _overlayColorRatePropertyName; // 0x04000280
    Type#30099 _availableColor; // 0x04000281
    Type#30099 _unavailableColor; // 0x04000282
    Type#37626 _image; // 0x04000283
    Type#39869 _material; // 0x04000284
    public System.Void .ctor(UnityEngine.UI.Image image, UnityEngine.Color availableColor, UnityEngine.Color unavailableColor); // 0x060004FA
    public System.Void SetAvailableColor(System.Boolean isAvailable); // 0x060004FB
    public System.Void Destroy(); // 0x060004FC
}

// Token: 0x020000E9 | TypeDefIndex: 233
public class WaitUntilCommand : BusinessTour.Command
{
    Type#49441 WaitUntil; // 0x04000285
    public System.Void .ctor(BusinessTour.IContext context, UnityEngine.WaitUntil waitUntil); // 0x060004FD
    protected virtual System.Void OnExecute(Type#26530 args); // 0x060004FE
    private System.Collections.IEnumerator Wait(); // 0x060004FF

    // Token: 0x020000EA | TypeDefIndex: 232
    private sealed class <Wait>d__3 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000286
        Type#41085 <>2__current; // 0x04000287
        Type#49443 <>4__this; // 0x04000288
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000094
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000095
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000500
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000501
        private virtual System.Boolean MoveNext(); // 0x06000502
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000503
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000504
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000505
    }
}

// Token: 0x020000EB | TypeDefIndex: 234
public enum RegionConnectionQuality
{
    Type#38121 value__; // 0x04000289
    Type#43393 Good; // 0x0400028A
    Type#43393 Normal; // 0x0400028B
    Type#43393 Bad; // 0x0400028C
}

// Token: 0x020000EC | TypeDefIndex: 237
public class UISplashDisplayer
{
    Type#48070 _splashView; // 0x0400028D
    Type#37144 _splashConfig; // 0x0400028E
    Type#35488 _couroutines; // 0x0400028F
    Type#28957 _alwaysSkipSplashes; // 0x04000290
    Type#44814 _showTime; // 0x04000291
    Type#49083 _maxSize; // 0x04000292
    Type#44806 _hideTime; // 0x04000293
    Type#27433 _onFinish; // 0x04000294
    public System.Void .ctor(BusinessTour.UISplash splashView, ResourceManagement.IResourceManager resourceManager, BusinessTour.ICoroutineManager coroutineManager, BusinessTour.Config config); // 0x06000506
    public UISplashDisplayer OnFinish(System.Action onFinish); // 0x06000507
    public System.Void Show(); // 0x06000508
    private UnityEngine.Vector2 CalculateSize(UnityEngine.Vector2 imageSize, UnityEngine.Vector2 factor); // 0x06000509
    private System.Collections.IEnumerator ShowSplashes(); // 0x0600050A
    private System.Collections.IEnumerator SkipSplashes(); // 0x0600050B

    // Token: 0x020000ED | TypeDefIndex: 235
    private sealed class <ShowSplashes>d__12 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000295
        Type#41085 <>2__current; // 0x04000296
        Type#48073 <>4__this; // 0x04000297
        Type#38101 <count>5__2; // 0x04000298
        Type#38101 <i>5__3; // 0x04000299
        Type#45256 <splash>5__4; // 0x0400029A
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000096
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000097
        public System.Void .ctor(System.Int32 <>1__state); // 0x0600050C
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600050D
        private virtual System.Boolean MoveNext(); // 0x0600050E
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600050F
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000510
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000511
    }

    // Token: 0x020000EE | TypeDefIndex: 236
    private sealed class <SkipSplashes>d__13 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x0400029B
        Type#41085 <>2__current; // 0x0400029C
        Type#48073 <>4__this; // 0x0400029D
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000098
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000099
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000512
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000513
        private virtual System.Boolean MoveNext(); // 0x06000514
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000515
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000516
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000517
    }
}

// Token: 0x020000EF | TypeDefIndex: 239
public class UIStartCellRollEffect : Type#7484
{
    Type#29177 _acceptButton; // 0x0400029E
    Type#37626 _effectIcon; // 0x0400029F
    Type#43089 _rawEffectIcon; // 0x040002A0
    Type#46461 _effectTitle; // 0x040002A1
    Type#46461 _effectDescription; // 0x040002A2
    public virtual System.Void BindInteractiveUIElements(Type#16579 binder, Type#38122 id); // 0x06000518
    public System.Void SetImage(UnityEngine.Sprite sprite); // 0x06000519
    public System.Void SetTitleRxLocale(BusinessTour.LocaleKey key); // 0x0600051A
    public System.Void SetDescriptionRxLocale(BusinessTour.LocaleKey key); // 0x0600051B
    private System.Void InitRxLocale(BusinessTour.LocaleKey key, UnityEngine.UI.Text text); // 0x0600051C
    public System.Void .ctor(); // 0x0600051D

    // Token: 0x020000F0 | TypeDefIndex: 238
    private sealed class <>c__DisplayClass9_0
    {
        Type#46463 text; // 0x040002A3
        public System.Void .ctor(); // 0x0600051E
        internal System.Void <InitRxLocale>b__0(System.String value); // 0x0600051F
    }
}

// Token: 0x020000F1 | TypeDefIndex: 240
public class AvatarOnBackgroundTableContent : TableContent
{
    Type#47189 <AvatarPlaceholder>k__BackingField; // 0x040002A4
    UnityEngine.Transform AvatarPlaceholder { get; set; } // 0x1700009A
    public UnityEngine.Transform get_AvatarPlaceholder(); // 0x06000520
    private System.Void set_AvatarPlaceholder(UnityEngine.Transform value); // 0x06000521
    public System.Void .ctor(); // 0x06000522
}

// Token: 0x020000F2 | TypeDefIndex: 241
public class ColorsToTapeSprites : Type#21978
{
    public System.Void .ctor(); // 0x06000523
}

// Token: 0x020000F3 | TypeDefIndex: 245
public class ReplacableButton : UnityEngine.UI.Button
{
    Type#37626 _icon; // 0x040002A5
    public System.Void Apply(Info info); // 0x06000524
    public System.Void .ctor(); // 0x06000525

    // Token: 0x020000F4 | TypeDefIndex: 242
    public class InfosDictionary : Type#22003
    {
        public System.Void .ctor(); // 0x06000526
    }

    // Token: 0x020000F5 | TypeDefIndex: 243
    public enum State
    {
        Type#38121 value__; // 0x040002A6
        Type#56398 Block; // 0x040002A7
        Type#56398 Unblock; // 0x040002A8
    }

    // Token: 0x020000F6 | TypeDefIndex: 244
    public struct Info
    {
        Type#45260 _icon; // 0x040002A9
        Type#45330 _spriteState; // 0x040002AA
        Type#43220 _iconRect; // 0x040002AB
        UnityEngine.Sprite Icon { get; } // 0x1700009B
        UnityEngine.UI.SpriteState SpriteState { get; } // 0x1700009C
        UnityEngine.Rect IconRect { get; } // 0x1700009D
        public UnityEngine.Sprite get_Icon(); // 0x06000527
        public UnityEngine.UI.SpriteState get_SpriteState(); // 0x06000528
        public UnityEngine.Rect get_IconRect(); // 0x06000529
    }
}

// Token: 0x020000F7 | TypeDefIndex: 246
public class ResultScreenPlayerView : UnityEngine.MonoBehaviour
{
    Type#37626 _backgroundImage; // 0x040002AC
    Type#30172 _colorsToTapeSprites; // 0x040002AD
    Type#37626 _tapeImage; // 0x040002AE
    Type#46188 _placeText; // 0x040002AF
    Type#47189 _avatarPlaceholder; // 0x040002B0
    Type#46188 _playerName; // 0x040002B1
    Type#46188 _playerWealthText; // 0x040002B2
    Type#46188 _rewardValueText; // 0x040002B3
    Type#29177 _reportButton; // 0x040002B4
    UnityEngine.Transform AvatarPlaceholder { get; } // 0x1700009E
    UnityEngine.UI.Button ReportButton { get; } // 0x1700009F
    public UnityEngine.Transform get_AvatarPlaceholder(); // 0x0600052A
    public UnityEngine.UI.Button get_ReportButton(); // 0x0600052B
    public System.Void SetTapeColor(BusinessTour.PlayerColor playerColor); // 0x0600052C
    public System.Void SetPlaceText(System.Int32 place); // 0x0600052D
    public System.Void SetPlayerName(System.String name); // 0x0600052E
    public System.Void SetWealth(System.UInt32 wealth); // 0x0600052F
    public System.Void SetReward(System.Int32 reward); // 0x06000530
    public System.Void ShowReward(System.Boolean isShow); // 0x06000531
    public System.Void OnReportButton(System.Action callback); // 0x06000532
    public System.Void ShowBackground(System.Boolean isShown); // 0x06000533
    public System.Void .ctor(); // 0x06000534
}

// Token: 0x020000F8 | TypeDefIndex: 248
public class ResultScreenTable : UnityEngine.MonoBehaviour
{
    Type#37626 _winIcon; // 0x040002B5
    Type#33905 _rewardBlock; // 0x040002B6
    Type#46188 _rewardTypeText; // 0x040002B7
    Type#37626 _rewardTypeIcon; // 0x040002B8
    Type#56529 _rewardIcons; // 0x040002B9
    Type#47189 _content; // 0x040002BA
    public System.Void SetRewardType(BusinessTour.AwardType rewardType); // 0x06000535
    public System.Void SetWinIcon(UnityEngine.Sprite icon); // 0x06000536
    public System.Void AddResultRows(Type#12527 rows); // 0x06000537
    public System.Void AddResultRow(UnityEngine.Transform row); // 0x06000538
    public System.Void .ctor(); // 0x06000539
    private System.Void <AddResultRows>b__8_0(UnityEngine.Transform x); // 0x0600053A

    // Token: 0x020000F9 | TypeDefIndex: 247
    public class ResultRewardIcon : Type#21938
    {
        public System.Void .ctor(); // 0x0600053B
    }
}

// Token: 0x020000FA | TypeDefIndex: 249
public class ResultScreenTeamView : UnityEngine.MonoBehaviour
{
    Type#30172 _colorsToTapeSprites; // 0x040002BB
    Type#37626 _tapeImage; // 0x040002BC
    Type#46188 _placeText; // 0x040002BD
    Type#46188 _teamName; // 0x040002BE
    Type#46188 _teamWealthText; // 0x040002BF
    Type#46188 _rewardValueText; // 0x040002C0
    public System.Void SetTeam(BusinessTour.ITeam team); // 0x0600053C
    public System.Void SetPlaceText(System.Int32 place); // 0x0600053D
    public System.Void SetWealth(System.UInt32 wealth); // 0x0600053E
    public System.Void SetReward(System.Int32 reward); // 0x0600053F
    public System.Void ShowReward(System.Boolean isShow); // 0x06000540
    public System.Void .ctor(); // 0x06000541
}

// Token: 0x020000FB | TypeDefIndex: 251
public class Table : UnityEngine.MonoBehaviour
{
    Type#47189 _id; // 0x040002C1
    Type#47189 _player; // 0x040002C2
    Type#47189 _winType; // 0x040002C3
    Type#47189 _result; // 0x040002C4
    Type#47189 _awards; // 0x040002C5
    Type#27037 PrivateTableColumns; // 0x040002C6
    Type#27037 PublicTableColumns; // 0x040002C7
    public UnityEngine.Transform GetColumn(Column column); // 0x06000542
    public System.Void .ctor(); // 0x06000543
    private static System.Void .cctor(); // 0x06000544

    // Token: 0x020000FC | TypeDefIndex: 250
    public enum Column
    {
        Type#38121 value__; // 0x040002C8
        Type#57544 Id; // 0x040002C9
        Type#57544 Player; // 0x040002CA
        Type#57544 Result; // 0x040002CB
        Type#57544 Award; // 0x040002CC
        Type#57544 WinType; // 0x040002CD
    }
}

// Token: 0x020000FD | TypeDefIndex: 253
public class TableContent : UnityEngine.MonoBehaviour
{
    Type#38124 PLATFORM_ICON_OFFSET; // 0x040002CE
    Type#46461 _textContent; // 0x040002CF
    Type#37626 _imageContent; // 0x040002D0
    Type#37626 _background; // 0x040002D1
    Type#37626 _delimeter; // 0x040002D2
    Type#30531 _platformIconsHolder; // 0x040002D3
    Type#29177 _reportPlayerBtn; // 0x040002D4
    Type#43561 _replacableButton; // 0x040002D5
    Type#56396 _infos; // 0x040002D6
    Type#43904 _runningText; // 0x040002D7
    Navigation.NavigationElement ReplacableButtonNavElement { get; } // 0x170000A0
    Navigation.NavigationElement ReportButtonNavElement { get; } // 0x170000A1
    public Navigation.NavigationElement get_ReplacableButtonNavElement(); // 0x06000545
    public Navigation.NavigationElement get_ReportButtonNavElement(); // 0x06000546
    private System.Void Awake(); // 0x06000547
    public System.Void SetTextByRxLocale(BusinessTour.IRxLocale locale); // 0x06000548
    public System.Void SetText(System.String text); // 0x06000549
    public System.Void SetSprite(UnityEngine.Sprite item); // 0x0600054A
    public System.Void EnableDelimeter(System.Boolean enable); // 0x0600054B
    public System.Void SetTextColor(UnityEngine.Color color); // 0x0600054C
    public System.Void SetBGColor(UnityEngine.Color color); // 0x0600054D
    public System.Void SetDelimeterColor(UnityEngine.Color color); // 0x0600054E
    public System.Void SetPlatformIcon(UnityEngine.RuntimePlatform platform); // 0x0600054F
    public System.Void BindReportButton(Type#23219 onClick); // 0x06000550
    public System.Void BindReplacableButton(UnityEngine.Events.UnityAction onClick); // 0x06000551
    private System.Void BindButton(UnityEngine.UI.Button button, UnityEngine.Events.UnityAction onClick); // 0x06000552
    public System.Void SetButtonsActive(System.Boolean isActive); // 0x06000553
    public System.Void ShowButtons(System.Boolean isShow); // 0x06000554
    public System.Void SetReplacableButtonState(State state); // 0x06000555
    public System.Void Refresh(); // 0x06000556
    public System.Void .ctor(); // 0x06000557

    // Token: 0x020000FE | TypeDefIndex: 252
    private sealed class <>c__DisplayClass23_0
    {
        Type#23220 onClick; // 0x040002D8
        Type#46247 <>4__this; // 0x040002D9
        public System.Void .ctor(); // 0x06000558
        internal System.Void <BindReportButton>b__0(); // 0x06000559
    }
}

// Token: 0x020000FF | TypeDefIndex: 255
public class TableContentAvatarAndPlace : TableContent
{
    Type#57547 _colorsToTapeSprites; // 0x040002DA
    Type#37626 _tapeImage; // 0x040002DB
    Type#46590 _placeText; // 0x040002DC
    Type#47189 <AvatarPlaceholder>k__BackingField; // 0x040002DD
    UnityEngine.Transform AvatarPlaceholder { get; set; } // 0x170000A2
    public UnityEngine.Transform get_AvatarPlaceholder(); // 0x0600055A
    private System.Void set_AvatarPlaceholder(UnityEngine.Transform value); // 0x0600055B
    public System.Void SetTapeColor(BusinessTour.PlayerColor playerColor); // 0x0600055C
    public System.Void SetPlaceText(System.Int32 place); // 0x0600055D
    public System.Void .ctor(); // 0x0600055E

    // Token: 0x02000100 | TypeDefIndex: 254
    public class ColorsToTapeSprites : Type#21978
    {
        public System.Void .ctor(); // 0x0600055F
    }
}

// Token: 0x02000101 | TypeDefIndex: 256
public class CharacterContainerView : UnityEngine.MonoBehaviour
{
    Type#43089 _avatar; // 0x040002DE
    Type#37626 _avatarBorder; // 0x040002DF
    Type#46461 _nickname; // 0x040002E0
    Type#47189 _parentIcon; // 0x040002E1
    Type#29177 _nextButton; // 0x040002E2
    Type#29177 _prevButton; // 0x040002E3
    Type#38101 _currSelectedChar; // 0x040002E4
    Type#17871 _charsInContainer; // 0x040002E5
    UnityEngine.UI.Button NextButton { get; } // 0x170000A3
    UnityEngine.UI.Button PrevButton { get; } // 0x170000A4
    public UnityEngine.UI.Button get_NextButton(); // 0x06000560
    public UnityEngine.UI.Button get_PrevButton(); // 0x06000561
    public System.Void SetAvatar(UnityEngine.Texture2D item); // 0x06000562
    public System.Void SetAvatarBorder(UnityEngine.Sprite item); // 0x06000563
    public System.Void SetNickname(System.String item); // 0x06000564
    public System.Void AddChar(UnityEngine.GameObject item); // 0x06000565
    public System.Void SetIcon(System.Int32 number); // 0x06000566
    public System.Void .ctor(); // 0x06000567
}

// Token: 0x02000102 | TypeDefIndex: 257
public static class DontDestoryOnLoadManager
{
    Type#18122 _objects; // 0x040002E6
    Type#12490 DontDestroys { get; } // 0x170000A5
    public static Type#12490 get_DontDestroys(); // 0x06000568
    public static System.Void DestroyAll(); // 0x06000569
    public static System.Void DontDestroyOnLoad(UnityEngine.Object target); // 0x0600056A
    private static System.Void .cctor(); // 0x0600056B
}

// Token: 0x02000103 | TypeDefIndex: 259
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
    private static MonoScriptData Get(); // 0x0600056C
    public System.Void .ctor(); // 0x0600056D

    // Token: 0x02000104 | TypeDefIndex: 258
    private struct MonoScriptData
    {
        Type#25970 FilePathsData; // 0x040002E7
        Type#25970 TypesData; // 0x040002E8
        Type#38105 TotalTypes; // 0x040002E9
        Type#38105 TotalFiles; // 0x040002EA
        Type#28953 IsEditorOnly; // 0x040002EB
    }
}

// Token: 0x020015E9 | TypeDefIndex: 5622
internal sealed class <PrivateImplementationDetails>
{
    Type#50567 0399477BB73D4720F56785509D5B8555C85DFDC869DAD05A11F093C6D7F3D846; // 0x0400458B
    Type#50543 13BA99FB374DE24EB2656ACE253C54E2DA7EBAEDA4DD3DAB04852553EAF91EF6; // 0x0400458C
    Type#50545 168A802D5149EF4DCF86752E588ECEE8C3D853455914AB3446460A7E786B04E1; // 0x0400458D
    Type#50559 2F8AB27C794DB6AFCC4F795F819F1D1C0D90FE357D0584CB0C38710838013AA5; // 0x0400458E
    Type#50563 4604FE57A895837058497526E671C041E16CA431D8C8E37A1CF5794965941172; // 0x0400458F
    Type#50559 5271CD636451FF809DBF4FEFAFDF6256A9D6DE9AAB898594763168674B72C75D; // 0x04004590
    Type#50565 63FB03EC5573BBD8A623D41B6D89D06A339E103AB10FEED91A1DD4155A157C4B; // 0x04004591
    Type#50559 7712F30D902A66E2BF63A8A5A0087D0D1060078C101ACCCD0D70FA11C00AC4D5; // 0x04004592
    Type#50561 B39E29D58924317BADC634DB93B56B789955C13E54A1CCAFEA81E3B4C4500848; // 0x04004593
    Type#50551 BAED642339816AFFB3FE8719792D0E4CE82F12DB72B7373D244EAA65445800FE; // 0x04004594
    Type#50555 BE3295CFBF67C18AFE8BA1BF3AF5F097E835A9DC9BDFB65060A6867DA992C35E; // 0x04004595
    Type#50553 C66A4071927B90470972ED1691D37B88B12177B67E14A3212BBA5B80F0541D77; // 0x04004596
    Type#50549 C9D8337839E8FED6AF79F07A6A08F7467E30EECB7FEF32DDB5648981FD4B050C; // 0x04004597
    Type#50551 D0A4B2C7FBA5EA65CA29C4E7710514BD9A7914482DE86128F44AFBD942B03A50; // 0x04004598
    Type#50557 DB7B636CD75C2D8C4A6098BD2CDE8418D05ED27E7953CFA028D44FCE5E0C665D; // 0x04004599
    Type#50555 DF1A5F1E74B7A57B490376B882022720EFEE2CC39C887BE7769BB05A456ACDAB; // 0x0400459A
    Type#50569 E0E28BAAF1040FE8912E05392074AC7C50197323CDC6444E0B20D9A0BFD4BAA6; // 0x0400459B
    Type#50563 E8E6013856D199B70A4BCF85D8CE19A1C43799B6B21133E9FB4D0D9FFA2B8142; // 0x0400459C
    Type#50551 EC7943C12B4E0D38ED96EA549480B2EA96EFCB52784C478FA047D13339007660; // 0x0400459D
    Type#50551 F239810D17032E35383496434C64894FFE055A198BA7CFB907D73BAF26A70F0C; // 0x0400459E
    Type#50547 F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D; // 0x0400459F

    // Token: 0x020015EA | TypeDefIndex: 5608
    private struct __StaticArrayInitTypeSize=6
    {
    }

    // Token: 0x020015EB | TypeDefIndex: 5609
    private struct __StaticArrayInitTypeSize=12
    {
    }

    // Token: 0x020015EC | TypeDefIndex: 5610
    private struct __StaticArrayInitTypeSize=14
    {
    }

    // Token: 0x020015ED | TypeDefIndex: 5611
    private struct __StaticArrayInitTypeSize=16
    {
    }

    // Token: 0x020015EE | TypeDefIndex: 5612
    private struct __StaticArrayInitTypeSize=20
    {
    }

    // Token: 0x020015EF | TypeDefIndex: 5613
    private struct __StaticArrayInitTypeSize=24
    {
    }

    // Token: 0x020015F0 | TypeDefIndex: 5614
    private struct __StaticArrayInitTypeSize=28
    {
    }

    // Token: 0x020015F1 | TypeDefIndex: 5615
    private struct __StaticArrayInitTypeSize=32
    {
    }

    // Token: 0x020015F2 | TypeDefIndex: 5616
    private struct __StaticArrayInitTypeSize=48
    {
    }

    // Token: 0x020015F3 | TypeDefIndex: 5617
    private struct __StaticArrayInitTypeSize=92
    {
    }

    // Token: 0x020015F4 | TypeDefIndex: 5618
    private struct __StaticArrayInitTypeSize=128
    {
    }

    // Token: 0x020015F5 | TypeDefIndex: 5619
    private struct __StaticArrayInitTypeSize=256
    {
    }

    // Token: 0x020015F6 | TypeDefIndex: 5620
    private struct __StaticArrayInitTypeSize=141478
    {
    }

    // Token: 0x020015F7 | TypeDefIndex: 5621
    private struct __StaticArrayInitTypeSize=184969
    {
    }
}
