using UnityEngine;
using System.Collections;
using System;

public class TestController : MonoBehaviour {
    
	// Use this for initialization
	void Start () {
        //var client = NetworkManager.Singleton.StartHost();

        //if (client == null)
        //    Game.JoinGame("127.0.0.1");
        //StartCoroutine(StartGivingAbiility());
    }

    private void OnGUI()
    {
        var p = GamePlayer.Local;

        if (p == null) return;
        GUI.Label(new Rect(20, 250, 100, 20), p._speedServer.ToString());
    }
}
