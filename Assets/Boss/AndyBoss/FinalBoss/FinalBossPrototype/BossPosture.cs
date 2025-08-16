using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Cinemachine;

public class BossPosture : MonoBehaviour
{
    [Header("Posture Settings")]
    public Slider postureBar; // UI element to display the posture
    public float maxPosture = 100f; // Max value for posture
    public float decayRate = 1f; // How fast the posture decays per second
    public float postureDecayDelay = 0f; // Delay before decay starts
    public int stunDuration = 5; // Duration of the stun in seconds
    public AudioClip stunSound; // Sound to play when stunned

    private Animator bossAnimator; // Boss animator
    private float currentPosture = 0f; // Current posture value
    private bool isPostureFull = false;
    private bool isStunned = false;
    private float lastHitTime = 0f;
    private AudioSource audioSource;

    public CinemachineImpulseSource camShake;
    public BossMovement movement;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        bossAnimator = GetComponent<Animator>();

        if (postureBar != null)
        {
            postureBar.maxValue = maxPosture;
            postureBar.value = currentPosture;
        }
    }

    private float postureFullTime; // Tracks the time when posture reaches 100
    private bool isDelayActive;    // Flag to track if delay is active

    void Update()
    {
        // Check if posture is full and activate delay
        if (isPostureFull && !isDelayActive)
        {
            postureFullTime = Time.time; // Record the time when posture becomes full
            isDelayActive = true;        // Activate the delay
        }

        // Handle posture decay
        if (isDelayActive && Time.time > postureFullTime + postureDecayDelay)
        {
            isDelayActive = false; // End delay
            isPostureFull = false; // Allow posture to decay
        }

        if (!isPostureFull && !isDelayActive)
        {
            currentPosture = Mathf.Max(0, currentPosture - decayRate * Time.deltaTime);
            UpdatePostureBar();
        }
    }

    public void ChangePosture(int amount, AttackType attackType)
    {
        if (isStunned) return; // Ignore hits while stunned

        // Increase posture value
        currentPosture += amount;
        currentPosture = Mathf.Clamp(currentPosture, 0, maxPosture);

        if (currentPosture == maxPosture)
            isPostureFull = true;

        lastHitTime = Time.time;
        UpdatePostureBar();

        // Check if posture is full and weapon is melee
        if (currentPosture >= maxPosture)
        {
            TriggerStun();
        }
    }

    private void UpdatePostureBar()
    {
        if (postureBar != null)
        {
            postureBar.value = currentPosture;
        }
    }

    private void TriggerStun()
    {
        if (isStunned) return;

        Stun(stunDuration);
        currentPosture = 0; // Reset posture after stun
        UpdatePostureBar();
        isPostureFull = false;
    }

    public void Stun(int duration)
    {
        if (!isStunned)
        {
            StartCoroutine(StunCoroutine(duration));
        }
    }

    private IEnumerator StunCoroutine(int seconds)
    {
        // Play stun sound
        if (audioSource != null && stunSound != null)
        {
            SoundManager.instance.PlaySoundFXClip(stunSound, transform.position, 1f, false);
            camShake.GenerateImpulse(6f);
        }

        // Set stunned state
        isStunned = true;
        if (bossAnimator != null)
        {
            bossAnimator.SetBool("IsStunned", true);
        }

        movement.isMovementStopped = true;
        // Wait for stun duration
        yield return new WaitForSeconds(seconds);

        movement.isMovementStopped = false;

        if (bossAnimator != null)
        {
            bossAnimator.SetBool("IsStunned", false);
        }

        // Reset stunned state
        isStunned = false;
    }
}
