using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public bool isPlayer = false;
    public enum state { DEFAULT, UPDATING, DONE };
    public state currState = state.DEFAULT;

    float timer = 0f;
    float timerMax = 1f;

    public float currValue;
    float lastDestValue;

    public Image healthBar;
    public PreHealthBar preHealthBar;

    private void FixedUpdate()
    {
        if (currState == state.DONE)
        {
            timer += Time.deltaTime;
            if (timer > timerMax)
            {
                if (isPlayer) preHealthBar.PlayAnimateUpdateBar(lastDestValue);
                currState = state.DEFAULT;
                timer = 0f;
            }
        }
    }

    public void PlayAnimateUpdateBar(float destValue)
    {
        destValue = Mathf.Clamp01(destValue);
        if (destValue == currValue)
            return;

        StopAllCoroutines();
        if (isPlayer) preHealthBar.StopCoroutines();
        StartCoroutine(AnimateHealthBar(destValue));
    }

    IEnumerator AnimateHealthBar(float dest)
    {
        currState = state.UPDATING;

        lastDestValue = dest;
        float diff = currValue - dest;
        Mathf.Clamp01(diff);

        int step = 10;
        float inc = diff / step;
        float currInc = currValue;

        // Update health bar
        for (int i = 0; i < step; i++)
        {
            yield return new WaitForSeconds(0.01f);
            currInc -= inc;
            //currInc = Mathf.Round(currInc * 100) / 100;
            Update_HealthBar(currInc);

            // if dest is already reached
            if (currValue < 0f || currValue > 1f)
                break;
        }
        currState = state.DONE;

        yield return null;
    }

    void Update_HealthBar(float value)
    {
        healthBar.fillAmount = value;
        if (!isPlayer)  // if not player, change color as hp bar decreases
        {
            if (value > 0.5f)
            {
                healthBar.color = new Color(
                    Mathf.InverseLerp(1f, 0.5f, value),
                    1f,
                    0f);
            }
            else
            {
                healthBar.color = new Color(
                    1f,
                    Mathf.InverseLerp(0f, 0.5f, value),
                    0f);
            }
        }
        currValue = value;
    }
}
