// Assembly: Assembly-CSharp.dll

namespace BusinessTour.BuildingConfig
{
    // Token: 0x0200153F | TypeDefIndex: 5438
    public interface ICustomBuildingsConfig : BusinessTour.BuildingConfig.IBuildingsConfig
    {
        System.Boolean Add(BusinessTour.BuildingConfig.BuildingsGroup key, BusinessTour.BuildingConfig.IBuildingData value); // 0x06008BA2
    }

    // Token: 0x02001540 | TypeDefIndex: 5439
    public class CustomBuildingsConfig : BusinessTour.BuildingConfig.ICustomBuildingsConfig, BusinessTour.BuildingConfig.IBuildingsConfig
    {
        Type#11709 Data; // 0x040043ED
        Type#28909 <BuildingsType>k__BackingField; // 0x040043EE
        BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding BuildingsType { get; } // 0x170023B5
        public virtual BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding get_BuildingsType(); // 0x06008BA3
        public System.Void .ctor(BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding buildingsType); // 0x06008BA4
        public virtual System.Boolean TryGetBuildingData(BusinessTour.BuildingConfig.BuildingsGroup decorationType, Type#24609 data); // 0x06008BA5
        public virtual System.Boolean Add(BusinessTour.BuildingConfig.BuildingsGroup decorationType, BusinessTour.BuildingConfig.IBuildingData data); // 0x06008BA6
    }

    // Token: 0x02001541 | TypeDefIndex: 5440
    public interface IBuildingData
    {
        BusinessTour.BuildingConfig.ViewType ViewType { get; } // 0x170023B6
        System.String BuildingSuit { get; } // 0x170023B7
        Type#18327 LevelBuildingNames { get; } // 0x170023B8
        BusinessTour.BuildingConfig.ViewType get_ViewType(); // 0x06008BA7
        System.String get_BuildingSuit(); // 0x06008BA8
        Type#18327 get_LevelBuildingNames(); // 0x06008BA9
        System.String GetContainerName(BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding type); // 0x06008BAA
        System.String GetMaterialName(BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding buildingsType, System.Boolean isDark); // 0x06008BAB
        System.Boolean TryGetDescriptionKey(Type#24856 descriptionKey); // 0x06008BAC
        BusinessTour.BuildingConfig.IBuildingSpriteData GetSpriteData(System.Int32 level, BusinessTour.PlayerColor color); // 0x06008BAD
    }

    // Token: 0x02001542 | TypeDefIndex: 5441
    public class BuildingData : UnityEngine.ScriptableObject, BusinessTour.BuildingConfig.IBuildingData
    {
        Type#29633 _cellType; // 0x040043EF
        Type#49251 _viewType; // 0x040043F0
        Type#45723 _buildingSuit; // 0x040043F1
        Type#18328 _levelBuildingNames; // 0x040043F2
        Type#45723 _descriptionKey; // 0x040043F3
        BusinessTour.BuildingConfig.ViewType ViewType { get; } // 0x170023B9
        System.String BuildingSuit { get; } // 0x170023BA
        Type#18327 LevelBuildingNames { get; } // 0x170023BB
        public virtual BusinessTour.BuildingConfig.ViewType get_ViewType(); // 0x06008BAE
        public virtual System.String get_BuildingSuit(); // 0x06008BAF
        public virtual Type#18327 get_LevelBuildingNames(); // 0x06008BB0
        private virtual System.Boolean BusinessTour.BuildingConfig.IBuildingData.TryGetDescriptionKey(Type#24856 descriptionKey); // 0x06008BB1
        private virtual System.String BusinessTour.BuildingConfig.IBuildingData.GetContainerName(BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding type); // 0x06008BB2
        private virtual System.String BusinessTour.BuildingConfig.IBuildingData.GetMaterialName(BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding buildingsType, System.Boolean isDark); // 0x06008BB3
        private virtual BusinessTour.BuildingConfig.IBuildingSpriteData BusinessTour.BuildingConfig.IBuildingData.GetSpriteData(System.Int32 level, BusinessTour.PlayerColor color); // 0x06008BB4
        public System.Void .ctor(); // 0x06008BB5
    }

    // Token: 0x02001543 | TypeDefIndex: 5442
    public interface IBuildingsConfig
    {
        BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding BuildingsType { get; } // 0x170023BC
        BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding get_BuildingsType(); // 0x06008BB6
        System.Boolean TryGetBuildingData(BusinessTour.BuildingConfig.BuildingsGroup decorationType, Type#24609 data); // 0x06008BB7
    }

    // Token: 0x02001544 | TypeDefIndex: 5443
    public class BuildingsDataDictionary : Type#21945
    {
        public System.Void .ctor(); // 0x06008BB8
    }

    // Token: 0x02001545 | TypeDefIndex: 5444
    public class BuildingsConfig : UnityEngine.ScriptableObject, BusinessTour.BuildingConfig.IBuildingsConfig
    {
        Type#25953 NecessaryGroups; // 0x040043F4
        Type#28908 _buildingsType; // 0x040043F5
        Type#29130 _buildingsData; // 0x040043F6
        BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding BuildingsType { get; } // 0x170023BD
        public virtual BusinessTour.BoardDecorationsConfig.BoardDecorationBuilding get_BuildingsType(); // 0x06008BB9
        public virtual System.Boolean TryGetBuildingData(BusinessTour.BuildingConfig.BuildingsGroup decorationType, Type#24609 data); // 0x06008BBA
        private System.Void OnValidate(); // 0x06008BBB
        public System.Void .ctor(); // 0x06008BBC
        private static System.Void .cctor(); // 0x06008BBD
    }

    // Token: 0x02001546 | TypeDefIndex: 5445
    public interface IBuildingSpriteData
    {
        BusinessTour.BuildingConfig.SpriteName SpriteName { get; } // 0x170023BE
        BusinessTour.BuildingConfig.SpriteName DisabledSpriteName { get; } // 0x170023BF
        BusinessTour.BuildingConfig.MaskName MaskName { get; } // 0x170023C0
        BusinessTour.BuildingConfig.SpriteName get_SpriteName(); // 0x06008BBE
        BusinessTour.BuildingConfig.SpriteName get_DisabledSpriteName(); // 0x06008BBF
        BusinessTour.BuildingConfig.MaskName get_MaskName(); // 0x06008BC0
    }

    // Token: 0x02001547 | TypeDefIndex: 5446
    public struct BuildingSpriteData : BusinessTour.BuildingConfig.IBuildingSpriteData
    {
        Type#45304 <SpriteName>k__BackingField; // 0x040043F7
        Type#39791 <MaskName>k__BackingField; // 0x040043F8
        Type#45304 <DisabledSpriteName>k__BackingField; // 0x040043F9
        BusinessTour.BuildingConfig.SpriteName SpriteName { get; } // 0x170023C1
        BusinessTour.BuildingConfig.MaskName MaskName { get; } // 0x170023C2
        BusinessTour.BuildingConfig.SpriteName DisabledSpriteName { get; } // 0x170023C3
        public virtual BusinessTour.BuildingConfig.SpriteName get_SpriteName(); // 0x06008BC1
        public virtual BusinessTour.BuildingConfig.MaskName get_MaskName(); // 0x06008BC2
        public virtual BusinessTour.BuildingConfig.SpriteName get_DisabledSpriteName(); // 0x06008BC3
        public System.Void .ctor(BusinessTour.BuildingConfig.SpriteName spriteName, BusinessTour.BuildingConfig.SpriteName disabledSpriteName, BusinessTour.BuildingConfig.MaskName maskName); // 0x06008BC4
        public System.Void .ctor(BusinessTour.BuildingConfig.SpriteName spriteName, BusinessTour.BuildingConfig.SpriteName disabledSpriteName); // 0x06008BC5
    }

    // Token: 0x02001548 | TypeDefIndex: 5447
    public enum BuildingsGroup
    {
        Type#38121 value__; // 0x040043FA
        Type#29137 UNDEFINED; // 0x040043FB
        Type#29137 NoBuilding; // 0x040043FC
        Type#29137 BottomLeftFirst; // 0x040043FD
        Type#29137 BottomLeftSecond; // 0x040043FE
        Type#29137 TopLeftFirst; // 0x040043FF
        Type#29137 TopLeftSecond; // 0x04004400
        Type#29137 TopRightFirst; // 0x04004401
        Type#29137 TopRightSecond; // 0x04004402
        Type#29137 BottomRightFirst; // 0x04004403
        Type#29137 BottomRightSecond; // 0x04004404
        Type#29137 ResortFirst; // 0x04004405
        Type#29137 ResortSecond; // 0x04004406
        Type#29137 ResortThird; // 0x04004407
        Type#29137 ResortFourth; // 0x04004408
    }

    // Token: 0x02001549 | TypeDefIndex: 5448
    public struct MaskName
    {
        Type#45731 Name; // 0x04004409
        public System.Void .ctor(System.String name); // 0x06008BC6
        public static System.String op_Implicit(BusinessTour.BuildingConfig.MaskName maskName); // 0x06008BC7
        public static BusinessTour.BuildingConfig.MaskName op_Explicit(System.String maskName); // 0x06008BC8
    }

    // Token: 0x0200154A | TypeDefIndex: 5449
    public struct SpriteName
    {
        Type#45731 Name; // 0x0400440A
        public System.Void .ctor(System.String name); // 0x06008BC9
        public static System.String op_Implicit(BusinessTour.BuildingConfig.SpriteName spriteName); // 0x06008BCA
        public static BusinessTour.BuildingConfig.SpriteName op_Explicit(System.String spriteName); // 0x06008BCB
    }

    // Token: 0x0200154B | TypeDefIndex: 5450
    public enum ViewType
    {
        Type#38121 value__; // 0x0400440B
        Type#49252 view3d; // 0x0400440C
        Type#49252 view2d; // 0x0400440D
        Type#49252 view2dV2; // 0x0400440E
    }

}