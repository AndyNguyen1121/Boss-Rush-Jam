using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class SwordManager : MonoBehaviour
{
    public Collider swordCollider;
    public CinemachineImpulseSource cameraShake;
    public GameObject hitParticle;
    public float hitStopTime = 0.1f;
    public int damage = 40;
    public int postureIncrease = 10;

    [Range(0f, 1f)]
    public float volume;

    // Start is called before the first frame update
    void Start()
    {
        swordCollider = GetComponent<Collider>();
        cameraShake = GetComponent<CinemachineImpulseSource>();
        PlayerManager.instance.weaponCollider = swordCollider;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            GameObject enemy = other.gameObject;
            BossHealth health = enemy.GetComponent<BossHealth>();
            BossPosture posture = enemy.GetComponent<BossPosture>();
            if (health != null)
            {
                health.ChangeHealth(-damage);
                posture.ChangePosture(postureIncrease, AttackType.Melee);

                if (cameraShake != null)
                {
                    cameraShake.GenerateImpulse();
                }
            }
            else
            {
                DamageableTarget damageableTarget = enemy.GetComponentInChildren<DamageableTarget>();

                if (damageableTarget != null)
                {
                    damageableTarget.ChangeHealth(-damage);
                }

                if (cameraShake != null)
                {
                    cameraShake.GenerateImpulse();
                }
            }
            Instantiate(hitParticle, other.ClosestPointOnBounds(transform.position), Quaternion.identity);
            StartCoroutine(PlayerManager.instance.HitStop(hitStopTime));
            SoundManager.instance.PlaySoundFXClip(PlayerManager.instance.playerSoundManager.swordHit, transform.position, volume, true);
        }
    }

    
}
