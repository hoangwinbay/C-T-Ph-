// Assembly: Assembly-CSharp.dll

namespace BusinessTour.Permissions
{
    // Token: 0x020014AF | TypeDefIndex: 5296
    public class IOSPermissionsChecker : BusinessTour.Entity, BusinessTour.Permissions.IPermissionsChecker
    {
        Type#8642 _permissionStatus; // 0x0400422B
        Type#16296 PermissionStatus { get; } // 0x17002318
        public virtual Type#16296 get_PermissionStatus(); // 0x0600889B
        public System.Void .ctor(BusinessTour.IContext context); // 0x0600889C
        private System.Void CheckPermissionsOnFocusChanged(System.Object sender, System.Boolean hasFocus); // 0x0600889D
        public virtual System.Boolean CheckPermission(BusinessTour.Permissions.UserPermissions permission, Type#28971 nativeOnly); // 0x0600889E
        public virtual System.Void CheckPermissionAsync(BusinessTour.Permissions.UserPermissions permission, Type#6222 onSuccess, System.Action onFailed); // 0x0600889F
        private System.Boolean CheckMicrophonePermission(); // 0x060088A0
        private System.Void CheckMicrophonePermissionAsync(Type#6222 onSuccess, System.Action onFailed); // 0x060088A1

        // Token: 0x020014B0 | TypeDefIndex: 5295
        private sealed class <>c__DisplayClass8_0
        {
            Type#36504 <>4__this; // 0x0400422C
            Type#6225 onSuccess; // 0x0400422D
            public System.Void .ctor(); // 0x060088A2
            internal System.Collections.IEnumerator <CheckMicrophonePermissionAsync>g__CheckPermissionRoutine|0(); // 0x060088A3
            internal System.Void <CheckMicrophonePermissionAsync>g__PermissionGranted|1(); // 0x060088A4
            internal System.Void <CheckMicrophonePermissionAsync>g__PermissionDenied|2(); // 0x060088A5

            // Token: 0x020014B1 | TypeDefIndex: 5294
            private sealed class <<CheckMicrophonePermissionAsync>g__CheckPermissionRoutine|0>d : Type#12861, System.Collections.IEnumerator, System.IDisposable
            {
                Type#38101 <>1__state; // 0x0400422E
                Type#41085 <>2__current; // 0x0400422F
                Type#53777 <>4__this; // 0x04004230
                System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17002319
                System.Object System.Collections.IEnumerator.Current { get; } // 0x1700231A
                public System.Void .ctor(System.Int32 <>1__state); // 0x060088A6
                private virtual System.Void System.IDisposable.Dispose(); // 0x060088A7
                private virtual System.Boolean MoveNext(); // 0x060088A8
                private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x060088A9
                private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x060088AA
                private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x060088AB
            }
        }
    }

    // Token: 0x020014B2 | TypeDefIndex: 5297
    public interface IPermissionsChecker
    {
        Type#16296 PermissionStatus { get; } // 0x1700231B
        System.Boolean CheckPermission(BusinessTour.Permissions.UserPermissions permission, Type#28971 nativeOnly); // 0x060088AC
        System.Void CheckPermissionAsync(BusinessTour.Permissions.UserPermissions permission, Type#6222 onSuccess, System.Action onFailed); // 0x060088AD
        Type#16296 get_PermissionStatus(); // 0x060088AE
    }

    // Token: 0x020014B3 | TypeDefIndex: 5298
    public enum UserPermissions
    {
        Type#38121 value__; // 0x04004231
        Type#48841 MultiplayerPlay; // 0x04004232
        Type#48841 CrossPlatformPlay; // 0x04004233
        Type#48841 DisplayAvatars; // 0x04004234
        Type#48841 PurchaseRealmoney; // 0x04004235
        Type#48841 CommunicationWithOthers; // 0x04004236
        Type#48841 MicrophoneUsage; // 0x04004237
    }

}