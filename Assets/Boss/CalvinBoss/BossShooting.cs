using UnityEngine;

public class BossShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public AttackPatternManager attackPatternManager;
    public Transform bulletSpawnPoint;      // Spawn point for bullets
    public GameObject target;
    public float bulletSpeed = 10f;         // Speed of bullets
    public float fireRate = 1f;             // Time between shooting patterns

    private float fireTimer = 0f;           // Timer to track shooting interval
    public BossHealth health;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        health = GetComponent<BossHealth>();
    }

    void Update()
    {
        if (health.isDead) return; // Stop shooting if the boss is destroyed

        if (animator.GetBool("IsStunned"))
            return;

        HandleShooting();
    }



    // Manage shooting patterns
    void HandleShooting()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            fireTimer = 0f;

            // Randomly select a shooting pattern

            if (Vector3.Distance(target.transform.position, transform.position) > 10)
            {
                int pattern = Random.Range(0, 4);
                switch (pattern)
                {
                    case 0:
                        attackPatternManager.SemiCircleAttack(bulletSpawnPoint, target.transform, 7);
                        break;
                    case 1:
                        attackPatternManager.FireSpiralPattern(bulletSpawnPoint, target);
                        break;
                    case 2:
                        attackPatternManager.FireLaserBeamPattern(bulletSpawnPoint, target);
                        break;
                    case 3:
                        attackPatternManager.FireGridPattern(bulletSpawnPoint, target);
                        break;
                }
            }
            else
            {
                int pattern = Random.Range(0, 2);
                switch (pattern)
                {
                    case 0:
                        attackPatternManager.SemiCircleAttack(bulletSpawnPoint, target.transform, 7);
                        break;
                    case 1:
                        attackPatternManager.FireLaserBeamPattern(bulletSpawnPoint, target);
                        break;
                    }
                };
        }
    }
}
