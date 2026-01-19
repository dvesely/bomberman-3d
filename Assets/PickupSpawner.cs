using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System;
using System.Linq;

public class PickupSpawner : NetworkBehaviour {

    const int START_KEY = 2;

    static readonly PickUpEnum[] Pickups = Utils.EnumValues<PickUpEnum>();
    

    private void OnGUI()
    {
        //var center = new Vector2(Screen.width, Screen.height) / 2;
        var screenXCenter = Screen.width / 2;
        var width = 50;
        var startX = (int)(screenXCenter - width * Pickups.Length / 2);

        var style = new GUIStyle();
        style.alignment = TextAnchor.MiddleCenter;

        for (int i = 0; i < Pickups.Length; i++)
        {
            GUI.Label(new Rect(startX + width * i, 50, width, 50), Pickups[i].ToString()+"\n"+(i+START_KEY), style);
        }
    }

    private Rect RectPercent(int x, int y, int width, int height)
    {
        return RectPercentOnlyDimension(x / Screen.width, y / Screen.height, width, height);
    }

    private Rect RectPercentOnlyDimension(int x, int y, int widthPercent, int heightPercent)
    {
        return new Rect(x, y, widthPercent / Screen.width, heightPercent / Screen.height);
    }

    private void Update()
    {
        if (GamePlayer.Local == null) return;

        if (!isStarted && Game.LocalPlayer.isServer)
        {
            StartCoroutine(StartRad());
        }

        for (int i = 0; i < Pickups.Length; i++)
        {
            if (Input.GetKeyDown((i+START_KEY).ToString()))
            {
                GamePlayer.Local.CmdTakePickUp(Pickups[i]);
                //CmdGivePickUp(Pickups[i]);
            }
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
