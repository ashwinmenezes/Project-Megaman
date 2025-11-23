using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortingLayerTest : MonoBehaviour
{
    [SerializeField]
    private Renderer renderer;

    [SerializeField]
    private string sortingLayerName;

    [SerializeField]
    private int sortingOrder;

    public void Start()
    {
        renderer = GetComponent<Renderer>();

        renderer.sortingLayerName = sortingLayerName;
        renderer.sortingOrder = sortingOrder;
    }
}
