using UnityEngine;
using UnityEditor;

using System.Collections.Generic;

public class MyMapEditor : EditorWindow
{
    /*
    #region Attributes
    // A list containing the available prefabs.
    [SerializeField]
    private List<MapObject> palette = new List<MapObject>();

    [SerializeField]
    private int paletteIndex;

    int selectedPrefabType = 0;
    private string[] paths = { "Assets/Ash/Editor Default Resources/Levels/Obstacles" };
    string[] prefabGroupNames = new string[1] { "Obstacles" };
    private Vector2[] cellSizes = new Vector2[1] {
        new Vector2(1f, 1f)
    };

    private bool paintMode = false;
    #endregion

    #region UI
    // The window is selected if it already exists, else it's created.
    [MenuItem("Window/Ash/My Map Editor")]
    private static void ShowWindow()
    {
        GetWindow(typeof(MyMapEditor));
    }

    void OnFocus()
    {
        SceneView.duringSceneGui -= this.OnSceneGUI; // Don't add twice
        SceneView.duringSceneGui += this.OnSceneGUI;

        RefreshPalette(); // Refresh the palette (can be called uselessly, but there is no overhead.)
    }

    // Called to draw the MapEditor windows.
    private void OnGUI()
    {
        paintMode = GUILayout.Toggle(paintMode, "Start painting", "Button", GUILayout.Height(60f));

        EditorGUI.BeginChangeCheck();
        selectedPrefabType = EditorGUILayout.Popup("My Simple Dropdown", selectedPrefabType, prefabGroupNames);
        if (EditorGUI.EndChangeCheck())
        {
            RefreshPalette();
        }

        // Get a list of previews, one for each of our prefabs
        List<GUIContent> paletteIcons = new List<GUIContent>();
        foreach (MapObject prefab in palette)
        {
            // Get a preview for the prefab
            Texture2D texture = AssetPreview.GetAssetPreview(prefab.gameObject);
            paletteIcons.Add(new GUIContent(texture));
        }

        // Display the grid
        paletteIndex = GUILayout.SelectionGrid(paletteIndex, paletteIcons.ToArray(), 6);
    }

    // Does the rendering of the map editor in the scene view.
    private void OnSceneGUI(SceneView sceneView)
    {
        if (paintMode)
        {
            Vector2 cellCenter = GetSelectedCell(); // Refactoring, I moved some code in this function

            DisplayVisualHelp(cellCenter);
            HandleSceneViewInputs(cellCenter);

            // Refresh the view
            sceneView.Repaint();
        }
    }

    private void DisplayVisualHelp(Vector2 cellOrigin)
    {
        // Vertices of our square
        Vector3 topLeft = cellOrigin + Vector2.up * cellSizes[selectedPrefabType];
        Vector3 topRight = cellOrigin + Vector2.right * cellSizes[selectedPrefabType] + Vector2.up * cellSizes[selectedPrefabType];
        Vector3 bottomLeft = cellOrigin;
        Vector3 bottomRight = cellOrigin + Vector2.right * cellSizes[selectedPrefabType];

        // Rendering
        //Handles.color = Color.green;
        //Vector3[] lines = { topLeft, topRight, topRight, bottomRight, bottomRight, bottomLeft, bottomLeft, topLeft };
        //Handles.DrawLines(lines);

        Vector3[] verts = {topLeft, topRight, bottomRight, bottomLeft};
        Handles.DrawSolidRectangleWithOutline(verts, new Color(0f, 1f, 0f, 0.05f), Color.green);
    }
    #endregion

    #region MapEdition
    private void HandleSceneViewInputs(Vector2 cellCenter)
    {
        // Filter the left click so that we can't select objects in the scene
        if (Event.current.type == EventType.Layout)
        {
            HandleUtility.AddDefaultControl(0); // Consume the event
        }

        // We have a prefab selected and we are clicking in the scene view with the left button
        if (paletteIndex < palette.Count && Event.current.type == EventType.MouseDown && Event.current.button == 0)
        {
            // Place a new prefab instance on the map
            MapObject prefab = palette[paletteIndex];
            if (Event.current.control)
                RemoveMapObject(cellCenter, prefab.SortingLayerID);
            else
                AddMapObject(cellCenter, prefab);
        }
    }

    /// <summary>
    /// Remove any already existing object
    /// </summary>
    /// <param name="cellCenter"></param>
    /// <param name="sortingLayerID"></param>
    private void RemoveMapObject(Vector2 cellCenter, int sortingLayerID)
    {
        MapObject previousObject = MapEditorModel.Get(cellCenter, sortingLayerID);
        if (previousObject)
            Undo.DestroyObjectImmediate(previousObject.gameObject); // Using Undo to allow undo/redo
    }

    /// <summary>
    /// Add a new object on the map with replacement if anything is already there.
    /// </summary>
    /// <param name="cellCenter"></param>
    /// <param name="prefab"></param>
    private void AddMapObject(Vector2 cellCenter, MapObject prefab)
    {
        // Remove any already existing object
        RemoveMapObject(cellCenter, prefab.SortingLayerID);

        MapObject mapObject = PrefabUtility.InstantiatePrefab(prefab) as MapObject;
        mapObject.transform.position = cellCenter + cellSizes[selectedPrefabType] * 0.5f;

        // Using Undo to allow undo/redo
        Undo.RegisterCreatedObjectUndo(mapObject, "");
    }
    #endregion

    void OnDestroy()
    {
        SceneView.duringSceneGui -= this.OnSceneGUI;
    }

    private void RefreshPalette()
    {
        palette.Clear();

        System.IO.Directory.CreateDirectory(paths[selectedPrefabType]);
        string[] prefabFiles = System.IO.Directory.GetFiles(paths[selectedPrefabType], "*.prefab");
        foreach (string prefabFile in prefabFiles)
            palette.Add(AssetDatabase.LoadAssetAtPath(prefabFile, typeof(MapObject)) as MapObject);
    }

    Vector2 GetSelectedCell()
    {
        // Get the mouse position in world space such as z = 0
        Ray guiRay = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
        Vector3 mousePosition = guiRay.origin - guiRay.direction * (guiRay.origin.z / guiRay.direction.z);

        // Get the corresponding cell on our virtual grid
        Vector2Int cell = new Vector2Int(Mathf.FloorToInt(mousePosition.x / cellSizes[selectedPrefabType].x), Mathf.FloorToInt(mousePosition.y / cellSizes[selectedPrefabType].y));
        Vector2 cellCenter = cell * cellSizes[selectedPrefabType];

        return cellCenter;
    }
    */
}