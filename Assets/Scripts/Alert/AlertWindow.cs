using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AlertWindow : MonoBehaviour
{
    private static Queue<AlertWindow> staticAlerts = new Queue<AlertWindow>();

    private static AlertWindow MainAlert;

    public static void ShowForPlayer(string text, GamePlayer player)
    {
        AlertMessage.Send(text, player);
    }

    public static void CloseForPlayer(GamePlayer player)
    {
        AlertMessage.Close(player);
    }

    public static void Show(string text)
    {
        Show(text, false);
    }

    public static void ShowClose(string text)
    {
        Show(text, true);
    }

    private static void Show(string text, bool close)
    {
        showCenter(text, close, null);
    }

    public static void Show(string text, UnityAction onClose)
    {
        showCenter(text, true, onClose);
    }

    public static void ShowMain(string text)
    {
        if (MainAlert == null)
        {
            MainAlert = show(text, false);
        }
        else
        {
            MainAlert.SetText(text);
        }
    }

    public static void CloseMain()
    {
        if (MainAlert != null)
            MainAlert.Close();
    }

    public static void StaticShow(string text)
    {
        AlertWindow alert = show(text, false);
        staticAlerts.Enqueue(alert);
    }

    public static void StaticHide()
    {
        if (staticAlerts.Count > 0)
            staticAlerts.Dequeue().Close();
    }

    private static AlertWindow show(string text, bool closeable)
    {
        return showCenter(text, closeable, null);
    }

    private static AlertWindow showCenter(string text, bool closeable, UnityAction onClose)
    {
        AlertWindow alert;

        if (closeable)
        {
            alert = Prefab.Instantiate<CloseAlertWindow>("alert/CloseAlert");

            if (onClose != null)
                (alert as CloseAlertWindow).OnClose(onClose);
        }
        else
        {
            alert = Prefab.Instantiate<AlertWindow>("alert/Alert");
        }       

        AlertContainer.AddAlert(alert);

        alert.SetText(text);
        //alert.SetActiveCloseButton(closeable);        

        return alert;
    }

    public Text Text;    

    private void Awake()
    {
        Text = transform.Find("Window/MessageText").GetComponent<Text>();
        
    }

    public void SetText(string str)
    {
        Text.text = str;
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Close()
    {
        Destroy(gameObject);
    }
}