using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public class GameGUI : MonoBehaviour
{
    static readonly Color CROSSHAIR_COLOR_VALID = Color.black;
    static readonly Color CORSSHAIR_COLOR_INVALID = Color.red;

    #region Static

    public static void Init(GamePlayer player)
    {
        var inventory = player.Inventory;

        //InitHealth(player. GamePlayer.MAX_HEALTH)
        //GameGUI.InitHealth(_healthServer, MAX_HEALTH);
        //GameGUI.SetScore(_scoreServer);

        player.Player.ChangeNicknameEvent += SetPlayerName;
        player.OnChangeHealth += SetHealth;
        player.OnChangeScore += SetScore;
        player.OnChangeCanPlantBomb += SetCrosshairColor;

        player.Player.ChangeMuteEvent += (value) =>
        {
            AudioListener.pause = value;
            //CanvasController.ShowMuteIcon(value);
            ShowMuteIcon(value);
        };

        inventory.ChangeCurrent += (obj, evt) =>
        {
            var item = inventory.Current;
            var data = item.Data;

            int count = item.Count;

            SetAmmo(count);
            SetInventoryItem(data);
        };

        inventory.ChangeCurrentCount += (item) =>
        {
            int count = item.Count;

            SetAmmo(count);
        };

        //init
        InitHealth(player.Health, GamePlayer.MAX_HEALTH);

        var current = inventory.Current;

        if (current != null)
        {
            SetInventoryItem(current.Data);
            SetAmmo(current.Count);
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
        SetCrosshairColor(valid ? CROSSHAIR_COLOR_VALID: CORSSHAIR_COLOR_INVALID);
    }

    public static void SetCrosshairColor(Color color)
    {
        singleton.Crosshair.color = color;
    }

    public static void SetTime(float time)
    {
        singleton.TimeText.text = string.Format("{0}:{1:00}", (int)time / 60, (int)time % 60);
            //To display a float number of seconds, timer, as mm:ss, you could use a string.Format as follows:
//string minSec = string.Format("{0}:{1:00}", (int)timer / 60, (int)timer % 60); guiText.text = minSec;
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

    public static void ShowRespawnTimer(bool v)
    {
        Utils.SetActive(singleton.RespawnAlert, v);
    }

    public static void SetRespawnTimer(int second)
    {
        singleton.RespawnAlertText.text = "Respawn za " + second + " sekund.";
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

    public Image RespawnAlert;
    public Text RespawnAlertText;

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
        PlayerNameText = Utils.FindComponentByName<Text>("PlayerNameText");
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
