using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

[RequireComponent(typeof(Player))]
public class LobbyPlayer : NetworkBehaviour
{
    const string READY_TEXT = "Připraven";
    const string NOT_READY_TEXT = "Nepřipraven";

    public Text PlayerNameText;

    public Player Player { get { return _player; } }
    public bool IsReady
    {
        get { return isReadyServer; }
    }
        
    public Button ReadyButton;
    public Text ReadyStatus;

    public Button KickButton;

    public event Action OnRemove = delegate { };

    [SyncVar(hook = "OnChangeReadyHook")]
    private bool isReadyServer;    

    private Player _player;
    
    void Start()
    {
        LobbyController.AddPlayer(this);        
        _player = GetComponent<Player>();

        if (isLocalPlayer)
        {
            InitLocalPlayer();
            //CmdSetReady(true);
            Game.HideAlert();
        }

        InitKickButton();

        SwapButtonAndText(isLocalPlayer);
        UpdateReadyText(isReadyServer);
    }

    public void InitLocalPlayer()
    {
        if (isServer)
        {
            InitHost();
        }

        ShowStartGameButton(isServer);

        ReadyButton.onClick.AddListener(ToggleReady);
    }

    private void InitKickButton()
    {
        KickButton.gameObject.SetActive(isServer && !isLocalPlayer);

        if (!KickButton.gameObject.activeSelf) return;

        KickButton.onClick.AddListener( () => KickPlayerServer(connectionToClient) );
    }

    private void InitHost()
    {
        LobbyController.InitStartGameButton(Game.StartGameServer);
        LobbyController.AddRemovePlayerListener(RefreshStartGameButtonServer);
        LobbyController.AddNewPlayerListener(RefreshStartGameButtonServer);
    }

    public void SetNickname(string value)
    {
        PlayerNameText.text = value;
    }

    public void ToggleReady()
    {
        ReadyButton.interactable = false;
        CmdSetReady(!isReadyServer);
    }

    public void SetReadyServer(bool value)
    {
        if (isServer)
            isReadyServer = value;
    }
    
    [Command]
    private void CmdSetReady(bool value)
    {
        isReadyServer = value;

        TargetUpdateReadyButton(connectionToClient, value);

        RefreshStartGameButtonServer();
    }   

    private void KickPlayerServer(NetworkConnection conn)
    {
        DisconnectMessage.SendToClient(conn, DisconnectReason.Kicked);
    }

    private void SwapButtonAndText(bool showButton)
    {
        ReadyStatus.gameObject.SetActive(!showButton);
        ReadyButton.gameObject.SetActive(showButton);
    }

    private void OnChangeReadyHook(bool value)
    {
        UpdateReadyText(value);
        if (!isServer)
            isReadyServer = value;
    }

    private void UpdateReadyText(bool ready)
    {
        string resultText = ready ? READY_TEXT : NOT_READY_TEXT;
        Utils.ButtonText(ReadyButton, resultText);
        ReadyStatus.text = resultText;
    }

    [TargetRpc]
    private void TargetUpdateReadyButton(NetworkConnection conn, bool value)
    {
        UpdateReadyText(value);
        ReadyButton.interactable = true;
    }

    private void ShowStartGameButton(bool value)
    {
        LobbyController.ShowStartGameButton(value);
    }

    private void DisableStartGameButton()
    {
        LobbyController.SetInteractableStartButton(false);
    }

    private void RefreshStartGameButtonServer()
    {
        LobbyController.SetInteractableStartButton(IsAllPlayersReadyServer());
    }

    private bool IsAllPlayersReadyServer()
    {
        return LobbyController.Players().All(x => x.IsReady);
    }

    private void OnDestroy()
    {
        if (!isLocalPlayer && !isServer)
            OnRemove();
    }

    //private void OnDestroy()
    //{
    //    if (gameObject != null && !isServer)
    //        OnRemove();
    //}
}