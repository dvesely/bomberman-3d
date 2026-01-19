using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;

public class InventoryPanelController : MonoBehaviour {

    private Transform inventoryTrasform;
    private Image cooldownImage;
    private Image bombIconImage;
    private Text ammoText;
    private Text cooldownText;
    private Image spinImage;

    private InventoryItem item;

    private void Awake()
    {
        inventoryTrasform = transform.FindChild("Inventory");
        
        bombIconImage = transform.FindChild("BombIcon").GetComponent<Image>();
        ammoText = transform.FindChild("Ammo/CountText").GetComponent<Text>();

        cooldownImage = transform.FindChild("BombIcon/Cooldown").GetComponent<Image>();
        cooldownText = transform.FindChild("BombIcon/Cooldown/BombCooldownText").GetComponent<Text>();
        spinImage = transform.FindChild("BombIcon/Spin").GetComponent<Image>();        
    }

    //private void OnGUI()
    //{
    //    var maxW = Screen.width;
    //    var maxH = Screen.height;
    //    GUI.Label(new Rect(maxW*.8f, maxH*.9f, maxW*.2f, maxH*.1f), inventoryTrasform.childCount.ToString());
    //}

    public void SetItem(InventoryItem newItem)
    {   
        newItem.OnChangeCooldown += OnChangeCooldown;
        newItem.OnChangeReady += HideCooldown;
        bombIconImage.sprite = Utils.LoadBombIcon(newItem.IconName);

        HideCooldown(newItem.IsReady);

        if (item != null)
        {
            item.OnChangeCooldown -= OnChangeCooldown;
            item.OnChangeReady -= HideCooldown;
        }
        
        item = newItem;
    }

    public void SetAmmo(float ammount)
    {
        ammoText.text = ammount == 0 ? ('\u221E').ToString() : ammount.ToString();
    }

    public void Append(InventoryItem item)
    {
        Utils.SetParentInCanvas(item.transform, inventoryTrasform);
    }

    private void OnChangeCooldown(float value, float percent)
    {
        cooldownText.text = value <= 0 ? "" : System.Math.Ceiling(value).ToString();
        spinImage.fillAmount = percent;
    }
    
    private void HideCooldown(bool value)
    {
        Utils.SetActive(cooldownImage, !value);
        Utils.SetActive(spinImage, !value);
    }
}
