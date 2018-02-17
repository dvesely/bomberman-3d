using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class PlayClipMessage : MessageBase
{
    
    public static void SendToAll(SoundEnum sound, Vector3 position)
    {
        SendToAll(sound.ToString(), position);
    }

    public static void SendToAll(SoundEnum sound, Vector3 position, float maxDistance)
    {
        SendToAll(sound.ToString(), position, maxDistance);
    }

    private static void SendToAll(string soundPath, Vector3 position)
    {
        NetworkServer.SendToAll(Message.PlayClip, new PlayClipMessage(soundPath, position, 0));
    }

    private static void SendToAll(string soundPath, Vector3 position, float maxDistance)
    {
        NetworkServer.SendToAll(Message.PlayClip, new PlayClipMessage(soundPath, position, maxDistance));
    }

    public static void Handler(NetworkMessage netMsg)
    {
        PlayClipMessage msg = netMsg.ReadMessage<PlayClipMessage>();

        AudioSource.PlayClipAtPoint(Sound.Load(msg.path), msg.position);
    }

    public Vector3 position;
    public string path;
    public float maxDistance;

    public PlayClipMessage() { }

    public PlayClipMessage(string path, Vector3 position, float maxDistance)
    {
        this.position = position;
        this.path = path;
        this.maxDistance = maxDistance;
    }
}
