using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public enum PickUpEnum { Trigger, Speed, Heal, Range, Freeze }

//[RequireComponent(typeof(NetworkTransform))]
abstract public class PickUpController : NetworkBehaviour
{
    //static
    public const float SPAWN_Y = .5f;
    public const float SPAWN_CHANCE = 0.7f;
    public const float SPAWN_DURATION = 10f;//seconds    

    const string PICKUP_SOUND = "pickup";

    private static PickUpController[] container;//container of pickups
    private static Random random;

    public static void FillContainer(PickUpController[] array)
    {
        container = array;
        random = new Random();
    }

    public static PickUpController GetRandom()
    {
        if (container.Length > 0)
        {
            int index = (int)(Random.value * container.Length);
            return container[index];
        }
        return null;
    }

    public static PickUpController SpawnServer(PickUpEnum type, Vector3 position)
    {
        return SpawnPickUpServer(type.ToString(), position);
    }

    public static PickUpController InstantiateAndSpawnServer(Ability ability, Vector3 position)
    {
        return SpawnPickUpServer(ability.name, position);
    }

    private static PickUpController SpawnPickUpServer(string name, Vector3 position)
    {
        var result = Prefab.Instantiate<PickUpController>("PickUp/" + name);
        result.transform.position = new Vector3(position.x, SPAWN_Y, position.z);
        
        NetworkServer.Spawn(result.gameObject);

        return result;
    }

    public override void OnStartClient()
    {
        var effect = PickUpBornEffect.Instantiate(transform.position, transform.rotation);
        Utils.SetParent(effect.transform, transform);
    }

    //public float spawnDuration = SPAWN_DURATION;

    abstract public void Give(GamePlayer player);

    void OnTriggerEnter(Collider col)
    {
        if (!isServer) return;

        if (Utils.CompareTag(col, TagEnum.Player))
        {
            var player = col.GetComponent<GamePlayer>();
            
            if (player != null && !player.IsDead)
            {
                Give(col.GetComponent<GamePlayer>());                
                Utils.DestroyServer(gameObject);

                PlayClipMessage.SendToAll(PICKUP_SOUND, transform.position);
            }
        }
    }
}
