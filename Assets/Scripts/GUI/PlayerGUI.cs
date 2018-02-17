//using UnityEngine;
//using UnityEngine.UI;

//public class PlayerGUI
//{
//    public readonly Image bombImage;    
//    public readonly Text ammoText;
//    public readonly GameObject immortalView;
//    public readonly Image spinBombImage;
//    public readonly GameObject cooldownBomb;
//    public readonly Text cooldownBombText;
//    public readonly Text healthText;
//    public readonly Text scoreText;

//    private string guiPath;
//    private GameObject gui;
//    private BuffController buffPrefab;
//    private Transform buffPanel;    

//    public void SetActive(bool active)
//    {
//        gui.SetActive(active);
//    }

//    public void AddBuff(DurationAbility ability)
//    {
//        BuffController buff = FindByAbility(ability);
//        if (buff != null)
//        {
//            buff.Interrupt();
//        }

//        buff = Object.Instantiate(buffPrefab);        
//        //buff.Init(ability);
//        //ability.transform.SetParent(buff.transform, false);//add ability to buff
//        buff.transform.SetParent(buffPanel.transform, false);//add buff to buffpanel                
//    }

//    public BuffController FindByAbility(DurationAbility ability)
//    {
//        BuffController[] buffs = buffPanel.GetComponentsInChildren<BuffController>();
//        foreach (BuffController buff in buffs)
//        {
//            if (buff.CompareTo(ability))
//            {
//                return buff;
//            }
//        }
//        return null;
//    }    
//}
