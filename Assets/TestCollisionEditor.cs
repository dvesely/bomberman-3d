using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(BoxCollider))]
class TestCollisionEditor : MonoBehaviour
{
    BoxCollider collider;
    Material material;

    private void OnEnable()
    {
        collider = GetComponent<BoxCollider>();
        material = GetComponent<Renderer>().sharedMaterial;
    }

    private void Update()
    {
        Debug.DrawRay(transform.position, transform.forward);
    }
}