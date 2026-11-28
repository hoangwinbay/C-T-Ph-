// Assembly: Assembly-CSharp.dll

namespace MessagePack.Unity
{
    // Token: 0x020001BE | TypeDefIndex: 445
    public sealed class Vector2Formatter : Type#14006, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Vector2 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000A92
        public virtual UnityEngine.Vector2 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000A93
        public System.Void .ctor(); // 0x06000A94
    }

    // Token: 0x020001BF | TypeDefIndex: 446
    public sealed class Vector3Formatter : Type#14008, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Vector3 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000A95
        public virtual UnityEngine.Vector3 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000A96
        public System.Void .ctor(); // 0x06000A97
    }

    // Token: 0x020001C0 | TypeDefIndex: 447
    public sealed class Vector4Formatter : Type#14010, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Vector4 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000A98
        public virtual UnityEngine.Vector4 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000A99
        public System.Void .ctor(); // 0x06000A9A
    }

    // Token: 0x020001C1 | TypeDefIndex: 448
    public sealed class QuaternionFormatter : Type#13968, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Quaternion value, MessagePack.IFormatterResolver formatterResolver); // 0x06000A9B
        public virtual UnityEngine.Quaternion Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000A9C
        public System.Void .ctor(); // 0x06000A9D
    }

    // Token: 0x020001C2 | TypeDefIndex: 449
    public sealed class ColorFormatter : Type#13925, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Color value, MessagePack.IFormatterResolver formatterResolver); // 0x06000A9E
        public virtual UnityEngine.Color Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000A9F
        public System.Void .ctor(); // 0x06000AA0
    }

    // Token: 0x020001C3 | TypeDefIndex: 450
    public sealed class BoundsFormatter : Type#13917, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Bounds value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AA1
        public virtual UnityEngine.Bounds Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AA2
        public System.Void .ctor(); // 0x06000AA3
    }

    // Token: 0x020001C4 | TypeDefIndex: 451
    public sealed class RectFormatter : Type#13971, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Rect value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AA4
        public virtual UnityEngine.Rect Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AA5
        public System.Void .ctor(); // 0x06000AA6
    }

    // Token: 0x020001C5 | TypeDefIndex: 452
    public sealed class WrapModeFormatter : Type#14013, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.WrapMode value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AA7
        public virtual UnityEngine.WrapMode Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AA8
        public System.Void .ctor(); // 0x06000AA9
    }

    // Token: 0x020001C6 | TypeDefIndex: 453
    public sealed class GradientModeFormatter : Type#13941, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.GradientMode value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AAA
        public virtual UnityEngine.GradientMode Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AAB
        public System.Void .ctor(); // 0x06000AAC
    }

    // Token: 0x020001C7 | TypeDefIndex: 454
    public sealed class KeyframeFormatter : Type#13953, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Keyframe value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AAD
        public virtual UnityEngine.Keyframe Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AAE
        public System.Void .ctor(); // 0x06000AAF
    }

    // Token: 0x020001C8 | TypeDefIndex: 455
    public sealed class AnimationCurveFormatter : Type#13909, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.AnimationCurve value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AB0
        public virtual UnityEngine.AnimationCurve Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AB1
        public System.Void .ctor(); // 0x06000AB2
    }

    // Token: 0x020001C9 | TypeDefIndex: 456
    public sealed class Matrix4x4Formatter : Type#13955, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Matrix4x4 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AB3
        public virtual UnityEngine.Matrix4x4 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AB4
        public System.Void .ctor(); // 0x06000AB5
    }

    // Token: 0x020001CA | TypeDefIndex: 457
    public sealed class GradientColorKeyFormatter : Type#13940, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.GradientColorKey value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AB6
        public virtual UnityEngine.GradientColorKey Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AB7
        public System.Void .ctor(); // 0x06000AB8
    }

    // Token: 0x020001CB | TypeDefIndex: 458
    public sealed class GradientAlphaKeyFormatter : Type#13939, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.GradientAlphaKey value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AB9
        public virtual UnityEngine.GradientAlphaKey Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000ABA
        public System.Void .ctor(); // 0x06000ABB
    }

    // Token: 0x020001CC | TypeDefIndex: 459
    public sealed class GradientFormatter : Type#13938, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Gradient value, MessagePack.IFormatterResolver formatterResolver); // 0x06000ABC
        public virtual UnityEngine.Gradient Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000ABD
        public System.Void .ctor(); // 0x06000ABE
    }

    // Token: 0x020001CD | TypeDefIndex: 460
    public sealed class Color32Formatter : Type#13926, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Color32 value, MessagePack.IFormatterResolver formatterResolver); // 0x06000ABF
        public virtual UnityEngine.Color32 Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AC0
        public System.Void .ctor(); // 0x06000AC1
    }

    // Token: 0x020001CE | TypeDefIndex: 461
    public sealed class RectOffsetFormatter : Type#13973, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.RectOffset value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AC2
        public virtual UnityEngine.RectOffset Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AC3
        public System.Void .ctor(); // 0x06000AC4
    }

    // Token: 0x020001CF | TypeDefIndex: 462
    public sealed class LayerMaskFormatter : Type#13954, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.LayerMask value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AC5
        public virtual UnityEngine.LayerMask Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AC6
        public System.Void .ctor(); // 0x06000AC7
    }

    // Token: 0x020001D0 | TypeDefIndex: 463
    public sealed class Vector2IntFormatter : Type#14007, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Vector2Int value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AC8
        public virtual UnityEngine.Vector2Int Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AC9
        public System.Void .ctor(); // 0x06000ACA
    }

    // Token: 0x020001D1 | TypeDefIndex: 464
    public sealed class Vector3IntFormatter : Type#14009, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.Vector3Int value, MessagePack.IFormatterResolver formatterResolver); // 0x06000ACB
        public virtual UnityEngine.Vector3Int Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000ACC
        public System.Void .ctor(); // 0x06000ACD
    }

    // Token: 0x020001D2 | TypeDefIndex: 465
    public sealed class RangeIntFormatter : Type#13970, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.RangeInt value, MessagePack.IFormatterResolver formatterResolver); // 0x06000ACE
        public virtual UnityEngine.RangeInt Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000ACF
        public System.Void .ctor(); // 0x06000AD0
    }

    // Token: 0x020001D3 | TypeDefIndex: 466
    public sealed class RectIntFormatter : Type#13972, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.RectInt value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AD1
        public virtual UnityEngine.RectInt Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AD2
        public System.Void .ctor(); // 0x06000AD3
    }

    // Token: 0x020001D4 | TypeDefIndex: 467
    public sealed class BoundsIntFormatter : Type#13918, MessagePack.Formatters.IMessagePackFormatter
    {
        public virtual System.Int32 Serialize(Type#24383 bytes, System.Int32 offset, UnityEngine.BoundsInt value, MessagePack.IFormatterResolver formatterResolver); // 0x06000AD4
        public virtual UnityEngine.BoundsInt Deserialize(Type#25965 bytes, System.Int32 offset, MessagePack.IFormatterResolver formatterResolver, Type#24658 readSize); // 0x06000AD5
        public System.Void .ctor(); // 0x06000AD6
    }

    // Token: 0x020001D5 | TypeDefIndex: 469
    public class UnityResolver : MessagePack.IFormatterResolver
    {
        Type#35838 Instance; // 0x04000652
        private System.Void .ctor(); // 0x06000AD7
        public virtual Type#13816 GetFormatter(); // 0x06000AD8
        private static System.Void .cctor(); // 0x06000AD9

        // Token: 0x020001D6 | TypeDefIndex: 468
        private static class FormatterCache`1
        {
            Type#13848 formatter; // 0x04000653
            private static System.Void .cctor(); // 0x06000ADA
        }
    }

    // Token: 0x020001D7 | TypeDefIndex: 470
    internal static class UnityResolveryResolverGetFormatterHelper
    {
        Type#8587 formatterMap; // 0x04000654
        internal static System.Object GetFormatter(System.Type t); // 0x06000ADB
        private static System.Void .cctor(); // 0x06000ADC
    }

}