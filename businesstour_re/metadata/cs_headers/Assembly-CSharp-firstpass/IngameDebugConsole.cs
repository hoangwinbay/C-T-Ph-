// Assembly: Assembly-CSharp-firstpass.dll

namespace IngameDebugConsole
{
    // Token: 0x02000344 | TypeDefIndex: 14462
    public class CircularBuffer`1
    {
        Type#25529 arr; // 0x04000932
        Type#38101 index; // 0x04000933
        Type#38101 <Count>k__BackingField; // 0x04000934
        Type#1982 Item { get; } // 0x1700012E
        System.Int32 Count { get; set; } // 0x1700012F
        public Type#1982 get_Item(System.Int32 index); // 0x060010CF
        public System.Int32 get_Count(); // 0x060010D0
        private System.Void set_Count(System.Int32 value); // 0x060010D1
        public System.Void .ctor(System.Int32 capacity); // 0x060010D2
        public System.Void Add(Type#1982 value); // 0x060010D3
    }

    // Token: 0x02000345 | TypeDefIndex: 14463
    public class ConsoleMethodAttribute : System.Attribute
    {
        Type#45723 m_command; // 0x04000935
        Type#45723 m_description; // 0x04000936
        System.String Command { get; } // 0x17000130
        System.String Description { get; } // 0x17000131
        public System.String get_Command(); // 0x060010D4
        public System.String get_Description(); // 0x060010D5
        public System.Void .ctor(System.String command, System.String description); // 0x060010D6
    }

    // Token: 0x02000346 | TypeDefIndex: 14464
    public class ConsoleMethodInfo
    {
        Type#40115 method; // 0x04000937
        Type#26798 parameterTypes; // 0x04000938
        Type#41092 instance; // 0x04000939
        Type#45734 signature; // 0x0400093A
        public System.Void .ctor(System.Reflection.MethodInfo method, Type#26792 parameterTypes, System.Object instance, System.String signature); // 0x060010D7
        public System.Boolean IsValid(); // 0x060010D8
    }

    // Token: 0x02000347 | TypeDefIndex: 14466
    public static class DebugLogConsole
    {
        Type#8385 methods; // 0x0400093B
        Type#8595 parseFunctions; // 0x0400093C
        Type#8590 typeReadableNames; // 0x0400093D
        Type#18332 commandArguments; // 0x0400093E
        Type#26715 inputDelimiters; // 0x0400093F
        private static System.Void .cctor(); // 0x060010D9
        public static System.Void LogAllCommands(); // 0x060010DA
        public static System.Void LogSystemInfo(); // 0x060010DB
        private static System.Text.StringBuilder AppendSysInfoIfPresent(System.Text.StringBuilder sb, System.String info, Type#45742 postfix); // 0x060010DC
        private static System.Text.StringBuilder AppendSysInfoIfPresent(System.Text.StringBuilder sb, System.Int32 info, Type#45742 postfix); // 0x060010DD
        public static System.Void AddCommandInstance(System.String command, System.String description, System.String methodName, System.Object instance); // 0x060010DE
        public static System.Void AddCommandStatic(System.String command, System.String description, System.String methodName, System.Type ownerType); // 0x060010DF
        public static System.Void RemoveCommand(System.String command); // 0x060010E0
        public static System.String GetAutoCompleteCommand(System.String commandStart); // 0x060010E1
        private static System.Void AddCommand(System.String command, System.String description, System.String methodName, System.Type ownerType, Type#41098 instance); // 0x060010E2
        private static System.Void AddCommand(System.String command, System.String description, System.Reflection.MethodInfo method, Type#41098 instance); // 0x060010E3
        public static System.Void ExecuteCommand(System.String command); // 0x060010E4
        private static System.Int32 IndexOfDelimiter(System.Char c); // 0x060010E5
        private static System.Int32 IndexOfChar(System.String command, System.Char c, System.Int32 startIndex); // 0x060010E6
        private static System.Boolean ParseString(System.String input, Type#24743 output); // 0x060010E7
        private static System.Boolean ParseBool(System.String input, Type#24743 output); // 0x060010E8
        private static System.Boolean ParseInt(System.String input, Type#24743 output); // 0x060010E9
        private static System.Boolean ParseUInt(System.String input, Type#24743 output); // 0x060010EA
        private static System.Boolean ParseLong(System.String input, Type#24743 output); // 0x060010EB
        private static System.Boolean ParseULong(System.String input, Type#24743 output); // 0x060010EC
        private static System.Boolean ParseByte(System.String input, Type#24743 output); // 0x060010ED
        private static System.Boolean ParseSByte(System.String input, Type#24743 output); // 0x060010EE
        private static System.Boolean ParseShort(System.String input, Type#24743 output); // 0x060010EF
        private static System.Boolean ParseUShort(System.String input, Type#24743 output); // 0x060010F0
        private static System.Boolean ParseChar(System.String input, Type#24743 output); // 0x060010F1
        private static System.Boolean ParseFloat(System.String input, Type#24743 output); // 0x060010F2
        private static System.Boolean ParseDouble(System.String input, Type#24743 output); // 0x060010F3
        private static System.Boolean ParseDecimal(System.String input, Type#24743 output); // 0x060010F4
        private static System.Boolean ParseVector2(System.String input, Type#24743 output); // 0x060010F5
        private static System.Boolean ParseVector3(System.String input, Type#24743 output); // 0x060010F6
        private static System.Boolean ParseVector4(System.String input, Type#24743 output); // 0x060010F7
        private static System.Boolean ParseGameObject(System.String input, Type#24743 output); // 0x060010F8
        private static System.Boolean CreateVectorFromInput(System.String input, System.Type vectorType, Type#24743 output); // 0x060010F9

        // Token: 0x02000348 | TypeDefIndex: 14465
        public sealed class ParseFunction : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x060010FA
            public virtual System.Boolean Invoke(System.String input, Type#24743 output); // 0x060010FB
            public virtual System.IAsyncResult BeginInvoke(System.String input, Type#24743 output, System.AsyncCallback callback, System.Object object); // 0x060010FC
            public virtual System.Boolean EndInvoke(Type#24743 output, System.IAsyncResult result); // 0x060010FD
        }
    }

    // Token: 0x02000349 | TypeDefIndex: 14467
    public class DebugLogEntry : Type#13140
    {
        Type#38124 HASH_NOT_CALCULATED; // 0x04000940
        Type#45727 logString; // 0x04000941
        Type#45727 stackTrace; // 0x04000942
        Type#45723 completeLog; // 0x04000943
        Type#45262 logTypeSpriteRepresentation; // 0x04000944
        Type#38105 count; // 0x04000945
        Type#38101 hashValue; // 0x04000946
        public System.Void .ctor(System.String logString, System.String stackTrace, UnityEngine.Sprite sprite); // 0x060010FE
        public virtual System.Boolean Equals(IngameDebugConsole.DebugLogEntry other); // 0x060010FF
        public virtual System.String ToString(); // 0x06001100
        public virtual System.Int32 GetHashCode(); // 0x06001101
    }

    // Token: 0x0200034A | TypeDefIndex: 14468
    public struct QueuedDebugLogEntry
    {
        Type#45734 logString; // 0x04000947
        Type#45734 stackTrace; // 0x04000948
        Type#39513 logType; // 0x04000949
        public System.Void .ctor(System.String logString, System.String stackTrace, UnityEngine.LogType logType); // 0x06001102
    }

    // Token: 0x0200034B | TypeDefIndex: 14469
    public class DebugLogIndexList
    {
        Type#26379 indices; // 0x0400094A
        Type#38101 size; // 0x0400094B
        System.Int32 Count { get; } // 0x17000132
        System.Int32 Item { get; } // 0x17000133
        public System.Int32 get_Count(); // 0x06001103
        public System.Int32 get_Item(System.Int32 index); // 0x06001104
        public System.Void .ctor(); // 0x06001105
        public System.Void Add(System.Int32 index); // 0x06001106
        public System.Void Clear(); // 0x06001107
    }

    // Token: 0x0200034C | TypeDefIndex: 14470
    public class DebugLogItem : UnityEngine.MonoBehaviour, UnityEngine.EventSystems.IPointerClickHandler, UnityEngine.EventSystems.IEventSystemHandler
    {
        Type#43253 transformComponent; // 0x0400094C
        Type#37626 imageComponent; // 0x0400094D
        Type#46461 logText; // 0x0400094E
        Type#37626 logTypeImage; // 0x0400094F
        Type#33905 logCountParent; // 0x04000950
        Type#46461 logCountText; // 0x04000951
        Type#31440 logEntry; // 0x04000952
        Type#38101 entryIndex; // 0x04000953
        Type#31457 manager; // 0x04000954
        UnityEngine.RectTransform Transform { get; } // 0x17000134
        UnityEngine.UI.Image Image { get; } // 0x17000135
        System.Int32 Index { get; } // 0x17000136
        public UnityEngine.RectTransform get_Transform(); // 0x06001108
        public UnityEngine.UI.Image get_Image(); // 0x06001109
        public System.Int32 get_Index(); // 0x0600110A
        public System.Void Initialize(IngameDebugConsole.DebugLogRecycledListView manager); // 0x0600110B
        public System.Void SetContent(IngameDebugConsole.DebugLogEntry logEntry, System.Int32 entryIndex, System.Boolean isExpanded); // 0x0600110C
        public System.Void ShowCount(); // 0x0600110D
        public System.Void HideCount(); // 0x0600110E
        public virtual System.Void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData); // 0x0600110F
        public System.Single CalculateExpandedHeight(System.String content); // 0x06001110
        public virtual System.String ToString(); // 0x06001111
        public System.Void .ctor(); // 0x06001112
    }

    // Token: 0x0200034D | TypeDefIndex: 14471
    public enum DebugLogFilter
    {
        Type#38121 value__; // 0x04000955
        Type#31443 None; // 0x04000956
        Type#31443 Info; // 0x04000957
        Type#31443 Warning; // 0x04000958
        Type#31443 Error; // 0x04000959
        Type#31443 All; // 0x0400095A
    }

    // Token: 0x0200034E | TypeDefIndex: 14472
    public class DebugLogManager : UnityEngine.MonoBehaviour
    {
        Type#31452 instance; // 0x0400095B
        Type#28949 singleton; // 0x0400095C
        Type#44806 minimumHeight; // 0x0400095D
        Type#28949 enablePopup; // 0x0400095E
        Type#28949 startInPopupMode; // 0x0400095F
        Type#28949 toggleWithKey; // 0x04000960
        Type#38679 toggleKey; // 0x04000961
        Type#28949 clearCommandAfterExecution; // 0x04000962
        Type#38101 commandHistorySize; // 0x04000963
        Type#28949 receiveLogcatLogsInAndroid; // 0x04000964
        Type#45723 logcatArguments; // 0x04000965
        Type#31448 logItemPrefab; // 0x04000966
        Type#45260 infoLog; // 0x04000967
        Type#45260 warningLog; // 0x04000968
        Type#45260 errorLog; // 0x04000969
        Type#8287 logSpriteRepresentations; // 0x0400096A
        Type#30099 collapseButtonNormalColor; // 0x0400096B
        Type#30099 collapseButtonSelectedColor; // 0x0400096C
        Type#30099 filterButtonsNormalColor; // 0x0400096D
        Type#30099 filterButtonsSelectedColor; // 0x0400096E
        Type#43253 logWindowTR; // 0x0400096F
        Type#43253 canvasTR; // 0x04000970
        Type#43253 logItemsContainer; // 0x04000971
        Type#37919 commandInputField; // 0x04000972
        Type#37626 collapseButton; // 0x04000973
        Type#37626 filterInfoButton; // 0x04000974
        Type#37626 filterWarningButton; // 0x04000975
        Type#37626 filterErrorButton; // 0x04000976
        Type#46461 infoEntryCountText; // 0x04000977
        Type#46461 warningEntryCountText; // 0x04000978
        Type#46461 errorEntryCountText; // 0x04000979
        Type#33905 snapToBottomButton; // 0x0400097A
        Type#29438 logWindowCanvasGroup; // 0x0400097B
        Type#31454 popupManager; // 0x0400097C
        Type#44225 logItemsScrollRect; // 0x0400097D
        Type#31457 recycledListView; // 0x0400097E
        Type#38101 infoEntryCount; // 0x0400097F
        Type#38101 warningEntryCount; // 0x04000980
        Type#38101 errorEntryCount; // 0x04000981
        Type#28949 isLogWindowVisible; // 0x04000982
        Type#28949 screenDimensionsChanged; // 0x04000983
        Type#28949 isCollapseOn; // 0x04000984
        Type#31442 logFilter; // 0x04000985
        Type#28949 snapToBottom; // 0x04000986
        Type#17772 collapsedLogEntries; // 0x04000987
        Type#8109 collapsedLogEntriesMap; // 0x04000988
        Type#31446 uncollapsedLogEntriesIndices; // 0x04000989
        Type#31446 indicesOfListEntriesToShow; // 0x0400098A
        Type#18194 queuedLogs; // 0x0400098B
        Type#17773 pooledLogItems; // 0x0400098C
        Type#7595 commandHistory; // 0x0400098D
        Type#38101 commandHistoryIndex; // 0x0400098E
        Type#42365 nullPointerEventData; // 0x0400098F
        private System.Void Awake(); // 0x06001113
        private System.Void OnEnable(); // 0x06001114
        private System.Void OnDisable(); // 0x06001115
        private System.Void Start(); // 0x06001116
        private System.Void OnRectTransformDimensionsChange(); // 0x06001117
        private System.Void LateUpdate(); // 0x06001118
        public System.Void ShowLogWindow(); // 0x06001119
        public System.Void ShowPopup(); // 0x0600111A
        public System.Char OnValidateCommand(System.String text, System.Int32 charIndex, System.Char addedChar); // 0x0600111B
        private System.Void ReceivedLog(System.String logString, System.String stackTrace, UnityEngine.LogType logType); // 0x0600111C
        public System.Void SetSnapToBottom(System.Boolean snapToBottom); // 0x0600111D
        public System.Void ValidateScrollPosition(); // 0x0600111E
        public System.Void HideButtonPressed(); // 0x0600111F
        public System.Void ClearButtonPressed(); // 0x06001120
        public System.Void CollapseButtonPressed(); // 0x06001121
        public System.Void FilterLogButtonPressed(); // 0x06001122
        public System.Void FilterWarningButtonPressed(); // 0x06001123
        public System.Void FilterErrorButtonPressed(); // 0x06001124
        public System.Void Resize(UnityEngine.EventSystems.BaseEventData dat); // 0x06001125
        private System.Void FilterLogs(); // 0x06001126
        public System.String GetAllLogs(); // 0x06001127
        private System.Void SaveLogsToFile(); // 0x06001128
        public System.Void PoolLogItem(IngameDebugConsole.DebugLogItem logItem); // 0x06001129
        public IngameDebugConsole.DebugLogItem PopLogItem(); // 0x0600112A
        public System.Void .ctor(); // 0x0600112B
    }

    // Token: 0x0200034F | TypeDefIndex: 14474
    public class DebugLogPopup : UnityEngine.MonoBehaviour, UnityEngine.EventSystems.IPointerClickHandler, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IBeginDragHandler, UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IEndDragHandler
    {
        Type#43253 popupTransform; // 0x04000990
        Type#49075 halfSize; // 0x04000991
        Type#37626 backgroundImage; // 0x04000992
        Type#29438 canvasGroup; // 0x04000993
        Type#31450 debugManager; // 0x04000994
        Type#46461 newInfoCountText; // 0x04000995
        Type#46461 newWarningCountText; // 0x04000996
        Type#46461 newErrorCountText; // 0x04000997
        Type#30099 alertColorInfo; // 0x04000998
        Type#30099 alertColorWarning; // 0x04000999
        Type#30099 alertColorError; // 0x0400099A
        Type#38101 newInfoCount; // 0x0400099B
        Type#38101 newWarningCount; // 0x0400099C
        Type#38101 newErrorCount; // 0x0400099D
        Type#30099 normalColor; // 0x0400099E
        Type#28949 isPopupBeingDragged; // 0x0400099F
        Type#35725 moveToPosCoroutine; // 0x040009A0
        private System.Void Awake(); // 0x0600112C
        private System.Void Start(); // 0x0600112D
        public System.Void OnViewportDimensionsChanged(); // 0x0600112E
        public System.Void NewInfoLogArrived(); // 0x0600112F
        public System.Void NewWarningLogArrived(); // 0x06001130
        public System.Void NewErrorLogArrived(); // 0x06001131
        private System.Void Reset(); // 0x06001132
        private System.Collections.IEnumerator MoveToPosAnimation(UnityEngine.Vector3 targetPos); // 0x06001133
        public virtual System.Void OnPointerClick(UnityEngine.EventSystems.PointerEventData data); // 0x06001134
        public System.Void Show(); // 0x06001135
        public System.Void Hide(); // 0x06001136
        public virtual System.Void OnBeginDrag(UnityEngine.EventSystems.PointerEventData data); // 0x06001137
        public virtual System.Void OnDrag(UnityEngine.EventSystems.PointerEventData data); // 0x06001138
        public virtual System.Void OnEndDrag(UnityEngine.EventSystems.PointerEventData data); // 0x06001139
        public System.Void .ctor(); // 0x0600113A

        // Token: 0x02000350 | TypeDefIndex: 14473
        private sealed class <MoveToPosAnimation>d__24 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040009A1
            Type#41085 <>2__current; // 0x040009A2
            Type#31455 <>4__this; // 0x040009A3
            Type#49110 targetPos; // 0x040009A4
            Type#44806 <modifier>5__2; // 0x040009A5
            Type#49107 <initialPos>5__3; // 0x040009A6
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000137
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000138
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600113B
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600113C
            private virtual System.Boolean MoveNext(); // 0x0600113D
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600113E
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600113F
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06001140
        }
    }

    // Token: 0x02000351 | TypeDefIndex: 14475
    public class DebugLogRecycledListView : UnityEngine.MonoBehaviour
    {
        Type#43253 transformComponent; // 0x040009A7
        Type#43253 viewportTransform; // 0x040009A8
        Type#31450 debugManager; // 0x040009A9
        Type#30099 logItemNormalColor1; // 0x040009AA
        Type#30099 logItemNormalColor2; // 0x040009AB
        Type#30099 logItemSelectedColor; // 0x040009AC
        Type#31450 manager; // 0x040009AD
        Type#44806 logItemHeight; // 0x040009AE
        Type#44806 _1OverLogItemHeight; // 0x040009AF
        Type#44806 viewportHeight; // 0x040009B0
        Type#17772 collapsedLogEntries; // 0x040009B1
        Type#31446 indicesOfEntriesToShow; // 0x040009B2
        Type#38101 indexOfSelectedLogEntry; // 0x040009B3
        Type#44806 positionOfSelectedLogEntry; // 0x040009B4
        Type#44806 heightOfSelectedLogEntry; // 0x040009B5
        Type#44806 deltaHeightOfSelectedLogEntry; // 0x040009B6
        Type#8184 logItemsAtIndices; // 0x040009B7
        Type#28949 isCollapseOn; // 0x040009B8
        Type#38101 currentTopIndex; // 0x040009B9
        Type#38101 currentBottomIndex; // 0x040009BA
        System.Single ItemHeight { get; } // 0x17000139
        System.Single SelectedItemHeight { get; } // 0x1700013A
        public System.Single get_ItemHeight(); // 0x06001141
        public System.Single get_SelectedItemHeight(); // 0x06001142
        private System.Void Awake(); // 0x06001143
        public System.Void Initialize(IngameDebugConsole.DebugLogManager manager, Type#17771 collapsedLogEntries, IngameDebugConsole.DebugLogIndexList indicesOfEntriesToShow, System.Single logItemHeight); // 0x06001144
        public System.Void SetCollapseMode(System.Boolean collapse); // 0x06001145
        public System.Void OnLogItemClicked(IngameDebugConsole.DebugLogItem item); // 0x06001146
        public System.Void DeselectSelectedLogItem(); // 0x06001147
        public System.Void OnLogEntriesUpdated(System.Boolean updateAllVisibleItemContents); // 0x06001148
        public System.Void OnCollapsedLogEntryAtIndexUpdated(System.Int32 index); // 0x06001149
        public System.Void OnViewportDimensionsChanged(); // 0x0600114A
        private System.Void HardResetItems(); // 0x0600114B
        private System.Void CalculateContentHeight(); // 0x0600114C
        public System.Void UpdateItemsInTheList(System.Boolean updateAllVisibleItemContents); // 0x0600114D
        private System.Void CreateLogItemsBetweenIndices(System.Int32 topIndex, System.Int32 bottomIndex); // 0x0600114E
        private System.Void CreateLogItemAtIndex(System.Int32 index); // 0x0600114F
        private System.Void DestroyLogItemsBetweenIndices(System.Int32 topIndex, System.Int32 bottomIndex); // 0x06001150
        private System.Void UpdateLogItemContentsBetweenIndices(System.Int32 topIndex, System.Int32 bottomIndex); // 0x06001151
        private System.Void ColorLogItem(IngameDebugConsole.DebugLogItem logItem, System.Int32 index); // 0x06001152
        public System.Void .ctor(); // 0x06001153
    }

    // Token: 0x02000352 | TypeDefIndex: 14476
    public class DebugsOnScrollListener : UnityEngine.MonoBehaviour, UnityEngine.EventSystems.IScrollHandler, UnityEngine.EventSystems.IEventSystemHandler, UnityEngine.EventSystems.IBeginDragHandler, UnityEngine.EventSystems.IEndDragHandler
    {
        Type#44226 debugsScrollRect; // 0x040009BB
        Type#31451 debugLogManager; // 0x040009BC
        public virtual System.Void OnScroll(UnityEngine.EventSystems.PointerEventData data); // 0x06001154
        public virtual System.Void OnBeginDrag(UnityEngine.EventSystems.PointerEventData data); // 0x06001155
        public virtual System.Void OnEndDrag(UnityEngine.EventSystems.PointerEventData data); // 0x06001156
        public System.Void OnScrollbarDragStart(UnityEngine.EventSystems.BaseEventData data); // 0x06001157
        public System.Void OnScrollbarDragEnd(UnityEngine.EventSystems.BaseEventData data); // 0x06001158
        private System.Boolean IsScrollbarAtBottom(); // 0x06001159
        public System.Void .ctor(); // 0x0600115A
    }

}