using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Events;
using UnityEngine.UI;

public class CloseAlertWindow : AlertWindow
{

    public Button CloseButton;
    //private bool CloseAble;

    private void Awake()
    {
        CloseButton = transform.Find("Window/Close").GetComponent<Button>();

        CloseButton.onClick.AddListener(() =>
        {
            Close();
        });
        //SetActiveCloseButton(CloseAble);
    }

    public void OnClose(UnityAction action)
    {
        CloseButton.onClick.AddListener(action);
    }
}
