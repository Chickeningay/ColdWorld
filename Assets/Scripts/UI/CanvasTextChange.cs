using UnityEngine;

public class CanvasTextChange : MonoBehaviour
{
    public GameObject BlockReserveObj;
    private int blockReserveLast;
    public TMPro.TextMeshProUGUI BlockText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (blockReserveLast != BlockReserveObj.GetComponent<Builder>().BlockReserve)
        {
            BlockText.text = BlockReserveObj.GetComponent<Builder>().BlockReserve.ToString();
            blockReserveLast = BlockReserveObj.GetComponent<Builder>().BlockReserve;
        }
    }
}
