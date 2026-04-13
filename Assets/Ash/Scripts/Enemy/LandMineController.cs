using Brackeys;
using Sebastian;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LandMineController : MonoBehaviour
{
    public float Damage;

    public float radius;
    //public int sortingOrder;
    //public string sortingLayerName;

    Collider2D collider2D;
    Renderer renderer;
    public ParticleSystem particleSystem;
    public GameObject ringMax;
    public GameObject ringMin;
    //public GameObject ExplosionPrefab;

    public Collider2D[] array;

    Vector3 maxRingScale;

    bool isTrigger = false;
    float timer = 0f;
    public float timerMax = 1f;

    EntityPhysicsManager entity;
    Controller2D controller;

    private void Start()
    {
        collider2D = GetComponent<Collider2D>();
        renderer = GetComponent<Renderer>();
        //particleSystem = GetComponent<ParticleSystem>();
        
        // Ensure particle system is stopped initially
        if (particleSystem != null && particleSystem.isPlaying)
        {
            particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        maxRingScale = ringMax.transform.localScale;
    }

    private void Update()
    {
        // check if bomb is triggered
        if (isTrigger)
        {
            timer += Time.deltaTime;

            ringMin.transform.localScale = maxRingScale * (timer / timerMax);

            if (timer > timerMax)
            {
                isTrigger = false;
                Explode();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTrigger == false)
        {
            if (collision.GetComponent<PlayerBullet>())
            {
                Explode();
            }
            else if (collision.GetComponent<PlayerController>() || collision.GetComponent<EnemyController>())
            {
                TriggerCountDown();
            }
        }
    }

    public void TriggerCountDown()
    {
        Start();

        //transform.position = new Vector3(transform.position.x, transform.position.y - 0.1f);
        GetComponent<Renderer>().material.SetColor("_EmissionColor", new Color(1f, 0f, 0f) * 5f);
        isTrigger = true;
        ringMax.SetActive(true);
        ringMin.SetActive(true);
    }

    public void Explode()
    {
        Start();
        StartCoroutine(DoExplode());
    }

    IEnumerator DoExplode()
    {
        collider2D.enabled = false;
        renderer.enabled = false;
        ringMax.SetActive(false);
        ringMin.SetActive(false);
        particleSystem.Play();
        //Instantiate(ExplosionPrefab, transform.position, transform.rotation);

        LevelManager.instance.cam.cameraShake = true;
        yield return new WaitForSeconds(0.2f);
        LevelManager.instance.cam.cameraShake = false;

        array = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D col in array)
        {
            float distanceSqr = (transform.position - col.transform.position).sqrMagnitude;
            if (distanceSqr < radius)
            {
                if (col.GetComponent<Health>())
                    col.GetComponent<Health>().Damage(Damage);
                if (col.GetComponent<LandMineController>())
                    col.GetComponent<LandMineController>().Explode();
                if (col.GetComponent<Destructable>())
                    col.GetComponent<Destructable>().Destroy();
            }
        }


    }

    private void OnDrawGizmos()
    {
        //Gizmos.DrawSphere(transform.position, radius);
    }

    public void Reset()
    {
        collider2D.enabled = true;
        renderer.enabled = true;
        ringMax.SetActive(true);
        isTrigger = false;
        timer = 0f;
    }
}
