using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class PlayerStatsManager : DamageableTarget
{
    private PlayerManager playerManager;
    public float stamina = 100f;
    public float maxStamina = 100f;


    [Header("Assign in inspector")]
    public Slider healthSlider;
    public Slider staminaSlider;
    public GameObject damageParticle;
    public Transform centerOfPlayer;

    [Header("Stamina")]
    public float staminaReplenishThreshold;
    public float staminaElapsedTimeSinceUse;
    public float amountToReplenish = 2f;

    [Header("Post Processing")]
    public Volume volume;
    public Vignette vignette;
    public float timeToFlashRed = 1.5f;
    public Coroutine flashCoroutine;


    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
        playerManager = PlayerManager.instance;
        volume.profile.TryGet<Vignette>(out vignette);
    }


    // Update is called once per frame
    void Update()
    {


        
    }

    private void FixedUpdate()
    {
        AttemptToReplenishStamina();
    }

    public override void Initialize()
    {
        base.Initialize();
        health = maxHealth;
    }

    public override void ChangeHealth(float value)
    {
        if (isInvincible || playerManager.isDead)
        {
            return;
        }

        base.ChangeHealth(value);

        if (value < 0)
        {
            playerManager.damageFlash.ExecuteFlash();
            Instantiate(damageParticle, centerOfPlayer.position, Quaternion.identity);

            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            flashCoroutine = StartCoroutine(FlashRed(timeToFlashRed));

            SoundManager.instance.PlaySoundFXClip(PlayerManager.instance.playerSoundManager.hitSound, transform.position, 0.5f, true);
        }
        healthSlider.value = 1 - (health / maxHealth);
    }

    public void ChangeStamina(float value)
    {

        float predictedStamina = stamina + value;

        if (predictedStamina > maxStamina)
        {
            stamina = maxStamina;
        }
        else if (predictedStamina <= 0)
        {
            stamina = 0;
        }
        else
        {
            stamina = predictedStamina;
        }
        staminaSlider.value = 1 - (stamina / maxStamina);

        if (value < 0)
        {
            staminaElapsedTimeSinceUse = 0;
        }
    }

    public void AttemptToReplenishStamina()
    {
        staminaElapsedTimeSinceUse += Time.deltaTime;

        if (staminaElapsedTimeSinceUse >= staminaReplenishThreshold)
        {
            ChangeStamina(amountToReplenish);
        }
    }

    public IEnumerator FlashRed(float time)
    {
        vignette.intensity.value = 0.4f;
        float originalIntensity = vignette.intensity.value;
        vignette.color.value = Color.red;
        float elapsedTime = 0;
        Color originalColor = vignette.color.value;

        while (elapsedTime < time)
        {
            float fixedTime = elapsedTime / time;
            vignette.color.value = Color.Lerp(originalColor, Color.black, fixedTime);
            elapsedTime += Time.deltaTime;
            vignette.intensity.value = Mathf.Lerp(originalIntensity, 0, fixedTime);
            yield return null;
        }
        vignette.intensity.value = 0f;
        vignette.color.value = Color.black;
    }
    public override void OnDeath()
    {
        base.OnDeath();
        playerManager.deathMenu.SetActive(true);
    }
}
