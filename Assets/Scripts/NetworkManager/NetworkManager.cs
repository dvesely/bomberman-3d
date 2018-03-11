using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkManager : UnityEngine.Networking.NetworkManager
{
    const int MAX_CONNECTIONS = 2;

    private static NetworkManager _singleton;

    public static bool IsServer
    {
        get { return NetworkServer.active; }
    }

    public static void SetReadyAndAddPlayer(NetworkConnection conn)
    {
        if (!ClientScene.ready)
            ClientScene.Ready(conn);

        ClientScene.AddPlayer(0);
    }

    public static string GetPlayerNameServer(NetworkConnection conn)
    {
        Debug.LogFormat("GetPlayerNameServer: {0}", conn);
        return Singleton.clients[conn.connectionId].Nickname;
    }

    public static string ChangePlayerNameServer(NetworkConnection conn, string newName)
    {
        Debug.Log("Change player name: {0}" + conn);
        return Singleton.clients[conn.connectionId].Nickname = newName;
    }

    public static void ChangePlayerPrefab(PlayerEnum playerType)
    {
        _singleton.playerPrefab = Player.Load(playerType).gameObject;
    }

    public static void DestroyAllPlayers()
    {
        foreach (var conn in NetworkServer.connections)
        {
            NetworkServer.DestroyPlayersForConnection(conn);
        }
    }

    public static NetworkManager Singleton
    {
        get
        {
            return _singleton;
        }
    }

    private Dictionary<int, PlayerData> clients;    
    //public event Action OnCreateServer = delegate { };
    


    void Awake()
    {        
        Utils.CreateSingleton(ref _singleton, this, true);
        autoCreatePlayer = false;

        maxConnections = MAX_CONNECTIONS;
        //dontDestroyOnLoad = true;
    }

    private void Start()
    {
        SpawnablePrefabs.Init();
        SceneManager.Init();
    }

    #region "Client methods"
    public override void OnStartClient(NetworkClient client)
    {
        base.OnStartClient(client);
        Message.RegisterClientHandlers(client);
    }

    public override void OnClientConnect(NetworkConnection conn)
    {
        if (!clients.ContainsKey(conn.connectionId)) return;
        //base.OnClientConnect(conn);
        SetReadyAndAddPlayer(conn);        
    }

    public override void OnClientSceneChanged(NetworkConnection conn)
    {
        //base.OnClientSceneChanged(conn);

        SetReadyAndAddPlayer(conn);
    }

    public override void OnClientDisconnect(NetworkConnection conn)
    {
        if (IsServer)
        {
            StopHost();
            //Server.Clear();
        }
        else
        {
            StopClient();
            //Server.removePlayer(conn);
        }

        if (conn.lastError == NetworkError.Timeout)
        {
            OnTimeout();
        }
    }

    #endregion

    #region "Server methods"
    public override void OnStartHost()
    {
        base.OnStartHost();        
        Player.InitPlayersServer();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        clients = new Dictionary<int, PlayerData>();
    }

    public override void OnServerConnect(NetworkConnection conn)
    {
        base.OnServerConnect(conn);       

        if (NetworkServer.connections.Count >= maxConnections)
        {
            DisconnectFromServer(conn, DisconnectReason.FullServer);
            return;
        }
            

        clients[conn.connectionId] = new PlayerData();
    }

    //onStartClient - Client Region
    //onClientConnect - Client Region

    public override void OnServerSceneChanged(string sceneName)
    {
        base.OnServerSceneChanged(sceneName);
        SceneManager.OnServerSceneChanged(sceneName);
    }

    public override void OnServerReady(NetworkConnection conn)
    {
        base.OnServerReady(conn);
    }

    public override void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
    {
        //base.OnServerAddPlayer(conn, playerControllerId);
        var playerPrefab = SceneManager.GetPlayerPrefabByCurrentScene();

        var player = Instantiate(playerPrefab);

        NetworkServer.AddPlayerForConnection(conn, player.gameObject, playerControllerId);

        //Debug.LogFormat("PlayerAdd: conn: {0} ____ controllerID: {1}", conn, playerControllerId);
    }

    //onClientSceneChanged - Client Region

    public override void OnServerDisconnect(NetworkConnection conn)
    {
        base.OnServerDisconnect(conn);
        clients.Remove(conn.connectionId);
        print("SERVER DISCONNECT");
    }

    #endregion

    private void OnTimeout()
    {
        AlertWindow.StaticHide();
        AlertWindow.Show("Server nebyl nalezen.");        
    }

    private void DisconnectFromServer(NetworkConnection conn, DisconnectReason reason)
    {
        DisconnectMessage.SendToClient(conn, reason);        
    }
}