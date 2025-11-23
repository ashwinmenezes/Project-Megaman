using UnityEngine;
using System;

/**
 * Identifier for an object on the map.
 */
public struct LevelObjectKey : IEquatable<LevelObjectKey>
{
    public int sortingLayerID; // MeshRenderer.sortingLayerID
    public Vector2Int cell; // Coordinates on the virtual grid

    override public bool Equals(object obj)
    {
        return obj is LevelObjectKey && Equals((LevelObjectKey)obj);
    }

    public bool Equals(LevelObjectKey other)
    {
        return sortingLayerID == other.sortingLayerID && cell == other.cell;
    }

    static public bool operator ==(LevelObjectKey object1, LevelObjectKey object2)
    {
        return object1.sortingLayerID == object2.sortingLayerID && object1.cell == object2.cell;
    }

    static public bool operator !=(LevelObjectKey object1, LevelObjectKey object2)
    {
        return object1.sortingLayerID != object2.sortingLayerID || object1.cell != object2.cell;
    }

    public override int GetHashCode()
    {
        return sortingLayerID + cell.GetHashCode();
    }
}