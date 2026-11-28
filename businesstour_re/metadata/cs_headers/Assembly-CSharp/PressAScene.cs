// Assembly: Assembly-CSharp.dll

namespace PressAScene
{
    // Token: 0x0200011E | TypeDefIndex: 285
    public class InitializerNull : PressAScene.PlatformInitializer
    {
        public System.Void .ctor(System.Action onInited); // 0x06000626
    }

    // Token: 0x0200011F | TypeDefIndex: 286
    public abstract class PlatformInitializer
    {
        Type#27435 _initedCallback; // 0x0400036D
        public System.Void .ctor(System.Action onInited); // 0x06000627
    }

    // Token: 0x02000120 | TypeDefIndex: 288
    public class PressASceneBoot : UnityEngine.MonoBehaviour, UnityEngine.EventSystems.IPointerClickHandler, UnityEngine.EventSystems.IEventSystemHandler, BusinessTour.ICoroutineManager
    {
        Type#33905 _defaultText; // 0x0400036E
        Type#33905 _playstationText; // 0x0400036F
        Type#27433 PointerClicked; // 0x04000370
        Type#27436 CatchPsUser; // 0x04000371
        Type#48068 _splashView; // 0x04000372
        Type#28954 _splashesShown; // 0x04000373
        event System.Action PointerClicked; // 0x1400001B
        public System.Void add_PointerClicked(System.Action value); // 0x06000628
        public System.Void remove_PointerClicked(System.Action value); // 0x06000629
        public virtual System.Void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600062A
        private System.Void Awake(); // 0x0600062B
        private System.Void Initialize(); // 0x0600062C
        private System.Void ShowSplashes(System.Action onShown); // 0x0600062D
        private System.Void GoToMainScene(); // 0x0600062E
        public System.Void .ctor(); // 0x0600062F
        private virtual UnityEngine.Coroutine BusinessTour.ICoroutineManager.StartCoroutine(System.Collections.IEnumerator enumerator); // 0x06000630
        private virtual System.Void BusinessTour.ICoroutineManager.StopCoroutine(UnityEngine.Coroutine coroutine); // 0x06000631

        // Token: 0x02000121 | TypeDefIndex: 287
        private sealed class <>c__DisplayClass11_0
        {
            Type#42484 <>4__this; // 0x04000374
            Type#27436 onShown; // 0x04000375
            public System.Void .ctor(); // 0x06000632
            internal System.Void <ShowSplashes>b__0(); // 0x06000633
            internal System.Void <ShowSplashes>b__1(); // 0x06000634
        }
    }

}