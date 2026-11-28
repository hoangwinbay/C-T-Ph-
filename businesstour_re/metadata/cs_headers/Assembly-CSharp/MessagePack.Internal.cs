// Assembly: Assembly-CSharp.dll

namespace MessagePack.Internal
{
    // Token: 0x020002B0 | TypeDefIndex: 687
    internal sealed class BufferPool : Type#7294
    {
        Type#29089 Default; // 0x04000773
        public System.Void .ctor(System.Int32 bufferLength); // 0x06000D43
        private static System.Void .cctor(); // 0x06000D44
    }

    // Token: 0x020002B1 | TypeDefIndex: 688
    internal class ArrayPool`1
    {
        Type#38110 bufferLength; // 0x04000774
        Type#41090 gate; // 0x04000775
        Type#38101 index; // 0x04000776
        Type#25869 buffers; // 0x04000777
        public System.Void .ctor(System.Int32 bufferLength); // 0x06000D45
        public Type#25508 Rent(); // 0x06000D46
        public System.Void Return(Type#25508 array); // 0x06000D47
    }

    // Token: 0x020002B2 | TypeDefIndex: 694
    public class AutomataDictionary : Type#12283, System.Collections.IEnumerable
    {
        Type#51540 root; // 0x04000778
        public System.Void .ctor(); // 0x06000D48
        public System.Void Add(System.String str, System.Int32 value); // 0x06000D49
        public System.Boolean TryGetValueSafe(Type#7312 key, Type#24658 value); // 0x06000D4A
        public virtual System.String ToString(); // 0x06000D4B
        private static System.Void ToStringCore(Type#12543 nexts, System.Text.StringBuilder sb, System.Int32 depth); // 0x06000D4C
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000D4D
        public virtual Type#12769 GetEnumerator(); // 0x06000D4E
        private static Type#12283 YieldCore(Type#12543 nexts); // 0x06000D4F
        public System.Void EmitMatch(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder p, System.Reflection.Emit.LocalBuilder rest, System.Reflection.Emit.LocalBuilder key, Type#6121 onFound, System.Action onNotFound); // 0x06000D50

        // Token: 0x020002B3 | TypeDefIndex: 692
        private class AutomataNode : Type#11476
        {
            Type#26922 emptyNodes; // 0x04000779
            Type#26833 emptyKeys; // 0x0400077A
            Type#48226 Key; // 0x0400077B
            Type#38105 Value; // 0x0400077C
            Type#45727 originalKey; // 0x0400077D
            Type#26921 nexts; // 0x0400077E
            Type#26829 nextKeys; // 0x0400077F
            Type#38101 count; // 0x04000780
            System.Boolean HasChildren { get; } // 0x1700013D
            public System.Boolean get_HasChildren(); // 0x06000D51
            public System.Void .ctor(System.UInt64 key); // 0x06000D52
            public AutomataNode Add(System.UInt64 key); // 0x06000D53
            public AutomataNode Add(System.UInt64 key, System.Int32 value, System.String originalKey); // 0x06000D54
            public AutomataNode SearchNextSafe(Type#25965 p, Type#24656 offset, Type#24656 rest); // 0x06000D55
            internal static System.Int32 BinarySearch(Type#26828 array, System.Int32 index, System.Int32 length, System.UInt64 value); // 0x06000D56
            public virtual System.Int32 CompareTo(AutomataNode other); // 0x06000D57
            public Type#12543 YieldChildren(); // 0x06000D58
            public System.Void EmitSearchNext(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder p, System.Reflection.Emit.LocalBuilder rest, System.Reflection.Emit.LocalBuilder key, Type#6121 onFound, System.Action onNotFound); // 0x06000D59
            private static System.Void EmitSearchNextCore(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder p, System.Reflection.Emit.LocalBuilder rest, System.Reflection.Emit.LocalBuilder key, Type#6121 onFound, System.Action onNotFound, Type#26920 nexts, System.Int32 count); // 0x06000D5A
            private static System.Void .cctor(); // 0x06000D5B

            // Token: 0x020002B4 | TypeDefIndex: 689
            private sealed class <>c
            {
                Type#59390 <>9; // 0x04000781
                Type#10751 <>9__18_0; // 0x04000782
                Type#10751 <>9__18_1; // 0x04000783
                private static System.Void .cctor(); // 0x06000D5C
                public System.Void .ctor(); // 0x06000D5D
                internal System.Boolean <EmitSearchNextCore>b__18_0(AutomataNode x); // 0x06000D5E
                internal System.Boolean <EmitSearchNextCore>b__18_1(AutomataNode x); // 0x06000D5F
            }

            // Token: 0x020002B5 | TypeDefIndex: 690
            private sealed class <>c__DisplayClass18_0
            {
                Type#36190 il; // 0x04000784
                public System.Void .ctor(); // 0x06000D60
                internal System.Reflection.Emit.Label <EmitSearchNextCore>b__3(System.Int32 _); // 0x06000D61
                internal System.Reflection.Emit.Label <EmitSearchNextCore>b__2(System.Int32 _); // 0x06000D62
            }

            // Token: 0x020002B6 | TypeDefIndex: 691
            private sealed class <YieldChildren>d__16 : Type#12543, System.Collections.IEnumerable, Type#12881, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000785
                Type#51538 <>2__current; // 0x04000786
                Type#38101 <>l__initialThreadId; // 0x04000787
                Type#51539 <>4__this; // 0x04000788
                Type#38101 <i>5__2; // 0x04000789
                AutomataNode System.Collections.Generic.IEnumerator<MessagePack.Internal.AutomataDictionary.AutomataNode>.Current { get; } // 0x1700013E
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700013F
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000D63
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000D64
                private virtual System.Boolean MoveNext(); // 0x06000D65
                private virtual AutomataNode System.Collections.Generic.IEnumerator<MessagePack.Internal.AutomataDictionary.AutomataNode>.get_Current(); // 0x06000D66
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000D67
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000D68
                private virtual Type#12881 System.Collections.Generic.IEnumerable<MessagePack.Internal.AutomataDictionary.AutomataNode>.GetEnumerator(); // 0x06000D69
                private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000D6A
            }
        }

        // Token: 0x020002B7 | TypeDefIndex: 693
        private sealed class <YieldCore>d__8 : Type#12283, System.Collections.IEnumerable, Type#12769, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400078A
            Type#17281 <>2__current; // 0x0400078B
            Type#38101 <>l__initialThreadId; // 0x0400078C
            Type#12544 nexts; // 0x0400078D
            Type#12545 <>3__nexts; // 0x0400078E
            Type#12882 <>7__wrap1; // 0x0400078F
            Type#51538 <item>5__3; // 0x04000790
            Type#12770 <>7__wrap3; // 0x04000791
            Type#17280 System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.Current { get; } // 0x17000140
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000141
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000D6B
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000D6C
            private virtual System.Boolean MoveNext(); // 0x06000D6D
            private System.Void <>m__Finally1(); // 0x06000D6E
            private System.Void <>m__Finally2(); // 0x06000D6F
            private virtual Type#17280 System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.get_Current(); // 0x06000D70
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000D71
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000D72
            private virtual Type#12769 System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.GetEnumerator(); // 0x06000D73
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000D74
        }
    }

    // Token: 0x020002B8 | TypeDefIndex: 696
    public static class AutomataKeyGen
    {
        Type#40111 dynamicGetKeyMethod; // 0x04000792
        Type#41093 gate; // 0x04000793
        Type#32148 dynamicAssembly; // 0x04000794
        public static System.Reflection.MethodInfo GetGetKeyMethod(); // 0x06000D75
        public static System.UInt64 GetKeySafe(Type#25965 bytes, Type#24656 offset, Type#24656 rest); // 0x06000D76
        private static System.Void .cctor(); // 0x06000D77

        // Token: 0x020002B9 | TypeDefIndex: 695
        public sealed class PointerDelegate`1 : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000D78
            public virtual System.UInt64 Invoke(Type#24139 p, Type#24656 rest); // 0x06000D79
            public virtual System.IAsyncResult BeginInvoke(Type#24139 p, Type#24656 rest, System.AsyncCallback callback, System.Object object); // 0x06000D7A
            public virtual System.UInt64 EndInvoke(Type#24139 p, Type#24656 rest, System.IAsyncResult result); // 0x06000D7B
        }
    }

    // Token: 0x020002BA | TypeDefIndex: 697
    public static class ByteArrayComparer
    {
        public static System.Boolean Equals(Type#25965 xs, System.Int32 xsOffset, System.Int32 xsCount, Type#25965 ys); // 0x06000D7C
        public static System.Boolean Equals(Type#25965 xs, System.Int32 xsOffset, System.Int32 xsCount, Type#25965 ys, System.Int32 ysOffset, System.Int32 ysCount); // 0x06000D7D
    }

    // Token: 0x020002BB | TypeDefIndex: 700
    public class ByteArrayStringHashTable : Type#12283, System.Collections.IEnumerable
    {
        Type#25890 buckets; // 0x04000795
        Type#48228 indexFor; // 0x04000796
        public System.Void .ctor(System.Int32 capacity); // 0x06000D7E
        public System.Void .ctor(System.Int32 capacity, System.Single loadFactor); // 0x06000D7F
        public System.Void Add(System.String key, System.Int32 value); // 0x06000D80
        public System.Void Add(Type#25965 key, System.Int32 value); // 0x06000D81
        private System.Boolean TryAddInternal(Type#25965 key, System.Int32 value); // 0x06000D82
        public System.Boolean TryGetValue(Type#7312 key, Type#24658 value); // 0x06000D83
        private static System.UInt64 ByteArrayGetHashCode(Type#25965 x, System.Int32 offset, System.Int32 count); // 0x06000D84
        private static System.Int32 CalculateCapacity(System.Int32 collectionSize, System.Single loadFactor); // 0x06000D85
        public virtual Type#12769 GetEnumerator(); // 0x06000D86
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x06000D87

        // Token: 0x020002BC | TypeDefIndex: 698
        private struct Entry
        {
            Type#25970 Key; // 0x04000797
            Type#38105 Value; // 0x04000798
            public virtual System.String ToString(); // 0x06000D88
        }

        // Token: 0x020002BD | TypeDefIndex: 699
        private sealed class <GetEnumerator>d__10 : Type#12769, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000799
            Type#17281 <>2__current; // 0x0400079A
            Type#29269 <>4__this; // 0x0400079B
            Type#25889 <>7__wrap1; // 0x0400079C
            Type#38101 <>7__wrap2; // 0x0400079D
            Type#26924 <>7__wrap3; // 0x0400079E
            Type#38101 <>7__wrap4; // 0x0400079F
            Type#17280 System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.Current { get; } // 0x17000142
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000143
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000D89
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000D8A
            private virtual System.Boolean MoveNext(); // 0x06000D8B
            private virtual Type#17280 System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.get_Current(); // 0x06000D8C
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000D8D
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000D8E
        }
    }

    // Token: 0x020002BE | TypeDefIndex: 701
    internal class DynamicAssembly
    {
        Type#28016 assemblyBuilder; // 0x040007A0
        Type#40234 moduleBuilder; // 0x040007A1
        Type#41090 gate; // 0x040007A2
        public System.Void .ctor(System.String moduleName); // 0x06000D8F
        public System.Reflection.Emit.TypeBuilder DefineType(System.String name, System.Reflection.TypeAttributes attr); // 0x06000D90
        public System.Reflection.Emit.TypeBuilder DefineType(System.String name, System.Reflection.TypeAttributes attr, System.Type parent); // 0x06000D91
        public System.Reflection.Emit.TypeBuilder DefineType(System.String name, System.Reflection.TypeAttributes attr, System.Type parent, Type#26792 interfaces); // 0x06000D92
    }

    // Token: 0x020002BF | TypeDefIndex: 702
    public static class ExpressionUtility
    {
        private static System.Reflection.MethodInfo GetMethodInfoCore(System.Linq.Expressions.LambdaExpression expression); // 0x06000D93
        public static System.Reflection.MethodInfo GetMethodInfo(Type#9613 expression); // 0x06000D94
        public static System.Reflection.MethodInfo GetMethodInfo(Type#9623 expression); // 0x06000D95
        public static System.Reflection.MethodInfo GetMethodInfo(Type#9615 expression); // 0x06000D96
        public static System.Reflection.MethodInfo GetMethodInfo(Type#9612 expression); // 0x06000D97
        public static System.Reflection.MethodInfo GetMethodInfo(Type#9622 expression); // 0x06000D98
        private static System.Reflection.MemberInfo GetMemberInfoCore(Type#9602 source); // 0x06000D99
        public static System.Reflection.PropertyInfo GetPropertyInfo(Type#9616 expression); // 0x06000D9A
        public static System.Reflection.FieldInfo GetFieldInfo(Type#9614 expression); // 0x06000D9B
    }

    // Token: 0x020002C0 | TypeDefIndex: 703
    internal struct GuidBits
    {
        Type#34596 Value; // 0x040007A3
        Type#29250 Byte0; // 0x040007A4
        Type#29250 Byte1; // 0x040007A5
        Type#29250 Byte2; // 0x040007A6
        Type#29250 Byte3; // 0x040007A7
        Type#29250 Byte4; // 0x040007A8
        Type#29250 Byte5; // 0x040007A9
        Type#29250 Byte6; // 0x040007AA
        Type#29250 Byte7; // 0x040007AB
        Type#29250 Byte8; // 0x040007AC
        Type#29250 Byte9; // 0x040007AD
        Type#29250 Byte10; // 0x040007AE
        Type#29250 Byte11; // 0x040007AF
        Type#29250 Byte12; // 0x040007B0
        Type#29250 Byte13; // 0x040007B1
        Type#29250 Byte14; // 0x040007B2
        Type#29250 Byte15; // 0x040007B3
        Type#25971 byteToHexStringHigh; // 0x040007B4
        Type#25971 byteToHexStringLow; // 0x040007B5
        public System.Void .ctor(Type#24590 value); // 0x06000D9C
        public System.Void .ctor(Type#7312 utf8string); // 0x06000D9D
        private static System.Byte Parse(Type#25965 bytes, System.Int32 highOffset); // 0x06000D9E
        private static System.Byte SwitchParse(System.Byte b); // 0x06000D9F
        public System.Void Write(Type#25965 buffer, System.Int32 offset); // 0x06000DA0
        private static System.Void .cctor(); // 0x06000DA1
    }

    // Token: 0x020002C1 | TypeDefIndex: 704
    internal struct ArgumentField
    {
        Type#38110 i; // 0x040007B6
        Type#28957 ref; // 0x040007B7
        Type#36191 il; // 0x040007B8
        public System.Void .ctor(System.Reflection.Emit.ILGenerator il, System.Int32 i, Type#28971 ref); // 0x06000DA2
        public System.Void .ctor(System.Reflection.Emit.ILGenerator il, System.Int32 i, System.Type type); // 0x06000DA3
        public System.Void EmitLoad(); // 0x06000DA4
        public System.Void EmitLdarg(); // 0x06000DA5
        public System.Void EmitLdarga(); // 0x06000DA6
        public System.Void EmitStore(); // 0x06000DA7
    }

    // Token: 0x020002C2 | TypeDefIndex: 706
    internal static class ILGeneratorExtensions
    {
        public static System.Void EmitLdloc(System.Reflection.Emit.ILGenerator il, System.Int32 index); // 0x06000DA8
        public static System.Void EmitLdloc(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder local); // 0x06000DA9
        public static System.Void EmitStloc(System.Reflection.Emit.ILGenerator il, System.Int32 index); // 0x06000DAA
        public static System.Void EmitStloc(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder local); // 0x06000DAB
        public static System.Void EmitLdloca(System.Reflection.Emit.ILGenerator il, System.Int32 index); // 0x06000DAC
        public static System.Void EmitLdloca(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder local); // 0x06000DAD
        public static System.Void EmitTrue(System.Reflection.Emit.ILGenerator il); // 0x06000DAE
        public static System.Void EmitFalse(System.Reflection.Emit.ILGenerator il); // 0x06000DAF
        public static System.Void EmitBoolean(System.Reflection.Emit.ILGenerator il, System.Boolean value); // 0x06000DB0
        public static System.Void EmitLdc_I4(System.Reflection.Emit.ILGenerator il, System.Int32 value); // 0x06000DB1
        public static System.Void EmitUnboxOrCast(System.Reflection.Emit.ILGenerator il, System.Type type); // 0x06000DB2
        public static System.Void EmitBoxOrDoNothing(System.Reflection.Emit.ILGenerator il, System.Type type); // 0x06000DB3
        public static System.Void EmitLdarg(System.Reflection.Emit.ILGenerator il, System.Int32 index); // 0x06000DB4
        public static System.Void EmitLoadThis(System.Reflection.Emit.ILGenerator il); // 0x06000DB5
        public static System.Void EmitLdarga(System.Reflection.Emit.ILGenerator il, System.Int32 index); // 0x06000DB6
        public static System.Void EmitStarg(System.Reflection.Emit.ILGenerator il, System.Int32 index); // 0x06000DB7
        public static System.Void EmitPop(System.Reflection.Emit.ILGenerator il, System.Int32 count); // 0x06000DB8
        public static System.Void EmitCall(System.Reflection.Emit.ILGenerator il, System.Reflection.MethodInfo methodInfo); // 0x06000DB9
        public static System.Void EmitLdfld(System.Reflection.Emit.ILGenerator il, System.Reflection.FieldInfo fieldInfo); // 0x06000DBA
        public static System.Void EmitLdsfld(System.Reflection.Emit.ILGenerator il, System.Reflection.FieldInfo fieldInfo); // 0x06000DBB
        public static System.Void EmitRet(System.Reflection.Emit.ILGenerator il); // 0x06000DBC
        public static System.Void EmitIntZeroReturn(System.Reflection.Emit.ILGenerator il); // 0x06000DBD
        public static System.Void EmitNullReturn(System.Reflection.Emit.ILGenerator il); // 0x06000DBE
        public static System.Void EmitULong(System.Reflection.Emit.ILGenerator il, System.UInt64 value); // 0x06000DBF
        public static System.Void EmitThrowNotimplemented(System.Reflection.Emit.ILGenerator il); // 0x06000DC0
        public static System.Void EmitIncrementFor(System.Reflection.Emit.ILGenerator il, System.Reflection.Emit.LocalBuilder conditionGreater, Type#6650 emitBody); // 0x06000DC1

        // Token: 0x020002C3 | TypeDefIndex: 705
        private sealed class <>c
        {
            Type#53763 <>9; // 0x040007B9
            Type#10387 <>9__24_0; // 0x040007BA
            private static System.Void .cctor(); // 0x06000DC2
            public System.Void .ctor(); // 0x06000DC3
            internal System.Boolean <EmitThrowNotimplemented>b__24_0(System.Reflection.ConstructorInfo x); // 0x06000DC4
        }
    }

    // Token: 0x020002C4 | TypeDefIndex: 707
    internal static class ReflectionExtensions
    {
        public static System.Boolean IsNullable(System.Reflection.TypeInfo type); // 0x06000DC5
        public static System.Boolean IsPublic(System.Reflection.TypeInfo type); // 0x06000DC6
        public static System.Boolean IsAnonymous(System.Reflection.TypeInfo type); // 0x06000DC7
        public static System.Boolean IsIndexer(System.Reflection.PropertyInfo propertyInfo); // 0x06000DC8
    }

    // Token: 0x020002C5 | TypeDefIndex: 710
    internal class ThreadsafeTypeKeyHashTable`1
    {
        Type#25734 buckets; // 0x040007BB
        Type#38101 size; // 0x040007BC
        Type#41090 writerLock; // 0x040007BD
        Type#44814 loadFactor; // 0x040007BE
        public System.Void .ctor(Type#38122 capacity, Type#44821 loadFactor); // 0x06000DC9
        public System.Boolean TryAdd(System.Type key, Type#2669 value); // 0x06000DCA
        public System.Boolean TryAdd(System.Type key, Type#10719 valueFactory); // 0x06000DCB
        private System.Boolean TryAddInternal(System.Type key, Type#10719 valueFactory, Type#24128 resultingValue); // 0x06000DCC
        private System.Boolean AddToBuckets(Type#25733 buckets, System.Type newKey, Type#8773 newEntryOrNull, Type#10719 valueFactory, Type#24128 resultingValue); // 0x06000DCD
        public System.Boolean TryGetValue(System.Type key, Type#24128 value); // 0x06000DCE
        public Type#2669 GetOrAdd(System.Type key, Type#10719 valueFactory); // 0x06000DCF
        private static System.Int32 CalculateCapacity(System.Int32 collectionSize, System.Single loadFactor); // 0x06000DD0
        private static System.Void VolatileWrite(Type#24238 location, Type#8773 value); // 0x06000DD1
        private static System.Void VolatileWrite(Type#24379 location, Type#25733 value); // 0x06000DD2

        // Token: 0x020002C6 | TypeDefIndex: 708
        private class Entry
        {
            Type#47435 Key; // 0x040007BF
            Type#3533 Value; // 0x040007C0
            Type#38105 Hash; // 0x040007C1
            Type#8774 Next; // 0x040007C2
            public virtual System.String ToString(); // 0x06000DD3
            private System.Int32 Count(); // 0x06000DD4
            public System.Void .ctor(); // 0x06000DD5
        }

        // Token: 0x020002C7 | TypeDefIndex: 709
        private sealed class <>c__DisplayClass5_0
        {
            Type#3531 value; // 0x040007C3
            public System.Void .ctor(); // 0x06000DD6
            internal Type#3530 <TryAdd>b__0(System.Type _); // 0x06000DD7
        }
    }

    // Token: 0x020002C8 | TypeDefIndex: 711
    internal static class LZ4MemoryPool
    {
        Type#25971 lz4buffer; // 0x040007C4
        public static Type#25965 GetBuffer(); // 0x06000DD8
    }

    // Token: 0x020002C9 | TypeDefIndex: 712
    internal static class DateTimeConstants
    {
        Type#31366 UnixEpoch; // 0x040007C5
        Type#38155 BclSecondsAtUnixEpoch; // 0x040007C6
        Type#38125 NanosecondsPerTick; // 0x040007C7
        private static System.Void .cctor(); // 0x06000DD9
    }

    // Token: 0x020002CA | TypeDefIndex: 713
    internal static class InternalMemoryPool
    {
        Type#25971 buffer; // 0x040007C8
        public static Type#25965 GetBuffer(); // 0x06000DDA
    }

    // Token: 0x020002CB | TypeDefIndex: 714
    internal static class BuiltinResolverGetFormatterHelper
    {
        Type#8587 formatterMap; // 0x040007C9
        internal static System.Object GetFormatter(System.Type t); // 0x06000DDB
        private static System.Void .cctor(); // 0x06000DDC
    }

    // Token: 0x020002CC | TypeDefIndex: 716
    internal static class DynamicGenericResolverGetFormatterHelper
    {
        Type#8593 formatterMap; // 0x040007CA
        internal static System.Object GetFormatter(System.Type t); // 0x06000DDD
        private static System.Object CreateInstance(System.Type genericType, Type#26792 genericTypeArguments, Type#26517 arguments); // 0x06000DDE
        private static System.Void .cctor(); // 0x06000DDF

        // Token: 0x020002CD | TypeDefIndex: 715
        private sealed class <>c
        {
            Type#52669 <>9; // 0x040007CB
            Type#10722 <>9__1_2; // 0x040007CC
            Type#10387 <>9__1_3; // 0x040007CD
            Type#10722 <>9__1_4; // 0x040007CE
            Type#10387 <>9__1_5; // 0x040007CF
            Type#10387 <>9__1_0; // 0x040007D0
            Type#10387 <>9__1_1; // 0x040007D1
            private static System.Void .cctor(); // 0x06000DE0
            public System.Void .ctor(); // 0x06000DE1
            internal System.Boolean <GetFormatter>b__1_2(System.Type x); // 0x06000DE2
            internal System.Boolean <GetFormatter>b__1_3(System.Reflection.ConstructorInfo x); // 0x06000DE3
            internal System.Boolean <GetFormatter>b__1_4(System.Type x); // 0x06000DE4
            internal System.Boolean <GetFormatter>b__1_5(System.Reflection.ConstructorInfo x); // 0x06000DE5
            internal System.Boolean <GetFormatter>b__1_0(System.Reflection.ConstructorInfo x); // 0x06000DE6
            internal System.Boolean <GetFormatter>b__1_1(System.Reflection.ConstructorInfo x); // 0x06000DE7
        }
    }

    // Token: 0x020002CE | TypeDefIndex: 745
    internal static class DynamicObjectTypeBuilder
    {
        Type#43353 SubtractFullNameRegex; // 0x040007D2
        Type#38106 nameSequence; // 0x040007D3
        Type#11113 ignoreTypes; // 0x040007D4
        Type#47442 refByte; // 0x040007D5
        Type#47442 refInt; // 0x040007D6
        Type#40116 getFormatterWithVerify; // 0x040007D7
        Type#10723 getSerialize; // 0x040007D8
        Type#10723 getDeserialize; // 0x040007D9
        Type#30565 invalidOperationExceptionConstructor; // 0x040007DA
        Type#40116 onBeforeSerialize; // 0x040007DB
        Type#40116 onAfterDeserialize; // 0x040007DC
        Type#30565 objectCtor; // 0x040007DD
        public static System.Reflection.TypeInfo BuildType(MessagePack.Internal.DynamicAssembly assembly, System.Type type, System.Boolean forceStringKey, System.Boolean contractless); // 0x06000DE8
        public static System.Object BuildFormatterToDynamicMethod(System.Type type, System.Boolean forceStringKey, System.Boolean contractless, System.Boolean allowPrivate); // 0x06000DE9
        private static System.Void BuildConstructor(System.Type type, MessagePack.Internal.ObjectSerializationInfo info, System.Reflection.ConstructorInfo method, System.Reflection.Emit.FieldBuilder stringByteKeysField, System.Reflection.Emit.ILGenerator il); // 0x06000DEA
        private static Type#8668 BuildCustomFormatterField(System.Reflection.Emit.TypeBuilder builder, MessagePack.Internal.ObjectSerializationInfo info, System.Reflection.Emit.ILGenerator il); // 0x06000DEB
        private static System.Void BuildSerialize(System.Type type, MessagePack.Internal.ObjectSerializationInfo info, System.Reflection.Emit.ILGenerator il, System.Action emitStringByteKeys, Type#10904 tryEmitLoadCustomFormatter, System.Int32 firstArgIndex); // 0x06000DEC
        private static System.Void EmitOffsetPlusEqual(System.Reflection.Emit.ILGenerator il, System.Action loadEmit, System.Action emit, MessagePack.Internal.ArgumentField argBytes, MessagePack.Internal.ArgumentField argOffset); // 0x06000DED
        private static System.Void EmitSerializeValue(System.Reflection.Emit.ILGenerator il, System.Reflection.TypeInfo type, EmittableMember member, System.Int32 index, Type#10904 tryEmitLoadCustomFormatter, MessagePack.Internal.ArgumentField argBytes, MessagePack.Internal.ArgumentField argOffset, MessagePack.Internal.ArgumentField argValue, MessagePack.Internal.ArgumentField argResolver); // 0x06000DEE
        private static System.Void BuildDeserialize(System.Type type, MessagePack.Internal.ObjectSerializationInfo info, System.Reflection.Emit.ILGenerator il, Type#10904 tryEmitLoadCustomFormatter, System.Int32 firstArgIndex); // 0x06000DEF
        private static System.Void EmitOffsetPlusReadSize(System.Reflection.Emit.ILGenerator il, MessagePack.Internal.ArgumentField argOffset, MessagePack.Internal.ArgumentField argReadSize); // 0x06000DF0
        private static System.Void EmitDeserializeValue(System.Reflection.Emit.ILGenerator il, DeserializeInfo info, System.Int32 index, Type#10904 tryEmitLoadCustomFormatter, MessagePack.Internal.ArgumentField argBytes, MessagePack.Internal.ArgumentField argOffset, MessagePack.Internal.ArgumentField argResolver, MessagePack.Internal.ArgumentField argReadSize); // 0x06000DF1
        private static System.Reflection.Emit.LocalBuilder EmitNewObject(System.Reflection.Emit.ILGenerator il, System.Type type, MessagePack.Internal.ObjectSerializationInfo info, Type#26957 members); // 0x06000DF2
        private static System.Boolean IsOptimizeTargetType(System.Type type); // 0x06000DF3
        private static System.Void .cctor(); // 0x06000DF4

        // Token: 0x020002CF | TypeDefIndex: 717
        internal static class MessagePackBinaryTypeInfo
        {
            Type#47508 TypeInfo; // 0x040007DE
            Type#40118 GetEncodedStringBytes; // 0x040007DF
            Type#40112 WriteFixedMapHeaderUnsafe; // 0x040007E0
            Type#40112 WriteFixedArrayHeaderUnsafe; // 0x040007E1
            Type#40112 WriteMapHeader; // 0x040007E2
            Type#40112 WriteArrayHeader; // 0x040007E3
            Type#40112 WritePositiveFixedIntUnsafe; // 0x040007E4
            Type#40112 WriteInt32; // 0x040007E5
            Type#40112 WriteBytes; // 0x040007E6
            Type#40112 WriteNil; // 0x040007E7
            Type#40112 ReadBytes; // 0x040007E8
            Type#40112 ReadInt32; // 0x040007E9
            Type#40112 ReadString; // 0x040007EA
            Type#40112 ReadStringSegment; // 0x040007EB
            Type#40112 IsNil; // 0x040007EC
            Type#40112 ReadNextBlock; // 0x040007ED
            Type#40112 WriteStringUnsafe; // 0x040007EE
            Type#40112 WriteStringBytes; // 0x040007EF
            Type#40112 WriteRaw; // 0x040007F0
            Type#40112 ReadArrayHeader; // 0x040007F1
            Type#40112 ReadMapHeader; // 0x040007F2
            private static System.Void .cctor(); // 0x06000DF5
        }

        // Token: 0x020002D0 | TypeDefIndex: 721
        internal static class EmitInfo
        {
            Type#40118 GetTypeFromHandle; // 0x040007F3
            Type#40118 TypeGetProperty; // 0x040007F4
            Type#40118 TypeGetField; // 0x040007F5
            Type#40118 GetCustomAttributeMessagePackFormatterAttribute; // 0x040007F6
            Type#40118 ActivatorCreateInstance; // 0x040007F7
            private static System.Void .cctor(); // 0x06000DF6

            // Token: 0x020002D1 | TypeDefIndex: 719
            internal static class MessagePackFormatterAttr
            {
                Type#40117 FormatterType; // 0x040007F8
                Type#40117 Arguments; // 0x040007F9
                private static System.Void .cctor(); // 0x06000DF7

                // Token: 0x020002D2 | TypeDefIndex: 718
                private sealed class <>c
                {
                    Type#59887 <>9; // 0x040007FA
                    private static System.Void .cctor(); // 0x06000DF8
                    public System.Void .ctor(); // 0x06000DF9
                }
            }

            // Token: 0x020002D3 | TypeDefIndex: 720
            private sealed class <>c
            {
                Type#59473 <>9; // 0x040007FB
                private static System.Void .cctor(); // 0x06000DFA
                public System.Void .ctor(); // 0x06000DFB
            }
        }

        // Token: 0x020002D4 | TypeDefIndex: 722
        private class DeserializeInfo
        {
            Type#55290 <MemberInfo>k__BackingField; // 0x040007FC
            Type#39383 <LocalField>k__BackingField; // 0x040007FD
            Type#38746 <SwitchLabel>k__BackingField; // 0x040007FE
            EmittableMember MemberInfo { get; set; } // 0x17000144
            System.Reflection.Emit.LocalBuilder LocalField { get; set; } // 0x17000145
            System.Reflection.Emit.Label SwitchLabel { get; set; } // 0x17000146
            public EmittableMember get_MemberInfo(); // 0x06000DFC
            public System.Void set_MemberInfo(EmittableMember value); // 0x06000DFD
            public System.Reflection.Emit.LocalBuilder get_LocalField(); // 0x06000DFE
            public System.Void set_LocalField(System.Reflection.Emit.LocalBuilder value); // 0x06000DFF
            public System.Reflection.Emit.Label get_SwitchLabel(); // 0x06000E00
            public System.Void set_SwitchLabel(System.Reflection.Emit.Label value); // 0x06000E01
            public System.Void .ctor(); // 0x06000E02
        }

        // Token: 0x020002D5 | TypeDefIndex: 723
        private sealed class <>c
        {
            Type#52677 <>9; // 0x040007FF
            Type#10766 <>9__4_0; // 0x04000800
            Type#10766 <>9__4_1; // 0x04000801
            Type#10766 <>9__5_0; // 0x04000802
            Type#10766 <>9__5_1; // 0x04000803
            Type#10766 <>9__6_0; // 0x04000804
            Type#10722 <>9__7_0; // 0x04000805
            Type#10603 <>9__7_1; // 0x04000806
            Type#10766 <>9__7_2; // 0x04000807
            Type#10767 <>9__7_3; // 0x04000808
            Type#10766 <>9__7_4; // 0x04000809
            Type#10767 <>9__7_5; // 0x0400080A
            Type#10766 <>9__7_8; // 0x0400080B
            Type#10766 <>9__7_10; // 0x0400080C
            Type#10604 <>9__9_5; // 0x0400080D
            Type#10767 <>9__10_2; // 0x0400080E
            Type#10767 <>9__10_3; // 0x0400080F
            Type#10755 <>9__10_9; // 0x04000810
            Type#10722 <>9__10_1; // 0x04000811
            Type#10603 <>9__10_10; // 0x04000812
            Type#10604 <>9__12_0; // 0x04000813
            Type#10754 <>9__13_1; // 0x04000814
            Type#10754 <>9__13_3; // 0x04000815
            private static System.Void .cctor(); // 0x06000E03
            public System.Void .ctor(); // 0x06000E04
            internal System.Boolean <BuildFormatterToDynamicMethod>b__4_0(EmittableMember x); // 0x06000E05
            internal System.Boolean <BuildFormatterToDynamicMethod>b__4_1(EmittableMember x); // 0x06000E06
            internal System.Boolean <BuildConstructor>b__5_0(EmittableMember x); // 0x06000E07
            internal System.Boolean <BuildConstructor>b__5_1(EmittableMember x); // 0x06000E08
            internal System.Boolean <BuildCustomFormatterField>b__6_0(EmittableMember x); // 0x06000E09
            internal System.Boolean <BuildSerialize>b__7_0(System.Type x); // 0x06000E0A
            internal System.Boolean <BuildSerialize>b__7_1(System.Reflection.MethodInfo x); // 0x06000E0B
            internal System.Boolean <BuildSerialize>b__7_2(EmittableMember x); // 0x06000E0C
            internal System.Int32 <BuildSerialize>b__7_3(EmittableMember x); // 0x06000E0D
            internal System.Boolean <BuildSerialize>b__7_4(EmittableMember x); // 0x06000E0E
            internal System.Int32 <BuildSerialize>b__7_5(EmittableMember x); // 0x06000E0F
            internal System.Boolean <BuildSerialize>b__7_8(EmittableMember x); // 0x06000E10
            internal System.Boolean <BuildSerialize>b__7_10(EmittableMember x); // 0x06000E11
            internal System.Int32 <EmitSerializeValue>b__9_5(System.Reflection.MethodInfo x); // 0x06000E12
            internal System.Int32 <BuildDeserialize>b__10_2(EmittableMember x); // 0x06000E13
            internal System.Int32 <BuildDeserialize>b__10_3(EmittableMember x); // 0x06000E14
            internal System.Reflection.Emit.Label <BuildDeserialize>b__10_9(DeserializeInfo x); // 0x06000E15
            internal System.Boolean <BuildDeserialize>b__10_1(System.Type x); // 0x06000E16
            internal System.Boolean <BuildDeserialize>b__10_10(System.Reflection.MethodInfo x); // 0x06000E17
            internal System.Int32 <EmitDeserializeValue>b__12_0(System.Reflection.MethodInfo x); // 0x06000E18
            internal System.Boolean <EmitNewObject>b__13_1(DeserializeInfo x); // 0x06000E19
            internal System.Boolean <EmitNewObject>b__13_3(DeserializeInfo x); // 0x06000E1A
            internal System.Boolean <.cctor>b__27_0(System.Reflection.MethodInfo x); // 0x06000E1B
            internal System.Reflection.MethodInfo <.cctor>b__27_1(System.Type t); // 0x06000E1C
            internal System.Reflection.MethodInfo <.cctor>b__27_2(System.Type t); // 0x06000E1D
            internal System.Boolean <.cctor>b__27_3(System.Reflection.ConstructorInfo x); // 0x06000E1E
            internal System.Boolean <.cctor>b__27_4(System.Reflection.ConstructorInfo x); // 0x06000E1F
        }

        // Token: 0x020002D6 | TypeDefIndex: 724
        private sealed class <>c__DisplayClass10_0
        {
            Type#36190 il; // 0x04000816
            Type#19150 gotoDefault; // 0x04000817
            Type#27945 argBytes; // 0x04000818
            Type#27945 argOffset; // 0x04000819
            Type#27945 argReadSize; // 0x0400081A
            Type#26958 infoList; // 0x0400081B
            Type#10905 tryEmitLoadCustomFormatter; // 0x0400081C
            Type#27945 argResolver; // 0x0400081D
            public System.Void .ctor(); // 0x06000E20
            internal DeserializeInfo <BuildDeserialize>b__0(EmittableMember item); // 0x06000E21
        }

        // Token: 0x020002D7 | TypeDefIndex: 725
        private sealed class <>c__DisplayClass10_1
        {
            Type#8253 intKeyMap; // 0x0400081E
            Type#52679 CS$<>8__locals1; // 0x0400081F
            public System.Void .ctor(); // 0x06000E22
            internal DeserializeInfo <BuildDeserialize>b__4(System.Int32 x); // 0x06000E23
        }

        // Token: 0x020002D8 | TypeDefIndex: 726
        private sealed class <>c__DisplayClass10_2
        {
            Type#39384 keyArraySegment; // 0x04000820
            Type#39384 buffer; // 0x04000821
            Type#39384 p; // 0x04000822
            Type#39384 rest; // 0x04000823
            Type#28367 automata; // 0x04000824
            Type#39384 longKey; // 0x04000825
            Type#52679 CS$<>8__locals2; // 0x04000826
            public System.Void .ctor(); // 0x06000E24
            internal System.Void <BuildDeserialize>b__5(System.Reflection.Emit.LocalBuilder forILocal); // 0x06000E25
        }

        // Token: 0x020002D9 | TypeDefIndex: 727
        private sealed class <>c__DisplayClass10_3
        {
            Type#38747 loopEnd; // 0x04000827
            Type#38747 readNext; // 0x04000828
            Type#52682 CS$<>8__locals3; // 0x04000829
            public System.Void .ctor(); // 0x06000E26
            internal System.Void <BuildDeserialize>b__6(Type#17280 x); // 0x06000E27
            internal System.Void <BuildDeserialize>b__7(); // 0x06000E28
        }

        // Token: 0x020002DA | TypeDefIndex: 728
        private sealed class <>c__DisplayClass10_4
        {
            Type#39384 key; // 0x0400082A
            Type#38747 switchDefault; // 0x0400082B
            Type#52679 CS$<>8__locals4; // 0x0400082C
            public System.Void .ctor(); // 0x06000E29
            internal System.Void <BuildDeserialize>b__8(System.Reflection.Emit.LocalBuilder forILocal); // 0x06000E2A
        }

        // Token: 0x020002DB | TypeDefIndex: 729
        private sealed class <>c__DisplayClass13_0
        {
            Type#55291 item; // 0x0400082D
            public System.Void .ctor(); // 0x06000E2B
            internal System.Boolean <EmitNewObject>b__0(DeserializeInfo x); // 0x06000E2C
        }

        // Token: 0x020002DC | TypeDefIndex: 730
        private sealed class <>c__DisplayClass13_1
        {
            Type#55291 item; // 0x0400082E
            public System.Void .ctor(); // 0x06000E2D
            internal System.Boolean <EmitNewObject>b__2(DeserializeInfo x); // 0x06000E2E
        }

        // Token: 0x020002DD | TypeDefIndex: 731
        private sealed class <>c__DisplayClass3_0
        {
            Type#33103 stringByteKeysField; // 0x0400082F
            Type#8669 customFormatterLookup; // 0x04000830
            public System.Void .ctor(); // 0x06000E2F
        }

        // Token: 0x020002DE | TypeDefIndex: 732
        private sealed class <>c__DisplayClass3_1
        {
            Type#36190 il; // 0x04000831
            Type#52688 CS$<>8__locals1; // 0x04000832
            public System.Void .ctor(); // 0x06000E30
            internal System.Void <BuildType>b__0(); // 0x06000E31
            internal System.Action <BuildType>b__1(System.Int32 index, EmittableMember member); // 0x06000E32
        }

        // Token: 0x020002DF | TypeDefIndex: 733
        private sealed class <>c__DisplayClass3_2
        {
            Type#33110 fi; // 0x04000833
            Type#52690 CS$<>8__locals2; // 0x04000834
            public System.Void .ctor(); // 0x06000E33
            internal System.Void <BuildType>b__2(); // 0x06000E34
        }

        // Token: 0x020002E0 | TypeDefIndex: 734
        private sealed class <>c__DisplayClass3_3
        {
            Type#36190 il; // 0x04000835
            Type#52688 CS$<>8__locals3; // 0x04000836
            public System.Void .ctor(); // 0x06000E35
            internal System.Action <BuildType>b__3(System.Int32 index, EmittableMember member); // 0x06000E36
        }

        // Token: 0x020002E1 | TypeDefIndex: 735
        private sealed class <>c__DisplayClass3_4
        {
            Type#33110 fi; // 0x04000837
            Type#52693 CS$<>8__locals4; // 0x04000838
            public System.Void .ctor(); // 0x06000E37
            internal System.Void <BuildType>b__4(); // 0x06000E38
        }

        // Token: 0x020002E2 | TypeDefIndex: 736
        private sealed class <>c__DisplayClass4_0
        {
            Type#18117 serializeCustomFormatters; // 0x04000839
            Type#18117 deserializeCustomFormatters; // 0x0400083A
            public System.Void .ctor(); // 0x06000E39
        }

        // Token: 0x020002E3 | TypeDefIndex: 737
        private sealed class <>c__DisplayClass4_1
        {
            Type#36190 il; // 0x0400083B
            Type#52696 CS$<>8__locals1; // 0x0400083C
            public System.Void .ctor(); // 0x06000E3A
            internal System.Void <BuildFormatterToDynamicMethod>b__2(); // 0x06000E3B
            internal System.Action <BuildFormatterToDynamicMethod>b__3(System.Int32 index, EmittableMember member); // 0x06000E3C
        }

        // Token: 0x020002E4 | TypeDefIndex: 738
        private sealed class <>c__DisplayClass4_2
        {
            Type#38105 index; // 0x0400083D
            Type#52698 CS$<>8__locals2; // 0x0400083E
            public System.Void .ctor(); // 0x06000E3D
            internal System.Void <BuildFormatterToDynamicMethod>b__4(); // 0x06000E3E
        }

        // Token: 0x020002E5 | TypeDefIndex: 739
        private sealed class <>c__DisplayClass4_3
        {
            Type#36190 il; // 0x0400083F
            Type#52696 CS$<>8__locals3; // 0x04000840
            public System.Void .ctor(); // 0x06000E3F
            internal System.Action <BuildFormatterToDynamicMethod>b__5(System.Int32 index, EmittableMember member); // 0x06000E40
        }

        // Token: 0x020002E6 | TypeDefIndex: 740
        private sealed class <>c__DisplayClass4_4
        {
            Type#38105 index; // 0x04000841
            Type#52701 CS$<>8__locals4; // 0x04000842
            public System.Void .ctor(); // 0x06000E41
            internal System.Void <BuildFormatterToDynamicMethod>b__6(); // 0x06000E42
        }

        // Token: 0x020002E7 | TypeDefIndex: 741
        private sealed class <>c__DisplayClass7_0
        {
            Type#36190 il; // 0x04000843
            Type#27436 emitStringByteKeys; // 0x04000844
            Type#27436 <>9__7; // 0x04000845
            public System.Void .ctor(); // 0x06000E43
            internal System.Void <BuildSerialize>b__7(); // 0x06000E44
        }

        // Token: 0x020002E8 | TypeDefIndex: 742
        private sealed class <>c__DisplayClass7_1
        {
            Type#38105 maxKey; // 0x04000846
            Type#52704 CS$<>8__locals1; // 0x04000847
            public System.Void .ctor(); // 0x06000E45
            internal System.Void <BuildSerialize>b__6(); // 0x06000E46
        }

        // Token: 0x020002E9 | TypeDefIndex: 743
        private sealed class <>c__DisplayClass7_2
        {
            Type#38105 writeCount; // 0x04000848
            Type#38105 index; // 0x04000849
            Type#52704 CS$<>8__locals2; // 0x0400084A
            Type#27436 <>9__11; // 0x0400084B
            public System.Void .ctor(); // 0x06000E47
            internal System.Void <BuildSerialize>b__9(); // 0x06000E48
            internal System.Void <BuildSerialize>b__11(); // 0x06000E49
        }

        // Token: 0x020002EA | TypeDefIndex: 744
        private sealed class <>c__DisplayClass9_0
        {
            Type#27436 emitter; // 0x0400084C
            Type#27945 argValue; // 0x0400084D
            Type#55291 member; // 0x0400084E
            Type#36190 il; // 0x0400084F
            Type#27945 argResolver; // 0x04000850
            Type#47435 t; // 0x04000851
            public System.Void .ctor(); // 0x06000E4A
            internal System.Void <EmitSerializeValue>b__0(); // 0x06000E4B
            internal System.Void <EmitSerializeValue>b__1(); // 0x06000E4C
            internal System.Void <EmitSerializeValue>b__2(); // 0x06000E4D
            internal System.Void <EmitSerializeValue>b__3(); // 0x06000E4E
            internal System.Void <EmitSerializeValue>b__4(); // 0x06000E4F
        }
    }

    // Token: 0x020002EB | TypeDefIndex: 746
    internal sealed class AnonymousSerializeFunc`1 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000E50
        public virtual System.Int32 Invoke(Type#25876 stringByteKeysField, Type#26517 customFormatters, Type#24383 bytes, System.Int32 offset, Type#1901 value, MessagePack.IFormatterResolver resolver); // 0x06000E51
        public virtual System.IAsyncResult BeginInvoke(Type#25876 stringByteKeysField, Type#26517 customFormatters, Type#24383 bytes, System.Int32 offset, Type#1901 value, MessagePack.IFormatterResolver resolver, System.AsyncCallback callback, System.Object object); // 0x06000E52
        public virtual System.Int32 EndInvoke(Type#24383 bytes, System.IAsyncResult result); // 0x06000E53
    }

    // Token: 0x020002EC | TypeDefIndex: 747
    internal sealed class AnonymousDeserializeFunc`1 : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000E54
        public virtual Type#1899 Invoke(Type#26517 customFormatters, Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver resolver, Type#24658 readSize); // 0x06000E55
        public virtual System.IAsyncResult BeginInvoke(Type#26517 customFormatters, Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver resolver, Type#24658 readSize, System.AsyncCallback callback, System.Object object); // 0x06000E56
        public virtual Type#1899 EndInvoke(Type#24658 readSize, System.IAsyncResult result); // 0x06000E57
    }

    // Token: 0x020002ED | TypeDefIndex: 748
    internal class AnonymousSerializableFormatter`1 : Type#13817, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#25877 stringByteKeysField; // 0x04000852
        Type#26524 serializeCustomFormatters; // 0x04000853
        Type#26524 deserializeCustomFormatters; // 0x04000854
        Type#7282 serialize; // 0x04000855
        Type#7280 deserialize; // 0x04000856
        public System.Void .ctor(Type#25876 stringByteKeysField, Type#26517 serializeCustomFormatters, Type#26517 deserializeCustomFormatters, Type#7281 serialize, Type#7279 deserialize); // 0x06000E58
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#1900 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000E59
        public virtual Type#1900 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000E5A
    }

    // Token: 0x020002EE | TypeDefIndex: 751
    internal class ObjectSerializationInfo
    {
        Type#47432 <Type>k__BackingField; // 0x04000857
        Type#28949 <IsIntKey>k__BackingField; // 0x04000858
        Type#28949 <IsClass>k__BackingField; // 0x04000859
        Type#30561 <BestmatchConstructor>k__BackingField; // 0x0400085A
        Type#27012 <ConstructorParameters>k__BackingField; // 0x0400085B
        Type#27012 <Members>k__BackingField; // 0x0400085C
        System.Type Type { get; set; } // 0x17000147
        System.Boolean IsIntKey { get; set; } // 0x17000148
        System.Boolean IsStringKey { get; } // 0x17000149
        System.Boolean IsClass { get; set; } // 0x1700014A
        System.Boolean IsStruct { get; } // 0x1700014B
        System.Reflection.ConstructorInfo BestmatchConstructor { get; set; } // 0x1700014C
        Type#27011 ConstructorParameters { get; set; } // 0x1700014D
        Type#27011 Members { get; set; } // 0x1700014E
        public System.Type get_Type(); // 0x06000E5B
        public System.Void set_Type(System.Type value); // 0x06000E5C
        public System.Boolean get_IsIntKey(); // 0x06000E5D
        public System.Void set_IsIntKey(System.Boolean value); // 0x06000E5E
        public System.Boolean get_IsStringKey(); // 0x06000E5F
        public System.Boolean get_IsClass(); // 0x06000E60
        public System.Void set_IsClass(System.Boolean value); // 0x06000E61
        public System.Boolean get_IsStruct(); // 0x06000E62
        public System.Reflection.ConstructorInfo get_BestmatchConstructor(); // 0x06000E63
        public System.Void set_BestmatchConstructor(System.Reflection.ConstructorInfo value); // 0x06000E64
        public Type#27011 get_ConstructorParameters(); // 0x06000E65
        public System.Void set_ConstructorParameters(Type#27011 value); // 0x06000E66
        public Type#27011 get_Members(); // 0x06000E67
        public System.Void set_Members(Type#27011 value); // 0x06000E68
        private System.Void .ctor(); // 0x06000E69
        public static MessagePack.Internal.ObjectSerializationInfo CreateOrNull(System.Type type, System.Boolean forceStringKey, System.Boolean contractless, System.Boolean allowPrivate); // 0x06000E6A
        private static System.Boolean TryGetNextConstructor(Type#12800 ctorEnumerator, Type#24507 ctor); // 0x06000E6B

        // Token: 0x020002EF | TypeDefIndex: 749
        public class EmittableMember
        {
            Type#28949 <IsWritable>k__BackingField; // 0x0400085D
            Type#28949 <IsReadable>k__BackingField; // 0x0400085E
            Type#38101 <IntKey>k__BackingField; // 0x0400085F
            Type#45723 <StringKey>k__BackingField; // 0x04000860
            Type#33109 <FieldInfo>k__BackingField; // 0x04000861
            Type#42727 <PropertyInfo>k__BackingField; // 0x04000862
            System.Boolean IsProperty { get; } // 0x1700014F
            System.Boolean IsField { get; } // 0x17000150
            System.Boolean IsWritable { get; set; } // 0x17000151
            System.Boolean IsReadable { get; set; } // 0x17000152
            System.Int32 IntKey { get; set; } // 0x17000153
            System.String StringKey { get; set; } // 0x17000154
            System.Type Type { get; } // 0x17000155
            System.Reflection.FieldInfo FieldInfo { get; set; } // 0x17000156
            System.Reflection.PropertyInfo PropertyInfo { get; set; } // 0x17000157
            System.String Name { get; } // 0x17000158
            System.Boolean IsValueType { get; } // 0x17000159
            public System.Boolean get_IsProperty(); // 0x06000E6C
            public System.Boolean get_IsField(); // 0x06000E6D
            public System.Boolean get_IsWritable(); // 0x06000E6E
            public System.Void set_IsWritable(System.Boolean value); // 0x06000E6F
            public System.Boolean get_IsReadable(); // 0x06000E70
            public System.Void set_IsReadable(System.Boolean value); // 0x06000E71
            public System.Int32 get_IntKey(); // 0x06000E72
            public System.Void set_IntKey(System.Int32 value); // 0x06000E73
            public System.String get_StringKey(); // 0x06000E74
            public System.Void set_StringKey(System.String value); // 0x06000E75
            public System.Type get_Type(); // 0x06000E76
            public System.Reflection.FieldInfo get_FieldInfo(); // 0x06000E77
            public System.Void set_FieldInfo(System.Reflection.FieldInfo value); // 0x06000E78
            public System.Reflection.PropertyInfo get_PropertyInfo(); // 0x06000E79
            public System.Void set_PropertyInfo(System.Reflection.PropertyInfo value); // 0x06000E7A
            public System.String get_Name(); // 0x06000E7B
            public System.Boolean get_IsValueType(); // 0x06000E7C
            public MessagePack.MessagePackFormatterAttribute GetMessagePackFormatterAttribtue(); // 0x06000E7D
            public System.Runtime.Serialization.DataMemberAttribute GetDataMemberAttribute(); // 0x06000E7E
            public System.Void EmitLoadValue(System.Reflection.Emit.ILGenerator il); // 0x06000E7F
            public System.Void EmitStoreValue(System.Reflection.Emit.ILGenerator il); // 0x06000E80
            public System.Void .ctor(); // 0x06000E81
        }

        // Token: 0x020002F0 | TypeDefIndex: 750
        private sealed class <>c
        {
            Type#55288 <>9; // 0x04000863
            Type#10387 <>9__29_0; // 0x04000864
            Type#10387 <>9__29_1; // 0x04000865
            Type#10387 <>9__29_2; // 0x04000866
            Type#10388 <>9__29_3; // 0x04000867
            Type#10301 <>9__29_6; // 0x04000868
            Type#10300 <>9__29_7; // 0x04000869
            Type#10767 <>9__29_4; // 0x0400086A
            Type#10767 <>9__29_5; // 0x0400086B
            private static System.Void .cctor(); // 0x06000E82
            public System.Void .ctor(); // 0x06000E83
            internal System.Boolean <CreateOrNull>b__29_0(System.Reflection.ConstructorInfo x); // 0x06000E84
            internal System.Boolean <CreateOrNull>b__29_1(System.Reflection.ConstructorInfo x); // 0x06000E85
            internal System.Boolean <CreateOrNull>b__29_2(System.Reflection.ConstructorInfo x); // 0x06000E86
            internal System.Int32 <CreateOrNull>b__29_3(System.Reflection.ConstructorInfo x); // 0x06000E87
            internal System.String <CreateOrNull>b__29_6(Type#17301 x); // 0x06000E88
            internal Type#17301 <CreateOrNull>b__29_7(Type#17301 x); // 0x06000E89
            internal System.Int32 <CreateOrNull>b__29_4(EmittableMember x); // 0x06000E8A
            internal System.Int32 <CreateOrNull>b__29_5(EmittableMember x); // 0x06000E8B
        }
    }

    // Token: 0x020002F1 | TypeDefIndex: 752
    internal class MessagePackDynamicObjectResolverException : System.Exception
    {
        public System.Void .ctor(System.String message); // 0x06000E8C
    }

    // Token: 0x020002F2 | TypeDefIndex: 753
    public class RuntimeTypeHandleEqualityComparer : Type#13004
    {
        Type#13005 Default; // 0x0400086C
        private System.Void .ctor(); // 0x06000E8D
        public virtual System.Boolean Equals(System.RuntimeTypeHandle x, System.RuntimeTypeHandle y); // 0x06000E8E
        public virtual System.Int32 GetHashCode(System.RuntimeTypeHandle obj); // 0x06000E8F
        private static System.Void .cctor(); // 0x06000E90
    }

    // Token: 0x020002F3 | TypeDefIndex: 754
    internal class MessagePackDynamicUnionResolverException : System.Exception
    {
        public System.Void .ctor(System.String message); // 0x06000E91
    }

    // Token: 0x020002F4 | TypeDefIndex: 755
    internal static class NativeDateTimeResolverGetFormatterHelper
    {
        internal static System.Object GetFormatter(System.Type t); // 0x06000E92
    }

    // Token: 0x020002F5 | TypeDefIndex: 756
    internal static class OldSpecResolverGetFormatterHelper
    {
        internal static System.Object GetFormatter(System.Type t); // 0x06000E93
    }

    // Token: 0x020002F6 | TypeDefIndex: 757
    internal static class StandardResolverHelper
    {
        Type#26272 DefaultResolvers; // 0x0400086D
        private static System.Void .cctor(); // 0x06000E94
    }

    // Token: 0x020002F7 | TypeDefIndex: 759
    internal sealed class StandardResolverCore : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x0400086E
        Type#26271 resolvers; // 0x0400086F
        private System.Void .ctor(); // 0x06000E95
        public virtual Type#13815 GetFormatter(); // 0x06000E96
        private static System.Void .cctor(); // 0x06000E97

        // Token: 0x020002F8 | TypeDefIndex: 758
        private static class FormatterCache`1
        {
            Type#13847 formatter; // 0x04000870
            private static System.Void .cctor(); // 0x06000E98
        }
    }

    // Token: 0x020002F9 | TypeDefIndex: 761
    internal sealed class ContractlessStandardResolverCore : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x04000871
        Type#26271 resolvers; // 0x04000872
        private System.Void .ctor(); // 0x06000E99
        public virtual Type#13796 GetFormatter(); // 0x06000E9A
        private static System.Void .cctor(); // 0x06000E9B

        // Token: 0x020002FA | TypeDefIndex: 760
        private static class FormatterCache`1
        {
            Type#13830 formatter; // 0x04000873
            private static System.Void .cctor(); // 0x06000E9C
        }
    }

    // Token: 0x020002FB | TypeDefIndex: 763
    internal sealed class StandardResolverAllowPrivateCore : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x04000874
        Type#26271 resolvers; // 0x04000875
        private System.Void .ctor(); // 0x06000E9D
        public virtual Type#13814 GetFormatter(); // 0x06000E9E
        private static System.Void .cctor(); // 0x06000E9F

        // Token: 0x020002FC | TypeDefIndex: 762
        private static class FormatterCache`1
        {
            Type#13846 formatter; // 0x04000876
            private static System.Void .cctor(); // 0x06000EA0
        }
    }

    // Token: 0x020002FD | TypeDefIndex: 765
    internal sealed class ContractlessStandardResolverAllowPrivateCore : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x04000877
        Type#26271 resolvers; // 0x04000878
        private System.Void .ctor(); // 0x06000EA1
        public virtual Type#13795 GetFormatter(); // 0x06000EA2
        private static System.Void .cctor(); // 0x06000EA3

        // Token: 0x020002FE | TypeDefIndex: 764
        private static class FormatterCache`1
        {
            Type#13829 formatter; // 0x04000879
            private static System.Void .cctor(); // 0x06000EA4
        }
    }

}