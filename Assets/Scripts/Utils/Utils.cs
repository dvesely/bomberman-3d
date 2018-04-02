using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Linq;
using System.Collections;

public static class Utils
{
    public static void CreateSingleton<T>(ref T privateSingleton, T thatObject, bool dontDestroyOnLoad = false)
    {
        if (privateSingleton == null)
        {
            privateSingleton = thatObject;

            if (dontDestroyOnLoad && privateSingleton is MonoBehaviour)
            {
                Object.DontDestroyOnLoad(privateSingleton as MonoBehaviour);
            }
        }
        else if (!EqualityComparer<T>.Default.Equals(privateSingleton, thatObject))
        {
            if (thatObject is MonoBehaviour)
                Object.Destroy((thatObject as MonoBehaviour).gameObject);
        }
    }

    public static void ButtonText(Button btn, string text)
    {
        btn.transform.FindChild("Text").GetComponent<Text>().text = text;
    }

    public static GameObject[] FindGameObjectsWithTag(TagEnum tag)
    {
        return GameObject.FindGameObjectsWithTag(tag.ToString());
    }

    public static T[] FindObjectsWithTag<T>(TagEnum tag)
    {
        return FindGameObjectsWithTag(TagEnum.Spawn)
            .Select(x => x.GetComponent<T>())
            .OfType<T>()
            .ToArray();
    }

    public static GameObject FindGameObjectWithTagInRadius(Vector3 position, TagEnum tag, float radius)
    {
        Collider[] cols = Physics.OverlapSphere(position, radius);
        foreach (Collider col in cols)
        {
            if (CompareTag(col, tag))
                return col.gameObject;
        }
        return null;
    }

    public static void ToggleActive(GameObject go)
    {
        go.SetActive(go.activeSelf);
    }

    public static void SetActive(GameObject go, bool active)
    {
        go.SetActive(active);
    }

    public static void SetActive<T>(T mb, bool active) where T : Behaviour
    {
        SetActive(mb.gameObject, active);
        //mb.gameObject.SetActive(active);
    }

    public static void SetParent(Transform child, Transform parent)
    {
        child.transform.SetParent(parent);
    }

    public static void SetParentInCanvas(Transform child, Transform parent)
    {
        SetParent(child, parent, false);
    }

    public static void SetParent(Transform child, Transform parent, bool worldPositionStays)
    {
        child.transform.SetParent(parent, worldPositionStays);
    }

    public static void DestroyAllChildren(GameObject parent)
    {
        Transform tran = parent.transform;
        for (int i = tran.childCount - 1; i >= 0; i--)
        {
            GameObject.Destroy(tran.GetChild(i).gameObject);
        }
    }

    public static T Load<T>(string path) where T : Object
    {
        return Load<T>(path, false);
    }

    public static T Load<T>(string path, bool exceptionIfNotFound) where T : Object
    {
        var load = Resources.Load<T>(path);
        if (exceptionIfNotFound && load == null)
            throw new System.ArgumentException("Asset '" + path + "' nebyl nalezen.");

        return load;
    }

    public static Sprite LoadImage(string path)
    {
        return Load<Sprite>("images/" + path, false);
    }

    public static Sprite LoadBombIcon(string name)
    {
        return LoadImage("BombIcons/" + name);
    }

    public static T FindComponentByName<T>(string name)
    {
        var go = GameObject.Find(name);

        if (go == null)
            throw new System.ArgumentException(System.String.Format("GameObject with name '{0}' was not found."));

        return go.GetComponent<T>();
    }

    public static GameObject FindGameObjectOnServerByNetId(NetworkInstanceId netId)
    {
        return FindGameObjectOnServerByNetId(netId, true);
    }

    public static GameObject FindGameObjectOnServerByNetId(NetworkInstanceId netId, bool throwException)
    {
        var go = NetworkServer.FindLocalObject(netId);

        if (throwException && go == null)
            throw new MissingReferenceException(string.Format("Object s netId '{0}' nebyl nalezen. (Server)", netId.Value));

        return go;
    }

    public static T FindComponentOnServerByNetId<T>(NetworkInstanceId netId)
    {
        return FindGameObjectOnServerByNetId(netId, true).GetComponent<T>();
    }

    public static T FindComponentOnServerByNetId<T>(NetworkInstanceId netId, T defaultValue)
    {
        var go = FindGameObjectOnServerByNetId(netId, false);

        if (go == null)
            return defaultValue;

        return go.GetComponent<T>();
    }

    public static GameObject FindGameObjectOnClientByNetId(NetworkInstanceId netId)
    {
        return FindGameObjectOnClientByNetId(netId, true);
    }

    public static GameObject FindGameObjectOnClientByNetId(NetworkInstanceId netId, bool throwException)
    {
        var go = ClientScene.FindLocalObject(netId);

        if (throwException && go == null)
            throw new MissingReferenceException(string.Format("Object s netId '{0}' nebyl nalezen. (Client)", netId.Value));

        return go;
    }

    public static T FindComponentOnClientByNetId<T>(NetworkInstanceId netId)
    {
        return FindGameObjectOnClientByNetId(netId, true).GetComponent<T>();
    }

    private static T FindComponentOnClientByNetId<T>(NetworkInstanceId netId, T defaultValue)
    {
        var go = FindGameObjectOnClientByNetId(netId, false);

        if (go == null)
            return defaultValue;

        return go.GetComponent<T>();
    }

    public static bool StableSortChildren<T, TResult>(Transform parent, System.Func<T, TResult> keySelector) where T : Behaviour
    {
        return StableSortChildren(parent, keySelector, null);
    }

    public static bool StableSortChildren<T, TResult>(Transform parent, System.Func<T, TResult> keySelector, System.Action<T, int> onSorting) where T : Behaviour
    {
        return StableSortChildren(parent, keySelector, false, onSorting);
    }

    public static bool StableSortChildren<T, TResult>(Transform parent, System.Func<T, TResult> keySelector, bool worldPositionStays, System.Action<T, int> onSorting) where T : Behaviour
    {
        if (parent.childCount <= 0) return false;

        var children = parent.GetComponentsInChildren<T>().ToList();

        var first = children[0];

        if (first != null && first.transform == parent)
        {
            children.Remove(first);
        }

        var sorted = children.OrderByDescending(keySelector);//sort

        if (sorted.SequenceEqual(children))
        {//poradi se nezmenilo
            return false;
        }

        var list = sorted.ToList();

        list.ForEach(child => SetParent(child.transform, null));//remove children from parent

        if (onSorting == null)
        {
            list.ForEach(child => SetParent(child.transform, parent));//add children to parent
        }
        else
        {
            int i = 0;
            list.ForEach(child => {
                SetParent(child.transform, parent);
                onSorting(child, i++);
            });//add children to parent
        }


        return true;
    }

    public static string ToTime(float timestamp)
    {
        float minutes = Mathf.Floor(timestamp / 60);
        float seconds = (timestamp % 60);

        return minutes.ToString("0") + ":" + seconds.ToString("00");
    }

    public static bool CollideWithTag(TagEnum tag, Vector3 position)
    {
        return CollideWithTag(tag, position, .0f);
    }

    public static bool CollideWithTag(TagEnum tag, Vector3 position, float radius)
    {
        Collider[] colls = Physics.OverlapSphere(position, radius);

        return colls.Any(x => CompareTag(x, tag));
    }

    public static bool CollideOnlyWithTag(TagEnum tag, Vector3 position, float radius, out Collider closestToPosition)
    {
        Collider[] colls = Physics.OverlapSphere(position, radius);
        var distance = float.MaxValue;
        var result = true;
        closestToPosition = null;

        foreach (var col in colls)
        {
            if (!CompareTag(col, tag))
            {
                result = false;
                break;
            }

            if (closestToPosition == null)
                closestToPosition = col;
            else if (Vector3.Distance(position, closestToPosition.transform.position) < distance)
                closestToPosition = col;
        }

        Debug.Log("Closest: " + closestToPosition + " ____ " + string.Join(", ", colls.Select(x => x.transform.position + " d=" + Vector3.Distance(position, x.transform.position)).ToArray()));

        return result;

    }

    //public static bool CollideWithTag(Tag tag, Vector3 position, BoxCollider boxCollider)
    //{
    //    return GetColliders(tag, position, boxCollider).Any(x => CompareTag(x, tag));
    //}

    //public static bool CollideOnlyWithTag(Tag tag, Vector3 position, BoxCollider boxCollider)
    //{           
    //    return !GetColliders(tag, position, boxCollider).Any(x => !CompareTag(x, tag));
    //}

    //private static Collider[] GetColliders(Tag tag, Vector3 position, BoxCollider boxCollider)
    //{
    //    Vector3 colliderSize = boxCollider.size;
    //    Vector3 halfColliderSize = new Vector3(colliderSize.x / 2, colliderSize.y / 2, colliderSize.z / 2);

    //    //Debug.LogFormat("HalfSize: {0}, RealPosition: {1}, PostionOfBomb: {2}, Center: {3}", halfColliderSize, position + boxCollider.center, position, boxCollider.center);

    //    return Physics.OverlapBox(position + boxCollider.center, halfColliderSize);
    //}

    public static bool CompareTag(Component go, params TagEnum[] tags)
    {
        foreach (var tag in tags)
        {
            if (CompareTag(go, tag))
                return true;
        }

        return false;
    }

    public static bool CompareTag(GameObject go, params TagEnum[] tags)
    {
        foreach (var tag in tags)
        {
            if (CompareTag(go, tag))
                return true;
        }

        return false;
    }

    public static bool CompareTag(GameObject go, TagEnum tag)
    {
        return go.CompareTag(tag.ToString());
    }

    public static bool CompareTag(Component component, TagEnum tag)
    {
        return CompareTag(component.gameObject, tag);
    }

    public static T Spawn<T>(T go) where T : NetworkBehaviour
    {
        go = Object.Instantiate(go);

        NetworkServer.Spawn(go.gameObject);

        return go;
    }

    public static bool SpawnWithAuthority(GameObject go, NetworkConnection conn)
    {
        if (conn == null)
        {
            return SpawnWithAuthority(go, GamePlayer.Local);
            //return true;
        }
        return NetworkServer.SpawnWithClientAuthority(go, conn);
    }

    public static bool SpawnWithAuthority(GameObject go, GamePlayer player)
    {
        return NetworkServer.SpawnWithClientAuthority(go, player.gameObject);
    }

    public static T Spawn<T>(T go, Vector3 position, Quaternion rotation) where T : NetworkBehaviour
    {
        go = Object.Instantiate(go, position, rotation) as T;

        //if (beforeSpawn != null) beforeSpawn.Invoke();

        NetworkServer.Spawn(go.gameObject);

        return go;
    }

    public static TEnum EnumValue<TEnum>(string name)
    {
        return (TEnum)System.Enum.Parse(typeof(TEnum), name);
    }

    public static TEnum[] EnumValues<TEnum>()
    {
        return System.Enum.GetValues(typeof(TEnum))
            .OfType<TEnum>().ToArray();
    }

    public static string[] EnumNames<TEnum>()
    {
        return System.Enum.GetNames(typeof(TEnum));
    }

    public static void DebugPrintValues<T>(T[] array, System.Func<T, string> fnc)
    {
        Debug.Log(string.Join(", ", array.Select(fnc).ToArray()));
    }

    public static bool DestroyServer(NetworkInstanceId netId)
    {
        var go = NetworkServer.FindLocalObject(netId);

        if (go == null) return false;

        NetworkServer.Destroy(go);

        return true;
    }

    public static void DestroyServer(GameObject go)
    {
        NetworkServer.Destroy(go);
    }

    public static string TimeToText(int seconds)
    {
        string text;
        int abs = Mathf.Abs(seconds);
        
        if (abs == 1)
            text = "sekundu";
        else if (abs > 1 && abs <= 4)
            text = "sekundy";
        else
            text = "sekund";

        return seconds + " " + text;
    }

    public static IEnumerator ActionEverySecondCoroutine(int seconds, System.Action<int> action)
    {
        return ActionEverySecondCoroutine(seconds, action, null);
    }

    public static IEnumerator ActionEverySecondCoroutine(int seconds, System.Action<int> action, System.Action done)
    {        
        if (action == null) yield return null;

        action(seconds);
        
        while (seconds > 0)
        {
            yield return new WaitForSeconds(1);

            seconds -= 1;
            action(seconds);
        }
        if (done != null) done();
    }

    public static IEnumerator ActionForCoroutine<T>(int seconds, System.Action<T> action, T param)
    {
        yield return new WaitForSeconds(seconds);
        if (action != null)
            action.Invoke(param);
    }

    public static IEnumerator ActionForCoroutine(int seconds, System.Action action)
    {
        yield return new WaitForSeconds(seconds);
        if (action != null)
            action.Invoke();
    }

    public static void DestroyServerFor(NetworkBehaviour go, float seconds)
    {
        go.StartCoroutine(DestroyServerCoroutine(go.gameObject, seconds));
    }

    private static IEnumerator DestroyServerCoroutine(GameObject go, float seconds)
    {
        yield return new WaitForSeconds(seconds);

        DestroyServer(go);
    }    
}