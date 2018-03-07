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

        PlayClipMessage.SendToAll(SoundEnum.WoodBoxCrack, transform.position, 5);

        return pickup;
    }
}
