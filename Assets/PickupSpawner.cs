using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System;
using System.Linq;

public class PickupSpawner : NetworkBehaviour {
    
    private void Update()
    {
        if (GamePlayer.Local == null) return;

        if (!isStarted && Game.LocalPlayer.isServer)
        {
            StartCoroutine(StartRad());
        }
    }

    private bool isStarted = false;
    private IEnumerator StartRad()
    {
        isStarted = true;
        while (true)
        {
            RandomPickUpSpawn();
            yield return new WaitForSeconds(5);
        }
    }

    System.Random rnd = new System.Random();
    private void RandomPickUpSpawn()
    {
        var x = rnd.Next(-10, 0);
        var z = rnd.Next(0, 10);
        var type= Enum.GetValues(typeof(PickUpEnum))
            .OfType<PickUpEnum>()            
            .OrderBy( i => Guid.NewGuid())
            .First();

        var pickup = PickUpController.SpawnServer(type, new Vector3(x, .5f, z));

        SetParentMessage.SendToAll(pickup.gameObject, gameObject);
    }

}
