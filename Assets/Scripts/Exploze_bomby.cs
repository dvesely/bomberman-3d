using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exploze_bomby : MonoBehaviour
{

    public AudioSource ZdrojZvuku;
    public AudioClip Zvukodpocitavani;
    public GameObject EfektVybuchu;
    public GameObject EfektKoure;

    // Use this for initialization
    void Start()
    {
        ZdrojZvuku.clip = Zvukodpocitavani;        
        //ZdrojZvuku.Play();

        ZdrojZvuku.loop = true;
        this.Invoke("Vybuch", Zvukodpocitavani.length);
    }

    public void Vybuch()
    {
        Instantiate(EfektKoure, new Vector3(this.transform.position.x, this.transform.position.y + 0.5f, this.transform.position.z), Quaternion.identity);

        Instantiate(EfektVybuchu, new Vector3(this.transform.position.x, this.transform.position.y + 0.5f, this.transform.position.z), Quaternion.identity);
        Instantiate(EfektVybuchu, new Vector3(this.transform.position.x+1, this.transform.position.y + 0.5f, this.transform.position.z), Quaternion.identity);
        Instantiate(EfektVybuchu, new Vector3(this.transform.position.x-1, this.transform.position.y + 0.5f, this.transform.position.z), Quaternion.identity);
        Instantiate(EfektVybuchu, new Vector3(this.transform.position.x, this.transform.position.y + 0.5f, this.transform.position.z+1), Quaternion.identity);
        Instantiate(EfektVybuchu, new Vector3(this.transform.position.x, this.transform.position.y + 0.5f, this.transform.position.z-1), Quaternion.identity);

        Destroy(this.gameObject);
    }

}
