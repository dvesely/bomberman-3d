using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public class GameGUI : MonoBehaviour
{
    const int RED_TIMER_SINCE = 2;//cas bude cervene, jakmile bude zbyvat do konce hry 30 sekund a mene

    static readonly Color TIMER_COLOR_DEFAULT = Color.black;
    static readonly Color TIMER_COLOR_DANGER = Color.red;

    static readonly Color CROSSHAIR_COLOR_VALID = Color.black;
    static readonly Color CORSSHAIR_COLOR_INVALID = Color.red;
    #region Static

    public static void Init(GamePlayer player)
    {
        InitWithoutInventory(player);
        //InitHealth(player. GamePlayer.MAX_HEALTH)
        //GameGUI.InitHealth(_healthServer, MAX_HEALTH);
        //GameGUI.SetScore(_scoreServer);

        player.Player.ChangeNicknameEvent += SetPlayerName;
        player.OnChangeHealth += SetHealth;
        player.OnChangeScore += SetScore;
        player.OnChangeCanPlantBomb += SetCrosshairColor;

        player.Player.ChangeMuteEvent += OnMuteChange;

        //if (inventory == null) return;
        var inventory = player.Inventory;

        inventory.ChangeCurrent += OnChangeInventoryItem;
        inventory.ChangeCurrentCount += OnChangeInventoryCount;

        
        var current = inventory.Current;

        if (current != null)
        {
            SetInventoryItem(current.Data);
            SetAmmo(current.Count);
        }
    }

    public static void InitWithoutInventory(GamePlayer player)
    {
        SetPlayerName(player.Player.Nickname);
        InitHealth(player.Health, GamePlayer.MAX_HEALTH);
        SetScore(player.Score);
    }

    private static void OnChangeInventoryItem(object obj, EventArgs evt)
    {
        var inventory = obj as CustomInventory.Inventory;

        //if (inventory == null) return;

        var item = inventory.Current;
        var data = item.Data;

        int count = item.Count;

        SetAmmo(count);
        SetInventoryItem(data);
    }

    private static void OnChangeInventoryCount(CustomInventory.Inventory.Item item)
    {
        int count = item.Count;
        SetAmmo(count);
    }

    private static void OnMuteChange(bool value)
    {
        AudioListener.pause = value;
        //CanvasController.ShowMuteIcon(value);
        ShowMuteIcon(value);
    }

    private static void AddOrRemoveEvents(bool add, GamePlayer player)
    {
        if (add)
        {
            player.Player.ChangeNicknameEvent += SetPlayerName;
            player.OnChangeHealth += SetHealth;
            player.OnChangeScore += SetScore;
        }
        else
        {
            player.Player.ChangeNicknameEvent -= SetPlayerName;
            player.OnChangeHealth -= SetHealth;
            player.OnChangeScore -= SetScore;         
        }
    }

    public static void Show()
    {
        singleton.Show(true);
    }

    public static void Hide()
    {
        if (singleton != null)
            singleton.Show(false);
    }

    public static void SetAmmo(int ammount)
    {
        singleton.BombPanel.SetAmmo(ammount);
    }

    public static void SetCrosshairColor(bool valid)
    {
        SetCrosshairColor(valid ? CROSSHAIR_COLOR_VALID : CORSSHAIR_COLOR_INVALID);
    }

    public static void SetNicknameInGameMenu(string value)
    {
        singleton.GameMenu.SetNickname(value);
    }

    public static void SetCrosshairColor(Color color)
    {
        singleton.Crosshair.color = color;
    }

    public static void SetTime(int seconds)
    {
        var timeText = singleton.TimeText;

        if (seconds <= RED_TIMER_SINCE)
        {
            if (timeText.color != TIMER_COLOR_DANGER)
                timeText.color = TIMER_COLOR_DANGER;
        }
        else if (timeText.color != TIMER_COLOR_DEFAULT)
            timeText.color = TIMER_COLOR_DEFAULT;

        singleton.TimeText.text = string.Format("{0}:{1:00}", seconds / 60, seconds % 60);
        //To display a float number of seconds, timer, as mm:ss, you could use a string.Format as follows:
        //string minSec = string.Format("{0}:{1:00}", (int)timer / 60, (int)timer % 60); guiText.text = minSec;
    }

    public static bool IsOpenGameMenu
    {
        get
        {
            return singleton.GameMenu!=null && singleton.GameMenu.IsOpen;
        }
    }

    public static void ShowGameMenu()
    {
        singleton.GameMenu.Show();
    }

    public static void HideGameMenu()
    {
        singleton.GameMenu.Hide();
    }

    public static void ToggleGameMenu()
    {
        singleton.GameMenu.Toggle();
    }

    public static void SetRound(int currentRound, int maxRounds)
    {
        singleton.setRound(currentRound, maxRounds);
    }

    public static void ShowMuteIcon(bool value)
    {
        singleton.showMuteIcon(value);
    }

    public static void AppendToInventory(InventoryItem newItem)
    {
        singleton.BombPanel.Append(newItem);
    }

    public static void SetInventoryItem(InventoryItem item)
    {
        singleton.BombPanel.SetItem(item);
        //gui.bombImage.sprite = Resources.Load<Sprite>("Images/" + bomb.name);
        //singleton.BombIcon.sprite = Utils.LoadImage(item.BombName);
    }

    public static void AddBuff(DurationAbilityController item)
    {
        singleton.addBuff(item);
        Utils.SetParent(item.transform, singleton.BuffPanelHBox.transform);
    }

    public static bool RemoveBuff(NetworkInstanceId netId)
    {
        return singleton.removeBuff(netId);
    }

    /*
public static void RefreshCooldown(Cooldown cooldown)
{
   singleton.SetCooldown(cooldown);
}*/

    //public static void AddToInventory(InventoryItem bomb)
    //{
    //    Utils.SetParent(bomb.transform, singleton.InventoryPanel.transform, false);
    //}

    public static void InitHealth(int currentHealth, int maxHealth)
    {
        singleton.maxHealth = maxHealth;

        SetHealth(currentHealth);
    }

    public static void SetPlayerName(string value)
    {
        singleton.PlayerNameText.text = value;
    }

    public static void SetHealth(int value)
    {
        singleton.HealthText.text = String.Format("{0} / {1}", value, singleton.maxHealth);
    }

    public static void SetScore(int value)
    {
        singleton.ScoreText.text = value.ToString();
    }

    public static void ShowAlertCenter()
    {
        ShowAlertCenter(true);
    }

    public static void HideAlertCenter()
    {
        ShowAlertCenter(false);
    }

    private static void ShowAlertCenter(bool value)
    {
        if (value)
            singleton.AlertCenter.Show();
        else
            singleton.AlertCenter.Hide();
    }

    public static void ShowAlertCenterText(string text)
    {
        singleton.AlertCenter.SetText(text);
        ShowAlertCenter();
    }

    public static void ShowAlertBottom()
    {
        ShowAlertBottom(true);
    }

    public static void HideAlertBottom()
    {
        ShowAlertBottom(false);
    }

    public static void ShowAlertBottom(bool v)
    {
        if (v)
            singleton.AlertBottom.Show();
        else
            singleton.AlertBottom.Hide();
    }

    public static void ShowAlertBottomText(string text)
    {
        singleton.AlertBottom.SetText(text);
        ShowAlertBottom();
    }

    public static void SetRespawnTimer(int seconds)
    {
        singleton.AlertBottom.SetText("Respawn za " + Utils.TimeToText(seconds) + ".");
    }

    public static void SpectatePlayer(GamePlayer player)
    {
        InitWithoutInventory(player);
        ShowInventory(false);
        AddOrRemoveEvents(true, player);        
    }

    public static void UnSpectatePlayer(GamePlayer player)
    {
        ShowInventory(true);
        AddOrRemoveEvents(false, player);        
    }

    private static void ShowInventory(bool value)
    {
        singleton.BombPanel.gameObject.SetActive(value);
    }

    private static GameGUI singleton;

    #endregion

    public Text PlayerNameText;
    public Text HealthText;

    public InventoryPanelController BombPanel;

    public Text TimeText;
    public Text ScoreText;
    public HorizontalLayoutGroup BuffPanelHBox;

    public Image Crosshair;
    public Image MuteIcon;

    //public Image RespawnAlert;
    //public Text RespawnAlertText;

    public AlertWindow AlertCenter;
    public AlertWindow AlertBottom;

    public Text GameRoundsText;

    public GameMenu GameMenu;

    private int maxHealth;
    private float max = 2;
    private float time = 0;


    private Dictionary<NetworkInstanceId, DurationAbilityController> buffs = new Dictionary<NetworkInstanceId, DurationAbilityController>();

    private void Awake()
    {
        //Utils.CreateSingleton(ref singleton, this);
        singleton = this;

        InitProperties();
    }

    private void InitProperties()
    {
        //PlayerNameText = Utils.FindComponentByName<Text>("PlayerNameText");
        AlertCenter.Hide();
        AlertBottom.Hide();
    }

    private void showMuteIcon(bool value)
    {
        Utils.SetActive(MuteIcon, value);
    }

    private void addBuff(DurationAbilityController item)
    {
        //var found = buffs.Find(x => x.Equals(item));

        //if (found != null)
        //{
        //    buffs.Remove(found);

        //    found.Interrupt();
        //}
        buffs.Add(item.netId, item);
    }

    private bool removeBuff(NetworkInstanceId netId)
    {
        return singleton.buffs.Remove(netId);
    }

    private void setRound(int currentRound, int maxRounds)
    {
        if (currentRound > maxRounds)
            throw new ArgumentException("Hodnota 'currentRound' nemůže být větší jak hodnota 'maxRounds'.");

        var roundGO = GameRoundsText.gameObject;

        if (currentRound <= 0)
        {
            roundGO.SetActive(false);
        }
        else
        {
            if (!roundGO.activeSelf)
                roundGO.SetActive(true);

            GameRoundsText.text = currentRound + " / " + maxRounds;
        }
    }

    private void Show(bool value)
    {
        Utils.SetActive(gameObject, value);
    }

    /*
    public void SetCooldown(Cooldown cooldown)
    {
        bool showCooldown = cooldown.IsReady == false;

        ToggleCooldown(showCooldown);
                
        if (showCooldown)
        {
            double cd = cooldown.Value;

            BombCooldownSpinner.fillAmount = cooldown.Percent;
            BombCooldownText.text = Math.Ceiling(cd).ToString();
        }
        
    }*/
}
