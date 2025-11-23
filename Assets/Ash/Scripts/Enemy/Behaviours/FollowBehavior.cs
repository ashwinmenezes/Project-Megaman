using Sebastian;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowBehavior : StateMachineBehaviour
{
    private Transform m_playerPos;
    private EnemyController m_control;
    private EnemyPathfinding m_pathfinder;

    private EntityPhysicsManager player;

    public Vector2 dirToPlayer;
    Vector2 nne = new Vector2(0.25f, 0.75f);
    Vector2 ne = new Vector2(0.5f, 0.5f);
    Vector2 nee = new Vector2(0.75f, 0.25f);
    Vector2 see = new Vector2(0.75f, -0.25f);
    Vector2 se = new Vector2(-0.5f, -0.5f);
    Vector2 sse = new Vector2(0.25f, -0.75f);

    public LayerMask rayToPlayerMask;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        m_playerPos = GameObject.FindGameObjectWithTag("Player").transform;
        m_control = animator.GetComponent<EnemyController>();
        m_pathfinder = m_control.GetComponent<EnemyPathfinding>();

        player = m_playerPos.GetComponent<EntityPhysicsManager>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // If player is too far
        if (Vector2.Distance(m_control.transform.position, m_playerPos.position) > (m_control.m_minDistanceToPlayer + m_control.m_minPlayerPosThreshold))
        {
            ChangeDirection();
        }
        else
        {
            m_control.m_horizontalInput = EnemyController.horizontalInput.Default;
            m_control.setDirectionAndMove();
        }

        GetPlayerLineOfSight();
    }

    void ChangeDirection()
    {
        Vector2 dirToMove = m_pathfinder.dirToNextWaypoint;

        // HANDLE HORIZONTAL MOVEMENT
        if (dirToMove.x > 0.5f)     // if next waypoint is on the right side
        {
            m_control.m_horizontalInput = EnemyController.horizontalInput.Right;
            m_control.setDirectionAndMove();
        }
        else if (dirToMove.x < -0.5f)     // if next waypoint is on the left side
        {
            m_control.m_horizontalInput = EnemyController.horizontalInput.Left;
            m_control.setDirectionAndMove();
        }

        // HANDLE VERTICAL MOVEMENT
        if (dirToMove.y > 0.5f && dirToPlayer.y > 0.5f)     // if next waypoint is above
        {
            if (Mathf.Abs(dirToMove.x) < Mathf.Abs(dirToMove.y) + 0.1f)  // check if X value is less than Y, prioritize horizontal movement over jumping
            {
                if (!m_control.m_isJumping)
                {
                    //Debug.Log("Jump! " + dirToMove + " " + dirToPlayer);
                    m_control.Jump(UnityEngine.Random.Range(0.01f, 0.5f));
                }
            }
        }
        if (dirToMove.y < -0.77f)     // if next waypoint is below
        {
            float xDiff = m_control.transform.position.x - m_playerPos.position.x;    // horizontal player-enemy difference
            float yDiff = m_control.transform.position.y - m_playerPos.position.y;    // vertical player-enemy difference
            //if (Mathf.Abs(dirToMove.x) > Mathf.Abs(dirToMove.y))   // if Y value is greater than X, prioritize dropping ledges over horizontal movement
            if (Mathf.Abs(yDiff) > Mathf.Abs(xDiff))    // if vertical difference is greater than horizontal difference
            {
                m_control.DropLedge();
            }
        }
    }

    void GetPlayerLineOfSight()
    {
        Vector2 d = (m_playerPos.position - m_control.transform.position).normalized;
        dirToPlayer = new Vector2(Mathf.Abs((float)Math.Round(d.x, 2)), (float)Math.Round(d.y, 2));

        if (Vector2_FallsInRange(dirToPlayer, nne, Vector2.up))   // if player is between north-north-east and north
        {
            // Look north
            m_control.RotateGun(1);
        }
        else if (Vector2_FallsInRange(dirToPlayer, nne, ne))  // if player is between north-north-east and north-east
        {
            // Look north-east
            m_control.RotateGun(0.5f);
        }
        else if (Vector2_FallsInRange(dirToPlayer, sse, se))  // if player is between south-south-east and south-east
        {
            // Look south-east
            m_control.RotateGun(-0.5f);
        }
        else if (Vector2_FallsInRange(dirToPlayer, sse, Vector2.down))   // if player is between south-south-east and south
        {
            // Look south
            m_control.RotateGun(-1);
        }
        else  // if player is between north-east and south-east
        {
            // Look east
            m_control.RotateGun(0);
        }

        // check if self is visible (within camera bounds) before shooting
        if (m_control.m_isVisible)
        {
            if (m_control.CanShoot)
            {
                m_control.Shoot();
            }
            if (m_control.CanMelee)
            {
                m_control.Melee();
            }
        }
    }

    bool float_FallsInRange(float value, float a, float b)
    {
        if (a > b)  // if A is greater than B
        {
            return value <= a && value >= b;
        }
        else    // if B is greater than A
        {
            return value >= a && value <= b;
        }
    }

    bool Vector2_FallsInRange(Vector2 value, Vector2 a, Vector2 b)
    {
        return float_FallsInRange(value.x, a.x, b.x) && float_FallsInRange(value.y, a.y, b.y);
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{

    //}

    //void Move()
    //{
    //    if (!m_isBlockedByObstacle) // if not blocked by obstacle
    //    {
    //        setDirectionAndMove();
    //    }
    //    else // if obstacle
    //    {
    //        if ((m_isFacingRight && m_horizontalInput == horizontalInput.Left)) // if obstacle is on the right side, and left input
    //        {
    //            setDirectionAndMove();
    //        }
    //        else if (!m_isFacingRight && m_horizontalInput == horizontalInput.Right) // if obstacle is on the left side, and right input
    //        {
    //            setDirectionAndMove();
    //        }
    //        else if (m_horizontalInput == horizontalInput.Default) // if no input
    //        {
    //            setDirectionAndMove();
    //        }
    //        else
    //        {
    //            if (Random.Range(1, 1000) < m_chanceToJumpWhenBlocked)
    //            {  //  randomly try jumping forward
    //                if (m_isFacingRight)
    //                    m_horizontalInput = horizontalInput.Right;
    //                else if (!m_isFacingRight)
    //                    m_horizontalInput = horizontalInput.Left;
    //                m_jumpInput = jumpInput.JumpDown;
    //                setDirectionAndMove();
    //            }
    //            else
    //            {  // Stop moving
    //                m_horizontalInput = horizontalInput.Default;
    //            }
    //        }
    //    }
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
