using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class PlayClipMessage : MessageBase
{
    
    public static void SendToPlayer(GamePlayer player, SoundEnum sound, Vector3 position)
    {
        NetworkServer.SendToClientOfPlayer(player.gameObject, Message.PlayClip, new PlayClipMessage(sound, position, 0));
    }

    public static void SendToAll(SoundEnum sound, Vector3 position)
    {
        SendToAll(sound, position, 0);
    }

    public static void SendToAll(SoundEnum sound, Vector3 position, float maxDistance)
    {
        NetworkServer.SendToAll(Message.PlayClip, new PlayClipMessage(sound, position, maxDistance));
    }

    //private static void SendToAll(string soundPath, Vector3 position)
    //{
    //    NetworkServer.SendToAll(Message.PlayClip, new PlayClipMessage(soundPath, position, 0));
    //}

    //private static void SendToAll(string soundPath, Vector3 position, float maxDistance)
    //{
    //    NetworkServer.SendToAll(Message.PlayClip, new PlayClipMessage(soundPath, position, maxDistance));
    //}

    public static void Handler(NetworkMessage netMsg)
    {
        PlayClipMessage msg = netMsg.ReadMessage<PlayClipMessage>();

        AudioSource.PlayClipAtPoint(Sound.Load(msg.path), msg.position);
    }

    public Vector3 position;
    public string path;
    public float maxDistance;

    public PlayClipMessage() { }

    public PlayClipMessage(SoundEnum sound, Vector3 position, float maxDistance)
    {
        this.position = position;
        this.path = sound.ToString();
        this.maxDistance = maxDistance;
    }
}
