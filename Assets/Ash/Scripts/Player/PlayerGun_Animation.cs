using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGun_Animation : MonoBehaviour
{
    public float clipsRotMaxSpeed = 600f;
    public float clipsRotAcc = 300f;
    public float clipsRotSpeed = 0f;
    public float clipsRotBaseSpeed = 300f;
    public float spinTimer = 0f;
    public float spinTimerMax = 0.3f;

    public Transform ClipsParent;
    public LineRenderer line;
    public GameObject cylinder;
    public ParticleSystem sourceParticle;
    public ParticleSystem particleEffect;

    bool showLaser = false;

    public Vector3 direction;
    public Vector3 hit;
    public float distance;

    Animation anim;

    public enum WindState { Default, WindUp, WindDown }
    public WindState windState = WindState.Default;

    // Start is called before the first frame update
    void Start()
    {
        clipsRotSpeed = clipsRotBaseSpeed;
        anim = GetComponent<Animation>();

        anim.Play("PlayerGun_WindUp");
        cylinder.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (windState == WindState.Default)
        {
            // Base rotation
            clipsRotSpeed = clipsRotBaseSpeed;
            float yRot = ClipsParent.localEulerAngles.y + (Time.deltaTime * clipsRotSpeed);
            ClipsParent.localEulerAngles = new Vector3(ClipsParent.localEulerAngles.x, yRot, ClipsParent.localEulerAngles.z);
        }
        else if (windState == WindState.WindUp)
        {
            // Calculate Clips Rotation
            float yRot = ClipsParent.localEulerAngles.y + (Time.deltaTime * clipsRotSpeed);
            ClipsParent.localEulerAngles = new Vector3(ClipsParent.localEulerAngles.x, yRot, ClipsParent.localEulerAngles.z);
            spinTimer += Time.deltaTime;
            clipsRotSpeed = clipsRotAcc * spinTimer;

            if (spinTimer > spinTimerMax / 2f)  // if windup is greater than 1/2 point
            {
                cylinder.SetActive(true);
            }

            if (spinTimer > spinTimerMax)
            {
                windState = WindState.WindDown;
                showLaser = true;
            }
        }
        else if (windState == WindState.WindDown)
        {
            // Calculate Clips Rotation
            float yRot = ClipsParent.localEulerAngles.y + (Time.deltaTime * clipsRotSpeed);
            ClipsParent.localEulerAngles = new Vector3(ClipsParent.localEulerAngles.x, yRot, ClipsParent.localEulerAngles.z);
            
            spinTimer -= Time.deltaTime;
            clipsRotSpeed = clipsRotAcc * spinTimer;
            if (clipsRotSpeed < clipsRotBaseSpeed)
            {
                clipsRotSpeed = clipsRotBaseSpeed;
                spinTimer = 0f;
                windState = WindState.Default;
                cylinder.SetActive(false);
            }
        }
    }

    public void PlayShootingAnimation()
    {
        windState = WindState.WindUp;
        particleEffect.Play();
        sourceParticle.Play();
    }
}
