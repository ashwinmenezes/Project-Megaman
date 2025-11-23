using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sebastian;
using Brackeys;

public class EnemyController : MonoBehaviour
{
    #region VARIABLES
    public bool CanMove = true;
    public bool CanJump = true;
    public bool CanDropLedge = true;
    public bool CanRotateGun = true;
    public bool CanShoot = true;
    public bool CanMelee = true;

    public enum horizontalInput { Default, Left, Right }
    public enum jumpInput { Default, JumpDown, JumpUp }
    public enum verticalInput { Default, Up, Down }

    [Header("Movement Controls")]
    public horizontalInput m_horizontalInput = horizontalInput.Default;
    public jumpInput m_jumpInput = jumpInput.Default;
    public verticalInput m_verticalInput = verticalInput.Default;
    public bool m_isNearPlatformEdge = false;
    public bool m_isBlockedByObstacle = false;
    public bool m_isFacingRight = true;
    public bool m_isJumping = false;
    public bool m_isDroppingLedge = false;

    EntityPhysicsManager m_player;
    Animator m_animator;
    Vector2 m_directionalInput = new Vector2(0f, 0f);

    int m_jumpFrameCount = 0;
    int m_jumpFrameCountMax = 4;
    //int m_chanceToJumpWhenBlocked = 50;

    //[Header("Ground Detection")]
    //public Transform m_groundDetection;
    //public float m_rayDistance_down = 2f;
    //public float m_rayDistance_right = 2f;

    [Header("Player Detection")]
    public float m_minDistanceToPlayer = 1f;
    public float m_minPlayerPosThreshold = 5f;
    public bool m_isVisible = false;
    EnemyPathfinding enemyPathfinding;
    //private Transform m_playerPos;

    [Header("Attacking")]
    public float attackDamage;
    bool isAttackOnCooldown = false;
    float AttackCooldownTimer = 0f;
    public float AttackCooldownTimerMax = 3f;
    public Gun gun;
    public Transform gunPivot;

    float tempMoveSpeed = 0f;
    #endregion

    #region UNITY
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<EnemyPathfinding>().target = GameObject.FindGameObjectWithTag("Player").transform;

        m_player = GetComponent<EntityPhysicsManager>();
        m_animator = GetComponent<Animator>();

        tempMoveSpeed = m_player.moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        //isNearPlatformEdge();
        //isBlockedByObstacle();

        if (m_isVisible)    // if visible, search for player
        {
            SearchForPlayer();
        }

        // Jump Controls
        if (m_jumpInput == jumpInput.JumpUp)
        {
            if (m_jumpFrameCount < m_jumpFrameCountMax){
                m_jumpFrameCount++;
            }
            else{
                m_jumpFrameCount = 0;
                m_player.OnJumpInputUp();
                m_jumpInput = jumpInput.Default;
            }
        }
        if (m_jumpInput == jumpInput.JumpDown)
        {
            m_player.OnJumpInputDown();
            //m_jumpInput = jumpInput.JumpUp;
        }

        // attack cooldown
        if (isAttackOnCooldown)
        {
            AttackCooldownTimer += Time.deltaTime;
            if (AttackCooldownTimer > AttackCooldownTimerMax)
            {
                AttackCooldownTimer = 0f;
                isAttackOnCooldown = false;
            }
        }

    }

    private void OnBecameVisible()
    {
        m_isVisible = true;
    }
    #endregion

    void SearchForPlayer()
    {
        // Pursue player
        if (!m_animator.GetBool("isSeen"))
            m_animator.SetBool("isSeen", true);
    }

    public void setDirectionAndMove()
    {
        if (!CanMove)
            m_player.moveSpeed = 0f;
        else
            m_player.moveSpeed = tempMoveSpeed;

        // HANDLE VERTICAL MOVEMENT
        if (m_verticalInput == verticalInput.Default)   // if no vertical input, do nothing
        {
            m_directionalInput = new Vector2(m_directionalInput.x, 0f);
        }
        else if (m_verticalInput == verticalInput.Up)   // if up action
        {
            m_directionalInput = new Vector2(m_directionalInput.x, 1f);
        }
        else if (m_verticalInput == verticalInput.Down)  // if down action
        {
            m_directionalInput = new Vector2(m_directionalInput.x, -1f);
        }

        // HANDLE HORIZONTAL MOVEMENT
        if (m_horizontalInput == horizontalInput.Default)   // if default, stop moving
        {
            m_directionalInput = new Vector2(0f, m_directionalInput.y);
            m_player.SetDirectionalInput(m_directionalInput);
            return;
        }

        // set horiztonal direction and move
        m_directionalInput = m_horizontalInput == horizontalInput.Right ? new Vector2(1f, m_directionalInput.y) : new Vector2(-1f, m_directionalInput.y);
        m_player.SetDirectionalInput(m_directionalInput);

        // set directional bools
        if (m_horizontalInput == horizontalInput.Right)
        {
            m_isFacingRight = true;
        }
        else if (m_horizontalInput == horizontalInput.Left)
        {
            m_isFacingRight = false;
        }

        // flip if direction changed
        if (m_horizontalInput == horizontalInput.Right && !m_isFacingRight)
        {
            FlipRight();
        }
        else if (m_horizontalInput == horizontalInput.Right && !m_isFacingRight)
        {
            FlipLeft();
        }
    }

    #region AUX METHODS
    public void Shoot()
    {
        if (!CanShoot) return;

        if (!isAttackOnCooldown)
        {
            gun.ShootLemon(attackDamage);
            isAttackOnCooldown = true;
        }
    }

    public void Jump(float time = -1f)
    {
        if (!CanJump) return;

        if (m_isJumping)
            return;

        m_isJumping = true;
        StartCoroutine(DoJump(time));
    }

    IEnumerator DoJump(float time = -1)
    {
        // if frames is not specified, do a max jump
        if (time == -1f)
            time = 0.5f; // max time

        m_jumpInput = jumpInput.JumpDown;
        yield return new WaitForSeconds(time);
        m_jumpInput = jumpInput.JumpUp;

        m_isJumping = false;
        yield return null;
    }

    public void DropLedge()
    {
        if (!CanDropLedge) return;

        if (m_isDroppingLedge)
            return;

        m_isDroppingLedge = true;
        StartCoroutine(DoDropLedge());
    }

    IEnumerator DoDropLedge()
    {
        m_verticalInput = verticalInput.Down;
        m_directionalInput = new Vector2(0f, -1f);  // stop horizontal movement and drop down
        m_player.SetDirectionalInput(m_directionalInput);

        m_jumpInput = jumpInput.JumpDown;
        m_jumpInput = jumpInput.JumpUp;
        m_verticalInput = verticalInput.Default;

        m_isDroppingLedge = false;
        yield return null;
    }

    public void FlipRight()
    {
        m_player.FlipRight();
        m_isFacingRight = true;
    }

    public void FlipLeft()
    {
        m_player.FlipLeft();
        m_isFacingRight = false;
    }

    public void RotateGun(float value)
    {
        if (!CanRotateGun) return;
        //Debug.Log("RotateGun( " + value + " )");
        gunPivot.eulerAngles = new Vector3(gunPivot.eulerAngles.x, gunPivot.eulerAngles.y, 90f * value);
    }

    public void Melee()
    {
        if (!isAttackOnCooldown)   // if not on attack cooldown, try to attack player
        {
            m_minDistanceToPlayer = 0.3f;
            m_minPlayerPosThreshold = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (CanMelee)
        {
            if (collision.gameObject.GetComponent<PlayerController>())  // if attack is successful
            {
                collision.GetComponent<Health>().Damage(5f);
                m_minDistanceToPlayer = 1f;
                m_minPlayerPosThreshold = 0f;
                isAttackOnCooldown = true;
            }
        }
    }

    /// <summary>
    /// Checks if entity is about to fall off an edge
    /// </summary>
    //void isNearPlatformEdge()
    //{
    //    RaycastHit2D groundInfo = Physics2D.Raycast(m_groundDetection.position, Vector2.down, m_rayDistance_down);
    //    m_isNearPlatformEdge = !groundInfo.collider;

    //    Debug.DrawRay(m_groundDetection.position, Vector2.down, Color.green);
    //}

    /// <summary>
    /// Checks if entity's current path is blocked by an object
    /// </summary>
    //void isBlockedByObstacle()
    //{
    //    if (m_isFacingRight)
    //    {
    //        RaycastHit2D wallInfo = Physics2D.Raycast(m_groundDetection.position, Vector2.right, m_rayDistance_right);
    //        m_isBlockedByObstacle = (wallInfo && wallInfo.collider.gameObject.layer == 9);
    //        Debug.DrawRay(m_groundDetection.position, Vector2.right, Color.green);
    //    }
    //    else
    //    {
    //        RaycastHit2D wallInfo = Physics2D.Raycast(m_groundDetection.position, Vector2.left, m_rayDistance_right);
    //        m_isBlockedByObstacle = (wallInfo && wallInfo.collider.gameObject.layer == 9);
    //        Debug.DrawRay(m_groundDetection.position, Vector2.left, Color.green);
    //    }
    //}
    #endregion
}
