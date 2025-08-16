using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Physics.GraphicsIntegration;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Random = UnityEngine.Random;


public class FinalBossManager : DamageableTarget
{

    public enum Distance
    {
       Low,
       Medium,
        High
    }

    [Header("Assign in Inspector")]
    public Slider healthSlider;
    public CinemachineImpulseSource camShake;
    public DamageFlash[] flashes;
    public GameObject portal;

    [Header("Auto-Initialized References")]
    public NavMeshAgent agent;
    public Animator animator;
    public PlayerManager playerManager;

    [Header("Posture")]
    public float posture = 100f;
    public float maxPosture = 100f;
    public Slider postureSlider;


    [Header("Pillar Attributes")]
    public GameObject barrier;
    public int numOfPillarsConnected = 0;
    public bool barrierActivated = false;
    public List<BossPillarManager> deactivatedPillars = new();

    [Header("Boss Attributes")]
    public bool isPerformingAction = false;
    public bool canMove = true;
    public bool canRotate = true;
    public bool canSetDestination = true;

    [Header("Attack Settings")]
    public float timeSinceLastAction;
    public float nextCooldown;
    public float minActionCooldown;
    public float maxActionCooldown;
    public float spawnDistance;
    public Transform enemyCenter;

    [Header("Bullets")]
    public GameObject normalBullet;
    public GameObject bouncingBullet;
    public GameObject shockWave;

    [Header("Distances")]
    public float lowDistance;
    public float mediumDistance;
    public Distance playerDistance;

    [Header("Rotations")]
    public float rotateSpeed;

    [Header("Movement")]
    public float initialMoveSpeed;
    public float initialAcceleration;

    [Header("Sound")]
    public AudioClip postureBreak;
    public AudioClip swipeAudio;
    public AudioClip jumpAudio;
    public AudioClip vAttackAudio;
    public AudioClip shockWaveAudio;
    public AudioClip deathSound;

    public bool isStunned = false;

    public Action secondStageActivate;
    public bool secondStageStarted = false;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }
    public override void Start()
    {
        playerManager = PlayerManager.instance;
        agent.updateRotation= false;
        timeSinceLastAction = 0f;
        initialMoveSpeed = agent.speed;
        initialAcceleration = agent.acceleration;
        deathEvent.AddListener(OnDeath);

        secondStageActivate += () => RespawnPillars();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleRotations();
        if (isDead)
            return;

        HandlePillars();
        CheckDistanceToPlayer();
        HandleCooldownTimer();
        HandleAttacks();

        if (!secondStageStarted && health <= (maxHealth * 0.5))
        {
            secondStageStarted = true;
            secondStageActivate?.Invoke();
            
        }
    }
    

    #region Movement
    public void HandleMovement()
    {
        if (!canMove)
        {
            agent.isStopped = true;
            animator.SetFloat("Velocity", 0f);
            return;
        }
        else
        {
            agent.isStopped = false;
        }

        if (!canSetDestination)
            return;

        agent.SetDestination(playerManager.transform.position);
        animator.SetFloat("Velocity", Mathf.Clamp01(agent.velocity.magnitude));
    }

    public void HandleRotations()
    {
        if (!canRotate)
            return;

        Vector3 dirToPlayer = playerManager.transform.position - transform.position;
        dirToPlayer.y = 0f;
        Quaternion desiredDir = Quaternion.LookRotation(dirToPlayer);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredDir, rotateSpeed * Time.deltaTime);
    }

    #endregion
    public void HandlePillars()
    {
        if (numOfPillarsConnected > 0 && !barrierActivated)
        {
            barrier.SetActive(true);
            barrierActivated = true;
            isInvincible = true;
        }
        else if (numOfPillarsConnected <= 0 && barrierActivated)
        {
            barrier.SetActive(false);
            barrierActivated = false;
            isInvincible = false;
            BossStunned();
            camShake.GenerateImpulse(6);
            SoundManager.instance.PlaySoundFXClip(postureBreak, transform.position, 1f, false);
            isStunned = true;
            maxActionCooldown = 1.3f;
        }
    }

    public void RespawnPillars()
    {
        List<BossPillarManager> copyList = deactivatedPillars.ToList();
        foreach (var pillar in copyList)
        {
            pillar.ReactivatePillar();
        }

        Debug.Log("fiin");
    }

    public void AddDeactivatedPillar(BossPillarManager pillar)
    {
        deactivatedPillars.Add(pillar);
    }

    public override void ChangeHealth(float value)
    {
        base.ChangeHealth(value);
        healthSlider.value = 1 - (health / maxHealth);
        

/*        foreach (var flash in flashes)
        {
            flash.ExecuteFlash();
        }*/
    }

    public void ChangePosture(float value)
    {
        posture = Mathf.Clamp(posture + value, 0, maxPosture);
        postureSlider.value = 1 - (posture / maxPosture);
    }

    public override void OnDeath()
    {
        base.OnDeath();
        PlayActionAnimation("BossDeath", false, true);
        portal.SetActive(true);
        PlayerManager.instance.groupComposer.m_Targets[1].target = portal.transform;
        SoundManager.instance.PlaySoundFXClip(deathSound, transform.position, 1f, false);
    }

    public void PlayActionAnimation(string animationName, bool useRootMotion = false, bool isPerformingAction = false, bool canMove = false, bool canRotate = false)
    {
        animator.CrossFade(animationName, 0.1f);
        this.canMove = canMove;
        this.isPerformingAction = isPerformingAction;
        this.canRotate = canRotate;
        animator.applyRootMotion = useRootMotion;
    }

    public void ResetCooldownTimer()
    {
        timeSinceLastAction = 0;
        nextCooldown = Random.Range(minActionCooldown, maxActionCooldown);
    }

    public void HandleCooldownTimer()
    {
        if (isPerformingAction)
            return;

        timeSinceLastAction += Time.deltaTime;
    }

    public void CheckDistanceToPlayer()
    {
        float distance = Vector3.Distance(transform.position, playerManager.transform.position);

        if (distance > mediumDistance)
        {
            playerDistance = Distance.High;
        }
        else if (distance <= mediumDistance &&  distance > lowDistance)
        {
            playerDistance = Distance.Medium;
        }
        else
        {
            playerDistance = Distance.Low;
        }
    }

    #region BossAttacks

    public void HandleAttacks()
    {
        if (timeSinceLastAction < nextCooldown || isPerformingAction)
            return;

        if (playerDistance == Distance.High)
        {
            BulletJumpAttack();
        }
        else if (playerDistance == Distance.Medium)
        {
           /* int i = Random.Range(0, 2);

            switch (i)
            {
                case 0:
                    BossPunch(); break;
                case 1:
                    BasicSwipe(); break;
            };*/

            BasicSwipe();


        }
        else
        {
            int i = Random.Range(0, 3);

            switch (i)
            {
                case 0:
                    BossJumpShockWave(); break;
                case 1:
                    BulletJumpAttack(); break;
                case 2:
                    BasicSwipe(); break;
            };

        }
    }
    public void BasicSwipe()
    {
        if (Vector3.Distance(playerManager.transform.position, transform.position) < 5)
        {
            int i = Random.Range(0, 2);

            switch (i)
            { 
                case 0:
                    PlayActionAnimation("BossAttackSlow", false, true, false, false);
                    break;
                case 1:
                    PlayActionAnimation("BossAttackSlow1", false, true, false, false);
                    break;

            };
            
        }
        else
        {
            int i = Random.Range(0, 3);

            switch (i)
            {
                case 0:
                    PlayActionAnimation("BossAttack", false, true, false, false); break;
                case 1:
                    PlayActionAnimation("BossAttack1", false, true, false, false); break;
                case 2:
                    PlayActionAnimation("BossAttack2", false, true, false, false); break;
            };
        }
    }

    public void BulletJumpAttack()
    {
        PlayActionAnimation("BossJumpAttack", false, true, true, true);
        canSetDestination = false;

        if (isStunned)
        {
            canMove = false;
        }
        Vector3 dir = (playerManager.transform.position - transform.position).normalized;
        Vector3 distanceToOffset;

        if (Vector3.Distance(playerManager.transform.position, transform.position) < 5f) 
            distanceToOffset = transform.position;
        else
            distanceToOffset = playerManager.transform.position - (dir * 5f);
        agent.SetDestination(distanceToOffset);
    }

    public void BossJumpShockWave()
    {
        PlayActionAnimation("BossJump", false, true);
        
    }

    public void BossPunch()
    {
        PlayActionAnimation("BossPunch", false, true);
    }

    public void BossStunned()
    {
        PlayActionAnimation("Stun", false, true);
    }

    public void BoostSpeed(int speed)
    {
        agent.speed = speed;
    }


    public void SwitchToDefaultSpeed()
    {
        agent.speed = initialMoveSpeed;
    }

    public void SwitchToDefaultAcceleration()
    {
        agent.acceleration = initialAcceleration;
    }

    public void ActivateCamShake()
    {
        camShake.GenerateImpulse();
    }

    public void SpiralAttack()
    {
        int bulletCount = 15;  // Number of bullets
        float radius = 5f;  // Radius of the spiral
        float rotationSpeed = 20f;  // How fast the spiral rotates

        for (int i = 0; i < bulletCount; i++)
        {
            // Calculate the angle for each bullet in the spiral
            float angle = i * Mathf.PI * 2 / bulletCount + Time.time * rotationSpeed;  // Make it rotate

            // Calculate the bullet's position in the spiral
            Vector3 bulletPosition = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius) + enemyCenter.position;

            Vector3 direction = (playerManager.transform.position - bulletPosition).normalized;
            direction.y = 0;
            // Create the bullet
            GameObject bullet = Instantiate(normalBullet, bulletPosition, Quaternion.LookRotation(direction));

        }
    }

    public void FanAttack()
    {
        int rows = 5;  // Number of rows
        int columns = 5;  // Number of columns
        float spacing = 2f;  // Spacing between bullets

        // Iterate over rows and columns to create a grid of bullets
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector3 bulletPosition = enemyCenter.position + new Vector3(col * spacing, 0, row * spacing);
                Vector3 directionToPlayer = (playerManager.transform.position - bulletPosition).normalized;
                directionToPlayer.y = 0;
                // Instantiate the bullet
                GameObject bullet = Instantiate(normalBullet, bulletPosition, Quaternion.LookRotation(directionToPlayer));

                BulletManager bulletManager = bullet.GetComponent<BulletManager>();

                if (bulletManager != null)
                {
                    bulletManager.speed = 17f;
                    bulletManager.damage = 1.5f;
                }
 
            }
        }

        SoundManager.instance.PlaySoundFXClip(vAttackAudio, transform.position, 0.8f, false);
    }
    public void SemiCircleAttack(int numBullets)
    {
        float radius = 5f;  // Radius of the spiral

        for (int i = 0; i < numBullets; i++)
        {
            // Calculate the angle for each bullet in the spiral
            float angle = i * (Mathf.PI/2) * 2 / numBullets;  // Make it rotate

            // Calculate the bullet's position in the spiral
            Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Vector3 bulletPosition = enemyCenter.position + enemyCenter.rotation * offset;
            Vector3 dir = bulletPosition - enemyCenter.position;
            dir.y = 0;
            Quaternion lookDir = Quaternion.LookRotation(dir);
            // Create the bullet
            GameObject bullet = Instantiate(normalBullet, bulletPosition, lookDir);



        }

        SoundManager.instance.PlaySoundFXClip(swipeAudio, transform.position, 1.5f, false);
    }

    public void CircleSpreadAttack(int numBullets)
    {
 
        float radius = 5f;  // Radius of the spiral


        for (int i = 0; i < numBullets; i++)
        {
            // Calculate the angle for each bullet in the spiral
            float angle = i * Mathf.PI * 2 / numBullets;  // Make it rotate

            // Calculate the bullet's position in the spiral
            Vector3 bulletPosition = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius) + enemyCenter.position;
            Vector3 dir = bulletPosition - enemyCenter.position;
            dir.y = 0;
            Quaternion lookDir = Quaternion.LookRotation(dir);
            // Create the bullet
            GameObject bullet = Instantiate(normalBullet, bulletPosition, lookDir);

            
 
        }
        SoundManager.instance.PlaySoundFXClip(jumpAudio, transform.position, 0.4f, false);
        camShake.GenerateImpulse(3);

    }

    public void ShockWaveAttack()
    {
        Instantiate(shockWave, enemyCenter.position, Quaternion.identity);
        SoundManager.instance.PlaySoundFXClip(shockWaveAudio, transform.position, 1f, false);
    }

    #endregion

    private void OnDrawGizmos()
    {
/*
        DrawCircle(lowDistance, Color.green);

        DrawCircle(mediumDistance, Color.yellow);*/

    }

    /*private void DrawCircle(float radius, Color color)
    {
        Handles.color = color;
        Handles.DrawWireDisc(transform.position, Vector3.up, radius); // Draws a flat circle on the XZ plane
    }*/
}
