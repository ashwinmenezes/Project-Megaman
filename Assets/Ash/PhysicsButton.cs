using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhysicsButton : MonoBehaviour
{
    public bool isInvisibleOnPlay = true;

    public UnityEvent onButtonDown;
    public UnityEvent onButtonUp;

    bool isTriggered = false;

    // Start is called before the first frame update
    void Start()
    {
        if (isInvisibleOnPlay) GetComponent<Renderer>().enabled = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer.CompareTo(11) == 0 || collision.gameObject.layer.CompareTo(8) == 0)
        {
            //if (!isTriggered)
            //{
            //    isTriggered = true;
                transform.localPosition = new Vector3(transform.localPosition.x, -0.83f, transform.localPosition.z);
                onButtonDown.Invoke();
            //}
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer.CompareTo(11) == 0 || collision.gameObject.layer.CompareTo(8) == 0)
        {
            //if (isTriggered)
            //{
            //    isTriggered = false;
                transform.localPosition = new Vector3(transform.localPosition.x, -0.625f, transform.localPosition.z);
                onButtonUp.Invoke();
            //}
        }
    }
}
