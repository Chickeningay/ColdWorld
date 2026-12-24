using UnityEngine;

public class LightScript : MonoBehaviour
{
    public Builder builder;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        bool powered = GetComponent<PowerConnector>().generator != null;
        var mat = GetComponent<Renderer>().material;
        if (powered) mat.EnableKeyword("_EMISSION");
        else         mat.DisableKeyword("_EMISSION");
    }
}
