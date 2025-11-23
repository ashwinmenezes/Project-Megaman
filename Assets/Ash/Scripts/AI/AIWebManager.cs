using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIWebManager : MonoBehaviour
{
    AstarPath astarPath;

    float updateWebTimer = 0f;
    float updateWebTimerMax = 0.25f;
    bool canUpdate = false;

    private void Start()
    {
        astarPath = GetComponent<AstarPath>();
    }

    private void Update()
    {
        //if (!canUpdate)
        //{
        //    updateWebTimer += Time.deltaTime;
        //    if (updateWebTimer > updateWebTimerMax)
        //    {
        //        updateWebTimer = 0;
        //        canUpdate = true;
        //    }
        //}

        //if (canUpdate)
        //{
        //    Debug.Log("Updating!");
        //    AstarPath.active.Scan();
        //    canUpdate = false;
        //}
    }
}
