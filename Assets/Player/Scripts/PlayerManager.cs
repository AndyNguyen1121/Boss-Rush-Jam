using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    [Header("Assign in Inspector")]
    public WeaponManager weaponManager;
    public DamageFlash damageFlash;
    public GameObject deathMenu;
    public GameObject portal;
    public CinemachineTargetGroup groupComposer;

    [Header("Auto-Initialized References")]
    public CharacterController characterController;
    public PlayerAnimationManager playerAnimationManager;
    public PlayerMovementManager playerMovementManager;
    public PlayerStatsManager playerStatsManager;
    public PlayerStateManager playerStateManager;
    public PlayerSoundManager playerSoundManager;
    public MeshTrail meshTrail;
    public Collider weaponCollider;
    public Animator animator;
    public Camera mainCam;

    [Header("Flags")]
    public bool isPerformingAction = false;
    public bool canAttack = true;
    public bool isDead = false;


    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
           Destroy(gameObject);

        // Auto Initialize References
        characterController = GetComponent<CharacterController>();
        playerAnimationManager = GetComponent<PlayerAnimationManager>();
        playerMovementManager = GetComponent<PlayerMovementManager>();
        playerStatsManager = GetComponent<PlayerStatsManager>();
        playerStateManager = GetComponent<PlayerStateManager>();
        playerSoundManager = GetComponent<PlayerSoundManager>();
        meshTrail = GetComponent<MeshTrail>();
        animator = GetComponent<Animator>();
        mainCam = Camera.main;
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        CheckIfDead();
    }

    public IEnumerator HitStop(float time)
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(time);

        Time.timeScale = 1f;
    }

    public void CheckIfDead()
    {
        if (!isDead && playerStatsManager.health <= 0)
        {
            isDead = true;
            playerAnimationManager.PlayActionAnimation("Death", true, true);
        }
    }

    void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.CompareTag("PowerUp"))
        {
            PowerUpOutline powerUp = hit.gameObject.GetComponent<PowerUpOutline>();
            if (powerUp != null)
            {
                powerUp.ActivatePowerUp(this);
            }
        }
    }
}
