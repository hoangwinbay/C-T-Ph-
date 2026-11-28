// Assembly: Assembly-CSharp.dll

namespace BusinessTour.UI.Lobby.MatchSeedView
{
    // Token: 0x020014A3 | TypeDefIndex: 5282
    public class MatchSeedController : Type#23199
    {
        Type#39847 _view; // 0x040041FE
        Type#36359 _matchReplayManager; // 0x040041FF
        Type#6801 OnMatchSeedSet; // 0x04004200
        public System.Void .ctor(BusinessTour.IContext context); // 0x06008853
        public virtual System.Void Initialize(Type#16579 binder, Type#26517 args); // 0x06008854
        private System.Void RestoreSavedState(); // 0x06008855
        private System.Void OnCompleteButtonClicked(); // 0x06008856
        protected virtual System.Void OnClose(); // 0x06008857
    }

    // Token: 0x020014A4 | TypeDefIndex: 5283
    public class MatchSeedView : BusinessTour.UIWindowCommonView
    {
        Type#39754 _toggleView; // 0x04004201
        Type#46143 _inputField; // 0x04004202
        Type#29177 _completeButton; // 0x04004203
        Type#27436 OnCompleteButtonClicked; // 0x04004204
        System.String InputText { get; } // 0x17002309
        System.Boolean IsToggleOn { get; } // 0x1700230A
        public System.String get_InputText(); // 0x06008858
        public System.Boolean get_IsToggleOn(); // 0x06008859
        protected virtual System.Void Awake(); // 0x0600885A
        private System.Void OnCompleteButtonClick(); // 0x0600885B
        public System.Void SetToggleOn(System.Boolean isOn); // 0x0600885C
        public System.Void SetInputText(System.String text); // 0x0600885D
        public System.Void .ctor(); // 0x0600885E
    }

}