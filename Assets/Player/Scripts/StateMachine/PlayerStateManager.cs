using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    
    [Header("Auto-Initialized References")]
    public PlayerManager playerManager;

    [Header("States")]
    public PlayerBaseState currentState;
    public PlayerIdleState playerIdleState = new PlayerIdleState();
    public PlayerAttack1State attack1State = new PlayerAttack1State();
    public PlayerAttack2State attack2State = new PlayerAttack2State();
    public PlayerAttack3State attack3State = new PlayerAttack3State();

    // Start is called before the first frame update
    void Start()
    {
        playerManager = PlayerManager.instance;
        currentState = playerIdleState;
        currentState.EnterState(this);
    }

    // Update is called once per frame
    void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(PlayerBaseState state)
    {
        currentState.ExitState(this);
        currentState = state;
        currentState.EnterState(this);
    }
}
