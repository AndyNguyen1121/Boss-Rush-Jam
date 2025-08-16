using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack3State : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.playerManager.playerAnimationManager.PlayActionAnimation("Attack3", true, true, false, true, true);
    }
    public override void UpdateState(PlayerStateManager stateManager)
    {

    }
    public override void ExitState(PlayerStateManager stateManager)
    {

    }
}
