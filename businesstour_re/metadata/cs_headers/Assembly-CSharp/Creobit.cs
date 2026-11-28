// Assembly: Assembly-CSharp.dll

namespace Creobit
{
    // Token: 0x020015BB | TypeDefIndex: 5564
    public static class ChainBlockExtensions
    {
        public static System.Void Execute(Type#12165 chain, System.Action onComplete, Type#6601 onFailure); // 0x06008DAA
        public static System.Void Execute(Type#12165 chain, Type#6132 handler); // 0x06008DAB
        private static System.Void Start(Type#12706 pointer, Type#6132 handler); // 0x06008DAC

        // Token: 0x020015BC | TypeDefIndex: 5562
        private sealed class <>c__DisplayClass0_0
        {
            Type#27436 onComplete; // 0x0400452A
            Type#6602 onFailure; // 0x0400452B
            public System.Void .ctor(); // 0x06008DAD
            internal System.Void <Execute>g__OnExecuted|0(Type#19152 error); // 0x06008DAE
        }

        // Token: 0x020015BD | TypeDefIndex: 5563
        private sealed class <>c__DisplayClass2_0
        {
            Type#6133 handler; // 0x0400452C
            Type#12707 pointer; // 0x0400452D
            public System.Void .ctor(); // 0x06008DAF
            internal System.Void <Start>g__OnExecuted|0(Type#19152 error); // 0x06008DB0
        }
    }

    // Token: 0x020015BE | TypeDefIndex: 5565
    public interface IChainBlock`1
    {
        System.Void Execute(Type#5954 handler); // 0x06008DB1
    }

    // Token: 0x020015BF | TypeDefIndex: 5566
    public sealed class SimpleChainBlock`1 : Type#11164
    {
        Type#6059 Action; // 0x0400452E
        public System.Void .ctor(Type#6058 action); // 0x06008DB2
        private virtual System.Void Creobit.IChainBlock<T>.Execute(Type#5977 handler); // 0x06008DB3
    }

}