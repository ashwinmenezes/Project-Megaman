using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EntityPhysicsManager))]
public class FallingObject : MonoBehaviour
{
    EntityPhysicsManager entity;
    Controller2D controller;

    // Start is called before the first frame update
    void Start()
    {
        entity = GetComponent<EntityPhysicsManager>();
        controller = GetComponent<Controller2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (controller.collisions.below)
        {

        }
    }

}
