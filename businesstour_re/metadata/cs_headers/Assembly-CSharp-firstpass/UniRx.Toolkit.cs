// Assembly: Assembly-CSharp-firstpass.dll

namespace UniRx.Toolkit
{
    // Token: 0x02000195 | TypeDefIndex: 14034
    public abstract class ObjectPool`1 : System.IDisposable
    {
        Type#28949 isDisposed; // 0x04000476
        Type#21463 q; // 0x04000477
        System.Int32 MaxPoolCount { get; } // 0x17000109
        System.Int32 Count { get; } // 0x1700010A
        protected System.Int32 get_MaxPoolCount(); // 0x06000A3E
        protected abstract Type#2462 CreateInstance(); // 0x06000A3F
        protected virtual System.Void OnBeforeRent(Type#2462 instance); // 0x06000A40
        protected virtual System.Void OnBeforeReturn(Type#2462 instance); // 0x06000A41
        protected virtual System.Void OnClear(Type#2462 instance); // 0x06000A42
        public System.Int32 get_Count(); // 0x06000A43
        public Type#2462 Rent(); // 0x06000A44
        public System.Void Return(Type#2462 instance); // 0x06000A45
        public System.Void Clear(Type#28971 callOnBeforeRent); // 0x06000A46
        public System.Void Shrink(System.Single instanceCountRatio, System.Int32 minSize, Type#28971 callOnBeforeRent); // 0x06000A47
        public System.IDisposable StartShrinkTimer(System.TimeSpan checkInterval, System.Single instanceCountRatio, System.Int32 minSize, Type#28971 callOnBeforeRent); // 0x06000A48
        public Type#15182 PreloadAsync(System.Int32 preloadCount, System.Int32 threshold); // 0x06000A49
        private System.Collections.IEnumerator PreloadCore(System.Int32 preloadCount, System.Int32 threshold, Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x06000A4A
        protected virtual System.Void Dispose(System.Boolean disposing); // 0x06000A4B
        public virtual System.Void Dispose(); // 0x06000A4C
        protected System.Void .ctor(); // 0x06000A4D

        // Token: 0x02000196 | TypeDefIndex: 14031
        private sealed class <>c__DisplayClass14_0
        {
            Type#19283 <>4__this; // 0x04000478
            Type#44809 instanceCountRatio; // 0x04000479
            Type#38105 minSize; // 0x0400047A
            Type#28953 callOnBeforeRent; // 0x0400047B
            public System.Void .ctor(); // 0x06000A4E
            internal System.Boolean <StartShrinkTimer>b__0(System.Int64 _); // 0x06000A4F
            internal System.Void <StartShrinkTimer>b__1(System.Int64 _); // 0x06000A50
        }

        // Token: 0x02000197 | TypeDefIndex: 14032
        private sealed class <>c__DisplayClass15_0
        {
            Type#19284 <>4__this; // 0x0400047C
            Type#38105 preloadCount; // 0x0400047D
            Type#38105 threshold; // 0x0400047E
            public System.Void .ctor(); // 0x06000A51
            internal System.Collections.IEnumerator <PreloadAsync>b__0(Type#15706 observer, System.Threading.CancellationToken cancel); // 0x06000A52
        }

        // Token: 0x02000198 | TypeDefIndex: 14033
        private sealed class <PreloadCore>d__16 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400047F
            Type#41085 <>2__current; // 0x04000480
            Type#38105 preloadCount; // 0x04000481
            Type#19285 <>4__this; // 0x04000482
            Type#38105 threshold; // 0x04000483
            Type#15707 observer; // 0x04000484
            Type#29413 cancellationToken; // 0x04000485
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700010B
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700010C
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000A53
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000A54
            private virtual System.Boolean MoveNext(); // 0x06000A55
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000A56
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000A57
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000A58
        }
    }

    // Token: 0x02000199 | TypeDefIndex: 14038
    public abstract class AsyncObjectPool`1 : System.IDisposable
    {
        Type#28949 isDisposed; // 0x04000486
        Type#21462 q; // 0x04000487
        System.Int32 MaxPoolCount { get; } // 0x1700010D
        System.Int32 Count { get; } // 0x1700010E
        protected System.Int32 get_MaxPoolCount(); // 0x06000A59
        protected abstract Type#14474 CreateInstanceAsync(); // 0x06000A5A
        protected virtual System.Void OnBeforeRent(Type#1922 instance); // 0x06000A5B
        protected virtual System.Void OnBeforeReturn(Type#1922 instance); // 0x06000A5C
        protected virtual System.Void OnClear(Type#1922 instance); // 0x06000A5D
        public System.Int32 get_Count(); // 0x06000A5E
        public Type#14474 RentAsync(); // 0x06000A5F
        public System.Void Return(Type#1922 instance); // 0x06000A60
        public System.Void Shrink(System.Single instanceCountRatio, System.Int32 minSize, Type#28971 callOnBeforeRent); // 0x06000A61
        public System.IDisposable StartShrinkTimer(System.TimeSpan checkInterval, System.Single instanceCountRatio, System.Int32 minSize, Type#28971 callOnBeforeRent); // 0x06000A62
        public System.Void Clear(Type#28971 callOnBeforeRent); // 0x06000A63
        public Type#15182 PreloadAsync(System.Int32 preloadCount, System.Int32 threshold); // 0x06000A64
        private System.Collections.IEnumerator PreloadCore(System.Int32 preloadCount, System.Int32 threshold, Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x06000A65
        protected virtual System.Void Dispose(System.Boolean disposing); // 0x06000A66
        public virtual System.Void Dispose(); // 0x06000A67
        protected System.Void .ctor(); // 0x06000A68
        private System.Void <RentAsync>b__10_0(Type#1922 x); // 0x06000A69
        private System.Void <PreloadCore>b__16_0(Type#1922 x); // 0x06000A6A

        // Token: 0x0200019A | TypeDefIndex: 14035
        private sealed class <>c__DisplayClass13_0
        {
            Type#7324 <>4__this; // 0x04000488
            Type#44809 instanceCountRatio; // 0x04000489
            Type#38105 minSize; // 0x0400048A
            Type#28953 callOnBeforeRent; // 0x0400048B
            public System.Void .ctor(); // 0x06000A6B
            internal System.Boolean <StartShrinkTimer>b__0(System.Int64 _); // 0x06000A6C
            internal System.Void <StartShrinkTimer>b__1(System.Int64 _); // 0x06000A6D
        }

        // Token: 0x0200019B | TypeDefIndex: 14036
        private sealed class <>c__DisplayClass15_0
        {
            Type#7325 <>4__this; // 0x0400048C
            Type#38105 preloadCount; // 0x0400048D
            Type#38105 threshold; // 0x0400048E
            public System.Void .ctor(); // 0x06000A6E
            internal System.Collections.IEnumerator <PreloadAsync>b__0(Type#15706 observer, System.Threading.CancellationToken cancel); // 0x06000A6F
        }

        // Token: 0x0200019C | TypeDefIndex: 14037
        private sealed class <PreloadCore>d__16 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400048F
            Type#41085 <>2__current; // 0x04000490
            Type#38105 preloadCount; // 0x04000491
            Type#7326 <>4__this; // 0x04000492
            Type#38105 threshold; // 0x04000493
            Type#29413 cancellationToken; // 0x04000494
            Type#15707 observer; // 0x04000495
            Type#19333 <awaiter>5__2; // 0x04000496
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700010F
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000110
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000A70
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000A71
            private virtual System.Boolean MoveNext(); // 0x06000A72
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000A73
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000A74
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000A75
        }
    }

}