using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public enum PlayerEnum { Lobby, Game }

public class Player : NetworkBehaviour
{
    #region Static
    public static Player Local
    {
        get { return _local; }
    }

    public static void InitPlayersServer()
    {
        playersServer = new List<Player>();
    }

    //public static void 

    private static Player _local;
    private static List<Player> playersServer;

    public static void AddPlayerServer(Player player)
    {        
        playersServer.Add(player);        
    }

    public static bool RemovePlayerServer(Player player)
    {
        return playersServer.Remove(player);
    }

    public static bool TrySwitchLocalPlayersAndGamePlayersServer(PlayerEnum playerType)
    {
        var oldPlayers = playersServer.ToArray();        

        foreach (var player in oldPlayers)
        {
            var newPlayer = player.SwitchLobbyPlayerAndGamePlayerServer(playerType);

            if (newPlayer == null)
            {
                return false;
            }
            player.DestroyServer();//musi se nicit ihned protoze SwitchLobbyPlayer spawnuje noveho hrace
        }

        //foreach (var player in oldPlayers)
        //{
        //    Utils.DestroyServer(player.gameObject);
        //}

        return true;
    }

    #endregion

    public bool IsLobby { get { return _lobbyPlayer != null; } }

    public GamePlayer GamePlayer { get { return _gamePlayer; } }
    public LobbyPlayer LobbyPlayer { get { return _lobbyPlayer; } }

    public string Nickname
    {
        get { return _nicknameServer; } 
        private set
        {
            _nicknameServer = value;
        }
    }

    public bool MuteSoundLocal
    {
        get { return _muteSoundLocal; }
        private set
        {
            if (_muteSoundLocal == value) return;

            _muteSoundLocal = value;

            OnChangeMute(value);            
        }
    }

    public event Action<bool> OnChangeMute = delegate { };
    //public event Action OnUnMute;

    [SyncVar(hook = "OnChangeNicknameHook")]
    private string _nicknameServer;

    private LobbyPlayer _lobbyPlayer;
    private GamePlayer _gamePlayer;
    private bool _muteSoundLocal;

    private event Action<string> ChangeNicknameEvent = delegate { };

    private void Awake()
    {
        _lobbyPlayer = GetComponent<LobbyPlayer>();
        _gamePlayer = GetComponent<GamePlayer>();    
    }

    public override void OnStartServer()
    {
        AddPlayerServer(this);
    }

    public override void OnStartLocalPlayer()
    {
        AddOnChangeNicknameEvent(GameMenu.SetNicknameTextField);
        SetLocalPlayer();

        OnChangeMute += (value) =>
        {
            print("OK");
            AudioListener.pause = value;
            CanvasController.ShowMuteIcon(value);
        };

        MuteSoundLocal = false;        
        OnChangeMute(MuteSoundLocal);
    }

    private void Start()
    {        
        InitEvents();
        InitNickname();
    }

    private void Update()
    {
        if (!isLocalPlayer) return;
        if (Input.GetKeyDown(Keymap.Mute))
        {
            MuteSoundLocal = !MuteSoundLocal;
        }
    }

    private void InitEvents()
    {
        AddOnChangeNicknameEvent((name) =>
        {
            gameObject.name = name;
        });

        if (LobbyPlayer)
        {
            AddOnChangeNicknameEvent(LobbyPlayer.SetNickname);            
        }        
    }

    private void InitNickname()
    {
        /*
        if (isLocalPlayer)
        {
            //SetNickname("pako");
        }            
        else*/
            ChangeNicknameEvent(Nickname);
    }

    private void SetLocalPlayer()
    {
        _local = this;
        //if (LobbyPlayer)
        SetNickname(MainMenu.Singleton.PlayerNameTextField.text);
    }

    public void SetNickname(string value)
    {
        CmdChangeNickname(value);
    }

    public void AddOnChangeNicknameEvent(Action<string> evt)
    {
        ChangeNicknameEvent += evt;
    }
    
    private Player SwitchLobbyPlayerAndGamePlayerServer(PlayerEnum playerType)
    {
        string prefabName = playerType.ToString() + "Player";
                
        var newPlayer = Prefab.Instantiate<Player>("Player/" + prefabName);

        NetworkServer.Spawn(newPlayer.gameObject);

        var wasReplaced = NetworkServer.ReplacePlayerForConnection(connectionToClient, newPlayer.gameObject, playerControllerId);

        if (wasReplaced)
        {
            //newPlayer.SetNickname(player.Nickname, false);
            newPlayer.SetNicknameServer(Nickname, false);

            //newPlayer.TargetInitGameGUI(connectionToClient);

            //NetworkServer.UnSpawn(gameObject);
            //Destroy(gameObject);            
            return newPlayer;
        }

        return null;
    }

    [Command]
    private void CmdChangeNickname(string value)
    {
        SetNicknameServer(value, true);
    }    

    private bool ExistNickname(string name, Player[] players)
    {
        foreach (Player player in players)
        {
            if (player != this && player.Nickname == name)
                return true;
        }

        return false;
    }
    
    private void OnChangeNicknameHook(string value)
    {
        if (!isServer) Nickname = value;
        name = value;
        ChangeNicknameEvent(value);
    }

    private void SetNicknameServer(string value, bool checkDuplicity)
    {
        var resultNickname = value;

        if (checkDuplicity)
        {
            var suffix = 1;

            var players = FindObjectsOfType<Player>();

            while (ExistNickname(resultNickname, players))
            {
                resultNickname = string.Format("{0} ({1})", value, suffix);
                suffix++;
            }
        }

        Nickname = resultNickname;
    }

    public void OnDestroy()
    {
        if (isServer)
            RemovePlayerServer(this);
    }

    public void DestroyServer()
    {
        RemovePlayerServer(this);        
        Destroy(gameObject);
    }    
}