// Assembly: Assembly-CSharp.dll

namespace GAFInternal.Objects
{
    // Token: 0x020003B6 | TypeDefIndex: 949
    public class GAFBakedObjectsManagerInternal`1 : GAFInternal.Objects.GAFBaseObjectsManager
    {
        Type#33687 m_MovieClip; // 0x0400095A
        Type#33717 m_MeshManager; // 0x0400095B
        Type#17503 m_BakedObjects; // 0x0400095C
        Type#8625 m_ObjectsDict; // 0x0400095D
        GAFInternal.Core.GAFBaseClip clip { get; } // 0x17000199
        Type#17936 objects { get; } // 0x1700019A
        Type#17502 bakedObjects { get; } // 0x1700019B
        Type#8624 objectsDict { get; } // 0x1700019C
        public virtual GAFInternal.Core.GAFBaseClip get_clip(); // 0x060011C1
        public virtual Type#17936 get_objects(); // 0x060011C2
        public Type#17502 get_bakedObjects(); // 0x060011C3
        public virtual Type#8624 get_objectsDict(); // 0x060011C4
        public virtual System.Void initialize(); // 0x060011C5
        public virtual System.Void reload(); // 0x060011C6
        public virtual System.Void cleanView(); // 0x060011C7
        public virtual System.Void clear(); // 0x060011C8
        public virtual System.Void deepClear(); // 0x060011C9
        public virtual System.Void updateToFrame(Type#8614 _States, System.Boolean _Refresh); // 0x060011CA
        public virtual System.Void updateToKeyFrame(Type#17854 _States); // 0x060011CB
        protected virtual System.Void createObjects(); // 0x060011CC
        private Type#2197 createObject(System.String _Name, GAFInternal.Objects.ObjectBehaviourType _Type, GAFInternal.Data.GAFObjectData _Data); // 0x060011CD
        public System.Void .ctor(); // 0x060011CE
    }

    // Token: 0x020003B7 | TypeDefIndex: 951
    public class GAFObjectsManagerInternal`1 : GAFInternal.Objects.GAFBaseObjectsManager
    {
        Type#33686 m_MovieClip; // 0x0400095E
        Type#33751 m_SortingManager; // 0x0400095F
        Type#17504 m_Objects; // 0x04000960
        Type#8626 m_ObjectsDict; // 0x04000961
        GAFInternal.Core.GAFBaseClip clip { get; } // 0x1700019D
        Type#17936 objects { get; } // 0x1700019E
        Type#8624 objectsDict { get; } // 0x1700019F
        public virtual GAFInternal.Core.GAFBaseClip get_clip(); // 0x060011CF
        public virtual Type#17936 get_objects(); // 0x060011D0
        public virtual Type#8624 get_objectsDict(); // 0x060011D1
        public virtual System.Void initialize(); // 0x060011D2
        public virtual System.Void reload(); // 0x060011D3
        public virtual System.Void cleanView(); // 0x060011D4
        public virtual System.Void clear(); // 0x060011D5
        public virtual System.Void deepClear(); // 0x060011D6
        public virtual System.Void updateToFrame(Type#8614 _States, System.Boolean _Refresh); // 0x060011D7
        public virtual System.Void updateToKeyFrame(Type#17854 _States); // 0x060011D8
        protected virtual System.Void createObjects(); // 0x060011D9
        private Type#2200 createObject(System.String _Name, GAFInternal.Objects.ObjectBehaviourType _Type, GAFInternal.Data.GAFObjectData _Data); // 0x060011DA
        public System.Void .ctor(); // 0x060011DB

        // Token: 0x020003B8 | TypeDefIndex: 950
        private sealed class <>c
        {
            Type#5728 <>9; // 0x04000962
            Type#6370 <>9__14_0; // 0x04000963
            private static System.Void .cctor(); // 0x060011DC
            public System.Void .ctor(); // 0x060011DD
            internal System.Void <deepClear>b__14_0(UnityEngine.GameObject child); // 0x060011DE
        }
    }

}