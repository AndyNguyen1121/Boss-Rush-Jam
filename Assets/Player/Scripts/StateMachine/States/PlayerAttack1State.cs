using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack1State : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.playerManager.playerAnimationManager.PlayActionAnimation("Attack1", true, true, false, true, true);
    }
    public override void UpdateState(PlayerStateManager stateManager)
    {
        if (PlayerInputManager.instance.attackPressed &&
            PlayerManager.instance.canAttack &&
            !PlayerManager.instance.isPerformingAction)
        {
            stateManager.SwitchState(stateManager.attack2State);
        }
    }
    public override void ExitState(PlayerStateManager stateManager)
    {

    }
}
