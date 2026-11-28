// Assembly: Assembly-CSharp-firstpass.dll

namespace UniRx
{
    // Token: 0x02000025 | TypeDefIndex: 13666
    public static class WebRequestExtensions
    {
        private static Type#14458 AbortableDeferredAsyncRequest(Type#10870 begin, Type#10451 end, System.Net.WebRequest request); // 0x060001A2
        public static Type#15189 GetResponseAsObservable(System.Net.WebRequest request); // 0x060001A3
        public static Type#15160 GetResponseAsObservable(System.Net.HttpWebRequest request); // 0x060001A4
        public static Type#15177 GetRequestStreamAsObservable(System.Net.WebRequest request); // 0x060001A5

        // Token: 0x02000026 | TypeDefIndex: 13663
        private sealed class <>c__DisplayClass0_0`1
        {
            Type#10871 begin; // 0x040000D7
            Type#10458 end; // 0x040000D8
            Type#49531 request; // 0x040000D9
            public System.Void .ctor(); // 0x060001A6
            internal System.IDisposable <AbortableDeferredAsyncRequest>b__0(Type#15516 observer); // 0x060001A7
        }

        // Token: 0x02000027 | TypeDefIndex: 13664
        private sealed class <>c__DisplayClass0_1`1
        {
            Type#38105 isCompleted; // 0x040000DA
            Type#35653 subscription; // 0x040000DB
            Type#5785 CS$<>8__locals1; // 0x040000DC
            public System.Void .ctor(); // 0x060001A8
            internal Type#3623 <AbortableDeferredAsyncRequest>b__1(System.IAsyncResult ar); // 0x060001A9
            internal System.Void <AbortableDeferredAsyncRequest>b__2(); // 0x060001AA
        }

        // Token: 0x02000028 | TypeDefIndex: 13665
        private sealed class <>c__DisplayClass2_0
        {
            Type#34935 request; // 0x040000DD
            public System.Void .ctor(); // 0x060001AB
            internal System.Net.HttpWebResponse <GetResponseAsObservable>b__0(System.IAsyncResult ar); // 0x060001AC
        }
    }

    // Token: 0x02000029 | TypeDefIndex: 13667
    public sealed class BooleanDisposable : System.IDisposable, UniRx.ICancelable
    {
        Type#28949 <IsDisposed>k__BackingField; // 0x040000DE
        System.Boolean IsDisposed { get; set; } // 0x17000008
        public virtual System.Boolean get_IsDisposed(); // 0x060001AD
        private System.Void set_IsDisposed(System.Boolean value); // 0x060001AE
        public System.Void .ctor(); // 0x060001AF
        internal System.Void .ctor(System.Boolean isDisposed); // 0x060001B0
        public virtual System.Void Dispose(); // 0x060001B1
    }

    // Token: 0x0200002A | TypeDefIndex: 13668
    public sealed class CancellationDisposable : UniRx.ICancelable, System.IDisposable
    {
        Type#29429 _cts; // 0x040000DF
        System.Threading.CancellationToken Token { get; } // 0x17000009
        System.Boolean IsDisposed { get; } // 0x1700000A
        public System.Void .ctor(System.Threading.CancellationTokenSource cts); // 0x060001B2
        public System.Void .ctor(); // 0x060001B3
        public System.Threading.CancellationToken get_Token(); // 0x060001B4
        public virtual System.Void Dispose(); // 0x060001B5
        public virtual System.Boolean get_IsDisposed(); // 0x060001B6
    }

    // Token: 0x0200002B | TypeDefIndex: 13669
    public sealed class CompositeDisposable : Type#11373, Type#12395, System.Collections.IEnumerable, System.IDisposable, UniRx.ICancelable
    {
        Type#41090 _gate; // 0x040000E0
        Type#28949 _disposed; // 0x040000E1
        Type#17931 _disposables; // 0x040000E2
        Type#38101 _count; // 0x040000E3
        Type#38124 SHRINK_THRESHOLD; // 0x040000E4
        System.Int32 Count { get; } // 0x1700000B
        System.Boolean IsReadOnly { get; } // 0x1700000C
        System.Boolean IsDisposed { get; } // 0x1700000D
        public System.Void .ctor(); // 0x060001B7
        public System.Void .ctor(System.Int32 capacity); // 0x060001B8
        public System.Void .ctor(Type#26258 disposables); // 0x060001B9
        public System.Void .ctor(Type#12395 disposables); // 0x060001BA
        public virtual System.Int32 get_Count(); // 0x060001BB
        public virtual System.Void Add(System.IDisposable item); // 0x060001BC
        public virtual System.Boolean Remove(System.IDisposable item); // 0x060001BD
        public virtual System.Void Dispose(); // 0x060001BE
        public virtual System.Void Clear(); // 0x060001BF
        public virtual System.Boolean Contains(System.IDisposable item); // 0x060001C0
        public virtual System.Void CopyTo(Type#26258 array, System.Int32 arrayIndex); // 0x060001C1
        public virtual System.Boolean get_IsReadOnly(); // 0x060001C2
        public virtual Type#12815 GetEnumerator(); // 0x060001C3
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060001C4
        public virtual System.Boolean get_IsDisposed(); // 0x060001C5
    }

    // Token: 0x0200002C | TypeDefIndex: 13670
    public sealed class DictionaryDisposable`2 : System.IDisposable, Type#11668, Type#11301, Type#12223, System.Collections.IEnumerable
    {
        Type#28949 isDisposed; // 0x040000E5
        Type#8012 inner; // 0x040000E6
        Type#4150 Item { get; set; } // 0x1700000E
        System.Int32 Count { get; } // 0x1700000F
        Type#16948 Keys { get; } // 0x17000010
        Type#23417 Values { get; } // 0x17000011
        System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; } // 0x17000012
        Type#11225 System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; } // 0x17000013
        Type#11276 System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; } // 0x17000014
        public System.Void .ctor(); // 0x060001C6
        public System.Void .ctor(Type#12904 comparer); // 0x060001C7
        public virtual Type#4150 get_Item(Type#2067 key); // 0x060001C8
        public virtual System.Void set_Item(Type#2067 key, Type#4150 value); // 0x060001C9
        public virtual System.Int32 get_Count(); // 0x060001CA
        public Type#16948 get_Keys(); // 0x060001CB
        public Type#23417 get_Values(); // 0x060001CC
        public virtual System.Void Add(Type#2067 key, Type#4150 value); // 0x060001CD
        public virtual System.Void Clear(); // 0x060001CE
        public virtual System.Boolean Remove(Type#2067 key); // 0x060001CF
        public virtual System.Boolean ContainsKey(Type#2067 key); // 0x060001D0
        public virtual System.Boolean TryGetValue(Type#2067 key, Type#24196 value); // 0x060001D1
        public Type#9028 GetEnumerator(); // 0x060001D2
        private virtual System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly(); // 0x060001D3
        private virtual Type#11225 System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys(); // 0x060001D4
        private virtual Type#11276 System.Collections.Generic.IDictionary<TKey,TValue>.get_Values(); // 0x060001D5
        public System.Void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x060001D6
        public System.Void OnDeserialization(System.Object sender); // 0x060001D7
        private virtual System.Void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(Type#16971 item); // 0x060001D8
        private virtual System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(Type#16971 item); // 0x060001D9
        private virtual System.Void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(Type#25793 array, System.Int32 arrayIndex); // 0x060001DA
        private virtual Type#12736 System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator(); // 0x060001DB
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060001DC
        private virtual System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(Type#16971 item); // 0x060001DD
        public virtual System.Void Dispose(); // 0x060001DE
    }

    // Token: 0x0200002D | TypeDefIndex: 13674
    public static class Disposable
    {
        Type#35655 Empty; // 0x040000E7
        public static System.IDisposable Create(System.Action disposeAction); // 0x060001DF
        public static System.IDisposable CreateWithState(Type#370 state, Type#5881 disposeAction); // 0x060001E0
        private static System.Void .cctor(); // 0x060001E1

        // Token: 0x0200002E | TypeDefIndex: 13671
        private class EmptyDisposable : System.IDisposable
        {
            Type#52587 Singleton; // 0x040000E8
            private System.Void .ctor(); // 0x060001E2
            public virtual System.Void Dispose(); // 0x060001E3
            private static System.Void .cctor(); // 0x060001E4
        }

        // Token: 0x0200002F | TypeDefIndex: 13672
        private class AnonymousDisposable : System.IDisposable
        {
            Type#28949 isDisposed; // 0x040000E9
            Type#27440 dispose; // 0x040000EA
            public System.Void .ctor(System.Action dispose); // 0x060001E5
            public virtual System.Void Dispose(); // 0x060001E6
        }

        // Token: 0x02000030 | TypeDefIndex: 13673
        private class AnonymousDisposable`1 : System.IDisposable
        {
            Type#28949 isDisposed; // 0x040000EB
            Type#3006 state; // 0x040000EC
            Type#5985 dispose; // 0x040000ED
            public System.Void .ctor(Type#3005 state, Type#5984 dispose); // 0x060001E7
            public virtual System.Void Dispose(); // 0x060001E8
        }
    }

    // Token: 0x02000031 | TypeDefIndex: 13676
    public static class DisposableExtensions
    {
        public static Type#371 AddTo(Type#371 disposable, Type#11373 container); // 0x060001E9
        public static Type#373 AddTo(Type#373 disposable, UnityEngine.GameObject gameObject); // 0x060001EA
        private static System.Collections.IEnumerator MonitorTriggerHealth(UniRx.Triggers.ObservableDestroyTrigger trigger, UnityEngine.GameObject targetGameObject); // 0x060001EB
        public static Type#372 AddTo(Type#372 disposable, UnityEngine.Component gameObjectComponent); // 0x060001EC
        public static Type#375 AddTo(Type#375 disposable, Type#11373 container, UnityEngine.GameObject gameObject); // 0x060001ED
        public static Type#374 AddTo(Type#374 disposable, Type#11373 container, UnityEngine.Component gameObjectComponent); // 0x060001EE

        // Token: 0x02000032 | TypeDefIndex: 13675
        private sealed class <MonitorTriggerHealth>d__2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040000EE
            Type#41085 <>2__current; // 0x040000EF
            Type#41263 trigger; // 0x040000F0
            Type#33908 targetGameObject; // 0x040000F1
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000015
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000016
            public System.Void .ctor(System.Int32 <>1__state); // 0x060001EF
            private virtual System.Void System.IDisposable.Dispose(); // 0x060001F0
            private virtual System.Boolean MoveNext(); // 0x060001F1
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060001F2
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060001F3
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060001F4
        }
    }

    // Token: 0x02000033 | TypeDefIndex: 13677
    public interface ICancelable : System.IDisposable
    {
        System.Boolean IsDisposed { get; } // 0x17000017
        System.Boolean get_IsDisposed(); // 0x060001F5
    }

    // Token: 0x02000034 | TypeDefIndex: 13678
    public sealed class MultipleAssignmentDisposable : System.IDisposable, UniRx.ICancelable
    {
        Type#28983 True; // 0x040000F2
        Type#41085 gate; // 0x040000F3
        Type#35652 current; // 0x040000F4
        System.Boolean IsDisposed { get; } // 0x17000018
        System.IDisposable Disposable { get; set; } // 0x17000019
        public virtual System.Boolean get_IsDisposed(); // 0x060001F6
        public System.IDisposable get_Disposable(); // 0x060001F7
        public System.Void set_Disposable(System.IDisposable value); // 0x060001F8
        public virtual System.Void Dispose(); // 0x060001F9
        public System.Void .ctor(); // 0x060001FA
        private static System.Void .cctor(); // 0x060001FB
    }

    // Token: 0x02000035 | TypeDefIndex: 13680
    public sealed class RefCountDisposable : UniRx.ICancelable, System.IDisposable
    {
        Type#41090 _gate; // 0x040000F5
        Type#35652 _disposable; // 0x040000F6
        Type#28949 _isPrimaryDisposed; // 0x040000F7
        Type#38101 _count; // 0x040000F8
        System.Boolean IsDisposed { get; } // 0x1700001A
        public System.Void .ctor(System.IDisposable disposable); // 0x060001FC
        public virtual System.Boolean get_IsDisposed(); // 0x060001FD
        public System.IDisposable GetDisposable(); // 0x060001FE
        public virtual System.Void Dispose(); // 0x060001FF
        private System.Void Release(); // 0x06000200

        // Token: 0x02000036 | TypeDefIndex: 13679
        private sealed class InnerDisposable : System.IDisposable
        {
            Type#43287 _parent; // 0x040000F9
            Type#41085 parentLock; // 0x040000FA
            public System.Void .ctor(UniRx.RefCountDisposable parent); // 0x06000201
            public virtual System.Void Dispose(); // 0x06000202
        }
    }

    // Token: 0x02000037 | TypeDefIndex: 13731
    public static class Observable
    {
        Type#46861 InfiniteTimeSpan; // 0x040000FB
        Type#11115 YieldInstructionTypes; // 0x040000FC
        private static Type#14122 AddRef(Type#14122 xs, UniRx.RefCountDisposable r); // 0x06000203
        public static Type#14295 Scan(Type#14295 source, Type#10782 accumulator); // 0x06000204
        public static Type#14759 Scan(Type#14296 source, Type#3969 seed, Type#10844 accumulator); // 0x06000205
        public static Type#14123 Aggregate(Type#14123 source, Type#10777 accumulator); // 0x06000206
        public static Type#14741 Aggregate(Type#14124 source, Type#3926 seed, Type#10840 accumulator); // 0x06000207
        public static Type#14865 Aggregate(Type#14125 source, Type#3927 seed, Type#10841 accumulator, Type#10195 resultSelector); // 0x06000208
        public static Type#7333 GetAwaiter(Type#14221 source); // 0x06000209
        public static Type#7332 GetAwaiter(Type#11547 source); // 0x0600020A
        public static Type#7335 GetAwaiter(Type#14222 source, System.Threading.CancellationToken cancellationToken); // 0x0600020B
        public static Type#7334 GetAwaiter(Type#11548 source, System.Threading.CancellationToken cancellationToken); // 0x0600020C
        private static Type#7338 RunAsync(Type#14290 source, System.Threading.CancellationToken cancellationToken); // 0x0600020D
        private static Type#7337 RunAsync(Type#11561 source, System.Threading.CancellationToken cancellationToken); // 0x0600020E
        private static Type#7331 Cancel(Type#7331 subject, System.Threading.CancellationToken cancellationToken); // 0x0600020F
        private static System.Void RegisterCancelation(Type#7336 subject, System.IDisposable subscription, System.Threading.CancellationToken token); // 0x06000210
        public static Type#11549 Multicast(Type#14247 source, Type#16543 subject); // 0x06000211
        public static Type#11550 Publish(Type#14263 source); // 0x06000212
        public static Type#11551 Publish(Type#14264 source, Type#1184 initialValue); // 0x06000213
        public static Type#11552 PublishLast(Type#14265 source); // 0x06000214
        public static Type#11554 Replay(Type#14279 source); // 0x06000215
        public static Type#11555 Replay(Type#14280 source, UniRx.IScheduler scheduler); // 0x06000216
        public static Type#11556 Replay(Type#14281 source, System.Int32 bufferSize); // 0x06000217
        public static Type#11558 Replay(Type#14283 source, System.Int32 bufferSize, UniRx.IScheduler scheduler); // 0x06000218
        public static Type#11557 Replay(Type#14282 source, System.TimeSpan window); // 0x06000219
        public static Type#11559 Replay(Type#14284 source, System.TimeSpan window, UniRx.IScheduler scheduler); // 0x0600021A
        public static Type#11560 Replay(Type#14285 source, System.Int32 bufferSize, System.TimeSpan window, UniRx.IScheduler scheduler); // 0x0600021B
        public static Type#14266 RefCount(Type#11553 source); // 0x0600021C
        public static Type#14311 Share(Type#14311 source); // 0x0600021D
        public static Type#1310 Wait(Type#14388 source); // 0x0600021E
        public static Type#1311 Wait(Type#14389 source, System.TimeSpan timeout); // 0x0600021F
        private static Type#12181 CombineSources(Type#14157 first, Type#25762 seconds); // 0x06000220
        public static Type#14160 Concat(Type#25763 sources); // 0x06000221
        public static Type#14158 Concat(Type#12182 sources); // 0x06000222
        public static Type#14159 Concat(Type#15099 sources); // 0x06000223
        public static Type#14161 Concat(Type#14161 first, Type#25764 seconds); // 0x06000224
        public static Type#14237 Merge(Type#12183 sources); // 0x06000225
        public static Type#14240 Merge(Type#12184 sources, UniRx.IScheduler scheduler); // 0x06000226
        public static Type#14241 Merge(Type#12185 sources, System.Int32 maxConcurrent); // 0x06000227
        public static Type#14245 Merge(Type#12186 sources, System.Int32 maxConcurrent, UniRx.IScheduler scheduler); // 0x06000228
        public static Type#14239 Merge(Type#25765 sources); // 0x06000229
        public static Type#14244 Merge(UniRx.IScheduler scheduler, Type#25767 sources); // 0x0600022A
        public static Type#14242 Merge(Type#14242 first, Type#25766 seconds); // 0x0600022B
        public static Type#14246 Merge(Type#14246 first, Type#14246 second, UniRx.IScheduler scheduler); // 0x0600022C
        public static Type#14238 Merge(Type#15100 sources); // 0x0600022D
        public static Type#14243 Merge(Type#15101 sources, System.Int32 maxConcurrent); // 0x0600022E
        public static Type#14878 Zip(Type#14397 left, Type#14772 right, Type#10794 selector); // 0x0600022F
        public static Type#15088 Zip(Type#12190 sources); // 0x06000230
        public static Type#15089 Zip(Type#25769 sources); // 0x06000231
        public static Type#14932 Zip(Type#14398 source1, Type#14773 source2, Type#14879 source3, Type#23830 resultSelector); // 0x06000232
        public static Type#14973 Zip(Type#14399 source1, Type#14774 source2, Type#14880 source3, Type#14933 source4, Type#23833 resultSelector); // 0x06000233
        public static Type#15005 Zip(Type#14400 source1, Type#14775 source2, Type#14881 source3, Type#14934 source4, Type#14974 source5, Type#23836 resultSelector); // 0x06000234
        public static Type#15028 Zip(Type#14401 source1, Type#14776 source2, Type#14882 source3, Type#14935 source4, Type#14975 source5, Type#15006 source6, Type#23839 resultSelector); // 0x06000235
        public static Type#15042 Zip(Type#14402 source1, Type#14777 source2, Type#14883 source3, Type#14936 source4, Type#14976 source5, Type#15007 source6, Type#15029 source7, Type#23842 resultSelector); // 0x06000236
        public static Type#14866 CombineLatest(Type#14151 left, Type#14745 right, Type#10778 selector); // 0x06000237
        public static Type#15085 CombineLatest(Type#12180 sources); // 0x06000238
        public static Type#15086 CombineLatest(Type#25761 sources); // 0x06000239
        public static Type#14927 CombineLatest(Type#14152 source1, Type#14746 source2, Type#14867 source3, Type#7665 resultSelector); // 0x0600023A
        public static Type#14969 CombineLatest(Type#14153 source1, Type#14747 source2, Type#14868 source3, Type#14928 source4, Type#7668 resultSelector); // 0x0600023B
        public static Type#15002 CombineLatest(Type#14154 source1, Type#14748 source2, Type#14869 source3, Type#14929 source4, Type#14970 source5, Type#7671 resultSelector); // 0x0600023C
        public static Type#15026 CombineLatest(Type#14155 source1, Type#14749 source2, Type#14870 source3, Type#14930 source4, Type#14971 source5, Type#15003 source6, Type#7674 resultSelector); // 0x0600023D
        public static Type#15041 CombineLatest(Type#14156 source1, Type#14750 source2, Type#14871 source3, Type#14931 source4, Type#14972 source5, Type#15004 source6, Type#15027 source7, Type#7677 resultSelector); // 0x0600023E
        public static Type#14884 ZipLatest(Type#14405 left, Type#14778 right, Type#10795 selector); // 0x0600023F
        public static Type#15090 ZipLatest(Type#12191 sources); // 0x06000240
        public static Type#15091 ZipLatest(Type#25770 sources); // 0x06000241
        public static Type#14937 ZipLatest(Type#14406 source1, Type#14779 source2, Type#14885 source3, Type#23851 resultSelector); // 0x06000242
        public static Type#14977 ZipLatest(Type#14407 source1, Type#14780 source2, Type#14886 source3, Type#14938 source4, Type#23854 resultSelector); // 0x06000243
        public static Type#15008 ZipLatest(Type#14408 source1, Type#14781 source2, Type#14887 source3, Type#14939 source4, Type#14978 source5, Type#23857 resultSelector); // 0x06000244
        public static Type#15030 ZipLatest(Type#14409 source1, Type#14782 source2, Type#14888 source3, Type#14940 source4, Type#14979 source5, Type#15009 source6, Type#23860 resultSelector); // 0x06000245
        public static Type#15043 ZipLatest(Type#14410 source1, Type#14783 source2, Type#14889 source3, Type#14941 source4, Type#14980 source5, Type#15010 source6, Type#15031 source7, Type#23863 resultSelector); // 0x06000246
        public static Type#14339 Switch(Type#15102 sources); // 0x06000247
        public static Type#14877 WithLatestFrom(Type#14394 left, Type#14771 right, Type#10793 selector); // 0x06000248
        public static Type#15132 WhenAll(Type#25768 sources); // 0x06000249
        public static Type#15182 WhenAll(Type#25783 sources); // 0x0600024A
        public static Type#15131 WhenAll(Type#12189 sources); // 0x0600024B
        public static Type#15182 WhenAll(Type#12208 sources); // 0x0600024C
        public static Type#14330 StartWith(Type#14330 source, Type#1252 value); // 0x0600024D
        public static Type#14331 StartWith(Type#14331 source, Type#9768 valueFactory); // 0x0600024E
        public static Type#14333 StartWith(Type#14333 source, Type#25468 values); // 0x0600024F
        public static Type#14332 StartWith(Type#14332 source, Type#11938 values); // 0x06000250
        public static Type#14334 StartWith(Type#14334 source, UniRx.IScheduler scheduler, Type#1256 value); // 0x06000251
        public static Type#14335 StartWith(Type#14335 source, UniRx.IScheduler scheduler, Type#11939 values); // 0x06000252
        public static Type#14336 StartWith(Type#14336 source, UniRx.IScheduler scheduler, Type#25469 values); // 0x06000253
        public static Type#14340 Synchronize(Type#14340 source); // 0x06000254
        public static Type#14341 Synchronize(Type#14341 source, System.Object gate); // 0x06000255
        public static Type#14250 ObserveOn(Type#14250 source, UniRx.IScheduler scheduler); // 0x06000256
        public static Type#14337 SubscribeOn(Type#14337 source, UniRx.IScheduler scheduler); // 0x06000257
        public static Type#14178 DelaySubscription(Type#14178 source, System.TimeSpan dueTime); // 0x06000258
        public static Type#14180 DelaySubscription(Type#14180 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000259
        public static Type#14177 DelaySubscription(Type#14177 source, System.DateTimeOffset dueTime); // 0x0600025A
        public static Type#14179 DelaySubscription(Type#14179 source, System.DateTimeOffset dueTime, UniRx.IScheduler scheduler); // 0x0600025B
        public static Type#14127 Amb(Type#25760 sources); // 0x0600025C
        public static Type#14126 Amb(Type#12178 sources); // 0x0600025D
        public static Type#14128 Amb(Type#14128 source, Type#14128 second); // 0x0600025E
        public static Type#14129 AsObservable(Type#14129 source); // 0x0600025F
        public static Type#14382 ToObservable(Type#11940 source); // 0x06000260
        public static Type#14383 ToObservable(Type#11941 source, UniRx.IScheduler scheduler); // 0x06000261
        public static Type#14743 Cast(Type#14143 source); // 0x06000262
        public static Type#14744 Cast(Type#14144 source, Type#3930 witness); // 0x06000263
        public static Type#14755 OfType(Type#14253 source); // 0x06000264
        public static Type#14756 OfType(Type#14254 source, Type#3961 witness); // 0x06000265
        public static Type#15182 AsUnitObservable(Type#14131 source); // 0x06000266
        public static Type#15182 AsSingleUnitObservable(Type#14130 source); // 0x06000267
        public static Type#14164 Create(Type#10243 subscribe); // 0x06000268
        public static Type#14165 Create(Type#10244 subscribe, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x06000269
        public static Type#14168 CreateWithState(Type#3941 state, Type#10842 subscribe); // 0x0600026A
        public static Type#14169 CreateWithState(Type#3942 state, Type#10843 subscribe, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x0600026B
        public static Type#14166 CreateSafe(Type#10245 subscribe); // 0x0600026C
        public static Type#14167 CreateSafe(Type#10246 subscribe, System.Boolean isRequiredSubscribeOnCurrentThread); // 0x0600026D
        public static Type#14200 Empty(); // 0x0600026E
        public static Type#14202 Empty(UniRx.IScheduler scheduler); // 0x0600026F
        public static Type#14201 Empty(Type#1112 witness); // 0x06000270
        public static Type#14203 Empty(UniRx.IScheduler scheduler, Type#1114 witness); // 0x06000271
        public static Type#14248 Never(); // 0x06000272
        public static Type#14249 Never(Type#1169 witness); // 0x06000273
        public static Type#14288 Return(Type#1209 value); // 0x06000274
        public static Type#14289 Return(Type#1210 value, UniRx.IScheduler scheduler); // 0x06000275
        public static Type#15182 Return(UniRx.Unit value); // 0x06000276
        public static Type#15143 Return(System.Boolean value); // 0x06000277
        public static Type#15166 Return(System.Int32 value); // 0x06000278
        public static Type#15182 ReturnUnit(); // 0x06000279
        public static Type#14361 Throw(System.Exception error); // 0x0600027A
        public static Type#14362 Throw(System.Exception error, Type#1284 witness); // 0x0600027B
        public static Type#14363 Throw(System.Exception error, UniRx.IScheduler scheduler); // 0x0600027C
        public static Type#14364 Throw(System.Exception error, UniRx.IScheduler scheduler, Type#1286 witness); // 0x0600027D
        public static Type#15166 Range(System.Int32 start, System.Int32 count); // 0x0600027E
        public static Type#15166 Range(System.Int32 start, System.Int32 count, UniRx.IScheduler scheduler); // 0x0600027F
        public static Type#14267 Repeat(Type#1188 value); // 0x06000280
        public static Type#14269 Repeat(Type#1190 value, UniRx.IScheduler scheduler); // 0x06000281
        public static Type#14270 Repeat(Type#1191 value, System.Int32 repeatCount); // 0x06000282
        public static Type#14271 Repeat(Type#1192 value, System.Int32 repeatCount, UniRx.IScheduler scheduler); // 0x06000283
        public static Type#14268 Repeat(Type#14268 source); // 0x06000284
        private static Type#12187 RepeatInfinite(Type#14272 source); // 0x06000285
        public static Type#14273 RepeatSafe(Type#14273 source); // 0x06000286
        public static Type#14172 Defer(Type#9823 observableFactory); // 0x06000287
        public static Type#14322 Start(Type#9764 function); // 0x06000288
        public static Type#14324 Start(Type#9766 function, System.TimeSpan timeSpan); // 0x06000289
        public static Type#14323 Start(Type#9765 function, UniRx.IScheduler scheduler); // 0x0600028A
        public static Type#14325 Start(Type#9767 function, System.TimeSpan timeSpan, UniRx.IScheduler scheduler); // 0x0600028B
        public static Type#15182 Start(System.Action action); // 0x0600028C
        public static Type#15182 Start(System.Action action, System.TimeSpan timeSpan); // 0x0600028D
        public static Type#15182 Start(System.Action action, UniRx.IScheduler scheduler); // 0x0600028E
        public static Type#15182 Start(System.Action action, System.TimeSpan timeSpan, UniRx.IScheduler scheduler); // 0x0600028F
        public static Type#9825 ToAsync(Type#9769 function); // 0x06000290
        public static Type#9826 ToAsync(Type#9770 function, UniRx.IScheduler scheduler); // 0x06000291
        public static Type#9829 ToAsync(System.Action action); // 0x06000292
        public static Type#9829 ToAsync(System.Action action, UniRx.IScheduler scheduler); // 0x06000293
        public static Type#14760 Select(Type#14297 source, Type#10044 selector); // 0x06000294
        public static Type#14761 Select(Type#14298 source, Type#10783 selector); // 0x06000295
        public static Type#14392 Where(Type#14392 source, Type#10054 predicate); // 0x06000296
        public static Type#14393 Where(Type#14393 source, Type#10792 predicate); // 0x06000297
        public static Type#14752 ContinueWith(Type#14163 source, Type#14752 other); // 0x06000298
        public static Type#14751 ContinueWith(Type#14162 source, Type#10021 selector); // 0x06000299
        public static Type#14766 SelectMany(Type#14304 source, Type#14766 other); // 0x0600029A
        public static Type#14763 SelectMany(Type#14301 source, Type#10047 selector); // 0x0600029B
        public static Type#14765 SelectMany(Type#14303 source, Type#10785 selector); // 0x0600029C
        public static Type#14874 SelectMany(Type#14308 source, Type#10049 collectionSelector, Type#10787 resultSelector); // 0x0600029D
        public static Type#14876 SelectMany(Type#14310 source, Type#10789 collectionSelector, Type#10984 resultSelector); // 0x0600029E
        public static Type#14762 SelectMany(Type#14300 source, Type#10046 selector); // 0x0600029F
        public static Type#14764 SelectMany(Type#14302 source, Type#10784 selector); // 0x060002A0
        public static Type#14873 SelectMany(Type#14307 source, Type#10048 collectionSelector, Type#10786 resultSelector); // 0x060002A1
        public static Type#14875 SelectMany(Type#14309 source, Type#10788 collectionSelector, Type#10983 resultSelector); // 0x060002A2
        public static Type#15130 ToArray(Type#14374 source); // 0x060002A3
        public static Type#15087 ToList(Type#14381 source); // 0x060002A4
        public static Type#14191 Do(Type#14191 source, Type#15222 observer); // 0x060002A5
        public static Type#14190 Do(Type#14190 source, Type#5888 onNext); // 0x060002A6
        public static Type#14192 Do(Type#14192 source, Type#5889 onNext, Type#6341 onError); // 0x060002A7
        public static Type#14193 Do(Type#14193 source, Type#5890 onNext, System.Action onCompleted); // 0x060002A8
        public static Type#14194 Do(Type#14194 source, Type#5891 onNext, Type#6341 onError, System.Action onCompleted); // 0x060002A9
        public static Type#14197 DoOnError(Type#14197 source, Type#6341 onError); // 0x060002AA
        public static Type#14196 DoOnCompleted(Type#14196 source, System.Action onCompleted); // 0x060002AB
        public static Type#14199 DoOnTerminate(Type#14199 source, System.Action onTerminate); // 0x060002AC
        public static Type#14198 DoOnSubscribe(Type#14198 source, System.Action onSubscribe); // 0x060002AD
        public static Type#14195 DoOnCancel(Type#14195 source, System.Action onCancel); // 0x060002AE
        public static Type#15108 Materialize(Type#14236 source); // 0x060002AF
        public static Type#14181 Dematerialize(Type#15107 source); // 0x060002B0
        public static Type#14170 DefaultIfEmpty(Type#14170 source); // 0x060002B1
        public static Type#14171 DefaultIfEmpty(Type#14171 source, Type#1082 defaultValue); // 0x060002B2
        public static Type#14182 Distinct(Type#14182 source); // 0x060002B3
        public static Type#14183 Distinct(Type#14183 source, Type#12898 comparer); // 0x060002B4
        public static Type#14184 Distinct(Type#14184 source, Type#10022 keySelector); // 0x060002B5
        public static Type#14185 Distinct(Type#14185 source, Type#10023 keySelector, Type#12948 comparer); // 0x060002B6
        public static Type#14186 DistinctUntilChanged(Type#14186 source); // 0x060002B7
        public static Type#14187 DistinctUntilChanged(Type#14187 source, Type#12899 comparer); // 0x060002B8
        public static Type#14188 DistinctUntilChanged(Type#14188 source, Type#10024 keySelector); // 0x060002B9
        public static Type#14189 DistinctUntilChanged(Type#14189 source, Type#10025 keySelector, Type#12949 comparer); // 0x060002BA
        public static Type#14231 IgnoreElements(Type#14231 source); // 0x060002BB
        public static Type#15182 ForEachAsync(Type#14209 source, Type#5892 onNext); // 0x060002BC
        public static Type#15182 ForEachAsync(Type#14210 source, Type#6915 onNext); // 0x060002BD
        public static Type#14204 Finally(Type#14204 source, System.Action finallyAction); // 0x060002BE
        public static Type#14146 Catch(Type#14146 source, Type#10196 errorHandler); // 0x060002BF
        public static Type#14145 Catch(Type#12179 sources); // 0x060002C0
        public static Type#14147 CatchIgnore(Type#14147 source); // 0x060002C1
        public static Type#14148 CatchIgnore(Type#14148 source, Type#6023 errorAction); // 0x060002C2
        public static Type#14286 Retry(Type#14286 source); // 0x060002C3
        public static Type#14287 Retry(Type#14287 source, System.Int32 retryCount); // 0x060002C4
        public static Type#14255 OnErrorRetry(Type#14255 source); // 0x060002C5
        public static Type#14256 OnErrorRetry(Type#14256 source, Type#6025 onError); // 0x060002C6
        public static Type#14258 OnErrorRetry(Type#14258 source, Type#6027 onError, System.TimeSpan delay); // 0x060002C7
        public static Type#14257 OnErrorRetry(Type#14257 source, Type#6026 onError, System.Int32 retryCount); // 0x060002C8
        public static Type#14259 OnErrorRetry(Type#14259 source, Type#6028 onError, System.Int32 retryCount, System.TimeSpan delay); // 0x060002C9
        public static Type#14260 OnErrorRetry(Type#14260 source, Type#6029 onError, System.Int32 retryCount, System.TimeSpan delay, UniRx.IScheduler delayScheduler); // 0x060002CA
        public static Type#15061 FromEventPattern(Type#10221 conversion, Type#5896 addHandler, Type#5896 removeHandler); // 0x060002CB
        public static Type#15182 FromEvent(Type#10341 conversion, Type#5894 addHandler, Type#5894 removeHandler); // 0x060002CC
        public static Type#14754 FromEvent(Type#10215 conversion, Type#5895 addHandler, Type#5895 removeHandler); // 0x060002CD
        public static Type#15182 FromEvent(Type#6190 addHandler, Type#6190 removeHandler); // 0x060002CE
        public static Type#14218 FromEvent(Type#6055 addHandler, Type#6055 removeHandler); // 0x060002CF
        public static Type#9824 FromAsyncPattern(Type#10870 begin, Type#10450 end); // 0x060002D0
        public static Type#10029 FromAsyncPattern(Type#10946 begin, Type#10459 end); // 0x060002D1
        public static Type#10780 FromAsyncPattern(Type#10982 begin, Type#10461 end); // 0x060002D2
        public static Type#9829 FromAsyncPattern(Type#10870 begin, Type#6504 end); // 0x060002D3
        public static Type#10028 FromAsyncPattern(Type#10945 begin, Type#6504 end); // 0x060002D4
        public static Type#10779 FromAsyncPattern(Type#10981 begin, Type#6504 end); // 0x060002D5
        public static Type#14342 Take(Type#14342 source, System.Int32 count); // 0x060002D6
        public static Type#14343 Take(Type#14343 source, System.TimeSpan duration); // 0x060002D7
        public static Type#14344 Take(Type#14344 source, System.TimeSpan duration, UniRx.IScheduler scheduler); // 0x060002D8
        public static Type#14353 TakeWhile(Type#14353 source, Type#10053 predicate); // 0x060002D9
        public static Type#14354 TakeWhile(Type#14354 source, Type#10791 predicate); // 0x060002DA
        public static Type#14348 TakeUntil(Type#14348 source, Type#14770 other); // 0x060002DB
        public static Type#14345 TakeLast(Type#14345 source, System.Int32 count); // 0x060002DC
        public static Type#14346 TakeLast(Type#14346 source, System.TimeSpan duration); // 0x060002DD
        public static Type#14347 TakeLast(Type#14347 source, System.TimeSpan duration, UniRx.IScheduler scheduler); // 0x060002DE
        public static Type#14316 Skip(Type#14316 source, System.Int32 count); // 0x060002DF
        public static Type#14317 Skip(Type#14317 source, System.TimeSpan duration); // 0x060002E0
        public static Type#14318 Skip(Type#14318 source, System.TimeSpan duration, UniRx.IScheduler scheduler); // 0x060002E1
        public static Type#14320 SkipWhile(Type#14320 source, Type#10052 predicate); // 0x060002E2
        public static Type#14321 SkipWhile(Type#14321 source, Type#10790 predicate); // 0x060002E3
        public static Type#14319 SkipUntil(Type#14319 source, Type#14769 other); // 0x060002E4
        public static Type#15076 Buffer(Type#14134 source, System.Int32 count); // 0x060002E5
        public static Type#15079 Buffer(Type#14137 source, System.Int32 count, System.Int32 skip); // 0x060002E6
        public static Type#15077 Buffer(Type#14135 source, System.TimeSpan timeSpan); // 0x060002E7
        public static Type#15080 Buffer(Type#14138 source, System.TimeSpan timeSpan, UniRx.IScheduler scheduler); // 0x060002E8
        public static Type#15081 Buffer(Type#14139 source, System.TimeSpan timeSpan, System.Int32 count); // 0x060002E9
        public static Type#15083 Buffer(Type#14141 source, System.TimeSpan timeSpan, System.Int32 count, UniRx.IScheduler scheduler); // 0x060002EA
        public static Type#15082 Buffer(Type#14140 source, System.TimeSpan timeSpan, System.TimeSpan timeShift); // 0x060002EB
        public static Type#15084 Buffer(Type#14142 source, System.TimeSpan timeSpan, System.TimeSpan timeShift, UniRx.IScheduler scheduler); // 0x060002EC
        public static Type#15078 Buffer(Type#14136 source, Type#14742 windowBoundaries); // 0x060002ED
        public static Type#15112 Pairwise(Type#14261 source); // 0x060002EE
        public static Type#14757 Pairwise(Type#14262 source, Type#10781 selector); // 0x060002EF
        public static Type#14232 Last(Type#14232 source); // 0x060002F0
        public static Type#14233 Last(Type#14233 source, Type#10042 predicate); // 0x060002F1
        public static Type#14234 LastOrDefault(Type#14234 source); // 0x060002F2
        public static Type#14235 LastOrDefault(Type#14235 source, Type#10043 predicate); // 0x060002F3
        public static Type#14205 First(Type#14205 source); // 0x060002F4
        public static Type#14206 First(Type#14206 source, Type#10026 predicate); // 0x060002F5
        public static Type#14207 FirstOrDefault(Type#14207 source); // 0x060002F6
        public static Type#14208 FirstOrDefault(Type#14208 source, Type#10027 predicate); // 0x060002F7
        public static Type#14312 Single(Type#14312 source); // 0x060002F8
        public static Type#14313 Single(Type#14313 source, Type#10050 predicate); // 0x060002F9
        public static Type#14314 SingleOrDefault(Type#14314 source); // 0x060002FA
        public static Type#14315 SingleOrDefault(Type#14315 source, Type#10051 predicate); // 0x060002FB
        public static Type#15065 GroupBy(Type#14223 source, Type#10030 keySelector); // 0x060002FC
        public static Type#15066 GroupBy(Type#14224 source, Type#10031 keySelector, Type#12950 comparer); // 0x060002FD
        public static Type#15068 GroupBy(Type#14226 source, Type#10033 keySelector, Type#10034 elementSelector); // 0x060002FE
        public static Type#15070 GroupBy(Type#14228 source, Type#10036 keySelector, Type#10037 elementSelector, Type#12952 comparer); // 0x060002FF
        public static Type#15067 GroupBy(Type#14225 source, Type#10032 keySelector, System.Int32 capacity); // 0x06000300
        public static Type#15069 GroupBy(Type#14227 source, Type#10035 keySelector, System.Int32 capacity, Type#12951 comparer); // 0x06000301
        public static Type#15071 GroupBy(Type#14229 source, Type#10038 keySelector, Type#10039 elementSelector, System.Int32 capacity); // 0x06000302
        public static Type#15072 GroupBy(Type#14230 source, Type#10040 keySelector, Type#10041 elementSelector, System.Int32 capacity, Type#12953 comparer); // 0x06000303
        public static Type#15167 Interval(System.TimeSpan period); // 0x06000304
        public static Type#15167 Interval(System.TimeSpan period, UniRx.IScheduler scheduler); // 0x06000305
        public static Type#15167 Timer(System.TimeSpan dueTime); // 0x06000306
        public static Type#15167 Timer(System.DateTimeOffset dueTime); // 0x06000307
        public static Type#15167 Timer(System.TimeSpan dueTime, System.TimeSpan period); // 0x06000308
        public static Type#15167 Timer(System.DateTimeOffset dueTime, System.TimeSpan period); // 0x06000309
        public static Type#15167 Timer(System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x0600030A
        public static Type#15167 Timer(System.DateTimeOffset dueTime, UniRx.IScheduler scheduler); // 0x0600030B
        public static Type#15167 Timer(System.TimeSpan dueTime, System.TimeSpan period, UniRx.IScheduler scheduler); // 0x0600030C
        public static Type#15167 Timer(System.DateTimeOffset dueTime, System.TimeSpan period, UniRx.IScheduler scheduler); // 0x0600030D
        public static Type#15119 Timestamp(Type#14372 source); // 0x0600030E
        public static Type#15120 Timestamp(Type#14373 source, UniRx.IScheduler scheduler); // 0x0600030F
        public static Type#15115 TimeInterval(Type#14365 source); // 0x06000310
        public static Type#15116 TimeInterval(Type#14366 source, UniRx.IScheduler scheduler); // 0x06000311
        public static Type#14173 Delay(Type#14173 source, System.TimeSpan dueTime); // 0x06000312
        public static Type#14174 Delay(Type#14174 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000313
        public static Type#14291 Sample(Type#14291 source, System.TimeSpan interval); // 0x06000314
        public static Type#14293 Sample(Type#14293 source, System.TimeSpan interval, UniRx.IScheduler scheduler); // 0x06000315
        public static Type#14355 Throttle(Type#14355 source, System.TimeSpan dueTime); // 0x06000316
        public static Type#14356 Throttle(Type#14356 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000317
        public static Type#14357 ThrottleFirst(Type#14357 source, System.TimeSpan dueTime); // 0x06000318
        public static Type#14358 ThrottleFirst(Type#14358 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x06000319
        public static Type#14368 Timeout(Type#14368 source, System.TimeSpan dueTime); // 0x0600031A
        public static Type#14370 Timeout(Type#14370 source, System.TimeSpan dueTime, UniRx.IScheduler scheduler); // 0x0600031B
        public static Type#14367 Timeout(Type#14367 source, System.DateTimeOffset dueTime); // 0x0600031C
        public static Type#14369 Timeout(Type#14369 source, System.DateTimeOffset dueTime, UniRx.IScheduler scheduler); // 0x0600031D
        public static Type#15182 FromCoroutine(Type#9889 coroutine, Type#28971 publishEveryYield); // 0x0600031E
        public static Type#15182 FromCoroutine(Type#10365 coroutine, Type#28971 publishEveryYield); // 0x0600031F
        public static Type#15182 FromMicroCoroutine(Type#9889 coroutine, Type#28971 publishEveryYield, Type#33537 frameCountType); // 0x06000320
        public static Type#15182 FromMicroCoroutine(Type#10365 coroutine, Type#28971 publishEveryYield, Type#33537 frameCountType); // 0x06000321
        private static System.Collections.IEnumerator WrapEnumerator(System.Collections.IEnumerator enumerator, Type#15706 observer, System.Threading.CancellationToken cancellationToken, System.Boolean publishEveryYield); // 0x06000322
        public static Type#14216 FromCoroutineValue(Type#9889 coroutine, Type#28971 nullAsNextUpdate); // 0x06000323
        public static Type#14217 FromCoroutineValue(Type#10365 coroutine, Type#28971 nullAsNextUpdate); // 0x06000324
        private static System.Collections.IEnumerator WrapEnumeratorYieldValue(System.Collections.IEnumerator enumerator, Type#15229 observer, System.Threading.CancellationToken cancellationToken, System.Boolean nullAsNextUpdate); // 0x06000325
        public static Type#14214 FromCoroutine(Type#10247 coroutine); // 0x06000326
        public static Type#14219 FromMicroCoroutine(Type#10248 coroutine, Type#33537 frameCountType); // 0x06000327
        private static System.Collections.IEnumerator WrapToCancellableEnumerator(System.Collections.IEnumerator enumerator, Type#15230 observer, System.Threading.CancellationToken cancellationToken); // 0x06000328
        public static Type#14215 FromCoroutine(Type#10860 coroutine); // 0x06000329
        public static Type#14220 FromMicroCoroutine(Type#10861 coroutine, Type#33537 frameCountType); // 0x0600032A
        public static Type#15182 SelectMany(Type#14306 source, System.Collections.IEnumerator coroutine, Type#28971 publishEveryYield); // 0x0600032B
        public static Type#15182 SelectMany(Type#14305 source, Type#9889 selector, Type#28971 publishEveryYield); // 0x0600032C
        public static Type#15182 SelectMany(Type#14299 source, Type#10045 selector); // 0x0600032D
        public static Type#15182 ToObservable(System.Collections.IEnumerator coroutine, Type#28971 publishEveryYield); // 0x0600032E
        public static Type#19332 ToYieldInstruction(System.Collections.IEnumerator coroutine); // 0x0600032F
        public static Type#19332 ToYieldInstruction(System.Collections.IEnumerator coroutine, System.Boolean throwOnError); // 0x06000330
        public static Type#19332 ToYieldInstruction(System.Collections.IEnumerator coroutine, System.Threading.CancellationToken cancellationToken); // 0x06000331
        public static Type#19332 ToYieldInstruction(System.Collections.IEnumerator coroutine, System.Boolean throwOnError, System.Threading.CancellationToken cancellationToken); // 0x06000332
        public static Type#15167 EveryUpdate(); // 0x06000333
        public static Type#15167 EveryFixedUpdate(); // 0x06000334
        public static Type#15167 EveryEndOfFrame(); // 0x06000335
        private static System.Collections.IEnumerator EveryCycleCore(Type#15699 observer, System.Threading.CancellationToken cancellationToken); // 0x06000336
        public static Type#15167 EveryGameObjectUpdate(); // 0x06000337
        public static Type#15167 EveryLateUpdate(); // 0x06000338
        public static Type#15167 EveryAfterUpdate(); // 0x06000339
        public static Type#15182 NextFrame(Type#33537 frameCountType); // 0x0600033A
        private static System.Collections.IEnumerator NextFrameCore(Type#15706 observer, System.Threading.CancellationToken cancellation); // 0x0600033B
        public static Type#15167 IntervalFrame(System.Int32 intervalFrameCount, Type#33537 frameCountType); // 0x0600033C
        public static Type#15167 TimerFrame(System.Int32 dueTimeFrameCount, Type#33537 frameCountType); // 0x0600033D
        public static Type#15167 TimerFrame(System.Int32 dueTimeFrameCount, System.Int32 periodFrameCount, Type#33537 frameCountType); // 0x0600033E
        private static System.Collections.IEnumerator TimerFrameCore(Type#15699 observer, System.Int32 dueTimeFrameCount, System.Threading.CancellationToken cancel); // 0x0600033F
        private static System.Collections.IEnumerator TimerFrameCore(Type#15699 observer, System.Int32 dueTimeFrameCount, System.Int32 periodFrameCount, System.Threading.CancellationToken cancel); // 0x06000340
        public static Type#14175 DelayFrame(Type#14175 source, System.Int32 frameCount, Type#33537 frameCountType); // 0x06000341
        public static Type#14292 Sample(Type#14292 source, Type#14758 sampler); // 0x06000342
        public static Type#14294 SampleFrame(Type#14294 source, System.Int32 frameCount, Type#33537 frameCountType); // 0x06000343
        public static Type#14360 ThrottleFrame(Type#14360 source, System.Int32 frameCount, Type#33537 frameCountType); // 0x06000344
        public static Type#14359 ThrottleFirstFrame(Type#14359 source, System.Int32 frameCount, Type#33537 frameCountType); // 0x06000345
        public static Type#14371 TimeoutFrame(Type#14371 source, System.Int32 frameCount, Type#33537 frameCountType); // 0x06000346
        public static Type#14176 DelayFrameSubscription(Type#14176 source, System.Int32 frameCount, Type#33537 frameCountType); // 0x06000347
        public static Type#19325 ToYieldInstruction(Type#14384 source); // 0x06000348
        public static Type#19327 ToYieldInstruction(Type#14386 source, System.Threading.CancellationToken cancel); // 0x06000349
        public static Type#19326 ToYieldInstruction(Type#14385 source, System.Boolean throwOnError); // 0x0600034A
        public static Type#19328 ToYieldInstruction(Type#14387 source, System.Boolean throwOnError, System.Threading.CancellationToken cancel); // 0x0600034B
        public static System.Collections.IEnumerator ToAwaitableEnumerator(Type#14377 source, Type#29417 cancel); // 0x0600034C
        public static System.Collections.IEnumerator ToAwaitableEnumerator(Type#14378 source, Type#5899 onResult, Type#29417 cancel); // 0x0600034D
        public static System.Collections.IEnumerator ToAwaitableEnumerator(Type#14379 source, Type#6341 onError, Type#29417 cancel); // 0x0600034E
        public static System.Collections.IEnumerator ToAwaitableEnumerator(Type#14380 source, Type#5900 onResult, Type#6341 onError, Type#29417 cancel); // 0x0600034F
        public static UnityEngine.Coroutine StartAsCoroutine(Type#14326 source, Type#29417 cancel); // 0x06000350
        public static UnityEngine.Coroutine StartAsCoroutine(Type#14327 source, Type#5897 onResult, Type#29417 cancel); // 0x06000351
        public static UnityEngine.Coroutine StartAsCoroutine(Type#14328 source, Type#6341 onError, Type#29417 cancel); // 0x06000352
        public static UnityEngine.Coroutine StartAsCoroutine(Type#14329 source, Type#5898 onResult, Type#6341 onError, Type#29417 cancel); // 0x06000353
        public static Type#14251 ObserveOnMainThread(Type#14251 source); // 0x06000354
        public static Type#14252 ObserveOnMainThread(Type#14252 source, UniRx.MainThreadDispatchType dispatchType); // 0x06000355
        public static Type#14338 SubscribeOnMainThread(Type#14338 source); // 0x06000356
        public static Type#15143 EveryApplicationPause(); // 0x06000357
        public static Type#15143 EveryApplicationFocus(); // 0x06000358
        public static Type#15182 OnceApplicationQuit(); // 0x06000359
        public static Type#14349 TakeUntilDestroy(Type#14349 source, UnityEngine.Component target); // 0x0600035A
        public static Type#14350 TakeUntilDestroy(Type#14350 source, UnityEngine.GameObject target); // 0x0600035B
        public static Type#14351 TakeUntilDisable(Type#14351 source, UnityEngine.Component target); // 0x0600035C
        public static Type#14352 TakeUntilDisable(Type#14352 source, UnityEngine.GameObject target); // 0x0600035D
        public static Type#14276 RepeatUntilDestroy(Type#14276 source, UnityEngine.GameObject target); // 0x0600035E
        public static Type#14275 RepeatUntilDestroy(Type#14275 source, UnityEngine.Component target); // 0x0600035F
        public static Type#14278 RepeatUntilDisable(Type#14278 source, UnityEngine.GameObject target); // 0x06000360
        public static Type#14277 RepeatUntilDisable(Type#14277 source, UnityEngine.Component target); // 0x06000361
        private static Type#14274 RepeatUntilCore(Type#12188 sources, Type#15182 trigger, UnityEngine.GameObject lifeTimeChecker); // 0x06000362
        public static Type#15063 FrameInterval(Type#14211 source); // 0x06000363
        public static Type#15114 FrameTimeInterval(Type#14212 source, Type#28971 ignoreTimeScale); // 0x06000364
        public static Type#15074 BatchFrame(Type#14132 source); // 0x06000365
        public static Type#15075 BatchFrame(Type#14133 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000366
        public static Type#15182 BatchFrame(Type#15182 source); // 0x06000367
        public static Type#15182 BatchFrame(Type#15182 source, System.Int32 frameCount, UniRx.FrameCountType frameCountType); // 0x06000368
        private static System.Void .cctor(); // 0x06000369

        // Token: 0x02000038 | TypeDefIndex: 13682
        private class ConnectableObservable`1 : Type#11564, Type#14729
        {
            Type#14730 source; // 0x040000FD
            Type#16551 subject; // 0x040000FE
            Type#41090 gate; // 0x040000FF
            Type#7834 connection; // 0x04000100
            public System.Void .ctor(Type#14729 source, Type#16550 subject); // 0x0600036A
            public virtual System.IDisposable Connect(); // 0x0600036B
            public virtual System.IDisposable Subscribe(Type#15432 observer); // 0x0600036C

            // Token: 0x02000039 | TypeDefIndex: 13681
            private class Connection : System.IDisposable
            {
                Type#7833 parent; // 0x04000101
                Type#35652 subscription; // 0x04000102
                public System.Void .ctor(Type#7832 parent, System.IDisposable subscription); // 0x0600036D
                public virtual System.Void Dispose(); // 0x0600036E
            }
        }

        // Token: 0x0200003A | TypeDefIndex: 13683
        private class EveryAfterUpdateInvoker : System.Collections.IEnumerator
        {
            Type#38140 count; // 0x04000103
            Type#15701 observer; // 0x04000104
            Type#29414 cancellationToken; // 0x04000105
            System.Object Current { get; } // 0x1700001B
            public System.Void .ctor(Type#15699 observer, System.Threading.CancellationToken cancellationToken); // 0x0600036F
            public virtual System.Boolean MoveNext(); // 0x06000370
            public virtual System.Object get_Current(); // 0x06000371
            public virtual System.Void Reset(); // 0x06000372
        }

        // Token: 0x0200003B | TypeDefIndex: 13684
        private sealed class <>c
        {
            Type#55311 <>9; // 0x04000106
            Type#10866 <>9__308_0; // 0x04000107
            Type#10866 <>9__309_0; // 0x04000108
            Type#10866 <>9__310_0; // 0x04000109
            Type#10906 <>9__312_0; // 0x0400010A
            Type#10906 <>9__313_0; // 0x0400010B
            Type#10866 <>9__314_0; // 0x0400010C
            Type#10867 <>9__315_0; // 0x0400010D
            private static System.Void .cctor(); // 0x06000373
            public System.Void .ctor(); // 0x06000374
            internal System.Collections.IEnumerator <EveryUpdate>b__308_0(Type#15699 observer, System.Threading.CancellationToken cancellationToken); // 0x06000375
            internal System.Collections.IEnumerator <EveryFixedUpdate>b__309_0(Type#15699 observer, System.Threading.CancellationToken cancellationToken); // 0x06000376
            internal System.Collections.IEnumerator <EveryEndOfFrame>b__310_0(Type#15699 observer, System.Threading.CancellationToken cancellationToken); // 0x06000377
            internal System.Int64 <EveryGameObjectUpdate>b__312_0(System.Int64 x, UniRx.Unit y); // 0x06000378
            internal System.Int64 <EveryLateUpdate>b__313_0(System.Int64 x, UniRx.Unit y); // 0x06000379
            internal System.Collections.IEnumerator <EveryAfterUpdate>b__314_0(Type#15699 observer, System.Threading.CancellationToken cancellationToken); // 0x0600037A
            internal System.Collections.IEnumerator <NextFrame>b__315_0(Type#15706 observer, System.Threading.CancellationToken cancellation); // 0x0600037B
        }

        // Token: 0x0200003C | TypeDefIndex: 13685
        private sealed class <>c__342`1
        {
            Type#5776 <>9; // 0x0400010E
            Type#10185 <>9__342_0; // 0x0400010F
            Type#10834 <>9__342_1; // 0x04000110
            Type#10185 <>9__342_2; // 0x04000111
            Type#10834 <>9__342_3; // 0x04000112
            Type#10186 <>9__342_4; // 0x04000113
            Type#10835 <>9__342_5; // 0x04000114
            Type#10186 <>9__342_6; // 0x04000115
            Type#10835 <>9__342_7; // 0x04000116
            private static System.Void .cctor(); // 0x0600037C
            public System.Void .ctor(); // 0x0600037D
            internal Type#15167 <ObserveOnMainThread>b__342_0(Type#3240 _); // 0x0600037E
            internal Type#3240 <ObserveOnMainThread>b__342_1(Type#3240 x, System.Int64 _); // 0x0600037F
            internal Type#15167 <ObserveOnMainThread>b__342_2(Type#3240 _); // 0x06000380
            internal Type#3240 <ObserveOnMainThread>b__342_3(Type#3240 x, System.Int64 _); // 0x06000381
            internal Type#15182 <ObserveOnMainThread>b__342_4(Type#3240 _); // 0x06000382
            internal Type#3240 <ObserveOnMainThread>b__342_5(Type#3240 x, UniRx.Unit _); // 0x06000383
            internal Type#15182 <ObserveOnMainThread>b__342_6(Type#3240 _); // 0x06000384
            internal Type#3240 <ObserveOnMainThread>b__342_7(Type#3240 x, UniRx.Unit _); // 0x06000385
        }

        // Token: 0x0200003D | TypeDefIndex: 13686
        private sealed class <>c__DisplayClass0_0`1
        {
            Type#43288 r; // 0x04000117
            Type#14714 xs; // 0x04000118
            public System.Void .ctor(); // 0x06000386
            internal System.IDisposable <AddRef>b__0(Type#15425 observer); // 0x06000387
        }

        // Token: 0x0200003E | TypeDefIndex: 13687
        private sealed class <>c__DisplayClass13_0`1
        {
            Type#35653 subscription; // 0x04000119
            Type#7343 subject; // 0x0400011A
            Type#29413 token; // 0x0400011B
            Type#29421 ctr; // 0x0400011C
            public System.Void .ctor(); // 0x06000388
            internal System.Void <RegisterCancelation>b__0(); // 0x06000389
            internal System.Void <RegisterCancelation>b__1(System.Exception _); // 0x0600038A
        }

        // Token: 0x0200003F | TypeDefIndex: 13688
        private sealed class <>c__DisplayClass142_0`1
        {
            Type#37012 scheduler; // 0x0400011D
            Type#9811 function; // 0x0400011E
            public System.Void .ctor(); // 0x0600038B
            internal Type#14715 <ToAsync>b__0(); // 0x0600038C
        }

        // Token: 0x02000040 | TypeDefIndex: 13689
        private sealed class <>c__DisplayClass142_1`1
        {
            Type#7344 subject; // 0x0400011F
            Type#5788 CS$<>8__locals1; // 0x04000120
            public System.Void .ctor(); // 0x0600038D
            internal System.Void <ToAsync>b__1(); // 0x0600038E
        }

        // Token: 0x02000041 | TypeDefIndex: 13690
        private sealed class <>c__DisplayClass144_0
        {
            Type#37012 scheduler; // 0x04000121
            Type#27436 action; // 0x04000122
            public System.Void .ctor(); // 0x0600038F
            internal Type#15182 <ToAsync>b__0(); // 0x06000390
        }

        // Token: 0x02000042 | TypeDefIndex: 13691
        private sealed class <>c__DisplayClass144_1
        {
            Type#7349 subject; // 0x04000123
            Type#55318 CS$<>8__locals1; // 0x04000124
            public System.Void .ctor(); // 0x06000391
            internal System.Void <ToAsync>b__1(); // 0x06000392
        }

        // Token: 0x02000043 | TypeDefIndex: 13692
        private sealed class <>c__DisplayClass150_0`2
        {
            Type#14855 other; // 0x04000125
            public System.Void .ctor(); // 0x06000393
            internal Type#14854 <ContinueWith>b__0(Type#3245 _); // 0x06000394
        }

        // Token: 0x02000044 | TypeDefIndex: 13693
        private sealed class <>c__DisplayClass152_0`2
        {
            Type#14857 other; // 0x04000126
            public System.Void .ctor(); // 0x06000395
            internal Type#14856 <SelectMany>b__0(Type#3246 _); // 0x06000396
        }

        // Token: 0x02000045 | TypeDefIndex: 13694
        private sealed class <>c__DisplayClass192_0`2
        {
            Type#6046 errorAction; // 0x04000127
            public System.Void .ctor(); // 0x06000397
            internal Type#14716 <CatchIgnore>b__0(Type#4460 ex); // 0x06000398
        }

        // Token: 0x02000046 | TypeDefIndex: 13695
        private sealed class <>c__DisplayClass200_0`2
        {
            Type#46857 delay; // 0x04000128
            Type#14718 source; // 0x04000129
            Type#6047 onError; // 0x0400012A
            Type#38105 retryCount; // 0x0400012B
            Type#37012 delayScheduler; // 0x0400012C
            public System.Void .ctor(); // 0x06000399
            internal Type#14717 <OnErrorRetry>b__0(); // 0x0600039A
        }

        // Token: 0x02000047 | TypeDefIndex: 13696
        private sealed class <>c__DisplayClass200_1`2
        {
            Type#38105 count; // 0x0400012D
            Type#46857 dueTime; // 0x0400012E
            Type#14720 self; // 0x0400012F
            Type#5792 CS$<>8__locals1; // 0x04000130
            public System.Void .ctor(); // 0x0600039B
            internal Type#14719 <OnErrorRetry>b__1(Type#4462 ex); // 0x0600039C
        }

        // Token: 0x02000048 | TypeDefIndex: 13697
        private sealed class <>c__DisplayClass206_0`1
        {
            Type#10871 begin; // 0x04000131
            Type#10453 end; // 0x04000132
            public System.Void .ctor(); // 0x0600039D
            internal Type#14721 <FromAsyncPattern>b__0(); // 0x0600039E
        }

        // Token: 0x02000049 | TypeDefIndex: 13698
        private sealed class <>c__DisplayClass206_1`1
        {
            Type#7345 subject; // 0x04000133
            Type#5793 CS$<>8__locals1; // 0x04000134
            public System.Void .ctor(); // 0x0600039F
            internal System.Void <FromAsyncPattern>b__1(System.IAsyncResult iar); // 0x060003A0
        }

        // Token: 0x0200004A | TypeDefIndex: 13699
        private sealed class <>c__DisplayClass207_0`2
        {
            Type#10957 begin; // 0x04000135
            Type#10460 end; // 0x04000136
            public System.Void .ctor(); // 0x060003A1
            internal Type#14858 <FromAsyncPattern>b__0(Type#3252 x); // 0x060003A2
        }

        // Token: 0x0200004B | TypeDefIndex: 13700
        private sealed class <>c__DisplayClass207_1`2
        {
            Type#7347 subject; // 0x04000137
            Type#5794 CS$<>8__locals1; // 0x04000138
            public System.Void .ctor(); // 0x060003A3
            internal System.Void <FromAsyncPattern>b__1(System.IAsyncResult iar); // 0x060003A4
        }

        // Token: 0x0200004C | TypeDefIndex: 13701
        private sealed class <>c__DisplayClass208_0`3
        {
            Type#10996 begin; // 0x04000139
            Type#10462 end; // 0x0400013A
            public System.Void .ctor(); // 0x060003A5
            internal Type#14926 <FromAsyncPattern>b__0(Type#3254 x, Type#4465 y); // 0x060003A6
        }

        // Token: 0x0200004D | TypeDefIndex: 13702
        private sealed class <>c__DisplayClass208_1`3
        {
            Type#7348 subject; // 0x0400013B
            Type#5795 CS$<>8__locals1; // 0x0400013C
            public System.Void .ctor(); // 0x060003A7
            internal System.Void <FromAsyncPattern>b__1(System.IAsyncResult iar); // 0x060003A8
        }

        // Token: 0x0200004E | TypeDefIndex: 13703
        private sealed class <>c__DisplayClass209_0
        {
            Type#6505 end; // 0x0400013D
            public System.Void .ctor(); // 0x060003A9
            internal UniRx.Unit <FromAsyncPattern>b__0(System.IAsyncResult iar); // 0x060003AA
        }

        // Token: 0x0200004F | TypeDefIndex: 13704
        private sealed class <>c__DisplayClass210_0`1
        {
            Type#6505 end; // 0x0400013E
            public System.Void .ctor(); // 0x060003AB
            internal UniRx.Unit <FromAsyncPattern>b__0(System.IAsyncResult iar); // 0x060003AC
        }

        // Token: 0x02000050 | TypeDefIndex: 13705
        private sealed class <>c__DisplayClass211_0`2
        {
            Type#6505 end; // 0x0400013F
            public System.Void .ctor(); // 0x060003AD
            internal UniRx.Unit <FromAsyncPattern>b__0(System.IAsyncResult iar); // 0x060003AE
        }

        // Token: 0x02000051 | TypeDefIndex: 13706
        private sealed class <>c__DisplayClass287_0
        {
            Type#9890 coroutine; // 0x04000140
            Type#28953 publishEveryYield; // 0x04000141
            public System.Void .ctor(); // 0x060003AF
            internal System.Collections.IEnumerator <FromCoroutine>b__0(Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x060003B0
        }

        // Token: 0x02000052 | TypeDefIndex: 13707
        private sealed class <>c__DisplayClass288_0
        {
            Type#10366 coroutine; // 0x04000142
            Type#28953 publishEveryYield; // 0x04000143
            public System.Void .ctor(); // 0x060003B1
            internal System.Collections.IEnumerator <FromCoroutine>b__0(Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x060003B2
        }

        // Token: 0x02000053 | TypeDefIndex: 13708
        private sealed class <>c__DisplayClass289_0
        {
            Type#9890 coroutine; // 0x04000144
            Type#28953 publishEveryYield; // 0x04000145
            public System.Void .ctor(); // 0x060003B3
            internal System.Collections.IEnumerator <FromMicroCoroutine>b__0(Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x060003B4
        }

        // Token: 0x02000054 | TypeDefIndex: 13709
        private sealed class <>c__DisplayClass290_0
        {
            Type#10366 coroutine; // 0x04000146
            Type#28953 publishEveryYield; // 0x04000147
            public System.Void .ctor(); // 0x060003B5
            internal System.Collections.IEnumerator <FromMicroCoroutine>b__0(Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x060003B6
        }

        // Token: 0x02000055 | TypeDefIndex: 13710
        private sealed class <>c__DisplayClass292_0`1
        {
            Type#9890 coroutine; // 0x04000148
            Type#28953 nullAsNextUpdate; // 0x04000149
            public System.Void .ctor(); // 0x060003B7
            internal System.Collections.IEnumerator <FromCoroutineValue>b__0(Type#15426 observer, System.Threading.CancellationToken cancellationToken); // 0x060003B8
        }

        // Token: 0x02000056 | TypeDefIndex: 13711
        private sealed class <>c__DisplayClass293_0`1
        {
            Type#10366 coroutine; // 0x0400014A
            Type#28953 nullAsNextUpdate; // 0x0400014B
            public System.Void .ctor(); // 0x060003B9
            internal System.Collections.IEnumerator <FromCoroutineValue>b__0(Type#15427 observer, System.Threading.CancellationToken cancellationToken); // 0x060003BA
        }

        // Token: 0x02000057 | TypeDefIndex: 13712
        private sealed class <>c__DisplayClass295_0`1
        {
            Type#10253 coroutine; // 0x0400014C
            public System.Void .ctor(); // 0x060003BB
            internal System.Collections.IEnumerator <FromCoroutine>b__0(Type#15428 observer, System.Threading.CancellationToken cancellationToken); // 0x060003BC
        }

        // Token: 0x02000058 | TypeDefIndex: 13713
        private sealed class <>c__DisplayClass296_0`1
        {
            Type#10254 coroutine; // 0x0400014D
            public System.Void .ctor(); // 0x060003BD
            internal System.Collections.IEnumerator <FromMicroCoroutine>b__0(Type#15429 observer, System.Threading.CancellationToken cancellationToken); // 0x060003BE
        }

        // Token: 0x02000059 | TypeDefIndex: 13714
        private sealed class <>c__DisplayClass300_0`1
        {
            Type#35727 coroutine; // 0x0400014E
            public System.Void .ctor(); // 0x060003BF
            internal System.Collections.IEnumerator <SelectMany>b__0(); // 0x060003C0
        }

        // Token: 0x0200005A | TypeDefIndex: 13715
        private sealed class <>c__DisplayClass301_0`1
        {
            Type#9890 selector; // 0x0400014F
            public System.Void .ctor(); // 0x060003C1
            internal System.Collections.IEnumerator <SelectMany>b__0(); // 0x060003C2
        }

        // Token: 0x0200005B | TypeDefIndex: 13716
        private sealed class <>c__DisplayClass302_0`1
        {
            Type#10187 selector; // 0x04000150
            public System.Void .ctor(); // 0x060003C3
            internal Type#15182 <SelectMany>b__0(Type#3260 x); // 0x060003C4
        }

        // Token: 0x0200005C | TypeDefIndex: 13717
        private sealed class <>c__DisplayClass302_1`1
        {
            Type#3262 x; // 0x04000151
            Type#5799 CS$<>8__locals1; // 0x04000152
            public System.Void .ctor(); // 0x060003C5
            internal System.Collections.IEnumerator <SelectMany>b__1(); // 0x060003C6
        }

        // Token: 0x0200005D | TypeDefIndex: 13718
        private sealed class <>c__DisplayClass303_0
        {
            Type#35727 coroutine; // 0x04000153
            Type#28953 publishEveryYield; // 0x04000154
            public System.Void .ctor(); // 0x060003C7
            internal System.Collections.IEnumerator <ToObservable>b__0(Type#15706 observer, System.Threading.CancellationToken cancellationToken); // 0x060003C8
        }

        // Token: 0x0200005E | TypeDefIndex: 13719
        private sealed class <>c__DisplayClass318_0
        {
            Type#38105 dueTimeFrameCount; // 0x04000155
            public System.Void .ctor(); // 0x060003C9
            internal System.Collections.IEnumerator <TimerFrame>b__0(Type#15699 observer, System.Threading.CancellationToken cancellation); // 0x060003CA
        }

        // Token: 0x0200005F | TypeDefIndex: 13720
        private sealed class <>c__DisplayClass319_0
        {
            Type#38105 dueTimeFrameCount; // 0x04000156
            Type#38105 periodFrameCount; // 0x04000157
            public System.Void .ctor(); // 0x060003CB
            internal System.Collections.IEnumerator <TimerFrame>b__0(Type#15699 observer, System.Threading.CancellationToken cancellation); // 0x060003CC
        }

        // Token: 0x02000060 | TypeDefIndex: 13721
        private sealed class <CombineSources>d__29`1 : Type#12205, System.Collections.IEnumerable, Type#12719, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000158
            Type#14723 <>2__current; // 0x04000159
            Type#38101 <>l__initialThreadId; // 0x0400015A
            Type#14723 first; // 0x0400015B
            Type#14724 <>3__first; // 0x0400015C
            Type#25779 seconds; // 0x0400015D
            Type#25780 <>3__seconds; // 0x0400015E
            Type#38101 <i>5__2; // 0x0400015F
            Type#14722 System.Collections.Generic.IEnumerator<System.IObservable<T>>.Current { get; } // 0x1700001C
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700001D
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003CD
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003CE
            private virtual System.Boolean MoveNext(); // 0x060003CF
            private virtual Type#14722 System.Collections.Generic.IEnumerator<System.IObservable<T>>.get_Current(); // 0x060003D0
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003D1
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003D2
            private virtual Type#12719 System.Collections.Generic.IEnumerable<System.IObservable<T>>.GetEnumerator(); // 0x060003D3
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060003D4
        }

        // Token: 0x02000061 | TypeDefIndex: 13722
        private sealed class <EveryCycleCore>d__311 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000160
            Type#41085 <>2__current; // 0x04000161
            Type#29413 cancellationToken; // 0x04000162
            Type#15700 observer; // 0x04000163
            Type#38140 <count>5__2; // 0x04000164
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700001E
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700001F
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003D5
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003D6
            private virtual System.Boolean MoveNext(); // 0x060003D7
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003D8
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003D9
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003DA
        }

        // Token: 0x02000062 | TypeDefIndex: 13723
        private sealed class <NextFrameCore>d__316 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000165
            Type#41085 <>2__current; // 0x04000166
            Type#29413 cancellation; // 0x04000167
            Type#15707 observer; // 0x04000168
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000020
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000021
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003DB
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003DC
            private virtual System.Boolean MoveNext(); // 0x060003DD
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003DE
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003DF
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003E0
        }

        // Token: 0x02000063 | TypeDefIndex: 13724
        private sealed class <RepeatInfinite>d__130`1 : Type#12206, System.Collections.IEnumerable, Type#12720, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000169
            Type#14726 <>2__current; // 0x0400016A
            Type#38101 <>l__initialThreadId; // 0x0400016B
            Type#14726 source; // 0x0400016C
            Type#14727 <>3__source; // 0x0400016D
            Type#14725 System.Collections.Generic.IEnumerator<System.IObservable<T>>.Current { get; } // 0x17000022
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000023
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003E1
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003E2
            private virtual System.Boolean MoveNext(); // 0x060003E3
            private virtual Type#14725 System.Collections.Generic.IEnumerator<System.IObservable<T>>.get_Current(); // 0x060003E4
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003E5
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003E6
            private virtual Type#12720 System.Collections.Generic.IEnumerable<System.IObservable<T>>.GetEnumerator(); // 0x060003E7
            private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x060003E8
        }

        // Token: 0x02000064 | TypeDefIndex: 13725
        private sealed class <TimerFrameCore>d__320 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400016E
            Type#41085 <>2__current; // 0x0400016F
            Type#38105 dueTimeFrameCount; // 0x04000170
            Type#15700 observer; // 0x04000171
            Type#29413 cancel; // 0x04000172
            Type#38101 <currentFrame>5__2; // 0x04000173
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000024
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000025
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003E9
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003EA
            private virtual System.Boolean MoveNext(); // 0x060003EB
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003EC
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003ED
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003EE
        }

        // Token: 0x02000065 | TypeDefIndex: 13726
        private sealed class <TimerFrameCore>d__321 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000174
            Type#41085 <>2__current; // 0x04000175
            Type#38105 dueTimeFrameCount; // 0x04000176
            Type#38105 periodFrameCount; // 0x04000177
            Type#15700 observer; // 0x04000178
            Type#29413 cancel; // 0x04000179
            Type#38140 <sendCount>5__2; // 0x0400017A
            Type#38101 <currentFrame>5__3; // 0x0400017B
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000026
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000027
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003EF
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003F0
            private virtual System.Boolean MoveNext(); // 0x060003F1
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003F2
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003F3
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003F4
        }

        // Token: 0x02000066 | TypeDefIndex: 13727
        private sealed class <ToAwaitableEnumerator>d__336`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400017C
            Type#41085 <>2__current; // 0x0400017D
            Type#14728 source; // 0x0400017E
            Type#29413 cancel; // 0x0400017F
            Type#5993 onResult; // 0x04000180
            Type#6343 onError; // 0x04000181
            Type#19329 <enumerator>5__2; // 0x04000182
            Type#12662 <e>5__3; // 0x04000183
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000028
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000029
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003F5
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003F6
            private virtual System.Boolean MoveNext(); // 0x060003F7
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003F8
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003F9
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060003FA
        }

        // Token: 0x02000067 | TypeDefIndex: 13728
        private sealed class <WrapEnumerator>d__291 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000184
            Type#41085 <>2__current; // 0x04000185
            Type#35727 enumerator; // 0x04000186
            Type#15707 observer; // 0x04000187
            Type#28953 publishEveryYield; // 0x04000188
            Type#29413 cancellationToken; // 0x04000189
            Type#28949 <hasNext>5__2; // 0x0400018A
            Type#28949 <raisedError>5__3; // 0x0400018B
            Type#35541 <customHandler>5__4; // 0x0400018C
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700002A
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700002B
            public System.Void .ctor(System.Int32 <>1__state); // 0x060003FB
            private virtual System.Void System.IDisposable.Dispose(); // 0x060003FC
            private virtual System.Boolean MoveNext(); // 0x060003FD
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060003FE
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060003FF
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000400
        }

        // Token: 0x02000068 | TypeDefIndex: 13729
        private sealed class <WrapEnumeratorYieldValue>d__294`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400018D
            Type#41085 <>2__current; // 0x0400018E
            Type#35727 enumerator; // 0x0400018F
            Type#15430 observer; // 0x04000190
            Type#28953 nullAsNextUpdate; // 0x04000191
            Type#29413 cancellationToken; // 0x04000192
            Type#28949 <hasNext>5__2; // 0x04000193
            Type#41085 <current>5__3; // 0x04000194
            Type#28949 <raisedError>5__4; // 0x04000195
            Type#35541 <customHandler>5__5; // 0x04000196
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700002C
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700002D
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000401
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000402
            private virtual System.Boolean MoveNext(); // 0x06000403
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000404
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000405
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000406
        }

        // Token: 0x02000069 | TypeDefIndex: 13730
        private sealed class <WrapToCancellableEnumerator>d__297`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000197
            Type#41085 <>2__current; // 0x04000198
            Type#35727 enumerator; // 0x04000199
            Type#15431 observer; // 0x0400019A
            Type#29413 cancellationToken; // 0x0400019B
            Type#28949 <hasNext>5__2; // 0x0400019C
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700002E
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700002F
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000407
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000408
            private virtual System.Boolean MoveNext(); // 0x06000409
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600040A
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600040B
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600040C
        }
    }

    // Token: 0x0200006A | TypeDefIndex: 13732
    public sealed class ScheduledDisposable : UniRx.ICancelable, System.IDisposable
    {
        Type#37014 scheduler; // 0x0400019D
        Type#35652 disposable; // 0x0400019E
        Type#38101 isDisposed; // 0x0400019F
        UniRx.IScheduler Scheduler { get; } // 0x17000030
        System.IDisposable Disposable { get; } // 0x17000031
        System.Boolean IsDisposed { get; } // 0x17000032
        public System.Void .ctor(UniRx.IScheduler scheduler, System.IDisposable disposable); // 0x0600040D
        public UniRx.IScheduler get_Scheduler(); // 0x0600040E
        public System.IDisposable get_Disposable(); // 0x0600040F
        public virtual System.Boolean get_IsDisposed(); // 0x06000410
        public virtual System.Void Dispose(); // 0x06000411
        private System.Void DisposeInner(); // 0x06000412
    }

    // Token: 0x0200006B | TypeDefIndex: 13733
    public sealed class SerialDisposable : System.IDisposable, UniRx.ICancelable
    {
        Type#41090 gate; // 0x040001A0
        Type#35652 current; // 0x040001A1
        Type#28949 disposed; // 0x040001A2
        System.Boolean IsDisposed { get; } // 0x17000033
        System.IDisposable Disposable { get; set; } // 0x17000034
        public virtual System.Boolean get_IsDisposed(); // 0x06000413
        public System.IDisposable get_Disposable(); // 0x06000414
        public System.Void set_Disposable(System.IDisposable value); // 0x06000415
        public virtual System.Void Dispose(); // 0x06000416
        public System.Void .ctor(); // 0x06000417
    }

    // Token: 0x0200006C | TypeDefIndex: 13734
    public sealed class SingleAssignmentDisposable : System.IDisposable, UniRx.ICancelable
    {
        Type#41090 gate; // 0x040001A3
        Type#35652 current; // 0x040001A4
        Type#28949 disposed; // 0x040001A5
        System.Boolean IsDisposed { get; } // 0x17000035
        System.IDisposable Disposable { get; set; } // 0x17000036
        public virtual System.Boolean get_IsDisposed(); // 0x06000418
        public System.IDisposable get_Disposable(); // 0x06000419
        public System.Void set_Disposable(System.IDisposable value); // 0x0600041A
        public virtual System.Void Dispose(); // 0x0600041B
        public System.Void .ctor(); // 0x0600041C
    }

    // Token: 0x0200006D | TypeDefIndex: 13740
    public abstract class StableCompositeDisposable : UniRx.ICancelable, System.IDisposable
    {
        System.Boolean IsDisposed { get; } // 0x17000037
        public static UniRx.ICancelable Create(System.IDisposable disposable1, System.IDisposable disposable2); // 0x0600041D
        public static UniRx.ICancelable Create(System.IDisposable disposable1, System.IDisposable disposable2, System.IDisposable disposable3); // 0x0600041E
        public static UniRx.ICancelable Create(System.IDisposable disposable1, System.IDisposable disposable2, System.IDisposable disposable3, System.IDisposable disposable4); // 0x0600041F
        public static UniRx.ICancelable Create(Type#26258 disposables); // 0x06000420
        public static UniRx.ICancelable CreateUnsafe(Type#26258 disposables); // 0x06000421
        public static UniRx.ICancelable Create(Type#12395 disposables); // 0x06000422
        public abstract System.Void Dispose(); // 0x06000423
        public abstract System.Boolean get_IsDisposed(); // 0x06000424
        protected System.Void .ctor(); // 0x06000425

        // Token: 0x0200006E | TypeDefIndex: 13735
        private class Binary : UniRx.StableCompositeDisposable
        {
            Type#38101 disposedCallCount; // 0x040001A6
            Type#35652 _disposable1; // 0x040001A7
            Type#35652 _disposable2; // 0x040001A8
            System.Boolean IsDisposed { get; } // 0x17000038
            public System.Void .ctor(System.IDisposable disposable1, System.IDisposable disposable2); // 0x06000426
            public virtual System.Boolean get_IsDisposed(); // 0x06000427
            public virtual System.Void Dispose(); // 0x06000428
        }

        // Token: 0x0200006F | TypeDefIndex: 13736
        private class Trinary : UniRx.StableCompositeDisposable
        {
            Type#38101 disposedCallCount; // 0x040001A9
            Type#35652 _disposable1; // 0x040001AA
            Type#35652 _disposable2; // 0x040001AB
            Type#35652 _disposable3; // 0x040001AC
            System.Boolean IsDisposed { get; } // 0x17000039
            public System.Void .ctor(System.IDisposable disposable1, System.IDisposable disposable2, System.IDisposable disposable3); // 0x06000429
            public virtual System.Boolean get_IsDisposed(); // 0x0600042A
            public virtual System.Void Dispose(); // 0x0600042B
        }

        // Token: 0x02000070 | TypeDefIndex: 13737
        private class Quaternary : UniRx.StableCompositeDisposable
        {
            Type#38101 disposedCallCount; // 0x040001AD
            Type#35652 _disposable1; // 0x040001AE
            Type#35652 _disposable2; // 0x040001AF
            Type#35652 _disposable3; // 0x040001B0
            Type#35652 _disposable4; // 0x040001B1
            System.Boolean IsDisposed { get; } // 0x1700003A
            public System.Void .ctor(System.IDisposable disposable1, System.IDisposable disposable2, System.IDisposable disposable3, System.IDisposable disposable4); // 0x0600042C
            public virtual System.Boolean get_IsDisposed(); // 0x0600042D
            public virtual System.Void Dispose(); // 0x0600042E
        }

        // Token: 0x02000071 | TypeDefIndex: 13738
        private class NAry : UniRx.StableCompositeDisposable
        {
            Type#38101 disposedCallCount; // 0x040001B2
            Type#17931 _disposables; // 0x040001B3
            System.Boolean IsDisposed { get; } // 0x1700003B
            public System.Void .ctor(Type#26258 disposables); // 0x0600042F
            public System.Void .ctor(Type#12395 disposables); // 0x06000430
            public virtual System.Boolean get_IsDisposed(); // 0x06000431
            public virtual System.Void Dispose(); // 0x06000432
        }

        // Token: 0x02000072 | TypeDefIndex: 13739
        private class NAryUnsafe : UniRx.StableCompositeDisposable
        {
            Type#38101 disposedCallCount; // 0x040001B4
            Type#26259 _disposables; // 0x040001B5
            System.Boolean IsDisposed { get; } // 0x1700003C
            public System.Void .ctor(Type#26258 disposables); // 0x06000433
            public virtual System.Boolean get_IsDisposed(); // 0x06000434
            public virtual System.Void Dispose(); // 0x06000435
        }
    }

    // Token: 0x02000073 | TypeDefIndex: 13741
    public interface IEventPattern`2
    {
        Type#2260 Sender { get; } // 0x1700003D
        Type#4216 EventArgs { get; } // 0x1700003E
        Type#2260 get_Sender(); // 0x06000436
        Type#4216 get_EventArgs(); // 0x06000437
    }

    // Token: 0x02000074 | TypeDefIndex: 13742
    public class EventPattern`1 : Type#9527
    {
        public System.Void .ctor(System.Object sender, Type#2114 e); // 0x06000438
    }

    // Token: 0x02000075 | TypeDefIndex: 13743
    public class EventPattern`2 : Type#13068, Type#13361
    {
        Type#2116 <Sender>k__BackingField; // 0x040001B6
        Type#4170 <EventArgs>k__BackingField; // 0x040001B7
        Type#2115 Sender { get; set; } // 0x1700003F
        Type#4169 EventArgs { get; set; } // 0x17000040
        public System.Void .ctor(Type#2115 sender, Type#4169 e); // 0x06000439
        public virtual Type#2115 get_Sender(); // 0x0600043A
        private System.Void set_Sender(Type#2115 value); // 0x0600043B
        public virtual Type#4169 get_EventArgs(); // 0x0600043C
        private System.Void set_EventArgs(Type#4169 value); // 0x0600043D
        public virtual System.Boolean Equals(Type#9526 other); // 0x0600043E
        public virtual System.Boolean Equals(System.Object obj); // 0x0600043F
        public virtual System.Int32 GetHashCode(); // 0x06000440
        public static System.Boolean op_Equality(Type#9526 first, Type#9526 second); // 0x06000441
        public static System.Boolean op_Inequality(Type#9526 first, Type#9526 second); // 0x06000442
    }

    // Token: 0x02000076 | TypeDefIndex: 13744
    public interface IObserver`2
    {
        Type#4224 OnNext(Type#2293 value); // 0x06000443
        Type#4224 OnError(System.Exception exception); // 0x06000444
        Type#4224 OnCompleted(); // 0x06000445
    }

    // Token: 0x02000077 | TypeDefIndex: 13745
    public enum NotificationKind
    {
        Type#38121 value__; // 0x040001B8
        Type#40909 OnNext; // 0x040001B9
        Type#40909 OnError; // 0x040001BA
        Type#40909 OnCompleted; // 0x040001BB
    }

    // Token: 0x02000078 | TypeDefIndex: 13751
    public abstract class Notification`1 : Type#13076
    {
        Type#2448 Value { get; } // 0x17000041
        System.Boolean HasValue { get; } // 0x17000042
        System.Exception Exception { get; } // 0x17000043
        UniRx.NotificationKind Kind { get; } // 0x17000044
        protected internal System.Void .ctor(); // 0x06000446
        public abstract Type#2448 get_Value(); // 0x06000447
        public abstract System.Boolean get_HasValue(); // 0x06000448
        public abstract System.Exception get_Exception(); // 0x06000449
        public abstract UniRx.NotificationKind get_Kind(); // 0x0600044A
        public abstract System.Boolean Equals(Type#18974 other); // 0x0600044B
        public static System.Boolean op_Equality(Type#18974 left, Type#18974 right); // 0x0600044C
        public static System.Boolean op_Inequality(Type#18974 left, Type#18974 right); // 0x0600044D
        public virtual System.Boolean Equals(System.Object obj); // 0x0600044E
        public abstract System.Void Accept(Type#15296 observer); // 0x0600044F
        public abstract Type#1002 Accept(Type#15714 observer); // 0x06000450
        public abstract System.Void Accept(Type#5962 onNext, Type#6341 onError, System.Action onCompleted); // 0x06000451
        public abstract Type#1003 Accept(Type#10100 onNext, Type#10414 onError, Type#9763 onCompleted); // 0x06000452
        public Type#14575 ToObservable(); // 0x06000453
        public Type#14575 ToObservable(UniRx.IScheduler scheduler); // 0x06000454

        // Token: 0x02000079 | TypeDefIndex: 13746
        internal sealed class OnNextNotification : Type#18980
        {
            Type#3229 value; // 0x040001BC
            Type#3228 Value { get; } // 0x17000045
            System.Exception Exception { get; } // 0x17000046
            System.Boolean HasValue { get; } // 0x17000047
            UniRx.NotificationKind Kind { get; } // 0x17000048
            public System.Void .ctor(Type#3228 value); // 0x06000455
            public virtual Type#3228 get_Value(); // 0x06000456
            public virtual System.Exception get_Exception(); // 0x06000457
            public virtual System.Boolean get_HasValue(); // 0x06000458
            public virtual UniRx.NotificationKind get_Kind(); // 0x06000459
            public virtual System.Int32 GetHashCode(); // 0x0600045A
            public virtual System.Boolean Equals(Type#18980 other); // 0x0600045B
            public virtual System.String ToString(); // 0x0600045C
            public virtual System.Void Accept(Type#15424 observer); // 0x0600045D
            public virtual Type#1854 Accept(Type#15717 observer); // 0x0600045E
            public virtual System.Void Accept(Type#5990 onNext, Type#6341 onError, System.Action onCompleted); // 0x0600045F
            public virtual Type#1855 Accept(Type#10184 onNext, Type#10417 onError, Type#9779 onCompleted); // 0x06000460
        }

        // Token: 0x0200007A | TypeDefIndex: 13747
        internal sealed class OnErrorNotification : Type#18979
        {
            Type#32785 exception; // 0x040001BD
            Type#3227 Value { get; } // 0x17000049
            System.Exception Exception { get; } // 0x1700004A
            System.Boolean HasValue { get; } // 0x1700004B
            UniRx.NotificationKind Kind { get; } // 0x1700004C
            public System.Void .ctor(System.Exception exception); // 0x06000461
            public virtual Type#3227 get_Value(); // 0x06000462
            public virtual System.Exception get_Exception(); // 0x06000463
            public virtual System.Boolean get_HasValue(); // 0x06000464
            public virtual UniRx.NotificationKind get_Kind(); // 0x06000465
            public virtual System.Int32 GetHashCode(); // 0x06000466
            public virtual System.Boolean Equals(Type#18979 other); // 0x06000467
            public virtual System.String ToString(); // 0x06000468
            public virtual System.Void Accept(Type#15423 observer); // 0x06000469
            public virtual Type#1852 Accept(Type#15716 observer); // 0x0600046A
            public virtual System.Void Accept(Type#5989 onNext, Type#6341 onError, System.Action onCompleted); // 0x0600046B
            public virtual Type#1853 Accept(Type#10183 onNext, Type#10416 onError, Type#9778 onCompleted); // 0x0600046C
        }

        // Token: 0x0200007B | TypeDefIndex: 13748
        internal sealed class OnCompletedNotification : Type#18978
        {
            Type#3226 Value { get; } // 0x1700004D
            System.Exception Exception { get; } // 0x1700004E
            System.Boolean HasValue { get; } // 0x1700004F
            UniRx.NotificationKind Kind { get; } // 0x17000050
            public System.Void .ctor(); // 0x0600046D
            public virtual Type#3226 get_Value(); // 0x0600046E
            public virtual System.Exception get_Exception(); // 0x0600046F
            public virtual System.Boolean get_HasValue(); // 0x06000470
            public virtual UniRx.NotificationKind get_Kind(); // 0x06000471
            public virtual System.Int32 GetHashCode(); // 0x06000472
            public virtual System.Boolean Equals(Type#18978 other); // 0x06000473
            public virtual System.String ToString(); // 0x06000474
            public virtual System.Void Accept(Type#15422 observer); // 0x06000475
            public virtual Type#1850 Accept(Type#15715 observer); // 0x06000476
            public virtual System.Void Accept(Type#5988 onNext, Type#6341 onError, System.Action onCompleted); // 0x06000477
            public virtual Type#1851 Accept(Type#10182 onNext, Type#10415 onError, Type#9777 onCompleted); // 0x06000478
        }

        // Token: 0x0200007C | TypeDefIndex: 13749
        private sealed class <>c__DisplayClass21_0
        {
            Type#37012 scheduler; // 0x040001BE
            Type#18977 <>4__this; // 0x040001BF
            public System.Void .ctor(); // 0x06000479
            internal System.IDisposable <ToObservable>b__0(Type#15420 observer); // 0x0600047A
        }

        // Token: 0x0200007D | TypeDefIndex: 13750
        private sealed class <>c__DisplayClass21_1
        {
            Type#15421 observer; // 0x040001C0
            Type#5797 CS$<>8__locals1; // 0x040001C1
            public System.Void .ctor(); // 0x0600047B
            internal System.Void <ToObservable>b__1(); // 0x0600047C
        }
    }

    // Token: 0x0200007E | TypeDefIndex: 13752
    public static class Notification
    {
        public static Type#18969 CreateOnNext(Type#1001 value); // 0x0600047D
        public static Type#18968 CreateOnError(System.Exception error); // 0x0600047E
        public static Type#18967 CreateOnCompleted(); // 0x0600047F
    }

    // Token: 0x0200007F | TypeDefIndex: 13753
    public class BooleanNotifier : Type#15143
    {
        Type#22322 boolTrigger; // 0x040001C2
        Type#28949 boolValue; // 0x040001C3
        System.Boolean Value { get; set; } // 0x17000051
        public System.Boolean get_Value(); // 0x06000480
        public System.Void set_Value(System.Boolean value); // 0x06000481
        public System.Void .ctor(Type#28971 initialValue); // 0x06000482
        public System.Void TurnOn(); // 0x06000483
        public System.Void TurnOff(); // 0x06000484
        public System.Void SwitchValue(); // 0x06000485
        public virtual System.IDisposable Subscribe(Type#15691 observer); // 0x06000486
    }

    // Token: 0x02000080 | TypeDefIndex: 13754
    public enum CountChangedStatus
    {
        Type#38121 value__; // 0x040001C4
        Type#30773 Increment; // 0x040001C5
        Type#30773 Decrement; // 0x040001C6
        Type#30773 Empty; // 0x040001C7
        Type#30773 Max; // 0x040001C8
    }

    // Token: 0x02000081 | TypeDefIndex: 13756
    public class CountNotifier : Type#15153
    {
        Type#41090 lockObject; // 0x040001C9
        Type#22327 statusChanged; // 0x040001CA
        Type#38110 max; // 0x040001CB
        Type#38101 <Count>k__BackingField; // 0x040001CC
        System.Int32 Max { get; } // 0x17000052
        System.Int32 Count { get; set; } // 0x17000053
        public System.Int32 get_Max(); // 0x06000487
        public System.Int32 get_Count(); // 0x06000488
        private System.Void set_Count(System.Int32 value); // 0x06000489
        public System.Void .ctor(Type#38122 max); // 0x0600048A
        public System.IDisposable Increment(Type#38122 incrementCount); // 0x0600048B
        public System.Void Decrement(Type#38122 decrementCount); // 0x0600048C
        public virtual System.IDisposable Subscribe(Type#15692 observer); // 0x0600048D

        // Token: 0x02000082 | TypeDefIndex: 13755
        private sealed class <>c__DisplayClass10_0
        {
            Type#30775 <>4__this; // 0x040001CD
            Type#38105 incrementCount; // 0x040001CE
            public System.Void .ctor(); // 0x0600048E
            internal System.Void <Increment>b__0(); // 0x0600048F
        }
    }

    // Token: 0x02000083 | TypeDefIndex: 13757
    public interface IMessagePublisher
    {
        System.Void Publish(Type#613 message); // 0x06000490
    }

    // Token: 0x02000084 | TypeDefIndex: 13758
    public interface IMessageReceiver
    {
        Type#14120 Receive(); // 0x06000491
    }

    // Token: 0x02000085 | TypeDefIndex: 13759
    public interface IMessageBroker : UniRx.IMessagePublisher, UniRx.IMessageReceiver
    {
    }

    // Token: 0x02000086 | TypeDefIndex: 13760
    public interface IAsyncMessagePublisher
    {
        Type#15182 PublishAsync(Type#581 message); // 0x06000492
    }

    // Token: 0x02000087 | TypeDefIndex: 13761
    public interface IAsyncMessageReceiver
    {
        System.IDisposable Subscribe(Type#10003 asyncMessageReceiver); // 0x06000493
    }

    // Token: 0x02000088 | TypeDefIndex: 13762
    public interface IAsyncMessageBroker : UniRx.IAsyncMessagePublisher, UniRx.IAsyncMessageReceiver
    {
    }

    // Token: 0x02000089 | TypeDefIndex: 13763
    public class MessageBroker : UniRx.IMessageBroker, UniRx.IMessagePublisher, UniRx.IMessageReceiver, System.IDisposable
    {
        Type#36374 Default; // 0x040001CF
        Type#28949 isDisposed; // 0x040001D0
        Type#8586 notifiers; // 0x040001D1
        public virtual System.Void Publish(Type#913 message); // 0x06000494
        public virtual Type#14121 Receive(); // 0x06000495
        public virtual System.Void Dispose(); // 0x06000496
        public System.Void .ctor(); // 0x06000497
        private static System.Void .cctor(); // 0x06000498
    }

    // Token: 0x0200008A | TypeDefIndex: 13765
    public class AsyncMessageBroker : UniRx.IAsyncMessageBroker, UniRx.IAsyncMessagePublisher, UniRx.IAsyncMessageReceiver, System.IDisposable
    {
        Type#35087 Default; // 0x040001D2
        Type#28949 isDisposed; // 0x040001D3
        Type#8586 notifiers; // 0x040001D4
        public virtual Type#15182 PublishAsync(Type#158 message); // 0x06000499
        public virtual System.IDisposable Subscribe(Type#9957 asyncMessageReceiver); // 0x0600049A
        public virtual System.Void Dispose(); // 0x0600049B
        public System.Void .ctor(); // 0x0600049C
        private static System.Void .cctor(); // 0x0600049D

        // Token: 0x0200008B | TypeDefIndex: 13764
        private class Subscription`1 : System.IDisposable
        {
            Type#28130 parent; // 0x040001D5
            Type#10142 asyncMessageReceiver; // 0x040001D6
            public System.Void .ctor(UniRx.AsyncMessageBroker parent, Type#10141 asyncMessageReceiver); // 0x0600049E
            public virtual System.Void Dispose(); // 0x0600049F
        }
    }

    // Token: 0x0200008C | TypeDefIndex: 13769
    public class ScheduledNotifier`1 : Type#14605, Type#15893
    {
        Type#37014 scheduler; // 0x040001D7
        Type#22306 trigger; // 0x040001D8
        public System.Void .ctor(); // 0x060004A0
        public System.Void .ctor(UniRx.IScheduler scheduler); // 0x060004A1
        public virtual System.Void Report(Type#2569 value); // 0x060004A2
        public System.IDisposable Report(Type#2569 value, System.TimeSpan dueTime); // 0x060004A3
        public System.IDisposable Report(Type#2569 value, System.DateTimeOffset dueTime); // 0x060004A4
        public virtual System.IDisposable Subscribe(Type#15320 observer); // 0x060004A5

        // Token: 0x0200008D | TypeDefIndex: 13766
        private sealed class <>c__DisplayClass4_0
        {
            Type#21861 <>4__this; // 0x040001D9
            Type#3399 value; // 0x040001DA
            public System.Void .ctor(); // 0x060004A6
            internal System.Void <Report>b__0(); // 0x060004A7
        }

        // Token: 0x0200008E | TypeDefIndex: 13767
        private sealed class <>c__DisplayClass5_0
        {
            Type#21862 <>4__this; // 0x040001DB
            Type#3401 value; // 0x040001DC
            public System.Void .ctor(); // 0x060004A8
            internal System.Void <Report>b__0(); // 0x060004A9
        }

        // Token: 0x0200008F | TypeDefIndex: 13768
        private sealed class <>c__DisplayClass6_0
        {
            Type#21863 <>4__this; // 0x040001DD
            Type#3403 value; // 0x040001DE
            public System.Void .ctor(); // 0x060004AA
            internal System.Void <Report>b__0(); // 0x060004AB
        }
    }

    // Token: 0x02000090 | TypeDefIndex: 13778
    public static class Observer
    {
        internal static Type#15236 CreateSubscribeObserver(Type#5911 onNext, Type#6341 onError, System.Action onCompleted); // 0x060004AC
        internal static Type#15239 CreateSubscribeWithStateObserver(Type#4017 state, Type#6920 onNext, Type#6989 onError, Type#6032 onCompleted); // 0x060004AD
        internal static Type#15237 CreateSubscribeWithState2Observer(Type#4015 state1, Type#4741 state2, Type#7108 onNext, Type#7136 onError, Type#6945 onCompleted); // 0x060004AE
        internal static Type#15238 CreateSubscribeWithState3Observer(Type#4016 state1, Type#4742 state2, Type#5021 state3, Type#7164 onNext, Type#7170 onError, Type#7124 onCompleted); // 0x060004AF
        public static Type#15231 Create(Type#5907 onNext); // 0x060004B0
        public static Type#15232 Create(Type#5908 onNext, Type#6341 onError); // 0x060004B1
        public static Type#15233 Create(Type#5909 onNext, System.Action onCompleted); // 0x060004B2
        public static Type#15234 Create(Type#5910 onNext, Type#6341 onError, System.Action onCompleted); // 0x060004B3
        public static Type#15235 CreateAutoDetachObserver(Type#15235 observer, System.IDisposable disposable); // 0x060004B4

        // Token: 0x02000091 | TypeDefIndex: 13770
        private class AnonymousObserver`1 : Type#15436
        {
            Type#5996 onNext; // 0x040001DF
            Type#6345 onError; // 0x040001E0
            Type#27440 onCompleted; // 0x040001E1
            Type#38101 isStopped; // 0x040001E2
            public System.Void .ctor(Type#5995 onNext, Type#6341 onError, System.Action onCompleted); // 0x060004B5
            public virtual System.Void OnNext(Type#3278 value); // 0x060004B6
            public virtual System.Void OnError(System.Exception error); // 0x060004B7
            public virtual System.Void OnCompleted(); // 0x060004B8
        }

        // Token: 0x02000092 | TypeDefIndex: 13771
        private class EmptyOnNextAnonymousObserver`1 : Type#15438
        {
            Type#6345 onError; // 0x040001E3
            Type#27440 onCompleted; // 0x040001E4
            Type#38101 isStopped; // 0x040001E5
            public System.Void .ctor(Type#6341 onError, System.Action onCompleted); // 0x060004B9
            public virtual System.Void OnNext(Type#3280 value); // 0x060004BA
            public virtual System.Void OnError(System.Exception error); // 0x060004BB
            public virtual System.Void OnCompleted(); // 0x060004BC
        }

        // Token: 0x02000093 | TypeDefIndex: 13772
        private class Subscribe`1 : Type#15440
        {
            Type#5998 onNext; // 0x040001E6
            Type#6345 onError; // 0x040001E7
            Type#27440 onCompleted; // 0x040001E8
            Type#38101 isStopped; // 0x040001E9
            public System.Void .ctor(Type#5997 onNext, Type#6341 onError, System.Action onCompleted); // 0x060004BD
            public virtual System.Void OnNext(Type#3282 value); // 0x060004BE
            public virtual System.Void OnError(System.Exception error); // 0x060004BF
            public virtual System.Void OnCompleted(); // 0x060004C0
        }

        // Token: 0x02000094 | TypeDefIndex: 13773
        private class Subscribe_`1 : Type#15439
        {
            Type#6345 onError; // 0x040001EA
            Type#27440 onCompleted; // 0x040001EB
            Type#38101 isStopped; // 0x040001EC
            public System.Void .ctor(Type#6341 onError, System.Action onCompleted); // 0x060004C1
            public virtual System.Void OnNext(Type#3281 value); // 0x060004C2
            public virtual System.Void OnError(System.Exception error); // 0x060004C3
            public virtual System.Void OnCompleted(); // 0x060004C4
        }

        // Token: 0x02000095 | TypeDefIndex: 13774
        private class Subscribe`2 : Type#15441
        {
            Type#4476 state; // 0x040001ED
            Type#6937 onNext; // 0x040001EE
            Type#6991 onError; // 0x040001EF
            Type#6049 onCompleted; // 0x040001F0
            Type#38101 isStopped; // 0x040001F1
            public System.Void .ctor(Type#4475 state, Type#6936 onNext, Type#6990 onError, Type#6048 onCompleted); // 0x060004C5
            public virtual System.Void OnNext(Type#3283 value); // 0x060004C6
            public virtual System.Void OnError(System.Exception error); // 0x060004C7
            public virtual System.Void OnCompleted(); // 0x060004C8
        }

        // Token: 0x02000096 | TypeDefIndex: 13775
        private class Subscribe`3 : Type#15442
        {
            Type#4478 state1; // 0x040001F2
            Type#4903 state2; // 0x040001F3
            Type#7117 onNext; // 0x040001F4
            Type#7138 onError; // 0x040001F5
            Type#6947 onCompleted; // 0x040001F6
            Type#38101 isStopped; // 0x040001F7
            public System.Void .ctor(Type#4477 state1, Type#4902 state2, Type#7116 onNext, Type#7137 onError, Type#6946 onCompleted); // 0x060004C9
            public virtual System.Void OnNext(Type#3284 value); // 0x060004CA
            public virtual System.Void OnError(System.Exception error); // 0x060004CB
            public virtual System.Void OnCompleted(); // 0x060004CC
        }

        // Token: 0x02000097 | TypeDefIndex: 13776
        private class Subscribe`4 : Type#15443
        {
            Type#4480 state1; // 0x040001F8
            Type#4905 state2; // 0x040001F9
            Type#5106 state3; // 0x040001FA
            Type#7166 onNext; // 0x040001FB
            Type#7172 onError; // 0x040001FC
            Type#7126 onCompleted; // 0x040001FD
            Type#38101 isStopped; // 0x040001FE
            public System.Void .ctor(Type#4479 state1, Type#4904 state2, Type#5105 state3, Type#7165 onNext, Type#7171 onError, Type#7125 onCompleted); // 0x060004CD
            public virtual System.Void OnNext(Type#3285 value); // 0x060004CE
            public virtual System.Void OnError(System.Exception error); // 0x060004CF
            public virtual System.Void OnCompleted(); // 0x060004D0
        }

        // Token: 0x02000098 | TypeDefIndex: 13777
        private class AutoDetachObserver`1 : Type#19537
        {
            public System.Void .ctor(Type#15437 observer, System.IDisposable cancel); // 0x060004D1
            public virtual System.Void OnNext(Type#3279 value); // 0x060004D2
            public virtual System.Void OnError(System.Exception error); // 0x060004D3
            public virtual System.Void OnCompleted(); // 0x060004D4
        }
    }

    // Token: 0x02000099 | TypeDefIndex: 13779
    public static class ObserverExtensions
    {
        public static Type#15240 Synchronize(Type#15240 observer); // 0x060004D5
        public static Type#15241 Synchronize(Type#15241 observer, System.Object gate); // 0x060004D6
    }

    // Token: 0x0200009A | TypeDefIndex: 13780
    public static class ObservableExtensions
    {
        public static System.IDisposable Subscribe(Type#14419 source); // 0x060004D7
        public static System.IDisposable Subscribe(Type#14420 source, Type#5903 onNext); // 0x060004D8
        public static System.IDisposable Subscribe(Type#14421 source, Type#5904 onNext, Type#6341 onError); // 0x060004D9
        public static System.IDisposable Subscribe(Type#14422 source, Type#5905 onNext, System.Action onCompleted); // 0x060004DA
        public static System.IDisposable Subscribe(Type#14423 source, Type#5906 onNext, Type#6341 onError, System.Action onCompleted); // 0x060004DB
        public static System.IDisposable SubscribeWithState(Type#14424 source, Type#3998 state, Type#6916 onNext); // 0x060004DC
        public static System.IDisposable SubscribeWithState(Type#14426 source, Type#4000 state, Type#6918 onNext, Type#6987 onError); // 0x060004DD
        public static System.IDisposable SubscribeWithState(Type#14425 source, Type#3999 state, Type#6917 onNext, Type#6030 onCompleted); // 0x060004DE
        public static System.IDisposable SubscribeWithState(Type#14427 source, Type#4001 state, Type#6919 onNext, Type#6988 onError, Type#6031 onCompleted); // 0x060004DF
        public static System.IDisposable SubscribeWithState2(Type#14428 source, Type#4002 state1, Type#4733 state2, Type#7104 onNext); // 0x060004E0
        public static System.IDisposable SubscribeWithState2(Type#14430 source, Type#4004 state1, Type#4735 state2, Type#7106 onNext, Type#7134 onError); // 0x060004E1
        public static System.IDisposable SubscribeWithState2(Type#14429 source, Type#4003 state1, Type#4734 state2, Type#7105 onNext, Type#6943 onCompleted); // 0x060004E2
        public static System.IDisposable SubscribeWithState2(Type#14431 source, Type#4005 state1, Type#4736 state2, Type#7107 onNext, Type#7135 onError, Type#6944 onCompleted); // 0x060004E3
        public static System.IDisposable SubscribeWithState3(Type#14432 source, Type#4006 state1, Type#4737 state2, Type#5017 state3, Type#7160 onNext); // 0x060004E4
        public static System.IDisposable SubscribeWithState3(Type#14434 source, Type#4008 state1, Type#4739 state2, Type#5019 state3, Type#7162 onNext, Type#7168 onError); // 0x060004E5
        public static System.IDisposable SubscribeWithState3(Type#14433 source, Type#4007 state1, Type#4738 state2, Type#5018 state3, Type#7161 onNext, Type#7122 onCompleted); // 0x060004E6
        public static System.IDisposable SubscribeWithState3(Type#14435 source, Type#4009 state1, Type#4740 state2, Type#5020 state3, Type#7163 onNext, Type#7169 onError, Type#7123 onCompleted); // 0x060004E7
    }

    // Token: 0x0200009B | TypeDefIndex: 13782
    internal static class Stubs
    {
        Type#27445 Nop; // 0x040001FF
        Type#6346 Throw; // 0x04000200
        public static Type#14445 CatchIgnore(System.Exception ex); // 0x060004E8
        private static System.Void .cctor(); // 0x060004E9

        // Token: 0x0200009C | TypeDefIndex: 13781
        private sealed class <>c
        {
            Type#57331 <>9; // 0x04000201
            private static System.Void .cctor(); // 0x060004EA
            public System.Void .ctor(); // 0x060004EB
            internal System.Void <.cctor>b__3_0(); // 0x060004EC
            internal System.Void <.cctor>b__3_1(System.Exception ex); // 0x060004ED
        }
    }

    // Token: 0x0200009D | TypeDefIndex: 13784
    internal static class Stubs`1
    {
        Type#5978 Ignore; // 0x04000202
        Type#10126 Identity; // 0x04000203
        Type#6986 Throw; // 0x04000204
        private static System.Void .cctor(); // 0x060004EE

        // Token: 0x0200009E | TypeDefIndex: 13783
        private sealed class <>c
        {
            Type#5740 <>9; // 0x04000205
            private static System.Void .cctor(); // 0x060004EF
            public System.Void .ctor(); // 0x060004F0
            internal System.Void <.cctor>b__3_0(Type#3479 t); // 0x060004F1
            internal Type#3479 <.cctor>b__3_1(Type#3479 t); // 0x060004F2
            internal System.Void <.cctor>b__3_2(System.Exception ex, Type#3479 _); // 0x060004F3
        }
    }

    // Token: 0x0200009F | TypeDefIndex: 13786
    internal static class Stubs`2
    {
        Type#6934 Ignore; // 0x04000206
        Type#7133 Throw; // 0x04000207
        private static System.Void .cctor(); // 0x060004F4

        // Token: 0x020000A0 | TypeDefIndex: 13785
        private sealed class <>c
        {
            Type#5763 <>9; // 0x04000208
            private static System.Void .cctor(); // 0x060004F5
            public System.Void .ctor(); // 0x060004F6
            internal System.Void <.cctor>b__2_0(Type#3480 x, Type#4543 y); // 0x060004F7
            internal System.Void <.cctor>b__2_1(System.Exception ex, Type#3480 _, Type#4543 __); // 0x060004F8
        }
    }

    // Token: 0x020000A1 | TypeDefIndex: 13788
    internal static class Stubs`3
    {
        Type#7115 Ignore; // 0x04000209
        Type#7167 Throw; // 0x0400020A
        private static System.Void .cctor(); // 0x060004F9

        // Token: 0x020000A2 | TypeDefIndex: 13787
        private sealed class <>c
        {
            Type#5765 <>9; // 0x0400020B
            private static System.Void .cctor(); // 0x060004FA
            public System.Void .ctor(); // 0x060004FB
            internal System.Void <.cctor>b__2_0(Type#3481 x, Type#4544 y, Type#4911 z); // 0x060004FC
            internal System.Void <.cctor>b__2_1(System.Exception ex, Type#3481 _, Type#4544 __, Type#4911 ___); // 0x060004FD
        }
    }

    // Token: 0x020000A3 | TypeDefIndex: 13789
    public struct Pair`1 : Type#13080
    {
        Type#2487 previous; // 0x0400020C
        Type#2487 current; // 0x0400020D
        Type#2486 Previous { get; } // 0x17000054
        Type#2486 Current { get; } // 0x17000055
        public Type#2486 get_Previous(); // 0x060004FE
        public Type#2486 get_Current(); // 0x060004FF
        public System.Void .ctor(Type#2486 previous, Type#2486 current); // 0x06000500
        public virtual System.Int32 GetHashCode(); // 0x06000501
        public virtual System.Boolean Equals(System.Object obj); // 0x06000502
        public virtual System.Boolean Equals(Type#19634 other); // 0x06000503
        public virtual System.String ToString(); // 0x06000504
    }

    // Token: 0x020000A4 | TypeDefIndex: 13821
    public static class Scheduler
    {
        Type#37016 CurrentThread; // 0x0400020E
        Type#37016 Immediate; // 0x0400020F
        Type#37016 ThreadPool; // 0x04000210
        Type#37013 mainThread; // 0x04000211
        Type#37013 mainThreadIgnoreTimeScale; // 0x04000212
        Type#37013 mainThreadFixedUpdate; // 0x04000213
        Type#37013 mainThreadEndOfFrame; // 0x04000214
        System.Boolean IsCurrentThreadSchedulerScheduleRequired { get; } // 0x17000056
        System.DateTimeOffset Now { get; } // 0x17000057
        UniRx.IScheduler MainThread { get; } // 0x17000058
        UniRx.IScheduler MainThreadIgnoreTimeScale { get; } // 0x17000059
        UniRx.IScheduler MainThreadFixedUpdate { get; } // 0x1700005A
        UniRx.IScheduler MainThreadEndOfFrame { get; } // 0x1700005B
        public static System.Boolean get_IsCurrentThreadSchedulerScheduleRequired(); // 0x06000505
        public static System.DateTimeOffset get_Now(); // 0x06000506
        public static System.TimeSpan Normalize(System.TimeSpan timeSpan); // 0x06000507
        public static System.IDisposable Schedule(UniRx.IScheduler scheduler, System.DateTimeOffset dueTime, System.Action action); // 0x06000508
        public static System.IDisposable Schedule(UniRx.IScheduler scheduler, Type#6190 action); // 0x06000509
        public static System.IDisposable Schedule(UniRx.IScheduler scheduler, System.TimeSpan dueTime, Type#6064 action); // 0x0600050A
        public static System.IDisposable Schedule(UniRx.IScheduler scheduler, System.DateTimeOffset dueTime, Type#6062 action); // 0x0600050B
        public static System.Void SetDefaultForUnity(); // 0x0600050C
        public static UniRx.IScheduler get_MainThread(); // 0x0600050D
        public static UniRx.IScheduler get_MainThreadIgnoreTimeScale(); // 0x0600050E
        public static UniRx.IScheduler get_MainThreadFixedUpdate(); // 0x0600050F
        public static UniRx.IScheduler get_MainThreadEndOfFrame(); // 0x06000510
        private static System.Void .cctor(); // 0x06000511

        // Token: 0x020000A5 | TypeDefIndex: 13791
        private class CurrentThreadScheduler : UniRx.IScheduler
        {
            Type#44136 s_threadLocalQueue; // 0x04000215
            Type#45577 s_clock; // 0x04000216
            System.TimeSpan Time { get; } // 0x1700005C
            System.Boolean IsScheduleRequired { get; } // 0x1700005D
            System.DateTimeOffset Now { get; } // 0x1700005E
            private static UniRx.InternalUtil.SchedulerQueue GetQueue(); // 0x06000512
            private static System.Void SetQueue(UniRx.InternalUtil.SchedulerQueue newQueue); // 0x06000513
            private static System.TimeSpan get_Time(); // 0x06000514
            public static System.Boolean get_IsScheduleRequired(); // 0x06000515
            public virtual System.IDisposable Schedule(System.Action action); // 0x06000516
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x06000517
            public virtual System.DateTimeOffset get_Now(); // 0x06000518
            public System.Void .ctor(); // 0x06000519

            // Token: 0x020000A6 | TypeDefIndex: 13790
            private static class Trampoline
            {
                public static System.Void Run(UniRx.InternalUtil.SchedulerQueue queue); // 0x0600051A
            }
        }

        // Token: 0x020000A7 | TypeDefIndex: 13792
        private class ImmediateScheduler : UniRx.IScheduler
        {
            System.DateTimeOffset Now { get; } // 0x1700005F
            public System.Void .ctor(); // 0x0600051B
            public virtual System.DateTimeOffset get_Now(); // 0x0600051C
            public virtual System.IDisposable Schedule(System.Action action); // 0x0600051D
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x0600051E
        }

        // Token: 0x020000A8 | TypeDefIndex: 13793
        public static class DefaultSchedulers
        {
            Type#37013 constantTime; // 0x04000217
            Type#37013 tailRecursion; // 0x04000218
            Type#37013 iteration; // 0x04000219
            Type#37013 timeBasedOperations; // 0x0400021A
            Type#37013 asyncConversions; // 0x0400021B
            UniRx.IScheduler ConstantTimeOperations { get; set; } // 0x17000060
            UniRx.IScheduler TailRecursion { get; set; } // 0x17000061
            UniRx.IScheduler Iteration { get; set; } // 0x17000062
            UniRx.IScheduler TimeBasedOperations { get; set; } // 0x17000063
            UniRx.IScheduler AsyncConversions { get; set; } // 0x17000064
            public static UniRx.IScheduler get_ConstantTimeOperations(); // 0x0600051F
            public static System.Void set_ConstantTimeOperations(UniRx.IScheduler value); // 0x06000520
            public static UniRx.IScheduler get_TailRecursion(); // 0x06000521
            public static System.Void set_TailRecursion(UniRx.IScheduler value); // 0x06000522
            public static UniRx.IScheduler get_Iteration(); // 0x06000523
            public static System.Void set_Iteration(UniRx.IScheduler value); // 0x06000524
            public static UniRx.IScheduler get_TimeBasedOperations(); // 0x06000525
            public static System.Void set_TimeBasedOperations(UniRx.IScheduler value); // 0x06000526
            public static UniRx.IScheduler get_AsyncConversions(); // 0x06000527
            public static System.Void set_AsyncConversions(UniRx.IScheduler value); // 0x06000528
            public static System.Void SetDotNetCompatible(); // 0x06000529
        }

        // Token: 0x020000A9 | TypeDefIndex: 13798
        private class ThreadPoolScheduler : UniRx.IScheduler, UniRx.ISchedulerPeriodic
        {
            System.DateTimeOffset Now { get; } // 0x17000065
            public System.Void .ctor(); // 0x0600052A
            public virtual System.DateTimeOffset get_Now(); // 0x0600052B
            public virtual System.IDisposable Schedule(System.Action action); // 0x0600052C
            public System.IDisposable Schedule(System.DateTimeOffset dueTime, System.Action action); // 0x0600052D
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x0600052E
            public virtual System.IDisposable SchedulePeriodic(System.TimeSpan period, System.Action action); // 0x0600052F
            public System.Void ScheduleQueueing(UniRx.ICancelable cancel, Type#1872 state, Type#5936 action); // 0x06000530

            // Token: 0x020000AA | TypeDefIndex: 13794
            private sealed class Timer : System.IDisposable
            {
                Type#11110 s_timers; // 0x0400021C
                Type#44830 _disposable; // 0x0400021D
                Type#27433 _action; // 0x0400021E
                Type#46906 _timer; // 0x0400021F
                Type#28949 _hasAdded; // 0x04000220
                Type#28949 _hasRemoved; // 0x04000221
                public System.Void .ctor(System.TimeSpan dueTime, System.Action action); // 0x06000531
                private System.Void Tick(System.Object state); // 0x06000532
                private System.Void Unroot(); // 0x06000533
                public virtual System.Void Dispose(); // 0x06000534
                private static System.Void .cctor(); // 0x06000535
            }

            // Token: 0x020000AB | TypeDefIndex: 13795
            private sealed class PeriodicTimer : System.IDisposable
            {
                Type#11110 s_timers; // 0x04000222
                Type#27433 _action; // 0x04000223
                Type#46906 _timer; // 0x04000224
                Type#28128 _gate; // 0x04000225
                public System.Void .ctor(System.TimeSpan period, System.Action action); // 0x06000536
                private System.Void Tick(System.Object state); // 0x06000537
                public virtual System.Void Dispose(); // 0x06000538
                private static System.Void .cctor(); // 0x06000539
                private System.Void <Tick>b__5_0(); // 0x0600053A
            }

            // Token: 0x020000AC | TypeDefIndex: 13796
            private sealed class <>c__DisplayClass3_0
            {
                Type#28981 d; // 0x04000226
                Type#27436 action; // 0x04000227
                public System.Void .ctor(); // 0x0600053B
                internal System.Void <Schedule>b__0(System.Object _); // 0x0600053C
            }

            // Token: 0x020000AD | TypeDefIndex: 13797
            private sealed class <>c__DisplayClass7_0`1
            {
                Type#35246 cancel; // 0x04000228
                Type#6020 action; // 0x04000229
                public System.Void .ctor(); // 0x0600053D
                internal System.Void <ScheduleQueueing>b__0(System.Object callBackState); // 0x0600053E
            }
        }

        // Token: 0x020000AE | TypeDefIndex: 13802
        private class MainThreadScheduler : UniRx.IScheduler, UniRx.ISchedulerPeriodic, UniRx.ISchedulerQueueing
        {
            Type#6673 scheduleAction; // 0x0400022A
            System.DateTimeOffset Now { get; } // 0x17000066
            public System.Void .ctor(); // 0x0600053F
            private System.Collections.IEnumerator DelayAction(System.TimeSpan dueTime, System.Action action, UniRx.ICancelable cancellation); // 0x06000540
            private System.Collections.IEnumerator PeriodicAction(System.TimeSpan period, System.Action action, UniRx.ICancelable cancellation); // 0x06000541
            public virtual System.DateTimeOffset get_Now(); // 0x06000542
            private System.Void Schedule(System.Object state); // 0x06000543
            public virtual System.IDisposable Schedule(System.Action action); // 0x06000544
            public System.IDisposable Schedule(System.DateTimeOffset dueTime, System.Action action); // 0x06000545
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x06000546
            public virtual System.IDisposable SchedulePeriodic(System.TimeSpan period, System.Action action); // 0x06000547
            private System.Void ScheduleQueueing(System.Object state); // 0x06000548
            public virtual System.Void ScheduleQueueing(UniRx.ICancelable cancel, Type#1871 state, Type#5935 action); // 0x06000549

            // Token: 0x020000AF | TypeDefIndex: 13799
            private static class QueuedAction`1
            {
                Type#6677 Instance; // 0x0400022B
                public static System.Void Invoke(System.Object state); // 0x0600054A
                private static System.Void .cctor(); // 0x0600054B
            }

            // Token: 0x020000B0 | TypeDefIndex: 13800
            private sealed class <DelayAction>d__2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x0400022C
                Type#41085 <>2__current; // 0x0400022D
                Type#46857 dueTime; // 0x0400022E
                Type#35246 cancellation; // 0x0400022F
                Type#27436 action; // 0x04000230
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000067
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000068
                public System.Void .ctor(System.Int32 <>1__state); // 0x0600054C
                private virtual System.Void System.IDisposable.Dispose(); // 0x0600054D
                private virtual System.Boolean MoveNext(); // 0x0600054E
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600054F
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000550
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000551
            }

            // Token: 0x020000B1 | TypeDefIndex: 13801
            private sealed class <PeriodicAction>d__3 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000231
                Type#41085 <>2__current; // 0x04000232
                Type#46857 period; // 0x04000233
                Type#35246 cancellation; // 0x04000234
                Type#27436 action; // 0x04000235
                Type#49420 <yieldInstruction>5__2; // 0x04000236
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000069
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700006A
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000552
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000553
                private virtual System.Boolean MoveNext(); // 0x06000554
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000555
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000556
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000557
            }
        }

        // Token: 0x020000B2 | TypeDefIndex: 13806
        private class IgnoreTimeScaleMainThreadScheduler : UniRx.IScheduler, UniRx.ISchedulerPeriodic, UniRx.ISchedulerQueueing
        {
            Type#6673 scheduleAction; // 0x04000237
            System.DateTimeOffset Now { get; } // 0x1700006B
            public System.Void .ctor(); // 0x06000558
            private System.Collections.IEnumerator DelayAction(System.TimeSpan dueTime, System.Action action, UniRx.ICancelable cancellation); // 0x06000559
            private System.Collections.IEnumerator PeriodicAction(System.TimeSpan period, System.Action action, UniRx.ICancelable cancellation); // 0x0600055A
            public virtual System.DateTimeOffset get_Now(); // 0x0600055B
            private System.Void Schedule(System.Object state); // 0x0600055C
            public virtual System.IDisposable Schedule(System.Action action); // 0x0600055D
            public System.IDisposable Schedule(System.DateTimeOffset dueTime, System.Action action); // 0x0600055E
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x0600055F
            public virtual System.IDisposable SchedulePeriodic(System.TimeSpan period, System.Action action); // 0x06000560
            public virtual System.Void ScheduleQueueing(UniRx.ICancelable cancel, Type#1869 state, Type#5933 action); // 0x06000561

            // Token: 0x020000B3 | TypeDefIndex: 13803
            private static class QueuedAction`1
            {
                Type#6677 Instance; // 0x04000238
                public static System.Void Invoke(System.Object state); // 0x06000562
                private static System.Void .cctor(); // 0x06000563
            }

            // Token: 0x020000B4 | TypeDefIndex: 13804
            private sealed class <DelayAction>d__2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000239
                Type#41085 <>2__current; // 0x0400023A
                Type#46857 dueTime; // 0x0400023B
                Type#35246 cancellation; // 0x0400023C
                Type#27436 action; // 0x0400023D
                Type#44806 <elapsed>5__2; // 0x0400023E
                Type#44806 <dt>5__3; // 0x0400023F
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700006C
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700006D
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000564
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000565
                private virtual System.Boolean MoveNext(); // 0x06000566
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000567
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000568
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000569
            }

            // Token: 0x020000B5 | TypeDefIndex: 13805
            private sealed class <PeriodicAction>d__3 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000240
                Type#41085 <>2__current; // 0x04000241
                Type#46857 period; // 0x04000242
                Type#35246 cancellation; // 0x04000243
                Type#27436 action; // 0x04000244
                Type#44806 <elapsed>5__2; // 0x04000245
                Type#44806 <dt>5__3; // 0x04000246
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700006E
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700006F
                public System.Void .ctor(System.Int32 <>1__state); // 0x0600056A
                private virtual System.Void System.IDisposable.Dispose(); // 0x0600056B
                private virtual System.Boolean MoveNext(); // 0x0600056C
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600056D
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600056E
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600056F
            }
        }

        // Token: 0x020000B6 | TypeDefIndex: 13810
        private class FixedUpdateMainThreadScheduler : UniRx.IScheduler, UniRx.ISchedulerPeriodic, UniRx.ISchedulerQueueing
        {
            System.DateTimeOffset Now { get; } // 0x17000070
            public System.Void .ctor(); // 0x06000570
            private System.Collections.IEnumerator ImmediateAction(Type#1867 state, Type#5931 action, UniRx.ICancelable cancellation); // 0x06000571
            private System.Collections.IEnumerator DelayAction(System.TimeSpan dueTime, System.Action action, UniRx.ICancelable cancellation); // 0x06000572
            private System.Collections.IEnumerator PeriodicAction(System.TimeSpan period, System.Action action, UniRx.ICancelable cancellation); // 0x06000573
            public virtual System.DateTimeOffset get_Now(); // 0x06000574
            public virtual System.IDisposable Schedule(System.Action action); // 0x06000575
            public System.IDisposable Schedule(System.DateTimeOffset dueTime, System.Action action); // 0x06000576
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x06000577
            public virtual System.IDisposable SchedulePeriodic(System.TimeSpan period, System.Action action); // 0x06000578
            public virtual System.Void ScheduleQueueing(UniRx.ICancelable cancel, Type#1868 state, Type#5932 action); // 0x06000579

            // Token: 0x020000B7 | TypeDefIndex: 13807
            private sealed class <DelayAction>d__2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000247
                Type#41085 <>2__current; // 0x04000248
                Type#46857 dueTime; // 0x04000249
                Type#35246 cancellation; // 0x0400024A
                Type#27436 action; // 0x0400024B
                Type#44806 <startTime>5__2; // 0x0400024C
                Type#44806 <dt>5__3; // 0x0400024D
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000071
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000072
                public System.Void .ctor(System.Int32 <>1__state); // 0x0600057A
                private virtual System.Void System.IDisposable.Dispose(); // 0x0600057B
                private virtual System.Boolean MoveNext(); // 0x0600057C
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600057D
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600057E
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600057F
            }

            // Token: 0x020000B8 | TypeDefIndex: 13808
            private sealed class <ImmediateAction>d__1`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x0400024E
                Type#41085 <>2__current; // 0x0400024F
                Type#35246 cancellation; // 0x04000250
                Type#6017 action; // 0x04000251
                Type#3701 state; // 0x04000252
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000073
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000074
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000580
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000581
                private virtual System.Boolean MoveNext(); // 0x06000582
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000583
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000584
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000585
            }

            // Token: 0x020000B9 | TypeDefIndex: 13809
            private sealed class <PeriodicAction>d__3 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000253
                Type#41085 <>2__current; // 0x04000254
                Type#46857 period; // 0x04000255
                Type#35246 cancellation; // 0x04000256
                Type#27436 action; // 0x04000257
                Type#44806 <startTime>5__2; // 0x04000258
                Type#44806 <dt>5__3; // 0x04000259
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000075
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000076
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000586
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000587
                private virtual System.Boolean MoveNext(); // 0x06000588
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000589
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600058A
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600058B
            }
        }

        // Token: 0x020000BA | TypeDefIndex: 13814
        private class EndOfFrameMainThreadScheduler : UniRx.IScheduler, UniRx.ISchedulerPeriodic, UniRx.ISchedulerQueueing
        {
            System.DateTimeOffset Now { get; } // 0x17000077
            public System.Void .ctor(); // 0x0600058C
            private System.Collections.IEnumerator ImmediateAction(Type#1865 state, Type#5929 action, UniRx.ICancelable cancellation); // 0x0600058D
            private System.Collections.IEnumerator DelayAction(System.TimeSpan dueTime, System.Action action, UniRx.ICancelable cancellation); // 0x0600058E
            private System.Collections.IEnumerator PeriodicAction(System.TimeSpan period, System.Action action, UniRx.ICancelable cancellation); // 0x0600058F
            public virtual System.DateTimeOffset get_Now(); // 0x06000590
            public virtual System.IDisposable Schedule(System.Action action); // 0x06000591
            public System.IDisposable Schedule(System.DateTimeOffset dueTime, System.Action action); // 0x06000592
            public virtual System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x06000593
            public virtual System.IDisposable SchedulePeriodic(System.TimeSpan period, System.Action action); // 0x06000594
            public virtual System.Void ScheduleQueueing(UniRx.ICancelable cancel, Type#1866 state, Type#5930 action); // 0x06000595

            // Token: 0x020000BB | TypeDefIndex: 13811
            private sealed class <DelayAction>d__2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x0400025A
                Type#41085 <>2__current; // 0x0400025B
                Type#46857 dueTime; // 0x0400025C
                Type#35246 cancellation; // 0x0400025D
                Type#27436 action; // 0x0400025E
                Type#44806 <elapsed>5__2; // 0x0400025F
                Type#44806 <dt>5__3; // 0x04000260
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000078
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17000079
                public System.Void .ctor(System.Int32 <>1__state); // 0x06000596
                private virtual System.Void System.IDisposable.Dispose(); // 0x06000597
                private virtual System.Boolean MoveNext(); // 0x06000598
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000599
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600059A
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600059B
            }

            // Token: 0x020000BC | TypeDefIndex: 13812
            private sealed class <ImmediateAction>d__1`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000261
                Type#41085 <>2__current; // 0x04000262
                Type#35246 cancellation; // 0x04000263
                Type#6016 action; // 0x04000264
                Type#3699 state; // 0x04000265
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700007A
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700007B
                public System.Void .ctor(System.Int32 <>1__state); // 0x0600059C
                private virtual System.Void System.IDisposable.Dispose(); // 0x0600059D
                private virtual System.Boolean MoveNext(); // 0x0600059E
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600059F
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060005A0
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060005A1
            }

            // Token: 0x020000BD | TypeDefIndex: 13813
            private sealed class <PeriodicAction>d__3 : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x04000266
                Type#41085 <>2__current; // 0x04000267
                Type#46857 period; // 0x04000268
                Type#35246 cancellation; // 0x04000269
                Type#27436 action; // 0x0400026A
                Type#44806 <elapsed>5__2; // 0x0400026B
                Type#44806 <dt>5__3; // 0x0400026C
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700007C
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700007D
                public System.Void .ctor(System.Int32 <>1__state); // 0x060005A2
                private virtual System.Void System.IDisposable.Dispose(); // 0x060005A3
                private virtual System.Boolean MoveNext(); // 0x060005A4
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060005A5
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060005A6
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060005A7
            }
        }

        // Token: 0x020000BE | TypeDefIndex: 13815
        private sealed class <>c__DisplayClass11_0
        {
            Type#6191 action; // 0x0400026D
            Type#37012 scheduler; // 0x0400026E
            Type#41088 gate; // 0x0400026F
            Type#30330 group; // 0x04000270
            Type#27436 recursiveAction; // 0x04000271
            Type#27436 <>9__1; // 0x04000272
            public System.Void .ctor(); // 0x060005A8
            internal System.Void <Schedule>b__0(); // 0x060005A9
            internal System.Void <Schedule>b__1(); // 0x060005AA
        }

        // Token: 0x020000BF | TypeDefIndex: 13816
        private sealed class <>c__DisplayClass11_1
        {
            Type#28953 isAdded; // 0x04000273
            Type#35653 d; // 0x04000274
            Type#28953 isDone; // 0x04000275
            Type#56674 CS$<>8__locals1; // 0x04000276
            public System.Void .ctor(); // 0x060005AB
            internal System.Void <Schedule>b__2(); // 0x060005AC
        }

        // Token: 0x020000C0 | TypeDefIndex: 13817
        private sealed class <>c__DisplayClass12_0
        {
            Type#6065 action; // 0x04000277
            Type#37012 scheduler; // 0x04000278
            Type#41088 gate; // 0x04000279
            Type#30330 group; // 0x0400027A
            Type#27436 recursiveAction; // 0x0400027B
            Type#6824 <>9__1; // 0x0400027C
            public System.Void .ctor(); // 0x060005AD
            internal System.Void <Schedule>b__0(); // 0x060005AE
            internal System.Void <Schedule>b__1(System.TimeSpan dt); // 0x060005AF
        }

        // Token: 0x020000C1 | TypeDefIndex: 13818
        private sealed class <>c__DisplayClass12_1
        {
            Type#28953 isAdded; // 0x0400027D
            Type#35653 d; // 0x0400027E
            Type#28953 isDone; // 0x0400027F
            Type#56677 CS$<>8__locals1; // 0x04000280
            public System.Void .ctor(); // 0x060005B0
            internal System.Void <Schedule>b__2(); // 0x060005B1
        }

        // Token: 0x020000C2 | TypeDefIndex: 13819
        private sealed class <>c__DisplayClass13_0
        {
            Type#6063 action; // 0x04000281
            Type#37012 scheduler; // 0x04000282
            Type#41088 gate; // 0x04000283
            Type#30330 group; // 0x04000284
            Type#27436 recursiveAction; // 0x04000285
            Type#6289 <>9__1; // 0x04000286
            public System.Void .ctor(); // 0x060005B2
            internal System.Void <Schedule>b__0(); // 0x060005B3
            internal System.Void <Schedule>b__1(System.DateTimeOffset dt); // 0x060005B4
        }

        // Token: 0x020000C3 | TypeDefIndex: 13820
        private sealed class <>c__DisplayClass13_1
        {
            Type#28953 isAdded; // 0x04000287
            Type#35653 d; // 0x04000288
            Type#28953 isDone; // 0x04000289
            Type#56680 CS$<>8__locals1; // 0x0400028A
            public System.Void .ctor(); // 0x060005B5
            internal System.Void <Schedule>b__2(); // 0x060005B6
        }
    }

    // Token: 0x020000C4 | TypeDefIndex: 13822
    public interface IScheduler
    {
        System.DateTimeOffset Now { get; } // 0x1700007E
        System.DateTimeOffset get_Now(); // 0x060005B7
        System.IDisposable Schedule(System.Action action); // 0x060005B8
        System.IDisposable Schedule(System.TimeSpan dueTime, System.Action action); // 0x060005B9
    }

    // Token: 0x020000C5 | TypeDefIndex: 13823
    public interface ISchedulerPeriodic
    {
        System.IDisposable SchedulePeriodic(System.TimeSpan period, System.Action action); // 0x060005BA
    }

    // Token: 0x020000C6 | TypeDefIndex: 13824
    public interface ISchedulerLongRunning
    {
        System.IDisposable ScheduleLongRunning(Type#6508 action); // 0x060005BB
    }

    // Token: 0x020000C7 | TypeDefIndex: 13825
    public interface ISchedulerQueueing
    {
        System.Void ScheduleQueueing(UniRx.ICancelable cancel, Type#629 state, Type#5884 action); // 0x060005BC
    }

    // Token: 0x020000C8 | TypeDefIndex: 13830
    public sealed class AsyncSubject`1 : Type#16546, Type#16556, Type#15247, Type#14475, Type#15721, System.IDisposable, System.Runtime.CompilerServices.INotifyCompletion
    {
        Type#41085 observerLock; // 0x0400028B
        Type#1925 lastValue; // 0x0400028C
        Type#28949 hasValue; // 0x0400028D
        Type#28949 isStopped; // 0x0400028E
        Type#28949 isDisposed; // 0x0400028F
        Type#32785 lastError; // 0x04000290
        Type#15248 outObserver; // 0x04000291
        Type#1924 Value { get; } // 0x1700007F
        System.Boolean HasObservers { get; } // 0x17000080
        System.Boolean IsCompleted { get; } // 0x17000081
        public Type#1924 get_Value(); // 0x060005BD
        public System.Boolean get_HasObservers(); // 0x060005BE
        public System.Boolean get_IsCompleted(); // 0x060005BF
        public virtual System.Void OnCompleted(); // 0x060005C0
        public virtual System.Void OnError(System.Exception error); // 0x060005C1
        public virtual System.Void OnNext(Type#1924 value); // 0x060005C2
        public virtual System.IDisposable Subscribe(Type#15247 observer); // 0x060005C3
        public virtual System.Void Dispose(); // 0x060005C4
        private System.Void ThrowIfDisposed(); // 0x060005C5
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x060005C6
        public Type#7340 GetAwaiter(); // 0x060005C7
        public virtual System.Void OnCompleted(System.Action continuation); // 0x060005C8
        private System.Void OnCompleted(System.Action continuation, System.Boolean originalContext); // 0x060005C9
        public Type#1924 GetResult(); // 0x060005CA
        public System.Void .ctor(); // 0x060005CB

        // Token: 0x020000C9 | TypeDefIndex: 13826
        private class Subscription : System.IDisposable
        {
            Type#41090 gate; // 0x04000292
            Type#7342 parent; // 0x04000293
            Type#15365 unsubscribeTarget; // 0x04000294
            public System.Void .ctor(Type#7341 parent, Type#15364 unsubscribeTarget); // 0x060005CC
            public virtual System.Void Dispose(); // 0x060005CD
        }

        // Token: 0x020000CA | TypeDefIndex: 13828
        private class AwaitObserver : Type#15363
        {
            Type#46059 _context; // 0x04000295
            Type#27440 _callback; // 0x04000296
            public System.Void .ctor(System.Action callback, System.Boolean originalContext); // 0x060005CE
            public virtual System.Void OnCompleted(); // 0x060005CF
            public virtual System.Void OnError(System.Exception error); // 0x060005D0
            public virtual System.Void OnNext(Type#2869 value); // 0x060005D1
            private System.Void InvokeOnOriginalContext(); // 0x060005D2

            // Token: 0x020000CB | TypeDefIndex: 13827
            private sealed class <>c
            {
                Type#5751 <>9; // 0x04000297
                Type#44405 <>9__6_0; // 0x04000298
                private static System.Void .cctor(); // 0x060005D3
                public System.Void .ctor(); // 0x060005D4
                internal System.Void <InvokeOnOriginalContext>b__6_0(System.Object c); // 0x060005D5
            }
        }

        // Token: 0x020000CC | TypeDefIndex: 13829
        private sealed class <>c__DisplayClass25_0
        {
            Type#39695 e; // 0x04000299
            public System.Void .ctor(); // 0x060005D6
            internal System.Void <GetResult>b__0(); // 0x060005D7
        }
    }

    // Token: 0x020000CD | TypeDefIndex: 13832
    public sealed class BehaviorSubject`1 : Type#16547, Type#16557, Type#15249, Type#14478, System.IDisposable, Type#15722
    {
        Type#41085 observerLock; // 0x0400029A
        Type#28949 isStopped; // 0x0400029B
        Type#28949 isDisposed; // 0x0400029C
        Type#1952 lastValue; // 0x0400029D
        Type#32785 lastError; // 0x0400029E
        Type#15250 outObserver; // 0x0400029F
        Type#1951 Value { get; } // 0x17000082
        System.Boolean HasObservers { get; } // 0x17000083
        public System.Void .ctor(Type#1951 defaultValue); // 0x060005D8
        public Type#1951 get_Value(); // 0x060005D9
        public System.Boolean get_HasObservers(); // 0x060005DA
        public virtual System.Void OnCompleted(); // 0x060005DB
        public virtual System.Void OnError(System.Exception error); // 0x060005DC
        public virtual System.Void OnNext(Type#1951 value); // 0x060005DD
        public virtual System.IDisposable Subscribe(Type#15249 observer); // 0x060005DE
        public virtual System.Void Dispose(); // 0x060005DF
        private System.Void ThrowIfDisposed(); // 0x060005E0
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x060005E1

        // Token: 0x020000CE | TypeDefIndex: 13831
        private class Subscription : System.IDisposable
        {
            Type#41090 gate; // 0x040002A0
            Type#7497 parent; // 0x040002A1
            Type#15368 unsubscribeTarget; // 0x040002A2
            public System.Void .ctor(Type#7496 parent, Type#15367 unsubscribeTarget); // 0x060005E2
            public virtual System.Void Dispose(); // 0x060005E3
        }
    }

    // Token: 0x020000CF | TypeDefIndex: 13833
    public interface IConnectableObservable`1 : Type#14557
    {
        System.IDisposable Connect(); // 0x060005E4
    }

    // Token: 0x020000D0 | TypeDefIndex: 13834
    public interface ISubject`2 : Type#15287, Type#14810
    {
    }

    // Token: 0x020000D1 | TypeDefIndex: 13835
    public interface ISubject`1 : Type#16558, Type#15286, Type#14563
    {
    }

    // Token: 0x020000D2 | TypeDefIndex: 13837
    public sealed class ReplaySubject`1 : Type#16548, Type#16559, Type#15313, Type#14593, Type#15768, System.IDisposable
    {
        Type#41085 observerLock; // 0x040002A3
        Type#28949 isStopped; // 0x040002A4
        Type#28949 isDisposed; // 0x040002A5
        Type#32785 lastError; // 0x040002A6
        Type#15314 outObserver; // 0x040002A7
        Type#38110 bufferSize; // 0x040002A8
        Type#46859 window; // 0x040002A9
        Type#31392 startTime; // 0x040002AA
        Type#37014 scheduler; // 0x040002AB
        Type#21514 queue; // 0x040002AC
        public System.Void .ctor(); // 0x060005E5
        public System.Void .ctor(UniRx.IScheduler scheduler); // 0x060005E6
        public System.Void .ctor(System.Int32 bufferSize); // 0x060005E7
        public System.Void .ctor(System.Int32 bufferSize, UniRx.IScheduler scheduler); // 0x060005E8
        public System.Void .ctor(System.TimeSpan window); // 0x060005E9
        public System.Void .ctor(System.TimeSpan window, UniRx.IScheduler scheduler); // 0x060005EA
        public System.Void .ctor(System.Int32 bufferSize, System.TimeSpan window, UniRx.IScheduler scheduler); // 0x060005EB
        private System.Void Trim(); // 0x060005EC
        public virtual System.Void OnCompleted(); // 0x060005ED
        public virtual System.Void OnError(System.Exception error); // 0x060005EE
        public virtual System.Void OnNext(Type#2547 value); // 0x060005EF
        public virtual System.IDisposable Subscribe(Type#15313 observer); // 0x060005F0
        public virtual System.Void Dispose(); // 0x060005F1
        private System.Void ThrowIfDisposed(); // 0x060005F2
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x060005F3

        // Token: 0x020000D3 | TypeDefIndex: 13836
        private class Subscription : System.IDisposable
        {
            Type#41090 gate; // 0x040002AD
            Type#21790 parent; // 0x040002AE
            Type#15454 unsubscribeTarget; // 0x040002AF
            public System.Void .ctor(Type#21789 parent, Type#15453 unsubscribeTarget); // 0x060005F4
            public virtual System.Void Dispose(); // 0x060005F5
        }
    }

    // Token: 0x020000D4 | TypeDefIndex: 13839
    public sealed class Subject`1 : Type#16549, Type#16560, Type#15327, Type#14629, System.IDisposable, Type#15780
    {
        Type#41085 observerLock; // 0x040002B0
        Type#28949 isStopped; // 0x040002B1
        Type#28949 isDisposed; // 0x040002B2
        Type#32785 lastError; // 0x040002B3
        Type#15328 outObserver; // 0x040002B4
        System.Boolean HasObservers { get; } // 0x17000084
        public System.Boolean get_HasObservers(); // 0x060005F6
        public virtual System.Void OnCompleted(); // 0x060005F7
        public virtual System.Void OnError(System.Exception error); // 0x060005F8
        public virtual System.Void OnNext(Type#2639 value); // 0x060005F9
        public virtual System.IDisposable Subscribe(Type#15327 observer); // 0x060005FA
        public virtual System.Void Dispose(); // 0x060005FB
        private System.Void ThrowIfDisposed(); // 0x060005FC
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x060005FD
        public System.Void .ctor(); // 0x060005FE

        // Token: 0x020000D5 | TypeDefIndex: 13838
        private class Subscription : System.IDisposable
        {
            Type#41090 gate; // 0x040002B5
            Type#22308 parent; // 0x040002B6
            Type#15488 unsubscribeTarget; // 0x040002B7
            public System.Void .ctor(Type#22307 parent, Type#15487 unsubscribeTarget); // 0x060005FF
            public virtual System.Void Dispose(); // 0x06000600
        }
    }

    // Token: 0x020000D6 | TypeDefIndex: 13842
    public static class SubjectExtensions
    {
        public static Type#16544 Synchronize(Type#16544 subject); // 0x06000601
        public static Type#16545 Synchronize(Type#16545 subject, System.Object gate); // 0x06000602

        // Token: 0x020000D7 | TypeDefIndex: 13840
        private class AnonymousSubject`2 : Type#16562, Type#15485, Type#14863
        {
            Type#15486 observer; // 0x040002B8
            Type#14864 observable; // 0x040002B9
            public System.Void .ctor(Type#15485 observer, Type#14863 observable); // 0x06000603
            public virtual System.Void OnCompleted(); // 0x06000604
            public virtual System.Void OnError(System.Exception error); // 0x06000605
            public virtual System.Void OnNext(Type#3490 value); // 0x06000606
            public virtual System.IDisposable Subscribe(Type#15582 observer); // 0x06000607
        }

        // Token: 0x020000D8 | TypeDefIndex: 13841
        private class AnonymousSubject`1 : Type#7283, Type#16552, Type#16561, Type#15484, Type#14733
        {
            public System.Void .ctor(Type#15484 observer, Type#14733 observable); // 0x06000608
        }
    }

    // Token: 0x020000D9 | TypeDefIndex: 13843
    public interface IGroupedObservable`2 : Type#14809
    {
        Type#2266 Key { get; } // 0x17000085
        Type#2266 get_Key(); // 0x06000609
    }

    // Token: 0x020000DA | TypeDefIndex: 13844
    public interface IOptimizedObservable`1 : Type#14558
    {
        System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x0600060A
    }

    // Token: 0x020000DB | TypeDefIndex: 13845
    public static class OptimizedObservableExtensions
    {
        public static System.Boolean IsRequiredSubscribeOnCurrentThread(Type#14436 source); // 0x0600060B
        public static System.Boolean IsRequiredSubscribeOnCurrentThread(Type#14437 source, UniRx.IScheduler scheduler); // 0x0600060C
    }

    // Token: 0x020000DC | TypeDefIndex: 13846
    public struct Unit : Type#13310
    {
        Type#48342 default; // 0x040002BA
        UniRx.Unit Default { get; } // 0x17000086
        public static UniRx.Unit get_Default(); // 0x0600060D
        public static System.Boolean op_Equality(UniRx.Unit first, UniRx.Unit second); // 0x0600060E
        public static System.Boolean op_Inequality(UniRx.Unit first, UniRx.Unit second); // 0x0600060F
        public virtual System.Boolean Equals(UniRx.Unit other); // 0x06000610
        public virtual System.Boolean Equals(System.Object obj); // 0x06000611
        public virtual System.Int32 GetHashCode(); // 0x06000612
        public virtual System.String ToString(); // 0x06000613
        private static System.Void .cctor(); // 0x06000614
    }

    // Token: 0x020000DD | TypeDefIndex: 13850
    public static class TaskObservableExtensions
    {
        public static Type#15182 ToObservable(System.Threading.Tasks.Task task); // 0x06000615
        public static Type#15182 ToObservable(System.Threading.Tasks.Task task, UniRx.IScheduler scheduler); // 0x06000616
        private static Type#15182 ToObservableImpl(System.Threading.Tasks.Task task, UniRx.IScheduler scheduler); // 0x06000617
        private static Type#15182 ToObservableSlow(System.Threading.Tasks.Task task, UniRx.IScheduler scheduler); // 0x06000618
        private static System.Void ToObservableDone(System.Threading.Tasks.Task task, Type#15706 subject); // 0x06000619
        public static Type#14446 ToObservable(Type#22531 task); // 0x0600061A
        public static Type#14447 ToObservable(Type#22532 task, UniRx.IScheduler scheduler); // 0x0600061B
        private static Type#14448 ToObservableImpl(Type#22534 task, UniRx.IScheduler scheduler); // 0x0600061C
        private static Type#14450 ToObservableSlow(Type#22535 task, UniRx.IScheduler scheduler); // 0x0600061D
        private static System.Void ToObservableDone(Type#22533 task, Type#15242 subject); // 0x0600061E
        private static System.Threading.Tasks.TaskContinuationOptions GetTaskContinuationOptions(UniRx.IScheduler scheduler); // 0x0600061F
        private static Type#14449 ToObservableResult(Type#7339 subject, UniRx.IScheduler scheduler); // 0x06000620
        public static Type#22536 ToTask(Type#14451 observable); // 0x06000621
        public static Type#22538 ToTask(Type#14453 observable, System.Object state); // 0x06000622
        public static Type#22537 ToTask(Type#14452 observable, System.Threading.CancellationToken cancellationToken); // 0x06000623
        public static Type#22539 ToTask(Type#14454 observable, System.Threading.CancellationToken cancellationToken, System.Object state); // 0x06000624

        // Token: 0x020000DE | TypeDefIndex: 13847
        private sealed class <>c__DisplayClass15_0`1
        {
            Type#44829 disposable; // 0x040002BB
            Type#22467 tcs; // 0x040002BC
            Type#29413 cancellationToken; // 0x040002BD
            Type#28953 hasValue; // 0x040002BE
            Type#3514 lastValue; // 0x040002BF
            Type#29421 ctr; // 0x040002C0
            public System.Void .ctor(); // 0x06000625
            internal System.Void <ToTask>b__0(); // 0x06000626
            internal System.Void <ToTask>b__1(Type#3513 value); // 0x06000627
            internal System.Void <ToTask>b__2(System.Exception ex); // 0x06000628
            internal System.Void <ToTask>b__3(); // 0x06000629
        }

        // Token: 0x020000DF | TypeDefIndex: 13848
        private sealed class <>c__DisplayClass3_0
        {
            Type#46309 task; // 0x040002C1
            Type#7349 subject; // 0x040002C2
            public System.Void .ctor(); // 0x0600062A
            internal System.Void <ToObservableSlow>b__0(System.Threading.Tasks.Task t); // 0x0600062B
        }

        // Token: 0x020000E0 | TypeDefIndex: 13849
        private sealed class <>c__DisplayClass8_0`1
        {
            Type#22582 task; // 0x040002C3
            Type#7346 subject; // 0x040002C4
            public System.Void .ctor(); // 0x0600062C
            internal System.Void <ToObservableSlow>b__0(Type#22581 t); // 0x0600062D
        }
    }

    // Token: 0x020000E1 | TypeDefIndex: 13851
    public struct TimeInterval`1 : Type#13087
    {
        Type#46859 _interval; // 0x040002C5
        Type#2680 _value; // 0x040002C6
        Type#2679 Value { get; } // 0x17000087
        System.TimeSpan Interval { get; } // 0x17000088
        public System.Void .ctor(Type#2679 value, System.TimeSpan interval); // 0x0600062E
        public Type#2679 get_Value(); // 0x0600062F
        public System.TimeSpan get_Interval(); // 0x06000630
        public virtual System.Boolean Equals(Type#22791 other); // 0x06000631
        public static System.Boolean op_Equality(Type#22791 first, Type#22791 second); // 0x06000632
        public static System.Boolean op_Inequality(Type#22791 first, Type#22791 second); // 0x06000633
        public virtual System.Boolean Equals(System.Object obj); // 0x06000634
        public virtual System.Int32 GetHashCode(); // 0x06000635
        public virtual System.String ToString(); // 0x06000636
    }

    // Token: 0x020000E2 | TypeDefIndex: 13852
    public struct Timestamped`1 : Type#13088
    {
        Type#31392 _timestamp; // 0x040002C7
        Type#2687 _value; // 0x040002C8
        Type#2686 Value { get; } // 0x17000089
        System.DateTimeOffset Timestamp { get; } // 0x1700008A
        public System.Void .ctor(Type#2686 value, System.DateTimeOffset timestamp); // 0x06000637
        public Type#2686 get_Value(); // 0x06000638
        public System.DateTimeOffset get_Timestamp(); // 0x06000639
        public virtual System.Boolean Equals(Type#22817 other); // 0x0600063A
        public static System.Boolean op_Equality(Type#22817 first, Type#22817 second); // 0x0600063B
        public static System.Boolean op_Inequality(Type#22817 first, Type#22817 second); // 0x0600063C
        public virtual System.Boolean Equals(System.Object obj); // 0x0600063D
        public virtual System.Int32 GetHashCode(); // 0x0600063E
        public virtual System.String ToString(); // 0x0600063F
    }

    // Token: 0x020000E3 | TypeDefIndex: 13853
    public static class Timestamped
    {
        public static Type#22815 Create(Type#1656 value, System.DateTimeOffset timestamp); // 0x06000640
    }

    // Token: 0x020000E4 | TypeDefIndex: 13857
    public static class AsyncOperationExtensions
    {
        public static Type#15139 AsObservable(UnityEngine.AsyncOperation asyncOperation, Type#15899 progress); // 0x06000641
        public static Type#14117 AsAsyncOperationObservable(Type#160 asyncOperation, Type#15899 progress); // 0x06000642
        private static System.Collections.IEnumerator AsObservableCore(Type#161 asyncOperation, Type#15214 observer, Type#15897 reportProgress, System.Threading.CancellationToken cancel); // 0x06000643

        // Token: 0x020000E5 | TypeDefIndex: 13854
        private sealed class <>c__DisplayClass0_0
        {
            Type#28139 asyncOperation; // 0x040002C9
            Type#15898 progress; // 0x040002CA
            public System.Void .ctor(); // 0x06000644
            internal System.Collections.IEnumerator <AsObservable>b__0(Type#15690 observer, System.Threading.CancellationToken cancellation); // 0x06000645
        }

        // Token: 0x020000E6 | TypeDefIndex: 13855
        private sealed class <>c__DisplayClass1_0`1
        {
            Type#2863 asyncOperation; // 0x040002CB
            Type#15898 progress; // 0x040002CC
            public System.Void .ctor(); // 0x06000646
            internal System.Collections.IEnumerator <AsAsyncOperationObservable>b__0(Type#15361 observer, System.Threading.CancellationToken cancellation); // 0x06000647
        }

        // Token: 0x020000E7 | TypeDefIndex: 13856
        private sealed class <AsObservableCore>d__2`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040002CD
            Type#41085 <>2__current; // 0x040002CE
            Type#15898 reportProgress; // 0x040002CF
            Type#2865 asyncOperation; // 0x040002D0
            Type#15362 observer; // 0x040002D1
            Type#29413 cancel; // 0x040002D2
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700008B
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700008C
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000648
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000649
            private virtual System.Boolean MoveNext(); // 0x0600064A
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600064B
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600064C
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600064D
        }
    }

    // Token: 0x020000E8 | TypeDefIndex: 13859
    public class CoroutineAsyncBridge : System.Runtime.CompilerServices.INotifyCompletion
    {
        Type#27433 continuation; // 0x040002D3
        Type#28949 <IsCompleted>k__BackingField; // 0x040002D4
        System.Boolean IsCompleted { get; set; } // 0x1700008D
        public System.Boolean get_IsCompleted(); // 0x0600064E
        private System.Void set_IsCompleted(System.Boolean value); // 0x0600064F
        private System.Void .ctor(); // 0x06000650
        public static UniRx.CoroutineAsyncBridge Start(Type#326 awaitTarget); // 0x06000651
        private System.Collections.IEnumerator Run(Type#325 target); // 0x06000652
        public virtual System.Void OnCompleted(System.Action continuation); // 0x06000653
        public System.Void GetResult(); // 0x06000654

        // Token: 0x020000E9 | TypeDefIndex: 13858
        private sealed class <Run>d__7`1 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040002D5
            Type#41085 <>2__current; // 0x040002D6
            Type#2976 target; // 0x040002D7
            Type#30761 <>4__this; // 0x040002D8
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700008E
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700008F
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000655
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000656
            private virtual System.Boolean MoveNext(); // 0x06000657
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000658
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000659
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600065A
        }
    }

    // Token: 0x020000EA | TypeDefIndex: 13861
    public class CoroutineAsyncBridge`1 : System.Runtime.CompilerServices.INotifyCompletion
    {
        Type#2039 result; // 0x040002D9
        Type#27433 continuation; // 0x040002DA
        Type#28949 <IsCompleted>k__BackingField; // 0x040002DB
        System.Boolean IsCompleted { get; set; } // 0x17000090
        public System.Boolean get_IsCompleted(); // 0x0600065B
        private System.Void set_IsCompleted(System.Boolean value); // 0x0600065C
        private System.Void .ctor(Type#2038 result); // 0x0600065D
        public static Type#7877 Start(Type#2038 awaitTarget); // 0x0600065E
        private System.Collections.IEnumerator Run(Type#2038 target); // 0x0600065F
        public virtual System.Void OnCompleted(System.Action continuation); // 0x06000660
        public Type#2038 GetResult(); // 0x06000661

        // Token: 0x020000EB | TypeDefIndex: 13860
        private sealed class <Run>d__8 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040002DC
            Type#41085 <>2__current; // 0x040002DD
            Type#2978 target; // 0x040002DE
            Type#7878 <>4__this; // 0x040002DF
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000091
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000092
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000662
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000663
            private virtual System.Boolean MoveNext(); // 0x06000664
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000665
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000666
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000667
        }
    }

    // Token: 0x020000EC | TypeDefIndex: 13862
    public static class CoroutineAsyncExtensions
    {
        public static UniRx.CoroutineAsyncBridge GetAwaiter(UnityEngine.Coroutine coroutine); // 0x06000668
    }

    // Token: 0x020000ED | TypeDefIndex: 13863
    public struct FrameInterval`1 : Type#13070
    {
        Type#38110 _interval; // 0x040002E0
        Type#2166 _value; // 0x040002E1
        Type#2165 Value { get; } // 0x17000093
        System.Int32 Interval { get; } // 0x17000094
        public System.Void .ctor(Type#2165 value, System.Int32 interval); // 0x06000669
        public Type#2165 get_Value(); // 0x0600066A
        public System.Int32 get_Interval(); // 0x0600066B
        public virtual System.Boolean Equals(Type#9720 other); // 0x0600066C
        public static System.Boolean op_Equality(Type#9720 first, Type#9720 second); // 0x0600066D
        public static System.Boolean op_Inequality(Type#9720 first, Type#9720 second); // 0x0600066E
        public virtual System.Boolean Equals(System.Object obj); // 0x0600066F
        public virtual System.Int32 GetHashCode(); // 0x06000670
        public virtual System.String ToString(); // 0x06000671
    }

    // Token: 0x020000EE | TypeDefIndex: 13864
    public class IntReactiveProperty : Type#21616
    {
        public System.Void .ctor(); // 0x06000672
        public System.Void .ctor(System.Int32 initialValue); // 0x06000673
    }

    // Token: 0x020000EF | TypeDefIndex: 13865
    public class LongReactiveProperty : Type#21621
    {
        public System.Void .ctor(); // 0x06000674
        public System.Void .ctor(System.Int64 initialValue); // 0x06000675
    }

    // Token: 0x020000F0 | TypeDefIndex: 13866
    public class ByteReactiveProperty : Type#21608
    {
        public System.Void .ctor(); // 0x06000676
        public System.Void .ctor(System.Byte initialValue); // 0x06000677
    }

    // Token: 0x020000F1 | TypeDefIndex: 13867
    public class FloatReactiveProperty : Type#21625
    {
        public System.Void .ctor(); // 0x06000678
        public System.Void .ctor(System.Single initialValue); // 0x06000679
    }

    // Token: 0x020000F2 | TypeDefIndex: 13868
    public class DoubleReactiveProperty : Type#21611
    {
        public System.Void .ctor(); // 0x0600067A
        public System.Void .ctor(System.Double initialValue); // 0x0600067B
    }

    // Token: 0x020000F3 | TypeDefIndex: 13869
    public class StringReactiveProperty : Type#21628
    {
        public System.Void .ctor(); // 0x0600067C
        public System.Void .ctor(System.String initialValue); // 0x0600067D
    }

    // Token: 0x020000F4 | TypeDefIndex: 13870
    public class BoolReactiveProperty : Type#21604
    {
        public System.Void .ctor(); // 0x0600067E
        public System.Void .ctor(System.Boolean initialValue); // 0x0600067F
    }

    // Token: 0x020000F5 | TypeDefIndex: 13871
    public class Vector2ReactiveProperty : Type#21634
    {
        Type#13010 EqualityComparer { get; } // 0x17000095
        public System.Void .ctor(); // 0x06000680
        public System.Void .ctor(UnityEngine.Vector2 initialValue); // 0x06000681
        protected virtual Type#13010 get_EqualityComparer(); // 0x06000682
    }

    // Token: 0x020000F6 | TypeDefIndex: 13872
    public class Vector3ReactiveProperty : Type#21636
    {
        Type#13014 EqualityComparer { get; } // 0x17000096
        public System.Void .ctor(); // 0x06000683
        public System.Void .ctor(UnityEngine.Vector3 initialValue); // 0x06000684
        protected virtual Type#13014 get_EqualityComparer(); // 0x06000685
    }

    // Token: 0x020000F7 | TypeDefIndex: 13873
    public class Vector4ReactiveProperty : Type#21637
    {
        Type#13018 EqualityComparer { get; } // 0x17000097
        public System.Void .ctor(); // 0x06000686
        public System.Void .ctor(UnityEngine.Vector4 initialValue); // 0x06000687
        protected virtual Type#13018 get_EqualityComparer(); // 0x06000688
    }

    // Token: 0x020000F8 | TypeDefIndex: 13874
    public class ColorReactiveProperty : Type#21609
    {
        Type#12986 EqualityComparer { get; } // 0x17000098
        public System.Void .ctor(); // 0x06000689
        public System.Void .ctor(UnityEngine.Color initialValue); // 0x0600068A
        protected virtual Type#12986 get_EqualityComparer(); // 0x0600068B
    }

    // Token: 0x020000F9 | TypeDefIndex: 13875
    public class RectReactiveProperty : Type#21624
    {
        Type#13000 EqualityComparer { get; } // 0x17000099
        public System.Void .ctor(); // 0x0600068C
        public System.Void .ctor(UnityEngine.Rect initialValue); // 0x0600068D
        protected virtual Type#13000 get_EqualityComparer(); // 0x0600068E
    }

    // Token: 0x020000FA | TypeDefIndex: 13876
    public class AnimationCurveReactiveProperty : Type#21603
    {
        public System.Void .ctor(); // 0x0600068F
        public System.Void .ctor(UnityEngine.AnimationCurve initialValue); // 0x06000690
    }

    // Token: 0x020000FB | TypeDefIndex: 13877
    public class BoundsReactiveProperty : Type#21607
    {
        Type#12980 EqualityComparer { get; } // 0x1700009A
        public System.Void .ctor(); // 0x06000691
        public System.Void .ctor(UnityEngine.Bounds initialValue); // 0x06000692
        protected virtual Type#12980 get_EqualityComparer(); // 0x06000693
    }

    // Token: 0x020000FC | TypeDefIndex: 13878
    public class QuaternionReactiveProperty : Type#21623
    {
        Type#12996 EqualityComparer { get; } // 0x1700009B
        public System.Void .ctor(); // 0x06000694
        public System.Void .ctor(UnityEngine.Quaternion initialValue); // 0x06000695
        protected virtual Type#12996 get_EqualityComparer(); // 0x06000696
    }

    // Token: 0x020000FD | TypeDefIndex: 13879
    public class InspectorDisplayAttribute : UnityEngine.PropertyAttribute
    {
        Type#45723 <FieldName>k__BackingField; // 0x040002E2
        Type#28949 <NotifyPropertyChanged>k__BackingField; // 0x040002E3
        System.String FieldName { get; set; } // 0x1700009C
        System.Boolean NotifyPropertyChanged { get; set; } // 0x1700009D
        public System.String get_FieldName(); // 0x06000697
        private System.Void set_FieldName(System.String value); // 0x06000698
        public System.Boolean get_NotifyPropertyChanged(); // 0x06000699
        private System.Void set_NotifyPropertyChanged(System.Boolean value); // 0x0600069A
        public System.Void .ctor(Type#45742 fieldName, Type#28971 notifyPropertyChanged); // 0x0600069B
    }

    // Token: 0x020000FE | TypeDefIndex: 13880
    public class MultilineReactivePropertyAttribute : UnityEngine.PropertyAttribute
    {
        Type#38101 <Lines>k__BackingField; // 0x040002E4
        System.Int32 Lines { get; set; } // 0x1700009E
        public System.Int32 get_Lines(); // 0x0600069C
        private System.Void set_Lines(System.Int32 value); // 0x0600069D
        public System.Void .ctor(); // 0x0600069E
        public System.Void .ctor(System.Int32 lines); // 0x0600069F
    }

    // Token: 0x020000FF | TypeDefIndex: 13881
    public class RangeReactivePropertyAttribute : UnityEngine.PropertyAttribute
    {
        Type#44806 <Min>k__BackingField; // 0x040002E5
        Type#44806 <Max>k__BackingField; // 0x040002E6
        System.Single Min { get; set; } // 0x1700009F
        System.Single Max { get; set; } // 0x170000A0
        public System.Single get_Min(); // 0x060006A0
        private System.Void set_Min(System.Single value); // 0x060006A1
        public System.Single get_Max(); // 0x060006A2
        private System.Void set_Max(System.Single value); // 0x060006A3
        public System.Void .ctor(System.Single min, System.Single max); // 0x060006A4
    }

    // Token: 0x02000100 | TypeDefIndex: 13888
    public sealed class MainThreadDispatcher : UnityEngine.MonoBehaviour
    {
        Type#54749 cullingMode; // 0x040002E7
        Type#46775 queueWorker; // 0x040002E8
        Type#6342 unhandledExceptionCallback; // 0x040002E9
        Type#40146 updateMicroCoroutine; // 0x040002EA
        Type#40146 fixedUpdateMicroCoroutine; // 0x040002EB
        Type#40146 endOfFrameMicroCoroutine; // 0x040002EC
        Type#39680 instance; // 0x040002ED
        Type#28954 initialized; // 0x040002EE
        Type#28954 isQuitting; // 0x040002EF
        Type#41089 mainThreadToken; // 0x040002F0
        Type#22336 update; // 0x040002F1
        Type#22336 lateUpdate; // 0x040002F2
        Type#22321 onApplicationFocus; // 0x040002F3
        Type#22321 onApplicationPause; // 0x040002F4
        Type#22336 onApplicationQuit; // 0x040002F5
        System.String InstanceName { get; } // 0x170000A1
        System.Boolean IsInitialized { get; } // 0x170000A2
        UniRx.MainThreadDispatcher Instance { get; } // 0x170000A3
        System.Boolean IsInMainThread { get; } // 0x170000A4
        public static System.Void Post(Type#6668 action, System.Object state); // 0x060006A5
        public static System.Void Send(Type#6668 action, System.Object state); // 0x060006A6
        public static System.Void UnsafeSend(System.Action action); // 0x060006A7
        public static System.Void UnsafeSend(Type#5886 action, Type#868 state); // 0x060006A8
        public static System.Void SendStartCoroutine(System.Collections.IEnumerator routine); // 0x060006A9
        public static System.Void StartUpdateMicroCoroutine(System.Collections.IEnumerator routine); // 0x060006AA
        public static System.Void StartFixedUpdateMicroCoroutine(System.Collections.IEnumerator routine); // 0x060006AB
        public static System.Void StartEndOfFrameMicroCoroutine(System.Collections.IEnumerator routine); // 0x060006AC
        public static UnityEngine.Coroutine StartCoroutine(System.Collections.IEnumerator routine); // 0x060006AD
        public static System.Void RegisterUnhandledExceptionCallback(Type#6341 exceptionCallback); // 0x060006AE
        public static System.String get_InstanceName(); // 0x060006AF
        public static System.Boolean get_IsInitialized(); // 0x060006B0
        private static UniRx.MainThreadDispatcher get_Instance(); // 0x060006B1
        public static System.Void Initialize(); // 0x060006B2
        public static System.Boolean get_IsInMainThread(); // 0x060006B3
        private System.Void Awake(); // 0x060006B4
        private System.Collections.IEnumerator RunUpdateMicroCoroutine(); // 0x060006B5
        private System.Collections.IEnumerator RunFixedUpdateMicroCoroutine(); // 0x060006B6
        private System.Collections.IEnumerator RunEndOfFrameMicroCoroutine(); // 0x060006B7
        private static System.Void DestroyDispatcher(UniRx.MainThreadDispatcher aDispatcher); // 0x060006B8
        public static System.Void CullAllExcessDispatchers(); // 0x060006B9
        private System.Void OnDestroy(); // 0x060006BA
        private System.Void Update(); // 0x060006BB
        public static Type#15182 UpdateAsObservable(); // 0x060006BC
        private System.Void LateUpdate(); // 0x060006BD
        public static Type#15182 LateUpdateAsObservable(); // 0x060006BE
        private System.Void OnApplicationFocus(System.Boolean focus); // 0x060006BF
        public static Type#15143 OnApplicationFocusAsObservable(); // 0x060006C0
        private System.Void OnApplicationPause(System.Boolean pause); // 0x060006C1
        public static Type#15143 OnApplicationPauseAsObservable(); // 0x060006C2
        private System.Void OnApplicationQuit(); // 0x060006C3
        public static Type#15182 OnApplicationQuitAsObservable(); // 0x060006C4
        public System.Void .ctor(); // 0x060006C5
        private static System.Void .cctor(); // 0x060006C6
        private System.Void <Awake>b__30_0(System.Exception ex); // 0x060006C7
        private System.Void <Awake>b__30_1(System.Exception ex); // 0x060006C8
        private System.Void <Awake>b__30_2(System.Exception ex); // 0x060006C9

        // Token: 0x02000101 | TypeDefIndex: 13882
        public enum CullingMode
        {
            Type#38121 value__; // 0x040002F6
            Type#54750 Disabled; // 0x040002F7
            Type#54750 Self; // 0x040002F8
            Type#54750 All; // 0x040002F9
        }

        // Token: 0x02000102 | TypeDefIndex: 13883
        private sealed class <>c
        {
            Type#54743 <>9; // 0x040002FA
            Type#6344 <>9__52_0; // 0x040002FB
            private static System.Void .cctor(); // 0x060006CA
            public System.Void .ctor(); // 0x060006CB
            internal System.Void <.ctor>b__52_0(System.Exception ex); // 0x060006CC
        }

        // Token: 0x02000103 | TypeDefIndex: 13884
        private sealed class <>c__DisplayClass6_0
        {
            Type#35727 routine; // 0x040002FC
            public System.Void .ctor(); // 0x060006CD
            internal System.Void <SendStartCoroutine>b__0(System.Object _); // 0x060006CE
        }

        // Token: 0x02000104 | TypeDefIndex: 13885
        private sealed class <RunEndOfFrameMicroCoroutine>d__33 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040002FD
            Type#41085 <>2__current; // 0x040002FE
            Type#39679 <>4__this; // 0x040002FF
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000A5
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000A6
            public System.Void .ctor(System.Int32 <>1__state); // 0x060006CF
            private virtual System.Void System.IDisposable.Dispose(); // 0x060006D0
            private virtual System.Boolean MoveNext(); // 0x060006D1
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060006D2
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060006D3
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060006D4
        }

        // Token: 0x02000105 | TypeDefIndex: 13886
        private sealed class <RunFixedUpdateMicroCoroutine>d__32 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000300
            Type#41085 <>2__current; // 0x04000301
            Type#39679 <>4__this; // 0x04000302
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000A7
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000A8
            public System.Void .ctor(System.Int32 <>1__state); // 0x060006D5
            private virtual System.Void System.IDisposable.Dispose(); // 0x060006D6
            private virtual System.Boolean MoveNext(); // 0x060006D7
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060006D8
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060006D9
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060006DA
        }

        // Token: 0x02000106 | TypeDefIndex: 13887
        private sealed class <RunUpdateMicroCoroutine>d__31 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000303
            Type#41085 <>2__current; // 0x04000304
            Type#39679 <>4__this; // 0x04000305
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000A9
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000AA
            public System.Void .ctor(System.Int32 <>1__state); // 0x060006DB
            private virtual System.Void System.IDisposable.Dispose(); // 0x060006DC
            private virtual System.Boolean MoveNext(); // 0x060006DD
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060006DE
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060006DF
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060006E0
        }
    }

    // Token: 0x02000107 | TypeDefIndex: 13889
    public enum FrameCountType
    {
        Type#38121 value__; // 0x04000306
        Type#33538 Update; // 0x04000307
        Type#33538 FixedUpdate; // 0x04000308
        Type#33538 EndOfFrame; // 0x04000309
    }

    // Token: 0x02000108 | TypeDefIndex: 13890
    public enum MainThreadDispatchType
    {
        Type#38121 value__; // 0x0400030A
        Type#39677 Update; // 0x0400030B
        Type#39677 FixedUpdate; // 0x0400030C
        Type#39677 EndOfFrame; // 0x0400030D
        Type#39677 GameObjectUpdate; // 0x0400030E
        Type#39677 LateUpdate; // 0x0400030F
    }

    // Token: 0x02000109 | TypeDefIndex: 13891
    public static class FrameCountTypeExtensions
    {
        public static UnityEngine.YieldInstruction GetYieldInstruction(UniRx.FrameCountType frameCountType); // 0x060006E1
    }

    // Token: 0x0200010A | TypeDefIndex: 13892
    internal interface ICustomYieldInstructionErrorHandler
    {
        System.Boolean HasError { get; } // 0x170000AB
        System.Exception Error { get; } // 0x170000AC
        System.Boolean IsReThrowOnError { get; } // 0x170000AD
        System.Boolean get_HasError(); // 0x060006E2
        System.Exception get_Error(); // 0x060006E3
        System.Boolean get_IsReThrowOnError(); // 0x060006E4
        System.Void ForceDisableRethrowOnError(); // 0x060006E5
        System.Void ForceEnableRethrowOnError(); // 0x060006E6
    }

    // Token: 0x0200010B | TypeDefIndex: 13894
    public class ObservableYieldInstruction`1 : Type#12587, System.Collections.IEnumerator, System.IDisposable, UniRx.ICustomYieldInstructionErrorHandler
    {
        Type#35654 subscription; // 0x04000310
        Type#29414 cancel; // 0x04000311
        Type#28949 reThrowOnError; // 0x04000312
        Type#2470 current; // 0x04000313
        Type#2470 result; // 0x04000314
        Type#28949 moveNext; // 0x04000315
        Type#28949 hasResult; // 0x04000316
        Type#32785 error; // 0x04000317
        System.Boolean HasError { get; } // 0x170000AE
        System.Boolean HasResult { get; } // 0x170000AF
        System.Boolean IsCanceled { get; } // 0x170000B0
        System.Boolean IsDone { get; } // 0x170000B1
        Type#2469 Result { get; } // 0x170000B2
        Type#2469 System.Collections.Generic.IEnumerator<T>.Current { get; } // 0x170000B3
        System.Object System.Collections.IEnumerator.Current { get; } // 0x170000B4
        System.Exception Error { get; } // 0x170000B5
        System.Boolean UniRx.ICustomYieldInstructionErrorHandler.IsReThrowOnError { get; } // 0x170000B6
        public System.Void .ctor(Type#14576 source, System.Boolean reThrowOnError, System.Threading.CancellationToken cancel); // 0x060006E7
        public virtual System.Boolean get_HasError(); // 0x060006E8
        public System.Boolean get_HasResult(); // 0x060006E9
        public System.Boolean get_IsCanceled(); // 0x060006EA
        public System.Boolean get_IsDone(); // 0x060006EB
        public Type#2469 get_Result(); // 0x060006EC
        private virtual Type#2469 System.Collections.Generic.IEnumerator<T>.get_Current(); // 0x060006ED
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060006EE
        public virtual System.Exception get_Error(); // 0x060006EF
        private virtual System.Boolean System.Collections.IEnumerator.MoveNext(); // 0x060006F0
        private virtual System.Boolean UniRx.ICustomYieldInstructionErrorHandler.get_IsReThrowOnError(); // 0x060006F1
        private virtual System.Void UniRx.ICustomYieldInstructionErrorHandler.ForceDisableRethrowOnError(); // 0x060006F2
        private virtual System.Void UniRx.ICustomYieldInstructionErrorHandler.ForceEnableRethrowOnError(); // 0x060006F3
        public virtual System.Void Dispose(); // 0x060006F4
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060006F5

        // Token: 0x0200010C | TypeDefIndex: 13893
        private class ToYieldInstruction : Type#15433
        {
            Type#19331 parent; // 0x04000318
            public System.Void .ctor(Type#19330 parent); // 0x060006F6
            public virtual System.Void OnNext(Type#3270 value); // 0x060006F7
            public virtual System.Void OnError(System.Exception error); // 0x060006F8
            public virtual System.Void OnCompleted(); // 0x060006F9
        }
    }

    // Token: 0x0200010D | TypeDefIndex: 13918
    public static class ObservableWWW
    {
        public static Type#15178 Get(System.String url, Type#8501 headers, Type#15899 progress); // 0x060006FA
        public static Type#15135 GetAndGetBytes(System.String url, Type#8501 headers, Type#15899 progress); // 0x060006FB
        public static Type#15188 GetWWW(System.String url, Type#8501 headers, Type#15899 progress); // 0x060006FC
        public static Type#15178 Post(System.String url, Type#25965 postData, Type#15899 progress); // 0x060006FD
        public static Type#15178 Post(System.String url, Type#25965 postData, Type#8491 headers, Type#15899 progress); // 0x060006FE
        public static Type#15178 Post(System.String url, UnityEngine.WWWForm content, Type#15899 progress); // 0x060006FF
        public static Type#15178 Post(System.String url, UnityEngine.WWWForm content, Type#8491 headers, Type#15899 progress); // 0x06000700
        public static Type#15135 PostAndGetBytes(System.String url, Type#25965 postData, Type#15899 progress); // 0x06000701
        public static Type#15135 PostAndGetBytes(System.String url, Type#25965 postData, Type#8491 headers, Type#15899 progress); // 0x06000702
        public static Type#15135 PostAndGetBytes(System.String url, UnityEngine.WWWForm content, Type#15899 progress); // 0x06000703
        public static Type#15135 PostAndGetBytes(System.String url, UnityEngine.WWWForm content, Type#8491 headers, Type#15899 progress); // 0x06000704
        public static Type#15188 PostWWW(System.String url, Type#25965 postData, Type#15899 progress); // 0x06000705
        public static Type#15188 PostWWW(System.String url, Type#25965 postData, Type#8491 headers, Type#15899 progress); // 0x06000706
        public static Type#15188 PostWWW(System.String url, UnityEngine.WWWForm content, Type#15899 progress); // 0x06000707
        public static Type#15188 PostWWW(System.String url, UnityEngine.WWWForm content, Type#8491 headers, Type#15899 progress); // 0x06000708
        public static Type#15138 LoadFromCacheOrDownload(System.String url, System.Int32 version, Type#15899 progress); // 0x06000709
        public static Type#15138 LoadFromCacheOrDownload(System.String url, System.Int32 version, System.UInt32 crc, Type#15899 progress); // 0x0600070A
        public static Type#15138 LoadFromCacheOrDownload(System.String url, UnityEngine.Hash128 hash128, Type#15899 progress); // 0x0600070B
        public static Type#15138 LoadFromCacheOrDownload(System.String url, UnityEngine.Hash128 hash128, System.UInt32 crc, Type#15899 progress); // 0x0600070C
        private static Type#8491 MergeHash(Type#8491 wwwFormHeaders, Type#8491 externalHeaders); // 0x0600070D
        private static System.Collections.IEnumerator Fetch(UnityEngine.WWW www, Type#15710 observer, Type#15897 reportProgress, System.Threading.CancellationToken cancel); // 0x0600070E
        private static System.Collections.IEnumerator FetchText(UnityEngine.WWW www, Type#15704 observer, Type#15897 reportProgress, System.Threading.CancellationToken cancel); // 0x0600070F
        private static System.Collections.IEnumerator FetchBytes(UnityEngine.WWW www, Type#15685 observer, Type#15897 reportProgress, System.Threading.CancellationToken cancel); // 0x06000710
        private static System.Collections.IEnumerator FetchAssetBundle(UnityEngine.WWW www, Type#15688 observer, Type#15897 reportProgress, System.Threading.CancellationToken cancel); // 0x06000711

        // Token: 0x0200010E | TypeDefIndex: 13895
        private sealed class <>c__DisplayClass0_0
        {
            Type#45727 url; // 0x04000319
            Type#8493 headers; // 0x0400031A
            Type#15898 progress; // 0x0400031B
            public System.Void .ctor(); // 0x06000712
            internal System.Collections.IEnumerator <Get>b__0(Type#15704 observer, System.Threading.CancellationToken cancellation); // 0x06000713
        }

        // Token: 0x0200010F | TypeDefIndex: 13896
        private sealed class <>c__DisplayClass10_0
        {
            Type#45727 url; // 0x0400031C
            Type#49396 content; // 0x0400031D
            Type#8493 contentHeaders; // 0x0400031E
            Type#8493 headers; // 0x0400031F
            Type#15898 progress; // 0x04000320
            public System.Void .ctor(); // 0x06000714
            internal System.Collections.IEnumerator <PostAndGetBytes>b__0(Type#15685 observer, System.Threading.CancellationToken cancellation); // 0x06000715
        }

        // Token: 0x02000110 | TypeDefIndex: 13897
        private sealed class <>c__DisplayClass11_0
        {
            Type#45727 url; // 0x04000321
            Type#25970 postData; // 0x04000322
            Type#15898 progress; // 0x04000323
            public System.Void .ctor(); // 0x06000716
            internal System.Collections.IEnumerator <PostWWW>b__0(Type#15710 observer, System.Threading.CancellationToken cancellation); // 0x06000717
        }

        // Token: 0x02000111 | TypeDefIndex: 13898
        private sealed class <>c__DisplayClass12_0
        {
            Type#45727 url; // 0x04000324
            Type#25970 postData; // 0x04000325
            Type#8493 headers; // 0x04000326
            Type#15898 progress; // 0x04000327
            public System.Void .ctor(); // 0x06000718
            internal System.Collections.IEnumerator <PostWWW>b__0(Type#15710 observer, System.Threading.CancellationToken cancellation); // 0x06000719
        }

        // Token: 0x02000112 | TypeDefIndex: 13899
        private sealed class <>c__DisplayClass13_0
        {
            Type#45727 url; // 0x04000328
            Type#49396 content; // 0x04000329
            Type#15898 progress; // 0x0400032A
            public System.Void .ctor(); // 0x0600071A
            internal System.Collections.IEnumerator <PostWWW>b__0(Type#15710 observer, System.Threading.CancellationToken cancellation); // 0x0600071B
        }

        // Token: 0x02000113 | TypeDefIndex: 13900
        private sealed class <>c__DisplayClass14_0
        {
            Type#45727 url; // 0x0400032B
            Type#49396 content; // 0x0400032C
            Type#8493 contentHeaders; // 0x0400032D
            Type#8493 headers; // 0x0400032E
            Type#15898 progress; // 0x0400032F
            public System.Void .ctor(); // 0x0600071C
            internal System.Collections.IEnumerator <PostWWW>b__0(Type#15710 observer, System.Threading.CancellationToken cancellation); // 0x0600071D
        }

        // Token: 0x02000114 | TypeDefIndex: 13901
        private sealed class <>c__DisplayClass15_0
        {
            Type#45727 url; // 0x04000330
            Type#38105 version; // 0x04000331
            Type#15898 progress; // 0x04000332
            public System.Void .ctor(); // 0x0600071E
            internal System.Collections.IEnumerator <LoadFromCacheOrDownload>b__0(Type#15688 observer, System.Threading.CancellationToken cancellation); // 0x0600071F
        }

        // Token: 0x02000115 | TypeDefIndex: 13902
        private sealed class <>c__DisplayClass16_0
        {
            Type#45727 url; // 0x04000333
            Type#38105 version; // 0x04000334
            Type#48197 crc; // 0x04000335
            Type#15898 progress; // 0x04000336
            public System.Void .ctor(); // 0x06000720
            internal System.Collections.IEnumerator <LoadFromCacheOrDownload>b__0(Type#15688 observer, System.Threading.CancellationToken cancellation); // 0x06000721
        }

        // Token: 0x02000116 | TypeDefIndex: 13903
        private sealed class <>c__DisplayClass17_0
        {
            Type#45727 url; // 0x04000337
            Type#34650 hash128; // 0x04000338
            Type#15898 progress; // 0x04000339
            public System.Void .ctor(); // 0x06000722
            internal System.Collections.IEnumerator <LoadFromCacheOrDownload>b__0(Type#15688 observer, System.Threading.CancellationToken cancellation); // 0x06000723
        }

        // Token: 0x02000117 | TypeDefIndex: 13904
        private sealed class <>c__DisplayClass18_0
        {
            Type#45727 url; // 0x0400033A
            Type#34650 hash128; // 0x0400033B
            Type#48197 crc; // 0x0400033C
            Type#15898 progress; // 0x0400033D
            public System.Void .ctor(); // 0x06000724
            internal System.Collections.IEnumerator <LoadFromCacheOrDownload>b__0(Type#15688 observer, System.Threading.CancellationToken cancellation); // 0x06000725
        }

        // Token: 0x02000118 | TypeDefIndex: 13905
        private sealed class <>c__DisplayClass1_0
        {
            Type#45727 url; // 0x0400033E
            Type#8493 headers; // 0x0400033F
            Type#15898 progress; // 0x04000340
            public System.Void .ctor(); // 0x06000726
            internal System.Collections.IEnumerator <GetAndGetBytes>b__0(Type#15685 observer, System.Threading.CancellationToken cancellation); // 0x06000727
        }

        // Token: 0x02000119 | TypeDefIndex: 13906
        private sealed class <>c__DisplayClass2_0
        {
            Type#45727 url; // 0x04000341
            Type#8493 headers; // 0x04000342
            Type#15898 progress; // 0x04000343
            public System.Void .ctor(); // 0x06000728
            internal System.Collections.IEnumerator <GetWWW>b__0(Type#15710 observer, System.Threading.CancellationToken cancellation); // 0x06000729
        }

        // Token: 0x0200011A | TypeDefIndex: 13907
        private sealed class <>c__DisplayClass3_0
        {
            Type#45727 url; // 0x04000344
            Type#25970 postData; // 0x04000345
            Type#15898 progress; // 0x04000346
            public System.Void .ctor(); // 0x0600072A
            internal System.Collections.IEnumerator <Post>b__0(Type#15704 observer, System.Threading.CancellationToken cancellation); // 0x0600072B
        }

        // Token: 0x0200011B | TypeDefIndex: 13908
        private sealed class <>c__DisplayClass4_0
        {
            Type#45727 url; // 0x04000347
            Type#25970 postData; // 0x04000348
            Type#8493 headers; // 0x04000349
            Type#15898 progress; // 0x0400034A
            public System.Void .ctor(); // 0x0600072C
            internal System.Collections.IEnumerator <Post>b__0(Type#15704 observer, System.Threading.CancellationToken cancellation); // 0x0600072D
        }

        // Token: 0x0200011C | TypeDefIndex: 13909
        private sealed class <>c__DisplayClass5_0
        {
            Type#45727 url; // 0x0400034B
            Type#49396 content; // 0x0400034C
            Type#15898 progress; // 0x0400034D
            public System.Void .ctor(); // 0x0600072E
            internal System.Collections.IEnumerator <Post>b__0(Type#15704 observer, System.Threading.CancellationToken cancellation); // 0x0600072F
        }

        // Token: 0x0200011D | TypeDefIndex: 13910
        private sealed class <>c__DisplayClass6_0
        {
            Type#45727 url; // 0x0400034E
            Type#49396 content; // 0x0400034F
            Type#8493 contentHeaders; // 0x04000350
            Type#8493 headers; // 0x04000351
            Type#15898 progress; // 0x04000352
            public System.Void .ctor(); // 0x06000730
            internal System.Collections.IEnumerator <Post>b__0(Type#15704 observer, System.Threading.CancellationToken cancellation); // 0x06000731
        }

        // Token: 0x0200011E | TypeDefIndex: 13911
        private sealed class <>c__DisplayClass7_0
        {
            Type#45727 url; // 0x04000353
            Type#25970 postData; // 0x04000354
            Type#15898 progress; // 0x04000355
            public System.Void .ctor(); // 0x06000732
            internal System.Collections.IEnumerator <PostAndGetBytes>b__0(Type#15685 observer, System.Threading.CancellationToken cancellation); // 0x06000733
        }

        // Token: 0x0200011F | TypeDefIndex: 13912
        private sealed class <>c__DisplayClass8_0
        {
            Type#45727 url; // 0x04000356
            Type#25970 postData; // 0x04000357
            Type#8493 headers; // 0x04000358
            Type#15898 progress; // 0x04000359
            public System.Void .ctor(); // 0x06000734
            internal System.Collections.IEnumerator <PostAndGetBytes>b__0(Type#15685 observer, System.Threading.CancellationToken cancellation); // 0x06000735
        }

        // Token: 0x02000120 | TypeDefIndex: 13913
        private sealed class <>c__DisplayClass9_0
        {
            Type#45727 url; // 0x0400035A
            Type#49396 content; // 0x0400035B
            Type#15898 progress; // 0x0400035C
            public System.Void .ctor(); // 0x06000736
            internal System.Collections.IEnumerator <PostAndGetBytes>b__0(Type#15685 observer, System.Threading.CancellationToken cancellation); // 0x06000737
        }

        // Token: 0x02000121 | TypeDefIndex: 13914
        private sealed class <Fetch>d__20 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400035D
            Type#41085 <>2__current; // 0x0400035E
            Type#49393 www; // 0x0400035F
            Type#15898 reportProgress; // 0x04000360
            Type#15711 observer; // 0x04000361
            Type#29413 cancel; // 0x04000362
            Type#49392 <>7__wrap1; // 0x04000363
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000B7
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000B8
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000738
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000739
            private virtual System.Boolean MoveNext(); // 0x0600073A
            private System.Void <>m__Finally1(); // 0x0600073B
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600073C
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600073D
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600073E
        }

        // Token: 0x02000122 | TypeDefIndex: 13915
        private sealed class <FetchAssetBundle>d__23 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000364
            Type#41085 <>2__current; // 0x04000365
            Type#49393 www; // 0x04000366
            Type#15898 reportProgress; // 0x04000367
            Type#15689 observer; // 0x04000368
            Type#29413 cancel; // 0x04000369
            Type#49392 <>7__wrap1; // 0x0400036A
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000B9
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000BA
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600073F
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000740
            private virtual System.Boolean MoveNext(); // 0x06000741
            private System.Void <>m__Finally1(); // 0x06000742
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000743
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000744
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000745
        }

        // Token: 0x02000123 | TypeDefIndex: 13916
        private sealed class <FetchBytes>d__22 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400036B
            Type#41085 <>2__current; // 0x0400036C
            Type#49393 www; // 0x0400036D
            Type#15898 reportProgress; // 0x0400036E
            Type#15686 observer; // 0x0400036F
            Type#29413 cancel; // 0x04000370
            Type#49392 <>7__wrap1; // 0x04000371
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000BB
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000BC
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000746
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000747
            private virtual System.Boolean MoveNext(); // 0x06000748
            private System.Void <>m__Finally1(); // 0x06000749
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600074A
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600074B
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600074C
        }

        // Token: 0x02000124 | TypeDefIndex: 13917
        private sealed class <FetchText>d__21 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000372
            Type#41085 <>2__current; // 0x04000373
            Type#49393 www; // 0x04000374
            Type#15898 reportProgress; // 0x04000375
            Type#15705 observer; // 0x04000376
            Type#29413 cancel; // 0x04000377
            Type#49392 <>7__wrap1; // 0x04000378
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000BD
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000BE
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600074D
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600074E
            private virtual System.Boolean MoveNext(); // 0x0600074F
            private System.Void <>m__Finally1(); // 0x06000750
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000751
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000752
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000753
        }
    }

    // Token: 0x02000125 | TypeDefIndex: 13919
    public class WWWErrorException : System.Exception
    {
        Type#45723 <RawErrorMessage>k__BackingField; // 0x04000379
        Type#28949 <HasResponse>k__BackingField; // 0x0400037A
        Type#45723 <Text>k__BackingField; // 0x0400037B
        Type#34923 <StatusCode>k__BackingField; // 0x0400037C
        Type#8492 <ResponseHeaders>k__BackingField; // 0x0400037D
        Type#49392 <WWW>k__BackingField; // 0x0400037E
        System.String RawErrorMessage { get; set; } // 0x170000BF
        System.Boolean HasResponse { get; set; } // 0x170000C0
        System.String Text { get; set; } // 0x170000C1
        System.Net.HttpStatusCode StatusCode { get; set; } // 0x170000C2
        Type#8491 ResponseHeaders { get; set; } // 0x170000C3
        UnityEngine.WWW WWW { get; set; } // 0x170000C4
        public System.String get_RawErrorMessage(); // 0x06000754
        private System.Void set_RawErrorMessage(System.String value); // 0x06000755
        public System.Boolean get_HasResponse(); // 0x06000756
        private System.Void set_HasResponse(System.Boolean value); // 0x06000757
        public System.String get_Text(); // 0x06000758
        private System.Void set_Text(System.String value); // 0x06000759
        public System.Net.HttpStatusCode get_StatusCode(); // 0x0600075A
        private System.Void set_StatusCode(System.Net.HttpStatusCode value); // 0x0600075B
        public Type#8491 get_ResponseHeaders(); // 0x0600075C
        private System.Void set_ResponseHeaders(Type#8491 value); // 0x0600075D
        public UnityEngine.WWW get_WWW(); // 0x0600075E
        private System.Void set_WWW(UnityEngine.WWW value); // 0x0600075F
        public System.Void .ctor(UnityEngine.WWW www, System.String text); // 0x06000760
        public virtual System.String ToString(); // 0x06000761
    }

    // Token: 0x02000126 | TypeDefIndex: 13925
    public static class ObserveExtensions
    {
        public static Type#14787 ObserveEveryValueChanged(Type#1362 source, Type#10059 propertySelector, Type#33537 frameCountType, Type#28971 fastDestroyCheck); // 0x06000762
        public static Type#14786 ObserveEveryValueChanged(Type#1361 source, Type#10058 propertySelector, UniRx.FrameCountType frameCountType, Type#12954 comparer); // 0x06000763
        public static Type#14788 ObserveEveryValueChanged(Type#1363 source, Type#10060 propertySelector, UniRx.FrameCountType frameCountType, Type#12955 comparer, System.Boolean fastDestroyCheck); // 0x06000764
        private static System.Collections.IEnumerator EmptyEnumerator(); // 0x06000765
        private static System.Collections.IEnumerator PublishPocoValueChanged(System.WeakReference sourceReference, Type#4013 firstValue, Type#10061 propertySelector, Type#12956 comparer, Type#15541 observer, System.Threading.CancellationToken cancellationToken); // 0x06000766
        private static System.Collections.IEnumerator PublishUnityObjectValueChanged(UnityEngine.Object unityObject, Type#4014 firstValue, Type#10062 propertySelector, Type#12957 comparer, Type#15542 observer, System.Threading.CancellationToken cancellationToken, System.Boolean fastDestroyCheck); // 0x06000767
        private static UniRx.Triggers.ObservableDestroyTrigger GetOrAddDestroyTrigger(UnityEngine.GameObject go); // 0x06000768

        // Token: 0x02000127 | TypeDefIndex: 13920
        private sealed class <>c__DisplayClass2_0`2
        {
            Type#41102 unityObject; // 0x0400037F
            Type#10188 propertySelector; // 0x04000380
            Type#12967 comparer; // 0x04000381
            Type#28953 fastDestroyCheck; // 0x04000382
            public System.Void .ctor(); // 0x06000769
            internal System.Collections.IEnumerator <ObserveEveryValueChanged>b__0(Type#15564 observer, System.Threading.CancellationToken cancellationToken); // 0x0600076A
        }

        // Token: 0x02000128 | TypeDefIndex: 13921
        private sealed class <>c__DisplayClass2_1`2
        {
            Type#49464 reference; // 0x04000383
            Type#5798 CS$<>8__locals1; // 0x04000384
            public System.Void .ctor(); // 0x0600076B
            internal System.Collections.IEnumerator <ObserveEveryValueChanged>b__1(Type#15565 observer, System.Threading.CancellationToken cancellationToken); // 0x0600076C
        }

        // Token: 0x02000129 | TypeDefIndex: 13922
        private sealed class <EmptyEnumerator>d__3 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000385
            Type#41085 <>2__current; // 0x04000386
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000C5
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000C6
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600076D
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600076E
            private virtual System.Boolean MoveNext(); // 0x0600076F
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000770
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000771
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000772
        }

        // Token: 0x0200012A | TypeDefIndex: 13923
        private sealed class <PublishPocoValueChanged>d__4`2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000387
            Type#41085 <>2__current; // 0x04000388
            Type#4471 firstValue; // 0x04000389
            Type#49464 sourceReference; // 0x0400038A
            Type#10189 propertySelector; // 0x0400038B
            Type#15566 observer; // 0x0400038C
            Type#12968 comparer; // 0x0400038D
            Type#29413 cancellationToken; // 0x0400038E
            Type#4470 <prevValue>5__2; // 0x0400038F
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000C7
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000C8
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000773
            private virtual System.Void System.IDisposable.Dispose(); // 0x06000774
            private virtual System.Boolean MoveNext(); // 0x06000775
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000776
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000777
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000778
        }

        // Token: 0x0200012B | TypeDefIndex: 13924
        private sealed class <PublishUnityObjectValueChanged>d__5`2 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000390
            Type#41085 <>2__current; // 0x04000391
            Type#4474 firstValue; // 0x04000392
            Type#41102 unityObject; // 0x04000393
            Type#28953 fastDestroyCheck; // 0x04000394
            Type#10190 propertySelector; // 0x04000395
            Type#15567 observer; // 0x04000396
            Type#12969 comparer; // 0x04000397
            Type#29413 cancellationToken; // 0x04000398
            Type#4473 <prevValue>5__2; // 0x04000399
            Type#3275 <source>5__3; // 0x0400039A
            Type#41262 <destroyTrigger>5__4; // 0x0400039B
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170000C9
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170000CA
            public System.Void .ctor(System.Int32 <>1__state); // 0x06000779
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600077A
            private virtual System.Boolean MoveNext(); // 0x0600077B
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600077C
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600077D
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600077E
        }
    }

    // Token: 0x0200012C | TypeDefIndex: 13926
    public struct CollectionAddEvent`1 : Type#13060
    {
        Type#38101 <Index>k__BackingField; // 0x0400039C
        Type#1987 <Value>k__BackingField; // 0x0400039D
        System.Int32 Index { get; set; } // 0x170000CB
        Type#1986 Value { get; set; } // 0x170000CC
        public System.Int32 get_Index(); // 0x0600077F
        private System.Void set_Index(System.Int32 value); // 0x06000780
        public Type#1986 get_Value(); // 0x06000781
        private System.Void set_Value(Type#1986 value); // 0x06000782
        public System.Void .ctor(System.Int32 index, Type#1986 value); // 0x06000783
        public virtual System.String ToString(); // 0x06000784
        public virtual System.Int32 GetHashCode(); // 0x06000785
        public virtual System.Boolean Equals(Type#7600 other); // 0x06000786
    }

    // Token: 0x0200012D | TypeDefIndex: 13927
    public struct CollectionRemoveEvent`1 : Type#13062
    {
        Type#38101 <Index>k__BackingField; // 0x0400039E
        Type#1997 <Value>k__BackingField; // 0x0400039F
        System.Int32 Index { get; set; } // 0x170000CD
        Type#1996 Value { get; set; } // 0x170000CE
        public System.Int32 get_Index(); // 0x06000787
        private System.Void set_Index(System.Int32 value); // 0x06000788
        public Type#1996 get_Value(); // 0x06000789
        private System.Void set_Value(Type#1996 value); // 0x0600078A
        public System.Void .ctor(System.Int32 index, Type#1996 value); // 0x0600078B
        public virtual System.String ToString(); // 0x0600078C
        public virtual System.Int32 GetHashCode(); // 0x0600078D
        public virtual System.Boolean Equals(Type#7625 other); // 0x0600078E
    }

    // Token: 0x0200012E | TypeDefIndex: 13928
    public struct CollectionMoveEvent`1 : Type#13061
    {
        Type#38101 <OldIndex>k__BackingField; // 0x040003A0
        Type#38101 <NewIndex>k__BackingField; // 0x040003A1
        Type#1994 <Value>k__BackingField; // 0x040003A2
        System.Int32 OldIndex { get; set; } // 0x170000CF
        System.Int32 NewIndex { get; set; } // 0x170000D0
        Type#1993 Value { get; set; } // 0x170000D1
        public System.Int32 get_OldIndex(); // 0x0600078F
        private System.Void set_OldIndex(System.Int32 value); // 0x06000790
        public System.Int32 get_NewIndex(); // 0x06000791
        private System.Void set_NewIndex(System.Int32 value); // 0x06000792
        public Type#1993 get_Value(); // 0x06000793
        private System.Void set_Value(Type#1993 value); // 0x06000794
        public System.Void .ctor(System.Int32 oldIndex, System.Int32 newIndex, Type#1993 value); // 0x06000795
        public virtual System.String ToString(); // 0x06000796
        public virtual System.Int32 GetHashCode(); // 0x06000797
        public virtual System.Boolean Equals(Type#7620 other); // 0x06000798
    }

    // Token: 0x0200012F | TypeDefIndex: 13929
    public struct CollectionReplaceEvent`1 : Type#13063
    {
        Type#38101 <Index>k__BackingField; // 0x040003A3
        Type#1999 <OldValue>k__BackingField; // 0x040003A4
        Type#1999 <NewValue>k__BackingField; // 0x040003A5
        System.Int32 Index { get; set; } // 0x170000D2
        Type#1998 OldValue { get; set; } // 0x170000D3
        Type#1998 NewValue { get; set; } // 0x170000D4
        public System.Int32 get_Index(); // 0x06000799
        private System.Void set_Index(System.Int32 value); // 0x0600079A
        public Type#1998 get_OldValue(); // 0x0600079B
        private System.Void set_OldValue(Type#1998 value); // 0x0600079C
        public Type#1998 get_NewValue(); // 0x0600079D
        private System.Void set_NewValue(Type#1998 value); // 0x0600079E
        public System.Void .ctor(System.Int32 index, Type#1998 oldValue, Type#1998 newValue); // 0x0600079F
        public virtual System.String ToString(); // 0x060007A0
        public virtual System.Int32 GetHashCode(); // 0x060007A1
        public virtual System.Boolean Equals(Type#7630 other); // 0x060007A2
    }

    // Token: 0x02000130 | TypeDefIndex: 13930
    public interface IReadOnlyReactiveCollection`1 : Type#11994, System.Collections.IEnumerable
    {
        System.Int32 Count { get; } // 0x170000D5
        Type#2313 Item { get; } // 0x170000D6
        System.Int32 get_Count(); // 0x060007A3
        Type#2313 get_Item(System.Int32 index); // 0x060007A4
        Type#15047 ObserveAdd(); // 0x060007A5
        Type#15166 ObserveCountChanged(Type#28971 notifyCurrentCount); // 0x060007A6
        Type#15049 ObserveMove(); // 0x060007A7
        Type#15051 ObserveRemove(); // 0x060007A8
        Type#15053 ObserveReplace(); // 0x060007A9
        Type#15182 ObserveReset(); // 0x060007AA
    }

    // Token: 0x02000131 | TypeDefIndex: 13931
    public interface IReactiveCollection`1 : Type#13607, Type#11237, Type#11990, System.Collections.IEnumerable, Type#16408
    {
        System.Int32 Count { get; } // 0x170000D7
        Type#2306 Item { get; set; } // 0x170000D8
        System.Int32 get_Count(); // 0x060007AB
        Type#2306 get_Item(System.Int32 index); // 0x060007AC
        System.Void set_Item(System.Int32 index, Type#2306 value); // 0x060007AD
        System.Void Move(System.Int32 oldIndex, System.Int32 newIndex); // 0x060007AE
    }

    // Token: 0x02000132 | TypeDefIndex: 13932
    public class ReactiveCollection`1 : Type#7637, Type#16058, Type#13615, Type#11250, Type#12023, System.Collections.IEnumerable, Type#16409, System.IDisposable
    {
        Type#28964 isDisposed; // 0x040003A6
        Type#22331 countChanged; // 0x040003A7
        Type#22337 collectionReset; // 0x040003A8
        Type#22309 collectionAdd; // 0x040003A9
        Type#22310 collectionMove; // 0x040003AA
        Type#22311 collectionRemove; // 0x040003AB
        Type#22312 collectionReplace; // 0x040003AC
        Type#28949 disposedValue; // 0x040003AD
        public System.Void .ctor(); // 0x060007AF
        public System.Void .ctor(Type#12023 collection); // 0x060007B0
        public System.Void .ctor(Type#17516 list); // 0x060007B1
        protected virtual System.Void ClearItems(); // 0x060007B2
        protected virtual System.Void InsertItem(System.Int32 index, Type#2519 item); // 0x060007B3
        public virtual System.Void Move(System.Int32 oldIndex, System.Int32 newIndex); // 0x060007B4
        protected virtual System.Void MoveItem(System.Int32 oldIndex, System.Int32 newIndex); // 0x060007B5
        protected virtual System.Void RemoveItem(System.Int32 index); // 0x060007B6
        protected virtual System.Void SetItem(System.Int32 index, Type#2519 item); // 0x060007B7
        public virtual Type#15166 ObserveCountChanged(Type#28971 notifyCurrentCount); // 0x060007B8
        public virtual Type#15182 ObserveReset(); // 0x060007B9
        public virtual Type#15048 ObserveAdd(); // 0x060007BA
        public virtual Type#15050 ObserveMove(); // 0x060007BB
        public virtual Type#15052 ObserveRemove(); // 0x060007BC
        public virtual Type#15054 ObserveReplace(); // 0x060007BD
        private System.Void DisposeSubject(Type#24331 subject); // 0x060007BE
        protected virtual System.Void Dispose(System.Boolean disposing); // 0x060007BF
        public virtual System.Void Dispose(); // 0x060007C0
        private System.Int32 <ObserveCountChanged>b__11_0(); // 0x060007C1
    }

    // Token: 0x02000133 | TypeDefIndex: 13933
    public static class ReactiveCollectionExtensions
    {
        public static Type#21577 ToReactiveCollection(Type#11947 source); // 0x060007C2
    }

    // Token: 0x02000134 | TypeDefIndex: 13934
    public interface IReactiveCommand`1 : Type#14559
    {
        Type#16426 CanExecute { get; } // 0x170000D9
        Type#16426 get_CanExecute(); // 0x060007C3
        System.Boolean Execute(Type#2307 parameter); // 0x060007C4
    }

    // Token: 0x02000135 | TypeDefIndex: 13935
    public interface IAsyncReactiveCommand`1
    {
        Type#16426 CanExecute { get; } // 0x170000DA
        Type#16426 get_CanExecute(); // 0x060007C5
        System.IDisposable Execute(Type#2228 parameter); // 0x060007C6
        System.IDisposable Subscribe(Type#10093 asyncAction); // 0x060007C7
    }

    // Token: 0x02000136 | TypeDefIndex: 13936
    public class ReactiveCommand : Type#21595
    {
        public System.Void .ctor(); // 0x060007C8
        public System.Void .ctor(Type#15143 canExecuteSource, Type#28971 initialValue); // 0x060007C9
        public System.Boolean Execute(); // 0x060007CA
        public System.Void ForceExecute(); // 0x060007CB
    }

    // Token: 0x02000137 | TypeDefIndex: 13938
    public class ReactiveCommand`1 : Type#16061, Type#14586, System.IDisposable
    {
        Type#22305 trigger; // 0x040003AE
        Type#35654 canExecuteSubscription; // 0x040003AF
        Type#21605 canExecute; // 0x040003B0
        Type#28949 <IsDisposed>k__BackingField; // 0x040003B1
        Type#16426 CanExecute { get; } // 0x170000DB
        System.Boolean IsDisposed { get; set; } // 0x170000DC
        public virtual Type#16426 get_CanExecute(); // 0x060007CC
        public System.Boolean get_IsDisposed(); // 0x060007CD
        private System.Void set_IsDisposed(System.Boolean value); // 0x060007CE
        public System.Void .ctor(); // 0x060007CF
        public System.Void .ctor(Type#15143 canExecuteSource, Type#28971 initialValue); // 0x060007D0
        public virtual System.Boolean Execute(Type#2520 parameter); // 0x060007D1
        public System.Void ForceExecute(Type#2520 parameter); // 0x060007D2
        public virtual System.IDisposable Subscribe(Type#15306 observer); // 0x060007D3
        public virtual System.Void Dispose(); // 0x060007D4

        // Token: 0x02000138 | TypeDefIndex: 13937
        private sealed class <>c
        {
            Type#5736 <>9; // 0x040003B2
            Type#6962 <>9__10_0; // 0x040003B3
            private static System.Void .cctor(); // 0x060007D5
            public System.Void .ctor(); // 0x060007D6
            internal System.Void <.ctor>b__10_0(System.Boolean b, Type#21604 c); // 0x060007D7
        }
    }

    // Token: 0x02000139 | TypeDefIndex: 13939
    public class AsyncReactiveCommand : Type#7330
    {
        public System.Void .ctor(); // 0x060007D8
        public System.Void .ctor(Type#15143 canExecuteSource); // 0x060007D9
        public System.Void .ctor(Type#16066 sharedCanExecute); // 0x060007DA
        public System.IDisposable Execute(); // 0x060007DB
    }

    // Token: 0x0200013A | TypeDefIndex: 13942
    public class AsyncReactiveCommand`1 : Type#11139
    {
        Type#16705 asyncActions; // 0x040003B4
        Type#41090 gate; // 0x040003B5
        Type#16067 canExecuteSource; // 0x040003B6
        Type#16427 canExecute; // 0x040003B7
        Type#28949 <IsDisposed>k__BackingField; // 0x040003B8
        Type#16426 CanExecute { get; } // 0x170000DD
        System.Boolean IsDisposed { get; set; } // 0x170000DE
        public virtual Type#16426 get_CanExecute(); // 0x060007DC
        public System.Boolean get_IsDisposed(); // 0x060007DD
        private System.Void set_IsDisposed(System.Boolean value); // 0x060007DE
        public System.Void .ctor(); // 0x060007DF
        public System.Void .ctor(Type#15143 canExecuteSource); // 0x060007E0
        public System.Void .ctor(Type#16066 sharedCanExecute); // 0x060007E1
        public virtual System.IDisposable Execute(Type#1923 parameter); // 0x060007E2
        public virtual System.IDisposable Subscribe(Type#10071 asyncAction); // 0x060007E3
        public System.Void Dispose(); // 0x060007E4
        private System.Void <Execute>b__13_0(); // 0x060007E5
        private System.Void <Execute>b__13_1(); // 0x060007E6

        // Token: 0x0200013B | TypeDefIndex: 13940
        private class Subscription : System.IDisposable
        {
            Type#7329 parent; // 0x040003B9
            Type#10144 asyncAction; // 0x040003BA
            public System.Void .ctor(Type#7328 parent, Type#10143 asyncAction); // 0x060007E7
            public virtual System.Void Dispose(); // 0x060007E8
        }

        // Token: 0x0200013C | TypeDefIndex: 13941
        private sealed class <>c
        {
            Type#5718 <>9; // 0x040003BB
            Type#10875 <>9__11_0; // 0x040003BC
            private static System.Void .cctor(); // 0x060007E9
            public System.Void .ctor(); // 0x060007EA
            internal System.Boolean <.ctor>b__11_0(System.Boolean x, System.Boolean y); // 0x060007EB
        }
    }

    // Token: 0x0200013D | TypeDefIndex: 13945
    public static class ReactiveCommandExtensions
    {
        Type#6675 Callback; // 0x040003BD
        public static UniRx.ReactiveCommand ToReactiveCommand(Type#15143 canExecuteSource, Type#28971 initialValue); // 0x060007EC
        public static Type#21580 ToReactiveCommand(Type#15143 canExecuteSource, Type#28971 initialValue); // 0x060007ED
        private static System.Void CancelCallback(System.Object state); // 0x060007EE
        public static Type#22511 WaitUntilExecuteAsync(Type#16060 source, Type#29417 cancellationToken); // 0x060007EF
        public static Type#22395 GetAwaiter(Type#16059 command); // 0x060007F0
        public static System.IDisposable BindTo(Type#16062 command, UnityEngine.UI.Button button); // 0x060007F1
        public static System.IDisposable BindToOnClick(Type#16062 command, UnityEngine.UI.Button button, Type#6836 onClick); // 0x060007F2
        public static System.IDisposable BindToButtonOnClick(Type#15143 canExecuteSource, UnityEngine.UI.Button button, Type#6836 onClick, Type#28971 initialValue); // 0x060007F3
        private static System.Void .cctor(); // 0x060007F4

        // Token: 0x0200013E | TypeDefIndex: 13943
        private sealed class <>c
        {
            Type#56222 <>9; // 0x040003BE
            Type#7083 <>9__6_0; // 0x040003BF
            Type#7083 <>9__7_0; // 0x040003C0
            private static System.Void .cctor(); // 0x060007F5
            public System.Void .ctor(); // 0x060007F6
            internal System.Void <BindTo>b__6_0(UniRx.Unit x, Type#16062 c); // 0x060007F7
            internal System.Void <BindToOnClick>b__7_0(UniRx.Unit x, Type#16062 c); // 0x060007F8
        }

        // Token: 0x0200013F | TypeDefIndex: 13944
        private sealed class <>c__DisplayClass4_0`1
        {
            Type#44829 disposable; // 0x040003C1
            Type#7575 tcs; // 0x040003C2
            public System.Void .ctor(); // 0x060007F9
            internal System.Void <WaitUntilExecuteAsync>b__0(Type#3349 x); // 0x060007FA
            internal System.Void <WaitUntilExecuteAsync>b__1(System.Exception ex); // 0x060007FB
            internal System.Void <WaitUntilExecuteAsync>b__2(); // 0x060007FC
        }
    }

    // Token: 0x02000140 | TypeDefIndex: 13948
    public static class AsyncReactiveCommandExtensions
    {
        Type#6675 Callback; // 0x040003C3
        public static UniRx.AsyncReactiveCommand ToAsyncReactiveCommand(Type#16066 sharedCanExecuteSource); // 0x060007FD
        public static Type#7327 ToAsyncReactiveCommand(Type#16066 sharedCanExecuteSource); // 0x060007FE
        private static System.Void CancelCallback(System.Object state); // 0x060007FF
        public static Type#22498 WaitUntilExecuteAsync(Type#11138 source, Type#29417 cancellationToken); // 0x06000800
        public static Type#22394 GetAwaiter(Type#11137 command); // 0x06000801
        public static System.IDisposable BindTo(Type#11140 command, UnityEngine.UI.Button button); // 0x06000802
        public static System.IDisposable BindToOnClick(Type#11140 command, UnityEngine.UI.Button button, Type#10728 asyncOnClick); // 0x06000803
        public static System.IDisposable BindToOnClick(UnityEngine.UI.Button button, Type#10728 asyncOnClick); // 0x06000804
        public static System.IDisposable BindToOnClick(UnityEngine.UI.Button button, Type#16066 sharedCanExecuteSource, Type#10728 asyncOnClick); // 0x06000805
        private static System.Void .cctor(); // 0x06000806

        // Token: 0x02000141 | TypeDefIndex: 13946
        private sealed class <>c
        {
            Type#51459 <>9; // 0x040003C4
            Type#7082 <>9__6_0; // 0x040003C5
            Type#7082 <>9__7_0; // 0x040003C6
            private static System.Void .cctor(); // 0x06000807
            public System.Void .ctor(); // 0x06000808
            internal System.Void <BindTo>b__6_0(UniRx.Unit x, Type#11140 c); // 0x06000809
            internal System.Void <BindToOnClick>b__7_0(UniRx.Unit x, Type#11140 c); // 0x0600080A
        }

        // Token: 0x02000142 | TypeDefIndex: 13947
        private sealed class <>c__DisplayClass4_0`1
        {
            Type#7574 tcs; // 0x040003C7
            public System.Void .ctor(); // 0x0600080B
            internal Type#15182 <WaitUntilExecuteAsync>b__0(Type#2866 x); // 0x0600080C
        }
    }

    // Token: 0x02000143 | TypeDefIndex: 13949
    public struct DictionaryAddEvent`2 : Type#13065
    {
        Type#2065 <Key>k__BackingField; // 0x040003C8
        Type#4148 <Value>k__BackingField; // 0x040003C9
        Type#2064 Key { get; set; } // 0x170000DF
        Type#4147 Value { get; set; } // 0x170000E0
        public Type#2064 get_Key(); // 0x0600080D
        private System.Void set_Key(Type#2064 value); // 0x0600080E
        public Type#4147 get_Value(); // 0x0600080F
        private System.Void set_Value(Type#4147 value); // 0x06000810
        public System.Void .ctor(Type#2064 key, Type#4147 value); // 0x06000811
        public virtual System.String ToString(); // 0x06000812
        public virtual System.Int32 GetHashCode(); // 0x06000813
        public virtual System.Boolean Equals(Type#7979 other); // 0x06000814
    }

    // Token: 0x02000144 | TypeDefIndex: 13950
    public struct DictionaryRemoveEvent`2 : Type#13066
    {
        Type#2073 <Key>k__BackingField; // 0x040003CA
        Type#4155 <Value>k__BackingField; // 0x040003CB
        Type#2072 Key { get; set; } // 0x170000E1
        Type#4154 Value { get; set; } // 0x170000E2
        public Type#2072 get_Key(); // 0x06000815
        private System.Void set_Key(Type#2072 value); // 0x06000816
        public Type#4154 get_Value(); // 0x06000817
        private System.Void set_Value(Type#4154 value); // 0x06000818
        public System.Void .ctor(Type#2072 key, Type#4154 value); // 0x06000819
        public virtual System.String ToString(); // 0x0600081A
        public virtual System.Int32 GetHashCode(); // 0x0600081B
        public virtual System.Boolean Equals(Type#7991 other); // 0x0600081C
    }

    // Token: 0x02000145 | TypeDefIndex: 13951
    public struct DictionaryReplaceEvent`2 : Type#13067
    {
        Type#2075 <Key>k__BackingField; // 0x040003CC
        Type#4157 <OldValue>k__BackingField; // 0x040003CD
        Type#4157 <NewValue>k__BackingField; // 0x040003CE
        Type#2074 Key { get; set; } // 0x170000E3
        Type#4156 OldValue { get; set; } // 0x170000E4
        Type#4156 NewValue { get; set; } // 0x170000E5
        public Type#2074 get_Key(); // 0x0600081D
        private System.Void set_Key(Type#2074 value); // 0x0600081E
        public Type#4156 get_OldValue(); // 0x0600081F
        private System.Void set_OldValue(Type#4156 value); // 0x06000820
        public Type#4156 get_NewValue(); // 0x06000821
        private System.Void set_NewValue(Type#4156 value); // 0x06000822
        public System.Void .ctor(Type#2074 key, Type#4156 oldValue, Type#4156 newValue); // 0x06000823
        public virtual System.String ToString(); // 0x06000824
        public virtual System.Int32 GetHashCode(); // 0x06000825
        public virtual System.Boolean Equals(Type#7998 other); // 0x06000826
    }

    // Token: 0x02000146 | TypeDefIndex: 13952
    public interface IReadOnlyReactiveDictionary`2 : Type#12229, System.Collections.IEnumerable
    {
        System.Int32 Count { get; } // 0x170000E6
        Type#4229 Item { get; } // 0x170000E7
        System.Int32 get_Count(); // 0x06000827
        Type#4229 get_Item(Type#2314 index); // 0x06000828
        System.Boolean ContainsKey(Type#2314 key); // 0x06000829
        System.Boolean TryGetValue(Type#2314 key, Type#24202 value); // 0x0600082A
        Type#15055 ObserveAdd(); // 0x0600082B
        Type#15166 ObserveCountChanged(Type#28971 notifyCurrentCount); // 0x0600082C
        Type#15057 ObserveRemove(); // 0x0600082D
        Type#15059 ObserveReplace(); // 0x0600082E
        Type#15182 ObserveReset(); // 0x0600082F
    }

    // Token: 0x02000147 | TypeDefIndex: 13953
    public interface IReactiveDictionary`2 : Type#16412, Type#12227, System.Collections.IEnumerable, Type#11676, Type#11305
    {
    }

    // Token: 0x02000148 | TypeDefIndex: 13954
    public class ReactiveDictionary`2 : Type#16063, Type#16413, Type#12231, System.Collections.IEnumerable, Type#11682, Type#11307, System.Collections.IDictionary, System.Collections.ICollection, System.IDisposable, System.Runtime.Serialization.ISerializable, System.Runtime.Serialization.IDeserializationCallback
    {
        Type#28964 isDisposed; // 0x040003CF
        Type#8027 inner; // 0x040003D0
        Type#28949 disposedValue; // 0x040003D1
        Type#22331 countChanged; // 0x040003D2
        Type#22337 collectionReset; // 0x040003D3
        Type#22313 dictionaryAdd; // 0x040003D4
        Type#22314 dictionaryRemove; // 0x040003D5
        Type#22315 dictionaryReplace; // 0x040003D6
        Type#4275 Item { get; set; } // 0x170000E8
        System.Int32 Count { get; } // 0x170000E9
        Type#16951 Keys { get; } // 0x170000EA
        Type#23420 Values { get; } // 0x170000EB
        System.Object System.Collections.IDictionary.Item { get; set; } // 0x170000EC
        System.Boolean System.Collections.IDictionary.IsFixedSize { get; } // 0x170000ED
        System.Boolean System.Collections.IDictionary.IsReadOnly { get; } // 0x170000EE
        System.Boolean System.Collections.ICollection.IsSynchronized { get; } // 0x170000EF
        System.Collections.ICollection System.Collections.IDictionary.Keys { get; } // 0x170000F0
        System.Object System.Collections.ICollection.SyncRoot { get; } // 0x170000F1
        System.Collections.ICollection System.Collections.IDictionary.Values { get; } // 0x170000F2
        System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; } // 0x170000F3
        Type#11251 System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; } // 0x170000F4
        Type#11286 System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; } // 0x170000F5
        public System.Void .ctor(); // 0x06000830
        public System.Void .ctor(Type#12925 comparer); // 0x06000831
        public System.Void .ctor(Type#8026 innerDictionary); // 0x06000832
        public virtual Type#4275 get_Item(Type#2521 key); // 0x06000833
        public virtual System.Void set_Item(Type#2521 key, Type#4275 value); // 0x06000834
        public virtual System.Int32 get_Count(); // 0x06000835
        public Type#16951 get_Keys(); // 0x06000836
        public Type#23420 get_Values(); // 0x06000837
        public virtual System.Void Add(Type#2521 key, Type#4275 value); // 0x06000838
        public virtual System.Void Clear(); // 0x06000839
        public virtual System.Boolean Remove(Type#2521 key); // 0x0600083A
        public virtual System.Boolean ContainsKey(Type#2521 key); // 0x0600083B
        public virtual System.Boolean TryGetValue(Type#2521 key, Type#24207 value); // 0x0600083C
        public Type#9030 GetEnumerator(); // 0x0600083D
        private System.Void DisposeSubject(Type#24332 subject); // 0x0600083E
        protected virtual System.Void Dispose(System.Boolean disposing); // 0x0600083F
        public virtual System.Void Dispose(); // 0x06000840
        public virtual Type#15166 ObserveCountChanged(Type#28971 notifyCurrentCount); // 0x06000841
        public virtual Type#15182 ObserveReset(); // 0x06000842
        public virtual Type#15056 ObserveAdd(); // 0x06000843
        public virtual Type#15058 ObserveRemove(); // 0x06000844
        public virtual Type#15060 ObserveReplace(); // 0x06000845
        private virtual System.Object System.Collections.IDictionary.get_Item(System.Object key); // 0x06000846
        private virtual System.Void System.Collections.IDictionary.set_Item(System.Object key, System.Object value); // 0x06000847
        private virtual System.Boolean System.Collections.IDictionary.get_IsFixedSize(); // 0x06000848
        private virtual System.Boolean System.Collections.IDictionary.get_IsReadOnly(); // 0x06000849
        private virtual System.Boolean System.Collections.ICollection.get_IsSynchronized(); // 0x0600084A
        private virtual System.Collections.ICollection System.Collections.IDictionary.get_Keys(); // 0x0600084B
        private virtual System.Object System.Collections.ICollection.get_SyncRoot(); // 0x0600084C
        private virtual System.Collections.ICollection System.Collections.IDictionary.get_Values(); // 0x0600084D
        private virtual System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly(); // 0x0600084E
        private virtual Type#11251 System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys(); // 0x0600084F
        private virtual Type#11286 System.Collections.Generic.IDictionary<TKey,TValue>.get_Values(); // 0x06000850
        private virtual System.Void System.Collections.IDictionary.Add(System.Object key, System.Object value); // 0x06000851
        private virtual System.Boolean System.Collections.IDictionary.Contains(System.Object key); // 0x06000852
        private virtual System.Void System.Collections.ICollection.CopyTo(System.Array array, System.Int32 index); // 0x06000853
        public virtual System.Void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context); // 0x06000854
        public virtual System.Void OnDeserialization(System.Object sender); // 0x06000855
        private virtual System.Void System.Collections.IDictionary.Remove(System.Object key); // 0x06000856
        private virtual System.Void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(Type#16987 item); // 0x06000857
        private virtual System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(Type#16987 item); // 0x06000858
        private virtual System.Void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(Type#25799 array, System.Int32 arrayIndex); // 0x06000859
        private virtual Type#12741 System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator(); // 0x0600085A
        private virtual System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(); // 0x0600085B
        private virtual System.Boolean System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(Type#16987 item); // 0x0600085C
        private virtual System.Collections.IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator(); // 0x0600085D
        private System.Int32 <ObserveCountChanged>b__25_0(); // 0x0600085E
    }

    // Token: 0x02000149 | TypeDefIndex: 13955
    public static class ReactiveDictionaryExtensions
    {
        public static Type#21597 ToReactiveDictionary(Type#8009 dictionary); // 0x0600085F
    }

    // Token: 0x0200014A | TypeDefIndex: 13956
    public interface IReadOnlyReactiveProperty`1 : Type#14561
    {
        Type#2315 Value { get; } // 0x170000F6
        System.Boolean HasValue { get; } // 0x170000F7
        Type#2315 get_Value(); // 0x06000860
        System.Boolean get_HasValue(); // 0x06000861
    }

    // Token: 0x0200014B | TypeDefIndex: 13957
    public interface IReactiveProperty`1 : Type#16422, Type#14560
    {
        Type#2309 Value { get; set; } // 0x170000F8
        Type#2309 get_Value(); // 0x06000862
        System.Void set_Value(Type#2309 value); // 0x06000863
    }

    // Token: 0x0200014C | TypeDefIndex: 13958
    internal interface IObserverLinkedList`1
    {
        System.Void UnsubscribeNode(Type#19339 node); // 0x06000864
    }

    // Token: 0x0200014D | TypeDefIndex: 13959
    internal sealed class ObserverNode`1 : Type#15301, System.IDisposable
    {
        Type#15302 observer; // 0x040003D7
        Type#15194 list; // 0x040003D8
        Type#19341 <Previous>k__BackingField; // 0x040003D9
        Type#19341 <Next>k__BackingField; // 0x040003DA
        Type#19340 Previous { get; set; } // 0x170000F9
        Type#19340 Next { get; set; } // 0x170000FA
        public Type#19340 get_Previous(); // 0x06000865
        internal System.Void set_Previous(Type#19340 value); // 0x06000866
        public Type#19340 get_Next(); // 0x06000867
        internal System.Void set_Next(Type#19340 value); // 0x06000868
        public System.Void .ctor(Type#15193 list, Type#15301 observer); // 0x06000869
        public virtual System.Void OnNext(Type#2472 value); // 0x0600086A
        public virtual System.Void OnError(System.Exception error); // 0x0600086B
        public virtual System.Void OnCompleted(); // 0x0600086C
        public virtual System.Void Dispose(); // 0x0600086D
    }

    // Token: 0x0200014E | TypeDefIndex: 13960
    public class ReactiveProperty`1 : Type#16064, Type#16423, Type#14587, System.IDisposable, Type#15762, Type#15195
    {
        Type#12927 defaultEqualityComparer; // 0x040003DB
        Type#2523 value; // 0x040003DC
        Type#19343 root; // 0x040003DD
        Type#19343 last; // 0x040003DE
        Type#28964 isDisposed; // 0x040003DF
        Type#12926 EqualityComparer { get; } // 0x170000FB
        Type#2522 Value { get; set; } // 0x170000FC
        System.Boolean HasValue { get; } // 0x170000FD
        protected virtual Type#12926 get_EqualityComparer(); // 0x0600086E
        public virtual Type#2522 get_Value(); // 0x0600086F
        public virtual System.Void set_Value(Type#2522 value); // 0x06000870
        public virtual System.Boolean get_HasValue(); // 0x06000871
        public System.Void .ctor(); // 0x06000872
        public System.Void .ctor(Type#2522 initialValue); // 0x06000873
        private System.Void RaiseOnNext(Type#24118 value); // 0x06000874
        protected virtual System.Void SetValue(Type#2522 value); // 0x06000875
        public System.Void SetValueAndForceNotify(Type#2522 value); // 0x06000876
        public virtual System.IDisposable Subscribe(Type#15307 observer); // 0x06000877
        private virtual System.Void UniRx.IObserverLinkedList<T>.UnsubscribeNode(Type#19342 node); // 0x06000878
        public virtual System.Void Dispose(); // 0x06000879
        protected virtual System.Void Dispose(System.Boolean disposing); // 0x0600087A
        public virtual System.String ToString(); // 0x0600087B
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x0600087C
        private static System.Void .cctor(); // 0x0600087D
    }

    // Token: 0x0200014F | TypeDefIndex: 13961
    public class ReadOnlyReactiveProperty`1 : Type#16424, Type#14588, System.IDisposable, Type#15763, Type#15196, Type#15308
    {
        Type#12929 defaultEqualityComparer; // 0x040003E0
        Type#28957 distinctUntilChanged; // 0x040003E1
        Type#28949 canPublishValueOnSubscribe; // 0x040003E2
        Type#28949 isDisposed; // 0x040003E3
        Type#28949 isSourceCompleted; // 0x040003E4
        Type#2532 latestValue; // 0x040003E5
        Type#32785 lastException; // 0x040003E6
        Type#35652 sourceConnection; // 0x040003E7
        Type#19345 root; // 0x040003E8
        Type#19345 last; // 0x040003E9
        Type#2531 Value { get; } // 0x170000FE
        System.Boolean HasValue { get; } // 0x170000FF
        Type#12928 EqualityComparer { get; } // 0x17000100
        public virtual Type#2531 get_Value(); // 0x0600087E
        public virtual System.Boolean get_HasValue(); // 0x0600087F
        protected virtual Type#12928 get_EqualityComparer(); // 0x06000880
        public System.Void .ctor(Type#14588 source); // 0x06000881
        public System.Void .ctor(Type#14588 source, System.Boolean distinctUntilChanged); // 0x06000882
        public System.Void .ctor(Type#14588 source, Type#2531 initialValue); // 0x06000883
        public System.Void .ctor(Type#14588 source, Type#2531 initialValue, System.Boolean distinctUntilChanged); // 0x06000884
        public virtual System.IDisposable Subscribe(Type#15308 observer); // 0x06000885
        public virtual System.Void Dispose(); // 0x06000886
        protected virtual System.Void Dispose(System.Boolean disposing); // 0x06000887
        private virtual System.Void UniRx.IObserverLinkedList<T>.UnsubscribeNode(Type#19344 node); // 0x06000888
        private virtual System.Void System.IObserver<T>.OnNext(Type#2531 value); // 0x06000889
        private virtual System.Void System.IObserver<T>.OnError(System.Exception error); // 0x0600088A
        private virtual System.Void System.IObserver<T>.OnCompleted(); // 0x0600088B
        public virtual System.String ToString(); // 0x0600088C
        public virtual System.Boolean IsRequiredSubscribeOnCurrentThread(); // 0x0600088D
        private static System.Void .cctor(); // 0x0600088E
    }

    // Token: 0x02000150 | TypeDefIndex: 13965
    public static class ReactivePropertyExtensions
    {
        Type#6675 Callback; // 0x040003EA
        public static Type#16419 ToReactiveProperty(Type#14439 source); // 0x0600088F
        public static Type#16420 ToReactiveProperty(Type#14440 source, Type#1455 initialValue); // 0x06000890
        public static Type#21737 ToReadOnlyReactiveProperty(Type#14441 source); // 0x06000891
        private static System.Void CancelCallback(System.Object state); // 0x06000892
        public static Type#22512 WaitUntilValueChangedAsync(Type#16421 source, Type#29417 cancellationToken); // 0x06000893
        public static Type#22396 GetAwaiter(Type#16417 source); // 0x06000894
        public static Type#21739 ToSequentialReadOnlyReactiveProperty(Type#14443 source); // 0x06000895
        public static Type#21738 ToReadOnlyReactiveProperty(Type#14442 source, Type#1457 initialValue); // 0x06000896
        public static Type#21740 ToSequentialReadOnlyReactiveProperty(Type#14444 source, Type#1459 initialValue); // 0x06000897
        public static Type#14438 SkipLatestValueOnSubscribe(Type#16418 source); // 0x06000898
        public static Type#15143 CombineLatestValuesAreAllTrue(Type#12207 sources); // 0x06000899
        public static Type#15143 CombineLatestValuesAreAllFalse(Type#12207 sources); // 0x0600089A
        private static System.Void .cctor(); // 0x0600089B

        // Token: 0x02000151 | TypeDefIndex: 13962
        private sealed class <>c
        {
            Type#56226 <>9; // 0x040003EB
            Type#10242 <>9__11_0; // 0x040003EC
            Type#10242 <>9__12_0; // 0x040003ED
            private static System.Void .cctor(); // 0x0600089C
            public System.Void .ctor(); // 0x0600089D
            internal System.Boolean <CombineLatestValuesAreAllTrue>b__11_0(Type#13683 xs); // 0x0600089E
            internal System.Boolean <CombineLatestValuesAreAllFalse>b__12_0(Type#13683 xs); // 0x0600089F
        }

        // Token: 0x02000152 | TypeDefIndex: 13963
        private sealed class <>c__DisplayClass5_0`1
        {
            Type#44829 disposable; // 0x040003EE
            Type#7576 tcs; // 0x040003EF
            public System.Void .ctor(); // 0x060008A0
            internal System.Void <WaitUntilValueChangedAsync>b__4(System.Exception ex); // 0x060008A1
            internal System.Void <WaitUntilValueChangedAsync>b__5(); // 0x060008A2
            internal System.Void <WaitUntilValueChangedAsync>b__0(Type#3351 x); // 0x060008A3
            internal System.Void <WaitUntilValueChangedAsync>b__1(System.Exception ex); // 0x060008A4
            internal System.Void <WaitUntilValueChangedAsync>b__2(); // 0x060008A5
        }

        // Token: 0x02000153 | TypeDefIndex: 13964
        private sealed class <>c__DisplayClass5_1`1
        {
            Type#28953 isFirstValue; // 0x040003F0
            Type#5807 CS$<>8__locals1; // 0x040003F1
            public System.Void .ctor(); // 0x060008A6
            internal System.Void <WaitUntilValueChangedAsync>b__3(Type#3352 x); // 0x060008A7
        }
    }

    // Token: 0x02000154 | TypeDefIndex: 13979
    public static class UnityEventExtensions
    {
        public static Type#15182 AsObservable(UnityEngine.Events.UnityEvent unityEvent); // 0x060008A8
        public static Type#14455 AsObservable(Type#23254 unityEvent); // 0x060008A9
        public static Type#15122 AsObservable(Type#23271 unityEvent); // 0x060008AA
        public static Type#15123 AsObservable(Type#23273 unityEvent); // 0x060008AB
        public static Type#15124 AsObservable(Type#23276 unityEvent); // 0x060008AC

        // Token: 0x02000155 | TypeDefIndex: 13966
        private sealed class <>c
        {
            Type#58526 <>9; // 0x040003F2
            Type#10344 <>9__0_0; // 0x040003F3
            private static System.Void .cctor(); // 0x060008AD
            public System.Void .ctor(); // 0x060008AE
            internal UnityEngine.Events.UnityAction <AsObservable>b__0_0(System.Action h); // 0x060008AF
        }

        // Token: 0x02000156 | TypeDefIndex: 13967
        private sealed class <>c__1`1
        {
            Type#5769 <>9; // 0x040003F4
            Type#10214 <>9__1_0; // 0x040003F5
            private static System.Void .cctor(); // 0x060008B0
            public System.Void .ctor(); // 0x060008B1
            internal Type#23217 <AsObservable>b__1_0(Type#6014 h); // 0x060008B2
        }

        // Token: 0x02000157 | TypeDefIndex: 13968
        private sealed class <>c__2`2
        {
            Type#5775 <>9; // 0x040003F6
            Type#10218 <>9__2_0; // 0x040003F7
            private static System.Void .cctor(); // 0x060008B3
            public System.Void .ctor(); // 0x060008B4
            internal Type#23236 <AsObservable>b__2_0(Type#6140 h); // 0x060008B5
        }

        // Token: 0x02000158 | TypeDefIndex: 13969
        private sealed class <>c__3`3
        {
            Type#5779 <>9; // 0x040003F8
            Type#10219 <>9__3_0; // 0x040003F9
            private static System.Void .cctor(); // 0x060008B6
            public System.Void .ctor(); // 0x060008B7
            internal Type#23246 <AsObservable>b__3_0(Type#6143 h); // 0x060008B8
        }

        // Token: 0x02000159 | TypeDefIndex: 13970
        private sealed class <>c__4`4
        {
            Type#5780 <>9; // 0x040003FA
            Type#10220 <>9__4_0; // 0x040003FB
            private static System.Void .cctor(); // 0x060008B9
            public System.Void .ctor(); // 0x060008BA
            internal Type#23252 <AsObservable>b__4_0(Type#6146 h); // 0x060008BB
        }

        // Token: 0x0200015A | TypeDefIndex: 13971
        private sealed class <>c__DisplayClass0_0
        {
            Type#48368 unityEvent; // 0x040003FC
            public System.Void .ctor(); // 0x060008BC
            internal System.Void <AsObservable>b__1(UnityEngine.Events.UnityAction h); // 0x060008BD
            internal System.Void <AsObservable>b__2(UnityEngine.Events.UnityAction h); // 0x060008BE
        }

        // Token: 0x0200015B | TypeDefIndex: 13972
        private sealed class <>c__DisplayClass1_0`1
        {
            Type#23255 unityEvent; // 0x040003FD
            public System.Void .ctor(); // 0x060008BF
            internal System.Void <AsObservable>b__1(Type#23218 h); // 0x060008C0
            internal System.Void <AsObservable>b__2(Type#23218 h); // 0x060008C1
        }

        // Token: 0x0200015C | TypeDefIndex: 13973
        private sealed class <>c__DisplayClass2_0`2
        {
            Type#23272 unityEvent; // 0x040003FE
            public System.Void .ctor(); // 0x060008C2
            internal System.Void <AsObservable>b__1(Type#23237 h); // 0x060008C3
            internal System.Void <AsObservable>b__2(Type#23237 h); // 0x060008C4
        }

        // Token: 0x0200015D | TypeDefIndex: 13974
        private sealed class <>c__DisplayClass2_1`2
        {
            Type#6141 h; // 0x040003FF
            public System.Void .ctor(); // 0x060008C5
            internal System.Void <AsObservable>b__3(Type#3595 t0, Type#4558 t1); // 0x060008C6
        }

        // Token: 0x0200015E | TypeDefIndex: 13975
        private sealed class <>c__DisplayClass3_0`3
        {
            Type#23274 unityEvent; // 0x04000400
            public System.Void .ctor(); // 0x060008C7
            internal System.Void <AsObservable>b__1(Type#23247 h); // 0x060008C8
            internal System.Void <AsObservable>b__2(Type#23247 h); // 0x060008C9
        }

        // Token: 0x0200015F | TypeDefIndex: 13976
        private sealed class <>c__DisplayClass3_1`3
        {
            Type#6144 h; // 0x04000401
            public System.Void .ctor(); // 0x060008CA
            internal System.Void <AsObservable>b__3(Type#3597 t0, Type#4560 t1, Type#4915 t2); // 0x060008CB
        }

        // Token: 0x02000160 | TypeDefIndex: 13977
        private sealed class <>c__DisplayClass4_0`4
        {
            Type#23277 unityEvent; // 0x04000402
            public System.Void .ctor(); // 0x060008CC
            internal System.Void <AsObservable>b__1(Type#23253 h); // 0x060008CD
            internal System.Void <AsObservable>b__2(Type#23253 h); // 0x060008CE
        }

        // Token: 0x02000161 | TypeDefIndex: 13978
        private sealed class <>c__DisplayClass4_1`4
        {
            Type#6147 h; // 0x04000403
            public System.Void .ctor(); // 0x060008CF
            internal System.Void <AsObservable>b__3(Type#3599 t0, Type#4562 t1, Type#4917 t2, Type#5109 t3); // 0x060008D0
        }
    }

    // Token: 0x02000162 | TypeDefIndex: 13986
    public static class UnityGraphicExtensions
    {
        public static Type#15182 DirtyLayoutCallbackAsObservable(UnityEngine.UI.Graphic graphic); // 0x060008D1
        public static Type#15182 DirtyMaterialCallbackAsObservable(UnityEngine.UI.Graphic graphic); // 0x060008D2
        public static Type#15182 DirtyVerticesCallbackAsObservable(UnityEngine.UI.Graphic graphic); // 0x060008D3

        // Token: 0x02000163 | TypeDefIndex: 13980
        private sealed class <>c__DisplayClass0_0
        {
            Type#34486 graphic; // 0x04000404
            public System.Void .ctor(); // 0x060008D4
            internal System.IDisposable <DirtyLayoutCallbackAsObservable>b__0(Type#15706 observer); // 0x060008D5
        }

        // Token: 0x02000164 | TypeDefIndex: 13981
        private sealed class <>c__DisplayClass0_1
        {
            Type#15707 observer; // 0x04000405
            Type#48347 registerHandler; // 0x04000406
            Type#58540 CS$<>8__locals1; // 0x04000407
            public System.Void .ctor(); // 0x060008D6
            internal System.Void <DirtyLayoutCallbackAsObservable>b__1(); // 0x060008D7
            internal System.Void <DirtyLayoutCallbackAsObservable>b__2(); // 0x060008D8
        }

        // Token: 0x02000165 | TypeDefIndex: 13982
        private sealed class <>c__DisplayClass1_0
        {
            Type#34486 graphic; // 0x04000408
            public System.Void .ctor(); // 0x060008D9
            internal System.IDisposable <DirtyMaterialCallbackAsObservable>b__0(Type#15706 observer); // 0x060008DA
        }

        // Token: 0x02000166 | TypeDefIndex: 13983
        private sealed class <>c__DisplayClass1_1
        {
            Type#15707 observer; // 0x04000409
            Type#48347 registerHandler; // 0x0400040A
            Type#58543 CS$<>8__locals1; // 0x0400040B
            public System.Void .ctor(); // 0x060008DB
            internal System.Void <DirtyMaterialCallbackAsObservable>b__1(); // 0x060008DC
            internal System.Void <DirtyMaterialCallbackAsObservable>b__2(); // 0x060008DD
        }

        // Token: 0x02000167 | TypeDefIndex: 13984
        private sealed class <>c__DisplayClass2_0
        {
            Type#34486 graphic; // 0x0400040C
            public System.Void .ctor(); // 0x060008DE
            internal System.IDisposable <DirtyVerticesCallbackAsObservable>b__0(Type#15706 observer); // 0x060008DF
        }

        // Token: 0x02000168 | TypeDefIndex: 13985
        private sealed class <>c__DisplayClass2_1
        {
            Type#15707 observer; // 0x0400040D
            Type#48347 registerHandler; // 0x0400040E
            Type#58546 CS$<>8__locals1; // 0x0400040F
            public System.Void .ctor(); // 0x060008E0
            internal System.Void <DirtyVerticesCallbackAsObservable>b__1(); // 0x060008E1
            internal System.Void <DirtyVerticesCallbackAsObservable>b__2(); // 0x060008E2
        }
    }

    // Token: 0x02000169 | TypeDefIndex: 13990
    public static class UnityUIComponentExtensions
    {
        public static System.IDisposable SubscribeToText(Type#15178 source, UnityEngine.UI.Text text); // 0x060008E3
        public static System.IDisposable SubscribeToText(Type#14456 source, UnityEngine.UI.Text text); // 0x060008E4
        public static System.IDisposable SubscribeToText(Type#14457 source, UnityEngine.UI.Text text, Type#10069 selector); // 0x060008E5
        public static System.IDisposable SubscribeToInteractable(Type#15143 source, UnityEngine.UI.Selectable selectable); // 0x060008E6
        public static Type#15182 OnClickAsObservable(UnityEngine.UI.Button button); // 0x060008E7
        public static Type#15143 OnValueChangedAsObservable(UnityEngine.UI.Toggle toggle); // 0x060008E8
        public static Type#15176 OnValueChangedAsObservable(UnityEngine.UI.Scrollbar scrollbar); // 0x060008E9
        public static Type#15185 OnValueChangedAsObservable(UnityEngine.UI.ScrollRect scrollRect); // 0x060008EA
        public static Type#15176 OnValueChangedAsObservable(UnityEngine.UI.Slider slider); // 0x060008EB
        public static Type#15178 OnEndEditAsObservable(UnityEngine.UI.InputField inputField); // 0x060008EC
        public static Type#15178 OnValueChangedAsObservable(UnityEngine.UI.InputField inputField); // 0x060008ED
        public static Type#15166 OnValueChangedAsObservable(UnityEngine.UI.Dropdown dropdown); // 0x060008EE

        // Token: 0x0200016A | TypeDefIndex: 13987
        private sealed class <>c
        {
            Type#58662 <>9; // 0x04000410
            Type#7074 <>9__0_0; // 0x04000411
            Type#6970 <>9__3_0; // 0x04000412
            Type#10939 <>9__5_0; // 0x04000413
            Type#10917 <>9__6_0; // 0x04000414
            Type#10916 <>9__7_0; // 0x04000415
            Type#10920 <>9__8_0; // 0x04000416
            Type#10893 <>9__10_0; // 0x04000417
            Type#10880 <>9__11_0; // 0x04000418
            private static System.Void .cctor(); // 0x060008EF
            public System.Void .ctor(); // 0x060008F0
            internal System.Void <SubscribeToText>b__0_0(System.String x, UnityEngine.UI.Text t); // 0x060008F1
            internal System.Void <SubscribeToInteractable>b__3_0(System.Boolean x, UnityEngine.UI.Selectable s); // 0x060008F2
            internal System.IDisposable <OnValueChangedAsObservable>b__5_0(UnityEngine.UI.Toggle t, Type#15691 observer); // 0x060008F3
            internal System.IDisposable <OnValueChangedAsObservable>b__6_0(UnityEngine.UI.Scrollbar s, Type#15703 observer); // 0x060008F4
            internal System.IDisposable <OnValueChangedAsObservable>b__7_0(UnityEngine.UI.ScrollRect s, Type#15709 observer); // 0x060008F5
            internal System.IDisposable <OnValueChangedAsObservable>b__8_0(UnityEngine.UI.Slider s, Type#15703 observer); // 0x060008F6
            internal System.IDisposable <OnValueChangedAsObservable>b__10_0(UnityEngine.UI.InputField i, Type#15704 observer); // 0x060008F7
            internal System.IDisposable <OnValueChangedAsObservable>b__11_0(UnityEngine.UI.Dropdown d, Type#15697 observer); // 0x060008F8
        }

        // Token: 0x0200016B | TypeDefIndex: 13988
        private sealed class <>c__1`1
        {
            Type#5770 <>9; // 0x04000419
            Type#6942 <>9__1_0; // 0x0400041A
            private static System.Void .cctor(); // 0x060008F9
            public System.Void .ctor(); // 0x060008FA
            internal System.Void <SubscribeToText>b__1_0(Type#3601 x, UnityEngine.UI.Text t); // 0x060008FB
        }

        // Token: 0x0200016C | TypeDefIndex: 13989
        private sealed class <>c__2`1
        {
            Type#5774 <>9; // 0x0400041B
            Type#7121 <>9__2_0; // 0x0400041C
            private static System.Void .cctor(); // 0x060008FC
            public System.Void .ctor(); // 0x060008FD
            internal System.Void <SubscribeToText>b__2_0(Type#3602 x, UnityEngine.UI.Text t, Type#10192 s); // 0x060008FE
        }
    }

    // Token: 0x0200016D | TypeDefIndex: 13991
    internal static class YieldInstructionCache
    {
        Type#49414 WaitForEndOfFrame; // 0x0400041D
        Type#49416 WaitForFixedUpdate; // 0x0400041E
        private static System.Void .cctor(); // 0x060008FF
    }

}