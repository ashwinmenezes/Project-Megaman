using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AINodeGenerator))]
public class AINodeGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.Space();

        // Add Generate Nodes button
        AINodeGenerator myTarget = (AINodeGenerator)target;
        if (GUILayout.Button("Generate Nodes"))
        {
            myTarget.GenerateNodes();
        }

        if (GUILayout.Button("Enable All Nodes"))
        {
            myTarget.EnableAllNodes();
        }
        if (GUILayout.Button("Disable All Nodes"))
        {
            myTarget.DisableAllNodes();
        }

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Space();

        var warningStyle = new GUIStyle(GUI.skin.button);
        warningStyle.normal.textColor = Color.red;
        warningStyle.fontStyle = FontStyle.Bold;
        if (GUILayout.Button("DESTROY GENERATED NODES", warningStyle))
        {
            myTarget.DestroyGeneratedNodes();
        }
    }
}
