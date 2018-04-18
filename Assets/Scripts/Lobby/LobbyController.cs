using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour
{
    public static IEnumerable<LobbyPlayer> Players()
    {
        return Singleton.players;
    }

    private static LobbyController Singleton
    {
        get { return _singleton; }
    }

    private static LobbyController _singleton;
    
    private void OnGUI()
    {
        GUI.Label(new Rect(150, 150, 200, 50), players.Count.ToString());
    }

    public static void AddPlayer(LobbyPlayer player)
    {
        //Utils.SetParent(player.transform, Singleton.PlayerListTransform, false);            
        _singleton.addPlayer(player);
        Utils.SetParentInCanvas(player.transform, Singleton.PlayerListTransform);
        player.transform.rotation = Quaternion.identity;

    }

    public static void InitStartGameButton(UnityAction handler)
    {
        SetInteractableStartButton(false);
        Utils.SetActive(Singleton.StartGameButton, true);        
        Singleton.StartGameButton.onClick.AddListener(handler);
        
    }

    public static void ShowStartGameButton(bool value)
    {
        Utils.SetActive(Singleton.StartGameButton.gameObject, value);
    }

    public static void SetInteractableStartButton(bool value)
    {        
        Singleton.StartGameButton.interactable = value;
    }

    public static void AddRemovePlayerListener(Action action)
    {
        Singleton.OnRemovePlayer += action;
    }

    public static void AddNewPlayerListener(Action action)
    {
        Singleton.OnAddPlayer += action;
    }

    public Button StartGameButton { get; private set; }
    public Transform PlayerListTransform { get; private set; }

    private event Action OnRemovePlayer = delegate { };
    private event Action OnAddPlayer = delegate { };

    private List<LobbyPlayer> players = new List<LobbyPlayer>();    

    private void Awake()
    {
        _singleton = this;
        
        StartGameButton = Utils.FindComponentByName<Button>("StartGameButton");
        PlayerListTransform = Utils.FindComponentByName<Transform>("PlayerList");

        ShowStartGameButton(false);
    }

    private void addPlayer(LobbyPlayer player)
    {
        players.Add(player);
        InitOnRemove(player);
        OnAddPlayer();
    }

    private void InitOnRemove(LobbyPlayer player)
    {
        player.OnRemove += () =>
        {
            players.Remove(player);
            OnRemovePlayer();
        };
    }
}
