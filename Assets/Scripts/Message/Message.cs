using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Networking;

public class Message
{
    private enum Type
    {
        SetParent = MsgType.Highest + 1,
        StartGame,
        Score,
        Test,
        Alert,
        CloseAlert,
        PlayClip,
    }

    public static short SetParent = (int)Type.SetParent;
    public static short StartGame = (int)Type.StartGame;
    public static short Score = (int)Type.Score;
    public static short Test = (int)Type.Test;
    public static short Alert = (int)Type.Alert;
    public static short CloseAlert = (int)Type.CloseAlert;
    public static short PlayClip = (int)Type.PlayClip;

    public static void RegisterClientHandlers(NetworkClient client)
    {
        client.RegisterHandler(StartGame, OnStartGame);
        client.RegisterHandler(SetParent, OnSetParent);
        client.RegisterHandler(Alert, OnAlert);
        client.RegisterHandler(CloseAlert, OnCloseAlert);
        client.RegisterHandler(PlayClip, PlayClipMessage.Handler);
    }

    private static void OnStartGame(NetworkMessage netMsg)
    {
        var msg = netMsg.ReadMessage<StartGameMessage>();
        Game.StartGameClient();
    }

    private static void OnSetParent(NetworkMessage netMsg)
    {
        SetParentMessage msg = netMsg.ReadMessage<SetParentMessage>();

        var child = Utils.FindComponentOnClientByNetId(msg.netId).transform;
        var parent = Utils.FindComponentOnClientByNetId(msg.parentNetId).transform;

        Utils.SetParent(child, parent);
    }

    private static void OnAlert(NetworkMessage netMsg)
    {
        AlertMessage msg = netMsg.ReadMessage<AlertMessage>();

        AlertWindow.ShowMain(msg.text);
    }

    private static void OnCloseAlert(NetworkMessage netMsg)
    {
        AlertWindow.CloseMain();
    }
}