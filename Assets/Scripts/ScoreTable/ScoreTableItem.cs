
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ScoreTableItem : MonoBehaviour
{
    readonly Color LOCAL_PLAYER_COLOR = Color.red;

    public Text nameText;
    public Text killsText;
    public Text deathsText;
    public Text scoreText;
    public Image backgroundImage;
    
    //public bool IsLocal { get; set; }
    
    public void Init(string playername, int kills, int deaths, int score)
    {
        //name = playername;
        nameText.text = playername;
        killsText.text = kills.ToString();
        deathsText.text = deaths.ToString();
        scoreText.text = score.ToString();
    }

    public void Init(GamePlayer gamePlayer, int kills, int deaths, int score)
    {
        gamePlayer.OnInitLocalPlayer += InitLocalPlayer;

        gamePlayer.GetComponent<Player>().ChangeNicknameEvent += (name) => {
            ScoreTable.SetNickname(name, gamePlayer);
        };

        //init table
        ScoreTable.SetKills(kills, gamePlayer);
        ScoreTable.SetDeaths(deaths, gamePlayer);
        ScoreTable.SetScore(score, gamePlayer);

        gamePlayer.OnChangeKills += (x) => { ScoreTable.SetKills(x, gamePlayer); };
        gamePlayer.OnChangeDeaths += (x) => { ScoreTable.SetDeaths(x, gamePlayer); };
        gamePlayer.OnChangeScore += (x) => { ScoreTable.SetScore(x, gamePlayer); };
    }

    /*
    public void SetBackgroundColor(Color value)
    {
        if (value == Color.clear || value == null)
        {
            Utils.SetActive(backgroundImage, false);
        }
        else
        {
            if (!backgroundImage.IsActive())
                Utils.SetActive(backgroundImage, true);

            backgroundImage.color = value;
        }
        
    }*/

    public void HasBackgroundColor(bool value)
    {
        Utils.SetActive(backgroundImage, value);
    }

    public void InitLocalPlayer()
    {
        ChangeTextColor(LOCAL_PLAYER_COLOR);
    }

    public void ChangeTextColor(Color value)
    {
        GetComponentsInChildren<Text>().ToList().ForEach(text => text.color = value);
    }

    public int Score
    {
        get
        {            
            return int.Parse(scoreText.text);
        }
    }

    public void SetKills(int amount)
    {
        killsText.text = amount.ToString();
    }

    public void SetDeaths(int amount)
    {
        deathsText.text = amount.ToString();
    }

    public void SetScore(int amount)
    {
        scoreText.text = amount.ToString();
    }

    public void SetNickname(string value)
    {
        nameText.text = value;
    }

    public int CompareTo(ScoreTableItem i1)
    {
        return Score == i1.Score ? -1 : Score.CompareTo(i1.Score);
    }
}
