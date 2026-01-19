using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

//[RequireComponent(typeof(NetworkStartPosition))]
public class SpawnController : MonoBehaviour {

    const float FREE_SPAWN_DISTANCE = 2f;
    static readonly TagEnum[] TAGS_BLOCKING_SPAWN = new TagEnum[] { TagEnum.Bomb, TagEnum.ExplodeBox };

    private static SpawnController[] spawns;

    public static void MovePlayerToHisSpawn(GamePlayer player)
    {
        var spawn = GetAllFreeSpawns().OrderBy(x => Guid.NewGuid()).FirstOrDefault();

        if (spawn == null) return;

        player.transform.position = spawn.transform.position;
        player.transform.rotation = spawn.transform.rotation;
    }

    public static IEnumerable<SpawnController> GetAllSpawns()
    {
        //if (spawns == null)
        //    spawns = FindObjectsOfType<SpawnController>();

        return FindObjectsOfType<SpawnController>();
    }

    public static SpawnController[] GetAllFreeSpawns()
    {
        return GetAllSpawns().AsEnumerable()
            .Where( x => x.IsSpawnFree()).ToArray();
    }

    public static SpawnController GetFreeSpawn()
    {
        var spawns = GetAllFreeSpawns().ToList();

        var random = spawns.OrderBy(x => new Guid()).ToList();

        return GetAllFreeSpawns()
            .OrderBy(x => Guid.NewGuid())
            .FirstOrDefault();
    }

    //private HashSet<GameObject> blockingObjects = new HashSet<GameObject>(); 

    private void Awake()
    {
        GetComponentsInChildren<Renderer>()
            .ToList().ForEach(x => x.enabled = false);
    }

    public bool IsSpawnFree()
    {        
        var position = transform.position;
        var colliders = Physics.OverlapSphere(position, FREE_SPAWN_DISTANCE);

        foreach (var collider in colliders)
        {
            if (Vector3.Distance(collider.transform.position, position) > FREE_SPAWN_DISTANCE)
                continue;

            if (Utils.CompareTag(collider, TAGS_BLOCKING_SPAWN))
            {
                return false;
            }
             
            if (Utils.CompareTag(collider, TagEnum.Player))
            {
                var player = collider.GetComponent<GamePlayer>();

                if (player == null || !player.IsDead)//nebyl nalezen skript, ale prestoze ma tag 'Player' nebo hrac neni mrtvy
                {
                    return false;
                }
            }
        }

        return true;
    }
}
