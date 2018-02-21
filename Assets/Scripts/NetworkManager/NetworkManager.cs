using System;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkManager : UnityEngine.Networking.NetworkManager
{
    private static NetworkManager _singleton;

    public static bool IsServer
    {
        get { return NetworkServer.active; }
    }

    public static NetworkManager Singleton
    {
        get
        {
            return _singleton;
        }
    }    

    //public event Action OnCreateServer = delegate { };
    

    void Awake()
    {        
        Utils.CreateSingleton(ref _singleton, this, true);
        //dontDestroyOnLoad = true;
    }

    private void Start()
    {
        SpawnablePrefabs.Init();
    }

    public override void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
    {
        base.OnServerAddPlayer(conn, playerControllerId);

        //conn.playerControllers[0].gameObject.GetComponent<Player>().OnAddPlayerServer();        

        //SpawnController.MovePlayerToHisSpawn(player);

        //conn.playerControllers[0].gameObject.transform.position += Vector3.up * .3f;
        //var player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity) as GameObject;        
        //NetworkServer.AddPlayerForConnection(conn, player, playerControllerId);
    }

    public override void OnServerSceneChanged(string sceneName)
    {
        base.OnServerSceneChanged(sceneName);
        SceneManager.OnServerSceneChanged(sceneName);
    }

    public override void OnStartHost()
    {
        base.OnStartHost();
        ScoreTable.Init();
        Player.InitPlayersServer();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();        
    }

    public override void OnServerConnect(NetworkConnection conn)
    {
        base.OnServerConnect(conn);
        //print(Server.GetPlayers().Length);
    }

    public override void OnClientConnect(NetworkConnection conn)
    {
        base.OnClientConnect(conn);

        AlertWindow.StaticHide();
        //Game.ShowLobbyGUI();
        //Game.ShowGameGUI();        
    }

    public override void OnStartClient(NetworkClient client)
    {
        base.OnStartClient(client);

        Message.RegisterClientHandlers(client);                
    }

    public override void OnStopClient()
    {
        base.OnStopClient();        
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

    private void OnTimeout()
    {
        AlertWindow.StaticHide();
        AlertWindow.Show("Server nebyl nalezen.");        
    }
}