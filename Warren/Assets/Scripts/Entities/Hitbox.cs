using System;
using System.Linq;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    WeaponSpell parentSpell;
    Target[] target;

    private void OnEnable()
    {
        parentSpell = GetComponentInParent<WeaponSpell>();
        target = GetComponentInParent<WeaponSpell>().IsAttacking;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent<Hurtbox>(out Hurtbox hurtbox)) return;
        if (!target.Contains(hurtbox.Source)) return;

        hurtbox.OnHit(parentSpell.CalculateHitInfo());
    }
}
