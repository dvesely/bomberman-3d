using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class PlayClipMessage : MessageBase
{
    public static void SendToAll(string soundPath, Vector3 position)
    {
        NetworkServer.SendToAll(Message.PlayClip, new PlayClipMessage(soundPath, position));
    }

    public static void Handler(NetworkMessage netMsg)
    {
        PlayClipMessage msg = netMsg.ReadMessage<PlayClipMessage>();

        AudioSource.PlayClipAtPoint(Utils.Load<AudioClip>("Sound/"+msg.path), msg.position);
    }

    public Vector3 position;
    public string path;

    public PlayClipMessage() { }

    public PlayClipMessage(string path, Vector3 position)
    {
        this.position = position;
        this.path = path;
    }
}
