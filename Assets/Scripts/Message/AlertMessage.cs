using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Networking;

public class AlertMessage : MessageBase
{
    public static void Send(string text, GamePlayer player)
    {
        NetworkServer.SendToClientOfPlayer(player.gameObject, Message.Alert, new AlertMessage(text));
    }

    public static void Close(GamePlayer player)
    {
        NetworkServer.SendToClientOfPlayer(player.gameObject, Message.CloseAlert, new AlertMessage());
    }
    
    public static void Handler(NetworkMessage netMsg)
    {
        AlertMessage msg = netMsg.ReadMessage<AlertMessage>();

        AlertWindow.ShowMain(msg.text);
    }

    public static void CloseAlertHandler(NetworkMessage netMsg)
    {
        AlertWindow.CloseMain();
    }

    public string text;

    public AlertMessage() { }

    public AlertMessage(string text)
    {
        this.text = text;
    }
}
