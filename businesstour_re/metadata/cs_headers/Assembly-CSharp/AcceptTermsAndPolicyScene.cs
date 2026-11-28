// Assembly: Assembly-CSharp.dll

namespace AcceptTermsAndPolicyScene
{
    // Token: 0x02000122 | TypeDefIndex: 291
    public class AcceptTermsAndPolicyParentalControl : UnityEngine.MonoBehaviour
    {
        Type#26666 _buttons; // 0x04000376
        Type#27332 _parentalControlView; // 0x04000377
        public System.Void ParentalCheck(UnityEngine.GameObject sender); // 0x06000635
        public System.Void .ctor(); // 0x06000636

        // Token: 0x02000123 | TypeDefIndex: 289
        private class ATPParentalControlControler : System.IDisposable
        {
            Type#9394 EndControl; // 0x04000378
            Type#27333 View; // 0x04000379
            Type#41708 Model; // 0x0400037A
            event Type#9393 EndControl; // 0x1400001C
            public System.Void add_EndControl(Type#9393 value); // 0x06000637
            public System.Void remove_EndControl(Type#9393 value); // 0x06000638
            public System.Void .ctor(AcceptTermsAndPolicyScene.ATPParentalControlView parentalControlView); // 0x06000639
            public virtual System.Void Dispose(); // 0x0600063A
            private System.Void SetListeners(System.Boolean value); // 0x0600063B
            private System.Void SetTask(); // 0x0600063C
            private System.Void CheckAnswer(System.String answer); // 0x0600063D
            private System.Void OnClose(System.Object sender, System.EventArgs eventArgs); // 0x0600063E
            private System.Void <SetListeners>b__7_0(System.Object sender, System.String text); // 0x0600063F
            private System.Void <SetListeners>b__7_1(System.Object sender, System.String text); // 0x06000640
        }

        // Token: 0x02000124 | TypeDefIndex: 290
        private sealed class <>c__DisplayClass2_0
        {
            Type#51053 parentalController; // 0x0400037B
            Type#27349 <>4__this; // 0x0400037C
            Type#33908 sender; // 0x0400037D
            public System.Void .ctor(); // 0x06000641
            internal System.Void <ParentalCheck>g__KidsCheckResult|0(System.Object s, System.Boolean result); // 0x06000642
        }
    }

    // Token: 0x02000125 | TypeDefIndex: 293
    public class AcceptTermsAndPolicySceneBoot : UnityEngine.MonoBehaviour, BusinessTour.ICoroutineManager
    {
        Type#29177 _acceptButton; // 0x0400037E
        Type#39461 _termsBodyLocalizer; // 0x0400037F
        Type#33905 _dummyBackground; // 0x04000380
        System.String AcceptedSaveKey { get; } // 0x170000C2
        public System.String get_AcceptedSaveKey(); // 0x06000643
        private System.Void Awake(); // 0x06000644
        private System.Void Start(); // 0x06000645
        private System.Void ShowSplashes(System.Action onSplashDestroyed); // 0x06000646
        private System.Void OnAcceptClicked(); // 0x06000647
        private System.Void GoToMainScene(); // 0x06000648
        private System.Void OnDestroy(); // 0x06000649
        public System.Void .ctor(); // 0x0600064A
        private virtual UnityEngine.Coroutine BusinessTour.ICoroutineManager.StartCoroutine(System.Collections.IEnumerator enumerator); // 0x0600064B
        private virtual System.Void BusinessTour.ICoroutineManager.StopCoroutine(UnityEngine.Coroutine coroutine); // 0x0600064C

        // Token: 0x02000126 | TypeDefIndex: 292
        private sealed class <>c__DisplayClass7_0
        {
            Type#48069 splashView; // 0x04000381
            Type#27436 onSplashDestroyed; // 0x04000382
            public System.Void .ctor(); // 0x0600064D
            internal System.Void <ShowSplashes>b__0(); // 0x0600064E
            internal System.Void <ShowSplashes>b__1(); // 0x0600064F
        }
    }

    // Token: 0x02000127 | TypeDefIndex: 294
    public class ATPParentalControlView : UnityEngine.MonoBehaviour
    {
        Type#32680 OnClose; // 0x04000383
        Type#46461 _taskText; // 0x04000384
        Type#25908 _answerVariants; // 0x04000385
        Type#29177 _closeButton; // 0x04000386
        Type#29872 _clickHandler; // 0x04000387
        Type#43253 _windowRectTransform; // 0x04000388
        Type#44806 _duration; // 0x04000389
        Type#29438 _canvasGroup; // 0x0400038A
        event System.EventHandler OnClose; // 0x1400001D
        public System.Void add_OnClose(System.EventHandler value); // 0x06000650
        public System.Void remove_OnClose(System.EventHandler value); // 0x06000651
        private System.Void OnEnable(); // 0x06000652
        private System.Void OnDisable(); // 0x06000653
        public System.Void AnimatedShow(); // 0x06000654
        public System.Void AnimatedHide(); // 0x06000655
        public System.Void Hide(); // 0x06000656
        public System.Void SetAnswers(Type#26702 answers); // 0x06000657
        public Type#25907 GetAnswerVariants(); // 0x06000658
        public System.Void SetTaskText(System.String taskText); // 0x06000659
        public System.Int32 GetAnswersCount(); // 0x0600065A
        public System.Void .ctor(); // 0x0600065B
        private System.Void <OnEnable>b__10_0(); // 0x0600065C
        private System.Void <OnEnable>b__10_1(); // 0x0600065D
    }

}