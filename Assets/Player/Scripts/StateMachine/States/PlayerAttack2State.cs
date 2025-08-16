using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack2State : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.playerManager.playerAnimationManager.PlayActionAnimation("Attack2", true, true, false, true, true);
    }
    public override void UpdateState(PlayerStateManager stateManager)
    {
        if (PlayerInputManager.instance.attackPressed &&
            PlayerManager.instance.canAttack &&
            !PlayerManager.instance.isPerformingAction)
        {
            stateManager.SwitchState(stateManager.attack3State);
        }
    }
    public override void ExitState(PlayerStateManager stateManager)
    {

    }
}
