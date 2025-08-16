using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DamageableTarget : MonoBehaviour
{
    [Header("Health")]
    public float health;
    public float maxHealth;
    public bool isDead = false;
    public bool isInvincible = false;

    //MUST ADD LISTENER IF DERIVED
    [HideInInspector] public UnityEvent deathEvent;

    public virtual void Start()
    {
        Initialize();
    }

    public virtual void Initialize()
    {
        deathEvent = new UnityEvent();
        deathEvent.AddListener(OnDeath);
    }


    public virtual void ChangeHealth(float value)
    {
        if (isInvincible || isDead)
            return;

        float predictedHealth = health + value;

        if (predictedHealth > maxHealth)
        {
            health = maxHealth;
        }
        else if (predictedHealth <= 0)
        {
            health = 0;
            isDead = true;
            deathEvent?.Invoke();
        }
        else
        {
            health = predictedHealth;
        }
    }

    public virtual void OnDeath()
    {

    }
}
