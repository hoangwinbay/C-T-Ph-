// Assembly: Assembly-CSharp.dll

namespace MessagePack.Decoders
{
    // Token: 0x02000204 | TypeDefIndex: 515
    internal interface IMapHeaderDecoder
    {
        System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B50
    }

    // Token: 0x02000205 | TypeDefIndex: 516
    internal sealed class FixMapHeader : MessagePack.Decoders.IMapHeaderDecoder
    {
        Type#36336 Instance; // 0x040006B8
        private System.Void .ctor(); // 0x06000B51
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B52
        private static System.Void .cctor(); // 0x06000B53
    }

    // Token: 0x02000206 | TypeDefIndex: 517
    internal sealed class Map16Header : MessagePack.Decoders.IMapHeaderDecoder
    {
        Type#36336 Instance; // 0x040006B9
        private System.Void .ctor(); // 0x06000B54
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B55
        private static System.Void .cctor(); // 0x06000B56
    }

    // Token: 0x02000207 | TypeDefIndex: 518
    internal sealed class Map32Header : MessagePack.Decoders.IMapHeaderDecoder
    {
        Type#36336 Instance; // 0x040006BA
        private System.Void .ctor(); // 0x06000B57
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B58
        private static System.Void .cctor(); // 0x06000B59
    }

    // Token: 0x02000208 | TypeDefIndex: 519
    internal sealed class InvalidMapHeader : MessagePack.Decoders.IMapHeaderDecoder
    {
        Type#36336 Instance; // 0x040006BB
        private System.Void .ctor(); // 0x06000B5A
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B5B
        private static System.Void .cctor(); // 0x06000B5C
    }

    // Token: 0x02000209 | TypeDefIndex: 520
    internal interface IArrayHeaderDecoder
    {
        System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B5D
    }

    // Token: 0x0200020A | TypeDefIndex: 521
    internal sealed class FixArrayHeader : MessagePack.Decoders.IArrayHeaderDecoder
    {
        Type#35079 Instance; // 0x040006BC
        private System.Void .ctor(); // 0x06000B5E
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B5F
        private static System.Void .cctor(); // 0x06000B60
    }

    // Token: 0x0200020B | TypeDefIndex: 522
    internal sealed class Array16Header : MessagePack.Decoders.IArrayHeaderDecoder
    {
        Type#35079 Instance; // 0x040006BD
        private System.Void .ctor(); // 0x06000B61
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B62
        private static System.Void .cctor(); // 0x06000B63
    }

    // Token: 0x0200020C | TypeDefIndex: 523
    internal sealed class Array32Header : MessagePack.Decoders.IArrayHeaderDecoder
    {
        Type#35079 Instance; // 0x040006BE
        private System.Void .ctor(); // 0x06000B64
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B65
        private static System.Void .cctor(); // 0x06000B66
    }

    // Token: 0x0200020D | TypeDefIndex: 524
    internal sealed class InvalidArrayHeader : MessagePack.Decoders.IArrayHeaderDecoder
    {
        Type#35079 Instance; // 0x040006BF
        private System.Void .ctor(); // 0x06000B67
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B68
        private static System.Void .cctor(); // 0x06000B69
    }

    // Token: 0x0200020E | TypeDefIndex: 525
    internal interface IBooleanDecoder
    {
        System.Boolean Read(); // 0x06000B6A
    }

    // Token: 0x0200020F | TypeDefIndex: 526
    internal sealed class True : MessagePack.Decoders.IBooleanDecoder
    {
        Type#35193 Instance; // 0x040006C0
        private System.Void .ctor(); // 0x06000B6B
        public virtual System.Boolean Read(); // 0x06000B6C
        private static System.Void .cctor(); // 0x06000B6D
    }

    // Token: 0x02000210 | TypeDefIndex: 527
    internal sealed class False : MessagePack.Decoders.IBooleanDecoder
    {
        Type#35193 Instance; // 0x040006C1
        private System.Void .ctor(); // 0x06000B6E
        public virtual System.Boolean Read(); // 0x06000B6F
        private static System.Void .cctor(); // 0x06000B70
    }

    // Token: 0x02000211 | TypeDefIndex: 528
    internal sealed class InvalidBoolean : MessagePack.Decoders.IBooleanDecoder
    {
        Type#35193 Instance; // 0x040006C2
        private System.Void .ctor(); // 0x06000B71
        public virtual System.Boolean Read(); // 0x06000B72
        private static System.Void .cctor(); // 0x06000B73
    }

    // Token: 0x02000212 | TypeDefIndex: 529
    internal interface IByteDecoder
    {
        System.Byte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B74
    }

    // Token: 0x02000213 | TypeDefIndex: 530
    internal sealed class FixByte : MessagePack.Decoders.IByteDecoder
    {
        Type#35228 Instance; // 0x040006C3
        private System.Void .ctor(); // 0x06000B75
        public virtual System.Byte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B76
        private static System.Void .cctor(); // 0x06000B77
    }

    // Token: 0x02000214 | TypeDefIndex: 531
    internal sealed class UInt8Byte : MessagePack.Decoders.IByteDecoder
    {
        Type#35228 Instance; // 0x040006C4
        private System.Void .ctor(); // 0x06000B78
        public virtual System.Byte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B79
        private static System.Void .cctor(); // 0x06000B7A
    }

    // Token: 0x02000215 | TypeDefIndex: 532
    internal sealed class InvalidByte : MessagePack.Decoders.IByteDecoder
    {
        Type#35228 Instance; // 0x040006C5
        private System.Void .ctor(); // 0x06000B7B
        public virtual System.Byte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B7C
        private static System.Void .cctor(); // 0x06000B7D
    }

    // Token: 0x02000216 | TypeDefIndex: 533
    internal interface IBytesDecoder
    {
        Type#25965 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B7E
    }

    // Token: 0x02000217 | TypeDefIndex: 534
    internal sealed class NilBytes : MessagePack.Decoders.IBytesDecoder
    {
        Type#35230 Instance; // 0x040006C6
        private System.Void .ctor(); // 0x06000B7F
        public virtual Type#25965 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B80
        private static System.Void .cctor(); // 0x06000B81
    }

    // Token: 0x02000218 | TypeDefIndex: 535
    internal sealed class Bin8Bytes : MessagePack.Decoders.IBytesDecoder
    {
        Type#35230 Instance; // 0x040006C7
        private System.Void .ctor(); // 0x06000B82
        public virtual Type#25965 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B83
        private static System.Void .cctor(); // 0x06000B84
    }

    // Token: 0x02000219 | TypeDefIndex: 536
    internal sealed class Bin16Bytes : MessagePack.Decoders.IBytesDecoder
    {
        Type#35230 Instance; // 0x040006C8
        private System.Void .ctor(); // 0x06000B85
        public virtual Type#25965 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B86
        private static System.Void .cctor(); // 0x06000B87
    }

    // Token: 0x0200021A | TypeDefIndex: 537
    internal sealed class Bin32Bytes : MessagePack.Decoders.IBytesDecoder
    {
        Type#35230 Instance; // 0x040006C9
        private System.Void .ctor(); // 0x06000B88
        public virtual Type#25965 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B89
        private static System.Void .cctor(); // 0x06000B8A
    }

    // Token: 0x0200021B | TypeDefIndex: 538
    internal sealed class InvalidBytes : MessagePack.Decoders.IBytesDecoder
    {
        Type#35230 Instance; // 0x040006CA
        private System.Void .ctor(); // 0x06000B8B
        public virtual Type#25965 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B8C
        private static System.Void .cctor(); // 0x06000B8D
    }

    // Token: 0x0200021C | TypeDefIndex: 539
    internal interface IBytesSegmentDecoder
    {
        Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B8E
    }

    // Token: 0x0200021D | TypeDefIndex: 540
    internal sealed class NilBytesSegment : MessagePack.Decoders.IBytesSegmentDecoder
    {
        Type#35232 Instance; // 0x040006CB
        private System.Void .ctor(); // 0x06000B8F
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B90
        private static System.Void .cctor(); // 0x06000B91
    }

    // Token: 0x0200021E | TypeDefIndex: 541
    internal sealed class Bin8BytesSegment : MessagePack.Decoders.IBytesSegmentDecoder
    {
        Type#35232 Instance; // 0x040006CC
        private System.Void .ctor(); // 0x06000B92
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B93
        private static System.Void .cctor(); // 0x06000B94
    }

    // Token: 0x0200021F | TypeDefIndex: 542
    internal sealed class Bin16BytesSegment : MessagePack.Decoders.IBytesSegmentDecoder
    {
        Type#35232 Instance; // 0x040006CD
        private System.Void .ctor(); // 0x06000B95
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B96
        private static System.Void .cctor(); // 0x06000B97
    }

    // Token: 0x02000220 | TypeDefIndex: 543
    internal sealed class Bin32BytesSegment : MessagePack.Decoders.IBytesSegmentDecoder
    {
        Type#35232 Instance; // 0x040006CE
        private System.Void .ctor(); // 0x06000B98
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B99
        private static System.Void .cctor(); // 0x06000B9A
    }

    // Token: 0x02000221 | TypeDefIndex: 544
    internal sealed class InvalidBytesSegment : MessagePack.Decoders.IBytesSegmentDecoder
    {
        Type#35232 Instance; // 0x040006CF
        private System.Void .ctor(); // 0x06000B9B
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B9C
        private static System.Void .cctor(); // 0x06000B9D
    }

    // Token: 0x02000222 | TypeDefIndex: 545
    internal interface ISByteDecoder
    {
        System.SByte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000B9E
    }

    // Token: 0x02000223 | TypeDefIndex: 546
    internal sealed class FixSByte : MessagePack.Decoders.ISByteDecoder
    {
        Type#37004 Instance; // 0x040006D0
        private System.Void .ctor(); // 0x06000B9F
        public virtual System.SByte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BA0
        private static System.Void .cctor(); // 0x06000BA1
    }

    // Token: 0x02000224 | TypeDefIndex: 547
    internal sealed class Int8SByte : MessagePack.Decoders.ISByteDecoder
    {
        Type#37004 Instance; // 0x040006D1
        private System.Void .ctor(); // 0x06000BA2
        public virtual System.SByte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BA3
        private static System.Void .cctor(); // 0x06000BA4
    }

    // Token: 0x02000225 | TypeDefIndex: 548
    internal sealed class InvalidSByte : MessagePack.Decoders.ISByteDecoder
    {
        Type#37004 Instance; // 0x040006D2
        private System.Void .ctor(); // 0x06000BA5
        public virtual System.SByte Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BA6
        private static System.Void .cctor(); // 0x06000BA7
    }

    // Token: 0x02000226 | TypeDefIndex: 549
    internal interface ISingleDecoder
    {
        System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BA8
    }

    // Token: 0x02000227 | TypeDefIndex: 550
    internal sealed class FixNegativeFloat : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D3
        private System.Void .ctor(); // 0x06000BA9
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BAA
        private static System.Void .cctor(); // 0x06000BAB
    }

    // Token: 0x02000228 | TypeDefIndex: 551
    internal sealed class FixFloat : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D4
        private System.Void .ctor(); // 0x06000BAC
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BAD
        private static System.Void .cctor(); // 0x06000BAE
    }

    // Token: 0x02000229 | TypeDefIndex: 552
    internal sealed class Int8Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D5
        private System.Void .ctor(); // 0x06000BAF
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BB0
        private static System.Void .cctor(); // 0x06000BB1
    }

    // Token: 0x0200022A | TypeDefIndex: 553
    internal sealed class Int16Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D6
        private System.Void .ctor(); // 0x06000BB2
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BB3
        private static System.Void .cctor(); // 0x06000BB4
    }

    // Token: 0x0200022B | TypeDefIndex: 554
    internal sealed class Int32Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D7
        private System.Void .ctor(); // 0x06000BB5
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BB6
        private static System.Void .cctor(); // 0x06000BB7
    }

    // Token: 0x0200022C | TypeDefIndex: 555
    internal sealed class Int64Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D8
        private System.Void .ctor(); // 0x06000BB8
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BB9
        private static System.Void .cctor(); // 0x06000BBA
    }

    // Token: 0x0200022D | TypeDefIndex: 556
    internal sealed class UInt8Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006D9
        private System.Void .ctor(); // 0x06000BBB
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BBC
        private static System.Void .cctor(); // 0x06000BBD
    }

    // Token: 0x0200022E | TypeDefIndex: 557
    internal sealed class UInt16Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006DA
        private System.Void .ctor(); // 0x06000BBE
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BBF
        private static System.Void .cctor(); // 0x06000BC0
    }

    // Token: 0x0200022F | TypeDefIndex: 558
    internal sealed class UInt32Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006DB
        private System.Void .ctor(); // 0x06000BC1
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BC2
        private static System.Void .cctor(); // 0x06000BC3
    }

    // Token: 0x02000230 | TypeDefIndex: 559
    internal sealed class UInt64Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006DC
        private System.Void .ctor(); // 0x06000BC4
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BC5
        private static System.Void .cctor(); // 0x06000BC6
    }

    // Token: 0x02000231 | TypeDefIndex: 560
    internal sealed class Float32Single : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006DD
        private System.Void .ctor(); // 0x06000BC7
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BC8
        private static System.Void .cctor(); // 0x06000BC9
    }

    // Token: 0x02000232 | TypeDefIndex: 561
    internal sealed class InvalidSingle : MessagePack.Decoders.ISingleDecoder
    {
        Type#37109 Instance; // 0x040006DE
        private System.Void .ctor(); // 0x06000BCA
        public virtual System.Single Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BCB
        private static System.Void .cctor(); // 0x06000BCC
    }

    // Token: 0x02000233 | TypeDefIndex: 562
    internal interface IDoubleDecoder
    {
        System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BCD
    }

    // Token: 0x02000234 | TypeDefIndex: 563
    internal sealed class FixNegativeDouble : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006DF
        private System.Void .ctor(); // 0x06000BCE
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BCF
        private static System.Void .cctor(); // 0x06000BD0
    }

    // Token: 0x02000235 | TypeDefIndex: 564
    internal sealed class FixDouble : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E0
        private System.Void .ctor(); // 0x06000BD1
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BD2
        private static System.Void .cctor(); // 0x06000BD3
    }

    // Token: 0x02000236 | TypeDefIndex: 565
    internal sealed class Int8Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E1
        private System.Void .ctor(); // 0x06000BD4
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BD5
        private static System.Void .cctor(); // 0x06000BD6
    }

    // Token: 0x02000237 | TypeDefIndex: 566
    internal sealed class Int16Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E2
        private System.Void .ctor(); // 0x06000BD7
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BD8
        private static System.Void .cctor(); // 0x06000BD9
    }

    // Token: 0x02000238 | TypeDefIndex: 567
    internal sealed class Int32Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E3
        private System.Void .ctor(); // 0x06000BDA
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BDB
        private static System.Void .cctor(); // 0x06000BDC
    }

    // Token: 0x02000239 | TypeDefIndex: 568
    internal sealed class Int64Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E4
        private System.Void .ctor(); // 0x06000BDD
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BDE
        private static System.Void .cctor(); // 0x06000BDF
    }

    // Token: 0x0200023A | TypeDefIndex: 569
    internal sealed class UInt8Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E5
        private System.Void .ctor(); // 0x06000BE0
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BE1
        private static System.Void .cctor(); // 0x06000BE2
    }

    // Token: 0x0200023B | TypeDefIndex: 570
    internal sealed class UInt16Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E6
        private System.Void .ctor(); // 0x06000BE3
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BE4
        private static System.Void .cctor(); // 0x06000BE5
    }

    // Token: 0x0200023C | TypeDefIndex: 571
    internal sealed class UInt32Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E7
        private System.Void .ctor(); // 0x06000BE6
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BE7
        private static System.Void .cctor(); // 0x06000BE8
    }

    // Token: 0x0200023D | TypeDefIndex: 572
    internal sealed class UInt64Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E8
        private System.Void .ctor(); // 0x06000BE9
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BEA
        private static System.Void .cctor(); // 0x06000BEB
    }

    // Token: 0x0200023E | TypeDefIndex: 573
    internal sealed class Float32Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006E9
        private System.Void .ctor(); // 0x06000BEC
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BED
        private static System.Void .cctor(); // 0x06000BEE
    }

    // Token: 0x0200023F | TypeDefIndex: 574
    internal sealed class Float64Double : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006EA
        private System.Void .ctor(); // 0x06000BEF
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BF0
        private static System.Void .cctor(); // 0x06000BF1
    }

    // Token: 0x02000240 | TypeDefIndex: 575
    internal sealed class InvalidDouble : MessagePack.Decoders.IDoubleDecoder
    {
        Type#35657 Instance; // 0x040006EB
        private System.Void .ctor(); // 0x06000BF2
        public virtual System.Double Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BF3
        private static System.Void .cctor(); // 0x06000BF4
    }

    // Token: 0x02000241 | TypeDefIndex: 576
    internal interface IInt16Decoder
    {
        System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BF5
    }

    // Token: 0x02000242 | TypeDefIndex: 577
    internal sealed class FixNegativeInt16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006EC
        private System.Void .ctor(); // 0x06000BF6
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BF7
        private static System.Void .cctor(); // 0x06000BF8
    }

    // Token: 0x02000243 | TypeDefIndex: 578
    internal sealed class FixInt16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006ED
        private System.Void .ctor(); // 0x06000BF9
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BFA
        private static System.Void .cctor(); // 0x06000BFB
    }

    // Token: 0x02000244 | TypeDefIndex: 579
    internal sealed class UInt8Int16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006EE
        private System.Void .ctor(); // 0x06000BFC
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000BFD
        private static System.Void .cctor(); // 0x06000BFE
    }

    // Token: 0x02000245 | TypeDefIndex: 580
    internal sealed class UInt16Int16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006EF
        private System.Void .ctor(); // 0x06000BFF
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C00
        private static System.Void .cctor(); // 0x06000C01
    }

    // Token: 0x02000246 | TypeDefIndex: 581
    internal sealed class Int8Int16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006F0
        private System.Void .ctor(); // 0x06000C02
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C03
        private static System.Void .cctor(); // 0x06000C04
    }

    // Token: 0x02000247 | TypeDefIndex: 582
    internal sealed class Int16Int16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006F1
        private System.Void .ctor(); // 0x06000C05
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C06
        private static System.Void .cctor(); // 0x06000C07
    }

    // Token: 0x02000248 | TypeDefIndex: 583
    internal sealed class InvalidInt16 : MessagePack.Decoders.IInt16Decoder
    {
        Type#36097 Instance; // 0x040006F2
        private System.Void .ctor(); // 0x06000C08
        public virtual System.Int16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C09
        private static System.Void .cctor(); // 0x06000C0A
    }

    // Token: 0x02000249 | TypeDefIndex: 584
    internal interface IInt32Decoder
    {
        System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C0B
    }

    // Token: 0x0200024A | TypeDefIndex: 585
    internal sealed class FixNegativeInt32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F3
        private System.Void .ctor(); // 0x06000C0C
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C0D
        private static System.Void .cctor(); // 0x06000C0E
    }

    // Token: 0x0200024B | TypeDefIndex: 586
    internal sealed class FixInt32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F4
        private System.Void .ctor(); // 0x06000C0F
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C10
        private static System.Void .cctor(); // 0x06000C11
    }

    // Token: 0x0200024C | TypeDefIndex: 587
    internal sealed class UInt8Int32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F5
        private System.Void .ctor(); // 0x06000C12
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C13
        private static System.Void .cctor(); // 0x06000C14
    }

    // Token: 0x0200024D | TypeDefIndex: 588
    internal sealed class UInt16Int32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F6
        private System.Void .ctor(); // 0x06000C15
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C16
        private static System.Void .cctor(); // 0x06000C17
    }

    // Token: 0x0200024E | TypeDefIndex: 589
    internal sealed class UInt32Int32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F7
        private System.Void .ctor(); // 0x06000C18
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C19
        private static System.Void .cctor(); // 0x06000C1A
    }

    // Token: 0x0200024F | TypeDefIndex: 590
    internal sealed class Int8Int32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F8
        private System.Void .ctor(); // 0x06000C1B
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C1C
        private static System.Void .cctor(); // 0x06000C1D
    }

    // Token: 0x02000250 | TypeDefIndex: 591
    internal sealed class Int16Int32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006F9
        private System.Void .ctor(); // 0x06000C1E
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C1F
        private static System.Void .cctor(); // 0x06000C20
    }

    // Token: 0x02000251 | TypeDefIndex: 592
    internal sealed class Int32Int32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006FA
        private System.Void .ctor(); // 0x06000C21
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C22
        private static System.Void .cctor(); // 0x06000C23
    }

    // Token: 0x02000252 | TypeDefIndex: 593
    internal sealed class InvalidInt32 : MessagePack.Decoders.IInt32Decoder
    {
        Type#36099 Instance; // 0x040006FB
        private System.Void .ctor(); // 0x06000C24
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C25
        private static System.Void .cctor(); // 0x06000C26
    }

    // Token: 0x02000253 | TypeDefIndex: 594
    internal interface IInt64Decoder
    {
        System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C27
    }

    // Token: 0x02000254 | TypeDefIndex: 595
    internal sealed class FixNegativeInt64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x040006FC
        private System.Void .ctor(); // 0x06000C28
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C29
        private static System.Void .cctor(); // 0x06000C2A
    }

    // Token: 0x02000255 | TypeDefIndex: 596
    internal sealed class FixInt64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x040006FD
        private System.Void .ctor(); // 0x06000C2B
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C2C
        private static System.Void .cctor(); // 0x06000C2D
    }

    // Token: 0x02000256 | TypeDefIndex: 597
    internal sealed class UInt8Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x040006FE
        private System.Void .ctor(); // 0x06000C2E
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C2F
        private static System.Void .cctor(); // 0x06000C30
    }

    // Token: 0x02000257 | TypeDefIndex: 598
    internal sealed class UInt16Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x040006FF
        private System.Void .ctor(); // 0x06000C31
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C32
        private static System.Void .cctor(); // 0x06000C33
    }

    // Token: 0x02000258 | TypeDefIndex: 599
    internal sealed class UInt32Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000700
        private System.Void .ctor(); // 0x06000C34
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C35
        private static System.Void .cctor(); // 0x06000C36
    }

    // Token: 0x02000259 | TypeDefIndex: 600
    internal sealed class UInt64Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000701
        private System.Void .ctor(); // 0x06000C37
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C38
        private static System.Void .cctor(); // 0x06000C39
    }

    // Token: 0x0200025A | TypeDefIndex: 601
    internal sealed class Int8Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000702
        private System.Void .ctor(); // 0x06000C3A
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C3B
        private static System.Void .cctor(); // 0x06000C3C
    }

    // Token: 0x0200025B | TypeDefIndex: 602
    internal sealed class Int16Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000703
        private System.Void .ctor(); // 0x06000C3D
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C3E
        private static System.Void .cctor(); // 0x06000C3F
    }

    // Token: 0x0200025C | TypeDefIndex: 603
    internal sealed class Int32Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000704
        private System.Void .ctor(); // 0x06000C40
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C41
        private static System.Void .cctor(); // 0x06000C42
    }

    // Token: 0x0200025D | TypeDefIndex: 604
    internal sealed class Int64Int64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000705
        private System.Void .ctor(); // 0x06000C43
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C44
        private static System.Void .cctor(); // 0x06000C45
    }

    // Token: 0x0200025E | TypeDefIndex: 605
    internal sealed class InvalidInt64 : MessagePack.Decoders.IInt64Decoder
    {
        Type#36101 Instance; // 0x04000706
        private System.Void .ctor(); // 0x06000C46
        public virtual System.Int64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C47
        private static System.Void .cctor(); // 0x06000C48
    }

    // Token: 0x0200025F | TypeDefIndex: 606
    internal interface IUInt16Decoder
    {
        System.UInt16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C49
    }

    // Token: 0x02000260 | TypeDefIndex: 607
    internal sealed class FixUInt16 : MessagePack.Decoders.IUInt16Decoder
    {
        Type#37417 Instance; // 0x04000707
        private System.Void .ctor(); // 0x06000C4A
        public virtual System.UInt16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C4B
        private static System.Void .cctor(); // 0x06000C4C
    }

    // Token: 0x02000261 | TypeDefIndex: 608
    internal sealed class UInt8UInt16 : MessagePack.Decoders.IUInt16Decoder
    {
        Type#37417 Instance; // 0x04000708
        private System.Void .ctor(); // 0x06000C4D
        public virtual System.UInt16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C4E
        private static System.Void .cctor(); // 0x06000C4F
    }

    // Token: 0x02000262 | TypeDefIndex: 609
    internal sealed class UInt16UInt16 : MessagePack.Decoders.IUInt16Decoder
    {
        Type#37417 Instance; // 0x04000709
        private System.Void .ctor(); // 0x06000C50
        public virtual System.UInt16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C51
        private static System.Void .cctor(); // 0x06000C52
    }

    // Token: 0x02000263 | TypeDefIndex: 610
    internal sealed class InvalidUInt16 : MessagePack.Decoders.IUInt16Decoder
    {
        Type#37417 Instance; // 0x0400070A
        private System.Void .ctor(); // 0x06000C53
        public virtual System.UInt16 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C54
        private static System.Void .cctor(); // 0x06000C55
    }

    // Token: 0x02000264 | TypeDefIndex: 611
    internal interface IUInt32Decoder
    {
        System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C56
    }

    // Token: 0x02000265 | TypeDefIndex: 612
    internal sealed class FixUInt32 : MessagePack.Decoders.IUInt32Decoder
    {
        Type#37419 Instance; // 0x0400070B
        private System.Void .ctor(); // 0x06000C57
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C58
        private static System.Void .cctor(); // 0x06000C59
    }

    // Token: 0x02000266 | TypeDefIndex: 613
    internal sealed class UInt8UInt32 : MessagePack.Decoders.IUInt32Decoder
    {
        Type#37419 Instance; // 0x0400070C
        private System.Void .ctor(); // 0x06000C5A
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C5B
        private static System.Void .cctor(); // 0x06000C5C
    }

    // Token: 0x02000267 | TypeDefIndex: 614
    internal sealed class UInt16UInt32 : MessagePack.Decoders.IUInt32Decoder
    {
        Type#37419 Instance; // 0x0400070D
        private System.Void .ctor(); // 0x06000C5D
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C5E
        private static System.Void .cctor(); // 0x06000C5F
    }

    // Token: 0x02000268 | TypeDefIndex: 615
    internal sealed class UInt32UInt32 : MessagePack.Decoders.IUInt32Decoder
    {
        Type#37419 Instance; // 0x0400070E
        private System.Void .ctor(); // 0x06000C60
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C61
        private static System.Void .cctor(); // 0x06000C62
    }

    // Token: 0x02000269 | TypeDefIndex: 616
    internal sealed class InvalidUInt32 : MessagePack.Decoders.IUInt32Decoder
    {
        Type#37419 Instance; // 0x0400070F
        private System.Void .ctor(); // 0x06000C63
        public virtual System.UInt32 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C64
        private static System.Void .cctor(); // 0x06000C65
    }

    // Token: 0x0200026A | TypeDefIndex: 617
    internal interface IUInt64Decoder
    {
        System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C66
    }

    // Token: 0x0200026B | TypeDefIndex: 618
    internal sealed class FixUInt64 : MessagePack.Decoders.IUInt64Decoder
    {
        Type#37421 Instance; // 0x04000710
        private System.Void .ctor(); // 0x06000C67
        public virtual System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C68
        private static System.Void .cctor(); // 0x06000C69
    }

    // Token: 0x0200026C | TypeDefIndex: 619
    internal sealed class UInt8UInt64 : MessagePack.Decoders.IUInt64Decoder
    {
        Type#37421 Instance; // 0x04000711
        private System.Void .ctor(); // 0x06000C6A
        public virtual System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C6B
        private static System.Void .cctor(); // 0x06000C6C
    }

    // Token: 0x0200026D | TypeDefIndex: 620
    internal sealed class UInt16UInt64 : MessagePack.Decoders.IUInt64Decoder
    {
        Type#37421 Instance; // 0x04000712
        private System.Void .ctor(); // 0x06000C6D
        public virtual System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C6E
        private static System.Void .cctor(); // 0x06000C6F
    }

    // Token: 0x0200026E | TypeDefIndex: 621
    internal sealed class UInt32UInt64 : MessagePack.Decoders.IUInt64Decoder
    {
        Type#37421 Instance; // 0x04000713
        private System.Void .ctor(); // 0x06000C70
        public virtual System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C71
        private static System.Void .cctor(); // 0x06000C72
    }

    // Token: 0x0200026F | TypeDefIndex: 622
    internal sealed class UInt64UInt64 : MessagePack.Decoders.IUInt64Decoder
    {
        Type#37421 Instance; // 0x04000714
        private System.Void .ctor(); // 0x06000C73
        public virtual System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C74
        private static System.Void .cctor(); // 0x06000C75
    }

    // Token: 0x02000270 | TypeDefIndex: 623
    internal sealed class InvalidUInt64 : MessagePack.Decoders.IUInt64Decoder
    {
        Type#37421 Instance; // 0x04000715
        private System.Void .ctor(); // 0x06000C76
        public virtual System.UInt64 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C77
        private static System.Void .cctor(); // 0x06000C78
    }

    // Token: 0x02000271 | TypeDefIndex: 624
    internal interface IStringDecoder
    {
        System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C79
    }

    // Token: 0x02000272 | TypeDefIndex: 625
    internal sealed class NilString : MessagePack.Decoders.IStringDecoder
    {
        Type#37228 Instance; // 0x04000716
        private System.Void .ctor(); // 0x06000C7A
        public virtual System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C7B
        private static System.Void .cctor(); // 0x06000C7C
    }

    // Token: 0x02000273 | TypeDefIndex: 626
    internal sealed class FixString : MessagePack.Decoders.IStringDecoder
    {
        Type#37228 Instance; // 0x04000717
        private System.Void .ctor(); // 0x06000C7D
        public virtual System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C7E
        private static System.Void .cctor(); // 0x06000C7F
    }

    // Token: 0x02000274 | TypeDefIndex: 627
    internal sealed class Str8String : MessagePack.Decoders.IStringDecoder
    {
        Type#37228 Instance; // 0x04000718
        private System.Void .ctor(); // 0x06000C80
        public virtual System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C81
        private static System.Void .cctor(); // 0x06000C82
    }

    // Token: 0x02000275 | TypeDefIndex: 628
    internal sealed class Str16String : MessagePack.Decoders.IStringDecoder
    {
        Type#37228 Instance; // 0x04000719
        private System.Void .ctor(); // 0x06000C83
        public virtual System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C84
        private static System.Void .cctor(); // 0x06000C85
    }

    // Token: 0x02000276 | TypeDefIndex: 629
    internal sealed class Str32String : MessagePack.Decoders.IStringDecoder
    {
        Type#37228 Instance; // 0x0400071A
        private System.Void .ctor(); // 0x06000C86
        public virtual System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C87
        private static System.Void .cctor(); // 0x06000C88
    }

    // Token: 0x02000277 | TypeDefIndex: 630
    internal sealed class InvalidString : MessagePack.Decoders.IStringDecoder
    {
        Type#37228 Instance; // 0x0400071B
        private System.Void .ctor(); // 0x06000C89
        public virtual System.String Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C8A
        private static System.Void .cctor(); // 0x06000C8B
    }

    // Token: 0x02000278 | TypeDefIndex: 631
    internal interface IStringSegmentDecoder
    {
        Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C8C
    }

    // Token: 0x02000279 | TypeDefIndex: 632
    internal sealed class NilStringSegment : MessagePack.Decoders.IStringSegmentDecoder
    {
        Type#37231 Instance; // 0x0400071C
        private System.Void .ctor(); // 0x06000C8D
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C8E
        private static System.Void .cctor(); // 0x06000C8F
    }

    // Token: 0x0200027A | TypeDefIndex: 633
    internal sealed class FixStringSegment : MessagePack.Decoders.IStringSegmentDecoder
    {
        Type#37231 Instance; // 0x0400071D
        private System.Void .ctor(); // 0x06000C90
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C91
        private static System.Void .cctor(); // 0x06000C92
    }

    // Token: 0x0200027B | TypeDefIndex: 634
    internal sealed class Str8StringSegment : MessagePack.Decoders.IStringSegmentDecoder
    {
        Type#37231 Instance; // 0x0400071E
        private System.Void .ctor(); // 0x06000C93
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C94
        private static System.Void .cctor(); // 0x06000C95
    }

    // Token: 0x0200027C | TypeDefIndex: 635
    internal sealed class Str16StringSegment : MessagePack.Decoders.IStringSegmentDecoder
    {
        Type#37231 Instance; // 0x0400071F
        private System.Void .ctor(); // 0x06000C96
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C97
        private static System.Void .cctor(); // 0x06000C98
    }

    // Token: 0x0200027D | TypeDefIndex: 636
    internal sealed class Str32StringSegment : MessagePack.Decoders.IStringSegmentDecoder
    {
        Type#37231 Instance; // 0x04000720
        private System.Void .ctor(); // 0x06000C99
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C9A
        private static System.Void .cctor(); // 0x06000C9B
    }

    // Token: 0x0200027E | TypeDefIndex: 637
    internal sealed class InvalidStringSegment : MessagePack.Decoders.IStringSegmentDecoder
    {
        Type#37231 Instance; // 0x04000721
        private System.Void .ctor(); // 0x06000C9C
        public virtual Type#7312 Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C9D
        private static System.Void .cctor(); // 0x06000C9E
    }

    // Token: 0x0200027F | TypeDefIndex: 638
    internal interface IExtDecoder
    {
        MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000C9F
    }

    // Token: 0x02000280 | TypeDefIndex: 639
    internal sealed class FixExt1 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000722
        private System.Void .ctor(); // 0x06000CA0
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CA1
        private static System.Void .cctor(); // 0x06000CA2
    }

    // Token: 0x02000281 | TypeDefIndex: 640
    internal sealed class FixExt2 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000723
        private System.Void .ctor(); // 0x06000CA3
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CA4
        private static System.Void .cctor(); // 0x06000CA5
    }

    // Token: 0x02000282 | TypeDefIndex: 641
    internal sealed class FixExt4 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000724
        private System.Void .ctor(); // 0x06000CA6
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CA7
        private static System.Void .cctor(); // 0x06000CA8
    }

    // Token: 0x02000283 | TypeDefIndex: 642
    internal sealed class FixExt8 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000725
        private System.Void .ctor(); // 0x06000CA9
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CAA
        private static System.Void .cctor(); // 0x06000CAB
    }

    // Token: 0x02000284 | TypeDefIndex: 643
    internal sealed class FixExt16 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000726
        private System.Void .ctor(); // 0x06000CAC
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CAD
        private static System.Void .cctor(); // 0x06000CAE
    }

    // Token: 0x02000285 | TypeDefIndex: 644
    internal sealed class Ext8 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000727
        private System.Void .ctor(); // 0x06000CAF
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CB0
        private static System.Void .cctor(); // 0x06000CB1
    }

    // Token: 0x02000286 | TypeDefIndex: 645
    internal sealed class Ext16 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000728
        private System.Void .ctor(); // 0x06000CB2
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CB3
        private static System.Void .cctor(); // 0x06000CB4
    }

    // Token: 0x02000287 | TypeDefIndex: 646
    internal sealed class Ext32 : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x04000729
        private System.Void .ctor(); // 0x06000CB5
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CB6
        private static System.Void .cctor(); // 0x06000CB7
    }

    // Token: 0x02000288 | TypeDefIndex: 647
    internal sealed class InvalidExt : MessagePack.Decoders.IExtDecoder
    {
        Type#35768 Instance; // 0x0400072A
        private System.Void .ctor(); // 0x06000CB8
        public virtual MessagePack.ExtensionResult Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CB9
        private static System.Void .cctor(); // 0x06000CBA
    }

    // Token: 0x02000289 | TypeDefIndex: 648
    internal interface IExtHeaderDecoder
    {
        MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CBB
    }

    // Token: 0x0200028A | TypeDefIndex: 649
    internal sealed class FixExt1Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x0400072B
        private System.Void .ctor(); // 0x06000CBC
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CBD
        private static System.Void .cctor(); // 0x06000CBE
    }

    // Token: 0x0200028B | TypeDefIndex: 650
    internal sealed class FixExt2Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x0400072C
        private System.Void .ctor(); // 0x06000CBF
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CC0
        private static System.Void .cctor(); // 0x06000CC1
    }

    // Token: 0x0200028C | TypeDefIndex: 651
    internal sealed class FixExt4Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x0400072D
        private System.Void .ctor(); // 0x06000CC2
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CC3
        private static System.Void .cctor(); // 0x06000CC4
    }

    // Token: 0x0200028D | TypeDefIndex: 652
    internal sealed class FixExt8Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x0400072E
        private System.Void .ctor(); // 0x06000CC5
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CC6
        private static System.Void .cctor(); // 0x06000CC7
    }

    // Token: 0x0200028E | TypeDefIndex: 653
    internal sealed class FixExt16Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x0400072F
        private System.Void .ctor(); // 0x06000CC8
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CC9
        private static System.Void .cctor(); // 0x06000CCA
    }

    // Token: 0x0200028F | TypeDefIndex: 654
    internal sealed class Ext8Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x04000730
        private System.Void .ctor(); // 0x06000CCB
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CCC
        private static System.Void .cctor(); // 0x06000CCD
    }

    // Token: 0x02000290 | TypeDefIndex: 655
    internal sealed class Ext16Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x04000731
        private System.Void .ctor(); // 0x06000CCE
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CCF
        private static System.Void .cctor(); // 0x06000CD0
    }

    // Token: 0x02000291 | TypeDefIndex: 656
    internal sealed class Ext32Header : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x04000732
        private System.Void .ctor(); // 0x06000CD1
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CD2
        private static System.Void .cctor(); // 0x06000CD3
    }

    // Token: 0x02000292 | TypeDefIndex: 657
    internal sealed class InvalidExtHeader : MessagePack.Decoders.IExtHeaderDecoder
    {
        Type#35770 Instance; // 0x04000733
        private System.Void .ctor(); // 0x06000CD4
        public virtual MessagePack.ExtensionHeader Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CD5
        private static System.Void .cctor(); // 0x06000CD6
    }

    // Token: 0x02000293 | TypeDefIndex: 658
    internal interface IDateTimeDecoder
    {
        System.DateTime Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CD7
    }

    // Token: 0x02000294 | TypeDefIndex: 659
    internal sealed class FixExt4DateTime : MessagePack.Decoders.IDateTimeDecoder
    {
        Type#35558 Instance; // 0x04000734
        private System.Void .ctor(); // 0x06000CD8
        public virtual System.DateTime Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CD9
        private static System.Void .cctor(); // 0x06000CDA
    }

    // Token: 0x02000295 | TypeDefIndex: 660
    internal sealed class FixExt8DateTime : MessagePack.Decoders.IDateTimeDecoder
    {
        Type#35558 Instance; // 0x04000735
        private System.Void .ctor(); // 0x06000CDB
        public virtual System.DateTime Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CDC
        private static System.Void .cctor(); // 0x06000CDD
    }

    // Token: 0x02000296 | TypeDefIndex: 661
    internal sealed class Ext8DateTime : MessagePack.Decoders.IDateTimeDecoder
    {
        Type#35558 Instance; // 0x04000736
        private System.Void .ctor(); // 0x06000CDE
        public virtual System.DateTime Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CDF
        private static System.Void .cctor(); // 0x06000CE0
    }

    // Token: 0x02000297 | TypeDefIndex: 662
    internal sealed class InvalidDateTime : MessagePack.Decoders.IDateTimeDecoder
    {
        Type#35558 Instance; // 0x04000737
        private System.Void .ctor(); // 0x06000CE1
        public virtual System.DateTime Read(Type#25965 bytes, System.Int32 offset, Type#24658 readSize); // 0x06000CE2
        private static System.Void .cctor(); // 0x06000CE3
    }

    // Token: 0x02000298 | TypeDefIndex: 663
    internal interface IReadNextDecoder
    {
        System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CE4
    }

    // Token: 0x02000299 | TypeDefIndex: 664
    internal sealed class ReadNext1 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000738
        private System.Void .ctor(); // 0x06000CE5
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CE6
        private static System.Void .cctor(); // 0x06000CE7
    }

    // Token: 0x0200029A | TypeDefIndex: 665
    internal sealed class ReadNext2 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000739
        private System.Void .ctor(); // 0x06000CE8
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CE9
        private static System.Void .cctor(); // 0x06000CEA
    }

    // Token: 0x0200029B | TypeDefIndex: 666
    internal sealed class ReadNext3 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400073A
        private System.Void .ctor(); // 0x06000CEB
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CEC
        private static System.Void .cctor(); // 0x06000CED
    }

    // Token: 0x0200029C | TypeDefIndex: 667
    internal sealed class ReadNext4 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400073B
        private System.Void .ctor(); // 0x06000CEE
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CEF
        private static System.Void .cctor(); // 0x06000CF0
    }

    // Token: 0x0200029D | TypeDefIndex: 668
    internal sealed class ReadNext5 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400073C
        private System.Void .ctor(); // 0x06000CF1
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CF2
        private static System.Void .cctor(); // 0x06000CF3
    }

    // Token: 0x0200029E | TypeDefIndex: 669
    internal sealed class ReadNext6 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400073D
        private System.Void .ctor(); // 0x06000CF4
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CF5
        private static System.Void .cctor(); // 0x06000CF6
    }

    // Token: 0x0200029F | TypeDefIndex: 670
    internal sealed class ReadNext9 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400073E
        private System.Void .ctor(); // 0x06000CF7
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CF8
        private static System.Void .cctor(); // 0x06000CF9
    }

    // Token: 0x020002A0 | TypeDefIndex: 671
    internal sealed class ReadNext10 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400073F
        private System.Void .ctor(); // 0x06000CFA
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CFB
        private static System.Void .cctor(); // 0x06000CFC
    }

    // Token: 0x020002A1 | TypeDefIndex: 672
    internal sealed class ReadNext18 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000740
        private System.Void .ctor(); // 0x06000CFD
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000CFE
        private static System.Void .cctor(); // 0x06000CFF
    }

    // Token: 0x020002A2 | TypeDefIndex: 673
    internal sealed class ReadNextMap : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000741
        private System.Void .ctor(); // 0x06000D00
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D01
        private static System.Void .cctor(); // 0x06000D02
    }

    // Token: 0x020002A3 | TypeDefIndex: 674
    internal sealed class ReadNextArray : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000742
        private System.Void .ctor(); // 0x06000D03
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D04
        private static System.Void .cctor(); // 0x06000D05
    }

    // Token: 0x020002A4 | TypeDefIndex: 675
    internal sealed class ReadNextFixStr : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000743
        private System.Void .ctor(); // 0x06000D06
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D07
        private static System.Void .cctor(); // 0x06000D08
    }

    // Token: 0x020002A5 | TypeDefIndex: 676
    internal sealed class ReadNextStr8 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000744
        private System.Void .ctor(); // 0x06000D09
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D0A
        private static System.Void .cctor(); // 0x06000D0B
    }

    // Token: 0x020002A6 | TypeDefIndex: 677
    internal sealed class ReadNextStr16 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000745
        private System.Void .ctor(); // 0x06000D0C
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D0D
        private static System.Void .cctor(); // 0x06000D0E
    }

    // Token: 0x020002A7 | TypeDefIndex: 678
    internal sealed class ReadNextStr32 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000746
        private System.Void .ctor(); // 0x06000D0F
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D10
        private static System.Void .cctor(); // 0x06000D11
    }

    // Token: 0x020002A8 | TypeDefIndex: 679
    internal sealed class ReadNextBin8 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000747
        private System.Void .ctor(); // 0x06000D12
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D13
        private static System.Void .cctor(); // 0x06000D14
    }

    // Token: 0x020002A9 | TypeDefIndex: 680
    internal sealed class ReadNextBin16 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000748
        private System.Void .ctor(); // 0x06000D15
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D16
        private static System.Void .cctor(); // 0x06000D17
    }

    // Token: 0x020002AA | TypeDefIndex: 681
    internal sealed class ReadNextBin32 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x04000749
        private System.Void .ctor(); // 0x06000D18
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D19
        private static System.Void .cctor(); // 0x06000D1A
    }

    // Token: 0x020002AB | TypeDefIndex: 682
    internal sealed class ReadNextExt8 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400074A
        private System.Void .ctor(); // 0x06000D1B
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D1C
        private static System.Void .cctor(); // 0x06000D1D
    }

    // Token: 0x020002AC | TypeDefIndex: 683
    internal sealed class ReadNextExt16 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400074B
        private System.Void .ctor(); // 0x06000D1E
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D1F
        private static System.Void .cctor(); // 0x06000D20
    }

    // Token: 0x020002AD | TypeDefIndex: 684
    internal sealed class ReadNextExt32 : MessagePack.Decoders.IReadNextDecoder
    {
        Type#36896 Instance; // 0x0400074C
        private System.Void .ctor(); // 0x06000D21
        public virtual System.Int32 Read(Type#25965 bytes, System.Int32 offset); // 0x06000D22
        private static System.Void .cctor(); // 0x06000D23
    }

}