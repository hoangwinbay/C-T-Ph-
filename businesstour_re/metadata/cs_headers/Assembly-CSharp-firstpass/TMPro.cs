// Assembly: Assembly-CSharp-firstpass.dll

namespace TMPro
{
    // Token: 0x0200033E | TypeDefIndex: 14457
    public class CurvedTextMeshPro : UnityEngine.MonoBehaviour
    {
        Type#46188 m_TextComponent; // 0x0400090C
        Type#27740 VertexCurve; // 0x0400090D
        Type#44809 AngleMultiplier; // 0x0400090E
        Type#44809 SpeedMultiplier; // 0x0400090F
        Type#44809 CurveScale; // 0x04000910
        Type#44806 _curveScale; // 0x04000911
        private System.Void Awake(); // 0x060010AA
        private System.Void Start(); // 0x060010AB
        private UnityEngine.AnimationCurve CopyAnimationCurve(UnityEngine.AnimationCurve curve); // 0x060010AC
        private System.Collections.IEnumerator WarpText(); // 0x060010AD
        public System.Void .ctor(); // 0x060010AE

        // Token: 0x0200033F | TypeDefIndex: 14456
        private sealed class <WarpText>d__9 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x04000912
            Type#41085 <>2__current; // 0x04000913
            Type#30984 <>4__this; // 0x04000914
            Type#44806 <old_CurveScale>5__2; // 0x04000915
            Type#27738 <old_curve>5__3; // 0x04000916
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x1700012C
            System.Object System.Collections.IEnumerator.Current { get; } // 0x1700012D
            public System.Void .ctor(System.Int32 <>1__state); // 0x060010AF
            private virtual System.Void System.IDisposable.Dispose(); // 0x060010B0
            private virtual System.Boolean MoveNext(); // 0x060010B1
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060010B2
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060010B3
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060010B4
        }
    }

}