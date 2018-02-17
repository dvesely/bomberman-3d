using UnityEngine;

class RadiusController : MonoBehaviour
{

    public uint range = 10;

    private void Awake()
    {
        //GeneratePlanes(range);
    }

    public void Init()
    {
        
    }

    public void GeneratePlanes(uint range)
    {
        var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);

        plane.transform.localScale = new Vector3(.1f, .1f, .1f);

        var position = transform.position;
                
        float y = 0.1f;

        for (int i = 0; i < range; i++)
        {
            //top
            Instantiate(plane, new Vector3(position.x, position.y, position.z+i), transform.rotation, transform);
            //right
            Instantiate(plane, new Vector3(position.x+i, position.y, position.z), transform.rotation, transform);
            //bottom
            Instantiate(plane, new Vector3(position.x-i, position.y, position.z), transform.rotation, transform);
            //left
            Instantiate(plane, new Vector3(position.x, position.y, position.z - i), transform.rotation, transform);
        }
    }
}
