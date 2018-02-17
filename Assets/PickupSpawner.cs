using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class PickupSpawner : NetworkBehaviour {


    private void Update()
    {
        if (GamePlayer.Local == null) return;

        if (!isStarted && Game.LocalPlayer.isServer)
        {
            //StartCoroutine(StartRad());
        }
    }

    IEnumerator StartGivingAbiility()
    {
        while (Time.time < 1)
        {
            yield return new WaitForSeconds(2);
            var speedAbility = Prefab.Load<DurationAbility>("Ability/Speed");

            var player = GamePlayer.Local;

            speedAbility.Apply(player);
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

        var types = new PickUpEnum[] { PickUpEnum.Heal, PickUpEnum.Range };
        var x = rnd.Next(-10, 0);
        var z = rnd.Next(0, 10);
        var type = types[rnd.Next(0, types.Length)];

        var pickup = PickUpController.SpawnServer(type, new Vector3(x, .5f, z));

        SetParentMessage.SendToAll(pickup.gameObject, gameObject);
    }

}
