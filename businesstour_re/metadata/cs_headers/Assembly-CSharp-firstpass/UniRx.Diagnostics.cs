// Assembly: Assembly-CSharp-firstpass.dll

namespace UniRx.Diagnostics
{
    // Token: 0x0200019D | TypeDefIndex: 14039
    public struct LogEntry
    {
        Type#45723 <LoggerName>k__BackingField; // 0x04000497
        Type#39512 <LogType>k__BackingField; // 0x04000498
        Type#45723 <Message>k__BackingField; // 0x04000499
        Type#31357 <Timestamp>k__BackingField; // 0x0400049A
        Type#41100 <Context>k__BackingField; // 0x0400049B
        Type#32785 <Exception>k__BackingField; // 0x0400049C
        Type#45723 <StackTrace>k__BackingField; // 0x0400049D
        Type#41085 <State>k__BackingField; // 0x0400049E
        System.String LoggerName { get; set; } // 0x17000111
        UnityEngine.LogType LogType { get; set; } // 0x17000112
        System.String Message { get; set; } // 0x17000113
        System.DateTime Timestamp { get; set; } // 0x17000114
        UnityEngine.Object Context { get; set; } // 0x17000115
        System.Exception Exception { get; set; } // 0x17000116
        System.String StackTrace { get; set; } // 0x17000117
        System.Object State { get; set; } // 0x17000118
        public System.String get_LoggerName(); // 0x06000A76
        private System.Void set_LoggerName(System.String value); // 0x06000A77
        public UnityEngine.LogType get_LogType(); // 0x06000A78
        private System.Void set_LogType(UnityEngine.LogType value); // 0x06000A79
        public System.String get_Message(); // 0x06000A7A
        private System.Void set_Message(System.String value); // 0x06000A7B
        public System.DateTime get_Timestamp(); // 0x06000A7C
        private System.Void set_Timestamp(System.DateTime value); // 0x06000A7D
        public UnityEngine.Object get_Context(); // 0x06000A7E
        private System.Void set_Context(UnityEngine.Object value); // 0x06000A7F
        public System.Exception get_Exception(); // 0x06000A80
        private System.Void set_Exception(System.Exception value); // 0x06000A81
        public System.String get_StackTrace(); // 0x06000A82
        private System.Void set_StackTrace(System.String value); // 0x06000A83
        public System.Object get_State(); // 0x06000A84
        private System.Void set_State(System.Object value); // 0x06000A85
        public System.Void .ctor(System.String loggerName, UnityEngine.LogType logType, System.DateTime timestamp, System.String message, Type#41104 context, Type#32791 exception, Type#45742 stackTrace, Type#41098 state); // 0x06000A86
        public virtual System.String ToString(); // 0x06000A87
    }

    // Token: 0x0200019E | TypeDefIndex: 14040
    public static class LogEntryExtensions
    {
        public static System.IDisposable LogToUnityDebug(Type#15171 source); // 0x06000A88
    }

    // Token: 0x0200019F | TypeDefIndex: 14041
    public class Logger
    {
        Type#28954 isInitialized; // 0x0400049F
        Type#28954 isDebugBuild; // 0x040004A0
        Type#45723 <Name>k__BackingField; // 0x040004A1
        Type#6652 logPublisher; // 0x040004A2
        System.String Name { get; set; } // 0x17000119
        public System.String get_Name(); // 0x06000A89
        private System.Void set_Name(System.String value); // 0x06000A8A
        public System.Void .ctor(System.String loggerName); // 0x06000A8B
        public virtual System.Void Debug(System.Object message, Type#41104 context); // 0x06000A8C
        public virtual System.Void DebugFormat(System.String format, Type#26517 args); // 0x06000A8D
        public virtual System.Void Log(System.Object message, Type#41104 context); // 0x06000A8E
        public virtual System.Void LogFormat(System.String format, Type#26517 args); // 0x06000A8F
        public virtual System.Void Warning(System.Object message, Type#41104 context); // 0x06000A90
        public virtual System.Void WarningFormat(System.String format, Type#26517 args); // 0x06000A91
        public virtual System.Void Error(System.Object message, Type#41104 context); // 0x06000A92
        public virtual System.Void ErrorFormat(System.String format, Type#26517 args); // 0x06000A93
        public virtual System.Void Exception(System.Exception exception, Type#41104 context); // 0x06000A94
        public virtual System.Void Raw(UniRx.Diagnostics.LogEntry logEntry); // 0x06000A95
    }

    // Token: 0x020001A0 | TypeDefIndex: 14042
    public static class ObservableDebugExtensions
    {
        public static Type#14418 Debug(Type#14418 source, Type#45742 label); // 0x06000A96
        public static Type#14417 Debug(Type#14417 source, UniRx.Diagnostics.Logger logger); // 0x06000A97
    }

    // Token: 0x020001A1 | TypeDefIndex: 14043
    public class ObservableLogger : Type#15171
    {
        Type#22333 logPublisher; // 0x040004A3
        Type#41275 Listener; // 0x040004A4
        private System.Void .ctor(); // 0x06000A98
        public static Type#6651 RegisterLogger(UniRx.Diagnostics.Logger logger); // 0x06000A99
        public virtual System.IDisposable Subscribe(Type#15702 observer); // 0x06000A9A
        private static System.Void .cctor(); // 0x06000A9B
    }

    // Token: 0x020001A2 | TypeDefIndex: 14044
    public class UnityDebugSink : Type#15702
    {
        public virtual System.Void OnCompleted(); // 0x06000A9C
        public virtual System.Void OnError(System.Exception error); // 0x06000A9D
        public virtual System.Void OnNext(UniRx.Diagnostics.LogEntry value); // 0x06000A9E
        public System.Void .ctor(); // 0x06000A9F
    }

}