using UnityEngine;
using UnityEngine.Networking;
public class NetworkPlayer
{
    public static int id = 0;

    public NetworkClient Client { get; private set; }
    public string Name { get; set; }

    public NetworkPlayer(NetworkClient client)
    {
        Client = client;
        Name = "Player "+ ++id;
    }

    public override bool Equals(object obj)
    {
        var item = obj as NetworkClient;

        if (item == null)
            return false;

        return Client.Equals(item);
    }

    public override int GetHashCode()
    {
        return Client.GetHashCode();
    }
}

