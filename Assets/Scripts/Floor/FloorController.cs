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
    
    public void SetHighlight(bool active)
    {
        if (isHighlighted == active) return;

        isHighlighted = active;

        SetColorOnAllChilds(transform, active ? ACTIVE : INACTIVE);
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