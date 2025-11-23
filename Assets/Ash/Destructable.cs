using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TriangleExplosion))]
public class Destructable : MonoBehaviour
{
    public void Destroy()
    {
        //StartCoroutine(GetComponent<TriangleExplosion>().SplitMesh(true));
        Destroy(gameObject);
    }
}
