// Assembly: Assembly-CSharp-firstpass.dll

namespace ExitGames.Client.Photon
{
    // Token: 0x02000013 | TypeDefIndex: 13648
    public class SocketNativeSource : ExitGames.Client.Photon.IPhotonSocket
    {
        Type#45744 LibName; // 0x04000095
        Type#38176 pConnectionHandler; // 0x04000096
        Type#33776 handle; // 0x04000097
        Type#41094 syncer; // 0x04000098
        Type#45723 serializationProtocolType; // 0x04000099
        Type#25966 serializationProtocolBytes; // 0x0400009A
        Type#45723 appId; // 0x0400009B
        Type#57099 debugLevel; // 0x0400009C
        internal static System.IntPtr egconnect(Type#45743 address); // 0x0600015C
        internal static System.IntPtr egconnectWithProtocol(Type#45743 address, System.Byte connectionProtocol); // 0x0600015D
        internal static System.IntPtr egconnectWithProtocols(Type#45743 address, System.Byte connectionProtocol, Type#45743 appID, Type#45743 serializationProtocolString, System.Byte serializationProtocolMajor, System.Byte serializationProtocolMinor); // 0x0600015E
        internal static System.Byte eggetState(System.IntPtr pConnectionHandler); // 0x0600015F
        internal static System.Void egdisconnect(System.IntPtr pConnectionHandler); // 0x06000160
        internal static System.UInt32 egservice(System.IntPtr pConnectionHandler); // 0x06000161
        internal static System.Boolean egsend(System.IntPtr pConnectionHandler, Type#25965 arr, System.UInt32 size); // 0x06000162
        internal static System.UInt32 egread(System.IntPtr pConnectionHandler, Type#25965 arr, Type#24918 size); // 0x06000163
        internal static System.Void egsetSocketLoggingCallback(System.IntPtr pConnectionHandler, System.IntPtr userData, LogCallbackDelegate callback); // 0x06000164
        internal static System.Boolean egsetSocketLoggingLevel(System.IntPtr pConnectionHandler, System.Int32 level); // 0x06000165
        internal static System.Boolean eggetUsingIPv6(System.IntPtr pConnectionHandler); // 0x06000166
        public System.Void .ctor(ExitGames.Client.Photon.PeerBase npeer); // 0x06000167
        protected virtual System.Void Finalize(); // 0x06000168
        public System.Void Dispose(); // 0x06000169
        public virtual System.Boolean Connect(); // 0x0600016A
        private static System.Void DebugReturn(System.IntPtr pUserData, System.Int32 debugLevel, System.String str); // 0x0600016B
        internal System.Void DnsAndConnect(); // 0x0600016C
        public virtual System.Boolean Disconnect(); // 0x0600016D
        public virtual ExitGames.Client.Photon.PhotonSocketError Send(Type#25965 data, System.Int32 length); // 0x0600016E
        public virtual ExitGames.Client.Photon.PhotonSocketError Receive(Type#24385 data); // 0x0600016F
        public System.Void ReceiveLoop(); // 0x06000170
        private static System.Void .cctor(); // 0x06000171

        // Token: 0x02000014 | TypeDefIndex: 13645
        public sealed class LogCallbackDelegate : System.MulticastDelegate
        {
            public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000172
            public virtual System.Void Invoke(System.IntPtr pUserData, System.Int32 level, Type#45743 msg); // 0x06000173
            public virtual System.IAsyncResult BeginInvoke(System.IntPtr pUserData, System.Int32 level, Type#45743 msg, System.AsyncCallback callback, System.Object object); // 0x06000174
            public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000175
        }

        // Token: 0x02000015 | TypeDefIndex: 13646
        private enum NativeSocketState
        {
            Type#29253 value__; // 0x0400009D
            Type#57102 Disconnected; // 0x0400009E
            Type#57102 Connecting; // 0x0400009F
            Type#57102 Connected; // 0x040000A0
            Type#57102 ConnectionError; // 0x040000A1
            Type#57102 SendError; // 0x040000A2
            Type#57102 ReceiveError; // 0x040000A3
            Type#57102 Disconnecting; // 0x040000A4
        }

        // Token: 0x02000016 | TypeDefIndex: 13647
        private enum NativeDebugLevel
        {
            Type#29253 value__; // 0x040000A5
            Type#57100 OFF; // 0x040000A6
            Type#57100 ERRORS; // 0x040000A7
            Type#57100 WARNINGS; // 0x040000A8
            Type#57100 INFO; // 0x040000A9
            Type#57100 ALL; // 0x040000AA
        }
    }

}