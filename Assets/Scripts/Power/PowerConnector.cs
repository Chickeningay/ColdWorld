using UnityEngine;

public class PowerConnector : MonoBehaviour
{
    public GameObject generator;
    public GameObject Wire;

    private void OnDestroy()
    {
        if (Wire != null)
            Destroy(Wire);

        if (generator != null)
            generator.GetComponent<GeneratorScript>().connectedBlocks.Remove(gameObject);
    }
}
