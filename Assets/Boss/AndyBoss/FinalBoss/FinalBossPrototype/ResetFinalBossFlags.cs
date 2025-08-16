using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetFinalBossFlags : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        FinalBossManager manager = animator.GetComponent<FinalBossManager>();
        if (manager != null)
        {
            manager.isPerformingAction = false;
            manager.canMove = true;
            manager.canRotate = true;
            manager.SwitchToDefaultSpeed();
            manager.SwitchToDefaultAcceleration();
            animator.applyRootMotion = false;
            manager.canSetDestination = true;
            manager.ResetCooldownTimer();
            manager.isStunned = false;
        }
    }

}
