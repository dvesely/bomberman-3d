using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public enum SceneEnum
{
    MainMenu,
    Lobby,
    Prostredi
};

public static class SceneManager
{
    public static event Action<SceneEnum> ServerSceneChangeEvent = delegate { };
    
    public static void OnServerSceneChanged(string sceneName)
    {        
        ServerSceneChangeEvent(Utils.EnumValue<SceneEnum>(sceneName));
    }

    public static void ChangeSceneServer(SceneEnum scene)
    {
        NetworkManager.Singleton.ServerChangeScene(scene.ToString());        
    }

    public static void ChangeSceneClient(SceneEnum scene)
    {
        ChangeSceneClient(scene.ToString());
    }

    private static void ChangeSceneClient(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}