using UnityEngine;
using UnityEditor;

using System.Collections.Generic;

public class MyLevelEditor : EditorWindow
{
    #region Attributes
    // A list containing the available prefabs.
    [SerializeField]
    private List<GameObject> palette = new List<GameObject>();
    
    // Cache for thumbnail textures
    private Dictionary<string, Texture2D> thumbnailCache = new Dictionary<string, Texture2D>();

    [SerializeField]
    private int paletteIndex;

    int selectedPrefabType = 0;
    private string[] paths = { 
        "Assets/Ash/Editor Default Resources/Levels/Cells",
        "Assets/Ash/Editor Default Resources/Levels/Obstacles",
        //"Assets/Ash/Editor Default Resources/Levels",
        "Assets/Ash/Editor Default Resources/Enemies"
    };
    string[] prefabGroupNames = { "Cells", "Obstacles", /*"Units",*/ "Enemies" };
    private Vector2[] cellSizes = {
        new Vector2(21f, 13f),
        new Vector2(0.5f, 0.5f),
        //new Vector2(0.5f, 0.5f),
        new Vector2(0.5f, 0.5f)
    };

    private bool paintMode = false;
    private bool throughMode = false;
    private bool flipX = false;
    private bool flipY = false;
    
    // Drag painting support
    private bool isDragging = false;
    private Vector2 lastPaintedCell = Vector2.positiveInfinity;
    #endregion

    #region UI
    // The window is selected if it already exists, else it's created.
    [MenuItem("Ash/My Level Editor")]
    private static void ShowWindow()
    {
        GetWindow(typeof(MyLevelEditor));
    }

    void OnFocus()
    {
        SceneView.duringSceneGui -= this.OnSceneGUI; // Don't add twice
        SceneView.duringSceneGui += this.OnSceneGUI;

        RefreshPalette(); // Refresh the palette (can be called uselessly, but there is no overhead.)
    }
    
    void Update()
    {
        // Force repaint to update asset previews as they load
        if (paintMode)
        {
            Repaint();
        }
    }

    // Called to draw the MapEditor windows.
    private void OnGUI()
    {
        paintMode = GUILayout.Toggle(paintMode, "Start painting", "Button", GUILayout.Height(60f));

        if (paintMode)
        {
            EditorGUILayout.HelpBox(
                "CLICK & DRAG to paint\n" +
                "CTRL + DRAG to erase\n" +
                "TAB to switch type\n" +
                "1-9 to select prefab\n" +
                "Q/E to flip (obstacles only)",
                MessageType.Info);
        }

        EditorGUILayout.Space();

        EditorGUI.BeginChangeCheck();
        selectedPrefabType = EditorGUILayout.Popup("Prefab Type", selectedPrefabType, prefabGroupNames);
        if (EditorGUI.EndChangeCheck())
        {
            RefreshPalette();
        }
        
        // Add generate thumbnails button
        if (GUILayout.Button("Generate Thumbnails for Current Type", GUILayout.Height(30)))
        {
            GenerateThumbnailsForCurrentType();
        }

        // add Through, FlipX, FlipY toggles
        if (selectedPrefabType == 1)
        {
            throughMode = GUILayout.Toggle(throughMode, "Through Collision Boxes?", "Button", GUILayout.Height(20f));
            flipX = GUILayout.Toggle(flipX, "Flip X", "Button", GUILayout.Height(20f));
            flipY = GUILayout.Toggle(flipY, "Flip Y", "Button", GUILayout.Height(20f));
        }
        else
        {
            throughMode = false;
            flipX = false;
            flipY = false;
        }

        EditorGUILayout.Space();

        // Get a list of previews, one for each of our prefabs
        List<GUIContent> paletteIcons = new List<GUIContent>();
        foreach (GameObject prefab in palette)
        {
            Texture2D texture = GetThumbnailForPrefab(prefab);
            string displayName = prefab.name.Replace("_", " ");
            
            // Debug: Show if texture is loaded
            if (texture != null)
            {
                GUIContent g = new GUIContent(displayName, texture, displayName);
                paletteIcons.Add(g);
            }
            else
            {
                // Create a simple colored texture as placeholder (larger size)
                Texture2D placeholder = new Texture2D(64, 64);
                Color color = new Color(0.3f, 0.3f, 0.3f, 1f);
                Color[] pixels = new Color[64 * 64];
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = color;
                placeholder.SetPixels(pixels);
                placeholder.Apply();
                placeholder.filterMode = FilterMode.Point;
                
                GUIContent g = new GUIContent(displayName, placeholder, displayName);
                paletteIcons.Add(g);
            }
        }

        // Display the grid (with or without icons)
        // Calculate button size based on window width (4 columns with spacing)
        int columns = 4;
        float spacing = 8f; // Space between buttons
        float totalSpacing = spacing * (columns + 1); // Spacing on sides and between buttons
        float availableWidth = position.width - totalSpacing - 20f; // Account for window padding
        float buttonWidth = availableWidth / columns;
        float buttonHeight = buttonWidth * 1.25f; // Maintain aspect ratio with room for text
        
        GUIStyle gridStyle = new GUIStyle(GUI.skin.button);
        gridStyle.fixedHeight = buttonHeight;
        gridStyle.fixedWidth = buttonWidth;
        gridStyle.imagePosition = ImagePosition.ImageAbove; // Show image above text
        gridStyle.stretchWidth = false;
        gridStyle.stretchHeight = false;
        gridStyle.fontSize = Mathf.Clamp((int)(buttonWidth * 0.12f), 8, 12); // Scale font with button size
        gridStyle.wordWrap = true;
        gridStyle.alignment = TextAnchor.LowerCenter;
        gridStyle.padding = new RectOffset(2, 2, 2, 2);
        gridStyle.margin = new RectOffset((int)spacing, (int)spacing, (int)spacing, (int)spacing);
        
        paletteIndex = GUILayout.SelectionGrid(paletteIndex, paletteIcons.ToArray(), columns, gridStyle);
        
        // Show selected prefab name below the grid
        if (paletteIndex < palette.Count)
        {
            EditorGUILayout.LabelField("Selected: " + palette[paletteIndex].name, EditorStyles.boldLabel);
            
            // Debug info
            Texture2D currentThumbnail = GetThumbnailForPrefab(palette[paletteIndex]);
            if (currentThumbnail != null)
            {
                EditorGUILayout.LabelField($"Thumbnail: {currentThumbnail.width}x{currentThumbnail.height}", EditorStyles.miniLabel);
            }
            else
            {
                string prefabPath = AssetDatabase.GetAssetPath(palette[paletteIndex]);
                string folderPath = System.IO.Path.GetDirectoryName(prefabPath);
                string fileName = System.IO.Path.GetFileNameWithoutExtension(prefabPath);
                string expectedPath = folderPath + "/Thumbnails/" + fileName + ".png";
                EditorGUILayout.LabelField($"Missing: {expectedPath}", EditorStyles.miniLabel);
            }
        }
    }

    // Does the rendering of the map editor in the scene view.
    private void OnSceneGUI(SceneView sceneView)
    {
        if (paintMode)
        {
            // Hotkey support
            Event e = Event.current;
            if (e.type == EventType.KeyDown)
            {
                // Tab to cycle through prefab types
                if (e.keyCode == KeyCode.Tab)
                {
                    selectedPrefabType = (selectedPrefabType + 1) % prefabGroupNames.Length;
                    RefreshPalette();
                    paletteIndex = 0;
                    e.Use();
                }
                // Number keys 1-9 to select prefabs
                else if (e.keyCode >= KeyCode.Alpha1 && e.keyCode <= KeyCode.Alpha9)
                {
                    int index = e.keyCode - KeyCode.Alpha1;
                    if (index < palette.Count)
                    {
                        paletteIndex = index;
                        e.Use();
                    }
                }
                // Q/E to rotate/flip
                else if (e.keyCode == KeyCode.Q && selectedPrefabType == 1)
                {
                    flipX = !flipX;
                    e.Use();
                }
                else if (e.keyCode == KeyCode.E && selectedPrefabType == 1)
                {
                    flipY = !flipY;
                    e.Use();
                }
            }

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

        Vector3[] verts = {topLeft, topRight, bottomRight, bottomLeft};
        
        // Show green when hovering, yellow when dragging
        Color fillColor = isDragging ? new Color(1f, 1f, 0f, 0.1f) : new Color(0f, 1f, 0f, 0.05f);
        Color outlineColor = isDragging ? Color.yellow : Color.green;
        
        Handles.DrawSolidRectangleWithOutline(verts, fillColor, outlineColor);
        
        // Display current prefab name at cursor
        if (paletteIndex < palette.Count)
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.fontStyle = FontStyle.Bold;
            style.fontSize = 12;
            
            Vector3 labelPos = cellOrigin + cellSizes[selectedPrefabType] * 0.5f;
            Handles.Label(labelPos, palette[paletteIndex].name, style);
        }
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

        // Mouse down - start dragging
        if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
        {
            isDragging = true;
            lastPaintedCell = Vector2.positiveInfinity; // Reset to allow painting on first cell
        }

        // Mouse up - stop dragging
        if (Event.current.type == EventType.MouseUp && Event.current.button == 0)
        {
            isDragging = false;
            lastPaintedCell = Vector2.positiveInfinity;
        }

        // Handle deletion mode (Ctrl held)
        if (Event.current.control && isDragging)
        {
            if (cellCenter != lastPaintedCell)
            {
                lastPaintedCell = cellCenter;
                DeleteObjectAtCell(cellCenter);
            }
        }
        // Handle painting mode (normal)
        else if (paletteIndex < palette.Count && isDragging && !Event.current.control)
        {
            // Only paint if we haven't already painted this cell (prevents duplicate placement)
            if (cellCenter != lastPaintedCell)
            {
                lastPaintedCell = cellCenter;

                if (selectedPrefabType == 0)    // Levels
                {
                    LevelObject prefab = palette[paletteIndex].GetComponent<LevelObject>();
                    AddLevelObject(cellCenter, prefab);
                }
                else if (selectedPrefabType > 0)   // Others
                {
                    MapObject prefab = palette[paletteIndex].GetComponent<MapObject>();
                    AddMapObject(cellCenter, prefab);
                }
            }
        }
    }

    /**
     * Delete any object at the specified cell position (any sorting layer)
     */
    private void DeleteObjectAtCell(Vector2 cellCenter)
    {
        // Try to find and delete objects using raycasts
        Vector2 worldPos = cellCenter + cellSizes[selectedPrefabType] * 0.5f;
        
        // Raycast to find any object at this position
        Collider2D[] colliders = Physics2D.OverlapBoxAll(worldPos, cellSizes[selectedPrefabType] * 0.9f, 0f);
        
        foreach (Collider2D col in colliders)
        {
            // Check if it has LevelObject or MapObject component
            LevelObject levelObj = col.GetComponent<LevelObject>();
            if (levelObj != null)
            {
                Undo.DestroyObjectImmediate(levelObj.gameObject);
                continue;
            }
            
            MapObject mapObj = col.GetComponent<MapObject>();
            if (mapObj != null)
            {
                Undo.DestroyObjectImmediate(mapObj.gameObject);
            }
        }
    }

    /**
     * Remove any already existing object
     */
    private void RemoveMapObject(Vector2 cellCenter, int sortingLayerID)
    {
        MapObject previousObject = MapEditorModel.Get(cellCenter, sortingLayerID);
        if (previousObject)
            Undo.DestroyObjectImmediate(previousObject.gameObject); // Using Undo to allow undo/redo
    }

    /**
     * Add a new object on the map with replacement if anything is already there.
     */
    private void AddMapObject(Vector2 cellCenter, MapObject prefab)
    {
        // Remove any already existing object
        RemoveMapObject(cellCenter, prefab.SortingLayerID);

        MapObject mapObject = PrefabUtility.InstantiatePrefab(prefab) as MapObject;
        mapObject.transform.position = cellCenter + cellSizes[selectedPrefabType] * 0.5f;

        mapObject.transform.eulerAngles = new Vector3(flipY ? 180f : 0f, flipX ? 180f : 0f, 0f);

        mapObject.transform.SetAsLastSibling();

        if (throughMode) mapObject.tag = "Through";

        // Using Undo to allow undo/redo
        Undo.RegisterCreatedObjectUndo(mapObject, "");
    }

    private void RemoveLevelObject(Vector2 cellCenter, int sortingLayerID)
    {
        LevelObject previousObject = LevelEditorModel.Get(cellCenter, sortingLayerID);
        if (previousObject)
            Undo.DestroyObjectImmediate(previousObject.gameObject); // Using Undo to allow undo/redo
    }

    private void AddLevelObject(Vector2 cellCenter, LevelObject prefab)
    {
        // Remove any already existing object
        RemoveLevelObject(cellCenter, prefab.SortingLayerID);

        LevelObject mapObject = PrefabUtility.InstantiatePrefab(prefab) as LevelObject;
        mapObject.transform.position = cellCenter + cellSizes[selectedPrefabType] * 0.5f;

        mapObject.transform.eulerAngles = new Vector3(flipY ? 180f : 0f, flipX ? 180f : 0f, 0f);

        mapObject.transform.SetAsLastSibling();

        // Using Undo to allow undo/redo
        Undo.RegisterCreatedObjectUndo(mapObject, "");
    }
    #endregion

    private void recursiveSetChildThrough(Transform tran)
    {
        tran.tag = "Through";
        if (tran.childCount == 0)
            return;

        foreach(Transform child in tran)
        {
            recursiveSetChildThrough(child);
        }
    }

    void OnDestroy()
    {
        SceneView.duringSceneGui -= this.OnSceneGUI;
    }

    private void RefreshPalette()
    {
        palette.Clear();
        thumbnailCache.Clear(); // Clear cache when refreshing

        System.IO.Directory.CreateDirectory(paths[selectedPrefabType]);
        string[] prefabFiles = System.IO.Directory.GetFiles(paths[selectedPrefabType], "*.prefab");
        foreach (string prefabFile in prefabFiles)
            palette.Add(AssetDatabase.LoadAssetAtPath(prefabFile, typeof(GameObject)) as GameObject);
    }
    
    /**
     * Get thumbnail for a prefab. First tries to load a saved PNG thumbnail,
     * falls back to Unity's preview system if not found.
     */
    private Texture2D GetThumbnailForPrefab(GameObject prefab)
    {
        string prefabPath = AssetDatabase.GetAssetPath(prefab);
        
        // Check cache first
        if (thumbnailCache.ContainsKey(prefabPath) && thumbnailCache[prefabPath] != null)
        {
            return thumbnailCache[prefabPath];
        }
        
        // Try the Thumbnails subfolder first (most common location)
        string folderPath = System.IO.Path.GetDirectoryName(prefabPath);
        string fileName = System.IO.Path.GetFileNameWithoutExtension(prefabPath);
        string thumbnailPath = folderPath + "/Thumbnails/" + fileName + ".png";
        
        Texture2D thumbnail = AssetDatabase.LoadAssetAtPath<Texture2D>(thumbnailPath);
        
        // Cache the result (even if null)
        thumbnailCache[prefabPath] = thumbnail;
        
        return thumbnail;
    }
    
    /**
     * Utility function to generate thumbnails for all prefabs in current category.
     */
    private void GenerateThumbnailsForCurrentType()
    {
        if (palette.Count == 0)
        {
            EditorUtility.DisplayDialog("No Prefabs", "No prefabs found. Please select a prefab type first.", "OK");
            return;
        }
        
        Debug.Log($"Starting thumbnail generation for {palette.Count} prefabs...");
        
        string outputFolder = paths[selectedPrefabType] + "/Thumbnails";
        System.IO.Directory.CreateDirectory(outputFolder);
        
        Debug.Log($"Output folder: {outputFolder}");
        
        // Ensure the output folder exists in Unity's asset database
        string relativeOutputFolder = outputFolder.Replace("\\", "/");
        AssetDatabase.ImportAsset(relativeOutputFolder);
        
        // Create temporary camera for rendering
        GameObject tempCameraObj = new GameObject("ThumbnailCamera");
        Camera camera = tempCameraObj.AddComponent<Camera>();
        camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.orthographic = true;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        
        int thumbnailSize = 256;
        RenderTexture renderTexture = new RenderTexture(thumbnailSize, thumbnailSize, 24);
        camera.targetTexture = renderTexture;
        
        int count = 0;
        foreach (GameObject prefab in palette)
        {
            try
            {
                Debug.Log($"Processing: {prefab.name}");
                // Instantiate prefab temporarily
                GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                
                if (instance == null)
                {
                    Debug.LogWarning($"Could not instantiate: {prefab.name}");
                    continue;
                }
                
                // Calculate bounds
                Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
                if (renderers.Length == 0)
                {
                    Debug.LogWarning($"No renderers found in: {prefab.name}");
                    DestroyImmediate(instance);
                    continue;
                }
                
                Bounds bounds = renderers[0].bounds;
                foreach (Renderer r in renderers)
                {
                    bounds.Encapsulate(r.bounds);
                }
                
                // Center the object at origin
                Vector3 offset = bounds.center;
                instance.transform.position = instance.transform.position - offset;
                
                // Recalculate bounds after centering
                bounds = renderers[0].bounds;
                foreach (Renderer r in renderers)
                {
                    bounds.Encapsulate(r.bounds);
                }
                
                // Position camera to frame the object with better scaling
                float maxSize = Mathf.Max(bounds.size.x, bounds.size.y);
                camera.orthographicSize = maxSize * 0.65f; // Tighter framing
                
                // Position camera directly in front, looking at center
                tempCameraObj.transform.position = new Vector3(bounds.center.x, bounds.center.y, -10f);
                tempCameraObj.transform.rotation = Quaternion.identity;
                
                // Render
                camera.Render();
                
                // Read pixels from render texture
                RenderTexture.active = renderTexture;
                Texture2D thumbnail = new Texture2D(thumbnailSize, thumbnailSize, TextureFormat.RGB24, false);
                thumbnail.ReadPixels(new Rect(0, 0, thumbnailSize, thumbnailSize), 0, 0);
                thumbnail.Apply();
                RenderTexture.active = null;
                
                // Save as PNG
                string outputPath = System.IO.Path.Combine(outputFolder, prefab.name + ".png");
                byte[] bytes = thumbnail.EncodeToPNG();
                System.IO.File.WriteAllBytes(outputPath, bytes);
                
                // Import the texture with proper settings
                string relativePath = outputPath.Replace("\\", "/");
                AssetDatabase.ImportAsset(relativePath, ImportAssetOptions.ForceUpdate);
                
                // Set texture import settings
                TextureImporter importer = AssetImporter.GetAtPath(relativePath) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Default;
                    importer.isReadable = true;
                    importer.mipmapEnabled = false;
                    importer.alphaSource = TextureImporterAlphaSource.None;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 512;
                    importer.SaveAndReimport();
                }
                
                // Cleanup
                DestroyImmediate(thumbnail);
                DestroyImmediate(instance);
                
                count++;
                Debug.Log($"Generated thumbnail: {outputPath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error generating thumbnail for {prefab.name}: {e.Message}");
            }
        }
        
        // Cleanup
        DestroyImmediate(tempCameraObj);
        renderTexture.Release();
        
        // Force final refresh
        AssetDatabase.Refresh();
        
        // Clear the thumbnail cache so new images are loaded
        thumbnailCache.Clear();
        Repaint();
        
        Debug.Log($"Thumbnail generation complete! Generated {count} thumbnails.");
        EditorUtility.DisplayDialog("Thumbnails Generated", $"Generated {count} thumbnails in:\n{outputFolder}\n\nThe thumbnails should now be visible in the editor.", "OK");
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
}