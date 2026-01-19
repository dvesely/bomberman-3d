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
            if (!isActiveAndEnabled)
                gameObject.SetActive(true);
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
        RevertToLocalPlayer();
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

    private void RevertToLocalPlayer()
    {
        LeaveFromSpectatingPlayer();
        SpectatorAlert.Hide();
        ShowPlayerBodyInSpectatorMode(spectatorPlayer, true);
        SetActiveCameraController(true);
        SetupCamera(cameraBeforeSpectator);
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

        AddOrRemoveEvents(newPlayer, true);        
        //newPlayer.PlayerCamera.gameObject.SetActive(true);        
    }

    private void AddOrRemoveEvents(GamePlayer newPlayer, bool add)
    {
        if (add)
        {
            newPlayer.OnDestroyEvent += OnDestroyCurrentSpectatingPlayer;
            newPlayer.OnDieEvent += OnDieCurrentSpectatingPlayer;
        }
        else
        {
            newPlayer.OnDestroyEvent -= OnDestroyCurrentSpectatingPlayer;
        }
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
            AddOrRemoveEvents(player, false);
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
        NextPlayer(true);
    }

    private void NextPlayer(bool ifAllDeadRevertToLocal)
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
        else if (ifAllDeadRevertToLocal && spectatorPlayer != GamePlayer.Local)
        {
            RevertToLocalPlayer();
        }
    }

    private void OnDieCurrentSpectatingPlayer()
    {
        NextPlayer(false);
    }

    private void OnDestroyCurrentSpectatingPlayer()
    {
        NextPlayer();
    }
}
