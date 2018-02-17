using UnityEngine;


public static class Prefab
{
    public static GameObject Load(string path)
    {
        return Load<GameObject>(path);
    }

    public static T Load<T>(string path) where T : Object
    {
        T go = Utils.Load<T>("prefabs/" + path);
        if (!go)
            Debug.LogError(string.Format("Prefab s cestou /Resources/Prefabs/{0} nebyl nalezen.", path));
        return go;
    }

    public static BombController InstantiateBomb(string bombName, Vector3 position, Quaternion rotation)
    {

        return Instantiate<BombController>("bomb/" + bombName, position, rotation);
    }
    public static GameObject Instantiate(string path, Vector3 position, Quaternion rotation)
    {
        var go = Load(path);        
        go.transform.position = position;
        go.transform.rotation = rotation;
        
        return Object.Instantiate(go);
    }
    public static T Instantiate<T>(string path, Vector3 position, Quaternion rotation) where T : Behaviour
    {
        var go = Load<T>(path);
        var behaviour = go as Behaviour;

        behaviour.transform.position = position;
        behaviour.transform.rotation = rotation;

        return Object.Instantiate<T>(go);
    }

    public static T Instantiate<T>(string path) where T : Object
    {
        var go = Load<T>(path);

        return Object.Instantiate<T>(go);
    }
}