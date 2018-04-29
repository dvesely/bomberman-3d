using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public enum GuiEnum { MainMenu, Game, Lobby }

public static class Game
{
    public const bool DEBUG = false;

    const string MAP_SCENE = "Prostredi";

    public static event Action OnCreateServer = delegate { };
    
    public static Player LocalPlayer
    {
        get { return Player.Local; }
    }

    public static bool IsServer
    {
        get
        {
            return LocalPlayer.isServer;
        }
    }

    public static bool IsGameStarted { get; private set; }

    //public static Player[] Players { get { return GameController.Singleton.GetPlayers(); } }
    //public static GamePlayer GamePlayer(NetworkInstanceId netId)
    //{
    //    return GameController.GetPlayer(netId);
    //}

    private static bool pause;
    private static bool gameOver;
    
    //public static void ShowGameGUI()
    //{
    //    HideAll();
    //    GameGUI.Show();
    //}

    //public static void ShowGameMenu()
    //{
    //    CanvasController.Singleton.ShowGameMenu();
    //}

    //public static void HideGameMenu()
    //{
    //    CanvasController.Singleton.HideGameMenu();
    //}

    //public static void ShowLobbyGUI()
    //{
    //    HideAll();
    //    ShowLobby();
    //}

    //public static void ShowMainMenuGUI()
    //{
    //    HideAll();
    //    ShowMainMenu();
    //}

    public static void JoinLobby(string ipAddress)
    {
        ShowAlert("Navazuje se spojení se serverem...");

        NetworkManager.Singleton.networkAddress = ipAddress;
        NetworkManager.Singleton.StartClient();
    }

    public static void CreateLobby()
    {
        HideAll();
        ShowAlert("Vytváření lobby...");

        var result = Network.TestConnectionNAT();

        Debug.Log(result);

        NetworkManager.Singleton.StartHost();
    }

    public static void Disconnect()
    {
        if (IsServer)
            NetworkManager.Singleton.StopHost();
        else
            NetworkManager.Singleton.StopClient();
    }

    public static void Pause()
    {
        pause = true;
    }

    public static void UnPause()
    {
        pause = false;
    }

    public static bool IsPause()
    {
        return pause;
    }

    public static void NewGame()
    {
        gameOver = false;
    }

    public static void StartServer()
    {
        IsGameStarted = false;
        SceneManager.Init();
        Message.RegisterServerHandlers();
        Player.InitPlayersServer();
    }

    public static void StopServer()
    {
        IsGameStarted = false;
    }

    public static void StartGameServer()
    {
        //if (TrySwitchLobbyPlayersForGamePlayersServer())
        //{

        //}
        IsGameStarted = true;
        SceneManager.ChangeSceneServer(SceneEnum.Prostredi);

        //if ()
        //{            
        //StartGameMessage.SendToAll();            
        //}        
    }

    public static void StartGameClient()
    {
        ShowAlert("Spouštění hry...");
    }

    public static void GameOver()
    {
        gameOver = true;
    }

    public static bool IsGameOver()
    {
        return gameOver;
    }

    public static void AddPlayer(GamePlayer player)
    {
        GameController.Singleton.AddPlayer(player);
    }

    public static void RemovePlayer(GamePlayer player)
    {
        if (GameController.Singleton != null)
            GameController.Singleton.RemovePlayer(player);
    }

    //public static void ToggleGameMenu()
    //{
    //    CanvasController.Singleton.ToggleGameMenu();
    //}

    //private static void ShowLobby()
    //{
    //    CanvasController.Singleton.ShowLobby();
    //}
    //private static void HideLobby()
    //{
    //    CanvasController.Singleton.HideLobby();
    //}

    //private static void ShowMainMenu()
    //{
    //    CanvasController.Singleton.ShowMainMenu();
    //}

    //private static void HideMainMenu()
    //{
    //    CanvasController.Singleton.HideMainMenu();
    //}

    //public static void RefreshPlayerList(object sender, EventArgs evt)
    //{
    //    GameController.Singleton.RefreshPlayerList();
    //}

    private static bool TrySwitchLobbyPlayersForGamePlayersServer()
    {
        if (!LocalPlayer.IsLobby) return false;

        return Player.TrySwitchLocalPlayersAndGamePlayersServer(PlayerEnum.Game);
    }

    public static void ShowAlert(string msg)
    {
        AlertWindow.StaticShow(msg);
    }

    public static void HideAlert()
    {
        AlertWindow.StaticHide();
    }

    private static void HideAll()
    {
        //HideGameMenu();
        //HideLobby();
        //HideMainMenu();
        //GameGUI.Hide();
    }
}