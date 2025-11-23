using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicNode : MonoBehaviour
{
    public PlatformController target;

    private void Start()
    {
        // Hide cubes on Runtime
        //GetComponent<MeshRenderer>().material.color = new Color(0f, 0f, 0f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (target)
        {
            Vector3 newPos = new Vector3(target.transform.position.x, target.transform.position.y + 1f, target.transform.position.z);
            transform.position = newPos;
        }
    }
}
