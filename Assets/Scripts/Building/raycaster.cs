using UnityEngine;

public class VecObj
{
    
    public RaycastHit position { get; set; }
    public GameObject gameObject { get; set; }
}
public class raycaster : MonoBehaviour
{
    public VecObj rayHitPos = new VecObj();
    public VecObj removeHitPos = new VecObj();
    LayerMask layerMask;
    LayerMask removeMask;
    public GameObject  hollowObject;
    void Start()
    {
        layerMask = LayerMask.GetMask("Ground","Removable");
        removeMask = LayerMask.GetMask("Removable");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, 100f,
                layerMask))
        {
            DisableSet(hit,true,rayHitPos);
        }
        else
        {
            DisableSet(hit,false,rayHitPos);
        }
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, 100f,
                removeMask))
        {
            DisableSet(hit,true,removeHitPos);

        }     
        else
        {
            DisableSet(hit,false,removeHitPos);
        }
    }

    private void DisableSet(RaycastHit hit,bool set,VecObj obj)
    {
        if (set)
        {
            obj.position = hit;
            obj.gameObject = hit.transform.gameObject;
        }
        else
        {
            obj.position = default;
            obj.gameObject = null;
        }
    }
}
