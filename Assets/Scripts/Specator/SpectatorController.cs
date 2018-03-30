using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class SpectatorController : MonoBehaviour
{
    public AlertWindow SpectatorAlert;

    public bool IsSpectatorMode
    {
        get { return enabled; }
        set
        {
            enabled = value;                
        }
    }

    private GamePlayer spectatorPlayer;
    private int spectatorPlayerIndex;

    private Camera cameraBeforeSpectator;    

    private void OnEnable()
    {
        print(CameraHelper.Current);
        SpectatorAlert.Show();
        cameraBeforeSpectator = CameraHelper.Current;
        SetActiveCameraController(false);        
        NextPlayer();        
    }

    private void OnDisable()
    {
        LeaveFromSpectatingPlayer();
        SpectatorAlert.Hide();
        ShowPlayerBodyInSpectatorMode(spectatorPlayer, true);        
        SetActiveCameraController(true);
        SetupCamera(cameraBeforeSpectator);
    }

    private void Awake()
    {
        SpectatorAlert.Hide();        
    }

    private void Update()
    {        
        if (GamePlayer.Local == null)
            return;

        if (Input.GetKeyDown(Keymap.SpecatorNextPlayer))
        {            
            NextPlayer();
            //GamePlayer[] players = Resources.FindObjectsOfTypeAll(typeof(GamePlayer));
        }
    }

    private void SetActiveCameraController(bool value)
    {
        if (GamePlayer.Local != null)
        {
            var controller = GamePlayer.Local.CameraController;

            if (controller != null)
                controller.enabled = value;
        }
    }

    private void ChangePlayer(GamePlayer newPlayer)
    {
        LeaveFromSpectatingPlayer();

        GameGUI.SpectatePlayer(newPlayer);
        ShowPlayerBodyInSpectatorMode(newPlayer, false);
        SetupCamera(newPlayer.PlayerCamera);
        newPlayer.OnDestroyEvent += OnDestroyCurrentSpecatingPlayer;
        //newPlayer.PlayerCamera.gameObject.SetActive(true);        
    }

    private void SetupCamera(Camera camera)
    {
        CameraHelper.SetupCurrent(camera, true);
    }

    private void LeaveFromSpectatingPlayer()
    {
        var player = spectatorPlayer;

        if (player != null)
        {
            GameGUI.UnSpectatePlayer(player);
            //player.PlayerCamera.gameObject.SetActive(false);
            ShowPlayerBodyInSpectatorMode(player, true);
            player.OnDestroyEvent -= OnDestroyCurrentSpecatingPlayer;
        }
    }

    private void ShowPlayerBodyInSpectatorMode(GamePlayer player, bool value)
    {
        if (player == null) return;
        LayerEnum layer;

        if (value)
        {
            if (player == GamePlayer.Local)
                layer = LayerEnum.LocalPlayer;
            else
                layer = LayerEnum.RemotePlayer;
        }
        else
            layer = LayerEnum.SpectatorPlayer;
        
        player.SetLayerForPlayerAndCamera(layer);
    }

    private void NextPlayer()
    {
        var alivePlayers = GamePlayer.GetAlivePlayers().ToArray();
        var index = spectatorPlayerIndex;
        
        if (alivePlayers.Length > 0)
        {
            if (++index >= alivePlayers.Length)
                index = 0;
            
            var newPlayer = alivePlayers[index];

            if (newPlayer != spectatorPlayer)
            {
                ChangePlayer(newPlayer);
                spectatorPlayer = newPlayer;                
            }
            spectatorPlayerIndex = index;            
        }
    }

    private void OnDestroyCurrentSpecatingPlayer()
    {
        NextPlayer();
    }
}
