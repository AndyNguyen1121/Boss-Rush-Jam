using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossPillarManager : DamageableTarget
{
    public CinemachineImpulseSource camShake;
    public GameObject bossTarget;
    public Vector3 originOffset;

    public LineRenderer lineRenderer;
    public Slider healthSlider;
    public Animator animator;
    public Collider pillarCollider;
    public FinalBossManager finalBossManager;

    public AudioClip riseAudio;
    public AudioClip fallAudio;
    public override void Start()
    {
        base.Start();
        lineRenderer = GetComponentInChildren<LineRenderer>();
        healthSlider = GetComponentInChildren<Slider>();
        animator = GetComponentInChildren<Animator>();
        finalBossManager = bossTarget.GetComponent<FinalBossManager>();
        SoundManager.instance.PlaySoundFXClip(riseAudio, transform.position, 0.5f, false);
    }

    // Update is called once per frame
    void Update()
    {
        lineRenderer.SetPosition(0, transform.position + originOffset);
        lineRenderer.SetPosition(1, bossTarget.transform.position);

    }

    public override void ChangeHealth(float value)
    {
        base.ChangeHealth(value);
        healthSlider.value = 1 - (health / maxHealth);
    }


    public override void OnDeath()
    {
        base.OnDeath();
        pillarCollider.enabled = false;
        healthSlider.gameObject.SetActive(false);
        animator.CrossFade("Destroy", 0.1f);
        finalBossManager.ChangePosture(-25);
        Debug.Log("Death");
        SoundManager.instance.PlaySoundFXClip(fallAudio, transform.position, 0.3f, false);
        camShake.GenerateImpulse(4f);

    }

    public void ReactivatePillar()
    {
        isDead = false;
        finalBossManager.deactivatedPillars.Remove(this);
        ChangeHealth(maxHealth);
        animator.CrossFade("Rise", 0.1f);
        healthSlider.gameObject.SetActive(true);
        pillarCollider.enabled = true;
        finalBossManager.ChangePosture(25);
        SoundManager.instance.PlaySoundFXClip(riseAudio, transform.position, 0.5f, false);
    }

    // Animation Event

    public void AddPillarToBoss()
    {
        finalBossManager.numOfPillarsConnected++;
    }

    public void SubtractPillarToBoss()
    {
        finalBossManager.numOfPillarsConnected--;
        finalBossManager.AddDeactivatedPillar(this);
    }

}
