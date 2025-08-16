using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.XR;

public class BulletManager : MonoBehaviour
{
    private Rigidbody rb;
    public string tagToHit;

    /*[Header("REQUIRED ASSIGNMENT DURING INSTANTIATION")]
    public BulletAttributes bullet;*/

    public LayerMask whatIsCollidable;
    public ParticleSystem deathParticle;
    public MeshRenderer mesh;
    public float lifeTime = 5f;

    [Header("Collision Settings")]
    public float speed;
    public float collisionRadius;
    public Vector3 collisionOffset;
    public float distance;
    public bool collided = false;
    public float damage = 5;
    public int postureIncrease = 3;


    [Header("Optional Trail")]
    public GameObject trail;

    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        if (rb != null && !collided)
        {
            DetectCollision();
            rb.velocity = transform.forward * speed;
        }
        else if (rb != null)
        {
            rb.velocity = Vector3.zero;
        }

        
    }
    
    private void DetectCollision()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.localPosition + collisionOffset, collisionRadius, whatIsCollidable, QueryTriggerInteraction.Collide);
        if (colliders.Length > 0)
        {
            if (trail != null)
            {
                trail.SetActive(false);
            }

            if (colliders[0].CompareTag(tagToHit))
            {
                GameObject enemy = colliders[0].gameObject;
                BossHealth health = enemy.GetComponent<BossHealth>();
                BossPosture posture = enemy.GetComponent<BossPosture>();

                if (health != null)
                {
                    health.ChangeHealth(-(int)damage);
                    posture.ChangePosture(postureIncrease, AttackType.Ranged);
                    StopBullet();
                }
                else
                {
                    DamageableTarget damageableTarget = enemy.GetComponentInChildren<DamageableTarget>();

                    if (damageableTarget != null && !damageableTarget.isInvincible)
                    {
                        damageableTarget.ChangeHealth(-damage);
                        StopBullet();
                    }
                }
            }
            else if (colliders[0].gameObject.layer == LayerMask.NameToLayer("Ground") || colliders[0].CompareTag("Shield"))
            {
                StopBullet();
            }

        }
    }
    


   
    private void StopBullet()
    {
        mesh.enabled = false;
        collided = true;
        deathParticle.Play();
    }
    

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        // Draw the sphere at the position with the specified radius
        Gizmos.DrawWireSphere(transform.position + collisionOffset, collisionRadius);
    }
}
