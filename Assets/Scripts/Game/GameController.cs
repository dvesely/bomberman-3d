using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class GameController : NetworkBehaviour
{
    const int DELAY_AFTER_END_ROUND = 5;
    const int DELAY_START_START_ROUND = 3;

    const int PLAYERS_ALIVE_TO_END_ROUND = 1;

    const int DELAY_ENTER_TO_SPECTATOR_MODE = DELAY_AFTER_END_ROUND - 2;

    const int ROUND_TIME = 60;//seconds
    const int ROUNDS = 2;

    public static GameController Singleton { get { return singleton; } }

    private static GameController singleton;

    private static List<GamePlayer> players;

    public static GamePlayer GetPlayer(NetworkInstanceId netId)
    {
        return players.Find(p => p.netId == netId);
    }

    public event Action<int> OnChangeTime = delegate { };
    public event Action<int> OnChangeTimeBeforeNewRound = delegate { };
    public event Action<int, int> OnChangeRound = delegate { };

    public event Action OnInitRound = delegate { };
    public event Action OnNewRound = delegate { };    
    public event Action OnEndRound = delegate { };
    public event Action OnGameOver = delegate { };

    public SummaryTable SummaryTable;
    public SpectatorController SpectatorController;

    public int RoundTime { get { return roundTimeServer; } }
    public int CurrentRound { get { return roundServer; } }
    public int MaxRounds { get { return ROUNDS; } }
    //public float GameTime { get { return gameTimeServer; } }    
    public bool IsGameOver { get { return roundServer >= MaxRounds; } }

    [SyncVar(hook = "OnChangeTimeHook")]
    private int roundTimeServer;
    [SyncVar(hook = "OnChangeTimeBeforeNewRoundHook")]
    private int timeBeforeNewRound;    
    //private float gameTimeServer;

    [SyncVar(hook = "OnChangeRoundHook")]
    private int roundServer;

    private bool isEndedRoundServer;
    private bool isRoundRunningServer;
    private float[] roundTimes;

    private Coroutine roundTimerCoroutine;

    //private void OnGUI()
    //{
    //    if (!isServer) return;

    //    var itemHeight = 20;
    //    var itemWidth = 100;
    //    var startX = (Screen.width - itemWidth) / 2;
    //    var startY = Screen.height - (players.Count() * itemHeight);
    //    var i = 0;

    //    foreach (var p in players)
    //    {
    //        var result = p==null ? "Player is null" : p.name + ": " + p.IsDead;

    //        GUI.Label(new Rect(startX, startY + (i*itemHeight), itemWidth, itemHeight), result);
    //        i++;
    //    }
    //}

    public override void OnStartServer()
    {
        base.OnStartServer();

        InitServer();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        InitClient();
    }

    private void Awake()
    {
        //Utils.CreateSingleton(ref singleton, this);  
        singleton = this;
                
        SpectatorController.IsSpectatorMode = false;
    }

    private void Start()
    {        
        if (isServer)
        {
            roundServer = 0;
            NewRoundServer();            
        }
    }

    private void InitServer()
    {
        players = new List<GamePlayer>();

        isEndedRoundServer = true;
        isRoundRunningServer = false;
        roundTimes = new float[MaxRounds];

        OnInitRound += RespawnAllPlayersServer;        
        //gameTimeServer = 0;        
    }

    private void InitClient()
    {        
        OnChangeTime = GameGUI.SetTime;
        OnChangeRound = GameGUI.SetRound;        
        OnEndRound = () => ShowAlert("Konec kola");
        OnGameOver = HideAlert;

        GameGUI.SetTime(roundTimeServer);
        GameGUI.SetRound(roundServer, ROUNDS);        
    }

    private void ShowAlert(string text)
    {
        GameGUI.ShowAlertCenterText(text);
    }

    private void HideAlert()
    {
        GameGUI.HideAlertCenter();
    }

    private void NewRoundServer()
    {        
        NewRoundForServer(DELAY_START_START_ROUND);
    }

    private void NewRoundForServer(int seconds)
    {        
        if (!isEndedRoundServer) return;        
        isEndedRoundServer = false;
        roundTimeServer = ROUND_TIME;
        roundServer++;
        OnInitRound();
        StartCoroutine(RoundBeginForCoroutineServer());
    }

    private IEnumerator RoundBeginForCoroutineServer()
    {
        Action onStartNewRound = () =>
            {
                isRoundRunningServer = true;
                RpcNewRound();
                StopAllPlayersServer();
                StartRoundTimer();
            };

        return Utils.ActionEverySecondCoroutine(DELAY_START_START_ROUND, (s) => RpcRoundBeginTimer(s), onStartNewRound);
    }

    private void StopAllPlayersServer()
    {
        players.ForEach(p => p.CanMoveAndPlantServer(isRoundRunningServer));
    }

    [ClientRpc]
    private void RpcRoundBeginTimer(int seconds)
    {
        if (seconds == 0)
            HideAlert();
        else
            ShowAlert("Nove kolo zacne za " + Utils.TimeToText(seconds) + ".");
    }

    private void StartRoundTimer()
    {
        StopRoundTimer();
        roundTimerCoroutine = StartCoroutine(RoundTimerCoroutine());
    }

    private void StopRoundTimer()
    {
        if (roundTimerCoroutine != null)
            StopCoroutine(roundTimerCoroutine);
    }

    [ClientRpc]
    private void RpcNewRound()
    {
        OnNewRound();
    }

    [ClientRpc]
    private void RpcEndRound()
    {
        OnEndRound();
    }

    public void EndRoundServer()
    {        
        if (isEndedRoundServer) return;        
        isEndedRoundServer = true;
        isRoundRunningServer = false;        
        StopAllCoroutines();
        StopAllPlayersServer();
        RpcEndRound();
        roundTimes[roundServer - 1] = ROUND_TIME - RoundTime;        

        if (IsGameOver)
        {            
            GameOverServer();
        }
        else
        {
            var coroutine = Utils.ActionForCoroutine(
                    DELAY_AFTER_END_ROUND,//coroutine se spusti po uplnyti teto doby
                    NewRoundServer
                );

            StartCoroutine(coroutine);
        }
    }

    [ClientRpc]
    private void RpcGameOver(float gameTime)
    {
        SummaryTable.CreateSummaryTable(GamePlayer.GetAllPlayers(), gameTime);
        OnGameOver();
    }

    private void GameOverServer()
    {
        float gameTime = GameTimeServer();
        RpcGameOver(gameTime);
    }

    private float GameTimeServer()
    {
        return roundTimes.Sum();
    }
    
    private void OnDiePlayerServer(GamePlayer player)
    {
        if (IsEnoughPlayersDeadToEndRound(player))
        {
            EndRoundServer();
        }
        else
        {
            EnterToSpectatorModeForServer(player);
        }
    }

    private void OnDestroyPlayerServer(GamePlayer player)
    {
        if (!isServer) return;

        if (IsEnoughPlayersDeadToEndRound())
        {
            EndRoundServer();
        }

        if (player != null)
            players.Remove(player);
    }

    private bool IsEnoughPlayersDeadToEndRound()
    {
        return IsEnoughPlayersDeadToEndRound(null);
    }

    private bool IsEnoughPlayersDeadToEndRound(GamePlayer ignorePlayer)
    {
        return players.Where(x => (ignorePlayer == null || x.netId != ignorePlayer.netId) && !x.IsDead).Count() <= PLAYERS_ALIVE_TO_END_ROUND;
    }    

    #region "Spectator Mode"
    private IEnumerator EnterToSpectatorModeCoroutineClient()
    {        
        yield return new WaitForSeconds(DELAY_ENTER_TO_SPECTATOR_MODE);

        SetSpectatorModeClient(true);        
    }

    private void EnterToSpectatorModeForServer(GamePlayer player)
    {
        var conn = player.connectionToClient;

        if (conn != null)
            TargetEnterToSpectatorModeFor(conn);
        else
            EnterToSpectatorModeForClient();
    }

    private void LeaveSpectatorModeServer(GamePlayer player)
    {
        var conn = player.connectionToClient;

        if (conn != null)
            TargetSpectatorMode(conn, false);
        else
            SetSpectatorModeClient(false);
    }

    [TargetRpc]
    private void TargetSpectatorMode(NetworkConnection conn, bool value)
    {
        SetSpectatorModeClient(value);
    }

    [TargetRpc]
    private void TargetEnterToSpectatorModeFor(NetworkConnection conn)
    {
        EnterToSpectatorModeForClient();
    }

    private void EnterToSpectatorModeForClient()
    {
        StartCoroutine(EnterToSpectatorModeCoroutineClient());
    }

    private void SetSpectatorModeClient(bool value)
    {
        SpectatorController.IsSpectatorMode = value;
    }
#endregion
    private void RespawnAllPlayersServer()
    {        
        var spawns = SpawnController.GetAllSpawns().ToList();
        //var players = GamePlayer.GetAlivePlayers();        

        if (spawns.Count < players.Count())
            throw new InvalidOperationException(
                string.Format("Neexistuje dostatek pozic ({0}) pro respawn všech hráčů ({1}).", 
                spawns.Count, players.Count()));

        foreach (var player in players)
        {            
            var spawnIndex = UnityEngine.Random.Range(0, spawns.Count - 1);
            var spawn = spawns[spawnIndex];

            LeaveSpectatorModeServer(player);
            player.CanMoveAndPlantServer(false);
            player.RespawnServer(spawn.transform);
            spawns.RemoveAt(spawnIndex);
        }
    }

    private IEnumerator RoundTimerCoroutine()
    {        
        while (roundTimeServer > 0)
        {
            yield return new WaitForSeconds(1);
            roundTimeServer--;            
        }        
        EndRoundServer();
    }

    private void NextRoundServer()
    {
        if (IsGameOver)
            throw new ArgumentException("Hra již skončila. Nelze přepnout na další kolo.");

        roundServer++;                
    }

    public void AddPlayer(GamePlayer player)
    {
        CmdAddPlayer(player.netId);        
    }

    [Command]
    private void CmdAddPlayer(NetworkInstanceId netId)
    {
        var newPlayer = Utils.FindComponentOnServerByNetId<GamePlayer>(netId, null);

        if (newPlayer == null) return;

        newPlayer.CanMoveAndPlantServer(isRoundRunningServer);
        newPlayer.OnDieEvent += () => OnDiePlayerServer(newPlayer);
        newPlayer.OnDestroyEvent += () => OnDestroyPlayerServer(newPlayer);

        players.Add(newPlayer);        
    }
    
    public void RemovePlayer(GamePlayer player)
    {
        NetworkInstanceId netId = player.netId;

        if (isClient)
            CmdRemovePlayer(netId);
    }

    private void RemovePlayer(NetworkInstanceId netId)
    {
        var player = Utils.FindComponentOnServerByNetId<GamePlayer>(netId, null);
        if (player != null)
            players.Remove(player);
    }

    [Command]
    private void CmdRemovePlayer(NetworkInstanceId netId)
    {
        RemovePlayer(netId);
    }

    private void OnChangeTimeHook(int time)
    {        
        OnChangeTime(time);
        if (!isServer)
            roundTimeServer = time;
    }

    private void OnChangeTimeBeforeNewRoundHook(int time)
    {
        OnChangeTimeBeforeNewRound(time);
        if (!isServer)
            timeBeforeNewRound = time;
    }

    private void OnChangeRoundHook(int currentRound)
    {
        OnChangeRound(currentRound, MaxRounds);        
        if (!isServer)
            roundServer = currentRound;
    }
}