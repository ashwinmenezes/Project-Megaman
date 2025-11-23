using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingMine : MonoBehaviour
{
    public bool isEnabledOnPlay = true;
    public enum ActionOnImpact { Nothing, StartCountdown, Explode }
    public ActionOnImpact actionOnImpact = ActionOnImpact.Nothing;

    public GameObject fallingObj;
    public GameObject landMine;
    public GameObject debris;
    public GameObject dust;

    private void Start()
    {
        landMine.SetActive(false);
        if (!isEnabledOnPlay) gameObject.SetActive(false);
    }

    public void Impact()
    {
        dust.SetActive(false);
        if (actionOnImpact == ActionOnImpact.Explode)    // Explode on impact
        {
            landMine.SetActive(true);
            landMine.GetComponent<LandMineController>().Explode();
        }
        else if (actionOnImpact == ActionOnImpact.StartCountdown)
        {
            debris.SetActive(true);
            LevelManager.instance.cam.CameraShake(0.2f);
            landMine.SetActive(true);
            landMine.GetComponent<LandMineController>().TriggerCountDown();
        }
        else    // Just Enable Mine
        {
            debris.SetActive(true);
            LevelManager.instance.cam.CameraShake(0.2f);
            landMine.SetActive(true);
        }
    }
}
