using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalBossLaser : MonoBehaviour
{
    public GameObject laserPrefab;

    public Transform[] positions = new Transform[8];
    public float nextCooldown;
    public float minCooldown;
    public float maxCooldown;
    public float timeElapsed;

    public bool activated = false;

    public FinalBossManager manager;
    void Start()
    {
        manager.secondStageActivate += () => activated = true;
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;

        if (activated) 
            ExecuteLasers();
    }

    public void ResetCooldown()
    {
        nextCooldown = Random.Range(minCooldown, maxCooldown);
        timeElapsed = 0f;
    }

    public void ExecuteLasers()
    {
        if (nextCooldown > timeElapsed || manager.isDead)
            return; 

        float numLasers = Random.Range(0, 5);
        ShuffleArray<Transform>(positions);
        for (int i = 0; i < numLasers; i++)
        {
            Vector3 dir = PlayerManager.instance.transform.position - positions[i].position;
            dir.y = 0f;

            Instantiate(laserPrefab, positions[i].position, Quaternion.LookRotation(dir));
        }

        ResetCooldown();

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
}
