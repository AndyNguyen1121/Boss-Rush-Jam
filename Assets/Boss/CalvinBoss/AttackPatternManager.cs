using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class AttackPatternManager : MonoBehaviour
{
    public GameObject bulletPrefab;  // Assign your bullet prefab
    public GameObject laserPrefab;
    public float bulletSpeed = 10f;  // Default bullet speed
    public Animator animator;
    public GameObject rootBone;
    public Transform center;

    public AudioClip attack1;
    public AudioClip attack2;

    // Fire a laser beam pattern
    public void FireLaserBeamPattern(Transform bulletSpawnPoint, GameObject target)
    {
        float angleOffset = Random.Range(-5f, 5f);  // Slight angle variation
        Vector3 direction = (target.transform.position - bulletSpawnPoint.position).normalized;

        // Apply the offset angle to create a laser effect
        Quaternion rotation = Quaternion.Euler(0, angleOffset, 0);
        Vector3 laserDirection = rotation * direction;
        laserDirection.y = 0;

        // Create the laser beam (you can use a very thin, long bullet prefab or just a line renderer)
        GameObject laser = Instantiate(laserPrefab, bulletSpawnPoint.position, Quaternion.LookRotation(laserDirection));

        // Set the speed of the laser to be extremely fast
        BulletController laserController = laser.GetComponent<BulletController>();
        if (laserController != null)
        {
            laserController.SetDirection(laserDirection, 50f);  // High speed for lasers
        }
    }

    // Fire a grid pattern
    public void FireGridPattern(Transform bulletSpawnPoint, GameObject target)
    {
        animator.CrossFade("Spin", 0.1f);
        Vector3 dir = target.transform.position - center.position;
        dir.y = 0;

        rootBone.transform.rotation = Quaternion.LookRotation(dir);
        int rows = 5;  // Number of rows
        int columns = 5;  // Number of columns
        float spacing = 2f;  // Spacing between bullets

        // Iterate over rows and columns to create a grid of bullets
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector3 bulletPosition = bulletSpawnPoint.position + new Vector3(col * spacing, 0, row * spacing);

                dir = (target.transform.position - bulletPosition).normalized;
                dir.y = 0;
                // Instantiate the bullet
                GameObject bullet = Instantiate(bulletPrefab, bulletPosition, Quaternion.LookRotation(dir));

                BulletManager manager = bullet.GetComponent<BulletManager>();

                if (manager != null)
                {
                    manager.damage = 0.75f;
                }
            }
        }

        int i = Random.Range(0, 2);

        switch (i)
        {
            case 0:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.3f, true);
                break;
            case 1:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.3f, true);
                break;
        };
        
    }

    // Fire a spiral pattern
    public void FireSpiralPattern(Transform bulletSpawnPoint, GameObject target)
    {
        animator.CrossFade("Flair", 0.1f);
        Vector3 dir = target.transform.position - center.position;
        dir.y = 0;

        rootBone.transform.rotation = Quaternion.LookRotation(dir);
        int bulletCount = 30;  // Number of bullets
        float radius = 5f;  // Radius of the spiral
        float rotationSpeed = 20f;  // How fast the spiral rotates

        for (int i = 0; i < bulletCount; i++)
        {
            // Calculate the angle for each bullet in the spiral
            float angle = i * Mathf.PI * 2 / bulletCount + Time.time * rotationSpeed;  // Make it rotate

            // Calculate the bullet's position in the spiral
            Vector3 bulletPosition = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius) + bulletSpawnPoint.position;

            dir = (target.transform.position - bulletPosition).normalized;
            dir.y = 0;
            // Create the bullet
            GameObject bullet = Instantiate(bulletPrefab, bulletPosition, Quaternion.LookRotation(dir));

            BulletManager manager = bullet.GetComponent<BulletManager>();

            if (manager != null)
            {
                manager.damage = 1f;
            }

   
        }
        int j = Random.Range(0, 2);

        switch (j)
        {
            case 0:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.5f, true);
                break;
            case 1:
                SoundManager.instance.PlaySoundFXClip(attack1, transform.position, 0.5f, true);
                break;
        };
    }

    // Fire a fan pattern
    public void SemiCircleAttack(Transform enemyCenter, Transform target, int numBullets)
    {

        animator.CrossFade("Armada", 0.1f);
        Vector3 dir = target.position - enemyCenter.position;
        dir.y = 0;

        rootBone.transform.rotation = Quaternion.LookRotation(dir);

        float radius = 1f;  // Radius of the arc

        // Calculate the direction from the enemy center to the player
        Vector3 directionToPlayer = (target.position - enemyCenter.position).normalized;

        // Calculate the base rotation to face the player
        Quaternion baseRotation = Quaternion.LookRotation(directionToPlayer);

        for (int i = 0; i < numBullets; i++)
        {
            // Calculate the angle for each bullet in the arc
            float angle = Mathf.Lerp(-Mathf.PI / 2, Mathf.PI / 2, (float)i / (numBullets - 1)); // Spread bullets from -90° to 90°

            // Rotate the angle relative to the player's direction
            Vector3 offset = new Vector3(Mathf.Sin(angle) * radius, 0, Mathf.Cos(angle) * radius);
            Vector3 rotatedOffset = baseRotation * offset;

            // Calculate the bullet's position and direction
            Vector3 bulletPosition = enemyCenter.position + rotatedOffset;
            dir = bulletPosition - enemyCenter.transform.position;
            dir.y = 0;
            Quaternion lookDir = Quaternion.LookRotation(dir);

            // Create the bullet
            GameObject bullet = Instantiate(bulletPrefab, bulletPosition, lookDir);

            BulletManager manager = bullet.GetComponent<BulletManager>();

            if (manager != null)
            {
                manager.damage = 5f;
            }

            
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
}
