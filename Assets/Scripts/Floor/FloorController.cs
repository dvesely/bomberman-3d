using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class FloorController : MonoBehaviour
{
    static readonly Color ACTIVE = Color.red;
    static readonly Color INACTIVE = Color.white;

    private bool isHighlighted = false;

    private void Awake()
    {
        Layer.SetLayer(gameObject, LayerEnum.Ground);
    }

    public void SetHighlight(bool active)
    {
        if (isHighlighted == active) return;

        isHighlighted = active;

        SetColorOnAllChilds(transform, active ? ACTIVE : INACTIVE);
    }

    public bool IsFree()
    {
        var height = .5f;
        var pos = new Vector3(transform.position.x, transform.position.y + height / 2, transform.position.z);
        var size = new Vector3(transform.localScale.x, height, transform.localScale.z);

        var colls = Physics.OverlapBox(pos, size / 2, transform.rotation, Layer.GetMaskExclude(LayerEnum.Wall, LayerEnum.Ground));

#if DEBUG
        // print("FloorController Colliders: " + Tag.GetTags(colls));
        //Utils.DebugPrintValues(colls, x => Layer.GetLayerName(x.gameObject));
#endif

        return colls.Count() == 0;
    }

    private void SetColorOnAllChilds(Transform parent, Color color)
    {
        if (parent == null) return;

        foreach (Transform child in parent)
        {
            SetColorOnAllChilds(child, color);
        }

        var renderer = parent.gameObject.GetComponent<Renderer>();

        if (renderer)
            renderer.material.color = color;
    }
}