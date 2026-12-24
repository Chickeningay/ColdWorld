using UnityEngine;

public class WireDraw : MonoBehaviour
{
    public GameObject point1;
    public GameObject point2;
    public float wireRange = 20f; // max distance between generator and light, in blocks

    private Material lineMaterial; // shared by all wires and outlines
    private SelectionOutline selectedOutline;
    private SelectionOutline hoverOutline;

    void Awake()
    {
        lineMaterial = new Material(Shader.Find("Sprites/Default"));
        selectedOutline = SelectionOutline.Create("Selected Outline", lineMaterial);
        hoverOutline = SelectionOutline.Create("Hover Outline", lineMaterial);
    }

    // First click picks a block, second click wires it to another one.
    public void PlacePoint(GameObject point)
    {
        if (point1 == null)
        {
            if (CanStart(point)) point1 = point;
            return;
        }

        point2 = point;

        if (CanConnect(point1, point2))
            CreateWire();
        else
            Debug.Log("Wire must be established between a source and an unwired drain in range");

        point1 = null;
        point2 = null;
    }

    public void CancelSelection()
    {
        point1 = null;
    }
    // Green = already picked. Blue = the block we look at can be clicked, red = it can't.
    public void ShowSelection(GameObject lookedAt)
    {
        if (point1 != null) selectedOutline.Show(point1, Color.green);
        else                selectedOutline.Hide();

        // No hover box on the ground, the sky, or the block that's already green
        if (lookedAt == null || lookedAt == point1 || !lookedAt.TryGetComponent(out BlockType _))
        {
            hoverOutline.Hide();
            return;
        }

        bool valid = point1 == null ? CanStart(lookedAt) : CanConnect(point1, lookedAt);
        hoverOutline.Show(lookedAt, valid ? Color.blue : Color.red);
    }

    public void HideSelection()
    {
        selectedOutline.Hide();
        hoverOutline.Hide();
    }

    private bool CanStart(GameObject block)
    {
        return IsGenerator(block) || IsUnwiredLight(block);
    }

    private bool CanConnect(GameObject a, GameObject b)
    {
        if (Vector3.Distance(a.transform.position, b.transform.position) > wireRange)
            return false;

        return (IsGenerator(a) && IsUnwiredLight(b)) ||
               (IsGenerator(b) && IsUnwiredLight(a));
    }

    private bool IsGenerator(GameObject block)
    {
        return block.GetComponent<BlockType>().type == Type.Generator;
    }

    private bool IsUnwiredLight(GameObject block)
    {
        return block.GetComponent<BlockType>().type == Type.Light &&
               block.GetComponent<PowerConnector>().Wire == null;
    }

    private void CreateWire()
    {
        GameObject Generator = IsGenerator(point1) ? point1 : point2;
        GameObject Light = IsGenerator(point1) ? point2 : point1;

        GameObject lineObj = new GameObject("Wire");
        LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
        lineRenderer.sharedMaterial = lineMaterial;

        lineRenderer.startColor = Color.brown;
        lineRenderer.endColor = Color.brown;

        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, point1.transform.position);
        lineRenderer.SetPosition(1, point2.transform.position);

        Generator.GetComponent<GeneratorScript>().connectedBlocks.Add(Light);

        PowerConnector connector = Light.GetComponent<PowerConnector>();
        connector.generator = Generator;
        connector.Wire = lineObj;
        Light.GetComponent<LightScript>().Refresh(); // power changed, so update the glow
    }
}
