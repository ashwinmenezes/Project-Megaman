using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageWarning : MonoBehaviour
{
    public float speed;
    public List<Transform> particles;

    bool isEffectActive = false;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < particles.Count; i++)
        {
            particles[i].transform.eulerAngles = new Vector3(0f, 0f, Random.Range(0f, 360f));
            particles[i].gameObject.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        if (isEffectActive)
        {
            for (int i = 0; i < particles.Count; i++)
            {
                particles[i].transform.eulerAngles = new Vector3(0f, 0f, particles[i].transform.eulerAngles.z + (Time.deltaTime * speed));
            }
        }
    }

    public void EnableEffect()
    {
        if (isEffectActive) return;
        isEffectActive = true;
        for (int i = 0; i < particles.Count; i++)
        {
            particles[i].gameObject.SetActive(true);
        }
    }

    public void DisableEffect()
    {
        if (!isEffectActive) return;
        isEffectActive = false;
        for (int i = 0; i < particles.Count; i++)
        {
            particles[i].gameObject.SetActive(false);
        }
    }
}
