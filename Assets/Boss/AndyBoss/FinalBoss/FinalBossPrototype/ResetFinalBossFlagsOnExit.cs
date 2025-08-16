using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetFinalBossFlagsOnExit : StateMachineBehaviour
{


    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        FinalBossManager manager = animator.GetComponent<FinalBossManager>();
        if (manager != null)
        {
            manager.isPerformingAction = true;
            manager.canMove = true;
            manager.canRotate = true;
            manager.SwitchToDefaultSpeed();
            manager.SwitchToDefaultAcceleration();
            animator.applyRootMotion = false;
            manager.canSetDestination = false;
        }
    }
}

