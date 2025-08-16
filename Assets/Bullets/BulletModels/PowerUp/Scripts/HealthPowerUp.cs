using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPowerUp : MonoBehaviour, PowerUpOutline
{
    public Action OnDestroyed;
    public MeshRenderer mesh;
    public GameObject collideParticle;
    public Collider powerUpCollider;
    public float healAmount;

    public AudioClip sfx;

    public void ActivatePowerUp(PlayerManager playerManager)
    {
        Heal(playerManager);
    }

    public void Heal(PlayerManager playerManager)
    {
        playerManager.playerStatsManager.ChangeHealth(healAmount);
        powerUpCollider.enabled = false;
        mesh.enabled = false;
        GameObject particle = Instantiate(collideParticle, playerManager.transform.position, Quaternion.identity, playerManager.transform);
        particle.SetActive(true);

        SoundManager.instance.PlaySoundFXClip(sfx, transform.position, 0.4f, false);

        Destroy(transform.root.gameObject, 1f);
    }

    public void OnDestroy()
    {
        OnDestroyed?.Invoke();
    }
}
