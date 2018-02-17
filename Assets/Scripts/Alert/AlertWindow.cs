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
        Show(text, null);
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

    public static void ShowBottom(string text)
    {
        var alert = getAlertBottom();

        if (!alert.gameObject.activeInHierarchy)
        {
            Utils.SetActive(alert, true);
        }

        alert.SetText(text);
        
    }

    public static void CloseBottom()
    {
        var alert = getAlertBottom();

        if (alert.gameObject.activeInHierarchy)
        {
            Utils.SetActive(alert, false);
        }        
    }

    private static AlertWindow show(string text, bool closeable)
    {
        return showCenter(text, closeable, null);
    }

    private static AlertWindow showCenter(string text, bool closeable, UnityAction onClose)
    {
        var alert = Prefab.Instantiate<AlertWindow>("alert/Alert");

        CanvasController.AddUI(alert.gameObject);

        alert.SetText(text);
        alert.SetActiveCloseButton(closeable);

        if (onClose != null)
        {
            alert.CloseButton.onClick.AddListener(onClose);
        }

        return alert;
    }

    private static AlertWindow getAlertBottom()
    {
        return CanvasController.Singleton.AlertBottom;
    }

    public Text Text;
    public Button CloseButton;
    private bool CloseAble;

    private void Awake()
    {
        Text = transform.Find("Window/Message").GetComponent<Text>();
        CloseButton = transform.Find("Window/Close").GetComponent<Button>();

        CloseButton.onClick.AddListener(() =>
        {
            Close();
        });
        SetActiveCloseButton(CloseAble);
    }

    public void SetActiveCloseButton(bool active)
    {
        CloseButton.gameObject.SetActive(active);
    }

    public void SetText(string str)
    {
        Text.text = str;
    }

    public void Close()
    {
        Destroy(gameObject);
    }
}