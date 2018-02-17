using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class CanvasController : MonoBehaviour
{
    private static CanvasController _singleton;

    public static CanvasController Singleton
    {
        get
        {
            return _singleton;
        }
    }

    public static void AddUI(GameObject go)
    {
        if (go.transform is RectTransform == false)
            Debug.LogError("Do plátna nelze přidat objekt, který není RectTransform.");

        go.transform.SetParent(_singleton.transform, false);
    }


    public MainMenu MainMenu;
    public GameMenu GameMenu;
    public LobbyController Lobby;
    public AlertWindow AlertBottom;
    
    private void Awake()
    {
        Utils.CreateSingleton(ref _singleton, this, true);
        
        if (AlertBottom == null)
            throw new NullReferenceException("AlertBottom neni nastaven.");

        Game.ShowMainMenuGUI();
    }

    public void ShowMainMenu()
    {
        Utils.SetActive(MainMenu, true);        
    }

    public void HideMainMenu()
    {
        Utils.SetActive(MainMenu, false);
    }

    public void ShowGameMenu()
    {
        Utils.SetActive(GameMenu, true);
    }
    
    public void HideGameMenu()
    {
        Utils.SetActive(GameMenu, false);
    }

    public void ToggleGameMenu()
    {
        if (isActive(GameMenu))
            HideGameMenu();
        else
            ShowGameMenu();
    }

    public void ShowLobby()
    {
        Utils.SetActive(Lobby, true);
    }

    public void HideLobby()
    {
        Utils.SetActive(Lobby, false);
        
    }

    private bool isActive(MonoBehaviour mb)
    {
        if (mb != null)
            return mb.gameObject.activeSelf;

        return false;
    }
}

