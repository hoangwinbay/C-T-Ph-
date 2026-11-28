// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Crashlytics
{
    // Token: 0x02001578 | TypeDefIndex: 5495
    public class CrashlyticsLogger : BusinessTour.Entity, BusinessTour.Crashlytics.ICrashlyticsLogger
    {
        Type#26457 _stackTraceLevels; // 0x04004472
        Type#35493 _crashlytics; // 0x04004473
        public System.Void .ctor(BusinessTour.IContext context); // 0x06008CA0
        private System.Void OnLogMessageReceived(System.String message, System.String stacktrace, UnityEngine.LogType type); // 0x06008CA1
        public virtual System.Void SetCrashlytics(BusinessTour.Crashlytics.ICrashlytics crashlytics); // 0x06008CA2
        private static System.Void .cctor(); // 0x06008CA3
    }

    // Token: 0x02001579 | TypeDefIndex: 5496
    public interface ICrashlytics
    {
        System.Void Log(System.String message); // 0x06008CA4
    }

    // Token: 0x0200157A | TypeDefIndex: 5497
    public interface ICrashlyticsLogger
    {
        System.Void SetCrashlytics(BusinessTour.Crashlytics.ICrashlytics crashlytics); // 0x06008CA5
    }

}