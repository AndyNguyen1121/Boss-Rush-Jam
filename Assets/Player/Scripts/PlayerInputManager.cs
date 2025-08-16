using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager instance;
    private PlayerManager playerManager;
    private PlayerControls playerControls;

    [Header("Movement")]
    public Vector2 inputDirection;
    public float horizontalInput;
    public float verticalInput;
    public float deadZone = 0.1f;

    [Header("Input Flags")]
    public bool isShooting = false;
    public bool attackPressed = false;

    [Header("Input Queue")]
    public float defaultQueueTimer = 0.35f;
    public float queueTimer = 0f;
    public bool queueIsActive = false;
    public bool attackInputQueue = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        playerManager = PlayerManager.instance;
    }

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();

            playerControls.MovementMap.Movement.performed += ctx => inputDirection = ctx.ReadValue<Vector2>();
            playerControls.MovementMap.Movement.canceled += ctx => inputDirection = ctx.ReadValue<Vector2>();

            playerControls.ActionMap.Shoot.performed += ctx => isShooting = true;
            playerControls.ActionMap.Shoot.canceled += ctx => isShooting = false;

            playerControls.ActionMap.AttackQueue.performed += ctx => QueueInput(ref attackInputQueue);
        }

        playerControls.Enable();
    }

    private void Update()
    {
        HandleAllInput();
    }

    private void HandleAllInput()
    {
        if (PauseMenuManager.instance.isPaused)
            return;
        HandleMovementInput();
        HandleShootingInput();
        HandleAttackInput();
        HandleQueuedInputs();
    }

    private void HandleMovementInput()
    {
        horizontalInput = inputDirection.x;
        verticalInput = inputDirection.y;

        playerManager.playerAnimationManager.UpdateMovementAnimationParameters(horizontalInput, verticalInput);
    }

    private void HandleShootingInput()
    {
        if (isShooting && !playerManager.isPerformingAction)
        {
           // playerManager.animator.CrossFade("Shoot", 0.1f);
            playerManager.weaponManager.Shoot();
        }
    }

    private void HandleAttackInput()
    {
        if (!attackInputQueue)
        {
            attackPressed = playerControls.ActionMap.Attack.WasPerformedThisFrame();
        }
    }

    private void QueueInput(ref bool queuedInput)
    {
        attackInputQueue = false;

        if (playerManager.isPerformingAction)
        {
            queuedInput = true;
            queueTimer = defaultQueueTimer;
            queueIsActive = true;
        }
    }

    private void ProcessQueuedInput()
    {
        if (attackInputQueue)
        {
            attackPressed = true;
        }
    }

    private void HandleQueuedInputs()
    {
        if (queueIsActive)
        {
            if (queueTimer > 0)
            {
                queueTimer -= Time.deltaTime;
                ProcessQueuedInput();
            }
            else
            {
                attackInputQueue = false;
                queueIsActive = false;
            }
        }
    }
}
