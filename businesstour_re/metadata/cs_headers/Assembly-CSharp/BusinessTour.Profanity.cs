// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Profanity
{
    // Token: 0x0200157C | TypeDefIndex: 5501
    public class DefaultProfanityFilter : BusinessTour.Entity, BusinessTour.Profanity.IProfanityFilter
    {
        Type#38124 StringsFilteredPerFrame; // 0x04004475
        Type#36802 DecoratedFilter; // 0x04004476
        Type#23806 _badWords; // 0x04004477
        Type#23806 _goodWords; // 0x04004478
        Type#29712 _cencorChar; // 0x04004479
        Type#45728 _filePath; // 0x0400447A
        Type#28954 _isVocabularyInitialized; // 0x0400447B
        Type#8494 _cachedStrings; // 0x0400447C
        public System.Void .ctor(BusinessTour.IContext context, Type#36803 filterToDecorate); // 0x06008CA8
        public System.Void InitVocabulary(); // 0x06008CA9
        public virtual System.String CheckAndReplace(System.String text); // 0x06008CAA
        public virtual System.Void CheckAndReplaceAsync(Type#16394 textList, Type#6117 onDone); // 0x06008CAB
        private System.String CheckAndReplaceInternal(System.String text); // 0x06008CAC
        private static System.Void .cctor(); // 0x06008CAD

        // Token: 0x0200157D | TypeDefIndex: 5500
        private sealed class <>c__DisplayClass11_0
        {
            Type#31574 <>4__this; // 0x0400447D
            Type#6118 onDone; // 0x0400447E
            public System.Void .ctor(); // 0x06008CAE
            internal System.Void <CheckAndReplaceAsync>g__OnDecoratedFilterFinished|0(Type#16394 decoratedTextList); // 0x06008CAF
            internal System.Collections.IEnumerator <CheckAndReplaceAsync>g__FilterCoroutine|1(Type#16394 decoratedTextList); // 0x06008CB0

            // Token: 0x0200157E | TypeDefIndex: 5499
            private sealed class <<CheckAndReplaceAsync>g__FilterCoroutine|1>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x0400447F
                Type#41085 <>2__current; // 0x04004480
                Type#16395 decoratedTextList; // 0x04004481
                Type#52498 <>4__this; // 0x04004482
                Type#18328 <fixedList>5__2; // 0x04004483
                Type#38101 <count>5__3; // 0x04004484
                Type#12868 <>7__wrap3; // 0x04004485
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002417
                System.Object System.Collections.IEnumerator.Current { get; } // 0x17002418
                public System.Void .ctor(System.Int32 <>1__state); // 0x06008CB1
                private virtual System.Void System.IDisposable.Dispose(); // 0x06008CB2
                private virtual System.Boolean MoveNext(); // 0x06008CB3
                private System.Void <>m__Finally1(); // 0x06008CB4
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06008CB5
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06008CB6
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06008CB7
            }
        }
    }

    // Token: 0x0200157F | TypeDefIndex: 5502
    public interface IProfanityFilter
    {
        System.String CheckAndReplace(System.String text); // 0x06008CB8
        System.Void CheckAndReplaceAsync(Type#16394 textList, Type#6117 onDone); // 0x06008CB9
    }

    // Token: 0x02001580 | TypeDefIndex: 5503
    public static class ProfanityFilterProvider
    {
        Type#36801 _instance; // 0x04004486
        Type#35463 _context; // 0x04004487
        BusinessTour.Profanity.IProfanityFilter Instance { get; } // 0x17002419
        public static BusinessTour.Profanity.IProfanityFilter get_Instance(); // 0x06008CBA
        public static System.Void SetContext(BusinessTour.IContext context); // 0x06008CBB
        public static System.String FixPlayerName(BusinessTour.IPlayer player); // 0x06008CBC
    }

    // Token: 0x02001581 | TypeDefIndex: 5504
    public class StringCencorer
    {
        Type#29712 _cencorChar; // 0x04004488
        public static System.String CencorString(System.String text, System.String subStrToCencor); // 0x06008CBD
        public static System.String CencorStringXbox(System.String text, System.String subStrToCencor); // 0x06008CBE
        public System.Void .ctor(); // 0x06008CBF
        private static System.Void .cctor(); // 0x06008CC0
    }

    // Token: 0x02001582 | TypeDefIndex: 5506
    public class WordPrefixTree`1
    {
        Type#18955 Root; // 0x04004489
        public System.Void .ctor(); // 0x06008CC1
        public System.Void .ctor(Type#11397 words, Type#2799 value); // 0x06008CC2
        public System.Void Insert(System.String word, Type#2799 value); // 0x06008CC3
        public System.Void InsertRangeSameValue(Type#11397 words, Type#2799 value); // 0x06008CC4
        public System.Void InsertRange(Type#8333 words); // 0x06008CC5
        private Type#18954 FindNode(System.String word); // 0x06008CC6
        public System.Boolean Contains(System.String word); // 0x06008CC7
        public Type#2799 GetValue(System.String word); // 0x06008CC8
        public System.Boolean TryGetValue(System.String word, Type#24136 placeholder); // 0x06008CC9

        // Token: 0x02001583 | TypeDefIndex: 5505
        protected class Node`1
        {
            Type#45723 <Id>k__BackingField; // 0x0400448A
            Type#4572 <Value>k__BackingField; // 0x0400448B
            Type#17585 _children; // 0x0400448C
            System.String Id { get; set; } // 0x1700241A
            Type#4571 Value { get; set; } // 0x1700241B
            public System.String get_Id(); // 0x06008CCA
            public System.Void set_Id(System.String value); // 0x06008CCB
            public Type#4571 get_Value(); // 0x06008CCC
            public System.Void set_Value(Type#4571 value); // 0x06008CCD
            public System.Void .ctor(System.String id, Type#4571 value); // 0x06008CCE
            public Type#18956 GetChild(System.String id); // 0x06008CCF
            public Type#18956 AddChild(System.String id, Type#4571 value); // 0x06008CD0
        }
    }

}