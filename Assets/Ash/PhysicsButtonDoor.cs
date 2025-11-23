using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsButtonDoor : MonoBehaviour
{
    public Transform doorPanel;

    public List<bool> ons;

    // Start is called before the first frame update
    void Start()
    {
        ons = new List<bool>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ons.Count == 0)
        {
            doorPanel.localPosition = new Vector3(doorPanel.localPosition.x, 0f, doorPanel.localPosition.z);
        }
    }

    public void OpenDoor()
    {
        ons.Add(true);
        doorPanel.localPosition = new Vector3(doorPanel.localPosition.x, 1.5f, doorPanel.localPosition.z);
    }

    public void CloseDoor()
    {
        ons.RemoveAt(ons.Count - 1);    // remove last on
    }
}
