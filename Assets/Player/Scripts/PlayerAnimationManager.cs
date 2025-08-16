using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationManager : MonoBehaviour
{
    public PlayerManager playerManager;
    public Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        playerManager = PlayerManager.instance;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateMovementAnimationParameters(float horizontalInput, float verticalInput)
    {
        if (PlayerInputManager.instance.inputDirection != Vector2.zero)
        {
            Vector3 localDirectionFromMouse = transform.InverseTransformDirection(playerManager.playerMovementManager.adjustedMovementDirection);

            localDirectionFromMouse.y = 0f;
            localDirectionFromMouse.Normalize();


            animator.SetFloat("vertical", localDirectionFromMouse.z, 1, 6f * Time.deltaTime);
            animator.SetFloat("horizontal", localDirectionFromMouse.x, 1, 6f * Time.deltaTime);
        }
        else
        {

            animator.SetFloat("vertical", 0, 1, 6f * Time.deltaTime);
            animator.SetFloat("horizontal", 0, 1, 6f * Time.deltaTime);
        }

    }

    public void PlayActionAnimation(
       string animationName,
       bool isPerformingAction,
       bool applyRootMotion = true,
       bool rotateTowardsPlayerInput = false,
       bool canRotate = false,
       bool canMove = false)
    {

        if (rotateTowardsPlayerInput && PlayerInputManager.instance.inputDirection != Vector2.zero)
        {
            Vector3 playerDirection = playerManager.playerMovementManager.cameraFlattenedRightDir * PlayerInputManager.instance.inputDirection.x;
            playerDirection += playerManager.playerMovementManager.cameraFlattenedForwardDir * PlayerInputManager.instance.inputDirection.y;

            playerDirection.y = 0;
            playerDirection.Normalize();

            StartCoroutine(SlerpDuringAction(Quaternion.LookRotation(playerDirection), 0.5f));
            //playerManager.transform.rotation = Quaternion.LookRotation(playerDirection);
        }
        animator.CrossFade(animationName, 0.1f);
        playerManager.isPerformingAction = isPerformingAction;
        playerManager.playerMovementManager.canMove = canMove;
        playerManager.playerMovementManager.canRotate = canRotate;
        animator.applyRootMotion = applyRootMotion;
    }
    public IEnumerator SlerpDuringAction(Quaternion rotation, float dampTime)
    {
        float timer = 0;

        while (timer < dampTime)
        {
            playerManager.transform.rotation = Quaternion.Slerp(playerManager.transform.rotation, rotation, timer / dampTime);
            timer += Time.deltaTime;
            yield return null;
        }

    }

    private void OnAnimatorMove()
    {
        if (animator.applyRootMotion)
        {

            Vector3 velocity = animator.deltaPosition;
            velocity.y += playerManager.playerMovementManager.gravity * Time.deltaTime;

            playerManager.characterController.Move(velocity);

        }
    }

    #region Animation Events

    public void ActivateIsPerformingAction()
    {
        playerManager.isPerformingAction = true;
    }
    public void DeactivateIsPerformingAction()
    {
        playerManager.isPerformingAction = false;
    }

    public void ActivateCanAttack()
    {
        playerManager.canAttack = true;
    }
    public void DeactivateCanAttack()
    {
        playerManager.canAttack = false;
    }

    public void ActivateWeaponCollider()
    {
        playerManager.weaponCollider.enabled = true;
    }

    public void DeactivateWeaponCollider()
    {
        playerManager.weaponCollider.enabled = false;  
    }

    public void SetCanRotateToTrue()
    {
        playerManager.playerMovementManager.canRotate = true;
    }

    public void SetCanRotateToFalse()
    {
       playerManager.playerMovementManager.canRotate = false;
    }

    #endregion

}
