using System.Collections.Generic;
using UnityEngine;

public class GeneratorScript : MonoBehaviour
{
    private Builder builder;
    BaseManager  baseManager;
    public HashSet<Vector3Int> enclosed = new HashSet<Vector3Int>();
    public List<GameObject> connectedBlocks = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseManager = BaseManager.Instance;
        Refresh();
    }

    public void Refresh()
    {
        BFS bfs = GetComponent<BFS>();
        builder = bfs.builder;
        Vector3Int start = Vector3Int.RoundToInt(transform.position);
        bool isEnclosed = false;
        enclosed = bfs.ExploreSpace(start, 20,out isEnclosed);
        if (!isEnclosed)
        {
            enclosed.Clear();
            builder.placedGenerators.Remove(gameObject);
            builder.placedLights.RemoveAll(light => light == null);

            foreach (var light in builder.placedLights)
            {
                light.GetComponent<LightScript>().Refresh();
            }
            baseManager.Unregister(this);
            Destroy(gameObject);
        }
        else
        {
        baseManager.Register(this);
            
        }
    }

    void OnDestroy()
    {
        if (BaseManager.Instance != null) BaseManager.Instance.Unregister(this);
        DisconnectAll();
    }

    // Cuts every wire from this generator and turns its devices off.
    public void DisconnectAll()
    {
        foreach (GameObject device in connectedBlocks)
        {
            if (device == null) continue; // device was already destroyed

            PowerConnector connector = device.GetComponent<PowerConnector>();
            if (connector.Wire != null) Destroy(connector.Wire);
            connector.Wire = null;
            connector.generator = null;

            if (device.TryGetComponent(out LightScript light)) light.Refresh();
        }
        connectedBlocks.Clear();
    }

    // Debug: select the generator in the Scene view (during Play mode) to see its base cells.
    void OnDrawGizmosSelected()
    {
        if (enclosed == null) return;

        Gizmos.color = new Color(0f, 1f, 0.4f, 0.25f);
        foreach (Vector3Int cell in enclosed)
            Gizmos.DrawCube(cell, Vector3.one * 0.9f);

        Gizmos.color = new Color(0f, 1f, 0.4f, 0.8f);
        foreach (Vector3Int cell in enclosed)
            Gizmos.DrawWireCube(cell, Vector3.one * 0.9f);
    }

}
