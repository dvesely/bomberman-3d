using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ScoreTable : MonoBehaviour
{
    private static ScoreTable singleton;

    public static void Init()
    {
        //Utils.DestroyAllChildren(singleton.PlayerListVBox.gameObject);
    }

    public static void Toggle(bool show)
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
        Utils.CreateSingleton(ref singleton, this);
    }

    private void addPlayer(GamePlayer gamePlayer, int kills, int deaths, int score)
    {
        var scoreTableItem = Instantiate(scoreTableItemPrefab);

        Utils.SetParentInCanvas(scoreTableItem.transform, PlayerListVBox.transform);
        //Utils.SetParent(scoreTableItem.transform, PlayerListVBox.transform, false);

        players[gamePlayer] = scoreTableItem;

        scoreTableItem.Init(gamePlayer, kills, deaths, score);

        if (players.Count % 2 == 0)
            SetEven(scoreTableItem);
        else
            SetOdd(scoreTableItem);
    }

    private void sortPlayers()
    {
        Utils.StableSortChildren<ScoreTableItem, int>(
            PlayerListVBox.transform,           
            
            x => x.Score,
            
            (item, index) => {
                if (index % 2 == 0)
                    SetEven(item);

                else
                    SetOdd(item);
            }
        );
    }

    private void SetOdd(ScoreTableItem item)
    {
        item.HasBackgroundColor(true);
    }

    private void SetEven(ScoreTableItem item)
    {
        item.HasBackgroundColor(false);
    }
}
