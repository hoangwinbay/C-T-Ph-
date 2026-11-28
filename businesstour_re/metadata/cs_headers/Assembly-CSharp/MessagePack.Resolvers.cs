// Assembly: Assembly-CSharp.dll

namespace MessagePack.Resolvers
{
    // Token: 0x020001D8 | TypeDefIndex: 472
    public sealed class AttributeFormatterResolver : MessagePack.IFormatterResolver
    {
        Type#35838 Instance; // 0x04000655
        private System.Void .ctor(); // 0x06000ADD
        public virtual Type#13790 GetFormatter(); // 0x06000ADE
        private static System.Void .cctor(); // 0x06000ADF

        // Token: 0x020001D9 | TypeDefIndex: 471
        private static class FormatterCache`1
        {
            Type#13824 formatter; // 0x04000656
            private static System.Void .cctor(); // 0x06000AE0
        }
    }

    // Token: 0x020001DA | TypeDefIndex: 474
    public sealed class BuiltinResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x04000657
        private System.Void .ctor(); // 0x06000AE1
        public virtual Type#13791 GetFormatter(); // 0x06000AE2
        private static System.Void .cctor(); // 0x06000AE3

        // Token: 0x020001DB | TypeDefIndex: 473
        private static class FormatterCache`1
        {
            Type#13825 formatter; // 0x04000658
            private static System.Void .cctor(); // 0x06000AE4
        }
    }

    // Token: 0x020001DC | TypeDefIndex: 476
    public sealed class CompositeResolver : MessagePack.IFormatterResolver
    {
        Type#30341 Instance; // 0x04000659
        Type#28954 isFreezed; // 0x0400065A
        Type#26288 formatters; // 0x0400065B
        Type#26270 resolvers; // 0x0400065C
        private System.Void .ctor(); // 0x06000AE5
        public static System.Void Register(Type#26269 resolvers); // 0x06000AE6
        public static System.Void Register(Type#26287 formatters); // 0x06000AE7
        public static System.Void Register(Type#26287 formatters, Type#26269 resolvers); // 0x06000AE8
        public static System.Void RegisterAndSetAsDefault(Type#26269 resolvers); // 0x06000AE9
        public static System.Void RegisterAndSetAsDefault(Type#26287 formatters); // 0x06000AEA
        public static System.Void RegisterAndSetAsDefault(Type#26287 formatters, Type#26269 resolvers); // 0x06000AEB
        public virtual Type#13792 GetFormatter(); // 0x06000AEC
        private static System.Void .cctor(); // 0x06000AED

        // Token: 0x020001DD | TypeDefIndex: 475
        private static class FormatterCache`1
        {
            Type#13826 formatter; // 0x0400065D
            private static System.Void .cctor(); // 0x06000AEE
        }
    }

    // Token: 0x020001DE | TypeDefIndex: 478
    public sealed class DynamicEnumAsStringResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x0400065E
        private System.Void .ctor(); // 0x06000AEF
        public virtual Type#13799 GetFormatter(); // 0x06000AF0
        private static System.Void .cctor(); // 0x06000AF1

        // Token: 0x020001DF | TypeDefIndex: 477
        private static class FormatterCache`1
        {
            Type#13833 formatter; // 0x0400065F
            private static System.Void .cctor(); // 0x06000AF2
        }
    }

    // Token: 0x020001E0 | TypeDefIndex: 480
    public sealed class DynamicEnumResolver : MessagePack.IFormatterResolver
    {
        Type#32174 Instance; // 0x04000660
        Type#45744 ModuleName; // 0x04000661
        Type#32149 assembly; // 0x04000662
        Type#38106 nameSequence; // 0x04000663
        private System.Void .ctor(); // 0x06000AF3
        private static System.Void .cctor(); // 0x06000AF4
        public virtual Type#13800 GetFormatter(); // 0x06000AF5
        private static System.Reflection.TypeInfo BuildType(System.Type enumType); // 0x06000AF6

        // Token: 0x020001E1 | TypeDefIndex: 479
        private static class FormatterCache`1
        {
            Type#13834 formatter; // 0x04000664
            private static System.Void .cctor(); // 0x06000AF7
        }
    }

    // Token: 0x020001E2 | TypeDefIndex: 482
    public sealed class DynamicGenericResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x04000665
        private System.Void .ctor(); // 0x06000AF8
        public virtual Type#13801 GetFormatter(); // 0x06000AF9
        private static System.Void .cctor(); // 0x06000AFA

        // Token: 0x020001E3 | TypeDefIndex: 481
        private static class FormatterCache`1
        {
            Type#13835 formatter; // 0x04000666
            private static System.Void .cctor(); // 0x06000AFB
        }
    }

    // Token: 0x020001E4 | TypeDefIndex: 484
    public sealed class DynamicObjectResolver : MessagePack.IFormatterResolver
    {
        Type#32185 Instance; // 0x04000667
        Type#45744 ModuleName; // 0x04000668
        Type#32150 assembly; // 0x04000669
        private System.Void .ctor(); // 0x06000AFC
        private static System.Void .cctor(); // 0x06000AFD
        public virtual Type#13802 GetFormatter(); // 0x06000AFE

        // Token: 0x020001E5 | TypeDefIndex: 483
        private static class FormatterCache`1
        {
            Type#13836 formatter; // 0x0400066A
            private static System.Void .cctor(); // 0x06000AFF
        }
    }

    // Token: 0x020001E6 | TypeDefIndex: 486
    public sealed class DynamicObjectResolverAllowPrivate : MessagePack.IFormatterResolver
    {
        Type#32187 Instance; // 0x0400066B
        private System.Void .ctor(); // 0x06000B00
        public virtual Type#13803 GetFormatter(); // 0x06000B01
        private static System.Void .cctor(); // 0x06000B02

        // Token: 0x020001E7 | TypeDefIndex: 485
        private static class FormatterCache`1
        {
            Type#13837 formatter; // 0x0400066C
            private static System.Void .cctor(); // 0x06000B03
        }
    }

    // Token: 0x020001E8 | TypeDefIndex: 488
    public sealed class DynamicContractlessObjectResolver : MessagePack.IFormatterResolver
    {
        Type#32167 Instance; // 0x0400066D
        Type#45744 ModuleName; // 0x0400066E
        Type#32149 assembly; // 0x0400066F
        private System.Void .ctor(); // 0x06000B04
        private static System.Void .cctor(); // 0x06000B05
        public virtual Type#13797 GetFormatter(); // 0x06000B06

        // Token: 0x020001E9 | TypeDefIndex: 487
        private static class FormatterCache`1
        {
            Type#13831 formatter; // 0x04000670
            private static System.Void .cctor(); // 0x06000B07
        }
    }

    // Token: 0x020001EA | TypeDefIndex: 490
    public sealed class DynamicContractlessObjectResolverAllowPrivate : MessagePack.IFormatterResolver
    {
        Type#32169 Instance; // 0x04000671
        public virtual Type#13798 GetFormatter(); // 0x06000B08
        public System.Void .ctor(); // 0x06000B09
        private static System.Void .cctor(); // 0x06000B0A

        // Token: 0x020001EB | TypeDefIndex: 489
        private static class FormatterCache`1
        {
            Type#13832 formatter; // 0x04000672
            private static System.Void .cctor(); // 0x06000B0B
        }
    }

    // Token: 0x020001EC | TypeDefIndex: 497
    public sealed class DynamicUnionResolver : MessagePack.IFormatterResolver
    {
        Type#32207 Instance; // 0x04000673
        Type#45744 ModuleName; // 0x04000674
        Type#32149 assembly; // 0x04000675
        Type#43353 SubtractFullNameRegex; // 0x04000676
        Type#38106 nameSequence; // 0x04000677
        Type#47442 refByte; // 0x04000678
        Type#47442 refInt; // 0x04000679
        Type#47442 refKvp; // 0x0400067A
        Type#40116 getFormatterWithVerify; // 0x0400067B
        Type#10723 getSerialize; // 0x0400067C
        Type#10723 getDeserialize; // 0x0400067D
        Type#33114 runtimeTypeHandleEqualityComparer; // 0x0400067E
        Type#30565 intIntKeyValuePairConstructor; // 0x0400067F
        Type#30565 typeMapDictionaryConstructor; // 0x04000680
        Type#40116 typeMapDictionaryAdd; // 0x04000681
        Type#40116 typeMapDictionaryTryGetValue; // 0x04000682
        Type#30565 keyMapDictionaryConstructor; // 0x04000683
        Type#40116 keyMapDictionaryAdd; // 0x04000684
        Type#40116 keyMapDictionaryTryGetValue; // 0x04000685
        Type#40116 objectGetType; // 0x04000686
        Type#40116 getTypeHandle; // 0x04000687
        Type#40116 intIntKeyValuePairGetKey; // 0x04000688
        Type#40116 intIntKeyValuePairGetValue; // 0x04000689
        Type#30565 invalidOperationExceptionConstructor; // 0x0400068A
        Type#30565 objectCtor; // 0x0400068B
        private System.Void .ctor(); // 0x06000B0C
        private static System.Void .cctor(); // 0x06000B0D
        public virtual Type#13804 GetFormatter(); // 0x06000B0E
        private static System.Reflection.TypeInfo BuildType(System.Type type); // 0x06000B0F
        private static System.Void BuildConstructor(System.Type type, Type#26835 infos, System.Reflection.ConstructorInfo method, System.Reflection.Emit.FieldBuilder typeToKeyAndJumpMap, System.Reflection.Emit.FieldBuilder keyToJumpMap, System.Reflection.Emit.ILGenerator il); // 0x06000B10
        private static System.Void BuildSerialize(System.Type type, Type#26835 infos, System.Reflection.Emit.MethodBuilder method, System.Reflection.Emit.FieldBuilder typeToKeyAndJumpMap, System.Reflection.Emit.ILGenerator il); // 0x06000B11
        private static System.Void EmitOffsetPlusEqual(System.Reflection.Emit.ILGenerator il, System.Action loadEmit, System.Action emit); // 0x06000B12
        private static System.Void BuildDeserialize(System.Type type, Type#26835 infos, System.Reflection.Emit.MethodBuilder method, System.Reflection.Emit.FieldBuilder keyToJumpMap, System.Reflection.Emit.ILGenerator il); // 0x06000B13
        private static System.Boolean IsZeroStartSequential(Type#26835 infos); // 0x06000B14
        private static System.Void EmitOffsetPlusReadSize(System.Reflection.Emit.ILGenerator il); // 0x06000B15

        // Token: 0x020001ED | TypeDefIndex: 491
        private static class FormatterCache`1
        {
            Type#13838 formatter; // 0x0400068C
            private static System.Void .cctor(); // 0x06000B16
        }

        // Token: 0x020001EE | TypeDefIndex: 492
        private static class MessagePackBinaryTypeInfo
        {
            Type#47508 TypeInfo; // 0x0400068D
            Type#40112 WriteFixedMapHeaderUnsafe; // 0x0400068E
            Type#40112 WriteFixedArrayHeaderUnsafe; // 0x0400068F
            Type#40112 WriteMapHeader; // 0x04000690
            Type#40112 WriteArrayHeader; // 0x04000691
            Type#40112 WritePositiveFixedIntUnsafe; // 0x04000692
            Type#40112 WriteInt32; // 0x04000693
            Type#40112 WriteBytes; // 0x04000694
            Type#40112 WriteNil; // 0x04000695
            Type#40112 ReadBytes; // 0x04000696
            Type#40112 ReadInt32; // 0x04000697
            Type#40112 ReadString; // 0x04000698
            Type#40112 IsNil; // 0x04000699
            Type#40112 ReadNextBlock; // 0x0400069A
            Type#40112 WriteStringUnsafe; // 0x0400069B
            Type#40112 ReadArrayHeader; // 0x0400069C
            Type#40112 ReadMapHeader; // 0x0400069D
            private static System.Void .cctor(); // 0x06000B17
        }

        // Token: 0x020001EF | TypeDefIndex: 493
        private sealed class <>c
        {
            Type#52738 <>9; // 0x0400069E
            Type#10727 <>9__9_0; // 0x0400069F
            Type#10213 <>9__11_3; // 0x040006A0
            Type#10213 <>9__13_1; // 0x040006A1
            private static System.Void .cctor(); // 0x06000B18
            public System.Void .ctor(); // 0x06000B19
            internal System.Boolean <.cctor>b__6_0(System.Reflection.MethodInfo x); // 0x06000B1A
            internal System.Reflection.MethodInfo <.cctor>b__6_1(System.Type t); // 0x06000B1B
            internal System.Reflection.MethodInfo <.cctor>b__6_2(System.Type t); // 0x06000B1C
            internal System.Boolean <.cctor>b__6_3(System.Reflection.ConstructorInfo x); // 0x06000B1D
            internal System.Boolean <.cctor>b__6_4(System.Reflection.ConstructorInfo x); // 0x06000B1E
            internal System.Boolean <.cctor>b__6_5(System.Reflection.ConstructorInfo x); // 0x06000B1F
            internal System.Boolean <.cctor>b__6_6(System.Reflection.ConstructorInfo x); // 0x06000B20
            internal System.Boolean <.cctor>b__6_7(System.Reflection.ConstructorInfo x); // 0x06000B21
            internal System.Int32 <BuildType>b__9_0(MessagePack.UnionAttribute x); // 0x06000B22
            internal System.Reflection.Emit.Label <BuildSerialize>b__11_3(Type#5812 x); // 0x06000B23
            internal System.Reflection.Emit.Label <BuildDeserialize>b__13_1(Type#5812 x); // 0x06000B24
        }

        // Token: 0x020001F0 | TypeDefIndex: 494
        private sealed class <>c__DisplayClass11_0
        {
            Type#36190 il; // 0x040006A2
            Type#39384 keyPair; // 0x040006A3
            public System.Void .ctor(); // 0x06000B25
            internal System.Void <BuildSerialize>b__0(); // 0x06000B26
            internal System.Void <BuildSerialize>b__1(); // 0x06000B27
            internal Type#5812 <BuildSerialize>b__2(MessagePack.UnionAttribute x); // 0x06000B28
        }

        // Token: 0x020001F1 | TypeDefIndex: 495
        private sealed class <>c__DisplayClass11_1
        {
            Type#5813 item; // 0x040006A4
            Type#52740 CS$<>8__locals1; // 0x040006A5
            public System.Void .ctor(); // 0x06000B29
            internal System.Void <BuildSerialize>b__4(); // 0x06000B2A
            internal System.Void <BuildSerialize>b__5(); // 0x06000B2B
        }

        // Token: 0x020001F2 | TypeDefIndex: 496
        private sealed class <>c__DisplayClass13_0
        {
            Type#36190 il; // 0x040006A6
            public System.Void .ctor(); // 0x06000B2C
            internal Type#5812 <BuildDeserialize>b__0(MessagePack.UnionAttribute x); // 0x06000B2D
        }
    }

    // Token: 0x020001F3 | TypeDefIndex: 499
    public sealed class NativeDateTimeResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006A7
        private System.Void .ctor(); // 0x06000B2E
        public virtual Type#13808 GetFormatter(); // 0x06000B2F
        private static System.Void .cctor(); // 0x06000B30

        // Token: 0x020001F4 | TypeDefIndex: 498
        private static class FormatterCache`1
        {
            Type#13840 formatter; // 0x040006A8
            private static System.Void .cctor(); // 0x06000B31
        }
    }

    // Token: 0x020001F5 | TypeDefIndex: 501
    public sealed class OldSpecResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006A9
        private System.Void .ctor(); // 0x06000B32
        public virtual Type#13810 GetFormatter(); // 0x06000B33
        private static System.Void .cctor(); // 0x06000B34

        // Token: 0x020001F6 | TypeDefIndex: 500
        private static class FormatterCache`1
        {
            Type#13842 formatter; // 0x040006AA
            private static System.Void .cctor(); // 0x06000B35
        }
    }

    // Token: 0x020001F7 | TypeDefIndex: 503
    public sealed class PrimitiveObjectResolver : MessagePack.IFormatterResolver
    {
        Type#35838 Instance; // 0x040006AB
        private System.Void .ctor(); // 0x06000B36
        public virtual Type#13811 GetFormatter(); // 0x06000B37
        private static System.Void .cctor(); // 0x06000B38

        // Token: 0x020001F8 | TypeDefIndex: 502
        private static class FormatterCache`1
        {
            Type#13843 formatter; // 0x040006AC
            private static System.Void .cctor(); // 0x06000B39
        }
    }

    // Token: 0x020001F9 | TypeDefIndex: 505
    public sealed class StandardResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006AD
        private System.Void .ctor(); // 0x06000B3A
        public virtual Type#13812 GetFormatter(); // 0x06000B3B
        private static System.Void .cctor(); // 0x06000B3C

        // Token: 0x020001FA | TypeDefIndex: 504
        private static class FormatterCache`1
        {
            Type#13844 formatter; // 0x040006AE
            private static System.Void .cctor(); // 0x06000B3D
        }
    }

    // Token: 0x020001FB | TypeDefIndex: 507
    public sealed class ContractlessStandardResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006AF
        private System.Void .ctor(); // 0x06000B3E
        public virtual Type#13793 GetFormatter(); // 0x06000B3F
        private static System.Void .cctor(); // 0x06000B40

        // Token: 0x020001FC | TypeDefIndex: 506
        private static class FormatterCache`1
        {
            Type#13827 formatter; // 0x040006B0
            private static System.Void .cctor(); // 0x06000B41
        }
    }

    // Token: 0x020001FD | TypeDefIndex: 509
    public sealed class StandardResolverAllowPrivate : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006B1
        private System.Void .ctor(); // 0x06000B42
        public virtual Type#13813 GetFormatter(); // 0x06000B43
        private static System.Void .cctor(); // 0x06000B44

        // Token: 0x020001FE | TypeDefIndex: 508
        private static class FormatterCache`1
        {
            Type#13845 formatter; // 0x040006B2
            private static System.Void .cctor(); // 0x06000B45
        }
    }

    // Token: 0x020001FF | TypeDefIndex: 511
    public sealed class ContractlessStandardResolverAllowPrivate : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006B3
        private System.Void .ctor(); // 0x06000B46
        public virtual Type#13794 GetFormatter(); // 0x06000B47
        private static System.Void .cctor(); // 0x06000B48

        // Token: 0x02000200 | TypeDefIndex: 510
        private static class FormatterCache`1
        {
            Type#13828 formatter; // 0x040006B4
            private static System.Void .cctor(); // 0x06000B49
        }
    }

    // Token: 0x02000201 | TypeDefIndex: 513
    public class GeneratedResolver : MessagePack.IFormatterResolver
    {
        Type#35839 Instance; // 0x040006B5
        private System.Void .ctor(); // 0x06000B4A
        public virtual Type#13806 GetFormatter(); // 0x06000B4B
        private static System.Void .cctor(); // 0x06000B4C

        // Token: 0x02000202 | TypeDefIndex: 512
        private static class FormatterCache`1
        {
            Type#13839 formatter; // 0x040006B6
            private static System.Void .cctor(); // 0x06000B4D
        }
    }

    // Token: 0x02000203 | TypeDefIndex: 514
    internal static class GeneratedResolverGetFormatterHelper
    {
        Type#8584 lookup; // 0x040006B7
        private static System.Void .cctor(); // 0x06000B4E
        internal static System.Object GetFormatter(System.Type t); // 0x06000B4F
    }

}