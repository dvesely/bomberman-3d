using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
public class CharacterMovement : MonoBehaviour {

    private CapsuleCollider collider;


    private void Awake()
    {
        collider = GetComponent<CapsuleCollider>();
    }

    // Use this for initialization
    void Start () {
        var pos = transform.position;
        transform.position = new Vector3(pos.x, 0.0f, pos.z);
	}

    public void Move(Vector3 direction)
    {
        var newPosition = transform.position + direction;

        print(collider.center);

        //var pos1 = new Vector3(newPosition.x + collider.center, collider.center, newPosition.z);
        //var pos2 = new Vector3(pos1.x, pos1.y, pos1.z);

        //Physics.OverlapCapsule(newPosition, )

        transform.position = newPosition;
    }
}
