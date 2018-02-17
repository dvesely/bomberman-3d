using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class PickUpBornEffect : MonoBehaviour
{
	public static PickUpBornEffect Instantiate(Vector3 position, Quaternion rotation)
    {
        return Prefab.Instantiate<PickUpBornEffect>("Effect/PickUpBorn", position, rotation);        
    }
}
