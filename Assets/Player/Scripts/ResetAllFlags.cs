using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetAllFlags : StateMachineBehaviour
{
    //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerManager playerManager = PlayerManager.instance;

        if (playerManager != null)
        {
            playerManager.isPerformingAction = false;
            playerManager.playerMovementManager.canMove = true;
            playerManager.playerMovementManager.canRotate = true;
            playerManager.playerStateManager.SwitchState(playerManager.playerStateManager.playerIdleState);
        }
    }


}
