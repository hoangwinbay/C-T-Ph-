// Assembly: Assembly-CSharp.dll

namespace MessagePack
{
    // Token: 0x020001A0 | TypeDefIndex: 415
    public class MessagePackObjectAttribute : System.Attribute
    {
        Type#28949 <KeyAsPropertyName>k__BackingField; // 0x040005BD
        System.Boolean KeyAsPropertyName { get; set; } // 0x17000129
        public System.Boolean get_KeyAsPropertyName(); // 0x06000973
        private System.Void set_KeyAsPropertyName(System.Boolean value); // 0x06000974
        public System.Void .ctor(Type#28971 keyAsPropertyName); // 0x06000975
    }

    // Token: 0x020001A1 | TypeDefIndex: 416
    public class KeyAttribute : System.Attribute
    {
        Type#19132 <IntKey>k__BackingField; // 0x040005BE
        Type#45723 <StringKey>k__BackingField; // 0x040005BF
        Type#19131 IntKey { get; set; } // 0x1700012A
        System.String StringKey { get; set; } // 0x1700012B
        public Type#19131 get_IntKey(); // 0x06000976
        private System.Void set_IntKey(Type#19131 value); // 0x06000977
        public System.String get_StringKey(); // 0x06000978
        private System.Void set_StringKey(System.String value); // 0x06000979
        public System.Void .ctor(System.Int32 x); // 0x0600097A
        public System.Void .ctor(System.String x); // 0x0600097B
    }

    // Token: 0x020001A2 | TypeDefIndex: 417
    public class IgnoreMemberAttribute : System.Attribute
    {
        public System.Void .ctor(); // 0x0600097C
    }

    // Token: 0x020001A3 | TypeDefIndex: 418
    public class UnionAttribute : System.Attribute
    {
        Type#38101 <Key>k__BackingField; // 0x040005C0
        Type#47432 <SubType>k__BackingField; // 0x040005C1
        System.Int32 Key { get; set; } // 0x1700012C
        System.Type SubType { get; set; } // 0x1700012D
        public System.Int32 get_Key(); // 0x0600097D
        private System.Void set_Key(System.Int32 value); // 0x0600097E
        public System.Type get_SubType(); // 0x0600097F
        private System.Void set_SubType(System.Type value); // 0x06000980
        public System.Void .ctor(System.Int32 key, System.Type subType); // 0x06000981
    }

    // Token: 0x020001A4 | TypeDefIndex: 419
    public class SerializationConstructorAttribute : System.Attribute
    {
        public System.Void .ctor(); // 0x06000982
    }

    // Token: 0x020001A5 | TypeDefIndex: 420
    public class MessagePackFormatterAttribute : System.Attribute
    {
        Type#47432 <FormatterType>k__BackingField; // 0x040005C2
        Type#26518 <Arguments>k__BackingField; // 0x040005C3
        System.Type FormatterType { get; set; } // 0x1700012E
        Type#26517 Arguments { get; set; } // 0x1700012F
        public System.Type get_FormatterType(); // 0x06000983
        private System.Void set_FormatterType(System.Type value); // 0x06000984
        public Type#26517 get_Arguments(); // 0x06000985
        private System.Void set_Arguments(Type#26517 value); // 0x06000986
        public System.Void .ctor(System.Type formatterType); // 0x06000987
        public System.Void .ctor(System.Type formatterType, Type#26517 arguments); // 0x06000988
    }

    // Token: 0x020001A6 | TypeDefIndex: 421
    internal struct Float32Bits
    {
        Type#44816 Value; // 0x040005C4
        Type#29250 Byte0; // 0x040005C5
        Type#29250 Byte1; // 0x040005C6
        Type#29250 Byte2; // 0x040005C7
        Type#29250 Byte3; // 0x040005C8
        public System.Void .ctor(System.Single value); // 0x06000989
        public System.Void .ctor(Type#25965 bigEndianBytes, System.Int32 offset); // 0x0600098A
    }

    // Token: 0x020001A7 | TypeDefIndex: 422
    internal struct Float64Bits
    {
        Type#32034 Value; // 0x040005C9
        Type#29250 Byte0; // 0x040005CA
        Type#29250 Byte1; // 0x040005CB
        Type#29250 Byte2; // 0x040005CC
        Type#29250 Byte3; // 0x040005CD
        Type#29250 Byte4; // 0x040005CE
        Type#29250 Byte5; // 0x040005CF
        Type#29250 Byte6; // 0x040005D0
        Type#29250 Byte7; // 0x040005D1
        public System.Void .ctor(System.Double value); // 0x0600098B
        public System.Void .ctor(Type#25965 bigEndianBytes, System.Int32 offset); // 0x0600098C
    }

    // Token: 0x020001A8 | TypeDefIndex: 423
    public interface IFormatterResolver
    {
        Type#13807 GetFormatter(); // 0x0600098D
    }

    // Token: 0x020001A9 | TypeDefIndex: 424
    public static class FormatterResolverExtensions
    {
        public static Type#13805 GetFormatterWithVerify(MessagePack.IFormatterResolver resolver); // 0x0600098E
        public static System.Object GetFormatterDynamic(MessagePack.IFormatterResolver resolver, System.Type type); // 0x0600098F
    }

    // Token: 0x020001AA | TypeDefIndex: 425
    public class FormatterNotRegisteredException : System.Exception
    {
        public System.Void .ctor(System.String message); // 0x06000990
    }

    // Token: 0x020001AB | TypeDefIndex: 426
    public interface IMessagePackSerializationCallbackReceiver
    {
        System.Void OnBeforeSerialize(); // 0x06000991
        System.Void OnAfterDeserialize(); // 0x06000992
    }

    // Token: 0x020001AC | TypeDefIndex: 427
    internal enum TinyJsonToken
    {
        Type#38121 value__; // 0x040005D2
        Type#46937 None; // 0x040005D3
        Type#46937 StartObject; // 0x040005D4
        Type#46937 EndObject; // 0x040005D5
        Type#46937 StartArray; // 0x040005D6
        Type#46937 EndArray; // 0x040005D7
        Type#46937 Number; // 0x040005D8
        Type#46937 String; // 0x040005D9
        Type#46937 True; // 0x040005DA
        Type#46937 False; // 0x040005DB
        Type#46937 Null; // 0x040005DC
    }

    // Token: 0x020001AD | TypeDefIndex: 428
    internal enum ValueType
    {
        Type#29253 value__; // 0x040005DD
        Type#49050 Null; // 0x040005DE
        Type#49050 True; // 0x040005DF
        Type#49050 False; // 0x040005E0
        Type#49050 Double; // 0x040005E1
        Type#49050 Long; // 0x040005E2
        Type#49050 ULong; // 0x040005E3
        Type#49050 Decimal; // 0x040005E4
        Type#49050 String; // 0x040005E5
    }

    // Token: 0x020001AE | TypeDefIndex: 429
    internal class TinyJsonException : System.Exception
    {
        public System.Void .ctor(System.String message); // 0x06000993
    }

    // Token: 0x020001AF | TypeDefIndex: 430
    internal class TinyJsonReader : System.IDisposable
    {
        Type#46628 reader; // 0x040005E6
        Type#28957 disposeInnerReader; // 0x040005E7
        Type#45751 reusableBuilder; // 0x040005E8
        Type#46936 <TokenType>k__BackingField; // 0x040005E9
        Type#49049 <ValueType>k__BackingField; // 0x040005EA
        Type#32028 <DoubleValue>k__BackingField; // 0x040005EB
        Type#38140 <LongValue>k__BackingField; // 0x040005EC
        Type#48224 <ULongValue>k__BackingField; // 0x040005ED
        Type#31482 <DecimalValue>k__BackingField; // 0x040005EE
        Type#45723 <StringValue>k__BackingField; // 0x040005EF
        MessagePack.TinyJsonToken TokenType { get; set; } // 0x17000130
        MessagePack.ValueType ValueType { get; set; } // 0x17000131
        System.Double DoubleValue { get; set; } // 0x17000132
        System.Int64 LongValue { get; set; } // 0x17000133
        System.UInt64 ULongValue { get; set; } // 0x17000134
        System.Decimal DecimalValue { get; set; } // 0x17000135
        System.String StringValue { get; set; } // 0x17000136
        public MessagePack.TinyJsonToken get_TokenType(); // 0x06000994
        private System.Void set_TokenType(MessagePack.TinyJsonToken value); // 0x06000995
        public MessagePack.ValueType get_ValueType(); // 0x06000996
        private System.Void set_ValueType(MessagePack.ValueType value); // 0x06000997
        public System.Double get_DoubleValue(); // 0x06000998
        private System.Void set_DoubleValue(System.Double value); // 0x06000999
        public System.Int64 get_LongValue(); // 0x0600099A
        private System.Void set_LongValue(System.Int64 value); // 0x0600099B
        public System.UInt64 get_ULongValue(); // 0x0600099C
        private System.Void set_ULongValue(System.UInt64 value); // 0x0600099D
        public System.Decimal get_DecimalValue(); // 0x0600099E
        private System.Void set_DecimalValue(System.Decimal value); // 0x0600099F
        public System.String get_StringValue(); // 0x060009A0
        private System.Void set_StringValue(System.String value); // 0x060009A1
        public System.Void .ctor(System.IO.TextReader reader, Type#28971 disposeInnerReader); // 0x060009A2
        public System.Boolean Read(); // 0x060009A3
        public virtual System.Void Dispose(); // 0x060009A4
        private System.Void SkipWhiteSpace(); // 0x060009A5
        private System.Char ReadChar(); // 0x060009A6
        private static System.Boolean IsWordBreak(System.Char c); // 0x060009A7
        private System.Void ReadNextToken(); // 0x060009A8
        private System.Void ReadValue(); // 0x060009A9
        private System.Void ReadNumber(); // 0x060009AA
        private System.Void ReadString(); // 0x060009AB
    }

    // Token: 0x020001B0 | TypeDefIndex: 431
    public static class LZ4MessagePackSerializer
    {
        Type#43987 ExtensionTypeCode; // 0x040005F0
        Type#38127 NotCompressionSize; // 0x040005F1
        public static Type#25965 Serialize(Type#762 obj); // 0x060009AC
        public static Type#25965 Serialize(Type#763 obj, MessagePack.IFormatterResolver resolver); // 0x060009AD
        public static System.Void Serialize(System.IO.Stream stream, Type#764 obj); // 0x060009AE
        public static System.Void Serialize(System.IO.Stream stream, Type#765 obj, MessagePack.IFormatterResolver resolver); // 0x060009AF
        public static System.Int32 SerializeToBlock(Type#24383 bytes, System.Int32 offset, Type#767 obj, MessagePack.IFormatterResolver resolver); // 0x060009B0
        public static Type#25965 ToLZ4Binary(Type#7312 messagePackBinary); // 0x060009B1
        private static Type#7312 SerializeCore(Type#766 obj, MessagePack.IFormatterResolver resolver); // 0x060009B2
        private static Type#7312 ToLZ4BinaryCore(Type#7312 serializedData); // 0x060009B3
        public static Type#754 Deserialize(Type#25965 bytes); // 0x060009B4
        public static Type#757 Deserialize(Type#25965 bytes, MessagePack.IFormatterResolver resolver); // 0x060009B5
        public static Type#753 Deserialize(Type#7312 bytes); // 0x060009B6
        public static Type#756 Deserialize(Type#7312 bytes, MessagePack.IFormatterResolver resolver); // 0x060009B7
        public static Type#755 Deserialize(System.IO.Stream stream); // 0x060009B8
        public static Type#759 Deserialize(System.IO.Stream stream, MessagePack.IFormatterResolver resolver); // 0x060009B9
        public static Type#758 Deserialize(System.IO.Stream stream, System.Boolean readStrict); // 0x060009BA
        public static Type#760 Deserialize(System.IO.Stream stream, MessagePack.IFormatterResolver resolver, System.Boolean readStrict); // 0x060009BB
        public static Type#25965 Decode(System.IO.Stream stream, Type#28971 readStrict); // 0x060009BC
        public static Type#25965 Decode(Type#25965 bytes); // 0x060009BD
        public static Type#25965 Decode(Type#7312 bytes); // 0x060009BE
        public static Type#25965 DecodeUnsafe(Type#25965 bytes); // 0x060009BF
        public static Type#25965 DecodeUnsafe(Type#7312 bytes); // 0x060009C0
        private static Type#761 DeserializeCore(Type#7312 bytes, MessagePack.IFormatterResolver resolver); // 0x060009C1
        private static System.Int32 FillFromStream(System.IO.Stream input, Type#24383 buffer); // 0x060009C2
        public static System.String ToJson(Type#768 obj); // 0x060009C3
        public static System.String ToJson(Type#769 obj, MessagePack.IFormatterResolver resolver); // 0x060009C4
        public static System.String ToJson(Type#25965 bytes); // 0x060009C5
        public static Type#25965 FromJson(System.String str); // 0x060009C6
        public static Type#25965 FromJson(System.IO.TextReader reader); // 0x060009C7
        private static System.Int32 ToJsonCore(Type#25965 bytes, System.Int32 offset, System.Text.StringBuilder builder); // 0x060009C8
        private static System.Void WriteJsonString(System.String value, System.Text.StringBuilder builder); // 0x060009C9
    }

    // Token: 0x020001B1 | TypeDefIndex: 433
    public static class MessagePackBinary
    {
        Type#38124 MaxSize; // 0x040005F2
        Type#38124 ArrayMaxSize; // 0x040005F3
        Type#26286 mapHeaderDecoders; // 0x040005F4
        Type#26232 arrayHeaderDecoders; // 0x040005F5
        Type#26234 booleanDecoders; // 0x040005F6
        Type#26235 byteDecoders; // 0x040005F7
        Type#26236 bytesDecoders; // 0x040005F8
        Type#26237 bytesSegmentDecoders; // 0x040005F9
        Type#26312 sbyteDecoders; // 0x040005FA
        Type#26315 singleDecoders; // 0x040005FB
        Type#26260 doubleDecoders; // 0x040005FC
        Type#26277 int16Decoders; // 0x040005FD
        Type#26278 int32Decoders; // 0x040005FE
        Type#26279 int64Decoders; // 0x040005FF
        Type#26327 uint16Decoders; // 0x04000600
        Type#26328 uint32Decoders; // 0x04000601
        Type#26329 uint64Decoders; // 0x04000602
        Type#26320 stringDecoders; // 0x04000603
        Type#26321 stringSegmentDecoders; // 0x04000604
        Type#26264 extDecoders; // 0x04000605
        Type#26265 extHeaderDecoders; // 0x04000606
        Type#26254 dateTimeDecoders; // 0x04000607
        Type#26307 readNextDecoders; // 0x04000608
        private static System.Void .cctor(); // 0x060009CA
        public static System.Void EnsureCapacity(Type#24383 bytes, System.Int32 offset, System.Int32 appendLength); // 0x060009CB
        public static System.Void FastResize(Type#24383 array, System.Int32 newSize); // 0x060009CC
        public static Type#25965 FastCloneWithResize(Type#25965 array, System.Int32 newSize); // 0x060009CD
        public static MessagePack.MessagePackType GetMessagePackType(Type#25965 bytes, System.Int32 offset); // 0x060009CE
        public static System.Int32 ReadNext(Type#25965 bytes, System.Int32 offset); // 0x060009CF
        public static System.Int32 ReadNextBlock(Type#25965 bytes, System.Int32 offset); // 0x060009D0
        public static System.Int32 WriteNil(Type#24383 bytes, System.Int32 offset); // 0x060009D1
        public static MessagePack.Nil ReadNil(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009D2
        public static System.Boolean IsNil(Type#25965 bytes, System.Int32 offset); // 0x060009D3
        public static System.Int32 WriteRaw(Type#24383 bytes, System.Int32 offset, Type#25965 rawMessagePackBlock); // 0x060009D4
        public static System.Int32 WriteFixedMapHeaderUnsafe(Type#24383 bytes, System.Int32 offset, System.Int32 count); // 0x060009D5
        public static System.Int32 WriteMapHeader(Type#24383 bytes, System.Int32 offset, System.Int32 count); // 0x060009D6
        public static System.Int32 WriteMapHeader(Type#24383 bytes, System.Int32 offset, System.UInt32 count); // 0x060009D7
        public static System.Int32 WriteMapHeaderForceMap32Block(Type#24383 bytes, System.Int32 offset, System.UInt32 count); // 0x060009D8
        public static System.Int32 ReadMapHeader(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009D9
        public static System.UInt32 ReadMapHeaderRaw(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009DA
        public static System.Int32 GetArrayHeaderLength(System.Int32 count); // 0x060009DB
        public static System.Int32 WriteFixedArrayHeaderUnsafe(Type#24383 bytes, System.Int32 offset, System.Int32 count); // 0x060009DC
        public static System.Int32 WriteArrayHeader(Type#24383 bytes, System.Int32 offset, System.Int32 count); // 0x060009DD
        public static System.Int32 WriteArrayHeader(Type#24383 bytes, System.Int32 offset, System.UInt32 count); // 0x060009DE
        public static System.Int32 WriteArrayHeaderForceArray32Block(Type#24383 bytes, System.Int32 offset, System.UInt32 count); // 0x060009DF
        public static System.Int32 ReadArrayHeader(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009E0
        public static System.UInt32 ReadArrayHeaderRaw(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009E1
        public static System.Int32 WriteBoolean(Type#24383 bytes, System.Int32 offset, System.Boolean value); // 0x060009E2
        public static System.Boolean ReadBoolean(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009E3
        public static System.Int32 WriteByte(Type#24383 bytes, System.Int32 offset, System.Byte value); // 0x060009E4
        public static System.Int32 WriteByteForceByteBlock(Type#24383 bytes, System.Int32 offset, System.Byte value); // 0x060009E5
        public static System.Byte ReadByte(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009E6
        public static System.Int32 WriteBytes(Type#24383 bytes, System.Int32 offset, Type#25965 value); // 0x060009E7
        public static System.Int32 WriteBytes(Type#24383 dest, System.Int32 dstOffset, Type#25965 src, System.Int32 srcOffset, System.Int32 count); // 0x060009E8
        public static Type#25965 ReadBytes(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009E9
        public static Type#7312 ReadBytesSegment(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009EA
        public static System.Int32 WriteSByte(Type#24383 bytes, System.Int32 offset, System.SByte value); // 0x060009EB
        public static System.Int32 WriteSByteForceSByteBlock(Type#24383 bytes, System.Int32 offset, System.SByte value); // 0x060009EC
        public static System.SByte ReadSByte(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009ED
        public static System.Int32 WriteSingle(Type#24383 bytes, System.Int32 offset, System.Single value); // 0x060009EE
        public static System.Single ReadSingle(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009EF
        public static System.Int32 WriteDouble(Type#24383 bytes, System.Int32 offset, System.Double value); // 0x060009F0
        public static System.Double ReadDouble(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009F1
        public static System.Int32 WriteInt16(Type#24383 bytes, System.Int32 offset, System.Int16 value); // 0x060009F2
        public static System.Int32 WriteInt16ForceInt16Block(Type#24383 bytes, System.Int32 offset, System.Int16 value); // 0x060009F3
        public static System.Int16 ReadInt16(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009F4
        public static System.Int32 WritePositiveFixedIntUnsafe(Type#24383 bytes, System.Int32 offset, System.Int32 value); // 0x060009F5
        public static System.Int32 WriteInt32(Type#24383 bytes, System.Int32 offset, System.Int32 value); // 0x060009F6
        public static System.Int32 WriteInt32ForceInt32Block(Type#24383 bytes, System.Int32 offset, System.Int32 value); // 0x060009F7
        public static System.Int32 ReadInt32(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009F8
        public static System.Int32 WriteInt64(Type#24383 bytes, System.Int32 offset, System.Int64 value); // 0x060009F9
        public static System.Int32 WriteInt64ForceInt64Block(Type#24383 bytes, System.Int32 offset, System.Int64 value); // 0x060009FA
        public static System.Int64 ReadInt64(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009FB
        public static System.Int32 WriteUInt16(Type#24383 bytes, System.Int32 offset, System.UInt16 value); // 0x060009FC
        public static System.Int32 WriteUInt16ForceUInt16Block(Type#24383 bytes, System.Int32 offset, System.UInt16 value); // 0x060009FD
        public static System.UInt16 ReadUInt16(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x060009FE
        public static System.Int32 WriteUInt32(Type#24383 bytes, System.Int32 offset, System.UInt32 value); // 0x060009FF
        public static System.Int32 WriteUInt32ForceUInt32Block(Type#24383 bytes, System.Int32 offset, System.UInt32 value); // 0x06000A00
        public static System.UInt32 ReadUInt32(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A01
        public static System.Int32 WriteUInt64(Type#24383 bytes, System.Int32 offset, System.UInt64 value); // 0x06000A02
        public static System.Int32 WriteUInt64ForceUInt64Block(Type#24383 bytes, System.Int32 offset, System.UInt64 value); // 0x06000A03
        public static System.UInt64 ReadUInt64(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A04
        public static System.Int32 WriteChar(Type#24383 bytes, System.Int32 offset, System.Char value); // 0x06000A05
        public static System.Char ReadChar(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A06
        public static System.Int32 WriteFixedStringUnsafe(Type#24383 bytes, System.Int32 offset, System.String value, System.Int32 byteCount); // 0x06000A07
        public static System.Int32 WriteStringUnsafe(Type#24383 bytes, System.Int32 offset, System.String value, System.Int32 byteCount); // 0x06000A08
        public static System.Int32 WriteStringBytes(Type#24383 bytes, System.Int32 offset, Type#25965 utf8stringBytes); // 0x06000A09
        public static Type#25965 GetEncodedStringBytes(System.String value); // 0x06000A0A
        public static System.Int32 WriteString(Type#24383 bytes, System.Int32 offset, System.String value); // 0x06000A0B
        public static System.Int32 WriteStringForceStr32Block(Type#24383 bytes, System.Int32 offset, System.String value); // 0x06000A0C
        public static System.String ReadString(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A0D
        public static Type#7312 ReadStringSegment(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A0E
        public static System.Int32 WriteExtensionFormatHeader(Type#24383 bytes, System.Int32 offset, System.SByte typeCode, System.Int32 dataLength); // 0x06000A0F
        public static System.Int32 WriteExtensionFormatHeaderForceExt32Block(Type#24383 bytes, System.Int32 offset, System.SByte typeCode, System.Int32 dataLength); // 0x06000A10
        public static System.Int32 WriteExtensionFormat(Type#24383 bytes, System.Int32 offset, System.SByte typeCode, Type#25965 data); // 0x06000A11
        public static MessagePack.ExtensionResult ReadExtensionFormat(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A12
        public static MessagePack.ExtensionHeader ReadExtensionFormatHeader(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A13
        public static System.Int32 GetExtensionFormatHeaderLength(System.Int32 dataLength); // 0x06000A14
        public static System.Int32 WriteDateTime(Type#24383 bytes, System.Int32 offset, System.DateTime dateTime); // 0x06000A15
        public static System.DateTime ReadDateTime(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000A16
        private static Type#25965 ReadMessageBlockFromStreamUnsafe(System.IO.Stream stream); // 0x06000A17
        public static Type#25965 ReadMessageBlockFromStreamUnsafe(System.IO.Stream stream, System.Boolean readOnlySingleMessage, Type#24658 readSize); // 0x06000A18
        private static System.Int32 ReadMessageBlockFromStreamCore(System.IO.Stream stream, Type#24383 bytes, System.Int32 offset, System.Boolean readOnlySingleMessage); // 0x06000A19
        private static System.Void ReadFully(System.IO.Stream stream, Type#25965 bytes, System.Int32 offset, System.Int32 readSize); // 0x06000A1A
        public static System.Int32 ReadNext(System.IO.Stream stream); // 0x06000A1B
        public static System.Int32 ReadNextBlock(System.IO.Stream stream); // 0x06000A1C
        public static System.Int32 WriteNil(System.IO.Stream stream); // 0x06000A1D
        public static MessagePack.Nil ReadNil(System.IO.Stream stream); // 0x06000A1E
        public static System.Boolean IsNil(System.IO.Stream stream); // 0x06000A1F
        public static System.Int32 WriteFixedMapHeaderUnsafe(System.IO.Stream stream, System.Int32 count); // 0x06000A20
        public static System.Int32 WriteMapHeader(System.IO.Stream stream, System.Int32 count); // 0x06000A21
        public static System.Int32 WriteMapHeader(System.IO.Stream stream, System.UInt32 count); // 0x06000A22
        public static System.Int32 WriteMapHeaderForceMap32Block(System.IO.Stream stream, System.UInt32 count); // 0x06000A23
        public static System.Int32 ReadMapHeader(System.IO.Stream stream); // 0x06000A24
        public static System.UInt32 ReadMapHeaderRaw(System.IO.Stream stream); // 0x06000A25
        public static System.Int32 WriteFixedArrayHeaderUnsafe(System.IO.Stream stream, System.Int32 count); // 0x06000A26
        public static System.Int32 WriteArrayHeader(System.IO.Stream stream, System.Int32 count); // 0x06000A27
        public static System.Int32 WriteArrayHeader(System.IO.Stream stream, System.UInt32 count); // 0x06000A28
        public static System.Int32 WriteArrayHeaderForceArray32Block(System.IO.Stream stream, System.UInt32 count); // 0x06000A29
        public static System.Int32 ReadArrayHeader(System.IO.Stream stream); // 0x06000A2A
        public static System.UInt32 ReadArrayHeaderRaw(System.IO.Stream stream); // 0x06000A2B
        public static System.Int32 WriteBoolean(System.IO.Stream stream, System.Boolean value); // 0x06000A2C
        public static System.Boolean ReadBoolean(System.IO.Stream stream); // 0x06000A2D
        public static System.Int32 WriteByte(System.IO.Stream stream, System.Byte value); // 0x06000A2E
        public static System.Int32 WriteByteForceByteBlock(System.IO.Stream stream, System.Byte value); // 0x06000A2F
        public static System.Byte ReadByte(System.IO.Stream stream); // 0x06000A30
        public static System.Int32 WriteBytes(System.IO.Stream stream, Type#25965 value); // 0x06000A31
        public static System.Int32 WriteBytes(System.IO.Stream stream, Type#25965 src, System.Int32 srcOffset, System.Int32 count); // 0x06000A32
        public static Type#25965 ReadBytes(System.IO.Stream stream); // 0x06000A33
        public static System.Int32 WriteSByte(System.IO.Stream stream, System.SByte value); // 0x06000A34
        public static System.Int32 WriteSByteForceSByteBlock(System.IO.Stream stream, System.SByte value); // 0x06000A35
        public static System.SByte ReadSByte(System.IO.Stream stream); // 0x06000A36
        public static System.Int32 WriteSingle(System.IO.Stream stream, System.Single value); // 0x06000A37
        public static System.Single ReadSingle(System.IO.Stream stream); // 0x06000A38
        public static System.Int32 WriteDouble(System.IO.Stream stream, System.Double value); // 0x06000A39
        public static System.Double ReadDouble(System.IO.Stream stream); // 0x06000A3A
        public static System.Int32 WriteInt16(System.IO.Stream stream, System.Int16 value); // 0x06000A3B
        public static System.Int32 WriteInt16ForceInt16Block(System.IO.Stream stream, System.Int16 value); // 0x06000A3C
        public static System.Int16 ReadInt16(System.IO.Stream stream); // 0x06000A3D
        public static System.Int32 WritePositiveFixedIntUnsafe(System.IO.Stream stream, System.Int32 value); // 0x06000A3E
        public static System.Int32 WriteInt32(System.IO.Stream stream, System.Int32 value); // 0x06000A3F
        public static System.Int32 WriteInt32ForceInt32Block(System.IO.Stream stream, System.Int32 value); // 0x06000A40
        public static System.Int32 ReadInt32(System.IO.Stream stream); // 0x06000A41
        public static System.Int32 WriteInt64(System.IO.Stream stream, System.Int64 value); // 0x06000A42
        public static System.Int32 WriteInt64ForceInt64Block(System.IO.Stream stream, System.Int64 value); // 0x06000A43
        public static System.Int64 ReadInt64(System.IO.Stream stream); // 0x06000A44
        public static System.Int32 WriteUInt16(System.IO.Stream stream, System.UInt16 value); // 0x06000A45
        public static System.Int32 WriteUInt16ForceUInt16Block(System.IO.Stream stream, System.UInt16 value); // 0x06000A46
        public static System.UInt16 ReadUInt16(System.IO.Stream stream); // 0x06000A47
        public static System.Int32 WriteUInt32(System.IO.Stream stream, System.UInt32 value); // 0x06000A48
        public static System.Int32 WriteUInt32ForceUInt32Block(System.IO.Stream stream, System.UInt32 value); // 0x06000A49
        public static System.UInt32 ReadUInt32(System.IO.Stream stream); // 0x06000A4A
        public static System.Int32 WriteUInt64(System.IO.Stream stream, System.UInt64 value); // 0x06000A4B
        public static System.Int32 WriteUInt64ForceUInt64Block(System.IO.Stream stream, System.UInt64 value); // 0x06000A4C
        public static System.UInt64 ReadUInt64(System.IO.Stream stream); // 0x06000A4D
        public static System.Int32 WriteChar(System.IO.Stream stream, System.Char value); // 0x06000A4E
        public static System.Char ReadChar(System.IO.Stream stream); // 0x06000A4F
        public static System.Int32 WriteFixedStringUnsafe(System.IO.Stream stream, System.String value, System.Int32 byteCount); // 0x06000A50
        public static System.Int32 WriteStringUnsafe(System.IO.Stream stream, System.String value, System.Int32 byteCount); // 0x06000A51
        public static System.Int32 WriteStringBytes(System.IO.Stream stream, Type#25965 utf8stringBytes); // 0x06000A52
        public static System.Int32 WriteString(System.IO.Stream stream, System.String value); // 0x06000A53
        public static System.Int32 WriteStringForceStr32Block(System.IO.Stream stream, System.String value); // 0x06000A54
        public static System.String ReadString(System.IO.Stream stream); // 0x06000A55
        public static System.Int32 WriteExtensionFormatHeader(System.IO.Stream stream, System.SByte typeCode, System.Int32 dataLength); // 0x06000A56
        public static System.Int32 WriteExtensionFormatHeaderForceExt32Block(System.IO.Stream stream, System.SByte typeCode, System.Int32 dataLength); // 0x06000A57
        public static System.Int32 WriteExtensionFormat(System.IO.Stream stream, System.SByte typeCode, Type#25965 data); // 0x06000A58
        public static MessagePack.ExtensionResult ReadExtensionFormat(System.IO.Stream stream); // 0x06000A59
        public static MessagePack.ExtensionHeader ReadExtensionFormatHeader(System.IO.Stream stream); // 0x06000A5A
        public static System.Int32 WriteDateTime(System.IO.Stream stream, System.DateTime dateTime); // 0x06000A5B
        public static System.DateTime ReadDateTime(System.IO.Stream stream); // 0x06000A5C

        // Token: 0x020001B2 | TypeDefIndex: 432
        private static class StreamDecodeMemoryPool
        {
            Type#25971 buffer; // 0x04000609
            public static Type#25965 GetBuffer(); // 0x06000A5D
        }
    }

    // Token: 0x020001B3 | TypeDefIndex: 434
    public struct ExtensionResult
    {
        Type#43982 <TypeCode>k__BackingField; // 0x0400060A
        Type#25966 <Data>k__BackingField; // 0x0400060B
        System.SByte TypeCode { get; set; } // 0x17000137
        Type#25965 Data { get; set; } // 0x17000138
        public System.SByte get_TypeCode(); // 0x06000A5E
        private System.Void set_TypeCode(System.SByte value); // 0x06000A5F
        public Type#25965 get_Data(); // 0x06000A60
        private System.Void set_Data(Type#25965 value); // 0x06000A61
        public System.Void .ctor(System.SByte typeCode, Type#25965 data); // 0x06000A62
    }

    // Token: 0x020001B4 | TypeDefIndex: 435
    public struct ExtensionHeader
    {
        Type#43982 <TypeCode>k__BackingField; // 0x0400060C
        Type#48194 <Length>k__BackingField; // 0x0400060D
        System.SByte TypeCode { get; set; } // 0x17000139
        System.UInt32 Length { get; set; } // 0x1700013A
        public System.SByte get_TypeCode(); // 0x06000A63
        private System.Void set_TypeCode(System.SByte value); // 0x06000A64
        public System.UInt32 get_Length(); // 0x06000A65
        private System.Void set_Length(System.UInt32 value); // 0x06000A66
        public System.Void .ctor(System.SByte typeCode, System.UInt32 length); // 0x06000A67
    }

    // Token: 0x020001B5 | TypeDefIndex: 436
    public enum MessagePackType
    {
        Type#29253 value__; // 0x0400060E
        Type#40078 Unknown; // 0x0400060F
        Type#40078 Integer; // 0x04000610
        Type#40078 Nil; // 0x04000611
        Type#40078 Boolean; // 0x04000612
        Type#40078 Float; // 0x04000613
        Type#40078 String; // 0x04000614
        Type#40078 Binary; // 0x04000615
        Type#40078 Array; // 0x04000616
        Type#40078 Map; // 0x04000617
        Type#40078 Extension; // 0x04000618
    }

    // Token: 0x020001B6 | TypeDefIndex: 437
    public static class MessagePackCode
    {
        Type#29257 MinFixInt; // 0x04000619
        Type#29257 MaxFixInt; // 0x0400061A
        Type#29257 MinFixMap; // 0x0400061B
        Type#29257 MaxFixMap; // 0x0400061C
        Type#29257 MinFixArray; // 0x0400061D
        Type#29257 MaxFixArray; // 0x0400061E
        Type#29257 MinFixStr; // 0x0400061F
        Type#29257 MaxFixStr; // 0x04000620
        Type#29257 Nil; // 0x04000621
        Type#29257 NeverUsed; // 0x04000622
        Type#29257 False; // 0x04000623
        Type#29257 True; // 0x04000624
        Type#29257 Bin8; // 0x04000625
        Type#29257 Bin16; // 0x04000626
        Type#29257 Bin32; // 0x04000627
        Type#29257 Ext8; // 0x04000628
        Type#29257 Ext16; // 0x04000629
        Type#29257 Ext32; // 0x0400062A
        Type#29257 Float32; // 0x0400062B
        Type#29257 Float64; // 0x0400062C
        Type#29257 UInt8; // 0x0400062D
        Type#29257 UInt16; // 0x0400062E
        Type#29257 UInt32; // 0x0400062F
        Type#29257 UInt64; // 0x04000630
        Type#29257 Int8; // 0x04000631
        Type#29257 Int16; // 0x04000632
        Type#29257 Int32; // 0x04000633
        Type#29257 Int64; // 0x04000634
        Type#29257 FixExt1; // 0x04000635
        Type#29257 FixExt2; // 0x04000636
        Type#29257 FixExt4; // 0x04000637
        Type#29257 FixExt8; // 0x04000638
        Type#29257 FixExt16; // 0x04000639
        Type#29257 Str8; // 0x0400063A
        Type#29257 Str16; // 0x0400063B
        Type#29257 Str32; // 0x0400063C
        Type#29257 Array16; // 0x0400063D
        Type#29257 Array32; // 0x0400063E
        Type#29257 Map16; // 0x0400063F
        Type#29257 Map32; // 0x04000640
        Type#29257 MinNegativeFixInt; // 0x04000641
        Type#29257 MaxNegativeFixInt; // 0x04000642
        Type#26492 typeLookupTable; // 0x04000643
        Type#26715 formatNameTable; // 0x04000644
        private static System.Void .cctor(); // 0x06000A68
        public static MessagePack.MessagePackType ToMessagePackType(System.Byte code); // 0x06000A69
        public static System.String ToFormatName(System.Byte code); // 0x06000A6A
    }

    // Token: 0x020001B7 | TypeDefIndex: 438
    public static class ReservedMessagePackExtensionTypeCode
    {
        Type#43987 DateTime; // 0x04000645
    }

    // Token: 0x020001B8 | TypeDefIndex: 439
    public static class MessagePackRange
    {
        Type#38127 MinFixNegativeInt; // 0x04000646
        Type#38127 MaxFixNegativeInt; // 0x04000647
        Type#38127 MaxFixPositiveInt; // 0x04000648
        Type#38127 MinFixStringLength; // 0x04000649
        Type#38127 MaxFixStringLength; // 0x0400064A
        Type#38127 MaxFixMapCount; // 0x0400064B
        Type#38127 MaxFixArrayCount; // 0x0400064C
    }

    // Token: 0x020001B9 | TypeDefIndex: 440
    public static class MessagePackSerializer
    {
        Type#35837 defaultResolver; // 0x0400064D
        MessagePack.IFormatterResolver DefaultResolver { get; } // 0x1700013B
        System.Boolean IsInitialized { get; } // 0x1700013C
        public static MessagePack.IFormatterResolver get_DefaultResolver(); // 0x06000A6B
        public static System.Boolean get_IsInitialized(); // 0x06000A6C
        public static System.Void SetDefaultResolver(MessagePack.IFormatterResolver resolver); // 0x06000A6D
        public static Type#25965 Serialize(Type#924 obj); // 0x06000A6E
        public static Type#25965 Serialize(Type#925 obj, MessagePack.IFormatterResolver resolver); // 0x06000A6F
        public static Type#7312 SerializeUnsafe(Type#929 obj); // 0x06000A70
        public static Type#7312 SerializeUnsafe(Type#930 obj, MessagePack.IFormatterResolver resolver); // 0x06000A71
        public static System.Void Serialize(System.IO.Stream stream, Type#926 obj); // 0x06000A72
        public static System.Void Serialize(System.IO.Stream stream, Type#927 obj, MessagePack.IFormatterResolver resolver); // 0x06000A73
        public static System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#928 value, MessagePack.IFormatterResolver resolver); // 0x06000A74
        public static Type#916 Deserialize(Type#25965 bytes); // 0x06000A75
        public static Type#919 Deserialize(Type#25965 bytes, MessagePack.IFormatterResolver resolver); // 0x06000A76
        public static Type#915 Deserialize(Type#7312 bytes); // 0x06000A77
        public static Type#918 Deserialize(Type#7312 bytes, MessagePack.IFormatterResolver resolver); // 0x06000A78
        public static Type#917 Deserialize(System.IO.Stream stream); // 0x06000A79
        public static Type#921 Deserialize(System.IO.Stream stream, MessagePack.IFormatterResolver resolver); // 0x06000A7A
        public static Type#920 Deserialize(System.IO.Stream stream, System.Boolean readStrict); // 0x06000A7B
        public static Type#922 Deserialize(System.IO.Stream stream, MessagePack.IFormatterResolver resolver, System.Boolean readStrict); // 0x06000A7C
        public static Type#923 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver resolver, Type#24658 readSize); // 0x06000A7D
        private static System.Int32 FillFromStream(System.IO.Stream input, Type#24383 buffer); // 0x06000A7E
        public static System.String ToJson(Type#931 obj); // 0x06000A7F
        public static System.String ToJson(Type#932 obj, MessagePack.IFormatterResolver resolver); // 0x06000A80
        public static System.String ToJson(Type#25965 bytes); // 0x06000A81
        public static Type#25965 FromJson(System.String str); // 0x06000A82
        public static Type#25965 FromJson(System.IO.TextReader reader); // 0x06000A83
        internal static Type#7312 FromJsonUnsafe(System.IO.TextReader reader); // 0x06000A84
        private static System.UInt32 FromJsonCore(MessagePack.TinyJsonReader jr, Type#24383 binary, Type#24656 offset); // 0x06000A85
        private static System.Int32 ToJsonCore(Type#25965 bytes, System.Int32 offset, System.Text.StringBuilder builder); // 0x06000A86
        private static System.Void WriteJsonString(System.String value, System.Text.StringBuilder builder); // 0x06000A87
    }

    // Token: 0x020001BA | TypeDefIndex: 441
    public struct Nil : Type#13208
    {
        Type#40828 Default; // 0x0400064E
        public virtual System.Boolean Equals(System.Object obj); // 0x06000A88
        public virtual System.Boolean Equals(MessagePack.Nil other); // 0x06000A89
        public virtual System.Int32 GetHashCode(); // 0x06000A8A
        public virtual System.String ToString(); // 0x06000A8B
        private static System.Void .cctor(); // 0x06000A8C
    }

    // Token: 0x020001BB | TypeDefIndex: 443
    public sealed class ObscuredTypesResolver : MessagePack.IFormatterResolver
    {
        Type#35838 Instance; // 0x0400064F
        private System.Void .ctor(); // 0x06000A8D
        public virtual Type#13809 GetFormatter(); // 0x06000A8E
        private static System.Void .cctor(); // 0x06000A8F

        // Token: 0x020001BC | TypeDefIndex: 442
        private static class FormatterCache`1
        {
            Type#13841 formatter; // 0x04000650
            private static System.Void .cctor(); // 0x06000A90
        }
    }

    // Token: 0x020001BD | TypeDefIndex: 444
    internal static class StringEncoding
    {
        Type#32393 UTF8; // 0x04000651
        private static System.Void .cctor(); // 0x06000A91
    }

}