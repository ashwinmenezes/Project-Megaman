using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemoLevelTester : MonoBehaviour
{
    public static DemoLevelTester instance;

    public Controller2D playerController;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        //playerController._DEBUG_ = true;
    }

    public void StopDemo()
    {
        playerController._DEBUG_ = false;
    }
}
