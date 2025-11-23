using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolBehaviour : StateMachineBehaviour
{
    [Range(1, 100)] public int m_chanceToGoIdle;

    private Transform m_playerPos;
    private EnemyController m_control;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        m_playerPos = GameObject.FindGameObjectWithTag("Player").transform;
        m_control = animator.GetComponent<EnemyController>();

        if (m_control.m_horizontalInput == EnemyController.horizontalInput.Default) // if not moving, move right
        {
            if (m_control.m_isFacingRight)
            {
                m_control.m_horizontalInput = EnemyController.horizontalInput.Right;
            }
            else
            {
                m_control.m_horizontalInput = EnemyController.horizontalInput.Left;
            }            
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //if (Random.Range(1, 1000) < m_chanceToGoIdle)
        //{
        //    animator.SetBool("isPatrolling", false);
        //}

        AutoPilot();
    }

    void AutoPilot()
    {
        // swap directions if blocked
        if (m_control.m_isNearPlatformEdge || m_control.m_isBlockedByObstacle)
        {
            m_control.m_horizontalInput = m_control.m_horizontalInput == EnemyController.horizontalInput.Right ? EnemyController.horizontalInput.Left : EnemyController.horizontalInput.Right;
            if (m_control.m_horizontalInput == EnemyController.horizontalInput.Right)
            {
                m_control.FlipRight();
            }
            else if (m_control.m_horizontalInput == EnemyController.horizontalInput.Left)
            {
                m_control.FlipLeft();
            }
        }

        // move
        m_control.setDirectionAndMove();
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{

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
