using UnityEngine;

public class ApplyBurningWeaponSpell : Spell, IAdjustWeaponDamage, IAdjustWeaponStatus
{
    [Header("Burning Spell")]
    public float WeaponDamageIncrease;

    public StatusEffect Burning;

    public float AdjustWeaponDamage(float initialDmg)
    {
        return WeaponDamageIncrease + initialDmg;
    }

    public StatusEffect ApplyWeaponStatus()
    {
        return Burning;
    }
}
