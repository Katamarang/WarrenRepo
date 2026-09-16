using UnityEngine;

public class ApplyPoisonedWeaponSpell : Spell, IAdjustWeaponDamage, IAdjustWeaponStatus
{
    [Header("Poisoned Spell")]
    public float DamageMult;

    public StatusEffect Poisoned;

    public float AdjustWeaponDamage(float initialDmg)
    {
        return initialDmg * (1 + DamageMult);
    }

    public StatusEffect ApplyWeaponStatus()
    {
        return Poisoned;
    }
}

