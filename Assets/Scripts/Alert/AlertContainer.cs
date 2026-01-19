using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class AlertContainer : MonoBehaviour
{    
    private static AlertContainer singleton;
    private static Queue<AlertWindow> windowsWaitingToShow = new Queue<AlertWindow>();
    private static HashSet<AlertWindow> showedWindows = new HashSet<AlertWindow>();

    public static void AddAlert(AlertWindow alert)
    {
        if (singleton == null)
            AddToQueue(alert);
        else
        {
            showedWindows.Add(alert);
            singleton.ShowAndAppend(alert);
        }
    }

    private static void AddToQueue(AlertWindow alert)
    {
        if (alert == null) return;
        Utils.SetActive(alert, false);
        windowsWaitingToShow.Enqueue(alert);
    }

    //public AlertWindow alertBottom;

    private void Awake()
    {
        Utils.CreateSingleton(ref singleton, this, true);

        if (singleton == this)
            Init();
    }

    private void ShowAndAppend(AlertWindow alert)
    {
        if (alert == null) return;
        Utils.SetActive(alert, true);
        Utils.SetParentInCanvas(alert.transform, transform);
    }

    private void Init()
    {

        foreach (var alert in showedWindows)
        {
            print("ALERT: " + alert);
            ShowAndAppend(alert);
        }            

        while (windowsWaitingToShow.Count > 0)
            ShowAndAppend(windowsWaitingToShow.Dequeue());
    }
}