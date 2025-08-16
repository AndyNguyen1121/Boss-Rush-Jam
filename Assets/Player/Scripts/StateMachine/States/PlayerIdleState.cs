using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {

    }
    public override void UpdateState(PlayerStateManager stateManager)
    {
        if (PlayerInputManager.instance.attackPressed &&
            PlayerManager.instance.canAttack &&
            !PlayerManager.instance.isPerformingAction)
        {

           stateManager.SwitchState(stateManager.attack1State);
            
        }
    }
    public override void ExitState(PlayerStateManager stateManager)
    {

    }
}
