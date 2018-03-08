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
    
    public static SceneEnum CurrentScene { get; private set; }
    
    public static Dictionary<NetworkConnection, short> controllers = new Dictionary<NetworkConnection, short>();

    public static void Init()
    {
        Debug.Log("Init Server Scene");
        CurrentScene =  Utils.EnumValue<SceneEnum>(NetworkManager.Singleton.onlineScene);
        //ChangeSceneServer(CurrentScene);
    }

    public static void OnServerSceneChanged(string sceneName)
    {
        var sceneType = Utils.EnumValue<SceneEnum>(sceneName);
        //NetworkManager.DestroyAllPlayers();
        Debug.Log("OnServerSceneChanged: "+CurrentScene);
        CurrentScene = sceneType;
        ServerSceneChangeEvent(sceneType);
    }

    public static void ChangeSceneServer(SceneEnum scene)
    {
        //NetworkServer.ClearLocalObjects();
        Debug.Log("ChangeSceneServer: " + scene);
        //Player.TrySwitchLocalPlayersAndGamePlayersServer(PlayerEnum.Loading);
        //foreach (var conn in NetworkServer.connections)
        //{
        //    foreach (var controller in conn.playerControllers)
        //    {
        //        controller.gameObject.SetActive(false);
        //    }
        //}
        foreach (var conn in NetworkServer.connections)
        {
            //ClientScene.read
            conn.isReady = false;
        }

        NetworkManager.Singleton.playerPrefab = Prefab.Load<GamePlayer>("player/gameplayer").gameObject;

        if (scene != CurrentScene)
        {
            NetworkManager.Singleton.ServerChangeScene(scene.ToString());
            CurrentScene = scene;
        }
    }

    public static Player GetPlayerPrefabByCurrentScene()
    {
        Player prefab;        
        Debug.Log(CurrentScene);

        switch (CurrentScene)
        {
            case SceneEnum.Lobby:
                return Player.Load(PlayerEnum.Lobby);
            case SceneEnum.Prostredi:
                return Player.Load(PlayerEnum.Game);
            default:
                throw new NotImplementedException(string.Format("Pro scenu '{0}' jeste neni nastavena prefab.", CurrentScene));
        }        
    }

    public static void ChangeSceneClient(SceneEnum scene)
    {
        Debug.Log("CLIENT SCENE CHANGE");

        ChangeSceneClient(scene.ToString());
    }

    private static void ChangeSceneClient(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}