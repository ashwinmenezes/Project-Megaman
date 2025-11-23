//Create a folder named “Editor” (Right click in your Assets folder, Create>Folder)
//Put this script in the folder.
//This script adds fields to the Inspector of your GameObjects with the MyScript script attached. Edit the fields to change the layer and order number each Sprite belongs to.

using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using FullscreenEditor;

// Custom Editor using SerializedProperties.

[CustomEditor(typeof(MeshRendererSortingLayer))]
public class MeshRendererSortingLayerEditor : Editor
{
    List<string> layerNames;
    int layerNameIndex;
    SerializedProperty m_Name;
    SerializedProperty m_Order;

    private MeshRenderer rend;

    void OnEnable()
    {
        // Fetch the properties from the MyScript script and set up the SerializedProperties.
        m_Name = serializedObject.FindProperty("sortingLayerName");
        m_Order = serializedObject.FindProperty("sortingOrder");
    }

    void CheckRenderer()
    {
        //Check that the GameObject you select in the hierarchy has a SpriteRenderer component
        if (Selection.activeGameObject.GetComponent<MeshRenderer>())
        {
            //Fetch the SpriteRenderer from the selected GameObject
            rend = Selection.activeGameObject.GetComponent<MeshRenderer>();
            //Change the sorting layer to the name you specify in the TextField
            //Changes to Default if the name you enter doesn't exist
            rend.sortingLayerName = m_Name.stringValue;
            //Change the order (or priority) of the layer
            rend.sortingOrder = m_Order.intValue;
        }
    }

    public override void OnInspectorGUI()
    {
        // Update the serializedProperty - always do this in the beginning of OnInspectorGUI.
        serializedObject.Update();
        //Create fields for each SerializedProperty
        layerNames = new List<string>();

        // OPTION 1
        //for (int i = 0; i < SortingLayer.layers.Length; i++)
        //    layerNames.Add(SortingLayer.layers[i].name);
        //layerNameIndex = EditorGUILayout.Popup(layerNameIndex, layerNames.ToArray());
        //m_Name.stringValue = layerNames[layerNameIndex];

        // OPTION 2
        //GUILayoutOption[] options = new GUILayoutOption[SortingLayer.layers.Length];
        //for (int i = 0; i < SortingLayer.layers.Length; i++)
        //{
        //    options[i].SetPropertyValue(SortingLayer.layers[i].GetPropertyValue<string>("Name"), );
        //}
        //EditorGUILayout.DropdownButton(new GUIContent("Sorting Layer"), FocusType.Passive, SortingLayer.layers[0].);

        // OPTION 3
        EditorGUILayout.PropertyField(m_Name, new GUIContent("Name"));
        EditorGUILayout.PropertyField(m_Order, new GUIContent("Order"));
        //Update the name and order of the Renderer properties
        CheckRenderer();

        // Apply changes to the serializedProperty - always do this in the end of OnInspectorGUI.
        serializedObject.ApplyModifiedProperties();
    }
}