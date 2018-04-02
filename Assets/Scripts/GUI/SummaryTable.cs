using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class SummaryTable : MonoBehaviour
{
    public Text WinnerText;
    public Text GameTimeText;
    public Button DisconnectButton;

    public Transform PlayerList;
    public ScoreTableItem PlayerItemPrefab;

    private void Awake()
    {
        DisconnectButton.onClick.AddListener(Game.Disconnect);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void CreateSummaryTable(IEnumerable<GamePlayer> players, float gameTime)
    {
        if (players != null)
        {
            foreach (var p in players)
            {
                var item = Instantiate(PlayerItemPrefab);
                item.Init(p.Kills, p.Deaths, p.Score);
                //item.transform.parent = PlayerList;
                Utils.SetParentInCanvas(item.transform, PlayerList.transform);
            }

            WinnerText.text = GetWinner(players).name;
        }
        GameTimeText.text = Utils.ToTime(gameTime);

        Show();
    }

    public GamePlayer GetWinner(IEnumerable<GamePlayer> players)
    {
        return players.OrderBy(x => x.Score).FirstOrDefault();
    }
}
