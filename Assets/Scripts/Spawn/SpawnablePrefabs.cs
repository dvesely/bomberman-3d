using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public enum FolderEnum { Buff, Bomb, PickUp, Inventory, Player }

public class SpawnablePrefabs
{   
    public static void Init()
    {
        Add(FolderEnum.Inventory, "InventoryItem");
        AddRange(FolderEnum.Buff, "Buff");
        AddRange(FolderEnum.Bomb, "Default", "Trigger", "ExplodeBox");
        AddRange(FolderEnum.PickUp, "SpeedPickUp", "FreezePickUp", "HealPickUp", "RangePickUp", "TriggerPickup");
        AddRange(FolderEnum.Player, "GamePlayer", "LobbyPlayer");
    }

    public static void Add(FolderEnum folderType, string prefabName)
    {
        var prefab = GetPrefab(folderType, prefabName);

        NetworkManager.Singleton.spawnPrefabs.Add(prefab);
    }

    public static void AddRange(FolderEnum folderType, params string[] prefabNames)
    {
        List<GameObject> spawnablePrefabs = new List<GameObject>();

        foreach (var name in prefabNames)
        {
            spawnablePrefabs.Add(GetPrefab(folderType, name));
        }

        NetworkManager.Singleton.spawnPrefabs.AddRange(spawnablePrefabs);
    }

    private static GameObject GetPrefab(FolderEnum folder, string prefabName)
    {
        return GetPrefab(folder + "/" + prefabName);
    }

    private static GameObject GetPrefab(string path)
    {
        var prefab = Prefab.Load(path);

        if (prefab.GetComponent<NetworkIdentity>() == null)
            throw new ArgumentException(String.Format("Prefab '{0}' nemůže být Spawnable, protože mu chybí komponenta '{1}'.", path, typeof(NetworkIdentity)));

        return prefab;
    }
}
