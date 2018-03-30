using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Networking;

public enum DisconnectReason { FullServer, Kicked, GameAlreadyStarted}

public class DisconnectMessage : MessageBase
{
    public static void SendToClient(NetworkConnection conn, DisconnectReason reason)
    {
        NetworkServer.SendToClient(conn.connectionId, Message.Disconnect, new DisconnectMessage(reason, conn));
    }

    public DisconnectReason reason;
    public bool isHost;

    public DisconnectMessage() { }

    public DisconnectMessage(DisconnectReason reason, NetworkConnection conn)
    {
        this.reason = reason;
        isHost = conn.hostId == -1;
    }
}