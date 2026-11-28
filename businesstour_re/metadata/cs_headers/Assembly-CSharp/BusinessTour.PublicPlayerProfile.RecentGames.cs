// Assembly: Assembly-CSharp.dll

namespace BusinessTour.PublicPlayerProfile.RecentGames
{
    // Token: 0x020014A7 | TypeDefIndex: 5286
    public class Bet
    {
        Type#45723 <Currency>k__BackingField; // 0x0400420A
        Type#38140 <Amount>k__BackingField; // 0x0400420B
        System.String Currency { get; set; } // 0x1700230E
        System.Int64 Amount { get; set; } // 0x1700230F
        public System.String get_Currency(); // 0x0600886C
        private System.Void set_Currency(System.String value); // 0x0600886D
        public System.Int64 get_Amount(); // 0x0600886E
        private System.Void set_Amount(System.Int64 value); // 0x0600886F
        public System.Void .ctor(); // 0x06008870
    }

    // Token: 0x020014A8 | TypeDefIndex: 5287
    public class GameSettings
    {
        Type#28949 <ModeQuickGame>k__BackingField; // 0x0400420C
        Type#28949 <ModeTwoWithTwo>k__BackingField; // 0x0400420D
        Type#28949 <ModeWithGadgets>k__BackingField; // 0x0400420E
        Type#28949 <ModeTournament>k__BackingField; // 0x0400420F
        Type#28949 <ModeLeague>k__BackingField; // 0x04004210
        System.Boolean ModeQuickGame { get; set; } // 0x17002310
        System.Boolean ModeTwoWithTwo { get; set; } // 0x17002311
        System.Boolean ModeWithGadgets { get; set; } // 0x17002312
        System.Boolean ModeTournament { get; set; } // 0x17002313
        System.Boolean ModeLeague { get; set; } // 0x17002314
        public System.Boolean get_ModeQuickGame(); // 0x06008871
        private System.Void set_ModeQuickGame(System.Boolean value); // 0x06008872
        public System.Boolean get_ModeTwoWithTwo(); // 0x06008873
        private System.Void set_ModeTwoWithTwo(System.Boolean value); // 0x06008874
        public System.Boolean get_ModeWithGadgets(); // 0x06008875
        private System.Void set_ModeWithGadgets(System.Boolean value); // 0x06008876
        public System.Boolean get_ModeTournament(); // 0x06008877
        private System.Void set_ModeTournament(System.Boolean value); // 0x06008878
        public System.Boolean get_ModeLeague(); // 0x06008879
        private System.Void set_ModeLeague(System.Boolean value); // 0x0600887A
        public System.Void .ctor(); // 0x0600887B
    }

    // Token: 0x020014A9 | TypeDefIndex: 5288
    public class GameStartInfo
    {
        Type#33921 <GameSettings>k__BackingField; // 0x04004211
        Type#28663 <Bet>k__BackingField; // 0x04004212
        Type#18328 <PlayersId>k__BackingField; // 0x04004213
        BusinessTour.PublicPlayerProfile.RecentGames.GameSettings GameSettings { get; set; } // 0x17002315
        BusinessTour.PublicPlayerProfile.RecentGames.Bet Bet { get; set; } // 0x17002316
        Type#18327 PlayersId { get; set; } // 0x17002317
        public BusinessTour.PublicPlayerProfile.RecentGames.GameSettings get_GameSettings(); // 0x0600887C
        public System.Void set_GameSettings(BusinessTour.PublicPlayerProfile.RecentGames.GameSettings value); // 0x0600887D
        public BusinessTour.PublicPlayerProfile.RecentGames.Bet get_Bet(); // 0x0600887E
        public System.Void set_Bet(BusinessTour.PublicPlayerProfile.RecentGames.Bet value); // 0x0600887F
        public Type#18327 get_PlayersId(); // 0x06008880
        public System.Void set_PlayersId(Type#18327 value); // 0x06008881
        public System.Void .ctor(); // 0x06008882
    }

    // Token: 0x020014AA | TypeDefIndex: 5289
    public enum GameStatus
    {
        Type#38121 value__; // 0x04004214
        Type#33930 Undefined; // 0x04004215
        Type#33930 Unfinished; // 0x04004216
        Type#33930 Leaved; // 0x04004217
        Type#33930 Win; // 0x04004218
        Type#33930 Lose; // 0x04004219
    }

    // Token: 0x020014AB | TypeDefIndex: 5291
    public class RecentGameRecordController : System.IDisposable
    {
        Type#43203 _data; // 0x0400421A
        Type#43201 _view; // 0x0400421B
        Type#36754 _premiumStatusManager; // 0x0400421C
        Type#16595 _uiManager; // 0x0400421D
        public System.Void Initialize(BusinessTour.RecentGamesData data, BusinessTour.PublicPlayerProfile.RecentGames.RecentGameRecordView view, BusinessTour.IPremiumStatusManager premiumStatusManager, Type#16594 uiManager); // 0x06008883
        private System.Void SetReward(); // 0x06008884
        private System.Void OnInfoButtonClick(); // 0x06008885
        private System.Void OpenResultWindow(); // 0x06008886
        private System.Void OnSubscriptionActivationResult(System.Boolean result); // 0x06008887
        public virtual System.Void Dispose(); // 0x06008888
        public System.Void .ctor(); // 0x06008889
        private System.Void <OnInfoButtonClick>g__OnPremiumStatusLoaded|6_0(System.Object sender, Type#23498 eventArgs); // 0x0600888A

        // Token: 0x020014AC | TypeDefIndex: 5290
        private sealed class <>c
        {
            Type#56259 <>9; // 0x0400421E
            Type#10749 <>9__5_0; // 0x0400421F
            private static System.Void .cctor(); // 0x0600888B
            public System.Void .ctor(); // 0x0600888C
            internal System.Boolean <SetReward>b__5_0(BusinessTour.Winner any); // 0x0600888D
        }
    }

    // Token: 0x020014AD | TypeDefIndex: 5292
    public class RecentGameRecordView : UnityEngine.MonoBehaviour
    {
        Type#37626 _statusImage; // 0x04004220
        Type#46188 _statusText; // 0x04004221
        Type#21964 _statusImageSprites; // 0x04004222
        Type#21965 _statusTextLocales; // 0x04004223
        Type#37626 _rewardIcon; // 0x04004224
        Type#46188 _rewardText; // 0x04004225
        Type#56529 _rewardIcons; // 0x04004226
        Type#46188 _startTimeText; // 0x04004227
        Type#46188 _endTimeText; // 0x04004228
        Type#29177 _infoButton; // 0x04004229
        Type#27433 OnInfoButtonClick; // 0x0400422A
        event System.Action OnInfoButtonClick; // 0x140003E9
        public System.Void add_OnInfoButtonClick(System.Action value); // 0x0600888E
        public System.Void remove_OnInfoButtonClick(System.Action value); // 0x0600888F
        public System.Void Awake(); // 0x06008890
        public System.Void SetStatus(BusinessTour.PublicPlayerProfile.RecentGames.GameStatus gameStatus); // 0x06008891
        public System.Void SetReward(BusinessTour.AwardType awardType, System.String betCurrencyId, System.Int64 amount); // 0x06008892
        public System.Void HideReward(); // 0x06008893
        public System.Void SetStartTime(System.DateTime time); // 0x06008894
        public System.Void SetFinishTime(System.DateTime time); // 0x06008895
        public System.Void SetFinishTimeActive(System.Boolean isActive); // 0x06008896
        public System.Void SetInfoButtonActive(System.Boolean isActive); // 0x06008897
        public System.Void .ctor(); // 0x06008898
        private System.Void <Awake>b__13_0(); // 0x06008899
    }

    // Token: 0x020014AE | TypeDefIndex: 5293
    public class RecentGamesDataCollection : Type#8473
    {
        public System.Void .ctor(); // 0x0600889A
    }

}