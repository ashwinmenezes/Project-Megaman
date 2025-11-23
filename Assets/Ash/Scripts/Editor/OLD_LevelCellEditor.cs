//First, create a script called “MyScript” and attach it to the Inspector window you would like to effect.You can create your own script name, but remember to change it in the script too.
//Create a folder and name it “Editor” in the Assets folder (if it doesn’t already exist). Put this script into the Editor folder to see it work automatically.

/*using UnityEngine;
using UnityEditor;
using System;

// Uncomment the following line after replacing "MyScript" with your script name:
[CustomEditor(typeof(LevelCell))]
[CanEditMultipleObjects]
public class LevelCellEditor : Editor
{
    Vector3 prevPos = Vector3.zero;
    LevelCell levelCell;

    //This is the value of the Slider
    float m_Value;
    float gridSize_x = 21f;
    float gridSize_y = 13f;

    void OnSceneGUI()
    {
        levelCell = target as LevelCell;

        Transform t = levelCell.transform;
        Vector3 pos = t.position;

        // Apply snap grid
        Vector2 nw = roundToClosestMultiple(t.position);
        t.position = new Vector3(nw.x, nw.y, t.position.z);

        // Draw cell selection
        Vector3[] verts = new Vector3[]
        {
            new Vector3(pos.x - gridSize_x/2f, pos.y - gridSize_y/2f + 0.5f, pos.z),
            new Vector3(pos.x - gridSize_x/2f, pos.y + gridSize_y/2f + 0.5f, pos.z),
            new Vector3(pos.x + gridSize_x/2f, pos.y + gridSize_y/2f + 0.5f, pos.z),
            new Vector3(pos.x + gridSize_x/2f, pos.y - gridSize_y/2f + 0.5f, pos.z)
        };
        Handles.DrawSolidRectangleWithOutline(verts, new Color(1f, 0.92f, 0.016f, 0.05f), new Color(1f, 0.92f, 0.016f, 1));
    }

    Vector2 roundToClosestMultiple(Vector2 val)
    {
        float X;
        float Y;

        // X
        if (val.x == 0f)  // Zero
            X = 0f;
        else if (val.x < 0f)   // Negative Numbers
            X = Mathf.Round(Mathf.Abs(val.x) / gridSize_x) * gridSize_x * -1;
        else
            X = Mathf.Round(val.x / gridSize_x) * gridSize_x;

        // Y
        if (val.y == 0f)  // Zero
            Y = 0f;
        else if (val.y < 0f)   // Negative Numbers
            Y = Mathf.Round(Mathf.Abs(val.y) / gridSize_y) * gridSize_y * -1;
        else
            Y = Mathf.Round(val.y / gridSize_y) * gridSize_y;

        return new Vector2(X, Y);
    }

}*/