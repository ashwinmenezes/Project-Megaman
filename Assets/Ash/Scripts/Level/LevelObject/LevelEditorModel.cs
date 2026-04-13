#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;

/**
 * This class is on the /Scripts part of our project, but it should actually only exist while in Editor.
 * 
 * Just to make sure we are not doing anything wrong, we wrap is with #if UNITY_EDITOR.
 */
public static class LevelEditorModel
{

    /**
     * This simple Dictionary is the core of our model.
     */
    private readonly static Dictionary<LevelObjectKey, LevelObject> map = new Dictionary<LevelObjectKey, LevelObject>();

    /**
     * Adding a game object via its attached MapObject.
     */
    public static void Register(LevelObject mapObject)
    {
        LevelObjectKey key = GetKey(mapObject);
        // Replace if already exists, otherwise add
        if (map.ContainsKey(key))
            map[key] = mapObject;
        else
            map.Add(key, mapObject);
    }

    /**
     * Removing a game object via its attached MapObject.
     */
    public static void Remove(LevelObject mapObject)
    {
        map.Remove(GetKey(mapObject));
    }

    /**
     * Removing a game object via its cell and its sorting layer ID.
     */
    public static void Remove(Vector2 position, int sortingLayerID)
    {
        map.Remove(new LevelObjectKey()
        {
            cell = GetCell(position),
            sortingLayerID = sortingLayerID
        });
    }

    /**
     * Retrieve a game object via its position and its sorting layer ID.
     * 
     * Will return null if there are none.
     */
    public static LevelObject Get(Vector2 position, int sortingLayerID)
    {
        LevelObject mapObject = null;
        LevelObjectKey key = new LevelObjectKey()
        {
            cell = GetCell(position),
            sortingLayerID = sortingLayerID
        };

        map.TryGetValue(key,
                        out mapObject);

        return mapObject;
    }

    /**
     * Creates the corresponding key for a map object.
     */
    private static LevelObjectKey GetKey(LevelObject mapObject)
    {
        return new LevelObjectKey()
        {
            cell = GetCell(mapObject.transform.position),
            sortingLayerID = mapObject.SortingLayerID
        };
    }

    /**
     * This should replace the cellSize defined in the Window Editor script.
     * 
     * Defines the size of a cell for our map. Could be moved in a Scriptable Object.
     */
    public readonly static Vector2 cellSize = new Vector2(21f, 13f);

    /**
     * This should replace the corresponding defined in the Window Editor script.
     * 
     * Returns the coordinates of the pointed cell.
     */
    public static Vector2Int GetCell(Vector3 coords)
    {
        return new Vector2Int(Mathf.FloorToInt(coords.x / cellSize.x), Mathf.FloorToInt(coords.y / cellSize.y));
    }
}
#endif