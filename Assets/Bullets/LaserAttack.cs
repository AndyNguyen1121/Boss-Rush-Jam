using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class LaserAttack : MonoBehaviour
{
    public VisualEffect laserAttack;
    public VisualEffect laserBuffer;
    public bool laserDamageActive = false;

    [Header("HitBox")]
    public float radius;
    public LayerMask whatIsPlayer;
    public float hitCooldown = 2f;
    public float damage = -10f;
    public CinemachineImpulseSource camShake;

    private Dictionary<GameObject, float> hitCooldowns = new Dictionary<GameObject, float>();


    public AudioClip laserBufferAudio;
    public AudioClip laserAudio;
    private void OnEnable()
    {
        StartCoroutine(ExecuteLaser(1.4f));
    }

    public IEnumerator ExecuteLaser(float time)
    {
        laserBuffer.Play();
        SoundManager.instance.PlaySoundFXClip(laserBufferAudio, transform.position, 0.5f, true);
        yield return new WaitForSeconds(time);
        laserAttack.Play();
        SoundManager.instance.PlaySoundFXClip(laserAudio, transform.position, 0.5f, true, 0.2f);
        laserDamageActive = true;
        camShake.GenerateImpulse();
        yield return new WaitForSeconds(1.3f);
        Destroy(gameObject);

    }

    private void DetectTargetInHitbox()
    {
        if (laserDamageActive)
        {
            RaycastHit[] hits = Physics.SphereCastAll(transform.position, radius, transform.forward, Mathf.Infinity, whatIsPlayer, QueryTriggerInteraction.Collide);

            foreach (RaycastHit hit in hits)
            {
                GameObject target = hit.collider.gameObject;

                if (CanHitTarget(target))
                {

                    DamageTarget(target);

                    hitCooldowns[target] = Time.time + hitCooldown;
                }
            }

        }
    }

    private bool CanHitTarget(GameObject target)
    {

        if (hitCooldowns.ContainsKey(target))
        {
            if (Time.time < hitCooldowns[target])
            {

                return false;
            }

            hitCooldowns.Remove(target);
        }

        return true;
    }

    private void DamageTarget(GameObject target)
    {
        PlayerStatsManager statsManager = target.GetComponentInChildren<PlayerStatsManager>();

        if (statsManager != null)
        {
            statsManager.ChangeHealth(damage);
        }

    }

    // Update is called once per frame
    void Update()
    {
        DetectTargetInHitbox();
    }

    private void OnDrawGizmos()
    {
        // Draw the sphere cast visualization
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);

        // Draw the forward direction
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 10f);
    }
}
