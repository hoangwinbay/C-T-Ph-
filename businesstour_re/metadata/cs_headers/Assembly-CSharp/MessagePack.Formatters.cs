// Assembly: Assembly-CSharp.dll

namespace MessagePack.Formatters
{
    // Token: 0x020002FF | TypeDefIndex: 766
    public sealed class ArrayFormatter`1 : Type#13890, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#25506 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EA5
        public virtual Type#25506 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EA6
        public System.Void .ctor(); // 0x06000EA7
    }

    // Token: 0x02000300 | TypeDefIndex: 767
    public sealed class ByteArraySegmentFormatter : Type#13856, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#29263 Instance; // 0x0400087A
        private System.Void .ctor(); // 0x06000EA8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#7312 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EA9
        public virtual Type#7312 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EAA
        private static System.Void .cctor(); // 0x06000EAB
    }

    // Token: 0x02000301 | TypeDefIndex: 768
    public sealed class ArraySegmentFormatter`1 : Type#13855, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#7303 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EAC
        public virtual Type#7303 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EAD
        public System.Void .ctor(); // 0x06000EAE
    }

    // Token: 0x02000302 | TypeDefIndex: 769
    public sealed class ListFormatter`1 : Type#13867, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#17508 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EAF
        public virtual Type#17508 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EB0
        public System.Void .ctor(); // 0x06000EB1
    }

    // Token: 0x02000303 | TypeDefIndex: 770
    public abstract class CollectionFormatterBase`4 : Type#13853, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#5038 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EB2
        public virtual Type#5038 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EB3
        protected virtual Type#19131 GetCount(Type#5038 sequence); // 0x06000EB4
        protected abstract Type#4788 GetSourceEnumerator(Type#5038 source); // 0x06000EB5
        protected abstract Type#4124 Create(System.Int32 count); // 0x06000EB6
        protected abstract System.Void Add(Type#4124 collection, System.Int32 index, Type#1992 value); // 0x06000EB7
        protected abstract Type#5038 Complete(Type#4124 intermediateCollection); // 0x06000EB8
        protected System.Void .ctor(); // 0x06000EB9
    }

    // Token: 0x02000304 | TypeDefIndex: 771
    public abstract class CollectionFormatterBase`3 : Type#7615
    {
        protected virtual Type#12561 GetSourceEnumerator(Type#4787 source); // 0x06000EBA
        protected System.Void .ctor(); // 0x06000EBB
    }

    // Token: 0x02000305 | TypeDefIndex: 772
    public abstract class CollectionFormatterBase`2 : Type#7609
    {
        protected virtual Type#4122 Complete(Type#4122 intermediateCollection); // 0x06000EBC
        protected System.Void .ctor(); // 0x06000EBD
    }

    // Token: 0x02000306 | TypeDefIndex: 773
    public sealed class GenericCollectionFormatter`2 : Type#7608
    {
        protected virtual Type#4204 Create(System.Int32 count); // 0x06000EBE
        protected virtual System.Void Add(Type#4204 collection, System.Int32 index, Type#2203 value); // 0x06000EBF
        public System.Void .ctor(); // 0x06000EC0
    }

    // Token: 0x02000307 | TypeDefIndex: 774
    public sealed class LinkedListFormatter`1 : Type#7617
    {
        protected virtual System.Void Add(Type#17385 collection, System.Int32 index, Type#2395 value); // 0x06000EC1
        protected virtual Type#17385 Complete(Type#17385 intermediateCollection); // 0x06000EC2
        protected virtual Type#17385 Create(System.Int32 count); // 0x06000EC3
        protected virtual Type#8991 GetSourceEnumerator(Type#17385 source); // 0x06000EC4
        public System.Void .ctor(); // 0x06000EC5
    }

    // Token: 0x02000308 | TypeDefIndex: 775
    public sealed class QeueueFormatter`1 : Type#7618
    {
        protected virtual Type#19131 GetCount(Type#21465 sequence); // 0x06000EC6
        protected virtual System.Void Add(Type#21465 collection, System.Int32 index, Type#2515 value); // 0x06000EC7
        protected virtual Type#21465 Create(System.Int32 count); // 0x06000EC8
        protected virtual Type#8997 GetSourceEnumerator(Type#21465 source); // 0x06000EC9
        protected virtual Type#21465 Complete(Type#21465 intermediateCollection); // 0x06000ECA
        public System.Void .ctor(); // 0x06000ECB
    }

    // Token: 0x02000309 | TypeDefIndex: 776
    public sealed class StackFormatter`1 : Type#7619
    {
        protected virtual Type#19131 GetCount(Type#22186 sequence); // 0x06000ECC
        protected virtual System.Void Add(Type#25614 collection, System.Int32 index, Type#2615 value); // 0x06000ECD
        protected virtual Type#25614 Create(System.Int32 count); // 0x06000ECE
        protected virtual Type#9001 GetSourceEnumerator(Type#22186 source); // 0x06000ECF
        protected virtual Type#22186 Complete(Type#25614 intermediateCollection); // 0x06000ED0
        public System.Void .ctor(); // 0x06000ED1
    }

    // Token: 0x0200030A | TypeDefIndex: 777
    public sealed class HashSetFormatter`1 : Type#7616
    {
        protected virtual Type#19131 GetCount(Type#11049 sequence); // 0x06000ED2
        protected virtual System.Void Add(Type#11049 collection, System.Int32 index, Type#2215 value); // 0x06000ED3
        protected virtual Type#11049 Complete(Type#11049 intermediateCollection); // 0x06000ED4
        protected virtual Type#11049 Create(System.Int32 count); // 0x06000ED5
        protected virtual Type#8989 GetSourceEnumerator(Type#11049 source); // 0x06000ED6
        public System.Void .ctor(); // 0x06000ED7
    }

    // Token: 0x0200030B | TypeDefIndex: 778
    public sealed class ReadOnlyCollectionFormatter`1 : Type#7613
    {
        protected virtual System.Void Add(Type#25601 collection, System.Int32 index, Type#2526 value); // 0x06000ED8
        protected virtual Type#21698 Complete(Type#25601 intermediateCollection); // 0x06000ED9
        protected virtual Type#25601 Create(System.Int32 count); // 0x06000EDA
        public System.Void .ctor(); // 0x06000EDB
    }

    // Token: 0x0200030C | TypeDefIndex: 779
    public sealed class InterfaceListFormatter`1 : Type#7612
    {
        protected virtual System.Void Add(Type#25574 collection, System.Int32 index, Type#2367 value); // 0x06000EDC
        protected virtual Type#25574 Create(System.Int32 count); // 0x06000EDD
        protected virtual Type#13610 Complete(Type#25574 intermediateCollection); // 0x06000EDE
        public System.Void .ctor(); // 0x06000EDF
    }

    // Token: 0x0200030D | TypeDefIndex: 780
    public sealed class InterfaceCollectionFormatter`1 : Type#7610
    {
        protected virtual System.Void Add(Type#25572 collection, System.Int32 index, Type#2363 value); // 0x06000EE0
        protected virtual Type#25572 Create(System.Int32 count); // 0x06000EE1
        protected virtual Type#11241 Complete(Type#25572 intermediateCollection); // 0x06000EE2
        public System.Void .ctor(); // 0x06000EE3
    }

    // Token: 0x0200030E | TypeDefIndex: 781
    public sealed class InterfaceEnumerableFormatter`1 : Type#7611
    {
        protected virtual System.Void Add(Type#25573 collection, System.Int32 index, Type#2365 value); // 0x06000EE4
        protected virtual Type#25573 Create(System.Int32 count); // 0x06000EE5
        protected virtual Type#12000 Complete(Type#25573 intermediateCollection); // 0x06000EE6
        public System.Void .ctor(); // 0x06000EE7
    }

    // Token: 0x0200030F | TypeDefIndex: 782
    public sealed class InterfaceGroupingFormatter`2 : Type#13862, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#13496 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EE8
        public virtual Type#13496 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EE9
        public System.Void .ctor(); // 0x06000EEA
    }

    // Token: 0x02000310 | TypeDefIndex: 783
    public sealed class InterfaceLookupFormatter`2 : Type#7614
    {
        protected virtual System.Void Add(Type#8022 collection, System.Int32 index, Type#13497 value); // 0x06000EEB
        protected virtual Type#13777 Complete(Type#8022 intermediateCollection); // 0x06000EEC
        protected virtual Type#8022 Create(System.Int32 count); // 0x06000EED
        public System.Void .ctor(); // 0x06000EEE
    }

    // Token: 0x02000311 | TypeDefIndex: 784
    internal class Grouping`2 : Type#13494, Type#12133, System.Collections.IEnumerable
    {
        Type#2213 key; // 0x0400087B
        Type#12134 elements; // 0x0400087C
        Type#2212 Key { get; } // 0x1700015A
        public System.Void .ctor(Type#2212 key, Type#12133 elements); // 0x06000EEF
        public virtual Type#2212 get_Key(); // 0x06000EF0
        public virtual Type#12686 GetEnumerator(); // 0x06000EF1
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000EF2
    }

    // Token: 0x02000312 | TypeDefIndex: 785
    internal class Lookup`2 : Type#13778, Type#12173, System.Collections.IEnumerable
    {
        Type#8025 groupings; // 0x0400087D
        Type#12140 Item { get; } // 0x1700015B
        System.Int32 Count { get; } // 0x1700015C
        public System.Void .ctor(Type#8024 groupings); // 0x06000EF3
        public virtual Type#12140 get_Item(Type#2416 key); // 0x06000EF4
        public virtual System.Int32 get_Count(); // 0x06000EF5
        public virtual System.Boolean Contains(Type#2416 key); // 0x06000EF6
        public virtual Type#12711 GetEnumerator(); // 0x06000EF7
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000EF8
    }

    // Token: 0x02000313 | TypeDefIndex: 786
    public sealed class NonGenericListFormatter`1 : Type#13821, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#2447 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EF9
        public virtual Type#2447 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EFA
        public System.Void .ctor(); // 0x06000EFB
    }

    // Token: 0x02000314 | TypeDefIndex: 787
    public sealed class NonGenericInterfaceListFormatter : Type#13948, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13949 Instance; // 0x0400087E
        private System.Void .ctor(); // 0x06000EFC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Collections.IList value, MessagePack.IFormatterResolver formatterResolver); // 0x06000EFD
        public virtual System.Collections.IList Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000EFE
        private static System.Void .cctor(); // 0x06000EFF
    }

    // Token: 0x02000315 | TypeDefIndex: 788
    public sealed class NonGenericDictionaryFormatter`1 : Type#13820, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#2446 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F00
        public virtual Type#2446 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F01
        public System.Void .ctor(); // 0x06000F02
    }

    // Token: 0x02000316 | TypeDefIndex: 789
    public sealed class NonGenericInterfaceDictionaryFormatter : Type#13946, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13947 Instance; // 0x0400087F
        private System.Void .ctor(); // 0x06000F03
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Collections.IDictionary value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F04
        public virtual System.Collections.IDictionary Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F05
        private static System.Void .cctor(); // 0x06000F06
    }

    // Token: 0x02000317 | TypeDefIndex: 790
    public abstract class DictionaryFormatterBase`4 : Type#13854, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#5049 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F07
        public virtual Type#5049 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F08
        protected abstract Type#4802 Create(System.Int32 count); // 0x06000F09
        protected abstract System.Void Add(Type#4802 collection, System.Int32 index, Type#2068 key, Type#4151 value); // 0x06000F0A
        protected abstract Type#5049 Complete(Type#4802 intermediateCollection); // 0x06000F0B
        protected System.Void .ctor(); // 0x06000F0C
    }

    // Token: 0x02000318 | TypeDefIndex: 791
    public sealed class DictionaryFormatter`2 : Type#7986
    {
        protected virtual System.Void Add(Type#8013 collection, System.Int32 index, Type#2069 key, Type#4152 value); // 0x06000F0D
        protected virtual Type#8013 Complete(Type#8013 intermediateCollection); // 0x06000F0E
        protected virtual Type#8013 Create(System.Int32 count); // 0x06000F0F
        public System.Void .ctor(); // 0x06000F10
    }

    // Token: 0x02000319 | TypeDefIndex: 792
    public sealed class GenericDictionaryFormatter`3 : Type#7987
    {
        protected virtual System.Void Add(Type#4820 collection, System.Int32 index, Type#2205 key, Type#4205 value); // 0x06000F11
        protected virtual Type#4820 Complete(Type#4820 intermediateCollection); // 0x06000F12
        protected virtual Type#4820 Create(System.Int32 count); // 0x06000F13
        public System.Void .ctor(); // 0x06000F14
    }

    // Token: 0x0200031A | TypeDefIndex: 793
    public sealed class InterfaceDictionaryFormatter`2 : Type#7988
    {
        protected virtual System.Void Add(Type#8021 collection, System.Int32 index, Type#2364 key, Type#4239 value); // 0x06000F15
        protected virtual Type#8021 Create(System.Int32 count); // 0x06000F16
        protected virtual Type#11677 Complete(Type#8021 intermediateCollection); // 0x06000F17
        public System.Void .ctor(); // 0x06000F18
    }

    // Token: 0x0200031B | TypeDefIndex: 794
    public sealed class SortedListFormatter`2 : Type#7990
    {
        protected virtual System.Void Add(Type#22115 collection, System.Int32 index, Type#2606 key, Type#4295 value); // 0x06000F19
        protected virtual Type#22115 Complete(Type#22115 intermediateCollection); // 0x06000F1A
        protected virtual Type#22115 Create(System.Int32 count); // 0x06000F1B
        public System.Void .ctor(); // 0x06000F1C
    }

    // Token: 0x0200031C | TypeDefIndex: 795
    public sealed class SortedDictionaryFormatter`2 : Type#7989
    {
        protected virtual System.Void Add(Type#22106 collection, System.Int32 index, Type#2604 key, Type#4293 value); // 0x06000F1D
        protected virtual Type#22106 Complete(Type#22106 intermediateCollection); // 0x06000F1E
        protected virtual Type#22106 Create(System.Int32 count); // 0x06000F1F
        public System.Void .ctor(); // 0x06000F20
    }

    // Token: 0x0200031D | TypeDefIndex: 796
    public sealed class EnumAsStringFormatter`1 : Type#13818, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#8332 nameValueMapping; // 0x04000880
        Type#8015 valueNameMapping; // 0x04000881
        public System.Void .ctor(); // 0x06000F21
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#2103 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F22
        public virtual Type#2103 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F23
    }

    // Token: 0x0200031E | TypeDefIndex: 797
    public sealed class ForceInt16BlockFormatter : Type#13950, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33438 Instance; // 0x04000882
        private System.Void .ctor(); // 0x06000F24
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Int16 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F25
        public virtual System.Int16 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F26
        private static System.Void .cctor(); // 0x06000F27
    }

    // Token: 0x0200031F | TypeDefIndex: 798
    public sealed class NullableForceInt16BlockFormatter : Type#13875, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41010 Instance; // 0x04000883
        private System.Void .ctor(); // 0x06000F28
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19130 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F29
        public virtual Type#19130 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F2A
        private static System.Void .cctor(); // 0x06000F2B
    }

    // Token: 0x02000320 | TypeDefIndex: 799
    public sealed class ForceInt16BlockArrayFormatter : Type#13896, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33436 Instance; // 0x04000884
        private System.Void .ctor(); // 0x06000F2C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26373 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F2D
        public virtual Type#26373 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F2E
        private static System.Void .cctor(); // 0x06000F2F
    }

    // Token: 0x02000321 | TypeDefIndex: 800
    public sealed class ForceInt32BlockFormatter : Type#13951, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33442 Instance; // 0x04000885
        private System.Void .ctor(); // 0x06000F30
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Int32 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F31
        public virtual System.Int32 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F32
        private static System.Void .cctor(); // 0x06000F33
    }

    // Token: 0x02000322 | TypeDefIndex: 801
    public sealed class NullableForceInt32BlockFormatter : Type#13876, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41012 Instance; // 0x04000886
        private System.Void .ctor(); // 0x06000F34
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19131 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F35
        public virtual Type#19131 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F36
        private static System.Void .cctor(); // 0x06000F37
    }

    // Token: 0x02000323 | TypeDefIndex: 802
    public sealed class ForceInt32BlockArrayFormatter : Type#13897, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33440 Instance; // 0x04000887
        private System.Void .ctor(); // 0x06000F38
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26378 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F39
        public virtual Type#26378 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F3A
        private static System.Void .cctor(); // 0x06000F3B
    }

    // Token: 0x02000324 | TypeDefIndex: 803
    public sealed class ForceInt64BlockFormatter : Type#13952, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33446 Instance; // 0x04000888
        private System.Void .ctor(); // 0x06000F3C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Int64 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F3D
        public virtual System.Int64 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F3E
        private static System.Void .cctor(); // 0x06000F3F
    }

    // Token: 0x02000325 | TypeDefIndex: 804
    public sealed class NullableForceInt64BlockFormatter : Type#13877, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41014 Instance; // 0x04000889
        private System.Void .ctor(); // 0x06000F40
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19140 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F41
        public virtual Type#19140 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F42
        private static System.Void .cctor(); // 0x06000F43
    }

    // Token: 0x02000326 | TypeDefIndex: 805
    public sealed class ForceInt64BlockArrayFormatter : Type#13898, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33444 Instance; // 0x0400088A
        private System.Void .ctor(); // 0x06000F44
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26396 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F45
        public virtual Type#26396 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F46
        private static System.Void .cctor(); // 0x06000F47
    }

    // Token: 0x02000327 | TypeDefIndex: 806
    public sealed class ForceUInt16BlockFormatter : Type#13998, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33464 Instance; // 0x0400088B
        private System.Void .ctor(); // 0x06000F48
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.UInt16 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F49
        public virtual System.UInt16 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F4A
        private static System.Void .cctor(); // 0x06000F4B
    }

    // Token: 0x02000328 | TypeDefIndex: 807
    public sealed class NullableForceUInt16BlockFormatter : Type#13882, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41018 Instance; // 0x0400088C
        private System.Void .ctor(); // 0x06000F4C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19237 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F4D
        public virtual Type#19237 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F4E
        private static System.Void .cctor(); // 0x06000F4F
    }

    // Token: 0x02000329 | TypeDefIndex: 808
    public sealed class ForceUInt16BlockArrayFormatter : Type#13903, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33462 Instance; // 0x0400088D
        private System.Void .ctor(); // 0x06000F50
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26813 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F51
        public virtual Type#26813 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F52
        private static System.Void .cctor(); // 0x06000F53
    }

    // Token: 0x0200032A | TypeDefIndex: 809
    public sealed class ForceUInt32BlockFormatter : Type#13999, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33468 Instance; // 0x0400088E
        private System.Void .ctor(); // 0x06000F54
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.UInt32 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F55
        public virtual System.UInt32 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F56
        private static System.Void .cctor(); // 0x06000F57
    }

    // Token: 0x0200032B | TypeDefIndex: 810
    public sealed class NullableForceUInt32BlockFormatter : Type#13883, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41020 Instance; // 0x0400088F
        private System.Void .ctor(); // 0x06000F58
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19238 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F59
        public virtual Type#19238 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F5A
        private static System.Void .cctor(); // 0x06000F5B
    }

    // Token: 0x0200032C | TypeDefIndex: 811
    public sealed class ForceUInt32BlockArrayFormatter : Type#13904, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33466 Instance; // 0x04000890
        private System.Void .ctor(); // 0x06000F5C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26818 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F5D
        public virtual Type#26818 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F5E
        private static System.Void .cctor(); // 0x06000F5F
    }

    // Token: 0x0200032D | TypeDefIndex: 812
    public sealed class ForceUInt64BlockFormatter : Type#14000, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33472 Instance; // 0x04000891
        private System.Void .ctor(); // 0x06000F60
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.UInt64 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F61
        public virtual System.UInt64 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F62
        private static System.Void .cctor(); // 0x06000F63
    }

    // Token: 0x0200032E | TypeDefIndex: 813
    public sealed class NullableForceUInt64BlockFormatter : Type#13884, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41022 Instance; // 0x04000892
        private System.Void .ctor(); // 0x06000F64
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19240 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F65
        public virtual Type#19240 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F66
        private static System.Void .cctor(); // 0x06000F67
    }

    // Token: 0x0200032F | TypeDefIndex: 814
    public sealed class ForceUInt64BlockArrayFormatter : Type#13905, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33470 Instance; // 0x04000893
        private System.Void .ctor(); // 0x06000F68
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26828 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F69
        public virtual Type#26828 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F6A
        private static System.Void .cctor(); // 0x06000F6B
    }

    // Token: 0x02000330 | TypeDefIndex: 815
    public sealed class ForceByteBlockFormatter : Type#13922, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33432 Instance; // 0x04000894
        private System.Void .ctor(); // 0x06000F6C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Byte value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F6D
        public virtual System.Byte Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F6E
        private static System.Void .cctor(); // 0x06000F6F
    }

    // Token: 0x02000331 | TypeDefIndex: 816
    public sealed class NullableForceByteBlockFormatter : Type#13871, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41008 Instance; // 0x04000895
        private System.Void .ctor(); // 0x06000F70
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19033 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F71
        public virtual Type#19033 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F72
        private static System.Void .cctor(); // 0x06000F73
    }

    // Token: 0x02000332 | TypeDefIndex: 817
    public sealed class ForceSByteBlockFormatter : Type#13978, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33454 Instance; // 0x04000896
        private System.Void .ctor(); // 0x06000F74
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.SByte value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F75
        public virtual System.SByte Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F76
        private static System.Void .cctor(); // 0x06000F77
    }

    // Token: 0x02000333 | TypeDefIndex: 818
    public sealed class NullableForceSByteBlockFormatter : Type#13880, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41016 Instance; // 0x04000897
        private System.Void .ctor(); // 0x06000F78
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19204 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F79
        public virtual Type#19204 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F7A
        private static System.Void .cctor(); // 0x06000F7B
    }

    // Token: 0x02000334 | TypeDefIndex: 819
    public sealed class ForceSByteBlockArrayFormatter : Type#13900, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#33452 Instance; // 0x04000898
        private System.Void .ctor(); // 0x06000F7C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26622 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F7D
        public virtual Type#26622 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F7E
        private static System.Void .cctor(); // 0x06000F7F
    }

    // Token: 0x02000335 | TypeDefIndex: 820
    public sealed class IgnoreFormatter`1 : Type#13819, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#2338 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F80
        public virtual Type#2338 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F81
        public System.Void .ctor(); // 0x06000F82
    }

    // Token: 0x02000336 | TypeDefIndex: 821
    public interface IMessagePackFormatter
    {
    }

    // Token: 0x02000337 | TypeDefIndex: 822
    public interface IMessagePackFormatter`1 : MessagePack.Formatters.IMessagePackFormatter
    {
        System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#2282 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F83
        Type#2282 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F84
    }

    // Token: 0x02000338 | TypeDefIndex: 823
    public sealed class TwoDimentionalArrayFormatter`1 : Type#13906, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38124 ArrayLength; // 0x04000899
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#27096 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F85
        public virtual Type#27096 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F86
        public System.Void .ctor(); // 0x06000F87
    }

    // Token: 0x02000339 | TypeDefIndex: 824
    public sealed class ThreeDimentionalArrayFormatter`1 : Type#13907, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38124 ArrayLength; // 0x0400089A
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#27101 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F88
        public virtual Type#27101 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F89
        public System.Void .ctor(); // 0x06000F8A
    }

    // Token: 0x0200033A | TypeDefIndex: 825
    public sealed class FourDimentionalArrayFormatter`1 : Type#13908, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38124 ArrayLength; // 0x0400089B
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#27102 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F8B
        public virtual Type#27102 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F8C
        public System.Void .ctor(); // 0x06000F8D
    }

    // Token: 0x0200033B | TypeDefIndex: 826
    public sealed class NullableFormatter`1 : Type#13868, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19003 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F8E
        public virtual Type#19003 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F8F
        public System.Void .ctor(); // 0x06000F90
    }

    // Token: 0x0200033C | TypeDefIndex: 827
    public sealed class StaticNullableFormatter`1 : Type#13869, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13823 underlyingFormatter; // 0x0400089C
        public System.Void .ctor(Type#13822 underlyingFormatter); // 0x06000F91
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19005 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F92
        public virtual Type#19005 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F93
    }

    // Token: 0x0200033D | TypeDefIndex: 828
    public sealed class NativeDateTimeFormatter : Type#13927, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#40605 Instance; // 0x0400089D
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.DateTime value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F94
        public virtual System.DateTime Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F95
        public System.Void .ctor(); // 0x06000F96
        private static System.Void .cctor(); // 0x06000F97
    }

    // Token: 0x0200033E | TypeDefIndex: 829
    public sealed class NativeDateTimeArrayFormatter : Type#13894, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#40603 Instance; // 0x0400089E
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26092 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F98
        public virtual Type#26092 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F99
        public System.Void .ctor(); // 0x06000F9A
        private static System.Void .cctor(); // 0x06000F9B
    }

    // Token: 0x0200033F | TypeDefIndex: 830
    public sealed class OldSpecStringFormatter : Type#13986, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41382 Instance; // 0x0400089F
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.String value, MessagePack.IFormatterResolver formatterResolver); // 0x06000F9C
        public virtual System.String Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000F9D
        public System.Void .ctor(); // 0x06000F9E
        private static System.Void .cctor(); // 0x06000F9F
    }

    // Token: 0x02000340 | TypeDefIndex: 831
    public sealed class OldSpecBinaryFormatter : Type#13892, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41378 Instance; // 0x040008A0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#25965 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FA0
        public virtual Type#25965 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FA1
        public System.Void .ctor(); // 0x06000FA2
        private static System.Void .cctor(); // 0x06000FA3
    }

    // Token: 0x02000341 | TypeDefIndex: 832
    public sealed class Int16Formatter : Type#13950, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38094 Instance; // 0x040008A1
        private System.Void .ctor(); // 0x06000FA4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Int16 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FA5
        public virtual System.Int16 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FA6
        private static System.Void .cctor(); // 0x06000FA7
    }

    // Token: 0x02000342 | TypeDefIndex: 833
    public sealed class NullableInt16Formatter : Type#13875, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41025 Instance; // 0x040008A2
        private System.Void .ctor(); // 0x06000FA8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19130 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FA9
        public virtual Type#19130 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FAA
        private static System.Void .cctor(); // 0x06000FAB
    }

    // Token: 0x02000343 | TypeDefIndex: 834
    public sealed class Int16ArrayFormatter : Type#13896, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38089 Instance; // 0x040008A3
        private System.Void .ctor(); // 0x06000FAC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26373 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FAD
        public virtual Type#26373 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FAE
        private static System.Void .cctor(); // 0x06000FAF
    }

    // Token: 0x02000344 | TypeDefIndex: 835
    public sealed class Int32Formatter : Type#13951, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38134 Instance; // 0x040008A4
        private System.Void .ctor(); // 0x06000FB0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Int32 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FB1
        public virtual System.Int32 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FB2
        private static System.Void .cctor(); // 0x06000FB3
    }

    // Token: 0x02000345 | TypeDefIndex: 836
    public sealed class NullableInt32Formatter : Type#13876, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41027 Instance; // 0x040008A5
        private System.Void .ctor(); // 0x06000FB4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19131 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FB5
        public virtual Type#19131 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FB6
        private static System.Void .cctor(); // 0x06000FB7
    }

    // Token: 0x02000346 | TypeDefIndex: 837
    public sealed class Int32ArrayFormatter : Type#13897, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38129 Instance; // 0x040008A6
        private System.Void .ctor(); // 0x06000FB8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26378 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FB9
        public virtual Type#26378 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FBA
        private static System.Void .cctor(); // 0x06000FBB
    }

    // Token: 0x02000347 | TypeDefIndex: 838
    public sealed class Int64Formatter : Type#13952, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38163 Instance; // 0x040008A7
        private System.Void .ctor(); // 0x06000FBC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Int64 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FBD
        public virtual System.Int64 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FBE
        private static System.Void .cctor(); // 0x06000FBF
    }

    // Token: 0x02000348 | TypeDefIndex: 839
    public sealed class NullableInt64Formatter : Type#13877, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41029 Instance; // 0x040008A8
        private System.Void .ctor(); // 0x06000FC0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19140 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FC1
        public virtual Type#19140 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FC2
        private static System.Void .cctor(); // 0x06000FC3
    }

    // Token: 0x02000349 | TypeDefIndex: 840
    public sealed class Int64ArrayFormatter : Type#13898, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#38158 Instance; // 0x040008A9
        private System.Void .ctor(); // 0x06000FC4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26396 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FC5
        public virtual Type#26396 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FC6
        private static System.Void .cctor(); // 0x06000FC7
    }

    // Token: 0x0200034A | TypeDefIndex: 841
    public sealed class UInt16Formatter : Type#13998, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#48184 Instance; // 0x040008AA
        private System.Void .ctor(); // 0x06000FC8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.UInt16 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FC9
        public virtual System.UInt16 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FCA
        private static System.Void .cctor(); // 0x06000FCB
    }

    // Token: 0x0200034B | TypeDefIndex: 842
    public sealed class NullableUInt16Formatter : Type#13882, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41042 Instance; // 0x040008AB
        private System.Void .ctor(); // 0x06000FCC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19237 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FCD
        public virtual Type#19237 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FCE
        private static System.Void .cctor(); // 0x06000FCF
    }

    // Token: 0x0200034C | TypeDefIndex: 843
    public sealed class UInt16ArrayFormatter : Type#13903, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#48179 Instance; // 0x040008AC
        private System.Void .ctor(); // 0x06000FD0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26813 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FD1
        public virtual Type#26813 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FD2
        private static System.Void .cctor(); // 0x06000FD3
    }

    // Token: 0x0200034D | TypeDefIndex: 844
    public sealed class UInt32Formatter : Type#13999, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#48216 Instance; // 0x040008AD
        private System.Void .ctor(); // 0x06000FD4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.UInt32 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FD5
        public virtual System.UInt32 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FD6
        private static System.Void .cctor(); // 0x06000FD7
    }

    // Token: 0x0200034E | TypeDefIndex: 845
    public sealed class NullableUInt32Formatter : Type#13883, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41044 Instance; // 0x040008AE
        private System.Void .ctor(); // 0x06000FD8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19238 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FD9
        public virtual Type#19238 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FDA
        private static System.Void .cctor(); // 0x06000FDB
    }

    // Token: 0x0200034F | TypeDefIndex: 846
    public sealed class UInt32ArrayFormatter : Type#13904, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#48211 Instance; // 0x040008AF
        private System.Void .ctor(); // 0x06000FDC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26818 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FDD
        public virtual Type#26818 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FDE
        private static System.Void .cctor(); // 0x06000FDF
    }

    // Token: 0x02000350 | TypeDefIndex: 847
    public sealed class UInt64Formatter : Type#14000, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#48243 Instance; // 0x040008B0
        private System.Void .ctor(); // 0x06000FE0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.UInt64 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FE1
        public virtual System.UInt64 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FE2
        private static System.Void .cctor(); // 0x06000FE3
    }

    // Token: 0x02000351 | TypeDefIndex: 848
    public sealed class NullableUInt64Formatter : Type#13884, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41046 Instance; // 0x040008B1
        private System.Void .ctor(); // 0x06000FE4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19240 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FE5
        public virtual Type#19240 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FE6
        private static System.Void .cctor(); // 0x06000FE7
    }

    // Token: 0x02000352 | TypeDefIndex: 849
    public sealed class UInt64ArrayFormatter : Type#13905, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#48238 Instance; // 0x040008B2
        private System.Void .ctor(); // 0x06000FE8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26828 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FE9
        public virtual Type#26828 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FEA
        private static System.Void .cctor(); // 0x06000FEB
    }

    // Token: 0x02000353 | TypeDefIndex: 850
    public sealed class SingleFormatter : Type#13982, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#44834 Instance; // 0x040008B3
        private System.Void .ctor(); // 0x06000FEC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Single value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FED
        public virtual System.Single Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FEE
        private static System.Void .cctor(); // 0x06000FEF
    }

    // Token: 0x02000354 | TypeDefIndex: 851
    public sealed class NullableSingleFormatter : Type#13881, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41036 Instance; // 0x040008B4
        private System.Void .ctor(); // 0x06000FF0
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19205 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FF1
        public virtual Type#19205 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FF2
        private static System.Void .cctor(); // 0x06000FF3
    }

    // Token: 0x02000355 | TypeDefIndex: 852
    public sealed class SingleArrayFormatter : Type#13901, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#44826 Instance; // 0x040008B5
        private System.Void .ctor(); // 0x06000FF4
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26652 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FF5
        public virtual Type#26652 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FF6
        private static System.Void .cctor(); // 0x06000FF7
    }

    // Token: 0x02000356 | TypeDefIndex: 853
    public sealed class DoubleFormatter : Type#13932, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#32048 Instance; // 0x040008B6
        private System.Void .ctor(); // 0x06000FF8
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Double value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FF9
        public virtual System.Double Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FFA
        private static System.Void .cctor(); // 0x06000FFB
    }

    // Token: 0x02000357 | TypeDefIndex: 854
    public sealed class NullableDoubleFormatter : Type#13874, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41005 Instance; // 0x040008B7
        private System.Void .ctor(); // 0x06000FFC
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19085 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000FFD
        public virtual Type#19085 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000FFE
        private static System.Void .cctor(); // 0x06000FFF
    }

    // Token: 0x02000358 | TypeDefIndex: 855
    public sealed class DoubleArrayFormatter : Type#13895, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#32041 Instance; // 0x040008B8
        private System.Void .ctor(); // 0x06001000
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26117 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001001
        public virtual Type#26117 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001002
        private static System.Void .cctor(); // 0x06001003
    }

    // Token: 0x02000359 | TypeDefIndex: 856
    public sealed class BooleanFormatter : Type#13916, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28985 Instance; // 0x040008B9
        private System.Void .ctor(); // 0x06001004
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Boolean value, MessagePack.IFormatterResolver formatterResolver); // 0x06001005
        public virtual System.Boolean Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001006
        private static System.Void .cctor(); // 0x06001007
    }

    // Token: 0x0200035A | TypeDefIndex: 857
    public sealed class NullableBooleanFormatter : Type#13870, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#40987 Instance; // 0x040008BA
        private System.Void .ctor(); // 0x06001008
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19023 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001009
        public virtual Type#19023 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600100A
        private static System.Void .cctor(); // 0x0600100B
    }

    // Token: 0x0200035B | TypeDefIndex: 858
    public sealed class BooleanArrayFormatter : Type#13891, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#28977 Instance; // 0x040008BB
        private System.Void .ctor(); // 0x0600100C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#25944 value, MessagePack.IFormatterResolver formatterResolver); // 0x0600100D
        public virtual Type#25944 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600100E
        private static System.Void .cctor(); // 0x0600100F
    }

    // Token: 0x0200035C | TypeDefIndex: 859
    public sealed class ByteFormatter : Type#13922, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#29275 Instance; // 0x040008BC
        private System.Void .ctor(); // 0x06001010
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Byte value, MessagePack.IFormatterResolver formatterResolver); // 0x06001011
        public virtual System.Byte Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001012
        private static System.Void .cctor(); // 0x06001013
    }

    // Token: 0x0200035D | TypeDefIndex: 860
    public sealed class NullableByteFormatter : Type#13871, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#40989 Instance; // 0x040008BD
        private System.Void .ctor(); // 0x06001014
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19033 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001015
        public virtual Type#19033 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001016
        private static System.Void .cctor(); // 0x06001017
    }

    // Token: 0x0200035E | TypeDefIndex: 861
    public sealed class SByteFormatter : Type#13978, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#43994 Instance; // 0x040008BE
        private System.Void .ctor(); // 0x06001018
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.SByte value, MessagePack.IFormatterResolver formatterResolver); // 0x06001019
        public virtual System.SByte Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600101A
        private static System.Void .cctor(); // 0x0600101B
    }

    // Token: 0x0200035F | TypeDefIndex: 862
    public sealed class NullableSByteFormatter : Type#13880, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41034 Instance; // 0x040008BF
        private System.Void .ctor(); // 0x0600101C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19204 value, MessagePack.IFormatterResolver formatterResolver); // 0x0600101D
        public virtual Type#19204 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600101E
        private static System.Void .cctor(); // 0x0600101F
    }

    // Token: 0x02000360 | TypeDefIndex: 863
    public sealed class SByteArrayFormatter : Type#13900, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#43989 Instance; // 0x040008C0
        private System.Void .ctor(); // 0x06001020
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26622 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001021
        public virtual Type#26622 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001022
        private static System.Void .cctor(); // 0x06001023
    }

    // Token: 0x02000361 | TypeDefIndex: 864
    public sealed class CharFormatter : Type#13924, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#29733 Instance; // 0x040008C1
        private System.Void .ctor(); // 0x06001024
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Char value, MessagePack.IFormatterResolver formatterResolver); // 0x06001025
        public virtual System.Char Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001026
        private static System.Void .cctor(); // 0x06001027
    }

    // Token: 0x02000362 | TypeDefIndex: 865
    public sealed class NullableCharFormatter : Type#13872, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#40991 Instance; // 0x040008C2
        private System.Void .ctor(); // 0x06001028
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19037 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001029
        public virtual Type#19037 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600102A
        private static System.Void .cctor(); // 0x0600102B
    }

    // Token: 0x02000363 | TypeDefIndex: 866
    public sealed class CharArrayFormatter : Type#13893, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#29724 Instance; // 0x040008C3
        private System.Void .ctor(); // 0x0600102C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26006 value, MessagePack.IFormatterResolver formatterResolver); // 0x0600102D
        public virtual Type#26006 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600102E
        private static System.Void .cctor(); // 0x0600102F
    }

    // Token: 0x02000364 | TypeDefIndex: 867
    public sealed class DateTimeFormatter : Type#13927, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#31387 Instance; // 0x040008C4
        private System.Void .ctor(); // 0x06001030
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.DateTime value, MessagePack.IFormatterResolver formatterResolver); // 0x06001031
        public virtual System.DateTime Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001032
        private static System.Void .cctor(); // 0x06001033
    }

    // Token: 0x02000365 | TypeDefIndex: 868
    public sealed class NullableDateTimeFormatter : Type#13873, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41003 Instance; // 0x040008C5
        private System.Void .ctor(); // 0x06001034
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19066 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001035
        public virtual Type#19066 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001036
        private static System.Void .cctor(); // 0x06001037
    }

    // Token: 0x02000366 | TypeDefIndex: 869
    public sealed class DateTimeArrayFormatter : Type#13894, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#31370 Instance; // 0x040008C6
        private System.Void .ctor(); // 0x06001038
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26092 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001039
        public virtual Type#26092 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600103A
        private static System.Void .cctor(); // 0x0600103B
    }

    // Token: 0x02000367 | TypeDefIndex: 870
    public sealed class PrimitiveObjectFormatter : Type#13958, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13959 Instance; // 0x040008C7
        Type#8584 typeToJumpCode; // 0x040008C8
        private System.Void .ctor(); // 0x0600103C
        public static System.Boolean IsSupportedType(System.Type type, System.Reflection.TypeInfo typeInfo, System.Object value); // 0x0600103D
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Object value, MessagePack.IFormatterResolver formatterResolver); // 0x0600103E
        public virtual System.Object Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600103F
        private static System.Void .cctor(); // 0x06001040
    }

    // Token: 0x02000368 | TypeDefIndex: 871
    public sealed class ByteArrayFormatter : Type#13892, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#29261 Instance; // 0x040008C9
        private System.Void .ctor(); // 0x06001041
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#25965 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001042
        public virtual Type#25965 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001043
        private static System.Void .cctor(); // 0x06001044
    }

    // Token: 0x02000369 | TypeDefIndex: 872
    public sealed class NullableStringFormatter : Type#13986, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41040 Instance; // 0x040008CA
        private System.Void .ctor(); // 0x06001045
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.String value, MessagePack.IFormatterResolver typeResolver); // 0x06001046
        public virtual System.String Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver typeResolver, Type#24658 readSize); // 0x06001047
        private static System.Void .cctor(); // 0x06001048
    }

    // Token: 0x0200036A | TypeDefIndex: 873
    public sealed class NullableStringArrayFormatter : Type#13902, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41038 Instance; // 0x040008CB
        private System.Void .ctor(); // 0x06001049
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26702 value, MessagePack.IFormatterResolver typeResolver); // 0x0600104A
        public virtual Type#26702 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver typeResolver, Type#24658 readSize); // 0x0600104B
        private static System.Void .cctor(); // 0x0600104C
    }

    // Token: 0x0200036B | TypeDefIndex: 874
    public sealed class DecimalFormatter : Type#13930, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#31491 Instance; // 0x040008CC
        private System.Void .ctor(); // 0x0600104D
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Decimal value, MessagePack.IFormatterResolver formatterResolver); // 0x0600104E
        public virtual System.Decimal Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600104F
        private static System.Void .cctor(); // 0x06001050
    }

    // Token: 0x0200036C | TypeDefIndex: 875
    public sealed class TimeSpanFormatter : Type#13993, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13994 Instance; // 0x040008CD
        private System.Void .ctor(); // 0x06001051
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.TimeSpan value, MessagePack.IFormatterResolver formatterResolver); // 0x06001052
        public virtual System.TimeSpan Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001053
        private static System.Void .cctor(); // 0x06001054
    }

    // Token: 0x0200036D | TypeDefIndex: 876
    public sealed class DateTimeOffsetFormatter : Type#13928, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13929 Instance; // 0x040008CE
        private System.Void .ctor(); // 0x06001055
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.DateTimeOffset value, MessagePack.IFormatterResolver formatterResolver); // 0x06001056
        public virtual System.DateTimeOffset Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001057
        private static System.Void .cctor(); // 0x06001058
    }

    // Token: 0x0200036E | TypeDefIndex: 877
    public sealed class GuidFormatter : Type#13942, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13943 Instance; // 0x040008CF
        private System.Void .ctor(); // 0x06001059
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Guid value, MessagePack.IFormatterResolver formatterResolver); // 0x0600105A
        public virtual System.Guid Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600105B
        private static System.Void .cctor(); // 0x0600105C
    }

    // Token: 0x0200036F | TypeDefIndex: 878
    public sealed class UriFormatter : Type#14004, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#14005 Instance; // 0x040008D0
        private System.Void .ctor(); // 0x0600105D
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Uri value, MessagePack.IFormatterResolver formatterResolver); // 0x0600105E
        public virtual System.Uri Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600105F
        private static System.Void .cctor(); // 0x06001060
    }

    // Token: 0x02000370 | TypeDefIndex: 879
    public sealed class VersionFormatter : Type#14011, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#14012 Instance; // 0x040008D1
        private System.Void .ctor(); // 0x06001061
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Version value, MessagePack.IFormatterResolver formatterResolver); // 0x06001062
        public virtual System.Version Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001063
        private static System.Void .cctor(); // 0x06001064
    }

    // Token: 0x02000371 | TypeDefIndex: 880
    public sealed class KeyValuePairFormatter`2 : Type#13865, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#16982 value, MessagePack.IFormatterResolver formatterResolver); // 0x06001065
        public virtual Type#16982 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001066
        public System.Void .ctor(); // 0x06001067
    }

    // Token: 0x02000372 | TypeDefIndex: 881
    public sealed class StringBuilderFormatter : Type#13987, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13988 Instance; // 0x040008D2
        private System.Void .ctor(); // 0x06001068
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Text.StringBuilder value, MessagePack.IFormatterResolver formatterResolver); // 0x06001069
        public virtual System.Text.StringBuilder Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600106A
        private static System.Void .cctor(); // 0x0600106B
    }

    // Token: 0x02000373 | TypeDefIndex: 882
    public sealed class BitArrayFormatter : Type#13911, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13912 Instance; // 0x040008D3
        private System.Void .ctor(); // 0x0600106C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, System.Collections.BitArray value, MessagePack.IFormatterResolver formatterResolver); // 0x0600106D
        public virtual System.Collections.BitArray Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600106E
        private static System.Void .cctor(); // 0x0600106F
    }

    // Token: 0x02000374 | TypeDefIndex: 883
    public class NilFormatter : Type#13956, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13957 Instance; // 0x040008D4
        private System.Void .ctor(); // 0x06001070
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, MessagePack.Nil value, MessagePack.IFormatterResolver typeResolver); // 0x06001071
        public virtual MessagePack.Nil Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver typeResolver, Type#24658 readSize); // 0x06001072
        private static System.Void .cctor(); // 0x06001073
    }

    // Token: 0x02000375 | TypeDefIndex: 884
    public class NullableNilFormatter : Type#13878, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#13879 Instance; // 0x040008D5
        private System.Void .ctor(); // 0x06001074
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#19171 value, MessagePack.IFormatterResolver typeResolver); // 0x06001075
        public virtual Type#19171 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver typeResolver, Type#24658 readSize); // 0x06001076
        private static System.Void .cctor(); // 0x06001077
    }

}