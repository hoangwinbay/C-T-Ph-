// Assembly: Assembly-CSharp-firstpass.dll

namespace UnityEngine.UI.Extensions
{
    // Token: 0x02000017 | TypeDefIndex: 13649
    public class UIParticleSystem : UnityEngine.UI.MaskableGraphic
    {
        Type#28953 fixedTime; // 0x040000AB
        Type#47189 _transform; // 0x040000AC
        Type#41739 pSystem; // 0x040000AD
        Type#27016 particles; // 0x040000AE
        Type#26810 _quad; // 0x040000AF
        Type#49139 imageUV; // 0x040000B0
        Type#55557 textureSheetAnimation; // 0x040000B1
        Type#38101 textureSheetAnimationFrames; // 0x040000B2
        Type#49075 textureSheetAnimationFrameSize; // 0x040000B3
        Type#41751 pRenderer; // 0x040000B4
        Type#39869 currentMaterial; // 0x040000B5
        Type#46683 currentTexture; // 0x040000B6
        Type#55549 mainModule; // 0x040000B7
        UnityEngine.Texture mainTexture { get; } // 0x17000007
        public virtual UnityEngine.Texture get_mainTexture(); // 0x06000176
        protected System.Boolean Initialize(); // 0x06000177
        protected virtual System.Void Awake(); // 0x06000178
        protected virtual System.Void OnPopulateMesh(UnityEngine.UI.VertexHelper vh); // 0x06000179
        private System.Void Update(); // 0x0600017A
        private System.Void LateUpdate(); // 0x0600017B
        public System.Void .ctor(); // 0x0600017C
    }

}