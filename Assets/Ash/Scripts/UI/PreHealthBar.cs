using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PreHealthBar : MonoBehaviour
{
    public float currValue;

    Image preHealthBar;

    private void Awake()
    {
        preHealthBar = GetComponent<Image>();
    }

    public void PlayAnimateUpdateBar(float destValue)
    {
        if (destValue == currValue)
            return;

        StopAllCoroutines();
        StartCoroutine(AnimateHealthBar(destValue));
    }

    IEnumerator AnimateHealthBar(float dest)
    {
        float diff = currValue - dest;

        int step = 10;
        float inc = diff / step;
        float currInc = currValue;

        // Update pre health bar
        for (int i = 0; i < step; i++)
        {
            yield return new WaitForSeconds(0.01f);
            currInc -= inc;
            //currInc = Mathf.Round(currInc * 100) / 100;
            preHealthBar.fillAmount = currInc;
            currValue = currInc;

            // if dest is already reached
            if (currValue < 0f || currValue > 1f)
                break;
        }
    }

    public void StopCoroutines()
    {
        StopAllCoroutines();
    }
}
