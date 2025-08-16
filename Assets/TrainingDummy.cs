using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDummy : DamageableTarget
{
    public Animator animator;

    private void Awake()
    {
        health = Mathf.Infinity;
        maxHealth = Mathf.Infinity;
        animator = GetComponent<Animator>();
    }
    public override void ChangeHealth(float value)
    {
        base.ChangeHealth(value);

        if (value < 0)
        {
            animator.Play("pushed", -1, 0);
        }
    }
}
