using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Networking;

class StartGameMessage : MessageBase
{
    public static void SendToAll()
    {
        NetworkServer.SendToAll(Message.StartGame, new StartGameMessage());
    }

    public static void Handler(NetworkMessage netMsg)
    {
        var msg = netMsg.ReadMessage<StartGameMessage>();
        Game.StartGameClient();
    }
}
