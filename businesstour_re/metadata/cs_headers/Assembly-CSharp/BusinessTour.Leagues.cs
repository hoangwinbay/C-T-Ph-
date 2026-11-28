// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Leagues
{
    // Token: 0x0200151D | TypeDefIndex: 5404
    public interface ILeague
    {
        System.String ID { get; } // 0x1700236E
        System.Int32 Bet { get; } // 0x1700236F
        System.Int32 Prize { get; } // 0x17002370
        System.String Leaderboard { get; } // 0x17002371
        System.String IterationID { get; } // 0x17002372
        BusinessTour.GadgetsCountDefinition Gadgets { get; } // 0x17002373
        BusinessTour.LeagueMapDefinition Map { get; } // 0x17002374
        System.DateTime EndDate { get; } // 0x17002375
        System.TimeSpan MatchDuration { get; } // 0x17002376
        Type#26436 Rewards { get; } // 0x17002377
        Type#16410 PlayedGames { get; } // 0x17002378
        System.String get_ID(); // 0x06008A85
        System.Int32 get_Bet(); // 0x06008A86
        System.Int32 get_Prize(); // 0x06008A87
        System.String get_Leaderboard(); // 0x06008A88
        System.String get_IterationID(); // 0x06008A89
        BusinessTour.GadgetsCountDefinition get_Gadgets(); // 0x06008A8A
        BusinessTour.LeagueMapDefinition get_Map(); // 0x06008A8B
        System.DateTime get_EndDate(); // 0x06008A8C
        System.TimeSpan get_MatchDuration(); // 0x06008A8D
        Type#26436 get_Rewards(); // 0x06008A8E
        Type#16410 get_PlayedGames(); // 0x06008A8F
    }

    // Token: 0x0200151E | TypeDefIndex: 5405
    public class League : BusinessTour.Leagues.ILeague, System.IDisposable
    {
        Type#21578 _playedGames; // 0x04004368
        Type#38951 _definition; // 0x04004369
        Type#45731 <ID>k__BackingField; // 0x0400436A
        Type#33874 <Gadgets>k__BackingField; // 0x0400436B
        System.String ID { get; } // 0x17002379
        BusinessTour.GadgetsCountDefinition Gadgets { get; } // 0x1700237A
        System.Int32 Bet { get; } // 0x1700237B
        System.Int32 Prize { get; } // 0x1700237C
        System.String Leaderboard { get; } // 0x1700237D
        System.String IterationID { get; } // 0x1700237E
        BusinessTour.LeagueMapDefinition Map { get; } // 0x1700237F
        System.DateTime EndDate { get; } // 0x17002380
        System.TimeSpan MatchDuration { get; } // 0x17002381
        Type#26436 Rewards { get; } // 0x17002382
        Type#16410 PlayedGames { get; } // 0x17002383
        public virtual System.String get_ID(); // 0x06008A90
        public virtual BusinessTour.GadgetsCountDefinition get_Gadgets(); // 0x06008A91
        public virtual System.Int32 get_Bet(); // 0x06008A92
        public virtual System.Int32 get_Prize(); // 0x06008A93
        public virtual System.String get_Leaderboard(); // 0x06008A94
        public virtual System.String get_IterationID(); // 0x06008A95
        public virtual BusinessTour.LeagueMapDefinition get_Map(); // 0x06008A96
        public virtual System.DateTime get_EndDate(); // 0x06008A97
        public virtual System.TimeSpan get_MatchDuration(); // 0x06008A98
        public virtual Type#26436 get_Rewards(); // 0x06008A99
        public virtual Type#16410 get_PlayedGames(); // 0x06008A9A
        public System.Void .ctor(System.String id, BusinessTour.LeagueDefinition definition); // 0x06008A9B
        public System.Void AddPlayedGame(System.DateTime date); // 0x06008A9C
        public virtual System.Void Dispose(); // 0x06008A9D
    }

    // Token: 0x0200151F | TypeDefIndex: 5406
    public interface ILeagueExcludingPlayersService
    {
        System.Void SyncWithCurrentLeagues(System.Action onSuccess, System.Action onFailure); // 0x06008A9E
        System.Void GetExcludedPlayers(System.String leagueID, Type#6180 onSuccess); // 0x06008A9F
    }

    // Token: 0x02001520 | TypeDefIndex: 5410
    public class LeagueExcludingPlayersService : BusinessTour.Leagues.ILeagueExcludingPlayersService, System.IDisposable
    {
        Type#35464 _context; // 0x0400436C
        Type#35906 _server; // 0x0400436D
        Type#35152 _betManager; // 0x0400436E
        Type#36910 _multiplayer; // 0x0400436F
        Type#36967 _rooms; // 0x04004370
        Type#45731 _userKey; // 0x04004371
        Type#30331 _disposables; // 0x04004372
        Type#8334 _cashedBetToPlayers; // 0x04004373
        Type#28949 _dataOutdated; // 0x04004374
        public System.Void .ctor(BusinessTour.Services services); // 0x06008AA0
        private System.Void OnStartSucceeded(System.Object sender, System.EventArgs e); // 0x06008AA1
        private System.Void OnGameLeft(System.Object sender, System.EventArgs e); // 0x06008AA2
        private System.Void OnGameFinished(System.Object sender, BusinessTour.IResultWindowData e); // 0x06008AA3
        public System.Void OutdateData(); // 0x06008AA4
        public System.Void GetExcludedPlayers(Type#6108 onSuccess); // 0x06008AA5
        public virtual System.Void GetExcludedPlayers(System.String leagueID, Type#6180 onSuccess); // 0x06008AA6
        public virtual System.Void SyncWithCurrentLeagues(System.Action onSuccess, System.Action onFailure); // 0x06008AA7
        public virtual System.Void Dispose(); // 0x06008AA8
        protected virtual System.Void Finalize(); // 0x06008AA9

        // Token: 0x02001521 | TypeDefIndex: 5407
        private sealed class <>c
        {
            Type#54542 <>9; // 0x04004375
            Type#10585 <>9__14_2; // 0x04004376
            Type#10584 <>9__14_3; // 0x04004377
            Type#6803 <>9__16_0; // 0x04004378
            Type#6803 <>9__16_1; // 0x04004379
            private static System.Void .cctor(); // 0x06008AAA
            public System.Void .ctor(); // 0x06008AAB
            internal System.String <GetExcludedPlayers>b__14_2(BusinessTour.LeagueExcludedPlayersData e); // 0x06008AAC
            internal Type#8171 <GetExcludedPlayers>b__14_3(BusinessTour.LeagueExcludedPlayersData e); // 0x06008AAD
            internal System.Void <SyncWithCurrentLeagues>b__16_0(System.String x); // 0x06008AAE
            internal System.Void <SyncWithCurrentLeagues>b__16_1(System.String x); // 0x06008AAF
        }

        // Token: 0x02001522 | TypeDefIndex: 5408
        private sealed class <>c__DisplayClass14_0
        {
            Type#38954 <>4__this; // 0x0400437A
            Type#6109 onSuccess; // 0x0400437B
            public System.Void .ctor(); // 0x06008AB0
            internal System.Void <GetExcludedPlayers>b__0(Type#26435 x); // 0x06008AB1
            internal System.Void <GetExcludedPlayers>b__1(); // 0x06008AB2
        }

        // Token: 0x02001523 | TypeDefIndex: 5409
        private sealed class <>c__DisplayClass15_0
        {
            Type#45727 leagueID; // 0x0400437C
            Type#6182 onSuccess; // 0x0400437D
            public System.Void .ctor(); // 0x06008AB3
            internal System.Void <GetExcludedPlayers>g__OnRequestRecieved|0(Type#16262 result); // 0x06008AB4
        }
    }

    // Token: 0x02001524 | TypeDefIndex: 5411
    public class LeagueQuestGiveRewardRequest
    {
        Type#45723 <LeagueID>k__BackingField; // 0x0400437E
        System.String LeagueID { get; set; } // 0x17002384
        public System.String get_LeagueID(); // 0x06008AB5
        private System.Void set_LeagueID(System.String value); // 0x06008AB6
        public System.Void .ctor(System.String leagueID); // 0x06008AB7
    }

    // Token: 0x02001525 | TypeDefIndex: 5412
    public class LeagueQuestGiveRewardResponse
    {
        Type#28949 <RewardGranted>k__BackingField; // 0x0400437F
        Type#48824 <Progress>k__BackingField; // 0x04004380
        System.Boolean RewardGranted { get; set; } // 0x17002385
        BusinessTour.UserLeagueTasksState Progress { get; set; } // 0x17002386
        public System.Boolean get_RewardGranted(); // 0x06008AB8
        private System.Void set_RewardGranted(System.Boolean value); // 0x06008AB9
        public BusinessTour.UserLeagueTasksState get_Progress(); // 0x06008ABA
        private System.Void set_Progress(BusinessTour.UserLeagueTasksState value); // 0x06008ABB
        public System.Void .ctor(); // 0x06008ABC
    }

    // Token: 0x02001526 | TypeDefIndex: 5413
    public interface ILeaguesService
    {
        Type#16433 SelectedLeague { get; } // 0x17002387
        Type#16415 Leagues { get; } // 0x17002388
        BusinessTour.Leagues.ILeagueExcludingPlayersService ExcludingPlayers { get; } // 0x17002389
        BusinessTour.Leagues.ILeagueTasksService Tasks { get; } // 0x1700238A
        Type#16433 get_SelectedLeague(); // 0x06008ABD
        Type#16415 get_Leagues(); // 0x06008ABE
        BusinessTour.Leagues.ILeagueExcludingPlayersService get_ExcludingPlayers(); // 0x06008ABF
        BusinessTour.Leagues.ILeagueTasksService get_Tasks(); // 0x06008AC0
        System.Void Select(System.String leagueID); // 0x06008AC1
        System.Void TrackLeagueGame(System.String leagueID); // 0x06008AC2
        System.Void TrackSelectedLeagueGame(); // 0x06008AC3
    }

    // Token: 0x02001527 | TypeDefIndex: 5417
    public class LeaguesService : BusinessTour.Leagues.ILeaguesService, System.IDisposable
    {
        Type#35906 _server; // 0x04004381
        Type#35464 _context; // 0x04004382
        Type#45731 _leaguesTitleField; // 0x04004383
        Type#38955 _excludingService; // 0x04004384
        Type#38994 _tasks; // 0x04004385
        Type#21614 _selectedLeague; // 0x04004386
        Type#16653 _selectedLeagueVariable; // 0x04004387
        Type#46859 _updateDelay; // 0x04004388
        Type#21600 _leagues; // 0x04004389
        Type#30331 _disposables; // 0x0400438A
        Type#16415 Leagues { get; } // 0x1700238B
        Type#16433 SelectedLeague { get; } // 0x1700238C
        BusinessTour.Leagues.ILeagueExcludingPlayersService ExcludingPlayers { get; } // 0x1700238D
        BusinessTour.Leagues.ILeagueTasksService Tasks { get; } // 0x1700238E
        public virtual Type#16415 get_Leagues(); // 0x06008AC4
        public virtual Type#16433 get_SelectedLeague(); // 0x06008AC5
        public virtual BusinessTour.Leagues.ILeagueExcludingPlayersService get_ExcludingPlayers(); // 0x06008AC6
        public virtual BusinessTour.Leagues.ILeagueTasksService get_Tasks(); // 0x06008AC7
        public System.Void .ctor(BusinessTour.Services services); // 0x06008AC8
        public virtual System.Void Select(System.String leagueID); // 0x06008AC9
        public BusinessTour.Leagues.ILeague Get(System.String leagueID); // 0x06008ACA
        public System.Void RequestData(); // 0x06008ACB
        private System.Void RequestLeaguesState(); // 0x06008ACC
        private System.Void UpdateLeagues(BusinessTour.LeaguesCollection leagues); // 0x06008ACD
        private System.Void RunServices(BusinessTour.LeaguesCollection leagues); // 0x06008ACE
        private System.Void DefineSelectedLeague(BusinessTour.LeaguesCollection leagues); // 0x06008ACF
        private System.Void ScheduleLeaguesUpdate(BusinessTour.LeaguesCollection leagues, System.DateTime serverTime); // 0x06008AD0
        private System.Void UpdatePlayedGames(Type#8356 playedGames); // 0x06008AD1
        public virtual System.Void TrackSelectedLeagueGame(); // 0x06008AD2
        public virtual System.Void TrackLeagueGame(System.String leagueID); // 0x06008AD3
        public virtual System.Void Dispose(); // 0x06008AD4
        private System.Void <.ctor>b__18_5(BusinessTour.Leagues.ILeague x); // 0x06008AD5
        private System.Void <RequestLeaguesState>b__22_0(); // 0x06008AD6
        private System.Boolean <UpdatePlayedGames>b__27_0(Type#17269 x); // 0x06008AD7

        // Token: 0x02001528 | TypeDefIndex: 5414
        private sealed class <>c
        {
            Type#54590 <>9; // 0x0400438B
            Type#6071 <>9__18_0; // 0x0400438C
            Type#6073 <>9__18_1; // 0x0400438D
            Type#6072 <>9__18_2; // 0x0400438E
            Type#6532 <>9__18_3; // 0x0400438F
            Type#10500 <>9__18_4; // 0x04004390
            Type#10295 <>9__26_0; // 0x04004391
            Type#10296 <>9__26_1; // 0x04004392
            Type#10398 <>9__27_1; // 0x04004393
            Type#6803 <>9__29_1; // 0x04004394
            private static System.Void .cctor(); // 0x06008AD8
            public System.Void .ctor(); // 0x06008AD9
            internal System.Void <.ctor>b__18_0(Type#7984 x); // 0x06008ADA
            internal System.Void <.ctor>b__18_1(Type#8003 x); // 0x06008ADB
            internal System.Void <.ctor>b__18_2(Type#7996 x); // 0x06008ADC
            internal System.Void <.ctor>b__18_3(BusinessTour.Leagues.ILeague x); // 0x06008ADD
            internal System.Boolean <.ctor>b__18_4(BusinessTour.Leagues.ILeague x); // 0x06008ADE
            internal System.Boolean <ScheduleLeaguesUpdate>b__26_0(Type#17294 x); // 0x06008ADF
            internal System.TimeSpan <ScheduleLeaguesUpdate>b__26_1(Type#17294 x); // 0x06008AE0
            internal System.DateTime <UpdatePlayedGames>b__27_1(System.DateTime x); // 0x06008AE1
            internal System.Void <TrackLeagueGame>b__29_1(System.String x); // 0x06008AE2
        }

        // Token: 0x02001529 | TypeDefIndex: 5415
        private sealed class <>c__DisplayClass24_0
        {
            Type#39012 <>4__this; // 0x04004395
            Type#39002 leagues; // 0x04004396
            public System.Void .ctor(); // 0x06008AE3
            internal System.Void <RunServices>b__0(System.DateTime time); // 0x06008AE4
        }

        // Token: 0x0200152A | TypeDefIndex: 5416
        private sealed class <>c__DisplayClass29_0
        {
            Type#38949 league; // 0x04004397
            public System.Void .ctor(); // 0x06008AE5
            internal System.Void <TrackLeagueGame>b__0(); // 0x06008AE6
        }
    }

    // Token: 0x0200152B | TypeDefIndex: 5418
    public class LeagueTasksResponse
    {
        Type#48824 <Quests>k__BackingField; // 0x04004398
        Type#45723 <SessionSalt>k__BackingField; // 0x04004399
        BusinessTour.UserLeagueTasksState Quests { get; set; } // 0x1700238F
        System.String SessionSalt { get; set; } // 0x17002390
        public BusinessTour.UserLeagueTasksState get_Quests(); // 0x06008AE7
        private System.Void set_Quests(BusinessTour.UserLeagueTasksState value); // 0x06008AE8
        public System.String get_SessionSalt(); // 0x06008AE9
        private System.Void set_SessionSalt(System.String value); // 0x06008AEA
        public System.Void .ctor(); // 0x06008AEB
    }

    // Token: 0x0200152C | TypeDefIndex: 5419
    public interface ILeagueTasksService
    {
        Type#16416 Tasks { get; } // 0x17002391
        Type#16416 get_Tasks(); // 0x06008AEC
        System.Void ForceUpload(); // 0x06008AED
        System.Void Update(System.String leagueID, System.String taskId, System.Int32 value); // 0x06008AEE
        System.Void GiveReward(System.String leagueId, Type#6230 callback); // 0x06008AEF
        System.DateTime GetQuestEndTime(System.String leagueID); // 0x06008AF0
        System.TimeSpan GetQuestTimeLeft(System.String leagueID); // 0x06008AF1
    }

    // Token: 0x0200152D | TypeDefIndex: 5422
    public class LeagueTasksService : BusinessTour.Leagues.ILeagueTasksService, System.IDisposable
    {
        Type#8433 _tasksToUpdateOnServer; // 0x0400439A
        Type#21601 _tasks; // 0x0400439B
        Type#46365 _settings; // 0x0400439C
        Type#35906 _server; // 0x0400439D
        Type#37318 _timeProvider; // 0x0400439E
        Type#37451 _user; // 0x0400439F
        Type#46859 _batchPeriod; // 0x040043A0
        Type#10691 _getLeague; // 0x040043A1
        Type#41227 _sessionSalt; // 0x040043A2
        Type#35652 _batching; // 0x040043A3
        Type#16416 Tasks { get; } // 0x17002392
        public virtual Type#16416 get_Tasks(); // 0x06008AF2
        public System.Void .ctor(BusinessTour.Services services, Type#10690 getLeague); // 0x06008AF3
        public System.Void RequestTasks(); // 0x06008AF4
        public virtual System.DateTime GetQuestEndTime(System.String leagueID); // 0x06008AF5
        public virtual System.TimeSpan GetQuestTimeLeft(System.String leagueID); // 0x06008AF6
        public System.Void StartBatching(); // 0x06008AF7
        public System.Void StopBatching(); // 0x06008AF8
        public virtual System.Void ForceUpload(); // 0x06008AF9
        public virtual System.Void Update(System.String leagueID, System.String taskID, System.Int32 value); // 0x06008AFA
        public virtual System.Void GiveReward(System.String leagueID, Type#6230 callback); // 0x06008AFB
        private System.Void SetTasks(BusinessTour.UserLeagueTasksState states); // 0x06008AFC
        private System.Void SendDataToServer(); // 0x06008AFD
        private Type#11776 ProtectAndModifyPackage(Type#11776 innerPackage); // 0x06008AFE
        public virtual System.Void Dispose(); // 0x06008AFF
        private System.Void <RequestTasks>g__OnResponse|13_1(BusinessTour.Leagues.LeagueTasksResponse response); // 0x06008B00
        private System.Void <StartBatching>b__16_0(System.Int64 _); // 0x06008B01

        // Token: 0x0200152E | TypeDefIndex: 5420
        private sealed class <>c
        {
            Type#54568 <>9; // 0x040043A4
            Type#6803 <>9__13_0; // 0x040043A5
            Type#6599 <>9__24_0; // 0x040043A6
            private static System.Void .cctor(); // 0x06008B02
            public System.Void .ctor(); // 0x06008B03
            internal System.Void <RequestTasks>b__13_0(System.String e); // 0x06008B04
            internal System.Void <Dispose>b__24_0(BusinessTour.LeagueTaskData x); // 0x06008B05
        }

        // Token: 0x0200152F | TypeDefIndex: 5421
        private sealed class <>c__DisplayClass20_0
        {
            Type#6225 callback; // 0x040043A7
            Type#38993 <>4__this; // 0x040043A8
            public System.Void .ctor(); // 0x06008B06
            internal System.Void <GiveReward>b__0(); // 0x06008B07
            internal System.Void <GiveReward>g__OnResponse|1(BusinessTour.Leagues.LeagueQuestGiveRewardResponse response); // 0x06008B08
        }
    }

}