using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Networking;

public class PlayerDataMessage : MessageBase
{
    public static void ChangeNameToServer(string name)
    {
        ClientScene.readyConnection.Send(Message.PlayerName, new PlayerDataMessage(name));        
    }

    public static void ChangeNameHandler(NetworkMessage netMsg)
    {
        var msg = netMsg.ReadMessage<PlayerDataMessage>();

        //NetworkManager.ChangeClientName()
    }

    public string name;

    public PlayerDataMessage() { }
    private PlayerDataMessage(string name)
    {
        this.name = name;
    }
}