using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class SummaryTable : MonoBehaviour
{
    public Text WinnerTextLabel;
    public Text WinnerTextName;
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
            foreach (var p in players.OrderByDescending(x => x.Score))
            {
                var item = Instantiate(PlayerItemPrefab);
                item.Init(p.name, p.Kills, p.Deaths, p.Score);
                //item.transform.parent = PlayerList;
                Utils.SetParentInCanvas(item.transform, PlayerList.transform);
            }

            ShowWinnerPlayer(players);

        }
        GameTimeText.text = Utils.ToTime(gameTime);

        Show();
    }

    public void ShowWinnerPlayer(IEnumerable<GamePlayer> players)
    {
        var max = players.Max(x => x.Score);
        var playersWithHighestScore = players.Where(x => x.Score == max);
        GamePlayer gp;

        if (playersWithHighestScore.Count() > 1)
            gp = null;
        else
            gp = playersWithHighestScore.FirstOrDefault();

        if (gp == null)
        {
            WinnerTextLabel.text = "Nebylo možné rozhodnout o vítězi.";
            WinnerTextName.text = "";
        }
        else
        {
            WinnerTextLabel.text = "Vyhrál hráč";
            WinnerTextName.text = gp.name;
        }
    }
}
