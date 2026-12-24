using UnityEngine;

// A colored box outline that can be shown around any block.
public class SelectionOutline : MonoBehaviour
{
    private const float LineWidth = 0.04f;
    private const float Padding = 0.05f; // keeps the lines slightly outside the block's faces

    private readonly LineRenderer[] edges = new LineRenderer[12];

    public static SelectionOutline Create(string name, Material material)
    {
        SelectionOutline outline = new GameObject(name).AddComponent<SelectionOutline>();

        for (int i = 0; i < outline.edges.Length; i++)
        {
            GameObject edgeObj = new GameObject("Edge");
            edgeObj.transform.SetParent(outline.transform);

            LineRenderer edge = edgeObj.AddComponent<LineRenderer>();
            edge.sharedMaterial = material;
            edge.startWidth = LineWidth;
            edge.endWidth = LineWidth;
            edge.positionCount = 2;
            edge.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            outline.edges[i] = edge;
        }

        outline.Hide();
        return outline;
    }

    public void Show(GameObject target, Color color)
    {
        Bounds box = target.GetComponentInChildren<Collider>().bounds;
        box.Expand(Padding);

        // Corners are numbered 0-7, one bit per axis. Two corners share an edge when they differ in one bit.
        int edge = 0;
        for (int corner = 0; corner < 8; corner++)
        {
            for (int axis = 1; axis <= 4; axis *= 2)
            {
                if ((corner & axis) != 0) continue; // this edge was drawn from its other end

                edges[edge].SetPosition(0, Corner(box, corner));
                edges[edge].SetPosition(1, Corner(box, corner | axis));
                edges[edge].startColor = color;
                edges[edge].endColor = color;
                edge++;
            }
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private static Vector3 Corner(Bounds box, int corner)
    {
        return new Vector3(
            (corner & 1) == 0 ? box.min.x : box.max.x,
            (corner & 2) == 0 ? box.min.y : box.max.y,
            (corner & 4) == 0 ? box.min.z : box.max.z);
    }
}
