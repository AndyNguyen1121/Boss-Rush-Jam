using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BulletBouncePowerUp : MonoBehaviour, PowerUpOutline
{
    public Action OnDestroyed;
    public MeshRenderer mesh;
    public GameObject collideParticle;
    public Collider powerUpCollider;
    public float powerUpTime;
    public CinemachineCollisionImpulseSource camShake;

    public AudioClip sfx;

    public void ActivatePowerUp(PlayerManager playerManager)
    {
        StartCoroutine(ExecuteEffect(playerManager));
    }

    public IEnumerator ExecuteEffect(PlayerManager playerManager)
    {
        playerManager.weaponManager.canBounce = true;
        mesh.enabled = false;
        collideParticle.SetActive(true);
        powerUpCollider.enabled = false;
        camShake.GenerateImpulse();
        SoundManager.instance.PlaySoundFXClip(sfx, transform.position, 1f, false);

        yield return new WaitForSecondsRealtime(powerUpTime);

        playerManager.weaponManager.canBounce = false;
        Destroy(gameObject.transform.root.gameObject);


    }

    public void OnDestroy()
    {
        OnDestroyed?.Invoke();
    }
}
