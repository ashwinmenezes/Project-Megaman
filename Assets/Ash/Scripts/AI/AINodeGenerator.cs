using UnityEngine;
using Sebastian;

[ExecuteInEditMode]
public class AINodeGenerator : MonoBehaviour
{
    [TextArea]
    public string Description = "Make sure ALL obstacles have a minimum width and height of (SCALE) of 3.5 to spawn at least 1 Node Cube";

    public Transform LevelParent;
    public Transform Nodes;
    Transform GeneratedNodeParent;
    Transform MyNodeParent;

    public GameObject cubePrefab;

    private void Start()
    {
        if (!GeneratedNodeParent)
            GeneratedNodeParent = Nodes.GetChild(0);
        if (!MyNodeParent)
            MyNodeParent = Nodes.GetChild(1);
    }

    public void GenerateNodes()
    {
        Debug.Log("[NodeGenerator] Generating Nodes!");

        float dstBetweenNodes = 2f; // 0.25f
        foreach (Transform child in LevelParent)
        {
            // CALCULATE RAY SPACING

            // calculate bounds
            Bounds bounds = child.GetComponent<Collider2D>().bounds;
            bounds.Expand(.015f * -2);

            // get corners
            Vector2 bottomLeft = new Vector2(bounds.min.x, bounds.min.y);
            Vector2 bottomRight = new Vector2(bounds.max.x, bounds.min.y);
            Vector2 topLeft = new Vector2(bounds.min.x, bounds.max.y);
            Vector2 topRight = new Vector2(bounds.max.x, bounds.max.y);

            float boundsWidth = bounds.size.x;
            float boundsHeight = bounds.size.y;

            // calculate node count
            float horizontalNodeCount = Mathf.RoundToInt(boundsHeight / dstBetweenNodes);
            float verticalNodeCount = Mathf.RoundToInt(boundsWidth / dstBetweenNodes);

            // calculate Node spacing
            float horizontalNodeSpacing = bounds.size.y / (horizontalNodeCount - 1);
            float verticalNodeSpacing = bounds.size.x / (verticalNodeCount - 1);

            // Instantiate vertical nodes
            for (int i = 0; i < verticalNodeCount-1; i++)
            {
                if (child.GetComponent<PlatformController>()){
                    continue;
                }
                
                GameObject go = Instantiate(cubePrefab, GeneratedNodeParent);
                DynamicNode d = go.AddComponent<DynamicNode>();

                Vector2 rayOrigin = new Vector2(topLeft.x, topLeft.y + 1f);
                rayOrigin += Vector2.right * (verticalNodeSpacing * (i + 0.5f));
                go.transform.position = rayOrigin;

            }

            // Spawn at least one horizontal node
            horizontalNodeCount = horizontalNodeCount == 0 ? 1 : horizontalNodeCount;

            // Instantiate horizontal left-side nodes
            for (int i = 0; i < horizontalNodeCount; i++)
            {
                GameObject go = Instantiate(cubePrefab, GeneratedNodeParent);

                Vector2 rayOrigin = new Vector2(bottomLeft.x - 0.25f, bottomLeft.y);
                rayOrigin += Vector2.up * (horizontalNodeSpacing * i);
                go.transform.position = rayOrigin;
            }

            // Instantiate horizontal right-side nodes
            for (int i = 0; i < horizontalNodeCount; i++)
            {
                GameObject go = Instantiate(cubePrefab, GeneratedNodeParent);

                Vector2 rayOrigin = new Vector2(bottomRight.x + 0.25f, bottomRight.y);
                rayOrigin += Vector2.up * (horizontalNodeSpacing * i);
                go.transform.position = rayOrigin;
            }

        }
        Debug.Log("[NodeGenerator] Finished!");
    }

    #region AUX METHODS
    public void EnableAllNodes()
    {
        foreach (Transform child in GeneratedNodeParent)
        {
            child.gameObject.SetActive(true);
        }

        foreach (Transform child in MyNodeParent)
        {
            child.gameObject.SetActive(true);
        }
    }

    public void DisableAllNodes()
    {
        foreach (Transform child in GeneratedNodeParent)
        {
            child.gameObject.SetActive(false);
        }

        foreach (Transform child in MyNodeParent)
        {
            child.gameObject.SetActive(false);
        }
    }

    public void DestroyGeneratedNodes()
    {
        foreach (Transform child in GeneratedNodeParent)
        {
            DestroyImmediate(child.gameObject);
        }
    }
    #endregion
}
