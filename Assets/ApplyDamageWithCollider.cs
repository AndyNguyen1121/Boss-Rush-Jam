using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplyDamageWithCollider : MonoBehaviour
{ 
    public LayerMask whatIsDamageable;
    public int damage = 15;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (((1 << collision.gameObject.layer) & whatIsDamageable) != 0)
        {
            GameObject enemy = collision.gameObject;
            BossHealth health = enemy.GetComponent<BossHealth>();

            if (health != null)
            {
                health.ChangeHealth(-damage);
            }
            else
            {
                DamageableTarget damageableTarget = enemy.GetComponentInChildren<DamageableTarget>();

                if (damageableTarget != null)
                {
                    damageableTarget.ChangeHealth(-damage);
                }
            }
        }
    }
}
