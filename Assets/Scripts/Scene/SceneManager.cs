using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public enum SceneEnum
{
    MainMenu,
    Lobby,
    Prostredi,
    Testing
};

public static class SceneManager
{
    public static event Action<SceneEnum> ServerSceneChangeEvent = delegate { };
    
    public static SceneEnum CurrentSceneServer { get; private set; }
    public static SceneEnum CurrentSceneLocal { get; private set; }
            
    public static Dictionary<NetworkConnection, short> controllers = new Dictionary<NetworkConnection, short>();

    //public static event Action<Scene, LoadSceneMode> OnLoadedLocal;
    //public static event Action<Scene> OnUnloadedLocal;

    public static void Init()
    {
        CurrentSceneServer =  NetworkManager.Singleton.onlineScene.ToSceneEnum();
        //ChangeSceneServer(CurrentScene);
    }

    public static void InitEvents()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
        {
            CurrentSceneLocal = scene.ToSceneEnum();            
        };
    }

    public static void OnServerSceneChanged(string sceneName)
    {
        var sceneType = Utils.EnumValue<SceneEnum>(sceneName);
        //NetworkManager.DestroyAllPlayers();
        //Debug.Log("OnServerSceneChanged: "+CurrentSceneServer);
        CurrentSceneServer = sceneType;
        ServerSceneChangeEvent(sceneType);
    }

    public static void ChangeSceneServer(SceneEnum scene)
    {
        //NetworkServer.ClearLocalObjects();
        //Debug.Log("ChangeSceneServer: " + scene);
        //Player.TrySwitchLocalPlayersAndGamePlayersServer(PlayerEnum.Loading);
        //foreach (var conn in NetworkServer.connections)
        //{
        //    foreach (var controller in conn.playerControllers)
        //    {
        //        controller.gameObject.SetActive(false);
        //    }
        //}
        //foreach (var conn in NetworkServer.connections)
        //{
        //    //ClientScene.read
        //    conn.isReady = false;
        //}
        NetworkServer.SetAllClientsNotReady();
        //NetworkManager.Singleton.playerPrefab = Prefab.Load<GamePlayer>("player/gameplayer").gameObject;
        
        if (scene != CurrentSceneServer)
        {
            NetworkManager.Singleton.ServerChangeScene(scene.ToString());
            CurrentSceneServer = scene;
        }
    }

    public static Player GetPlayerPrefabByCurrentScene()
    {
        Player prefab;        

        switch (CurrentSceneServer)
        {
            case SceneEnum.Lobby:
                return Player.Load(PlayerEnum.Lobby);
            case SceneEnum.Prostredi:
            case SceneEnum.Testing:
                return Player.Load(PlayerEnum.Game);                
            default:
                throw new NotImplementedException(string.Format("Pro scenu '{0}' jeste neni nastavena prefab.", CurrentSceneServer));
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

    public static SceneEnum ToSceneEnum(this Scene scene)
    {
        return scene.name.ToSceneEnum();
    }

    public static SceneEnum ToSceneEnum(this string sceneName)
    {
        return Utils.EnumValue<SceneEnum>(sceneName);
    }
}