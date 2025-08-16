using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementManager : MonoBehaviour
{
    public PlayerManager playerManager;
    public LayerMask whatIsGround;
    public Vector3 offset;

    [Header("Adjustments")]
    public GameObject hand;
    public Vector3 requiredHitPoint;
    public Vector3 cameraFlattenedRightDir;
    public Vector3 cameraFlattenedForwardDir;
    public Vector3 adjustedMovementDirection;

    [Header("Movement Attributes")]
    public float speed;
    public float verticalSpeedMultiplier = 1.5f;
    public float gravity = -4f;

    [Header("Rotation Attributes")]
    public float rotationSpeed = 5f;
    public Vector3 desiredDir;
    public Quaternion desiredPlayerRotation;

    [Header("Dash Attributes")]
    public float dashTime;
    public float dashSpeed;
    public float dashStaminaCost = -10f;

    [Header("Flags")]
    public bool canMove = true;
    public bool canRotate = true;

    [Range(0f, 1f)]
    public float volume;

    void Start()
    {
        playerManager = PlayerManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseMenuManager.instance.isPaused)
            return; 

        HandleAllGroundedMovement();
        HandleRotations();
        HandleDash();
    }

    private void HandleAllGroundedMovement()
    {
        if (!canMove)
            return; 

        Vector3 desiredVelocity;
        if (PlayerInputManager.instance.inputDirection != Vector2.zero)
        {
            cameraFlattenedRightDir = playerManager.mainCam.transform.right;
            cameraFlattenedRightDir.y = 0f;
            cameraFlattenedRightDir.Normalize();

            cameraFlattenedForwardDir = playerManager.mainCam.transform.forward;
            cameraFlattenedForwardDir.y = 0f;
            cameraFlattenedForwardDir.Normalize();

            adjustedMovementDirection = (cameraFlattenedRightDir * PlayerInputManager.instance.horizontalInput);
            adjustedMovementDirection += (cameraFlattenedForwardDir * PlayerInputManager.instance.verticalInput);
            
            desiredVelocity = adjustedMovementDirection.normalized;
            desiredVelocity *= speed;

            desiredVelocity.y = gravity;

            playerManager.characterController.Move(desiredVelocity * Time.deltaTime);
        }
        else
        {
            desiredVelocity = new Vector3(0f, gravity, 0f);
            playerManager.characterController.Move(desiredVelocity * Time.deltaTime);
        }
    }

    private void HandleRotations()
    {
        if (!canRotate)
            return;

        Ray mouseRay = playerManager.mainCam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

       
        if (Physics.Raycast(mouseRay, out hit, Mathf.Infinity, whatIsGround))
        {
            Vector3 playerHeight = new Vector3(hit.point.x, hand.transform.position.y + offset.y, hit.point.z);

            float length = Vector3.Distance(playerHeight, hit.point);

            int deg = 30;

            float rad = deg * Mathf.Deg2Rad;

            float hypo = length / (Mathf.Sin(rad));

            float distanceFromCamera = hit.distance;

            if (hand.transform.position.y > hit.point.y)
            {
                requiredHitPoint = mouseRay.GetPoint(distanceFromCamera - hypo);
            }
            else if (hand.transform.position.y > hit.point.y)
            {
                requiredHitPoint = mouseRay.GetPoint(distanceFromCamera + hypo);
            }
            else
            {
                requiredHitPoint = mouseRay.GetPoint(distanceFromCamera);
            }

            desiredDir = requiredHitPoint - transform.position;

            desiredDir.y = 0f;

            desiredPlayerRotation = Quaternion.LookRotation(desiredDir);
            transform.forward = desiredDir;
        }
   

       

    }

    public void HandleDash()
    {
        if (!canMove) 
            return;

        if (Input.GetKeyDown(KeyCode.Space) && playerManager.playerStatsManager.stamina > 0)
        {
            StartCoroutine(ExecuteDash(dashTime, adjustedMovementDirection, dashSpeed));
            SoundManager.instance.PlaySoundFXClip(playerManager.playerSoundManager.dash, transform.position, volume, true, 0.05f);
            playerManager.playerStatsManager.ChangeStamina(dashStaminaCost);
            playerManager.meshTrail.AttemptToExecuteDash();
        }
    }

    public IEnumerator ExecuteDash(float dashDuration, Vector3 direction, float speed)
    {
        float timeElapsed = 0f;
        playerManager.playerStatsManager.isInvincible = true;

        while (timeElapsed < dashDuration)
        {
            if (PlayerInputManager.instance.inputDirection == Vector2.zero)
            {
                playerManager.characterController.Move(transform.forward * speed * Time.deltaTime);
            }
            else
            {
                playerManager.characterController.Move(direction * speed * Time.deltaTime);
            }
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        playerManager.playerStatsManager.isInvincible = false;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawRay(hand.transform.position + offset, transform.forward * 20);

        if (playerManager != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(playerManager.mainCam.transform.position, playerManager.mainCam.transform.forward * 100f);
        }


    }


}
