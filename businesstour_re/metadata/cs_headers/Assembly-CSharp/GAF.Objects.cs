// Assembly: Assembly-CSharp.dll

namespace GAF.Objects
{
    // Token: 0x020003BD | TypeDefIndex: 956
    public class GAFBakedObject : GAFInternal.Objects.GAFBakedObjectInternal
    {
        Type#33677 m_Controller; // 0x04000977
        public System.Void addController(); // 0x0600121F
        public System.Boolean hasController(); // 0x06001220
        public System.Void removeController(); // 0x06001221
        public virtual System.Void reload(); // 0x06001222
        public virtual System.Void updateToState(GAFInternal.Data.GAFObjectStateData _State, System.Boolean _Refresh); // 0x06001223
        public System.Void .ctor(); // 0x06001224
    }

    // Token: 0x020003BE | TypeDefIndex: 957
    public class GAFBakedObjectController : UnityEngine.MonoBehaviour
    {
        Type#33675 <bakedObject>k__BackingField; // 0x04000978
        GAF.Objects.GAFBakedObject bakedObject { get; set; } // 0x170001A2
        public GAF.Objects.GAFBakedObject get_bakedObject(); // 0x06001225
        private System.Void set_bakedObject(GAF.Objects.GAFBakedObject value); // 0x06001226
        public System.Void init(GAF.Objects.GAFBakedObject _Object); // 0x06001227
        public System.Void updateToState(UnityEngine.Mesh _Mesh, UnityEngine.Material _Material); // 0x06001228
        public System.Void .ctor(); // 0x06001229
    }

    // Token: 0x020003BF | TypeDefIndex: 958
    public class GAFBakedObjectsManager : Type#11012
    {
        public virtual System.Void reload(); // 0x0600122A
        public virtual System.Void deepClear(); // 0x0600122B
        public System.Void .ctor(); // 0x0600122C
    }

    // Token: 0x020003C0 | TypeDefIndex: 959
    public class GAFObject : GAFInternal.Objects.GAFObjectInternal
    {
        public virtual System.Void reload(); // 0x0600122D
        public System.Void .ctor(); // 0x0600122E
    }

    // Token: 0x020003C1 | TypeDefIndex: 960
    public class GAFObjectsManager : Type#11015
    {
        public virtual System.Void reload(); // 0x0600122F
        public System.Void .ctor(); // 0x06001230
    }

}