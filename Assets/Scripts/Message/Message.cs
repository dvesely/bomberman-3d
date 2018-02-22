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
        PlayerName,
    }

    public static short SetParent = (int)Type.SetParent;
    public static short StartGame = (int)Type.StartGame;
    public static short Score = (int)Type.Score;
    public static short Test = (int)Type.Test;
    public static short Alert = (int)Type.Alert;
    public static short CloseAlert = (int)Type.CloseAlert;
    public static short PlayClip = (int)Type.PlayClip;
    public static short PlayerName = (int)Type.PlayerName;

    public static void RegisterClientHandlers(NetworkClient client)
    {
        client.RegisterHandler(StartGame, StartGameMessage.Handler);
        client.RegisterHandler(SetParent, SetParentMessage.Handler);
        client.RegisterHandler(Alert, AlertMessage.Handler);
        client.RegisterHandler(CloseAlert, AlertMessage.CloseAlertHandler);
        client.RegisterHandler(PlayClip, PlayClipMessage.Handler);
        //client.RegisterHandler(PlayerName, PlayerDataMessage.PlayerNameHandler);
    }

    public static void RegisterServerHandlers()
    {
        NetworkServer.RegisterHandler(PlayerName, PlayerDataMessage.ChangeNameHandler);
    }
}