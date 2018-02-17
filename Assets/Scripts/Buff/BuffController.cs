//using UnityEngine;
//using UnityEngine.UI;
//using System.Collections.Generic;
//using System.Collections;

////public enum BuffEnum { }

//public class BuffController : MonoBehaviour
//{
//    public string Name { get; private set; }

//    private Image spinImage;
//    private Image iconImage;
//    private float startDuration;
//    //private Image iconImage;

//    void Awake()
//    {
//        spinImage = transform.Find("Spin").GetComponent<Image>();
//        iconImage = transform.Find("Icon").GetComponent<Image>();
//    } 

//    public void Init(string iconName, float duration)
//    {        
//        var icon = Resources.Load<Sprite>("Images/BuffIcons/" + iconName);
//        iconImage.sprite = icon;
//        Name = name = iconName;        
//        startDuration = duration;       

//        GameGUI.AddBuff(this);

//        StartCoroutine(StartCountdown());
//    }

//    public void Interrupt()
//    {
//        Destroy(gameObject);
//    }   



//    private IEnumerator StartCountdown()
//    {
//        var duration = startDuration;
//        var maxDuration = duration;

//        while (duration > 0)
//        {            
//            yield return new WaitForEndOfFrame();
//            duration -= Time.deltaTime;
//            spinImage.fillAmount = duration > 0 ? duration / maxDuration : 0;
//        }

//        Interrupt();
//    }

//    public override bool Equals(object obj)
//    {
//        var controller = obj as BuffController;

//        return controller != null &&               
//               Name == controller.Name;
//    }
//}
