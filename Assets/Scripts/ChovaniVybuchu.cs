using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChovaniVybuchu : MonoBehaviour
{

    public GameObject[] Predmety;

    public float PocetVterin;

    void Start()
    {
        Invoke("odstranitEfekt", PocetVterin);
    }

    private void odstranitEfekt()
    {
        Destroy(this.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Prekazka"))
        {
            Instantiate(Predmety[Random.Range(0, Predmety.Length)], new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z), this.transform.rotation);
            Destroy(other.gameObject);
        }
    }
}
