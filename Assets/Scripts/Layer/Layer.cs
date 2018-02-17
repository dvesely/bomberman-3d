using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public enum LayerEnum { LocalPlayer, RemotePlayer, Default, Wall }

public class Layer
{
    public static int GetLayer(LayerEnum layer)
    {        
        return LayerMask.NameToLayer(layer.ToString());
    }

    public static int OnlyLayer(LayerEnum layer)
    {
        return 1 << GetLayer(layer);
    }

    public static int ExcludeLayer(LayerEnum layer)
    {
        return ~OnlyLayer(layer);
    }

    public static int GetMask(params LayerEnum[] layers)
    {
        return LayerMask.GetMask(layers.Select( x => x.ToString()).ToArray());
    }

    public static void SetLayerRecursively(GameObject go, LayerEnum layer)
    {
        if (go == null) return;
        Debug.Log(go.layer);
        go.layer = GetLayer(layer);
        Debug.Log(go.layer);
        foreach (Transform child in go.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }
}
