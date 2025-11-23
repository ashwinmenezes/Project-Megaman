using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyManager))]
public class EnemyManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.Space();

        EnemyManager myTarget = (EnemyManager)target;
        //if (GUILayout.Button("Spawn Enemy"))
        //{
        //    myTarget.SpawnEnemy();
        //}

        //if (GUILayout.Button("Spawn All Enemies"))
        //{
        //    myTarget.SpawnAllEnemies();
        //}
    }
}
