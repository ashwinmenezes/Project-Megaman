using UnityEngine;
using System.Collections;
using Brackeys;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

namespace Sebastian
{
    [RequireComponent(typeof(EntityPhysicsManager))]
    public class PlayerController : MonoBehaviour
    {
        EntityPhysicsManager player;
        public float damage;
        public Gun gun;
        public Transform gunPivot;

        public VolumeProfile profile;
        Vignette vignette;
        Coroutine doDmgEffect;

        GameObject playerInputUI;
        public Transform SmokeEffectOrientation;
        public GameObject wallSlidingSmokeEffect;

        void Start()
        {
            player = GetComponent<EntityPhysicsManager>();
            playerInputUI = GameObject.Find("PlayerInputUI");

            if (Application.isEditor)
                playerInputUI.SetActive(false);
            else
                playerInputUI.SetActive(true);

            vignette = profile.components[1] as Vignette;
            toggleDamagedEffect(false);
        }

        void Update()
        {
            Vector2 directionalInput = Vector2.zero;
            
            // Movement
            if (Application.isEditor) {
                directionalInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                player.SetDirectionalInput(directionalInput);

                // Jumping
                if (Input.GetButtonDown("Jump"))
                {
                    player.OnJumpInputDown();
                }

                if (Input.GetButtonUp("Jump"))
                {
                    player.OnJumpInputUp();
                }

                // Shooting
                if (Input.GetButtonDown("Fire1"))
                {
                    gun.ShootLemon(damage);
                }

            } else {
                directionalInput = new Vector2(JoystickController.instance.moveDirection.x, JoystickController.instance.moveDirection.y);
                player.SetDirectionalInput(directionalInput);
            }

            // Ducking
            //if (directionalInput.y == -1f)
            //{
            //    Debug.Log("Duck!");
            //}

            // Rotate gun
            if (directionalInput.y == 1f)
            {
                gunPivot.eulerAngles = new Vector3(gunPivot.eulerAngles.x, gunPivot.eulerAngles.y, 90f * 1f);
            }
            else if (directionalInput.y == 0)
            {
                gunPivot.eulerAngles = new Vector3(gunPivot.eulerAngles.x, gunPivot.eulerAngles.y, 90f * 0f);
            }

            // Wall Sliding Smoke Effect
            if (player.wallSliding)
            {
                if (!wallSlidingSmokeEffect.activeSelf)
                    wallSlidingSmokeEffect.SetActive(true);
                
                if (player.wallDirX == -1)
                    SmokeEffectOrientation.transform.eulerAngles = new Vector3(0f, 0f, 0f);
                else if (player.wallDirX == 1)
                    SmokeEffectOrientation.transform.eulerAngles = new Vector3(0f, 180f, 0f);
            }
            else
            {
                if (wallSlidingSmokeEffect.activeSelf)
                    wallSlidingSmokeEffect.SetActive(false);
            }
        }

        public void OnJumpButtonDown()
        {
            player.OnJumpInputDown();
        }

        public void OnJumpButtonUp()
        {
            player.OnJumpInputUp();
        }

        public void OnShootButtonDown()
        {
            gun.ShootLemon(damage);
        }

        public void toggleDamagedEffect(bool state)
        {

            if (state)
            {
                vignette.intensity.value = 0.4f;
            }
            else
            {
                vignette.intensity.value = 0f;
            }

            //if (doDmgEffect != null)
            //    StopCoroutine(doDmgEffect);

            //doDmgEffect = StartCoroutine(doToggleDamageEffect(state));
        }

        IEnumerator doToggleDamageEffect(bool state)
        {
            if (state)
            {
                for (int i = 0; i < 10; i++)
                {
                    vignette.intensity.value = i/10 * 0.4f;
                    yield return new WaitForSeconds(0.1f);
                }
            }
            else
            {
                for (int i = 10; i > 0; i--)
                {
                    vignette.intensity.value = i/10 * 0.4f;
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
    }
}