using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Instantiate_corridor : MonoBehaviour
{
    const float GROUND_COLLIDER_SIZE_Y = .5f;

    public GameObject TypChodbyZdi;
    public GameObject Podlaha;

    public GameObject ZarovkaSvitit;
    public GameObject ZarovkaZhasnout;

    public GameObject jiskry;

    public bool Svitit = false;
    public bool Jiskreni = false;
    

    // Use this for initialization
    void Awake()
    {
        //GameObject.FindGameObjectsWithTag(Tag.Wall.ToString()).ToList().ForEach(x => print(x.name));

        GameObject chodba = Instantiate(TypChodbyZdi, this.transform.position, this.transform.rotation) as GameObject;
        chodba.transform.parent = transform.parent;

        if (Utils.CompareTag(chodba, TagEnum.Wall))
        {
            Tag.SetTag(chodba.GetComponentInChildren<Collider>(), TagEnum.Wall);            
        }        

        if (Svitit)
        {
            GameObject svetlo_s = Instantiate(ZarovkaSvitit, new Vector3(this.transform.position.x, 1.13f, this.transform.position.z), this.transform.rotation) as GameObject;
            svetlo_s.transform.parent = chodba.transform;
        }
        else
        {
            GameObject svetlo_z = Instantiate(ZarovkaZhasnout, new Vector3(this.transform.position.x, 1.13f, this.transform.position.z), this.transform.rotation) as GameObject;
            svetlo_z.transform.parent = chodba.transform;
        }

        if (Jiskreni)
        {
            GameObject jiskry_instance = Instantiate(jiskry, new Vector3(this.transform.position.x, 1.13f, this.transform.position.z), this.transform.rotation) as GameObject;
            jiskry_instance.transform.Rotate(90, 0, 0);
            jiskry_instance.transform.parent = chodba.transform;
        }

        if (Podlaha != null)
        {
            GameObject podlaha_instance = Instantiate(Podlaha, this.transform.position, this.transform.rotation) as GameObject;
            podlaha_instance.transform.parent = chodba.transform;
        }

        AddComponentsToGroundTag(chodba.transform);

        Destroy(this.gameObject);
    }

    private void AddComponentsToGroundTag(Transform parent)
    {
        if (parent == null) return;
        
        foreach (Transform child in parent)
        {
            AddComponentsToGroundTag(child);
        }

        if (!Utils.CompareTag(parent, TagEnum.Ground)) return;

        parent.gameObject.AddComponent<FloorController>();
        
        var collider = parent.gameObject.AddComponent<BoxCollider>();

        collider.center = new Vector3(.0f, - GROUND_COLLIDER_SIZE_Y / 2, .0f);
        collider.size = new Vector3(parent.localScale.x, GROUND_COLLIDER_SIZE_Y, parent.localScale.z);
    }

    private void ActionOnChildrenRecurisve(Transform parent, Action<Transform> action)
    {
        if (parent == null) return;

        foreach (Transform child in parent)
        {
            ActionOnChildrenRecurisve(child, action);
        }
        action(parent);
    }

}
