using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Health : MonoBehaviour
{
    public bool isPlayer = false;
    public float health;
    public float healthMax;
    public bool startAtFullHealth = true;

    [Header("Damage Recieved")]
    [Tooltip("How much damage a gunshot does")]
    //[Range(0, 1)]
    //public float weakness = 0.3f;

    Material mat;

    [Header("Auto-heal")]
    public bool canAutoheal = false;
    [Tooltip("Wait time before auto-heal")]
    public float damageWaitTimeMax = 5f;
    float damageWaitTime = 0f;
    bool isRecievingDamage = false;
    float autohealTimer = 0f;
    float autohealTimerMax = 0.1f;
    public HealthBar hpBar;

    Coroutine DmgAnimation;
    bool isDoingDmgAnimation = false;

    [Space]
    public bool _DEBUG_ = false;

    // Start is called before the first frame update
    void Start()
    {
        mat = GetComponent<MeshRenderer>().material;

        if (_DEBUG_)
        {
            mat.color = Color.white;
        }

        if (startAtFullHealth)
            health = healthMax;

        if (hpBar != null) hpBar.currValue = health / healthMax;
        if (isPlayer) hpBar.preHealthBar.currValue = health / healthMax;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Autoheal mechanic
        if (canAutoheal)
        {
            if (isRecievingDamage)  // if getting damaged, pause healing for time
            {
                damageWaitTime += Time.deltaTime;
                if (damageWaitTime > damageWaitTimeMax)
                {
                    isRecievingDamage = false;
                }
            }
            else    // if not getting damaged and wait time is over, start healing
            {
                if (health < healthMax)
                {
                    autohealTimer += Time.deltaTime;
                    if (autohealTimer > autohealTimerMax)
                    {
                        health += 1f;//healthMax * 0.0005f;
                        hpBar.PlayAnimateUpdateBar(health / healthMax);
                        if (_DEBUG_) DEBUG_SetColor(health / healthMax);

                        autohealTimer = 0f;
                    }
                }
            }
        }

    }

    //public void Damage()
    //{
    //    float damageValue = weakness * healthMax;
        
    //    isRecievingDamage = true;
    //    damageWaitTime = 0f;

    //    health -= damageValue;
    //    health = Mathf.Clamp(health, 0f, healthMax);

    //    if (_DEBUG_) DEBUG_SetColor(health / healthMax);

    //    if (health < 1) // if dead
    //    {
    //        Destroy(this.gameObject);
    //    }
    //}

    public void Damage(float dmgToHealth)
    {
        float damageValue = dmgToHealth;

        isRecievingDamage = true;
        damageWaitTime = 0f;

        health -= damageValue;
        health = Mathf.Clamp(health, 0f, healthMax);

        if (_DEBUG_) DEBUG_SetColor(health / healthMax);

        if (health < 1) // if dead
        {
            health = 0;
            hpBar.PlayAnimateUpdateBar(0f);
            Destroy(this.gameObject);
        }
        else
        {
            hpBar.PlayAnimateUpdateBar(health / healthMax);
        }

        if (health/healthMax < 0.35f)
        {
            if (isPlayer) GetComponent<PlayerController>().toggleDamagedEffect(true);
        }
        else
        {
            if (isPlayer) GetComponent<PlayerController>().toggleDamagedEffect(false);
        }

        DamageAnimation();
    }

    void DamageAnimation()
    {
        if (isDoingDmgAnimation) return;

        DmgAnimation = StartCoroutine(DoDamageAnimation());
    }

    IEnumerator DoDamageAnimation()
    {
        isDoingDmgAnimation = true;
        Color orig = mat.color;

        mat.color = Color.white;
        yield return new WaitForSeconds(0.05f);
        mat.color = orig;
        yield return new WaitForSeconds(0.05f);
        mat.color = Color.white;
        yield return new WaitForSeconds(0.05f);
        mat.color = orig;
        yield return new WaitForSeconds(0.05f);
        mat.color = Color.white;
        yield return new WaitForSeconds(0.05f);
        mat.color = orig;

        isDoingDmgAnimation = false;
    }

    public void DEBUG_SetColor(float value)
    {
        if (mat.color == Color.white)
        {
            mat.color = Color.green;
            return;
        }

        mat.color = Color.Lerp(Color.red, Color.green, value);
    }
}
