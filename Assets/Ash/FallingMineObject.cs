using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingMineObject : MonoBehaviour
{
    Controller2D controller;
    EntityPhysicsManager entity;
    BoxCollider2D box;
    MeshRenderer mesh;

    FallingMine fallingMine;
    public ParticleSystem[] fireEffects;

    bool isObjEnabled = false;

    private void Start()
    {
        controller = GetComponent<Controller2D>();
        entity = GetComponent<EntityPhysicsManager>();
        box = GetComponent<BoxCollider2D>();
        mesh = GetComponent<MeshRenderer>();
        fallingMine = transform.parent.GetComponent<FallingMine>();
    }

    private void FixedUpdate()
    {
        if (entity.isStandingOnSurface())
        {
            if (!isObjEnabled)
            {
                for (int i = 0; i < fireEffects.Length; i++)
                {
                    fireEffects[i].Stop();
                }
                entity.enabled = false;
                controller.enabled = false;
                box.enabled = false;
                mesh.enabled = false;

                isObjEnabled = true;
                fallingMine.Impact();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Destructable>())
            collision.GetComponent<Destructable>().Destroy();
    }

}
