using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 100; // Maximum health
    public int currentHealth;  // Current health
    public Slider healthBar;   // Reference to the health bar slider
    public float healthPercentageCinematicTrigger = 75;
    public AudioClip damageSound;  // Sound to play when boss takes damage

    private AudioSource audioSource;
    private BossMovement bossMovement;
    private Animator animator;

    private BossCinematicCue cinematicCue; // Reference to the cinematic cue script
    private bool hasTriggeredCinematic = false; // Flag to ensure cinematic triggers only once
    public GameObject portal;

    public DamageFlash flash;
    public bool isDead = false;
    public BossThemeManager themeManager;
    public AudioClip deathSound;
    void Start()
    {
        // Initialize health
        currentHealth = maxHealth;

        // Update health bar
        if (healthBar != null)
        {
            healthBar.maxValue = 1;
            healthBar.value = 0;
        }

        // Get the AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource not found on boss!");
        }

        bossMovement = GetComponent<BossMovement>();
        if (bossMovement == null)
        {
            Debug.LogError("BossMovement not found on boss!");
        }

        cinematicCue = GetComponent<BossCinematicCue>();
        if (cinematicCue == null)
        {
            Debug.LogError("CinematicCue not found on boss!");
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator not found on boss!");
        }
    }

    public void ChangeHealth(int change)
    {
        // Reduce health
        currentHealth += change;

        // Clamp health to prevent negative values
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Update health bar
        if (healthBar != null)
        {
            healthBar.value = 1 - ((float)currentHealth / maxHealth);
            flash.ExecuteFlash();
        }

        // Trigger cinematic when health reaches 50% or below, only once
        /*  if (currentHealth <= maxHealth * (healthPercentageCinematicTrigger / 100) && !hasTriggeredCinematic)
          {
              hasTriggeredCinematic = true;
              if (cinematicCue != null)
              {
                  Debug.LogWarning("CinematicCue Triggered!");
                  cinematicCue.TriggerMidFightCinematic();
              }
              else
              {
                  Debug.LogWarning("CinematicCue reference not set in BossHealth!");
              }
          }
          else
          {
              // Play damage sound

          }*/
        //PlayAudio(damageSound);
        // Check if the boss is dead
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        portal.SetActive(true);
        PlayerManager.instance.groupComposer.m_Targets[1].target = portal.transform;
        isDead = true;
        animator.CrossFade("Death", 0.1f);
        SoundManager.instance.PlaySoundFXClip(deathSound, transform.position, 1f, false);
    }

    void PlayAudio(AudioClip audio)
    {
        if (audioSource != null && audio != null)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(audio);
            }
        }
    }
}
