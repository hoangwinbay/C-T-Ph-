// Assembly: Assembly-CSharp.dll

namespace MessagePack.LZ4
{
    // Token: 0x020002AE | TypeDefIndex: 686
    public static class LZ4Codec
    {
        Type#38124 MEMORY_USAGE; // 0x0400074D
        Type#38124 NOTCOMPRESSIBLE_DETECTIONLEVEL; // 0x0400074E
        Type#38124 MINMATCH; // 0x0400074F
        Type#38124 SKIPSTRENGTH; // 0x04000750
        Type#38124 COPYLENGTH; // 0x04000751
        Type#38124 LASTLITERALS; // 0x04000752
        Type#38124 MFLIMIT; // 0x04000753
        Type#38124 MINLENGTH; // 0x04000754
        Type#38124 MAXD_LOG; // 0x04000755
        Type#38124 MAXD; // 0x04000756
        Type#38124 MAXD_MASK; // 0x04000757
        Type#38124 MAX_DISTANCE; // 0x04000758
        Type#38124 ML_BITS; // 0x04000759
        Type#38124 ML_MASK; // 0x0400075A
        Type#38124 RUN_BITS; // 0x0400075B
        Type#38124 RUN_MASK; // 0x0400075C
        Type#38124 STEPSIZE_64; // 0x0400075D
        Type#38124 STEPSIZE_32; // 0x0400075E
        Type#38124 LZ4_64KLIMIT; // 0x0400075F
        Type#38124 HASH_LOG; // 0x04000760
        Type#38124 HASH_TABLESIZE; // 0x04000761
        Type#38124 HASH_ADJUST; // 0x04000762
        Type#38124 HASH64K_LOG; // 0x04000763
        Type#38124 HASH64K_TABLESIZE; // 0x04000764
        Type#38124 HASH64K_ADJUST; // 0x04000765
        Type#38124 HASHHC_LOG; // 0x04000766
        Type#38124 HASHHC_TABLESIZE; // 0x04000767
        Type#38124 HASHHC_ADJUST; // 0x04000768
        Type#26390 DECODER_TABLE_32; // 0x04000769
        Type#26390 DECODER_TABLE_64; // 0x0400076A
        Type#26390 DEBRUIJN_TABLE_32; // 0x0400076B
        Type#26390 DEBRUIJN_TABLE_64; // 0x0400076C
        Type#38124 MAX_NB_ATTEMPTS; // 0x0400076D
        Type#38124 OPTIMAL_ML; // 0x0400076E
        Type#38124 BLOCK_COPY_LIMIT; // 0x0400076F
        public static System.Int32 MaximumOutputLength(System.Int32 inputLength); // 0x06000D24
        internal static System.Void CheckArguments(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D25
        public static System.Int32 Encode(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D26
        public static System.Int32 Decode(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D27
        private static System.Void Assert(System.Boolean condition, System.String errorMessage); // 0x06000D28
        internal static System.Void Poke2(Type#25965 buffer, System.Int32 offset, System.UInt16 value); // 0x06000D29
        internal static System.UInt16 Peek2(Type#25965 buffer, System.Int32 offset); // 0x06000D2A
        internal static System.UInt32 Peek4(Type#25965 buffer, System.Int32 offset); // 0x06000D2B
        private static System.UInt32 Xor4(Type#25965 buffer, System.Int32 offset1, System.Int32 offset2); // 0x06000D2C
        private static System.UInt64 Xor8(Type#25965 buffer, System.Int32 offset1, System.Int32 offset2); // 0x06000D2D
        private static System.Boolean Equal2(Type#25965 buffer, System.Int32 offset1, System.Int32 offset2); // 0x06000D2E
        private static System.Boolean Equal4(Type#25965 buffer, System.Int32 offset1, System.Int32 offset2); // 0x06000D2F
        private static System.Void Copy4(Type#25965 buf, System.Int32 src, System.Int32 dst); // 0x06000D30
        private static System.Void Copy8(Type#25965 buf, System.Int32 src, System.Int32 dst); // 0x06000D31
        private static System.Void BlockCopy(Type#25965 src, System.Int32 src_0, Type#25965 dst, System.Int32 dst_0, System.Int32 len); // 0x06000D32
        private static System.Int32 WildCopy(Type#25965 src, System.Int32 src_0, Type#25965 dst, System.Int32 dst_0, System.Int32 dst_end); // 0x06000D33
        private static System.Int32 SecureCopy(Type#25965 buffer, System.Int32 src, System.Int32 dst, System.Int32 dst_end); // 0x06000D34
        public static System.Int32 Encode32Safe(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D35
        public static System.Int32 Encode64Safe(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D36
        public static System.Int32 Decode32Safe(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D37
        public static System.Int32 Decode64Safe(Type#25965 input, System.Int32 inputOffset, System.Int32 inputLength, Type#25965 output, System.Int32 outputOffset, System.Int32 outputLength); // 0x06000D38
        private static System.Int32 LZ4_compressCtx_safe32(Type#26378 hash_table, Type#25965 src, Type#25965 dst, System.Int32 src_0, System.Int32 dst_0, System.Int32 src_len, System.Int32 dst_maxlen); // 0x06000D39
        private static System.Int32 LZ4_compress64kCtx_safe32(Type#26813 hash_table, Type#25965 src, Type#25965 dst, System.Int32 src_0, System.Int32 dst_0, System.Int32 src_len, System.Int32 dst_maxlen); // 0x06000D3A
        private static System.Int32 LZ4_uncompress_safe32(Type#25965 src, Type#25965 dst, System.Int32 src_0, System.Int32 dst_0, System.Int32 dst_len); // 0x06000D3B
        private static System.Int32 LZ4_compressCtx_safe64(Type#26378 hash_table, Type#25965 src, Type#25965 dst, System.Int32 src_0, System.Int32 dst_0, System.Int32 src_len, System.Int32 dst_maxlen); // 0x06000D3C
        private static System.Int32 LZ4_compress64kCtx_safe64(Type#26813 hash_table, Type#25965 src, Type#25965 dst, System.Int32 src_0, System.Int32 dst_0, System.Int32 src_len, System.Int32 dst_maxlen); // 0x06000D3D
        private static System.Int32 LZ4_uncompress_safe64(Type#25965 src, Type#25965 dst, System.Int32 src_0, System.Int32 dst_0, System.Int32 dst_len); // 0x06000D3E
        private static System.Void .cctor(); // 0x06000D3F

        // Token: 0x020002AF | TypeDefIndex: 685
        internal static class HashTablePool
        {
            Type#26816 ushortPool; // 0x04000770
            Type#26822 uintPool; // 0x04000771
            Type#26385 intPool; // 0x04000772
            public static Type#26813 GetUShortHashTablePool(); // 0x06000D40
            public static Type#26818 GetUIntHashTablePool(); // 0x06000D41
            public static Type#26378 GetIntHashTablePool(); // 0x06000D42
        }
    }

}