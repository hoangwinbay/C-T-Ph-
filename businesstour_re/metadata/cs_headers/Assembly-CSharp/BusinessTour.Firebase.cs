// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Firebase
{
    // Token: 0x0200155A | TypeDefIndex: 5465
    public class FirebaseCrashlytics : BusinessTour.Crashlytics.ICrashlytics
    {
        Type#35819 _firebase; // 0x0400442F
        Type#18328 _messagesCache; // 0x04004430
        public System.Void .ctor(BusinessTour.Firebase.IFirebase firebase); // 0x06008BF6
        public virtual System.Void Log(System.String message); // 0x06008BF7
    }

    // Token: 0x0200155B | TypeDefIndex: 5466
    public interface IFirebase
    {
        System.Boolean Available { get; } // 0x170023CF
        BusinessTour.Firebase.IMessaging Messaging { get; } // 0x170023D0
        System.Boolean FirebaseDependenciesFixed { get; } // 0x170023D1
        System.Boolean get_Available(); // 0x06008BF8
        BusinessTour.Firebase.IMessaging get_Messaging(); // 0x06008BF9
        System.Boolean get_FirebaseDependenciesFixed(); // 0x06008BFA
        System.Void Initialize(System.Action onSuccess, System.Action onError); // 0x06008BFB
        System.Void SetUserID(System.String userID); // 0x06008BFC
    }

    // Token: 0x0200155C | TypeDefIndex: 5467
    public interface IMessaging : BusinessTour.Firebase.IPushTokenProvider
    {
        System.Void RequestPermissionAsync(System.Action callback); // 0x06008BFD
    }

    // Token: 0x0200155D | TypeDefIndex: 5468
    public class NullFirebase : BusinessTour.Firebase.IFirebase
    {
        Type#36388 <Messaging>k__BackingField; // 0x04004431
        System.Boolean Available { get; } // 0x170023D2
        BusinessTour.Firebase.IMessaging Messaging { get; } // 0x170023D3
        System.Boolean FirebaseDependenciesFixed { get; } // 0x170023D4
        public virtual System.Boolean get_Available(); // 0x06008BFE
        public virtual BusinessTour.Firebase.IMessaging get_Messaging(); // 0x06008BFF
        public virtual System.Boolean get_FirebaseDependenciesFixed(); // 0x06008C00
        public System.Void .ctor(); // 0x06008C01
        public virtual System.Void Initialize(System.Action onSuccess, System.Action onError); // 0x06008C02
        public virtual System.Void SetUserID(System.String userID); // 0x06008C03
    }

    // Token: 0x0200155E | TypeDefIndex: 5469
    public class NullMessaging : BusinessTour.Firebase.IMessaging, BusinessTour.Firebase.IPushTokenProvider
    {
        public System.Void .ctor(); // 0x06008C04
        public virtual System.Void GetPushTokenAsync(Type#6799 callback); // 0x06008C05
        public virtual System.Void RequestPermissionAsync(System.Action callback); // 0x06008C06
    }

    // Token: 0x0200155F | TypeDefIndex: 5470
    public interface IPushTokenProvider
    {
        System.Void GetPushTokenAsync(Type#6799 callback); // 0x06008C07
    }

    // Token: 0x02001560 | TypeDefIndex: 5471
    public interface IPushToken : Type#16442, Type#15178
    {
    }

    // Token: 0x02001561 | TypeDefIndex: 5472
    public class PushToken : Type#21628, BusinessTour.Firebase.IPushToken, Type#16442, Type#15178
    {
        Type#45728 _cachedToken; // 0x04004432
        public System.Void .ctor(System.String value); // 0x06008C08
        public System.Void Request(BusinessTour.Firebase.IPushTokenProvider provider); // 0x06008C09
        private static System.Void .cctor(); // 0x06008C0A
        private System.Void <Request>g__OnResponse|2_0(System.String pushToken); // 0x06008C0B
    }

    // Token: 0x02001562 | TypeDefIndex: 5475
    public class RealFirebase : BusinessTour.Firebase.IFirebase
    {
        Type#45723 _userID; // 0x04004433
        Type#33226 _app; // 0x04004434
        Type#30329 _disposables; // 0x04004435
        Type#36388 <Messaging>k__BackingField; // 0x04004436
        Type#28949 _firebaseDependenciesFixed; // 0x04004437
        Type#28949 _canceled; // 0x04004438
        System.Boolean Available { get; } // 0x170023D5
        BusinessTour.Firebase.IMessaging Messaging { get; } // 0x170023D6
        System.Boolean FirebaseDependenciesFixed { get; } // 0x170023D7
        public virtual System.Boolean get_Available(); // 0x06008C0C
        public virtual BusinessTour.Firebase.IMessaging get_Messaging(); // 0x06008C0D
        public virtual System.Boolean get_FirebaseDependenciesFixed(); // 0x06008C0E
        public System.Void .ctor(); // 0x06008C0F
        public virtual System.Void SetUserID(System.String userID); // 0x06008C10
        public virtual System.Void Initialize(System.Action onSuccess, System.Action onError); // 0x06008C11
        private System.Void InitializeAnalytics(); // 0x06008C12
        private System.Void InitializeCrashlytics(); // 0x06008C13
        private System.Boolean GetFirebaseAvailability(); // 0x06008C14

        // Token: 0x02001563 | TypeDefIndex: 5473
        private sealed class <>c__DisplayClass14_0
        {
            Type#43177 <>4__this; // 0x04004439
            Type#27436 onError; // 0x0400443A
            Type#27436 onSuccess; // 0x0400443B
            public System.Void .ctor(); // 0x06008C15
            internal System.Void <Initialize>g__OnComplete|10(Type#22632 completedTask); // 0x06008C16
            internal System.Void <Initialize>g__OnException|0(System.Exception e); // 0x06008C17
            internal System.Void <Initialize>g__OnCheckedAndFixed|1(Firebase.DependencyStatus status); // 0x06008C18
        }

        // Token: 0x02001564 | TypeDefIndex: 5474
        private sealed class <>c__DisplayClass14_1
        {
            Type#22633 task; // 0x0400443C
            Type#56243 CS$<>8__locals1; // 0x0400443D
            public System.Void .ctor(); // 0x06008C19
            internal System.Void <Initialize>b__2(System.Int64 _); // 0x06008C1A
            internal System.Void <Initialize>b__3(System.Int64 _); // 0x06008C1B
            internal System.Boolean <Initialize>b__4(System.Int64 _); // 0x06008C1C
            internal System.Void <Initialize>b__5(System.Int64 _); // 0x06008C1D
            internal System.Boolean <Initialize>b__6(System.Int64 _); // 0x06008C1E
            internal System.Void <Initialize>b__7(System.Int64 _); // 0x06008C1F
            internal System.Void <Initialize>g__OnCancel|8(); // 0x06008C20
            internal System.Void <Initialize>g__OnFailure|9(); // 0x06008C21
        }
    }

    // Token: 0x02001565 | TypeDefIndex: 5478
    public class RealMessaging : BusinessTour.Firebase.IMessaging, BusinessTour.Firebase.IPushTokenProvider
    {
        public System.Void .ctor(); // 0x06008C22
        public virtual System.Void GetPushTokenAsync(Type#6799 callback); // 0x06008C23
        public virtual System.Void RequestPermissionAsync(System.Action callback); // 0x06008C24

        // Token: 0x02001566 | TypeDefIndex: 5476
        private sealed class <>c__DisplayClass1_0
        {
            Type#6801 callback; // 0x0400443E
            public System.Void .ctor(); // 0x06008C25
            internal System.Void <GetPushTokenAsync>g__OnResponse|0(Type#22665 task); // 0x06008C26
        }

        // Token: 0x02001567 | TypeDefIndex: 5477
        private sealed class <>c__DisplayClass2_0
        {
            Type#27436 callback; // 0x0400443F
            public System.Void .ctor(); // 0x06008C27
            internal System.Void <RequestPermissionAsync>g__OnResponse|0(System.Threading.Tasks.Task _); // 0x06008C28
        }
    }

}