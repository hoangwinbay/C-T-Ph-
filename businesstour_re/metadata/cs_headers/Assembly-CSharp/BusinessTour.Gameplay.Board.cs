// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Gameplay.Board
{
    // Token: 0x02001554 | TypeDefIndex: 5459
    public class DieEndEffect : BusinessTour.Gameplay.Board.IDieEffect
    {
        Type#33905 _rootObject; // 0x0400441D
        UnityEngine.Transform RootTransform { get; } // 0x170023C9
        public System.Void .ctor(UnityEngine.GameObject obj); // 0x06008BD8
        public virtual UnityEngine.Transform get_RootTransform(); // 0x06008BD9
        public virtual System.Void StartEffect(); // 0x06008BDA
        public virtual System.Void StopEffect(); // 0x06008BDB
    }

    // Token: 0x02001555 | TypeDefIndex: 5461
    public class DieEndSpineEffect : UnityEngine.MonoBehaviour, BusinessTour.Gameplay.Board.IDieEffect
    {
        Type#45744 EFFECT_ANIMATION_NAME; // 0x0400441E
        Type#18266 _spinesList; // 0x0400441F
        Type#18286 _sortingGroups; // 0x04004420
        Type#18002 _sortingOrderOffsets; // 0x04004421
        Type#17753 _animationRoutineList; // 0x04004422
        Type#28949 _sortingOrderInited; // 0x04004423
        UnityEngine.Transform RootTransform { get; } // 0x170023CA
        public virtual UnityEngine.Transform get_RootTransform(); // 0x06008BDC
        private System.Void Awake(); // 0x06008BDD
        public System.Void InitSortingLevels(); // 0x06008BDE
        public virtual System.Void StartEffect(); // 0x06008BDF
        private System.Collections.IEnumerator AnimationRoutine(Spine.Unity.SkeletonAnimation spine); // 0x06008BE0
        private System.Void PlayAnimation(Spine.AnimationState animationState, System.String animationName, System.Boolean loop); // 0x06008BE1
        public virtual System.Void StopEffect(); // 0x06008BE2
        public System.Void .ctor(); // 0x06008BE3

        // Token: 0x02001556 | TypeDefIndex: 5460
        private sealed class <AnimationRoutine>d__11 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04004424
            Type#41085 <>2__current; // 0x04004425
            Type#31903 <>4__this; // 0x04004426
            Type#44863 spine; // 0x04004427
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x170023CB
            System.Object System.Collections.IEnumerator.Current { get; } // 0x170023CC
            public System.Void .ctor(System.Int32 <>1__state); // 0x06008BE4
            private virtual System.Void System.IDisposable.Dispose(); // 0x06008BE5
            private virtual System.Boolean MoveNext(); // 0x06008BE6
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06008BE7
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06008BE8
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06008BE9
        }
    }

    // Token: 0x02001557 | TypeDefIndex: 5463
    public class DieTailEffect : BusinessTour.Gameplay.Board.IDieEffect
    {
        Type#25902 _animators; // 0x04004428
        Type#26547 _emiters; // 0x04004429
        Type#33910 _rootObj; // 0x0400442A
        UnityEngine.Transform RootTransform { get; } // 0x170023CD
        public virtual UnityEngine.Transform get_RootTransform(); // 0x06008BEA
        public System.Void .ctor(UnityEngine.GameObject obj); // 0x06008BEB
        public virtual System.Void StartEffect(); // 0x06008BEC
        public virtual System.Void StopEffect(); // 0x06008BED

        // Token: 0x02001558 | TypeDefIndex: 5462
        private sealed class <>c
        {
            Type#52564 <>9; // 0x0400442B
            Type#6690 <>9__6_0; // 0x0400442C
            Type#6202 <>9__6_1; // 0x0400442D
            Type#6690 <>9__7_0; // 0x0400442E
            private static System.Void .cctor(); // 0x06008BEE
            public System.Void .ctor(); // 0x06008BEF
            internal System.Void <StartEffect>b__6_0(UnityEngine.ParticleSystem x); // 0x06008BF0
            internal System.Void <StartEffect>b__6_1(UnityEngine.Animator x); // 0x06008BF1
            internal System.Void <StopEffect>b__7_0(UnityEngine.ParticleSystem x); // 0x06008BF2
        }
    }

    // Token: 0x02001559 | TypeDefIndex: 5464
    public interface IDieEffect
    {
        UnityEngine.Transform RootTransform { get; } // 0x170023CE
        System.Void StartEffect(); // 0x06008BF3
        System.Void StopEffect(); // 0x06008BF4
        UnityEngine.Transform get_RootTransform(); // 0x06008BF5
    }

}