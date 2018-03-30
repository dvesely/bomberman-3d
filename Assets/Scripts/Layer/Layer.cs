using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public enum LayerEnum { LocalPlayer, RemotePlayer, SpectatorPlayer, Default, Wall, Ground }

public class Layer
{
    public const int EVERYTHING_LAYER_MASK = -1;

    public static string GetLayerName(GameObject go)
    {
        return LayerMask.LayerToName(go.layer);
    }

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

    public static int GetMaskExclude(params LayerEnum[] layers)
    {
        return ~GetMask(layers);
    }

    public static void SetLayer(GameObject go, LayerEnum layer)
    {
        go.layer = GetLayer(layer);
    }

    public static void SetLayerRecursively(GameObject go, LayerEnum layer)
    {
        if (go == null) return;

        SetLayer(go, layer);
        
        foreach (Transform child in go.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }
}
