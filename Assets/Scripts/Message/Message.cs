using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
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
        Disconnect,
    }

    public static short SetParent = (int)Type.SetParent;
    public static short StartGame = (int)Type.StartGame;
    public static short Score = (int)Type.Score;
    public static short Test = (int)Type.Test;
    public static short Alert = (int)Type.Alert;
    public static short CloseAlert = (int)Type.CloseAlert;
    public static short PlayClip = (int)Type.PlayClip;
    public static short PlayerName = (int)Type.PlayerName;

    public static short Disconnect = (int)Type.Disconnect;

    public static void RegisterClientHandlers(NetworkClient client)
    {
        client.RegisterHandler(StartGame, StartGameMessage.Handler);
        client.RegisterHandler(SetParent, SetParentMessage.Handler);
        client.RegisterHandler(Alert, AlertMessage.Handler);
        client.RegisterHandler(CloseAlert, AlertMessage.CloseAlertHandler);
        client.RegisterHandler(PlayClip, PlayClipMessage.Handler);

        client.RegisterHandler(Disconnect, OnDisconnectClient);
        //client.RegisterHandler(PlayerName, PlayerDataMessage.PlayerNameHandler);
    }

    public static void RegisterServerHandlers()
    {
        //NetworkServer.RegisterHandler(PlayerName, PlayerDataMessage.ChangeNameHandler);
        NetworkServer.RegisterHandler(MsgType.Disconnect, OnDisconnectServer);
    }

    private static void OnDisconnectServer(NetworkMessage netMsg) { }

    private static void OnDisconnectClient(NetworkMessage netMsg)
    {
        DisconnectMessage msg = netMsg.ReadMessage<DisconnectMessage>();
        string message;

        switch (msg.reason)
        {
            case DisconnectReason.FullServer:
                message = "Server je plný.";
                break;
            case DisconnectReason.Kicked:
                message = "Byl jste vyhozen ze serveru.";
                break;
            case DisconnectReason.GameAlreadyStarted:
                message = "Nelze se připojit do již spuštěné hry.";
                break;
            default:
                message = "Byl jste odpojen ze serveru.";
                break;
        }

        if (msg.isHost)
            NetworkManager.Singleton.StopHost();
        else
            NetworkManager.Singleton.StopClient();

        AlertWindow.ShowClose(message);
    }
}