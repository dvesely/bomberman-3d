using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OvladaniAnimaci : MonoBehaviour {

    public Animator AnimatorHrace;
    private delegate void ovladani();
    private ovladani delegatOvladani;

    // Use this for initialization
    void Start () {
	}

    // Update is called once per frame
    void Update()
    {
        chuze();
        otaceni();
        smrt();
        
        float z = Input.GetAxis("Vertical") * Time.deltaTime * 0.8f;
        transform.Translate(0, 0, z);
    }

    void chuze()
    {

        if (Input.GetKeyDown("w"))
        {
            AnimatorHrace.SetTrigger("Chuze");
            AnimatorHrace.SetFloat("Rychlost", 2);
            
        }
        else if (Input.GetKeyUp("w"))
        {
            AnimatorHrace.SetTrigger("Postoje");
        }

        if (Input.GetKeyDown("s"))
        {
            AnimatorHrace.SetTrigger("Chuze");
            AnimatorHrace.SetFloat("Rychlost", -2);
        }
        else if (Input.GetKeyUp("s"))
        {
            AnimatorHrace.SetTrigger("Postoje");
        }

        if (Input.GetKeyDown("s"))
        {
            AnimatorHrace.SetTrigger("Chuze");
            AnimatorHrace.SetFloat("Rychlost", -2);
        }
        else if (Input.GetKeyUp("s"))
        {
            AnimatorHrace.SetTrigger("Postoje");
        }

    }

    void otaceni()
    {

        if (Input.GetKey(KeyCode.A))
        {
            this.transform.Rotate(-Vector3.up * 150 * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.D))
            this.transform.Rotate(Vector3.up * 150 * Time.deltaTime);

    }

    void smrt()
    {

        if (Input.GetKeyDown("q"))
        {
            AnimatorHrace.SetTrigger("Smrt");
        }

    }
}
