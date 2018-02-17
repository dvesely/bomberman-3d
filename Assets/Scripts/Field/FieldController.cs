using UnityEngine;

public class FieldController : MonoBehaviour
{
    private static readonly string PREFAB_PATH = "Field";    
    
    private Renderer rend;
    private bool active;    
    private Color defaultColor;
    private uint bombRange;

    public static void CreateFields(int rows, int columns)
    {   
        Transform parent = new GameObject().transform;
        GameObject prefab = Prefab.Load(PREFAB_PATH);

        parent.name = "Fields";
        for (int i = -rows / 2; i < rows / 2; i++)
        {
            Transform row = new GameObject().transform;
            row.name = "Row";
            row.parent = parent;
            for (int j = -columns / 2; j < columns / 2; j++)
            {
                GameObject child = Instantiate(prefab, new Vector3(i, 0, j), Quaternion.identity) as GameObject;
                child.transform.parent = row;                
            }
        }
    }

    public static bool setActiveAtPosition(Vector3 position, bool active)
    {
        GameObject go = Utils.FindGameObjectWithTagInRadius(position, TagEnum.Ground, 0.0f);
        if (go != null)
        {
            go.GetComponent<FieldController>().setActive(active);
            return true;
        }
        return false;
    }

    void Start()
    {
        rend = GetComponent<Renderer>();
        defaultColor = rend.material.color;
    }

    public bool IsFree()
    {
        return Utils.FindGameObjectWithTagInRadius(transform.position, TagEnum.Bomb, 0.0f)
            == null;
    }
    
    public void showRangeOfBomb(uint range, bool show)
    {   
        SetRadiusActive(range, show);
        bombRange = range;
    }

    public void hideRangeOfBomb()
    {
        SetRadiusActive(bombRange, false);
        bombRange = 0;
    }

    private void SetRadiusActive(uint bombRange, bool active)
    {
        setActiveAtPosition(transform.position, active);
        for (int i = 1; i <= bombRange; i++)
        {
            setActiveAtPosition(transform.position + Vector3.forward * i, active);//forward
            setActiveAtPosition(transform.position + Vector3.back * i, active);//back
            setActiveAtPosition(transform.position + Vector3.left * i, active);//left
            setActiveAtPosition(transform.position + Vector3.right * i, active);//right
        }
    }

    public bool isActive()
    {
        return active;
    }

    public void setActive(bool active)
    {
        this.active = active;
        if (active)
        {
            rend.material.SetColor("_Color", Color.red);
        }
        else
        {
            rend.material.SetColor("_Color", defaultColor);
        }
    }
}