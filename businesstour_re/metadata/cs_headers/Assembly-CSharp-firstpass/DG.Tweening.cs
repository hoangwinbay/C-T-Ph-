// Assembly: Assembly-CSharp-firstpass.dll

namespace DG.Tweening
{
    // Token: 0x02000353 | TypeDefIndex: 14480
    public static class DOTweenModuleAudio
    {
        public static Type#22932 DOFade(UnityEngine.AudioSource target, System.Single endValue, System.Single duration); // 0x0600115B
        public static Type#22932 DOPitch(UnityEngine.AudioSource target, System.Single endValue, System.Single duration); // 0x0600115C
        public static Type#22932 DOSetFloat(UnityEngine.Audio.AudioMixer target, System.String floatName, System.Single endValue, System.Single duration); // 0x0600115D
        public static System.Int32 DOComplete(UnityEngine.Audio.AudioMixer target, Type#28971 withCallbacks); // 0x0600115E
        public static System.Int32 DOKill(UnityEngine.Audio.AudioMixer target, Type#28971 complete); // 0x0600115F
        public static System.Int32 DOFlip(UnityEngine.Audio.AudioMixer target); // 0x06001160
        public static System.Int32 DOGoto(UnityEngine.Audio.AudioMixer target, System.Single to, Type#28971 andPlay); // 0x06001161
        public static System.Int32 DOPause(UnityEngine.Audio.AudioMixer target); // 0x06001162
        public static System.Int32 DOPlay(UnityEngine.Audio.AudioMixer target); // 0x06001163
        public static System.Int32 DOPlayBackwards(UnityEngine.Audio.AudioMixer target); // 0x06001164
        public static System.Int32 DOPlayForward(UnityEngine.Audio.AudioMixer target); // 0x06001165
        public static System.Int32 DORestart(UnityEngine.Audio.AudioMixer target); // 0x06001166
        public static System.Int32 DORewind(UnityEngine.Audio.AudioMixer target); // 0x06001167
        public static System.Int32 DOSmoothRewind(UnityEngine.Audio.AudioMixer target); // 0x06001168
        public static System.Int32 DOTogglePause(UnityEngine.Audio.AudioMixer target); // 0x06001169

        // Token: 0x02000354 | TypeDefIndex: 14477
        private sealed class <>c__DisplayClass0_0
        {
            Type#28305 target; // 0x040009BD
            public System.Void .ctor(); // 0x0600116A
            internal System.Single <DOFade>b__0(); // 0x0600116B
            internal System.Void <DOFade>b__1(System.Single x); // 0x0600116C
        }

        // Token: 0x02000355 | TypeDefIndex: 14478
        private sealed class <>c__DisplayClass1_0
        {
            Type#28305 target; // 0x040009BE
            public System.Void .ctor(); // 0x0600116D
            internal System.Single <DOPitch>b__0(); // 0x0600116E
            internal System.Void <DOPitch>b__1(System.Single x); // 0x0600116F
        }

        // Token: 0x02000356 | TypeDefIndex: 14479
        private sealed class <>c__DisplayClass2_0
        {
            Type#28274 target; // 0x040009BF
            Type#45727 floatName; // 0x040009C0
            public System.Void .ctor(); // 0x06001170
            internal System.Single <DOSetFloat>b__0(); // 0x06001171
            internal System.Void <DOSetFloat>b__1(System.Single x); // 0x06001172
        }
    }

    // Token: 0x02000357 | TypeDefIndex: 14492
    public static class DOTweenModulePhysics
    {
        public static Type#22939 DOMove(UnityEngine.Rigidbody target, UnityEngine.Vector3 endValue, System.Single duration, Type#28971 snapping); // 0x06001173
        public static Type#22939 DOMoveX(UnityEngine.Rigidbody target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x06001174
        public static Type#22939 DOMoveY(UnityEngine.Rigidbody target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x06001175
        public static Type#22939 DOMoveZ(UnityEngine.Rigidbody target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x06001176
        public static Type#22928 DORotate(UnityEngine.Rigidbody target, UnityEngine.Vector3 endValue, System.Single duration, Type#43851 mode); // 0x06001177
        public static Type#22928 DOLookAt(UnityEngine.Rigidbody target, UnityEngine.Vector3 towards, System.Single duration, Type#28415 axisConstraint, Type#19249 up); // 0x06001178
        public static DG.Tweening.Sequence DOJump(UnityEngine.Rigidbody target, UnityEngine.Vector3 endValue, System.Single jumpPower, System.Int32 numJumps, System.Single duration, Type#28971 snapping); // 0x06001179
        public static Type#22938 DOPath(UnityEngine.Rigidbody target, Type#26850 path, System.Single duration, Type#41795 pathType, Type#41788 pathMode, Type#38122 resolution, Type#19044 gizmoColor); // 0x0600117A
        public static Type#22938 DOLocalPath(UnityEngine.Rigidbody target, Type#26850 path, System.Single duration, Type#41795 pathType, Type#41788 pathMode, Type#38122 resolution, Type#19044 gizmoColor); // 0x0600117B
        internal static Type#22938 DOPath(UnityEngine.Rigidbody target, DG.Tweening.Plugins.Core.PathCore.Path path, System.Single duration, Type#41788 pathMode); // 0x0600117C
        internal static Type#22938 DOLocalPath(UnityEngine.Rigidbody target, DG.Tweening.Plugins.Core.PathCore.Path path, System.Single duration, Type#41788 pathMode); // 0x0600117D

        // Token: 0x02000358 | TypeDefIndex: 14481
        private sealed class <>c__DisplayClass0_0
        {
            Type#43788 target; // 0x040009C1
            public System.Void .ctor(); // 0x0600117E
            internal UnityEngine.Vector3 <DOMove>b__0(); // 0x0600117F
        }

        // Token: 0x02000359 | TypeDefIndex: 14482
        private sealed class <>c__DisplayClass10_0
        {
            Type#47191 trans; // 0x040009C2
            Type#43788 target; // 0x040009C3
            public System.Void .ctor(); // 0x06001180
            internal UnityEngine.Vector3 <DOLocalPath>b__0(); // 0x06001181
            internal System.Void <DOLocalPath>b__1(UnityEngine.Vector3 x); // 0x06001182
        }

        // Token: 0x0200035A | TypeDefIndex: 14483
        private sealed class <>c__DisplayClass1_0
        {
            Type#43788 target; // 0x040009C4
            public System.Void .ctor(); // 0x06001183
            internal UnityEngine.Vector3 <DOMoveX>b__0(); // 0x06001184
        }

        // Token: 0x0200035B | TypeDefIndex: 14484
        private sealed class <>c__DisplayClass2_0
        {
            Type#43788 target; // 0x040009C5
            public System.Void .ctor(); // 0x06001185
            internal UnityEngine.Vector3 <DOMoveY>b__0(); // 0x06001186
        }

        // Token: 0x0200035C | TypeDefIndex: 14485
        private sealed class <>c__DisplayClass3_0
        {
            Type#43788 target; // 0x040009C6
            public System.Void .ctor(); // 0x06001187
            internal UnityEngine.Vector3 <DOMoveZ>b__0(); // 0x06001188
        }

        // Token: 0x0200035D | TypeDefIndex: 14486
        private sealed class <>c__DisplayClass4_0
        {
            Type#43788 target; // 0x040009C7
            public System.Void .ctor(); // 0x06001189
            internal UnityEngine.Quaternion <DORotate>b__0(); // 0x0600118A
        }

        // Token: 0x0200035E | TypeDefIndex: 14487
        private sealed class <>c__DisplayClass5_0
        {
            Type#43788 target; // 0x040009C8
            public System.Void .ctor(); // 0x0600118B
            internal UnityEngine.Quaternion <DOLookAt>b__0(); // 0x0600118C
        }

        // Token: 0x0200035F | TypeDefIndex: 14488
        private sealed class <>c__DisplayClass6_0
        {
            Type#43788 target; // 0x040009C9
            Type#44809 startPosY; // 0x040009CA
            Type#28953 offsetYSet; // 0x040009CB
            Type#44809 offsetY; // 0x040009CC
            Type#44414 s; // 0x040009CD
            Type#49110 endValue; // 0x040009CE
            Type#47401 yTween; // 0x040009CF
            public System.Void .ctor(); // 0x0600118D
            internal UnityEngine.Vector3 <DOJump>b__0(); // 0x0600118E
            internal System.Void <DOJump>b__1(); // 0x0600118F
            internal UnityEngine.Vector3 <DOJump>b__2(); // 0x06001190
            internal UnityEngine.Vector3 <DOJump>b__3(); // 0x06001191
            internal System.Void <DOJump>b__4(); // 0x06001192
        }

        // Token: 0x02000360 | TypeDefIndex: 14489
        private sealed class <>c__DisplayClass7_0
        {
            Type#43788 target; // 0x040009D0
            public System.Void .ctor(); // 0x06001193
            internal UnityEngine.Vector3 <DOPath>b__0(); // 0x06001194
        }

        // Token: 0x02000361 | TypeDefIndex: 14490
        private sealed class <>c__DisplayClass8_0
        {
            Type#47191 trans; // 0x040009D1
            Type#43788 target; // 0x040009D2
            public System.Void .ctor(); // 0x06001195
            internal UnityEngine.Vector3 <DOLocalPath>b__0(); // 0x06001196
            internal System.Void <DOLocalPath>b__1(UnityEngine.Vector3 x); // 0x06001197
        }

        // Token: 0x02000362 | TypeDefIndex: 14491
        private sealed class <>c__DisplayClass9_0
        {
            Type#43788 target; // 0x040009D3
            public System.Void .ctor(); // 0x06001198
            internal UnityEngine.Vector3 <DOPath>b__0(); // 0x06001199
        }
    }

    // Token: 0x02000363 | TypeDefIndex: 14498
    public static class DOTweenModulePhysics2D
    {
        public static Type#22936 DOMove(UnityEngine.Rigidbody2D target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x0600119A
        public static Type#22936 DOMoveX(UnityEngine.Rigidbody2D target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x0600119B
        public static Type#22936 DOMoveY(UnityEngine.Rigidbody2D target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x0600119C
        public static Type#22932 DORotate(UnityEngine.Rigidbody2D target, System.Single endValue, System.Single duration); // 0x0600119D
        public static DG.Tweening.Sequence DOJump(UnityEngine.Rigidbody2D target, UnityEngine.Vector2 endValue, System.Single jumpPower, System.Int32 numJumps, System.Single duration, Type#28971 snapping); // 0x0600119E

        // Token: 0x02000364 | TypeDefIndex: 14493
        private sealed class <>c__DisplayClass0_0
        {
            Type#43791 target; // 0x040009D4
            public System.Void .ctor(); // 0x0600119F
            internal UnityEngine.Vector2 <DOMove>b__0(); // 0x060011A0
        }

        // Token: 0x02000365 | TypeDefIndex: 14494
        private sealed class <>c__DisplayClass1_0
        {
            Type#43791 target; // 0x040009D5
            public System.Void .ctor(); // 0x060011A1
            internal UnityEngine.Vector2 <DOMoveX>b__0(); // 0x060011A2
        }

        // Token: 0x02000366 | TypeDefIndex: 14495
        private sealed class <>c__DisplayClass2_0
        {
            Type#43791 target; // 0x040009D6
            public System.Void .ctor(); // 0x060011A3
            internal UnityEngine.Vector2 <DOMoveY>b__0(); // 0x060011A4
        }

        // Token: 0x02000367 | TypeDefIndex: 14496
        private sealed class <>c__DisplayClass3_0
        {
            Type#43791 target; // 0x040009D7
            public System.Void .ctor(); // 0x060011A5
            internal System.Single <DORotate>b__0(); // 0x060011A6
        }

        // Token: 0x02000368 | TypeDefIndex: 14497
        private sealed class <>c__DisplayClass4_0
        {
            Type#43791 target; // 0x040009D8
            Type#44809 startPosY; // 0x040009D9
            Type#28953 offsetYSet; // 0x040009DA
            Type#44809 offsetY; // 0x040009DB
            Type#44414 s; // 0x040009DC
            Type#49078 endValue; // 0x040009DD
            Type#47401 yTween; // 0x040009DE
            public System.Void .ctor(); // 0x060011A7
            internal UnityEngine.Vector2 <DOJump>b__0(); // 0x060011A8
            internal System.Void <DOJump>b__1(UnityEngine.Vector2 x); // 0x060011A9
            internal System.Void <DOJump>b__2(); // 0x060011AA
            internal UnityEngine.Vector2 <DOJump>b__3(); // 0x060011AB
            internal System.Void <DOJump>b__4(UnityEngine.Vector2 x); // 0x060011AC
            internal System.Void <DOJump>b__5(); // 0x060011AD
        }
    }

    // Token: 0x02000369 | TypeDefIndex: 14502
    public static class DOTweenModuleSprite
    {
        public static Type#22921 DOColor(UnityEngine.SpriteRenderer target, UnityEngine.Color endValue, System.Single duration); // 0x060011AE
        public static Type#22921 DOFade(UnityEngine.SpriteRenderer target, System.Single endValue, System.Single duration); // 0x060011AF
        public static DG.Tweening.Sequence DOGradientColor(UnityEngine.SpriteRenderer target, UnityEngine.Gradient gradient, System.Single duration); // 0x060011B0
        public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.SpriteRenderer target, UnityEngine.Color endValue, System.Single duration); // 0x060011B1

        // Token: 0x0200036A | TypeDefIndex: 14499
        private sealed class <>c__DisplayClass0_0
        {
            Type#45312 target; // 0x040009DF
            public System.Void .ctor(); // 0x060011B2
            internal UnityEngine.Color <DOColor>b__0(); // 0x060011B3
            internal System.Void <DOColor>b__1(UnityEngine.Color x); // 0x060011B4
        }

        // Token: 0x0200036B | TypeDefIndex: 14500
        private sealed class <>c__DisplayClass1_0
        {
            Type#45312 target; // 0x040009E0
            public System.Void .ctor(); // 0x060011B5
            internal UnityEngine.Color <DOFade>b__0(); // 0x060011B6
            internal System.Void <DOFade>b__1(UnityEngine.Color x); // 0x060011B7
        }

        // Token: 0x0200036C | TypeDefIndex: 14501
        private sealed class <>c__DisplayClass3_0
        {
            Type#30102 to; // 0x040009E1
            Type#45312 target; // 0x040009E2
            public System.Void .ctor(); // 0x060011B8
            internal UnityEngine.Color <DOBlendableColor>b__0(); // 0x060011B9
            internal System.Void <DOBlendableColor>b__1(UnityEngine.Color x); // 0x060011BA
        }
    }

    // Token: 0x0200036D | TypeDefIndex: 14543
    public static class DOTweenModuleUI
    {
        public static Type#22932 DOFade(UnityEngine.CanvasGroup target, System.Single endValue, System.Single duration); // 0x060011BB
        public static Type#22921 DOColor(UnityEngine.UI.Graphic target, UnityEngine.Color endValue, System.Single duration); // 0x060011BC
        public static Type#22921 DOFade(UnityEngine.UI.Graphic target, System.Single endValue, System.Single duration); // 0x060011BD
        public static Type#22921 DOColor(UnityEngine.UI.Image target, UnityEngine.Color endValue, System.Single duration); // 0x060011BE
        public static Type#22921 DOFade(UnityEngine.UI.Image target, System.Single endValue, System.Single duration); // 0x060011BF
        public static Type#22932 DOFillAmount(UnityEngine.UI.Image target, System.Single endValue, System.Single duration); // 0x060011C0
        public static DG.Tweening.Sequence DOGradientColor(UnityEngine.UI.Image target, UnityEngine.Gradient gradient, System.Single duration); // 0x060011C1
        public static Type#22936 DOFlexibleSize(UnityEngine.UI.LayoutElement target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011C2
        public static Type#22936 DOMinSize(UnityEngine.UI.LayoutElement target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011C3
        public static Type#22936 DOPreferredSize(UnityEngine.UI.LayoutElement target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011C4
        public static Type#22921 DOColor(UnityEngine.UI.Outline target, UnityEngine.Color endValue, System.Single duration); // 0x060011C5
        public static Type#22921 DOFade(UnityEngine.UI.Outline target, System.Single endValue, System.Single duration); // 0x060011C6
        public static Type#22936 DOScale(UnityEngine.UI.Outline target, UnityEngine.Vector2 endValue, System.Single duration); // 0x060011C7
        public static Type#22936 DOAnchorPos(UnityEngine.RectTransform target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011C8
        public static Type#22936 DOAnchorPosX(UnityEngine.RectTransform target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011C9
        public static Type#22936 DOAnchorPosY(UnityEngine.RectTransform target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011CA
        public static Type#22939 DOAnchorPos3D(UnityEngine.RectTransform target, UnityEngine.Vector3 endValue, System.Single duration, Type#28971 snapping); // 0x060011CB
        public static Type#22939 DOAnchorPos3DX(UnityEngine.RectTransform target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011CC
        public static Type#22939 DOAnchorPos3DY(UnityEngine.RectTransform target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011CD
        public static Type#22939 DOAnchorPos3DZ(UnityEngine.RectTransform target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011CE
        public static Type#22936 DOAnchorMax(UnityEngine.RectTransform target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011CF
        public static Type#22936 DOAnchorMin(UnityEngine.RectTransform target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011D0
        public static Type#22936 DOPivot(UnityEngine.RectTransform target, UnityEngine.Vector2 endValue, System.Single duration); // 0x060011D1
        public static Type#22936 DOPivotX(UnityEngine.RectTransform target, System.Single endValue, System.Single duration); // 0x060011D2
        public static Type#22936 DOPivotY(UnityEngine.RectTransform target, System.Single endValue, System.Single duration); // 0x060011D3
        public static Type#22936 DOSizeDelta(UnityEngine.RectTransform target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011D4
        public static DG.Tweening.Tweener DOPunchAnchorPos(UnityEngine.RectTransform target, UnityEngine.Vector2 punch, System.Single duration, Type#38122 vibrato, Type#44821 elasticity, Type#28971 snapping); // 0x060011D5
        public static DG.Tweening.Tweener DOShakeAnchorPos(UnityEngine.RectTransform target, System.Single duration, Type#44821 strength, Type#38122 vibrato, Type#44821 randomness, Type#28971 snapping, Type#28971 fadeOut); // 0x060011D6
        public static DG.Tweening.Tweener DOShakeAnchorPos(UnityEngine.RectTransform target, System.Single duration, UnityEngine.Vector2 strength, Type#38122 vibrato, Type#44821 randomness, Type#28971 snapping, Type#28971 fadeOut); // 0x060011D7
        public static DG.Tweening.Sequence DOJumpAnchorPos(UnityEngine.RectTransform target, UnityEngine.Vector2 endValue, System.Single jumpPower, System.Int32 numJumps, System.Single duration, Type#28971 snapping); // 0x060011D8
        public static DG.Tweening.Tweener DONormalizedPos(UnityEngine.UI.ScrollRect target, UnityEngine.Vector2 endValue, System.Single duration, Type#28971 snapping); // 0x060011D9
        public static DG.Tweening.Tweener DOHorizontalNormalizedPos(UnityEngine.UI.ScrollRect target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011DA
        public static DG.Tweening.Tweener DOVerticalNormalizedPos(UnityEngine.UI.ScrollRect target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011DB
        public static Type#22932 DOValue(UnityEngine.UI.Slider target, System.Single endValue, System.Single duration, Type#28971 snapping); // 0x060011DC
        public static Type#22921 DOColor(UnityEngine.UI.Text target, UnityEngine.Color endValue, System.Single duration); // 0x060011DD
        public static Type#22921 DOFade(UnityEngine.UI.Text target, System.Single endValue, System.Single duration); // 0x060011DE
        public static Type#22933 DOText(UnityEngine.UI.Text target, System.String endValue, System.Single duration, Type#28971 richTextEnabled, Type#44185 scrambleMode, Type#45742 scrambleChars); // 0x060011DF
        public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.UI.Graphic target, UnityEngine.Color endValue, System.Single duration); // 0x060011E0
        public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.UI.Image target, UnityEngine.Color endValue, System.Single duration); // 0x060011E1
        public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.UI.Text target, UnityEngine.Color endValue, System.Single duration); // 0x060011E2

        // Token: 0x0200036E | TypeDefIndex: 14503
        public static class Utils
        {
            public static UnityEngine.Vector2 SwitchToRectTransform(UnityEngine.RectTransform from, UnityEngine.RectTransform to); // 0x060011E3
        }

        // Token: 0x0200036F | TypeDefIndex: 14504
        private sealed class <>c__DisplayClass0_0
        {
            Type#29439 target; // 0x040009E3
            public System.Void .ctor(); // 0x060011E4
            internal System.Single <DOFade>b__0(); // 0x060011E5
            internal System.Void <DOFade>b__1(System.Single x); // 0x060011E6
        }

        // Token: 0x02000370 | TypeDefIndex: 14505
        private sealed class <>c__DisplayClass10_0
        {
            Type#41558 target; // 0x040009E4
            public System.Void .ctor(); // 0x060011E7
            internal UnityEngine.Color <DOColor>b__0(); // 0x060011E8
            internal System.Void <DOColor>b__1(UnityEngine.Color x); // 0x060011E9
        }

        // Token: 0x02000371 | TypeDefIndex: 14506
        private sealed class <>c__DisplayClass11_0
        {
            Type#41558 target; // 0x040009E5
            public System.Void .ctor(); // 0x060011EA
            internal UnityEngine.Color <DOFade>b__0(); // 0x060011EB
            internal System.Void <DOFade>b__1(UnityEngine.Color x); // 0x060011EC
        }

        // Token: 0x02000372 | TypeDefIndex: 14507
        private sealed class <>c__DisplayClass12_0
        {
            Type#41558 target; // 0x040009E6
            public System.Void .ctor(); // 0x060011ED
            internal UnityEngine.Vector2 <DOScale>b__0(); // 0x060011EE
            internal System.Void <DOScale>b__1(UnityEngine.Vector2 x); // 0x060011EF
        }

        // Token: 0x02000373 | TypeDefIndex: 14508
        private sealed class <>c__DisplayClass13_0
        {
            Type#43255 target; // 0x040009E7
            public System.Void .ctor(); // 0x060011F0
            internal UnityEngine.Vector2 <DOAnchorPos>b__0(); // 0x060011F1
            internal System.Void <DOAnchorPos>b__1(UnityEngine.Vector2 x); // 0x060011F2
        }

        // Token: 0x02000374 | TypeDefIndex: 14509
        private sealed class <>c__DisplayClass14_0
        {
            Type#43255 target; // 0x040009E8
            public System.Void .ctor(); // 0x060011F3
            internal UnityEngine.Vector2 <DOAnchorPosX>b__0(); // 0x060011F4
            internal System.Void <DOAnchorPosX>b__1(UnityEngine.Vector2 x); // 0x060011F5
        }

        // Token: 0x02000375 | TypeDefIndex: 14510
        private sealed class <>c__DisplayClass15_0
        {
            Type#43255 target; // 0x040009E9
            public System.Void .ctor(); // 0x060011F6
            internal UnityEngine.Vector2 <DOAnchorPosY>b__0(); // 0x060011F7
            internal System.Void <DOAnchorPosY>b__1(UnityEngine.Vector2 x); // 0x060011F8
        }

        // Token: 0x02000376 | TypeDefIndex: 14511
        private sealed class <>c__DisplayClass16_0
        {
            Type#43255 target; // 0x040009EA
            public System.Void .ctor(); // 0x060011F9
            internal UnityEngine.Vector3 <DOAnchorPos3D>b__0(); // 0x060011FA
            internal System.Void <DOAnchorPos3D>b__1(UnityEngine.Vector3 x); // 0x060011FB
        }

        // Token: 0x02000377 | TypeDefIndex: 14512
        private sealed class <>c__DisplayClass17_0
        {
            Type#43255 target; // 0x040009EB
            public System.Void .ctor(); // 0x060011FC
            internal UnityEngine.Vector3 <DOAnchorPos3DX>b__0(); // 0x060011FD
            internal System.Void <DOAnchorPos3DX>b__1(UnityEngine.Vector3 x); // 0x060011FE
        }

        // Token: 0x02000378 | TypeDefIndex: 14513
        private sealed class <>c__DisplayClass18_0
        {
            Type#43255 target; // 0x040009EC
            public System.Void .ctor(); // 0x060011FF
            internal UnityEngine.Vector3 <DOAnchorPos3DY>b__0(); // 0x06001200
            internal System.Void <DOAnchorPos3DY>b__1(UnityEngine.Vector3 x); // 0x06001201
        }

        // Token: 0x02000379 | TypeDefIndex: 14514
        private sealed class <>c__DisplayClass19_0
        {
            Type#43255 target; // 0x040009ED
            public System.Void .ctor(); // 0x06001202
            internal UnityEngine.Vector3 <DOAnchorPos3DZ>b__0(); // 0x06001203
            internal System.Void <DOAnchorPos3DZ>b__1(UnityEngine.Vector3 x); // 0x06001204
        }

        // Token: 0x0200037A | TypeDefIndex: 14515
        private sealed class <>c__DisplayClass1_0
        {
            Type#34486 target; // 0x040009EE
            public System.Void .ctor(); // 0x06001205
            internal UnityEngine.Color <DOColor>b__0(); // 0x06001206
            internal System.Void <DOColor>b__1(UnityEngine.Color x); // 0x06001207
        }

        // Token: 0x0200037B | TypeDefIndex: 14516
        private sealed class <>c__DisplayClass20_0
        {
            Type#43255 target; // 0x040009EF
            public System.Void .ctor(); // 0x06001208
            internal UnityEngine.Vector2 <DOAnchorMax>b__0(); // 0x06001209
            internal System.Void <DOAnchorMax>b__1(UnityEngine.Vector2 x); // 0x0600120A
        }

        // Token: 0x0200037C | TypeDefIndex: 14517
        private sealed class <>c__DisplayClass21_0
        {
            Type#43255 target; // 0x040009F0
            public System.Void .ctor(); // 0x0600120B
            internal UnityEngine.Vector2 <DOAnchorMin>b__0(); // 0x0600120C
            internal System.Void <DOAnchorMin>b__1(UnityEngine.Vector2 x); // 0x0600120D
        }

        // Token: 0x0200037D | TypeDefIndex: 14518
        private sealed class <>c__DisplayClass22_0
        {
            Type#43255 target; // 0x040009F1
            public System.Void .ctor(); // 0x0600120E
            internal UnityEngine.Vector2 <DOPivot>b__0(); // 0x0600120F
            internal System.Void <DOPivot>b__1(UnityEngine.Vector2 x); // 0x06001210
        }

        // Token: 0x0200037E | TypeDefIndex: 14519
        private sealed class <>c__DisplayClass23_0
        {
            Type#43255 target; // 0x040009F2
            public System.Void .ctor(); // 0x06001211
            internal UnityEngine.Vector2 <DOPivotX>b__0(); // 0x06001212
            internal System.Void <DOPivotX>b__1(UnityEngine.Vector2 x); // 0x06001213
        }

        // Token: 0x0200037F | TypeDefIndex: 14520
        private sealed class <>c__DisplayClass24_0
        {
            Type#43255 target; // 0x040009F3
            public System.Void .ctor(); // 0x06001214
            internal UnityEngine.Vector2 <DOPivotY>b__0(); // 0x06001215
            internal System.Void <DOPivotY>b__1(UnityEngine.Vector2 x); // 0x06001216
        }

        // Token: 0x02000380 | TypeDefIndex: 14521
        private sealed class <>c__DisplayClass25_0
        {
            Type#43255 target; // 0x040009F4
            public System.Void .ctor(); // 0x06001217
            internal UnityEngine.Vector2 <DOSizeDelta>b__0(); // 0x06001218
            internal System.Void <DOSizeDelta>b__1(UnityEngine.Vector2 x); // 0x06001219
        }

        // Token: 0x02000381 | TypeDefIndex: 14522
        private sealed class <>c__DisplayClass26_0
        {
            Type#43255 target; // 0x040009F5
            public System.Void .ctor(); // 0x0600121A
            internal UnityEngine.Vector3 <DOPunchAnchorPos>b__0(); // 0x0600121B
            internal System.Void <DOPunchAnchorPos>b__1(UnityEngine.Vector3 x); // 0x0600121C
        }

        // Token: 0x02000382 | TypeDefIndex: 14523
        private sealed class <>c__DisplayClass27_0
        {
            Type#43255 target; // 0x040009F6
            public System.Void .ctor(); // 0x0600121D
            internal UnityEngine.Vector3 <DOShakeAnchorPos>b__0(); // 0x0600121E
            internal System.Void <DOShakeAnchorPos>b__1(UnityEngine.Vector3 x); // 0x0600121F
        }

        // Token: 0x02000383 | TypeDefIndex: 14524
        private sealed class <>c__DisplayClass28_0
        {
            Type#43255 target; // 0x040009F7
            public System.Void .ctor(); // 0x06001220
            internal UnityEngine.Vector3 <DOShakeAnchorPos>b__0(); // 0x06001221
            internal System.Void <DOShakeAnchorPos>b__1(UnityEngine.Vector3 x); // 0x06001222
        }

        // Token: 0x02000384 | TypeDefIndex: 14525
        private sealed class <>c__DisplayClass29_0
        {
            Type#43255 target; // 0x040009F8
            Type#44809 startPosY; // 0x040009F9
            Type#28953 offsetYSet; // 0x040009FA
            Type#44809 offsetY; // 0x040009FB
            Type#44414 s; // 0x040009FC
            Type#49078 endValue; // 0x040009FD
            public System.Void .ctor(); // 0x06001223
            internal UnityEngine.Vector2 <DOJumpAnchorPos>b__0(); // 0x06001224
            internal System.Void <DOJumpAnchorPos>b__1(UnityEngine.Vector2 x); // 0x06001225
            internal System.Void <DOJumpAnchorPos>b__2(); // 0x06001226
            internal UnityEngine.Vector2 <DOJumpAnchorPos>b__3(); // 0x06001227
            internal System.Void <DOJumpAnchorPos>b__4(UnityEngine.Vector2 x); // 0x06001228
            internal System.Void <DOJumpAnchorPos>b__5(); // 0x06001229
        }

        // Token: 0x02000385 | TypeDefIndex: 14526
        private sealed class <>c__DisplayClass2_0
        {
            Type#34486 target; // 0x040009FE
            public System.Void .ctor(); // 0x0600122A
            internal UnityEngine.Color <DOFade>b__0(); // 0x0600122B
            internal System.Void <DOFade>b__1(UnityEngine.Color x); // 0x0600122C
        }

        // Token: 0x02000386 | TypeDefIndex: 14527
        private sealed class <>c__DisplayClass30_0
        {
            Type#44226 target; // 0x040009FF
            public System.Void .ctor(); // 0x0600122D
            internal UnityEngine.Vector2 <DONormalizedPos>b__0(); // 0x0600122E
            internal System.Void <DONormalizedPos>b__1(UnityEngine.Vector2 x); // 0x0600122F
        }

        // Token: 0x02000387 | TypeDefIndex: 14528
        private sealed class <>c__DisplayClass31_0
        {
            Type#44226 target; // 0x04000A00
            public System.Void .ctor(); // 0x06001230
            internal System.Single <DOHorizontalNormalizedPos>b__0(); // 0x06001231
            internal System.Void <DOHorizontalNormalizedPos>b__1(System.Single x); // 0x06001232
        }

        // Token: 0x02000388 | TypeDefIndex: 14529
        private sealed class <>c__DisplayClass32_0
        {
            Type#44226 target; // 0x04000A01
            public System.Void .ctor(); // 0x06001233
            internal System.Single <DOVerticalNormalizedPos>b__0(); // 0x06001234
            internal System.Void <DOVerticalNormalizedPos>b__1(System.Single x); // 0x06001235
        }

        // Token: 0x02000389 | TypeDefIndex: 14530
        private sealed class <>c__DisplayClass33_0
        {
            Type#44946 target; // 0x04000A02
            public System.Void .ctor(); // 0x06001236
            internal System.Single <DOValue>b__0(); // 0x06001237
            internal System.Void <DOValue>b__1(System.Single x); // 0x06001238
        }

        // Token: 0x0200038A | TypeDefIndex: 14531
        private sealed class <>c__DisplayClass34_0
        {
            Type#46463 target; // 0x04000A03
            public System.Void .ctor(); // 0x06001239
            internal UnityEngine.Color <DOColor>b__0(); // 0x0600123A
            internal System.Void <DOColor>b__1(UnityEngine.Color x); // 0x0600123B
        }

        // Token: 0x0200038B | TypeDefIndex: 14532
        private sealed class <>c__DisplayClass35_0
        {
            Type#46463 target; // 0x04000A04
            public System.Void .ctor(); // 0x0600123C
            internal UnityEngine.Color <DOFade>b__0(); // 0x0600123D
            internal System.Void <DOFade>b__1(UnityEngine.Color x); // 0x0600123E
        }

        // Token: 0x0200038C | TypeDefIndex: 14533
        private sealed class <>c__DisplayClass36_0
        {
            Type#46463 target; // 0x04000A05
            public System.Void .ctor(); // 0x0600123F
            internal System.String <DOText>b__0(); // 0x06001240
            internal System.Void <DOText>b__1(System.String x); // 0x06001241
        }

        // Token: 0x0200038D | TypeDefIndex: 14534
        private sealed class <>c__DisplayClass37_0
        {
            Type#30102 to; // 0x04000A06
            Type#34486 target; // 0x04000A07
            public System.Void .ctor(); // 0x06001242
            internal UnityEngine.Color <DOBlendableColor>b__0(); // 0x06001243
            internal System.Void <DOBlendableColor>b__1(UnityEngine.Color x); // 0x06001244
        }

        // Token: 0x0200038E | TypeDefIndex: 14535
        private sealed class <>c__DisplayClass38_0
        {
            Type#30102 to; // 0x04000A08
            Type#37628 target; // 0x04000A09
            public System.Void .ctor(); // 0x06001245
            internal UnityEngine.Color <DOBlendableColor>b__0(); // 0x06001246
            internal System.Void <DOBlendableColor>b__1(UnityEngine.Color x); // 0x06001247
        }

        // Token: 0x0200038F | TypeDefIndex: 14536
        private sealed class <>c__DisplayClass39_0
        {
            Type#30102 to; // 0x04000A0A
            Type#46463 target; // 0x04000A0B
            public System.Void .ctor(); // 0x06001248
            internal UnityEngine.Color <DOBlendableColor>b__0(); // 0x06001249
            internal System.Void <DOBlendableColor>b__1(UnityEngine.Color x); // 0x0600124A
        }

        // Token: 0x02000390 | TypeDefIndex: 14537
        private sealed class <>c__DisplayClass3_0
        {
            Type#37628 target; // 0x04000A0C
            public System.Void .ctor(); // 0x0600124B
            internal UnityEngine.Color <DOColor>b__0(); // 0x0600124C
            internal System.Void <DOColor>b__1(UnityEngine.Color x); // 0x0600124D
        }

        // Token: 0x02000391 | TypeDefIndex: 14538
        private sealed class <>c__DisplayClass4_0
        {
            Type#37628 target; // 0x04000A0D
            public System.Void .ctor(); // 0x0600124E
            internal UnityEngine.Color <DOFade>b__0(); // 0x0600124F
            internal System.Void <DOFade>b__1(UnityEngine.Color x); // 0x06001250
        }

        // Token: 0x02000392 | TypeDefIndex: 14539
        private sealed class <>c__DisplayClass5_0
        {
            Type#37628 target; // 0x04000A0E
            public System.Void .ctor(); // 0x06001251
            internal System.Single <DOFillAmount>b__0(); // 0x06001252
            internal System.Void <DOFillAmount>b__1(System.Single x); // 0x06001253
        }

        // Token: 0x02000393 | TypeDefIndex: 14540
        private sealed class <>c__DisplayClass7_0
        {
            Type#38846 target; // 0x04000A0F
            public System.Void .ctor(); // 0x06001254
            internal UnityEngine.Vector2 <DOFlexibleSize>b__0(); // 0x06001255
            internal System.Void <DOFlexibleSize>b__1(UnityEngine.Vector2 x); // 0x06001256
        }

        // Token: 0x02000394 | TypeDefIndex: 14541
        private sealed class <>c__DisplayClass8_0
        {
            Type#38846 target; // 0x04000A10
            public System.Void .ctor(); // 0x06001257
            internal UnityEngine.Vector2 <DOMinSize>b__0(); // 0x06001258
            internal System.Void <DOMinSize>b__1(UnityEngine.Vector2 x); // 0x06001259
        }

        // Token: 0x02000395 | TypeDefIndex: 14542
        private sealed class <>c__DisplayClass9_0
        {
            Type#38846 target; // 0x04000A11
            public System.Void .ctor(); // 0x0600125A
            internal UnityEngine.Vector2 <DOPreferredSize>b__0(); // 0x0600125B
            internal System.Void <DOPreferredSize>b__1(UnityEngine.Vector2 x); // 0x0600125C
        }
    }

    // Token: 0x02000396 | TypeDefIndex: 14546
    public static class DOTweenModuleUnityVersion
    {
        public static DG.Tweening.Sequence DOGradientColor(UnityEngine.Material target, UnityEngine.Gradient gradient, System.Single duration); // 0x0600125D
        public static DG.Tweening.Sequence DOGradientColor(UnityEngine.Material target, UnityEngine.Gradient gradient, System.String property, System.Single duration); // 0x0600125E
        public static UnityEngine.CustomYieldInstruction WaitForCompletion(DG.Tweening.Tween t, System.Boolean returnCustomYieldInstruction); // 0x0600125F
        public static UnityEngine.CustomYieldInstruction WaitForRewind(DG.Tweening.Tween t, System.Boolean returnCustomYieldInstruction); // 0x06001260
        public static UnityEngine.CustomYieldInstruction WaitForKill(DG.Tweening.Tween t, System.Boolean returnCustomYieldInstruction); // 0x06001261
        public static UnityEngine.CustomYieldInstruction WaitForElapsedLoops(DG.Tweening.Tween t, System.Int32 elapsedLoops, System.Boolean returnCustomYieldInstruction); // 0x06001262
        public static UnityEngine.CustomYieldInstruction WaitForPosition(DG.Tweening.Tween t, System.Single position, System.Boolean returnCustomYieldInstruction); // 0x06001263
        public static UnityEngine.CustomYieldInstruction WaitForStart(DG.Tweening.Tween t, System.Boolean returnCustomYieldInstruction); // 0x06001264
        public static Type#22936 DOOffset(UnityEngine.Material target, UnityEngine.Vector2 endValue, System.Int32 propertyID, System.Single duration); // 0x06001265
        public static Type#22936 DOTiling(UnityEngine.Material target, UnityEngine.Vector2 endValue, System.Int32 propertyID, System.Single duration); // 0x06001266

        // Token: 0x02000397 | TypeDefIndex: 14544
        private sealed class <>c__DisplayClass8_0
        {
            Type#39872 target; // 0x04000A12
            Type#38105 propertyID; // 0x04000A13
            public System.Void .ctor(); // 0x06001267
            internal UnityEngine.Vector2 <DOOffset>b__0(); // 0x06001268
            internal System.Void <DOOffset>b__1(UnityEngine.Vector2 x); // 0x06001269
        }

        // Token: 0x02000398 | TypeDefIndex: 14545
        private sealed class <>c__DisplayClass9_0
        {
            Type#39872 target; // 0x04000A14
            Type#38105 propertyID; // 0x04000A15
            public System.Void .ctor(); // 0x0600126A
            internal UnityEngine.Vector2 <DOTiling>b__0(); // 0x0600126B
            internal System.Void <DOTiling>b__1(UnityEngine.Vector2 x); // 0x0600126C
        }
    }

    // Token: 0x02000399 | TypeDefIndex: 14553
    public static class DOTweenCYInstruction
    {

        // Token: 0x0200039A | TypeDefIndex: 14547
        public class WaitForCompletion : UnityEngine.CustomYieldInstruction
        {
            Type#47402 t; // 0x04000A16
            System.Boolean keepWaiting { get; } // 0x1700013B
            public virtual System.Boolean get_keepWaiting(); // 0x0600126D
            public System.Void .ctor(DG.Tweening.Tween tween); // 0x0600126E
        }

        // Token: 0x0200039B | TypeDefIndex: 14548
        public class WaitForRewind : UnityEngine.CustomYieldInstruction
        {
            Type#47402 t; // 0x04000A17
            System.Boolean keepWaiting { get; } // 0x1700013C
            public virtual System.Boolean get_keepWaiting(); // 0x0600126F
            public System.Void .ctor(DG.Tweening.Tween tween); // 0x06001270
        }

        // Token: 0x0200039C | TypeDefIndex: 14549
        public class WaitForKill : UnityEngine.CustomYieldInstruction
        {
            Type#47402 t; // 0x04000A18
            System.Boolean keepWaiting { get; } // 0x1700013D
            public virtual System.Boolean get_keepWaiting(); // 0x06001271
            public System.Void .ctor(DG.Tweening.Tween tween); // 0x06001272
        }

        // Token: 0x0200039D | TypeDefIndex: 14550
        public class WaitForElapsedLoops : UnityEngine.CustomYieldInstruction
        {
            Type#47402 t; // 0x04000A19
            Type#38110 elapsedLoops; // 0x04000A1A
            System.Boolean keepWaiting { get; } // 0x1700013E
            public virtual System.Boolean get_keepWaiting(); // 0x06001273
            public System.Void .ctor(DG.Tweening.Tween tween, System.Int32 elapsedLoops); // 0x06001274
        }

        // Token: 0x0200039E | TypeDefIndex: 14551
        public class WaitForPosition : UnityEngine.CustomYieldInstruction
        {
            Type#47402 t; // 0x04000A1B
            Type#44814 position; // 0x04000A1C
            System.Boolean keepWaiting { get; } // 0x1700013F
            public virtual System.Boolean get_keepWaiting(); // 0x06001275
            public System.Void .ctor(DG.Tweening.Tween tween, System.Single position); // 0x06001276
        }

        // Token: 0x0200039F | TypeDefIndex: 14552
        public class WaitForStart : UnityEngine.CustomYieldInstruction
        {
            Type#47402 t; // 0x04000A1D
            System.Boolean keepWaiting { get; } // 0x17000140
            public virtual System.Boolean get_keepWaiting(); // 0x06001277
            public System.Void .ctor(DG.Tweening.Tween tween); // 0x06001278
        }
    }

    // Token: 0x020003A0 | TypeDefIndex: 14555
    public static class DOTweenModuleUtils
    {
        Type#28954 _initialized; // 0x04000A1E
        public static System.Void Init(); // 0x06001279
        private static System.Void Preserver(); // 0x0600127A

        // Token: 0x020003A1 | TypeDefIndex: 14554
        public static class Physics
        {
            public static System.Void SetOrientationOnPath(DG.Tweening.Plugins.Options.PathOptions options, DG.Tweening.Tween t, UnityEngine.Quaternion newRot, UnityEngine.Transform trans); // 0x0600127B
            public static System.Boolean HasRigidbody2D(UnityEngine.Component target); // 0x0600127C
            public static System.Boolean HasRigidbody(UnityEngine.Component target); // 0x0600127D
            public static Type#22938 CreateDOTweenPathTween(UnityEngine.MonoBehaviour target, System.Boolean tweenRigidbody, System.Boolean isLocal, DG.Tweening.Plugins.Core.PathCore.Path path, System.Single duration, DG.Tweening.PathMode pathMode); // 0x0600127E
        }
    }

}