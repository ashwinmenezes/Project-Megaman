using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorCollision : MonoBehaviour
{
    public Material mat;

    // Start is called before the first frame update
    void Start()
    {
        mat = GetComponent<MeshRenderer>().material;
    }

    public void Collision()
    {
        if (mat.color == Color.white)
        {
            mat.color = Color.green;
            return;
        }

        mat.color = Color.Lerp(mat.color, Color.red, 0.001f * 4f);
    }
}
