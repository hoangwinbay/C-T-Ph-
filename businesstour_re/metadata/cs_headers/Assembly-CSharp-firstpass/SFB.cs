// Assembly: Assembly-CSharp-firstpass.dll

namespace SFB
{
    // Token: 0x02000340 | TypeDefIndex: 14458
    public interface IStandaloneFileBrowser
    {
        Type#26702 OpenFilePanel(System.String title, System.String directory, Type#26159 extensions, System.Boolean multiselect); // 0x060010B5
        Type#26702 OpenFolderPanel(System.String title, System.String directory, System.Boolean multiselect); // 0x060010B6
        System.String SaveFilePanel(System.String title, System.String directory, System.String defaultName, Type#26159 extensions); // 0x060010B7
        System.Void OpenFilePanelAsync(System.String title, System.String directory, Type#26159 extensions, System.Boolean multiselect, Type#6180 cb); // 0x060010B8
        System.Void OpenFolderPanelAsync(System.String title, System.String directory, System.Boolean multiselect, Type#6180 cb); // 0x060010B9
        System.Void SaveFilePanelAsync(System.String title, System.String directory, System.String defaultName, Type#26159 extensions, Type#6799 cb); // 0x060010BA
    }

    // Token: 0x02000341 | TypeDefIndex: 14459
    public struct ExtensionFilter
    {
        Type#45727 Name; // 0x04000917
        Type#26707 Extensions; // 0x04000918
        public System.Void .ctor(System.String filterName, Type#26702 filterExtensions); // 0x060010BB
    }

    // Token: 0x02000342 | TypeDefIndex: 14460
    public class StandaloneFileBrowser
    {
        Type#37149 _platformWrapper; // 0x04000919
        private static System.Void .cctor(); // 0x060010BC
        public static Type#26702 OpenFilePanel(System.String title, System.String directory, System.String extension, System.Boolean multiselect); // 0x060010BD
        public static Type#26702 OpenFilePanel(System.String title, System.String directory, Type#26159 extensions, System.Boolean multiselect); // 0x060010BE
        public static System.Void OpenFilePanelAsync(System.String title, System.String directory, System.String extension, System.Boolean multiselect, Type#6180 cb); // 0x060010BF
        public static System.Void OpenFilePanelAsync(System.String title, System.String directory, Type#26159 extensions, System.Boolean multiselect, Type#6180 cb); // 0x060010C0
        public static Type#26702 OpenFolderPanel(System.String title, System.String directory, System.Boolean multiselect); // 0x060010C1
        public static System.Void OpenFolderPanelAsync(System.String title, System.String directory, System.Boolean multiselect, Type#6180 cb); // 0x060010C2
        public static System.String SaveFilePanel(System.String title, System.String directory, System.String defaultName, System.String extension); // 0x060010C3
        public static System.String SaveFilePanel(System.String title, System.String directory, System.String defaultName, Type#26159 extensions); // 0x060010C4
        public static System.Void SaveFilePanelAsync(System.String title, System.String directory, System.String defaultName, System.String extension, Type#6799 cb); // 0x060010C5
        public static System.Void SaveFilePanelAsync(System.String title, System.String directory, System.String defaultName, Type#26159 extensions, Type#6799 cb); // 0x060010C6
        public System.Void .ctor(); // 0x060010C7
    }

}