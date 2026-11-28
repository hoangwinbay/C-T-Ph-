// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Cheats.Model
{
    // Token: 0x02001584 | TypeDefIndex: 5508
    public class CheatsGroupView : UnityEngine.MonoBehaviour
    {
        Type#27433 LayoutChanged; // 0x0400448D
        Type#46188 _groupNameText; // 0x0400448E
        Type#29177 _showButton; // 0x0400448F
        Type#43253 _container; // 0x04004490
        Type#38851 _layout; // 0x04004491
        Type#37626 _background; // 0x04004492
        event System.Action LayoutChanged; // 0x140003EA
        public System.Void add_LayoutChanged(System.Action value); // 0x06008CD1
        public System.Void remove_LayoutChanged(System.Action value); // 0x06008CD2
        public System.Void .ctor(); // 0x06008CD3

        // Token: 0x02001585 | TypeDefIndex: 5507
        private sealed class <>c
        {
            Type#51973 <>9; // 0x04004493
            Type#27439 <>9__8_0; // 0x04004494
            private static System.Void .cctor(); // 0x06008CD4
            public System.Void .ctor(); // 0x06008CD5
            internal System.Void <.ctor>b__8_0(); // 0x06008CD6
        }
    }

    // Token: 0x02001586 | TypeDefIndex: 5509
    public interface IUniversalReflectionArg
    {
        System.Object Value { get; } // 0x1700241C
        System.Object get_Value(); // 0x06008CD7
        System.Void Init(System.Reflection.ParameterInfo info); // 0x06008CD8
    }

    // Token: 0x02001587 | TypeDefIndex: 5510
    public class UniversalReflectionAbstractArg : UnityEngine.MonoBehaviour, BusinessTour.Cheats.Model.IUniversalReflectionArg
    {
        Type#46188 _label; // 0x04004495
        Type#27950 _values; // 0x04004496
        Type#38101 _value; // 0x04004497
        Type#47432 _typeEnum; // 0x04004498
        System.Object Value { get; } // 0x1700241D
        public virtual System.Object get_Value(); // 0x06008CD9
        public virtual System.Void Init(System.Reflection.ParameterInfo info); // 0x06008CDA
        private System.Void Callback(System.Int32 index); // 0x06008CDB
        public System.Void AddIndent(System.Single indent); // 0x06008CDC
        public System.Void .ctor(); // 0x06008CDD
    }

    // Token: 0x02001588 | TypeDefIndex: 5514
    public class UniversalReflectionEnumArg : UnityEngine.MonoBehaviour, BusinessTour.Cheats.Model.IUniversalReflectionArg
    {
        Type#46118 _dropdown; // 0x04004499
        Type#46188 _label; // 0x0400449A
        Type#41085 <Value>k__BackingField; // 0x0400449B
        System.Object Value { get; set; } // 0x1700241E
        public virtual System.Object get_Value(); // 0x06008CDE
        private System.Void set_Value(System.Object value); // 0x06008CDF
        public virtual System.Void Init(System.Reflection.ParameterInfo info); // 0x06008CE0
        public System.Void AddIndent(System.Single indent); // 0x06008CE1
        public System.Void .ctor(); // 0x06008CE2

        // Token: 0x02001589 | TypeDefIndex: 5511
        private sealed class <>c
        {
            Type#58677 <>9; // 0x0400449C
            Type#10702 <>9__6_0; // 0x0400449D
            private static System.Void .cctor(); // 0x06008CE3
            public System.Void .ctor(); // 0x06008CE4
            internal System.String <Init>b__6_0(System.String x); // 0x06008CE5
        }

        // Token: 0x0200158A | TypeDefIndex: 5512
        private sealed class <>c__DisplayClass6_0
        {
            Type#48473 <>4__this; // 0x0400449E
            Type#41699 info; // 0x0400449F
            Type#18331 names; // 0x040044A0
            public System.Void .ctor(); // 0x06008CE6
            internal System.Void <Init>g__UpdateValue|1(System.Int32 id); // 0x06008CE7
        }

        // Token: 0x0200158B | TypeDefIndex: 5513
        private sealed class <>c__DisplayClass6_1
        {
            Type#45727 defaultValue; // 0x040044A1
            public System.Void .ctor(); // 0x06008CE8
            internal System.Boolean <Init>b__2(OptionData x); // 0x06008CE9
        }
    }

    // Token: 0x0200158C | TypeDefIndex: 5515
    public class UniversalReflectionInputArg : UnityEngine.MonoBehaviour, BusinessTour.Cheats.Model.IUniversalReflectionArg
    {
        Type#46143 _input; // 0x040044A2
        Type#46188 _label; // 0x040044A3
        Type#47432 _argType; // 0x040044A4
        System.Object Value { get; } // 0x1700241F
        public virtual System.Object get_Value(); // 0x06008CEA
        private System.Object ConvertInputText(System.Type type); // 0x06008CEB
        public virtual System.Void Init(System.Reflection.ParameterInfo info); // 0x06008CEC
        public System.Void AddIndent(System.Single indent); // 0x06008CED
        public System.Void .ctor(); // 0x06008CEE
    }

    // Token: 0x0200158D | TypeDefIndex: 5516
    public class UniversalReflectionLine : UnityEngine.MonoBehaviour
    {
        Type#46188 _commandNameText; // 0x040044A5
        Type#29177 _activateButton; // 0x040044A6
        Type#48475 _inputArg; // 0x040044A7
        Type#48472 _enumArg; // 0x040044A8
        Type#48478 _toggleArg; // 0x040044A9
        Type#43253 _container; // 0x040044AA
        Type#37626 _background; // 0x040044AB
        Type#29177 _pinButton; // 0x040044AC
        Type#29177 _closeButton; // 0x040044AD
        Type#17977 _args; // 0x040044AE
        Type#45723 _path; // 0x040044AF
        Type#6174 _onExecute; // 0x040044B0
        public BusinessTour.Cheats.Model.UniversalReflectionLine OnExecute(Type#6173 callback); // 0x06008CEF
        public BusinessTour.Cheats.Model.UniversalReflectionLine OnPin(System.Action callback); // 0x06008CF0
        public BusinessTour.Cheats.Model.UniversalReflectionLine OnClose(System.Action callback); // 0x06008CF1
        public BusinessTour.Cheats.Model.UniversalReflectionLine AsPinnable(System.Boolean isPinnable); // 0x06008CF2
        public System.Void SetTitle(System.String title); // 0x06008CF3
        public System.Void Initialize(System.String path, Type#26544 args); // 0x06008CF4
        public System.Void AddIndent(System.Single indent); // 0x06008CF5
        private UnityEngine.GameObject GetPrefabArg(System.Reflection.ParameterInfo argInfo); // 0x06008CF6
        private System.Void StartCommand(); // 0x06008CF7
        public System.Void .ctor(); // 0x06008CF8
    }

    // Token: 0x0200158E | TypeDefIndex: 5517
    public class UniversalReflectionToggleArg : UnityEngine.MonoBehaviour, BusinessTour.Cheats.Model.IUniversalReflectionArg
    {
        Type#46961 _toggle; // 0x040044B1
        Type#46188 _label; // 0x040044B2
        System.Object Value { get; } // 0x17002420
        public virtual System.Object get_Value(); // 0x06008CF9
        public virtual System.Void Init(System.Reflection.ParameterInfo info); // 0x06008CFA
        public System.Void AddIndent(System.Single indent); // 0x06008CFB
        public System.Void .ctor(); // 0x06008CFC
    }

}