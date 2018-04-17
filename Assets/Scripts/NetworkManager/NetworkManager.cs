using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkManager : UnityEngine.Networking.NetworkManager
{
    const bool SHOW_HUD = true;
    const int MAX_CONNECTIONS = 2;

    private static NetworkManager _singleton;

    public static bool IsServer
    {
        get { return NetworkServer.active; }
    }

    public static void SetReadyAndAddPlayer(NetworkConnection conn)
    {
        Debug.LogError("ADD PLAYER");
        if (!ClientScene.ready)
            ClientScene.Ready(conn);

        if (ClientScene.localPlayers.Count > 0 && ClientScene.localPlayers[0].gameObject == null)
        {
            //ClientScene.RemovePlayer(0);
            ClientScene.AddPlayer((short)(ClientScene.localPlayers.Count - 1));
        }

        if (ClientScene.localPlayers.Count == 0)
            ClientScene.AddPlayer(0);        
    }

    public static string GetPlayerNameServer(NetworkConnection conn)
    {
        //Debug.LogFormat("GetPlayerNameServer: {0}", conn);
        return Singleton.clients[conn.connectionId].Nickname;
    }

    public static string ChangePlayerNameServer(NetworkConnection conn, string newName)
    {
        //Debug.Log("Change player name: {0}" + conn);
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
    private bool onClientConnectFired = false;
    private bool clientConnectedToServer = false;

    void Awake()
    {
        if (_singleton == null)
        {
            _singleton = this;            
            DontDestroyOnLoad(this);
            SceneManager.InitEvents();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void OnEnable()
    {
        var netHUD = GetComponent<NetworkManagerHUD>();
        if (netHUD != null)
            netHUD.enabled = SHOW_HUD;
    }

    private void Start()
    {
        //if (SceneManager.CurrentSceneLocal == SceneEnum.MainMenu)
        //{
        //    if (_singleton != this)
        //    {
        //        //Shutdown();
        //        //NetworkServer.Shutdown();
        //        //Destroy(_singleton.gameObject);                
        //        //_singleton = this;
        //        //DontDestroyOnLoad(this);                
        //        return;
        //    }
        //}
        //else if (_singleton != this)
        //{            
        //    Destroy(gameObject);
        //    return;
        //}
        SpawnablePrefabs.Init();        
    }

    #region "Client methods"
    public override void OnStartClient(NetworkClient client)
    {
        base.OnStartClient(client);
        Message.RegisterClientHandlers(client);        
        clientConnectedToServer = false;
        //Debug.LogError("Start Client");
        //SceneManager.Init();  
        //SetReadyAndAddPlayer(client.connection);
    }

    public override void OnStopHost()
    {
        base.OnStopHost();        
        Game.StopServer();        
    }

    public override void OnClientConnect(NetworkConnection conn)
    {
        //Debug.LogError("Client Connect");
        //if (!clients.ContainsKey(conn.connectionId)) return;
        //base.OnClientConnect(conn);           
        if (!clientConnectedToServer)
        {            
            clientConnectedToServer = true;
            SetReadyAndAddPlayer(conn);
        }            
        onClientConnectFired = true; 
    }

    public override void OnClientNotReady(NetworkConnection conn)
    {
        base.OnClientNotReady(conn);
        //Debug.LogFormat("CLIENT READY " + conn);
    }

    public override void OnServerReady(NetworkConnection conn)
    {
        base.OnServerReady(conn);
        //Debug.LogFormat("SERVER READY " + conn);
    }

    public override void OnClientSceneChanged(NetworkConnection conn)
    {        
        //base.OnClientSceneChanged(conn);
        if (!onClientConnectFired)
        {            
            SetReadyAndAddPlayer(conn);            
        }
        else
        {
            onClientConnectFired = false;
            print("Not Add player");
        }

        //Debug.LogError("OnClientSceneChange: " + onClientConnectFired);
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
        ShowMessageByNetworkError(conn.lastError);        
    }

    #endregion

    #region "Server methods"
    public override void OnStartHost()
    {
        base.OnStartHost();
        Game.StartServer();        
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        clients = new Dictionary<int, PlayerData>();
    }

    public override void OnServerConnect(NetworkConnection conn)
    {
        base.OnServerConnect(conn);       

        if (Game.IsGameStarted)
        {
            DisconnectFromServer(conn, DisconnectReason.GameAlreadyStarted);
        }
        else if (NetworkServer.connections.Count > MAX_CONNECTIONS)
        {
            DisconnectFromServer(conn, DisconnectReason.FullServer);
            //return;
        }   
        else
        {
            clients[conn.connectionId] = new PlayerData();
        }
    }

    //onStartClient - Client Region
    //onClientConnect - Client Region

    public override void OnServerSceneChanged(string sceneName)
    {
        base.OnServerSceneChanged(sceneName);       
        SceneManager.OnServerSceneChanged(sceneName);
    }

    public override void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
    {        
        //base.OnServerAddPlayer(conn, playerControllerId);
        var playerPrefab = SceneManager.GetPlayerPrefabByCurrentScene();

        var isGamePlayer = playerPrefab.GamePlayer != null;
        SpawnController freeSpawn = null;
        
        if (isGamePlayer)
        {
            freeSpawn = SpawnController.GetFreeSpawn();

            if (freeSpawn == null)
                throw new InvalidOperationException("Pro hráče neexistuje volné místo pro spawn.");
        }

        var player = Instantiate(playerPrefab);
        
        if (isGamePlayer)
        {
            player.transform.position = freeSpawn.transform.position;
            player.transform.rotation = freeSpawn.transform.rotation;
        }

        NetworkServer.AddPlayerForConnection(conn, player.gameObject, playerControllerId);

        //Debug.LogFormat("PlayerAdd: conn: {0} ____ controllerID: {1}", conn, playerControllerId);
    }

    //onClientSceneChanged - Client Region

    public override void OnServerDisconnect(NetworkConnection conn)
    {
        base.OnServerDisconnect(conn);
        conn.Disconnect();
        conn.Dispose();        
        clients.Remove(conn.connectionId);            
    }

    #endregion

    private void ShowMessageByNetworkError(NetworkError errorType)
    {
        string msg;
        switch (errorType)
        {
            case NetworkError.Timeout:
                msg = clientConnectedToServer ? 
                    "Spojení se serverem bylo přerušeno." : 
                    "Server nebyl nalezen. Zkontrolujte IP adresu.";                
                break;
            default:
                msg = null;
                break;
        }
        
        if (msg != null)
        {
            AlertWindow.StaticHide();
            AlertWindow.ShowClose(msg);            
        }
    }

    private void DisconnectFromServer(NetworkConnection conn, DisconnectReason reason)
    {
        DisconnectMessage.SendToClient(conn, reason);        
    }
}