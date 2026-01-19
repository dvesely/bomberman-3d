using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class SetParentMessage : MessageBase
{

    public static void SendToAll(GameObject gameObject, GameObject parent)
    {
        NetworkServer.SendToAll(Message.SetParent, new SetParentMessage(gameObject, parent));
    }

    public static void Handler(NetworkMessage netMsg)
    {        
        try
        {
            SetParentMessage msg = netMsg.ReadMessage<SetParentMessage>();
            var child = Utils.FindGameObjectOnClientByNetId(msg.netId).transform;
            var parent = Utils.FindGameObjectOnClientByNetId(msg.parentNetId).transform;

            Utils.SetParent(child, parent);
        }catch (MissingReferenceException){}
    }

    public NetworkInstanceId netId;
    public NetworkInstanceId parentNetId;

    public SetParentMessage(){}

    public SetParentMessage(GameObject gameObject, GameObject parent)
    {
        netId = GetNetId(gameObject);
        parentNetId = GetNetId(parent);
    }

    private static NetworkInstanceId GetNetId(GameObject obj)
    {
        var netIdentity = obj.GetComponent<NetworkIdentity>();

        if (netIdentity == null) throw new ArgumentNullException("Objekt neobsahuje componentu NetworkIdentity.");

        return netIdentity.netId;
    }
}