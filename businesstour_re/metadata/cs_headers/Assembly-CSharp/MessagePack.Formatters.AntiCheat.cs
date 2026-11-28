// Assembly: Assembly-CSharp.dll

namespace MessagePack.Formatters.AntiCheat
{
    // Token: 0x02000376 | TypeDefIndex: 885
    public sealed class ObscuredIntFormatter : Type#13961, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41214 Instance; // 0x040008D6
        private System.Void .ctor(); // 0x06001078
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, CodeStage.AntiCheat.ObscuredTypes.ObscuredInt value, MessagePack.IFormatterResolver formatterResolver); // 0x06001079
        public virtual CodeStage.AntiCheat.ObscuredTypes.ObscuredInt Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600107A
        private static System.Void .cctor(); // 0x0600107B
    }

    // Token: 0x02000377 | TypeDefIndex: 886
    public sealed class ObscuredIntArrayFormatter : Type#13899, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41212 Instance; // 0x040008D7
        private System.Void .ctor(); // 0x0600107C
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, Type#26535 value, MessagePack.IFormatterResolver formatterResolver); // 0x0600107D
        public virtual Type#26535 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x0600107E
        private static System.Void .cctor(); // 0x0600107F
    }

    // Token: 0x02000378 | TypeDefIndex: 887
    public sealed class ObscuredBoolFormatter : Type#13960, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41168 Instance; // 0x040008D8
        private System.Void .ctor(); // 0x06001080
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, CodeStage.AntiCheat.ObscuredTypes.ObscuredBool value, MessagePack.IFormatterResolver formatterResolver); // 0x06001081
        public virtual CodeStage.AntiCheat.ObscuredTypes.ObscuredBool Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001082
        private static System.Void .cctor(); // 0x06001083
    }

    // Token: 0x02000379 | TypeDefIndex: 888
    public sealed class ObscuredStringFormatter : Type#13962, MessagePack.Formatters.IMessagePackFormatter
    {
        Type#41231 Instance; // 0x040008D9
        private System.Void .ctor(); // 0x06001084
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, CodeStage.AntiCheat.ObscuredTypes.ObscuredString value, MessagePack.IFormatterResolver formatterResolver); // 0x06001085
        public virtual CodeStage.AntiCheat.ObscuredTypes.ObscuredString Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001086
        private static System.Void .cctor(); // 0x06001087
    }

}