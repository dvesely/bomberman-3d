using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class GameController : NetworkBehaviour
{
    public static GameController Singleton { get { return singleton; } }

    private static GameController singleton;

    private static List<GamePlayer> players;

    public static GamePlayer GetPlayer(NetworkInstanceId netId)
    {
        return players.Find(p => p.netId == netId);
    }

    public event Action<float> OnChangeTime = delegate { };

    [SyncVar(hook = "OnChangeTimeHook")]
    private float time;

    public override void OnStartServer()
    {
        base.OnStartServer();

        InitServer();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        InitClient();
        //SceneManager.LoadScene("Level");        
        //Game.ShowGameGUI();
    }

    private void Awake()
    {
        Utils.CreateSingleton(ref singleton, this, true);  
    }    

    private void InitServer()
    {
        players = new List<GamePlayer>();
        time = 0;        
    }

    private void InitClient()
    {
        //OnChangeTime = delegate { };
        OnChangeTime = GameGUI.SetTime;

        if (!isServer)
            ScoreTable.Init();
    }

    private void Update()
    {
        if (!isServer) return;

        time += Time.deltaTime;
    }

    public void RefreshPlayerList()
    {
        print("refresh");
    }

    public void AddPlayer(GamePlayer player)
    {
        CmdAddPlayer(player.netId);        
    }

    [Command]
    private void CmdAddPlayer(NetworkInstanceId netId)
    {        
        players.Add(Utils.FindComponentOnServerByNetId<GamePlayer>(netId));
    }
    
    public void RemovePlayer(GamePlayer player)
    {
        NetworkInstanceId netId = player.netId;
        if (isServer)
        {
            RemovePlayer(netId);
        }
        else if (isClient)
        {
            CmdRemovePlayer(netId);
        }        
    }

    private void RemovePlayer(NetworkInstanceId netId)
    {
        players.Remove(Utils.FindComponentOnServerByNetId<GamePlayer>(netId));
    }

    [Command]
    private void CmdRemovePlayer(NetworkInstanceId netId)
    {
        RemovePlayer(netId);
    }

    private void OnChangeTimeHook(float time)
    {
        //print(time);
        OnChangeTime(time);
    }
}