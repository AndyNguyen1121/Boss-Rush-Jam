using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using UnityEngine.UI;
using Cinemachine;


public class WizardBossManager : DamageableTarget
{
    public enum Distance
    {
        Low,
        Medium,
        High
    }
   
    [Header("References")]
    public PlayerManager playerManager;
    public DamageFlash flash;
    public Transform enemyCenter;
    public GameObject normalBullet;
    public GameObject shockWave;
    public GameObject laserPrefab;
    public NavMeshAgent agent;
    public Animator animator;
    public MeshTrail meshTrail;
    public Slider healthSlider;
    public Slider postureSlider;
    public GameObject portal;

    [Header("Boss Attributes")]
    public bool isPerformingAction = false;
    public bool canMove = true;
    public bool canRotate = true;
    public bool canSetDestination = true;
    public CinemachineImpulseSource camShake;

    [Header("Distances")]
    public float lowDistance;
    public float mediumDistance;
    public Distance playerDistance;

    [Header("Attack Settings")]
    public float timeSinceLastAction;
    public float nextCooldown;
    public float minActionCooldown;
    public float maxActionCooldown;
    public float spawnDistance;

    [Header("Movement")]
    public float initialMoveSpeed;
    public float initialAcceleration;
    public float initialStoppingDistance;
    public float dashSpeed = 20f;
    public float dashDistance = 20f;
    public float dashAcceleration = 100f;
    public float dashTime = 0.5f;
    public float consecutiveDashes = 0;

    [Header("Rotations")]
    public float rotateSpeed = 100;

    [Header("Laser Positions")]
    public Transform[] positions = new Transform[8];
    public float elapsedLaserTime;
    public float nextLaserCooldown;

    [Header("Posture")]
    public bool isStunned;
    public float postureRegen;
    public float maxPosture;
    public float posture;


    public AudioClip attack1;
    public AudioClip attack2;
    public AudioClip dash;
    public AudioClip postureBreak;
    public AudioClip deathSound;
    public AudioClip shockWaveSound;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    public override void Start()
    {
        base.Start();
        nextLaserCooldown = 5f;
        playerManager = PlayerManager.instance;
        animator = GetComponent<Animator>();
        agent.updateRotation = false;
        timeSinceLastAction = 0f;
        initialMoveSpeed = agent.speed;
        initialAcceleration = agent.acceleration;
        initialStoppingDistance = agent.stoppingDistance;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;
        CheckDistanceToPlayer();
        HandleMovement();
        HandleRotations();
        HandleCooldownTimer();
        HandleAttacks();
        HandleLasers();

    }

    private void FixedUpdate()
    {
        if (!isStunned) 
            ChangePosture(postureRegen);
    }

    public override void ChangeHealth(float value)
    {
        base.ChangeHealth(value);
        healthSlider.value = 1 - (health / maxHealth);
        if (!isStunned && !isDead)
            ChangePosture(-10);

        flash.ExecuteFlash();
    }

    public override void OnDeath()
    {
        PlayActionAnimation("WizardDeath", false, true);
        base.OnDeath();
        portal.SetActive(true);
        PlayerManager.instance.groupComposer.m_Targets[1].target = portal.transform;
        SoundManager.instance.PlaySoundFXClip(deathSound, transform.position, 1f, false);
    }

    public void ChangePosture(float value)
    {
        

        float predictedPosture = Mathf.Clamp(posture + value, 0, maxPosture);
        posture = predictedPosture;

        if (posture <= 0 && !isDead)
        {
            PlayActionAnimation("Dizzy Idle", false, true);
            isStunned = true;
            SoundManager.instance.PlaySoundFXClip(postureBreak, transform.position, 1f, false);
            camShake.GenerateImpulse(6f);
        }
        postureSlider.value = 1 - (posture / maxPosture);
    }

    #region Essential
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

    public void PlayActionAnimation(string animationName, bool useRootMotion = false, bool isPerformingAction = false, bool canMove = false, bool canRotate = false)
    {
        animator.CrossFade(animationName, 0.1f);
        this.canMove = canMove;
        this.isPerformingAction = isPerformingAction;
        this.canRotate = canRotate;
        animator.applyRootMotion = useRootMotion;
    }
    #endregion

    #region Dash
    public void RandomDash()
    {
        if (isPerformingAction) return;

        int randomValue = Random.Range(0, 100); 
        Vector3 direction = Vector3.zero;

        if (randomValue < 16)
        {
            direction = transform.forward; 
        }
        else if (randomValue < 32)
        {
            direction = -transform.right; 
        }
        else if (randomValue < 48)
        {
            direction = transform.right; 
        }
        else
        {
            direction = (playerManager.transform.position - transform.position).normalized; 
            direction.y = 0;
        }

        canSetDestination = false;

        isPerformingAction = true;
        agent.SetDestination(direction * dashDistance);
        agent.stoppingDistance = 0;
        HandleDash();
        StartCoroutine(ExecuteDash(0.5f));
        SoundManager.instance.PlaySoundFXClip(dash, transform.position, 0.5f, true);
    }

    public void HandleDash()
    {
       meshTrail.AttemptToExecuteDash();
    }

    public IEnumerator ExecuteDash(float dashDuration)
    {
        float timeElapsed = 0f;
        agent.speed = dashSpeed;
        agent.acceleration = dashAcceleration;
        while (timeElapsed < dashDuration && Vector3.Distance(transform.position, agent.destination) > 0.2)
        {
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        meshTrail.StopDash();
        agent.speed = initialMoveSpeed;
        agent.acceleration = initialAcceleration;
        agent.stoppingDistance = initialStoppingDistance;
        canSetDestination = true;
        isPerformingAction = false;

    }
    #endregion
    #region Movement

    public void HandleMovement()
    {
        if (!canMove)
        {
            agent.isStopped = true;
            animator.SetFloat("Velocity", 0f);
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

    public void CheckDistanceToPlayer()
    {
        float distance = Vector3.Distance(transform.position, playerManager.transform.position);

        if (distance > mediumDistance)
        {
            playerDistance = Distance.High;
        }
        else if (distance <= mediumDistance && distance > lowDistance)
        {
            playerDistance = Distance.Medium;
        }
        else
        {
            playerDistance = Distance.Low;
        }
    }

    #endregion

    #region Attacks

    public void HandleAttacks()
    {
        if (timeSinceLastAction < nextCooldown || isPerformingAction)
            return;

        if (Random.Range(0,2) == 0 && consecutiveDashes < 2)
        {
            RandomDash();
            consecutiveDashes++;
            return;
        }

        if (playerDistance == Distance.High)
        {
            int i = Random.Range(0, 3);

            switch (i)
            {
                case 0:
                    BossSpreadAttack(); break;
                case 1:
                    NormalAttack(); break;
                case 2:
                    BossSlamAttack(); break;
            };
        }
        else if (playerDistance == Distance.Medium)
        {
            int i = Random.Range(0, 3);

            switch (i)
            {
                case 0:
                    BossSpreadAttack(); break;
                case 1:
                    NormalAttack(); break;  
                case 2:
                    BossSlamAttack(); break;
            };
        }
        else
        {
            int i = Random.Range(0, 3);

            switch (i)
            {
                case 0:
                    BossSpreadAttack(); break;
                case 1:
                    BossShockWave(); break;
                case 2:
                    BossSlamAttack(); break;
            };

            
        }

        consecutiveDashes = 0;
    }

    public void NormalAttack()
    {
        PlayActionAnimation("WizardAttack", false, true);
    }
    public void BossSpreadAttack()
    {
        PlayActionAnimation("WizardSpreadAttack", false, true);
    }

    public void BossShockWave()
    {
        PlayActionAnimation("WizardSpreadAttack1", false, true);

    }

    public void BossLaserAttack()
    {
        PlayActionAnimation("WizardLaser", false, true);
    }

    public void BossSlamAttack()
    {
        PlayActionAnimation("WizardSlam", false, true);
    }
    public void ShockWaveAttack()
    {
        Instantiate(shockWave, transform.position, Quaternion.identity);
        SoundManager.instance.PlaySoundFXClip(deathSound, transform.position, 1f, false);
    }

   /* public void Spawnlaser()
    {
        Vector3 dir = playerManager.transform.position - transform.position;
        dir.y = 0;

        Instantiate(laserPrefab, new Vector3(transform.position.x, 1,  transform.position.z), Quaternion.LookRotation(dir));
    }*/

    public void SpiralBurst()
    {
        int bulletCount = 15; // Total bullets
        float rotationSpeed = 5f; // Spiral rotation speed
        float radius = 3f; // Distance between spirals

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * Mathf.PI * 2 / bulletCount + Time.time * rotationSpeed;

            Vector3 bulletPosition = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius) + enemyCenter.position;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));

            GameObject bullet = Instantiate(normalBullet, bulletPosition, Quaternion.LookRotation(direction));

            
        }

        int j = Random.Range(0, 2);

        switch (j)
        {
            case 0:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.5f, true);
                break;
            case 1:
                SoundManager.instance.PlaySoundFXClip(attack2, transform.position, 0.5f, true);
                break;

        };

    }


    public void SpiralSnake()
    {
        int j = Random.Range(0, 2);

        if (j == 0)
        {
            int bulletCount = 30; // Number of bullets
            float curveRadius = 5f; // Curve radius
            float waveFrequency = 2f; // Frequency of the snake's movement
            float waveAmplitude = 1f; // Amplitude of the snake's wave

            for (int i = 0; i < bulletCount; i++)
            {
                float angle = i * Mathf.PI * 2 / bulletCount + Time.time;
                float offset = Mathf.Sin(Time.time * waveFrequency + i) * waveAmplitude;

                Vector3 bulletPosition = new Vector3(Mathf.Cos(angle) * curveRadius, offset, Mathf.Sin(angle) * curveRadius) + enemyCenter.position;

                Vector3 direction = (playerManager.transform.position - bulletPosition).normalized;
                direction.y = 0;
                GameObject bullet = Instantiate(normalBullet, bulletPosition, Quaternion.LookRotation(direction));

                BulletManager manager = bullet.GetComponent<BulletManager>();

                if (manager != null)
                {
                    manager.damage = 1f;
                    manager.speed = 15f;
                }
            }
        }
        else if (j == 1)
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
        }

        int k = Random.Range(0, 2);

        switch (k)
        {
            case 0:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.8f, true);
                break;
            case 1:
                SoundManager.instance.PlaySoundFXClip(attack2, transform.position, 0.8f, true);
                break;

        };
    }

    public void CrissCrossLanes()
    {
        int lanes = 8; // Number of lanes
        int bulletsPerLane = 5; // Bullets per lane
        float spacing = 1.5f; // Spacing between bullets in a lane

        for (int lane = 0; lane < lanes; lane++)
        {
            // Calculate the angle for each lane (evenly distributed around a full circle)
            float angle = lane * Mathf.PI * 2 / lanes;

            for (int i = -bulletsPerLane / 2; i <= bulletsPerLane / 2; i++)
            {
                // Calculate offset for each bullet along the lane
                Vector3 laneOffset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * i * spacing;

                // Calculate bullet position
                Vector3 bulletPosition = enemyCenter.position + laneOffset;

                // Set bullet direction (facing along the lane's direction)
                Vector3 direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));

                // Instantiate the bullet
                Instantiate(normalBullet, bulletPosition, Quaternion.LookRotation(direction));
            }
        }

        int j = Random.Range(0, 2);

        switch (j)
        {
            case 0:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.8f, true);
                break;
            case 1:
                SoundManager.instance.PlaySoundFXClip(attack2, transform.position, 0.8f, true);
                break;

        };
    }
    #endregion
    #region Laser

    public void HandleLasers()
    {
        elapsedLaserTime += Time.deltaTime;

        if (elapsedLaserTime > nextLaserCooldown)
        {
            StartCoroutine(ExecuteLasers());
            elapsedLaserTime = 0;
            nextLaserCooldown = Random.Range(8f, 10f);
        }

        

    }
    public IEnumerator ExecuteLasers()
    {
        //int numLasers = Random.Range(0, 2);
        ShuffleArray<Transform>(positions);
        for (int i = 0; i < 4; i++)
        {
            Vector3 dir = PlayerManager.instance.transform.position - positions[i].position;
            dir.y = 0f;
            Instantiate(laserPrefab, positions[i].position, Quaternion.LookRotation(dir));
            yield return new WaitForSeconds(Random.Range(0.3f, 0.7f));
        }


    }

    void ShuffleArray<T>(T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            // Swap elements
            T temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }
    #endregion

    public void SwitchToDefaultSpeed()
    {
        agent.speed = initialMoveSpeed;
    }

    public void SwitchToDefaultAcceleration()
    {
        agent.acceleration = initialAcceleration;
    }
  /*  private void OnDrawGizmos()
    {

        DrawCircle(lowDistance, Color.green);

        DrawCircle(mediumDistance, Color.yellow);

    }

    private void DrawCircle(float radius, Color color)
    {
        Handles.color = color;
        Handles.DrawWireDisc(transform.position, Vector3.up, radius); // Draws a flat circle on the XZ plane
    }*/
}
