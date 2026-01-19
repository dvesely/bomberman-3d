using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System.Linq;

public class WoodBoxController : NetworkBehaviour {
        
    public static void ShowAllWoodboxes()
    {
        var boxes = Resources.FindObjectsOfTypeAll<WoodBoxController>();

        boxes.ToList().ForEach(x => x.Show(true));
    }

    public Ability ability;

    public PickUpController SpawnPickUpAndDestroyServer()
    {
        PickUpController pickup = null;

        if (ability != null)
        {            
            pickup = PickUpController.InstantiateAndSpawnServer(ability, transform.position);             
        }

        //Utils.DestroyServer(gameObject);                

        PlayClipMessage.SendToAll(SoundEnum.WoodBoxCrack, transform.position, 5);

        RpcHide();

        return pickup;
    }

    [ClientRpc]
    private void RpcHide()
    {
        Show(false);
    }

    private void Show(bool value)
    {
        gameObject.SetActive(value);
    }
}
