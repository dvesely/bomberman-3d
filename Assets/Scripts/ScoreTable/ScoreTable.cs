using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ScoreTable : MonoBehaviour
{
    private static ScoreTable singleton;
    
    public static void Show()
    {
        Show(true);
    }

    public static void Hide()
    {
        Show(false);
    }

    public static void Show(bool show)
    {
        Utils.SetActive(singleton.gameObject, show);
    }

    public static void AddPlayer(GamePlayer gamePlayer, int kills, int deaths, int score)
    {
        singleton.addPlayer(gamePlayer, kills, deaths, score);
    }

    public static void RemovePlayer(GamePlayer gamePlayer)
    {
        var itemGO = singleton[gamePlayer];
        if (itemGO != null)
        {
            Destroy(itemGO.gameObject);
            singleton.players.Remove(gamePlayer);
        }
    }

    public static void SetKills(int amount, GamePlayer gamePlayer)
    {
        singleton[gamePlayer].SetKills(amount);
    }

    public static void SetDeaths(int amount, GamePlayer gamePlayer)
    {
        singleton[gamePlayer].SetDeaths(amount);
    }

    public static void SetScore(int amount, GamePlayer gamePlayer)
    {
        singleton[gamePlayer].SetScore(amount);
        singleton.sortPlayers();
    }

    public static void SetNickname(string value, GamePlayer gamePlayer)
    {
        singleton[gamePlayer].SetNickname(value);
    }

    public VerticalLayoutGroup PlayerListVBox;
    public ScoreTableItem scoreTableItemPrefab;

    public ScoreTableItem this[GamePlayer gamePlayer]
    {
        get
        {
            return players[gamePlayer];
        }
    }

    private Dictionary<GamePlayer, ScoreTableItem> players = new Dictionary<GamePlayer, ScoreTableItem>();

    private void Awake()
    {
        //Utils.CreateSingleton(ref singleton, this);
        singleton = this;
    }

    private void addPlayer(GamePlayer gamePlayer, int kills, int deaths, int score)
    {
        var scoreTableItem = Instantiate(scoreTableItemPrefab);

        Utils.SetParentInCanvas(scoreTableItem.transform, PlayerListVBox.transform);
        //Utils.SetParent(scoreTableItem.transform, PlayerListVBox.transform, false);

        players[gamePlayer] = scoreTableItem;
        gamePlayer.OnDestroyEvent += () => RemovePlayer(gamePlayer);

        redrawTable();

        scoreTableItem.Init(gamePlayer, kills, deaths, score);
    }

    private void redrawTable()
    {
        var i = 0;
        foreach (var item in players.Values)
        {
            SetItemByOrder(item, i++);
        }
    }

    

    private void sortPlayers()
    {
        Utils.StableSortChildren<ScoreTableItem, int>(
            PlayerListVBox.transform,

            x => x.Score,

            (item, index) =>
            {
                SetItemByOrder(item, index);
            }
        );
    }

    private void SetItemByOrder(ScoreTableItem item, int order)
    {
        if (order % 2 == 0)
        {//even
            item.HasBackgroundColor(false);
        }
        else
        {//odd
            item.HasBackgroundColor(true);
        }
            
    }
}
