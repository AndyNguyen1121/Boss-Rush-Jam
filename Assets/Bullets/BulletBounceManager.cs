using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class BulletBounceManager : MonoBehaviour
{
    [Header("Type \"Player\" or \"Enemy\"")]
    public string ignoreLayer;
    public ParticleSystem deathParticle;
    public GameObject deathParticleClone;
    public MeshRenderer mesh;

    [Header("Auto-Initialize")]
    public Rigidbody rb;

    [Header("Bounce Settings")]
    public int timesBounced = 0;
    public int bounceLimit = 4;

    [Header("Bullet Settings")]
    public float lifeTime = 10f;
    public bool collided = false;
    public float speed = 50f;
    public int damage = 3;
    public int postureIncrease = 3;

    public AudioClip bounceSfx;

    public Vector3 direction;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifeTime);

        int layerToIgnore = LayerMask.NameToLayer(ignoreLayer);
        int layerToIgnoreWith = LayerMask.NameToLayer("BounceBullet");
        Physics.IgnoreLayerCollision(layerToIgnore, layerToIgnoreWith);
        direction = transform.forward;
        rb.velocity = direction * speed;
    }

    private void FixedUpdate()
    {
        if (rb != null && collided)
        {
            rb.velocity = Vector3.zero;
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 reflectDir;
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameObject enemy = collision.gameObject;
            BossHealth health = enemy.GetComponent<BossHealth>();
            BossPosture posture = enemy.GetComponent<BossPosture>();

            GameObject particle = Instantiate(deathParticleClone, collision.contacts[0].point, Quaternion.identity);

            if (health != null)
            {
                health.ChangeHealth(-damage);
                posture.ChangePosture(postureIncrease, AttackType.Ranged);
            }
            else
            {
                DamageableTarget damageableTarget = enemy.GetComponentInChildren<DamageableTarget>();

                if (damageableTarget != null)
                {
                    damageableTarget.ChangeHealth(-damage);
                }
            }

        }

        reflectDir = Vector3.Reflect(transform.forward, collision.contacts[0].normal).normalized;
        reflectDir.y = 0;
        transform.rotation = Quaternion.LookRotation(reflectDir);
        direction = reflectDir;
        rb.velocity = direction * speed;
        if (timesBounced > bounceLimit)
        {
            StopBullet();
        }

        SoundManager.instance.PlaySoundFXClip(bounceSfx, transform.position, 0.1f, true);

        ++timesBounced;
    }


    private void StopBullet()
    {
        mesh.enabled = false;
        collided = true;
        deathParticle.Play();
    }


}
