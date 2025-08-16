using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;

public class PowerUpSpawnManager : MonoBehaviour
{
    public GameObject healthPowerUp;
    public GameObject bouncePowerUp;

    public Collider powerUpCollider;

    public float healthTimer = 7f;
    public float bounceTimer = 15f;

    private float minX;
    private float maxX;

    private float minY;
    private float maxY;

    private float minZ;
    private float maxZ;

    public int maxHealthOrbs = 5;
    public int maxBounceOrbs = 2;

    public List<GameObject> activeHealthOrbs = new();
    public List<GameObject> activeBounceOrbs = new();

    private void Start()
    {
        powerUpCollider = GetComponent<Collider>();

        if (powerUpCollider != null)
        {
            Bounds bounds = powerUpCollider.bounds;
            

            minX = bounds.min.x;
            maxX = bounds.max.x;

            minZ = bounds.min.z;
            maxZ = bounds.max.z;
        }

        InvokeRepeating("SpawnHealth", 5f, healthTimer);
        InvokeRepeating("SpawnBounce", 10f, bounceTimer);

    }

    public void SpawnHealth()
    {
        if (activeHealthOrbs.Count >= maxHealthOrbs) 
            return;

        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);

        Vector3 randomSpawn = new Vector3(randomX, transform.position.y, randomZ);
        GameObject healthSpawn = Instantiate(healthPowerUp, randomSpawn, Quaternion.identity);
        HealthPowerUp healthManager = healthSpawn.GetComponentInChildren<HealthPowerUp>();

        activeHealthOrbs.Add(healthSpawn);
        healthManager.OnDestroyed += () => activeHealthOrbs.Remove(healthSpawn); 


        
    }

    public void SpawnBounce()
    {
        if (activeBounceOrbs.Count >= maxBounceOrbs)
            return;

        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);

        Vector3 randomSpawn = new Vector3(randomX, transform.position.y, randomZ);
        GameObject bounceSpawn = Instantiate(bouncePowerUp, randomSpawn, Quaternion.identity);
        BulletBouncePowerUp bounceManager = bounceSpawn.GetComponentInChildren<BulletBouncePowerUp>();

        activeBounceOrbs.Add(bounceSpawn);
        bounceManager.OnDestroyed += () => activeBounceOrbs.Remove(bounceSpawn);
        


    }
}
