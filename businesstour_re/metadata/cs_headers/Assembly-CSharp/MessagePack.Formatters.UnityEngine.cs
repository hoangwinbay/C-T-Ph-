// Assembly: Assembly-CSharp.dll

namespace MessagePack.Formatters.UnityEngine
{
    // Token: 0x0200037A | TypeDefIndex: 889
    public sealed class RuntimePlatformFormatter : Type#13977, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.RuntimePlatform value, MessagePack.IFormatterResolver formatterResolver); // 0x06001088
        public virtual UnityEngine.RuntimePlatform Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06001089
        public System.Void .ctor(); // 0x0600108A
    }

}