using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Floor Falling Animation")]
    public CameraFollow cam;
    public GameObject floorFalling_button;
    public GameObject fallingFloor;
    public Rigidbody2D fallingFloor_rb;
    public float rigidbodyGravity = 3f;

    public static LevelManager instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        cam = Camera.main.GetComponent<CameraFollow>();
    }

    #region Floor Falling Animation
    public void PlayFloorFallAnimation()
    {
        floorFalling_button.SetActive(false);
        StartCoroutine(DoFloorFallingAnimation());
    }

    IEnumerator DoFloorFallingAnimation()
    {
        cam.cameraShake = true;

        fallingFloor.transform.localScale = new Vector3(
                19.8f,
                fallingFloor.transform.localScale.y,
                fallingFloor.transform.localScale.z);

        fallingFloor_rb.constraints = RigidbodyConstraints2D.None;
        fallingFloor_rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        fallingFloor_rb.gravityScale = rigidbodyGravity;

        for (int i = 0; i < 10; i++)
        {
            fallingFloor.transform.localScale = new Vector3(
                fallingFloor.transform.localScale.x - (1/10 * 2),
                fallingFloor.transform.localScale.y,
                fallingFloor.transform.localScale.z);
            yield return new WaitForSeconds(0.1f);
        }

        fallingFloor.transform.localScale = new Vector3(
                18f,
                fallingFloor.transform.localScale.y,
                fallingFloor.transform.localScale.z);
        
        cam.cameraShake = false;
        fallingFloor_rb.isKinematic = true;
    }

    #endregion

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
