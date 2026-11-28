// Assembly: Assembly-CSharp.dll

namespace ExternalJson
{
    // Token: 0x020003C6 | TypeDefIndex: 965
    public enum NullValueHandling
    {
        Type#38121 value__; // 0x0400097A
        Type#40969 Include; // 0x0400097B
        Type#40969 Ignore; // 0x0400097C
    }

    // Token: 0x020003C7 | TypeDefIndex: 966
    public class JsonProperty : System.Attribute
    {
        Type#45727 PropertyName; // 0x0400097D
        Type#40968 NullValueHandling; // 0x0400097E
        public System.Void .ctor(); // 0x06001238
    }

    // Token: 0x020003C8 | TypeDefIndex: 967
    public class JsonArray : Type#18114
    {
        public System.Void .ctor(); // 0x06001239
        public System.Void .ctor(System.Int32 capacity); // 0x0600123A
        public virtual System.String ToString(); // 0x0600123B
    }

    // Token: 0x020003C9 | TypeDefIndex: 968
    public class JsonObject : Type#11785, Type#11353, Type#12287, System.Collections.IEnumerable
    {
        Type#38124 DICTIONARY_DEFAULT_SIZE; // 0x0400097F
        Type#8463 _members; // 0x04000980
        System.Object Item { get; } // 0x170001A4
        Type#11397 Keys { get; } // 0x170001A5
        Type#11394 Values { get; } // 0x170001A6
        System.Object Item { get; set; } // 0x170001A7
        System.Int32 Count { get; } // 0x170001A8
        System.Boolean IsReadOnly { get; } // 0x170001A9
        public System.Void .ctor(); // 0x0600123C
        public System.Void .ctor(Type#13006 comparer); // 0x0600123D
        public System.Object get_Item(System.Int32 index); // 0x0600123E
        internal static System.Object GetAtIndex(Type#11785 obj, System.Int32 index); // 0x0600123F
        public virtual System.Void Add(System.String key, System.Object value); // 0x06001240
        public virtual System.Boolean ContainsKey(System.String key); // 0x06001241
        public virtual Type#11397 get_Keys(); // 0x06001242
        public virtual System.Boolean Remove(System.String key); // 0x06001243
        public virtual System.Boolean TryGetValue(System.String key, Type#24743 value); // 0x06001244
        public virtual Type#11394 get_Values(); // 0x06001245
        public virtual System.Object get_Item(System.String key); // 0x06001246
        public virtual System.Void set_Item(System.String key, System.Object value); // 0x06001247
        public virtual System.Void Add(Type#17287 item); // 0x06001248
        public virtual System.Void Clear(); // 0x06001249
        public virtual System.Boolean Contains(Type#17287 item); // 0x0600124A
        public virtual System.Void CopyTo(Type#25812 array, System.Int32 arrayIndex); // 0x0600124B
        public virtual System.Int32 get_Count(); // 0x0600124C
        public virtual System.Boolean get_IsReadOnly(); // 0x0600124D
        public virtual System.Boolean Remove(Type#17287 item); // 0x0600124E
        public virtual Type#12772 GetEnumerator(); // 0x0600124F
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06001250
        public virtual System.String ToString(); // 0x06001251
    }

    // Token: 0x020003CA | TypeDefIndex: 971
    public static class ExternalSimpleJson
    {
        Type#9485 DeserializeError; // 0x04000981
        Type#38124 BUILDER_INIT; // 0x04000982
        Type#26015 EscapeTable; // 0x04000983
        Type#26015 EscapeCharacters; // 0x04000984
        Type#18438 NumberTypes; // 0x04000985
        Type#45755 _serializeObjectBuilder; // 0x04000986
        Type#45755 _parseStringBuilder; // 0x04000987
        Type#36172 _currentJsonSerializerStrategy; // 0x04000988
        Type#42334 _pocoJsonSerializerStrategy; // 0x04000989
        ExternalJson.IJsonSerializerStrategy CurrentJsonSerializerStrategy { get; set; } // 0x170001AA
        ExternalJson.PocoJsonSerializerStrategy PocoJsonSerializerStrategy { get; } // 0x170001AB
        event Type#9483 DeserializeError; // 0x14000034
        public static System.Void add_DeserializeError(Type#9483 value); // 0x06001252
        public static System.Void remove_DeserializeError(Type#9483 value); // 0x06001253
        private static System.Void .cctor(); // 0x06001254
        public static System.Object DeserializeObject(System.String json); // 0x06001255
        public static System.Boolean TryDeserializeObject(System.String json, Type#24743 obj); // 0x06001256
        public static System.Object DeserializeObject(System.String json, System.Type type, Type#36173 jsonSerializerStrategy); // 0x06001257
        public static Type#521 DeserializeObject(System.String json, Type#36173 jsonSerializerStrategy); // 0x06001258
        public static System.String SerializeObject(System.Object json, Type#36173 jsonSerializerStrategy); // 0x06001259
        public static System.String EscapeToJavascriptString(System.String jsonString); // 0x0600125A
        private static Type#11785 ParseObject(System.String json, Type#24656 index, Type#24473 success); // 0x0600125B
        private static ExternalJson.JsonArray ParseArray(System.String json, Type#24656 index, Type#24473 success); // 0x0600125C
        private static System.Object ParseValue(System.String json, Type#24656 index, Type#24473 success); // 0x0600125D
        private static System.String ParseString(System.String json, Type#24656 index, Type#24473 success); // 0x0600125E
        private static System.String ConvertFromUtf32(System.Int32 utf32); // 0x0600125F
        private static System.Object ParseNumber(System.String json, Type#24656 index, Type#24473 success); // 0x06001260
        private static System.Int32 GetLastIndexOfNumber(System.String json, System.Int32 index); // 0x06001261
        private static System.Void EatWhitespace(System.String json, Type#24656 index); // 0x06001262
        private static TokenType LookAhead(System.String json, System.Int32 index); // 0x06001263
        private static TokenType NextToken(System.String json, Type#24656 index); // 0x06001264
        private static System.Boolean SerializeValue(ExternalJson.IJsonSerializerStrategy jsonSerializerStrategy, System.Object value, System.Text.StringBuilder builder); // 0x06001265
        private static System.Boolean SerializeObject(ExternalJson.IJsonSerializerStrategy jsonSerializerStrategy, System.Collections.IEnumerable keys, System.Collections.IEnumerable values, System.Text.StringBuilder builder); // 0x06001266
        private static System.Boolean SerializeArray(ExternalJson.IJsonSerializerStrategy jsonSerializerStrategy, System.Collections.IEnumerable anArray, System.Text.StringBuilder builder); // 0x06001267
        private static System.Boolean SerializeString(System.String aString, System.Text.StringBuilder builder); // 0x06001268
        private static System.Boolean SerializeNumber(System.Object number, System.Text.StringBuilder builder); // 0x06001269
        private static System.Boolean IsNumeric(System.Object value); // 0x0600126A
        public static ExternalJson.IJsonSerializerStrategy get_CurrentJsonSerializerStrategy(); // 0x0600126B
        public static System.Void set_CurrentJsonSerializerStrategy(ExternalJson.IJsonSerializerStrategy value); // 0x0600126C
        public static ExternalJson.PocoJsonSerializerStrategy get_PocoJsonSerializerStrategy(); // 0x0600126D

        // Token: 0x020003CB | TypeDefIndex: 969
        private enum TokenType
        {
            Type#29253 value__; // 0x0400098A
            Type#53033 NONE; // 0x0400098B
            Type#53033 CURLY_OPEN; // 0x0400098C
            Type#53033 CURLY_CLOSE; // 0x0400098D
            Type#53033 SQUARED_OPEN; // 0x0400098E
            Type#53033 SQUARED_CLOSE; // 0x0400098F
            Type#53033 COLON; // 0x04000990
            Type#53033 COMMA; // 0x04000991
            Type#53033 STRING; // 0x04000992
            Type#53033 NUMBER; // 0x04000993
            Type#53033 TRUE; // 0x04000994
            Type#53033 FALSE; // 0x04000995
            Type#53033 NULL; // 0x04000996
        }

        // Token: 0x020003CC | TypeDefIndex: 970
        private sealed class <>c
        {
            Type#53031 <>9; // 0x04000997
            private static System.Void .cctor(); // 0x0600126E
            public System.Void .ctor(); // 0x0600126F
            internal System.Void <.cctor>b__10_0(System.Object <p0>, System.String <p1>); // 0x06001270
        }
    }

    // Token: 0x020003CD | TypeDefIndex: 972
    public interface IJsonSerializerStrategy
    {
        System.Boolean TrySerializeNonPrimitiveObject(System.Object input, Type#24743 output); // 0x06001271
        System.Object DeserializeObject(System.Object value, System.Type type); // 0x06001272
    }

    // Token: 0x020003CE | TypeDefIndex: 973
    public class PocoJsonSerializerStrategy : ExternalJson.IJsonSerializerStrategy
    {
        Type#11817 ConstructorCache; // 0x04000998
        Type#11811 GetCache; // 0x04000999
        Type#11813 SetCache; // 0x0400099A
        Type#26800 EmptyTypes; // 0x0400099B
        Type#26800 ArrayConstructorParameterTypes; // 0x0400099C
        Type#26715 Iso8601Format; // 0x0400099D
        public System.Void .ctor(); // 0x06001273
        protected virtual System.String MapClrMemberNameToJsonFieldName(System.Reflection.MemberInfo memberInfo); // 0x06001274
        protected virtual System.Void MapClrMemberNameToJsonFieldName(System.Reflection.MemberInfo memberInfo, Type#24856 jsonName, Type#24676 jsonProp); // 0x06001275
        internal virtual ConstructorDelegate ContructorDelegateFactory(System.Type key); // 0x06001276
        internal virtual Type#11744 GetterValueFactory(System.Type type); // 0x06001277
        internal virtual Type#11763 SetterValueFactory(System.Type type); // 0x06001278
        public virtual System.Boolean TrySerializeNonPrimitiveObject(System.Object input, Type#24743 output); // 0x06001279
        public virtual System.Object DeserializeObject(System.Object value, System.Type type); // 0x0600127A
        protected virtual System.Object SerializeEnum(System.Enum p); // 0x0600127B
        protected virtual System.Boolean TrySerializeKnownTypes(System.Object input, Type#24743 output); // 0x0600127C
        protected virtual System.Boolean TrySerializeUnknownTypes(System.Object input, Type#24743 output); // 0x0600127D
        private static System.Void .cctor(); // 0x0600127E
    }

    // Token: 0x020003CF | TypeDefIndex: 984
    internal class ReflectionUtils
    {
        Type#26528 EmptyObjects; // 0x0400099E
        Type#26523 _1ObjArray; // 0x0400099F
        public static System.Type GetTypeInfo(System.Type type); // 0x0600127F
        public static System.Attribute GetAttribute(System.Reflection.MemberInfo info, System.Type type); // 0x06001280
        public static System.Type GetGenericListElementType(System.Type type); // 0x06001281
        public static System.Attribute GetAttribute(System.Type objectType, System.Type attributeType); // 0x06001282
        public static Type#26792 GetGenericTypeArguments(System.Type type); // 0x06001283
        public static System.Boolean IsTypeGeneric(System.Type type); // 0x06001284
        public static System.Boolean IsTypeGenericeCollectionInterface(System.Type type); // 0x06001285
        public static System.Boolean IsAssignableFrom(System.Type type1, System.Type type2); // 0x06001286
        public static System.Boolean IsTypeDictionary(System.Type type); // 0x06001287
        public static System.Boolean IsNullableType(System.Type type); // 0x06001288
        public static System.Object ToNullableType(System.Object obj, System.Type nullableType); // 0x06001289
        public static System.Boolean IsValueType(System.Type type); // 0x0600128A
        public static Type#12361 GetConstructors(System.Type type); // 0x0600128B
        public static System.Reflection.ConstructorInfo GetConstructorInfo(System.Type type, Type#26792 argsType); // 0x0600128C
        public static Type#12501 GetProperties(System.Type type); // 0x0600128D
        public static Type#12377 GetFields(System.Type type); // 0x0600128E
        public static System.Reflection.MethodInfo GetGetterMethodInfo(System.Reflection.PropertyInfo propertyInfo); // 0x0600128F
        public static System.Reflection.MethodInfo GetSetterMethodInfo(System.Reflection.PropertyInfo propertyInfo); // 0x06001290
        public static ConstructorDelegate GetContructor(System.Reflection.ConstructorInfo constructorInfo); // 0x06001291
        public static ConstructorDelegate GetContructor(System.Type type, Type#26792 argsType); // 0x06001292
        public static ConstructorDelegate GetConstructorByReflection(System.Reflection.ConstructorInfo constructorInfo); // 0x06001293
        public static ConstructorDelegate GetConstructorByReflection(System.Type type, Type#26792 argsType); // 0x06001294
        public static GetDelegate GetGetMethod(System.Reflection.PropertyInfo propertyInfo); // 0x06001295
        public static GetDelegate GetGetMethod(System.Reflection.FieldInfo fieldInfo); // 0x06001296
        public static GetDelegate GetGetMethodByReflection(System.Reflection.PropertyInfo propertyInfo); // 0x06001297
        public static GetDelegate GetGetMethodByReflection(System.Reflection.FieldInfo fieldInfo); // 0x06001298
        public static SetDelegate GetSetMethod(System.Reflection.PropertyInfo propertyInfo); // 0x06001299
        public static SetDelegate GetSetMethod(System.Reflection.FieldInfo fieldInfo); // 0x0600129A
        public static SetDelegate GetSetMethodByReflection(System.Reflection.PropertyInfo propertyInfo); // 0x0600129B
        public static SetDelegate GetSetMethodByReflection(System.Reflection.FieldInfo fieldInfo); // 0x0600129C
        public System.Void .ctor(); // 0x0600129D
        private static System.Void .cctor(); // 0x0600129E

        // Token: 0x020003D0 | TypeDefIndex: 974
        public sealed class GetDelegate : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x0600129F
            public virtual System.Object Invoke(System.Object source); // 0x060012A0
            public virtual System.IAsyncResult BeginInvoke(System.Object source, System.AsyncCallback callback, System.Object object); // 0x060012A1
            public virtual System.Object EndInvoke(System.IAsyncResult result); // 0x060012A2
        }

        // Token: 0x020003D1 | TypeDefIndex: 975
        public sealed class SetDelegate : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x060012A3
            public virtual System.Void Invoke(System.Object source, System.Object value); // 0x060012A4
            public virtual System.IAsyncResult BeginInvoke(System.Object source, System.Object value, System.AsyncCallback callback, System.Object object); // 0x060012A5
            public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x060012A6
        }

        // Token: 0x020003D2 | TypeDefIndex: 976
        public sealed class ConstructorDelegate : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x060012A7
            public virtual System.Object Invoke(Type#26517 args); // 0x060012A8
            public virtual System.IAsyncResult BeginInvoke(Type#26517 args, System.AsyncCallback callback, System.Object object); // 0x060012A9
            public virtual System.Object EndInvoke(System.IAsyncResult result); // 0x060012AA
        }

        // Token: 0x020003D3 | TypeDefIndex: 977
        public sealed class ThreadSafeDictionaryValueFactory`2 : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x060012AB
            public virtual Type#4498 Invoke(Type#3363 key); // 0x060012AC
            public virtual System.IAsyncResult BeginInvoke(Type#3363 key, System.AsyncCallback callback, System.Object object); // 0x060012AD
            public virtual Type#4498 EndInvoke(System.IAsyncResult result); // 0x060012AE
        }

        // Token: 0x020003D4 | TypeDefIndex: 978
        public sealed class ThreadSafeDictionary`2 : Type#11692, Type#11314, Type#12240, System.Collections.IEnumerable
        {
            Type#41090 _lock; // 0x040009A0
            Type#22748 _valueFactory; // 0x040009A1
            Type#8039 _dictionary; // 0x040009A2
            Type#11267 Keys { get; } // 0x170001AC
            Type#11296 Values { get; } // 0x170001AD
            Type#4499 Item { get; set; } // 0x170001AE
            System.Int32 Count { get; } // 0x170001AF
            System.Boolean IsReadOnly { get; } // 0x170001B0
            public System.Void .ctor(Type#22747 valueFactory); // 0x060012AF
            private Type#4499 Get(Type#3364 key); // 0x060012B0
            private Type#4499 AddValue(Type#3364 key); // 0x060012B1
            public virtual System.Void Add(Type#3364 key, Type#4499 value); // 0x060012B2
            public virtual System.Boolean ContainsKey(Type#3364 key); // 0x060012B3
            public virtual Type#11267 get_Keys(); // 0x060012B4
            public virtual System.Boolean Remove(Type#3364 key); // 0x060012B5
            public virtual System.Boolean TryGetValue(Type#3364 key, Type#24212 value); // 0x060012B6
            public virtual Type#11296 get_Values(); // 0x060012B7
            public virtual Type#4499 get_Item(Type#3364 key); // 0x060012B8
            public virtual System.Void set_Item(Type#3364 key, Type#4499 value); // 0x060012B9
            public virtual System.Void Add(Type#17011 item); // 0x060012BA
            public virtual System.Void Clear(); // 0x060012BB
            public virtual System.Boolean Contains(Type#17011 item); // 0x060012BC
            public virtual System.Void CopyTo(Type#25804 array, System.Int32 arrayIndex); // 0x060012BD
            public virtual System.Int32 get_Count(); // 0x060012BE
            public virtual System.Boolean get_IsReadOnly(); // 0x060012BF
            public virtual System.Boolean Remove(Type#17011 item); // 0x060012C0
            public virtual Type#12753 GetEnumerator(); // 0x060012C1
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060012C2
        }

        // Token: 0x020003D5 | TypeDefIndex: 979
        private sealed class <>c__DisplayClass26_0
        {
            Type#30562 constructorInfo; // 0x040009A3
            public System.Void .ctor(); // 0x060012C3
            internal System.Object <GetConstructorByReflection>b__0(Type#26517 args); // 0x060012C4
        }

        // Token: 0x020003D6 | TypeDefIndex: 980
        private sealed class <>c__DisplayClass30_0
        {
            Type#40110 methodInfo; // 0x040009A4
            public System.Void .ctor(); // 0x060012C5
            internal System.Object <GetGetMethodByReflection>b__0(System.Object source); // 0x060012C6
        }

        // Token: 0x020003D7 | TypeDefIndex: 981
        private sealed class <>c__DisplayClass31_0
        {
            Type#33110 fieldInfo; // 0x040009A5
            public System.Void .ctor(); // 0x060012C7
            internal System.Object <GetGetMethodByReflection>b__0(System.Object source); // 0x060012C8
        }

        // Token: 0x020003D8 | TypeDefIndex: 982
        private sealed class <>c__DisplayClass34_0
        {
            Type#40110 methodInfo; // 0x040009A6
            public System.Void .ctor(); // 0x060012C9
            internal System.Void <GetSetMethodByReflection>b__0(System.Object source, System.Object value); // 0x060012CA
        }

        // Token: 0x020003D9 | TypeDefIndex: 983
        private sealed class <>c__DisplayClass35_0
        {
            Type#33110 fieldInfo; // 0x040009A7
            public System.Void .ctor(); // 0x060012CB
            internal System.Void <GetSetMethodByReflection>b__0(System.Object source, System.Object value); // 0x060012CC
        }
    }

}