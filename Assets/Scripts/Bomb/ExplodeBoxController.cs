using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System.Collections.Generic;

public class ExplodeBoxController : NetworkBehaviour
{
    public BombController Bomb {get; private set;}

    private float destroyTime;
    private bool exploded;

    private PickUpController spawnedPickup;

    public override void OnStartServer()
    {
        base.OnStartServer();

        destroyTime = Bomb.DurationExplosion;
        exploded = false;
    }

    public void Init(BombController bomb)
    {
        Bomb = bomb;        
    }

    private void Update()
    {
        if (!isServer || exploded) return;
        
        destroyTime -= Time.deltaTime;

        if (destroyTime <= 0)
        {
            exploded = true;
            Utils.DestroyServer(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isServer) return;
        
        if (Utils.CompareTag(other, TagEnum.Player))
        {
            other.GetComponent<GamePlayer>().TakeDamageServer(Bomb);
        }              
        else if (Utils.CompareTag(other, TagEnum.Bomb))
        {
            other.GetComponent<BombController>().BlowUpServer();
        }
        else if (Utils.CompareTag(other, TagEnum.WoodBox))
        {
            var woodBox = other.GetComponent<WoodBoxController>();
            
            spawnedPickup = woodBox.SpawnPickUpAndDestroyServer();            
        }
        else if (Utils.CompareTag(other, TagEnum.PickUp) && other.GetComponent<PickUpController>() != spawnedPickup)
        {
            Utils.DestroyServer(other.gameObject);
        }
    }

}
