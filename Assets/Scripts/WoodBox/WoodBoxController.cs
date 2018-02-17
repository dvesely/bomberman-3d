using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class WoodBoxController : NetworkBehaviour {

    public Ability ability;

    public PickUpController SpawnPickUpAndDestroyServer()
    {
        PickUpController pickup = null;

        if (ability != null)
        {            
            pickup = PickUpController.InstantiateAndSpawnServer(ability, transform.position);             
        }

        Utils.DestroyServer(gameObject);

        PlayClipMessage.SendToAll(SoundEnum.WoodBoxCrack, transform.position, 100);

        return pickup;
    }

    //void OnTriggerEnter(Collider col)
    //{
    //    if (Utils.CompareTag(col, Tag.ExplodeBox))
    //    {
    //        GameObject smoke = Resources.Load("Prefabs/Wood_Smoke_Particle") as GameObject;
    //        Destroy(Instantiate(smoke, transform.position, Quaternion.identity), 2.0f);

    //        if (Random.value < PickUpController.SPAWN_CHANCE)
    //        {//spawn pickup
    //            PickUpController pickUp = PickUpController.GetRandom();
    //            if (pickUp != null)
    //                Instantiate(pickUp, transform.position, Quaternion.identity);
    //        }
    //        Destroy(gameObject);                       
    //    }
    //}
}
