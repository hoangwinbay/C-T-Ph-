// Assembly: Assembly-CSharp.dll

namespace BusinessTour.UserGeneratedContent
{
    // Token: 0x020014FA | TypeDefIndex: 5369
    public interface IUserGeneratedContentCache
    {
        System.Void InitializeCache(); // 0x060089DF
        System.Void AddToCache(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, Type#26702 data); // 0x060089E0
        System.Boolean TryGetValue(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, Type#24413 result); // 0x060089E1
        System.Void RemoveFromCache(System.String itemId); // 0x060089E2
    }

    // Token: 0x020014FB | TypeDefIndex: 5370
    public interface IUserGeneratedContentItem
    {
        System.String Id { get; } // 0x17002354
        System.String Name { get; } // 0x17002355
        System.String Description { get; } // 0x17002356
        Type#18327 Tags { get; } // 0x17002357
        BusinessTour.UserGeneratedContent.UserGeneratedContentType Type { get; } // 0x17002358
        System.String DirectoryPath { get; } // 0x17002359
        System.String get_Id(); // 0x060089E3
        System.String get_Name(); // 0x060089E4
        System.String get_Description(); // 0x060089E5
        Type#18327 get_Tags(); // 0x060089E6
        BusinessTour.UserGeneratedContent.UserGeneratedContentType get_Type(); // 0x060089E7
        System.String get_DirectoryPath(); // 0x060089E8
        Type#12514 SaveLocalFiles(); // 0x060089E9
        System.Void ClearLocalFiles(); // 0x060089EA
    }

    // Token: 0x020014FC | TypeDefIndex: 5371
    public interface IUserGeneratedContentProvider
    {
        System.Boolean TryGetItemInfoFromCache(System.String itemId, Type#24931 info); // 0x060089EB
        System.Boolean TryGetCurrentUserContentInfoFromCache(Type#24256 result); // 0x060089EC
        System.Void GetCurrentUserContentInfo(Type#6119 onSuccess, Type#6799 onFailed); // 0x060089ED
        System.Void GetItemInfo(System.String itemId, Type#6873 onSuccess, Type#6805 onFailed); // 0x060089EE
        System.Void DeleteItem(System.String itemId, System.Action onSuccess, Type#6799 onFailed); // 0x060089EF
        System.Void UpdateOrCreateDraftItem(BusinessTour.UserGeneratedContent.IUserGeneratedContentItem item, Type#6873 onSuccess, Type#6805 onFailed); // 0x060089F0
        System.Void CreateDraftItem(BusinessTour.UserGeneratedContent.IUserGeneratedContentItem item, Type#6873 onSuccess, Type#6805 onFailed); // 0x060089F1
        System.Void UpdateDraftItem(BusinessTour.UserGeneratedContent.IUserGeneratedContentItem item, Type#6873 onSuccess, Type#6805 onFailed); // 0x060089F2
        System.Void PublishDraftItem(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, System.Action onSuccess, Type#6805 onFailed); // 0x060089F3
    }

    // Token: 0x020014FD | TypeDefIndex: 5372
    public struct RemoteFileInfo
    {
        Type#45734 Id; // 0x04004305
        Type#45734 Url; // 0x04004306
        Type#45734 Type; // 0x04004307
        public System.Void .ctor(System.String id, System.String url, System.String type); // 0x060089F4
    }

    // Token: 0x020014FE | TypeDefIndex: 5374
    public class ShallowUserGeneratedContentCache : BusinessTour.UserGeneratedContent.IUserGeneratedContentCache
    {
        Type#8371 CachedItems; // 0x04004308
        public virtual System.Void InitializeCache(); // 0x060089F5
        public virtual System.Void AddToCache(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, Type#26702 data); // 0x060089F6
        public virtual System.Void RemoveFromCache(System.String itemId); // 0x060089F7
        public virtual System.Boolean TryGetValue(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, Type#24413 result); // 0x060089F8
        public System.Void .ctor(); // 0x060089F9

        // Token: 0x020014FF | TypeDefIndex: 5373
        private sealed class <>c__DisplayClass3_0
        {
            Type#45727 itemId; // 0x04004309
            public System.Void .ctor(); // 0x060089FA
            internal System.Boolean <RemoveFromCache>b__0(Type#17271 it); // 0x060089FB
        }
    }

    // Token: 0x02001500 | TypeDefIndex: 5377
    public class UserGeneratedContentCache : BusinessTour.UserGeneratedContent.IUserGeneratedContentCache
    {
        Type#45744 CACHE_FOLDER; // 0x0400430A
        Type#45744 CACHE_CONFIG_NAME; // 0x0400430B
        Type#45744 FILE_NAME_FORMAT; // 0x0400430C
        Type#46859 _cacheLifeTime; // 0x0400430D
        Type#45731 _rootPath; // 0x0400430E
        Type#45731 _cacheConfigPath; // 0x0400430F
        Type#18467 _hddCachedItems; // 0x04004310
        System.Boolean IsDirectoryAndConfigFileExists { get; } // 0x1700235A
        private System.Boolean get_IsDirectoryAndConfigFileExists(); // 0x060089FC
        public System.Void .ctor(System.String subfolder); // 0x060089FD
        public virtual System.Void InitializeCache(); // 0x060089FE
        public virtual System.Void AddToCache(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, Type#26702 data); // 0x060089FF
        private System.Void CreateClearConfigFile(); // 0x06008A00
        private System.Void AddToCacheInternal(System.String itemId, System.DateTime lastUpdated, Type#26702 data); // 0x06008A01
        public virtual System.Boolean TryGetValue(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, Type#24413 result); // 0x06008A02
        public System.Boolean TryGetValueInternal(System.String itemId, Type#19066 lastModified, Type#24413 result); // 0x06008A03
        public virtual System.Void RemoveFromCache(System.String itemId); // 0x06008A04
        private System.Void SaveConfig(); // 0x06008A05

        // Token: 0x02001501 | TypeDefIndex: 5375
        private sealed class <>c__DisplayClass15_0
        {
            Type#45727 itemId; // 0x04004311
            public System.Void .ctor(); // 0x06008A06
            internal System.Boolean <TryGetValueInternal>b__0(BusinessTour.UserGeneratedContent.UserGeneratedContentCacheItem x); // 0x06008A07
        }

        // Token: 0x02001502 | TypeDefIndex: 5376
        private sealed class <>c__DisplayClass16_0
        {
            Type#45727 itemId; // 0x04004312
            public System.Void .ctor(); // 0x06008A08
            internal System.Boolean <RemoveFromCache>b__0(BusinessTour.UserGeneratedContent.UserGeneratedContentCacheItem x); // 0x06008A09
        }
    }

    // Token: 0x02001503 | TypeDefIndex: 5378
    public class UserGeneratedContentCacheItem
    {
        Type#45734 Id; // 0x04004313
        Type#31364 LastModifiedDate; // 0x04004314
        Type#16398 FileNames; // 0x04004315
        public System.Void .ctor(System.String id, System.DateTime lastModifiedDate, Type#16394 fileNames); // 0x06008A0A
    }

    // Token: 0x02001504 | TypeDefIndex: 5379
    public abstract class UserGeneratedContentItem : BusinessTour.UserGeneratedContent.IUserGeneratedContentItem
    {
        Type#45746 USER_GENERATED_CONTENT_FOLDER; // 0x04004316
        Type#45746 FILE_NAME_FORMAT; // 0x04004317
        Type#45737 RootPath; // 0x04004318
        Type#8464 CachedFiles; // 0x04004319
        Type#26526 ContentData; // 0x0400431A
        Type#45723 <Id>k__BackingField; // 0x0400431B
        Type#45723 <Name>k__BackingField; // 0x0400431C
        Type#45723 <Description>k__BackingField; // 0x0400431D
        Type#18328 <Tags>k__BackingField; // 0x0400431E
        System.String Id { get; set; } // 0x1700235B
        System.String Name { get; set; } // 0x1700235C
        System.String Description { get; set; } // 0x1700235D
        Type#18327 Tags { get; set; } // 0x1700235E
        BusinessTour.UserGeneratedContent.UserGeneratedContentType Type { get; } // 0x1700235F
        System.String DirectoryPath { get; } // 0x17002360
        public virtual System.String get_Id(); // 0x06008A0B
        private System.Void set_Id(System.String value); // 0x06008A0C
        public virtual System.String get_Name(); // 0x06008A0D
        private System.Void set_Name(System.String value); // 0x06008A0E
        public virtual System.String get_Description(); // 0x06008A0F
        private System.Void set_Description(System.String value); // 0x06008A10
        public virtual Type#18327 get_Tags(); // 0x06008A11
        private System.Void set_Tags(Type#18327 value); // 0x06008A12
        public abstract BusinessTour.UserGeneratedContent.UserGeneratedContentType get_Type(); // 0x06008A13
        public virtual System.String get_DirectoryPath(); // 0x06008A14
        public System.Void .ctor(System.String id, System.String name, System.String description, Type#26517 content); // 0x06008A15
        public System.Void AddTags(Type#26702 tags); // 0x06008A16
        public virtual System.Void ClearLocalFiles(); // 0x06008A17
        public virtual Type#12514 SaveLocalFiles(); // 0x06008A18
        protected virtual System.String SaveDataToFile(System.String path, System.Object data); // 0x06008A19
        public static Type#25965 ReadFile(System.String path); // 0x06008A1A
        private static System.Void .cctor(); // 0x06008A1B
        internal static System.Boolean <ReadFile>g__IsTextFile|30_0(System.String path); // 0x06008A1C
    }

    // Token: 0x02001505 | TypeDefIndex: 5381
    public class UserGeneratedContentItemInfo
    {
        Type#45744 NeutralKey; // 0x0400431F
        Type#18221 Files; // 0x04004320
        Type#18334 Tags; // 0x04004321
        Type#29522 PlayfabItem; // 0x04004322
        Type#45734 Name; // 0x04004323
        Type#45734 Description; // 0x04004324
        Type#48804 Type; // 0x04004325
        System.String Id { get; } // 0x17002361
        System.String CreatorId { get; } // 0x17002362
        Type#19066 CreationDate { get; } // 0x17002363
        Type#19066 LastModifiedDate { get; } // 0x17002364
        Type#16386 FileInfos { get; } // 0x17002365
        public System.String get_Id(); // 0x06008A1D
        public System.String get_CreatorId(); // 0x06008A1E
        public Type#19066 get_CreationDate(); // 0x06008A1F
        public Type#19066 get_LastModifiedDate(); // 0x06008A20
        public Type#16386 get_FileInfos(); // 0x06008A21
        public System.Void .ctor(PlayFab.EconomyModels.CatalogItem playfabItem); // 0x06008A22
        public System.Boolean ContainsTag(System.String tag); // 0x06008A23

        // Token: 0x02001506 | TypeDefIndex: 5380
        private sealed class <>c
        {
            Type#58748 <>9; // 0x04004326
            Type#10389 <>9__17_0; // 0x04004327
            private static System.Void .cctor(); // 0x06008A24
            public System.Void .ctor(); // 0x06008A25
            internal BusinessTour.UserGeneratedContent.RemoteFileInfo <.ctor>b__17_0(PlayFab.EconomyModels.Content file); // 0x06008A26
        }
    }

    // Token: 0x02001507 | TypeDefIndex: 5382
    public class UserGeneratedContentMap : BusinessTour.UserGeneratedContent.UserGeneratedContentItem
    {
        Type#45747 FileName; // 0x04004328
        Type#35699 MapData; // 0x04004329
        BusinessTour.UserGeneratedContent.UserGeneratedContentType Type { get; } // 0x17002366
        BusinessTour.IEditableUserMapData Content { get; } // 0x17002367
        public virtual BusinessTour.UserGeneratedContent.UserGeneratedContentType get_Type(); // 0x06008A27
        public BusinessTour.IEditableUserMapData get_Content(); // 0x06008A28
        public System.Void .ctor(System.String name, System.String description, BusinessTour.IEditableUserMapData map); // 0x06008A29
        public virtual Type#12514 SaveLocalFiles(); // 0x06008A2A
        public static System.String SerializeJson(BusinessTour.IUserMapData mapData); // 0x06008A2B
        public static BusinessTour.IEditableUserMapData DeserializeJson(System.String json, System.String itemId); // 0x06008A2C
    }

    // Token: 0x02001508 | TypeDefIndex: 5396
    public class UserGeneratedContentProvider : BusinessTour.Entity, BusinessTour.UserGeneratedContent.IUserGeneratedContentProvider
    {
        Type#45744 NeutralLocaleKey; // 0x0400432A
        Type#45744 UgcType; // 0x0400432B
        Type#38124 MaxDraftItemPerRequest; // 0x0400432C
        Type#8524 CachedItems; // 0x0400432D
        Type#28949 _isCurrentUserContentCached; // 0x0400432E
        public System.Void .ctor(BusinessTour.IContext context); // 0x06008A2D
        public virtual System.Boolean TryGetItemInfoFromCache(System.String itemId, Type#24931 info); // 0x06008A2E
        public virtual System.Boolean TryGetCurrentUserContentInfoFromCache(Type#24256 result); // 0x06008A2F
        public virtual System.Void GetCurrentUserContentInfo(Type#6119 onSuccess, Type#6799 onFailed); // 0x06008A30
        public virtual System.Void GetItemInfo(System.String itemId, Type#6873 onSuccess, Type#6805 onFailed); // 0x06008A31
        public virtual System.Void DeleteItem(System.String itemId, System.Action onSuccess, Type#6799 onFailed); // 0x06008A32
        public virtual System.Void UpdateOrCreateDraftItem(BusinessTour.UserGeneratedContent.IUserGeneratedContentItem item, Type#6873 onSuccess, Type#6805 onFailed); // 0x06008A33
        public virtual System.Void CreateDraftItem(BusinessTour.UserGeneratedContent.IUserGeneratedContentItem item, Type#6873 onSuccess, Type#6805 onFailed); // 0x06008A34
        public virtual System.Void UpdateDraftItem(BusinessTour.UserGeneratedContent.IUserGeneratedContentItem item, Type#6873 onSuccess, Type#6805 onFailed); // 0x06008A35
        public virtual System.Void PublishDraftItem(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo item, System.Action onSuccess, Type#6805 onFailed); // 0x06008A36
        private System.Void UploadFiles(Type#12514 filePaths, Type#6283 resultCallback, Type#6805 errorCallback); // 0x06008A37
        private System.Void UpdateFiles(Type#12312 files, System.Action onSuccess, Type#6799 onFailed); // 0x06008A38
        private System.String BuildPlayfabError(PlayFab.PlayFabError e); // 0x06008A39
        private System.Boolean <TryGetCurrentUserContentInfoFromCache>b__7_1(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo x); // 0x06008A3A
        internal static System.Collections.IEnumerator <UpdateFiles>g__MakeRequest|16_1(UnityEngine.Networking.UnityWebRequest webRequest, System.Action onRequestSuccess, Type#6799 onRequestFailed); // 0x06008A3B

        // Token: 0x02001509 | TypeDefIndex: 5383
        private sealed class <<UpdateFiles>g__MakeRequest|16_1>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x0400432F
            Type#41085 <>2__current; // 0x04004330
            Type#48460 webRequest; // 0x04004331
            Type#27436 onRequestSuccess; // 0x04004332
            Type#6801 onRequestFailed; // 0x04004333
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002368
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17002369
            public System.Void .ctor(System.Int32 <>1__state); // 0x06008A3C
            private virtual System.Void System.IDisposable.Dispose(); // 0x06008A3D
            private virtual System.Boolean MoveNext(); // 0x06008A3E
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06008A3F
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06008A40
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06008A41
        }

        // Token: 0x0200150A | TypeDefIndex: 5384
        private sealed class <>c
        {
            Type#58751 <>9; // 0x04004334
            Type#10298 <>9__7_0; // 0x04004335
            Type#10369 <>9__8_3; // 0x04004336
            private static System.Void .cctor(); // 0x06008A42
            public System.Void .ctor(); // 0x06008A43
            internal BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo <TryGetCurrentUserContentInfoFromCache>b__7_0(Type#17297 x); // 0x06008A44
            internal BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo <GetCurrentUserContentInfo>b__8_3(PlayFab.EconomyModels.CatalogItem x); // 0x06008A45
        }

        // Token: 0x0200150B | TypeDefIndex: 5385
        private sealed class <>c__DisplayClass10_0
        {
            Type#6801 onFailed; // 0x04004337
            Type#48799 <>4__this; // 0x04004338
            Type#45727 itemId; // 0x04004339
            Type#27436 onSuccess; // 0x0400433A
            public System.Void .ctor(); // 0x06008A46
            internal System.Void <DeleteItem>b__0(PlayFab.PlayFabError e); // 0x06008A47
            internal System.Void <DeleteItem>g__OnSuccess|1(PlayFab.EconomyModels.DeleteItemResponse response); // 0x06008A48
        }

        // Token: 0x0200150C | TypeDefIndex: 5386
        private sealed class <>c__DisplayClass11_0
        {
            Type#48799 <>4__this; // 0x0400433B
            Type#37443 item; // 0x0400433C
            Type#6874 onSuccess; // 0x0400433D
            Type#6801 onFailed; // 0x0400433E
            public System.Void .ctor(); // 0x06008A49
            internal System.Void <UpdateOrCreateDraftItem>g__OnFailedToUpdate|0(System.String e); // 0x06008A4A
        }

        // Token: 0x0200150D | TypeDefIndex: 5387
        private sealed class <>c__DisplayClass12_0
        {
            Type#37443 item; // 0x0400433F
            Type#6801 onFailed; // 0x04004340
            Type#48799 <>4__this; // 0x04004341
            Type#6874 onSuccess; // 0x04004342
            public System.Void .ctor(); // 0x06008A4B
            internal System.Void <CreateDraftItem>g__OnFilesUploaded|0(PlayFab.EconomyModels.CreateUploadUrlsResponse response); // 0x06008A4C
            internal System.Void <CreateDraftItem>b__3(PlayFab.PlayFabError e); // 0x06008A4D
            internal System.Void <CreateDraftItem>g__OnFailedToUpload|1(System.String error); // 0x06008A4E
            internal System.Void <CreateDraftItem>g__OnItemCreated|2(PlayFab.EconomyModels.CreateDraftItemResponse response); // 0x06008A4F
        }

        // Token: 0x0200150E | TypeDefIndex: 5388
        private sealed class <>c__DisplayClass13_0
        {
            Type#37443 item; // 0x04004343
            Type#6801 onFailed; // 0x04004344
            Type#48799 <>4__this; // 0x04004345
            Type#6874 onSuccess; // 0x04004346
            public System.Void .ctor(); // 0x06008A50
            internal System.Void <UpdateDraftItem>g__OnItemInfoReceived|0(Type#16402 userContent); // 0x06008A51
            internal System.Boolean <UpdateDraftItem>b__1(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo x); // 0x06008A52
            internal System.Void <UpdateDraftItem>b__5(PlayFab.PlayFabError e); // 0x06008A53
            internal System.Void <UpdateDraftItem>g__OnUploadFailed|3(System.String error); // 0x06008A54
            internal System.Void <UpdateDraftItem>g__OnItemUpdated|4(PlayFab.EconomyModels.UpdateDraftItemResponse response); // 0x06008A55
        }

        // Token: 0x0200150F | TypeDefIndex: 5389
        private sealed class <>c__DisplayClass13_1
        {
            Type#48796 info; // 0x04004347
            Type#58756 CS$<>8__locals1; // 0x04004348
            public System.Void .ctor(); // 0x06008A56
            internal System.Void <UpdateDraftItem>g__OnFilesUploaded|2(PlayFab.EconomyModels.CreateUploadUrlsResponse response); // 0x06008A57
        }

        // Token: 0x02001510 | TypeDefIndex: 5390
        private sealed class <>c__DisplayClass14_0
        {
            Type#6801 onFailed; // 0x04004349
            Type#48799 <>4__this; // 0x0400434A
            Type#27436 onSuccess; // 0x0400434B
            public System.Void .ctor(); // 0x06008A58
            internal System.Void <PublishDraftItem>b__0(PlayFab.PlayFabError e); // 0x06008A59
            internal System.Void <PublishDraftItem>g__OnSuccess|1(PlayFab.EconomyModels.PublishDraftItemResponse response); // 0x06008A5A
        }

        // Token: 0x02001511 | TypeDefIndex: 5391
        private sealed class <>c__DisplayClass15_0
        {
            Type#6801 errorCallback; // 0x0400434C
            Type#48799 <>4__this; // 0x0400434D
            Type#8493 files; // 0x0400434E
            Type#6284 resultCallback; // 0x0400434F
            public System.Void .ctor(); // 0x06008A5B
            internal System.Void <UploadFiles>b__0(PlayFab.PlayFabError e); // 0x06008A5C
            internal System.Void <UploadFiles>g__OnUrlsCreated|1(PlayFab.EconomyModels.CreateUploadUrlsResponse response); // 0x06008A5D
        }

        // Token: 0x02001512 | TypeDefIndex: 5392
        private sealed class <>c__DisplayClass15_1
        {
            Type#30868 response; // 0x04004350
            Type#58760 CS$<>8__locals1; // 0x04004351
            public System.Void .ctor(); // 0x06008A5E
            internal System.Void <UploadFiles>b__2(); // 0x06008A5F
        }

        // Token: 0x02001513 | TypeDefIndex: 5393
        private sealed class <>c__DisplayClass16_0
        {
            Type#38105 filesUploaded; // 0x04004352
            Type#12314 files; // 0x04004353
            Type#27436 onSuccess; // 0x04004354
            public System.Void .ctor(); // 0x06008A60
            internal System.Void <UpdateFiles>g__OnFileUploaded|0(); // 0x06008A61
        }

        // Token: 0x02001514 | TypeDefIndex: 5394
        private sealed class <>c__DisplayClass8_0
        {
            Type#45727 continuationToken; // 0x04004355
            Type#6801 onFailed; // 0x04004356
            Type#48799 <>4__this; // 0x04004357
            Type#6120 onSuccess; // 0x04004358
            public System.Void .ctor(); // 0x06008A62
            internal System.Void <GetCurrentUserContentInfo>g__GetNextBatch|0(); // 0x06008A63
            internal System.Void <GetCurrentUserContentInfo>b__2(PlayFab.PlayFabError e); // 0x06008A64
            internal System.Void <GetCurrentUserContentInfo>g__OnSuccess|1(PlayFab.EconomyModels.GetEntityDraftItemsResponse response); // 0x06008A65
        }

        // Token: 0x02001515 | TypeDefIndex: 5395
        private sealed class <>c__DisplayClass9_0
        {
            Type#6801 onFailed; // 0x04004359
            Type#48799 <>4__this; // 0x0400435A
            Type#45727 itemId; // 0x0400435B
            Type#6874 onSuccess; // 0x0400435C
            public System.Void .ctor(); // 0x06008A66
            internal System.Void <GetItemInfo>b__0(PlayFab.PlayFabError e); // 0x06008A67
            internal System.Void <GetItemInfo>g__OnSuccess|1(PlayFab.EconomyModels.GetItemResponse response); // 0x06008A68
        }
    }

    // Token: 0x02001516 | TypeDefIndex: 5397
    public enum UserGeneratedContentType
    {
        Type#38121 value__; // 0x0400435D
        Type#48805 Undefined; // 0x0400435E
        Type#48805 Map; // 0x0400435F
    }

    // Token: 0x02001517 | TypeDefIndex: 5398
    public interface ITournamentCustomMapsProvider
    {
        System.Boolean IsInitialized { get; } // 0x1700236A
        Type#16402 MapItems { get; } // 0x1700236B
        System.Boolean get_IsInitialized(); // 0x06008A69
        Type#16402 get_MapItems(); // 0x06008A6A
        System.Void AddMapLocally(System.String mapName, System.String mapId); // 0x06008A6B
        System.Void DeleteMapLocally(System.String mapId); // 0x06008A6C
        System.String GetMapIdByName(System.String mapName); // 0x06008A6D
        BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo GetItemInfoByName(System.String mapName); // 0x06008A6E
    }

    // Token: 0x02001518 | TypeDefIndex: 5402
    public class TournamentCustomMapsProvider : BusinessTour.Entity, BusinessTour.UserGeneratedContent.ITournamentCustomMapsProvider
    {
        Type#18468 _mapInfos; // 0x04004360
        Type#8495 _mapIds; // 0x04004361
        Type#28949 <IsInitialized>k__BackingField; // 0x04004362
        System.Boolean IsInitialized { get; set; } // 0x1700236C
        Type#16402 MapItems { get; } // 0x1700236D
        public virtual System.Boolean get_IsInitialized(); // 0x06008A6F
        private System.Void set_IsInitialized(System.Boolean value); // 0x06008A70
        public virtual Type#16402 get_MapItems(); // 0x06008A71
        public System.Void .ctor(BusinessTour.IContext context); // 0x06008A72
        public System.Void Initialize(System.String json); // 0x06008A73
        public virtual System.Void AddMapLocally(System.String mapName, System.String mapID); // 0x06008A74
        public virtual System.Void DeleteMapLocally(System.String mapID); // 0x06008A75
        public virtual System.String GetMapIdByName(System.String mapName); // 0x06008A76
        public virtual BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo GetItemInfoByName(System.String mapName); // 0x06008A77
        private System.Void <AddMapLocally>g__OnItemInfoReceived|10_0(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo info); // 0x06008A78
        internal static System.Void <AddMapLocally>g__OnItemInfoReceiveFailed|10_1(System.String error); // 0x06008A79

        // Token: 0x02001519 | TypeDefIndex: 5399
        private sealed class <>c__DisplayClass11_0
        {
            Type#45727 mapID; // 0x04004363
            public System.Void .ctor(); // 0x06008A7A
            internal System.Boolean <DeleteMapLocally>b__0(Type#17291 x); // 0x06008A7B
            internal System.Boolean <DeleteMapLocally>b__1(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo x); // 0x06008A7C
        }

        // Token: 0x0200151A | TypeDefIndex: 5400
        private sealed class <>c__DisplayClass13_0
        {
            Type#45727 mapID; // 0x04004364
            public System.Void .ctor(); // 0x06008A7D
            internal System.Boolean <GetItemInfoByName>b__0(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo map); // 0x06008A7E
        }

        // Token: 0x0200151B | TypeDefIndex: 5401
        private sealed class <>c__DisplayClass9_0
        {
            Type#47063 <>4__this; // 0x04004365
            Type#38105 mapsProcessed; // 0x04004366
            public System.Void .ctor(); // 0x06008A7F
            internal System.Void <Initialize>b__0(Type#17291 x); // 0x06008A80
            internal System.Boolean <Initialize>b__1(); // 0x06008A81
            internal System.Void <Initialize>g__OnItemInfoReceived|2(BusinessTour.UserGeneratedContent.UserGeneratedContentItemInfo info); // 0x06008A82
            internal System.Void <Initialize>g__OnItemInfoReceiveFailed|3(System.String error); // 0x06008A83
            internal System.Void <Initialize>g__OnMapsProcessed|4(); // 0x06008A84
        }
    }

    // Token: 0x0200151C | TypeDefIndex: 5403
    public static class UserGeneratedContentTags
    {
        Type#45747 TournamentMapTag; // 0x04004367
    }

}