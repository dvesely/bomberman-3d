using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GenerateFloors : MonoBehaviour
{
    static readonly string PREFAB_NAME = "Prostredi/Podlaha";

    //public int X = 10;
    //public int Z = 10;

    private void Awake()
    {        
        var collider = GetComponent<BoxCollider>();
        collider.enabled = false;
        var position = transform.position + Vector3.up * (transform.localScale.y/2);

        Generate(position, transform.rotation, transform.localScale.x, transform.localScale.z, transform);

        GetComponent<Renderer>().enabled = false;
    }

    private void Generate(Vector3 center, Quaternion rotation, float xSize, float zSize, Transform parent)
    {
        if (xSize <= 0 || zSize <= 0)
            throw new ArgumentException("XCount a ZCount musi byt vetsi nez nula.");

        var prefab = Prefab.Load<FloorController>(PREFAB_NAME);

        var halfX = (int) Math.Ceiling(prefab.transform.localScale.x * xSize / 2);
        int halfZ = (int)Math.Ceiling(prefab.transform.localScale.z * zSize / 2);

        for (int x = -halfX; x < halfX; x++)
        {
            for (int z = -halfZ; z < halfZ; z++)
            {
                var size = prefab.transform.localScale;
                var delta = Vector3.right * x * size.x + Vector3.forward * z * size.z;

                var newFloor = Instantiate(prefab, center + delta, rotation);
                newFloor.transform.parent = parent;
            }
        }

    }
}