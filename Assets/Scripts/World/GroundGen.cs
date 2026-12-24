using UnityEngine;

public class GroundGen : MonoBehaviour
{
    public GameObject groundPrefab;
    public int size = 50;

    void Start()
    {
        for (int x = -size / 2; x < size / 2; x++)
        {
            for (int z = -size / 2; z < size / 2; z++)
            {
                Instantiate(
                    groundPrefab,
                    new Vector3(x, -1, z),
                    Quaternion.identity,
                    transform
                );
            }
        }
    }
}