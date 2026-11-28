// Assembly: Assembly-CSharp.dll

namespace Creobit.Backend.Link
{
    // Token: 0x020015C7 | TypeDefIndex: 5576
    public sealed class CustomPlayFabLink : Creobit.Backend.Link.PlayfabLinkBasic
    {
        Type#45731 CustomId; // 0x0400453F
        public System.Void .ctor(System.String customId); // 0x06008DD7
        protected virtual System.Boolean CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x06008DD8
        protected virtual System.Void Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x06008DD9
        protected virtual System.Void Unlink(System.Action onComplete, System.Action onFailure); // 0x06008DDA

        // Token: 0x020015C8 | TypeDefIndex: 5574
        private sealed class <>c__DisplayClass3_0
        {
            Type#27436 onComplete; // 0x04004540
            Type#6617 onFailure; // 0x04004541
            public System.Void .ctor(); // 0x06008DDB
            internal System.Void <Link>b__0(PlayFab.ClientModels.LinkCustomIDResult result); // 0x06008DDC
            internal System.Void <Link>b__1(PlayFab.PlayFabError error); // 0x06008DDD
        }

        // Token: 0x020015C9 | TypeDefIndex: 5575
        private sealed class <>c__DisplayClass4_0
        {
            Type#27436 onComplete; // 0x04004542
            Type#31022 <>4__this; // 0x04004543
            Type#27436 onFailure; // 0x04004544
            public System.Void .ctor(); // 0x06008DDE
            internal System.Void <Unlink>b__0(PlayFab.ClientModels.UnlinkCustomIDResult result); // 0x06008DDF
            internal System.Void <Unlink>b__1(PlayFab.PlayFabError error); // 0x06008DE0
        }
    }

    // Token: 0x020015CA | TypeDefIndex: 5583
    public sealed class OpenIdPlayfabLink : Creobit.Backend.Link.PlayfabLinkBasic
    {
        Type#36543 OpenIdProvider; // 0x04004545
        protected virtual System.Boolean CanLink(PlayFab.ClientModels.LoginResult login, Type#6799 onAlreadyLinked); // 0x06008DE1
        protected virtual System.Void Link(System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x06008DE2
        protected virtual System.Void Unlink(System.Action onComplete, System.Action onFailure); // 0x06008DE3
        public System.Void .ctor(Creobit.Backend.Auth.IOpenIdProvider openIdProvider); // 0x06008DE4
        private System.Void Link(System.String idToken, System.Boolean forceRelink, System.Action onComplete, Type#6616 onFailure); // 0x06008DE5
        private Creobit.Backend.Link.LinkingError GetLinkError(PlayFab.PlayFabError error); // 0x06008DE6
        private System.Void Unlink(System.String token, System.Action onComplete, System.Action onFailure); // 0x06008DE7
        private System.Boolean <CanLink>b__0_0(PlayFab.ClientModels.UserOpenIdInfo any); // 0x06008DE8

        // Token: 0x020015CB | TypeDefIndex: 5577
        private sealed class <>c__DisplayClass1_0
        {
            Type#6617 onFailure; // 0x04004546
            Type#27436 onComplete; // 0x04004547
            Type#41428 <>4__this; // 0x04004548
            Type#28953 forceRelink; // 0x04004549
            public System.Void .ctor(); // 0x06008DE9
            internal System.Void <Link>b__0(Creobit.Backend.Link.LinkingError error); // 0x06008DEA
            internal System.Void <Link>g__TryLinkWithOpenId|1(System.Boolean forceRefreshToken, System.Action success, Type#6616 failure); // 0x06008DEB
        }

        // Token: 0x020015CC | TypeDefIndex: 5578
        private sealed class <>c__DisplayClass1_1
        {
            Type#27436 success; // 0x0400454A
            Type#6617 failure; // 0x0400454B
            Type#55461 CS$<>8__locals1; // 0x0400454C
            public System.Void .ctor(); // 0x06008DEC
            internal System.Void <Link>b__2(System.String token); // 0x06008DED
        }

        // Token: 0x020015CD | TypeDefIndex: 5579
        private sealed class <>c__DisplayClass2_0
        {
            Type#27436 onComplete; // 0x0400454D
            Type#27436 onFailure; // 0x0400454E
            Type#41428 <>4__this; // 0x0400454F
            public System.Void .ctor(); // 0x06008DEE
            internal System.Void <Unlink>b__0(); // 0x06008DEF
            internal System.Void <Unlink>g__TryUnlinkWithOpenId|1(System.Boolean forceRefreshToken, System.Action success, System.Action failure); // 0x06008DF0
        }

        // Token: 0x020015CE | TypeDefIndex: 5580
        private sealed class <>c__DisplayClass2_1
        {
            Type#27436 success; // 0x04004550
            Type#27436 failure; // 0x04004551
            Type#55464 CS$<>8__locals1; // 0x04004552
            public System.Void .ctor(); // 0x06008DF1
            internal System.Void <Unlink>b__2(System.String token); // 0x06008DF2
        }

        // Token: 0x020015CF | TypeDefIndex: 5581
        private sealed class <>c__DisplayClass5_0
        {
            Type#27436 onComplete; // 0x04004553
            Type#41428 <>4__this; // 0x04004554
            Type#6617 onFailure; // 0x04004555
            public System.Void .ctor(); // 0x06008DF3
            internal System.Void <Link>b__0(PlayFab.ClientModels.EmptyResult result); // 0x06008DF4
            internal System.Void <Link>b__1(PlayFab.PlayFabError error); // 0x06008DF5
            internal System.Void <Link>g__ProcessError|2(PlayFab.PlayFabError error); // 0x06008DF6
        }

        // Token: 0x020015D0 | TypeDefIndex: 5582
        private sealed class <>c__DisplayClass7_0
        {
            Type#27436 onComplete; // 0x04004556
            Type#27436 onFailure; // 0x04004557
            public System.Void .ctor(); // 0x06008DF7
            internal System.Void <Unlink>b__0(PlayFab.ClientModels.EmptyResponse result); // 0x06008DF8
            internal System.Void <Unlink>b__1(PlayFab.PlayFabError error); // 0x06008DF9
        }
    }

    // Token: 0x020015D1 | TypeDefIndex: 5593
    public class PlayfabLinkCode : Creobit.Backend.Link.IPlayFabLink, Creobit.Backend.Link.ILinkCode
    {
        Type#44822 DefaultAvailabilityTime; // 0x04004558
        Type#45744 LinkKeyExpirationTime; // 0x04004559
        Type#34964 OriginalAccount; // 0x0400455A
        Type#34962 _customAccount; // 0x0400455B
        Type#19206 _availabilityTime; // 0x0400455C
        Type#45723 _alreadyLinkedAccountName; // 0x0400455D
        System.String AlreadyLinkedAccountName { get; } // 0x17002454
        System.Single AvailabilityTime { get; set; } // 0x17002455
        public System.Void .ctor(Creobit.Backend.IAccountManagement originalAccount); // 0x06008DFA
        public virtual System.String get_AlreadyLinkedAccountName(); // 0x06008DFB
        public System.Single get_AvailabilityTime(); // 0x06008DFC
        public System.Void set_AvailabilityTime(System.Single value); // 0x06008DFD
        protected virtual System.Void Restore(System.Action onFailure); // 0x06008DFE
        private System.Void CheckLinkKeyExpirationTime(Type#6132 handler); // 0x06008DFF
        private System.Boolean CanPerformLink(Type#6799 onAlreadyLinked); // 0x06008E00
        private System.String CreateLinkKey(System.Int32 lenght); // 0x06008E01
        protected virtual System.Void RequestChain(System.String linkKey, Type#6099 handler); // 0x06008E02
        private System.Void CheckIfCanLogin(Type#6132 trigger); // 0x06008E03
        private System.Void CheckIfCanPerfomLink(Type#6132 trigger); // 0x06008E04
        private virtual System.Void Creobit.Backend.Link.ILinkCode.Link(System.String linkKey, System.Action onComplete, Type#6601 onFailure); // 0x06008E05
        private virtual System.Void Creobit.Backend.Link.ILinkCode.RequestLinkKey(System.Int32 linkKeyLenght, Type#6152 onComplete, System.Action onFailure); // 0x06008E06
        private System.Void <CheckIfCanPerfomLink>g__OnAlreadyLinked|18_0(System.String linkedAccountName); // 0x06008E07

        // Token: 0x020015D2 | TypeDefIndex: 5584
        private sealed class <>c__DisplayClass12_0
        {
            Type#42311 <>4__this; // 0x0400455E
            Type#27436 onFailure; // 0x0400455F
            public System.Void .ctor(); // 0x06008E08
            internal System.Void <Restore>g__Relogin|0(); // 0x06008E09
        }

        // Token: 0x020015D3 | TypeDefIndex: 5585
        private sealed class <>c__DisplayClass13_0
        {
            Type#6133 handler; // 0x04004560
            public System.Void .ctor(); // 0x06008E0A
            internal System.Void <CheckLinkKeyExpirationTime>b__0(PlayFab.ClientModels.GetUserDataResult result); // 0x06008E0B
            internal System.Void <CheckLinkKeyExpirationTime>b__1(PlayFab.PlayFabError error); // 0x06008E0C
        }

        // Token: 0x020015D4 | TypeDefIndex: 5586
        private sealed class <>c__DisplayClass17_0
        {
            Type#6133 trigger; // 0x04004561
            public System.Void .ctor(); // 0x06008E0D
            internal System.Void <CheckIfCanLogin>g__OnComplete|0(); // 0x06008E0E
            internal System.Void <CheckIfCanLogin>g__OnFailure|1(); // 0x06008E0F
        }

        // Token: 0x020015D5 | TypeDefIndex: 5587
        private sealed class <>c__DisplayClass19_0
        {
            Type#42311 <>4__this; // 0x04004562
            Type#6602 onFailure; // 0x04004563
            Type#27436 onComplete; // 0x04004564
            public System.Void .ctor(); // 0x06008E10
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>g__OnChainGenerated|0(Type#12165 chain); // 0x06008E11
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__2(Type#6132 trigger); // 0x06008E12
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__3(Type#6132 trigger); // 0x06008E13
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__4(Creobit.Backend.Link.LinkCodeError error); // 0x06008E14
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>g__OnComplete|1(); // 0x06008E15
        }

        // Token: 0x020015D6 | TypeDefIndex: 5588
        private sealed class <>c__DisplayClass19_1
        {
            Type#6133 trigger; // 0x04004565
            public System.Void .ctor(); // 0x06008E16
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__5(); // 0x06008E17
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__6(Creobit.Backend.Link.LinkingError reason); // 0x06008E18
        }

        // Token: 0x020015D7 | TypeDefIndex: 5589
        private sealed class <>c__DisplayClass19_2
        {
            Type#6133 trigger; // 0x04004566
            public System.Void .ctor(); // 0x06008E19
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__7(); // 0x06008E1A
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__8(); // 0x06008E1B
        }

        // Token: 0x020015D8 | TypeDefIndex: 5590
        private sealed class <>c__DisplayClass19_3
        {
            Type#39149 error; // 0x04004567
            Type#55832 CS$<>8__locals1; // 0x04004568
            public System.Void .ctor(); // 0x06008E1C
            internal System.Void <Creobit.Backend.Link.ILinkCode.Link>b__9(); // 0x06008E1D
        }

        // Token: 0x020015D9 | TypeDefIndex: 5591
        private sealed class <>c__DisplayClass20_0
        {
            Type#27436 onFailure; // 0x04004569
            Type#42311 <>4__this; // 0x0400456A
            Type#6153 onComplete; // 0x0400456B
            Type#45727 linkKey; // 0x0400456C
            public System.Void .ctor(); // 0x06008E1E
            internal System.Void <Creobit.Backend.Link.ILinkCode.RequestLinkKey>b__0(Creobit.Backend.Link.LinkingError reason); // 0x06008E1F
            internal System.Void <Creobit.Backend.Link.ILinkCode.RequestLinkKey>g__WriteLinkKeyExpirationTime|1(); // 0x06008E20
            internal System.Void <Creobit.Backend.Link.ILinkCode.RequestLinkKey>b__3(PlayFab.PlayFabError error); // 0x06008E21
        }

        // Token: 0x020015DA | TypeDefIndex: 5592
        private sealed class <>c__DisplayClass20_1
        {
            Type#31360 expirationTime; // 0x0400456D
            Type#55837 CS$<>8__locals1; // 0x0400456E
            public System.Void .ctor(); // 0x06008E22
            internal System.Void <Creobit.Backend.Link.ILinkCode.RequestLinkKey>b__2(PlayFab.ClientModels.UpdateUserDataResult result); // 0x06008E23
        }
    }

}