using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic; 

public abstract class WeaponSpell : AbilitySpell
{
    [Header("Weapon")]
    public Target[] IsAttacking;
    [SerializeField] float baseRadius;
    protected float finalRadius;

    [SerializeField] int baseDamage;
    protected int finalDamage;

    List<StatusEffect> equipedStatuses;

    public override void OnEnabled()
    {
        base.OnEnabled();
        EntityInput.OnAttackStarted += OnAbilityStarted;
        //EntityInput.OnAttackCanceled += OnAbilityEnded;
    }

    public override void OnDisabled()
    {
        base.OnDisabled();      
        EntityInput.OnAttackStarted -= OnAbilityStarted;
        //EntityInput.OnAttackCanceled -= OnAbilityEnded;
    }

    public override void UpdateValues()
    {
        base.UpdateValues();

        AdjustWeaponRadius();
        AdjustWeaponDamage();

        ApplyWeaponStatusEffect();

        AdjustWeaponCooldown();
        AdjustWeaponDuration();
    }

    #region Weapon Mods
    private void ApplyWeaponStatusEffect()
    {
        equipedStatuses = new List<StatusEffect>();

        foreach (IAdjustWeaponStatus statusSpell in EntitySpell.GetSpellsOfType<IAdjustWeaponStatus>())
        {
            equipedStatuses.Add(statusSpell.ApplyWeaponStatus());
        }
    }

    private void AdjustWeaponDamage()
    {
        finalDamage = baseDamage;

        foreach (IAdjustWeaponDamage damageSpell in EntitySpell.GetSpellsOfType<IAdjustWeaponDamage>())
        {
            finalDamage = Mathf.RoundToInt(damageSpell.AdjustWeaponDamage(finalDamage));
        }
    }

    private void AdjustWeaponRadius()
    {
        finalRadius = baseRadius;

        foreach (IAdjustWeaponRadius radiusSpell in EntitySpell.GetSpellsOfType<IAdjustWeaponRadius>())
        {
            finalRadius += radiusSpell.AdjustWeaponRadius(finalRadius);
        }
    }

    private void AdjustWeaponCooldown()
    {
        finalAbilityCooldown = baseAbilityCooldown;
        
        foreach (IAdjustWeaponCooldown cooldownSpell in EntitySpell.GetSpellsOfType<IAdjustWeaponCooldown>())
        {
            finalAbilityCooldown += cooldownSpell.AdjustWeaponCooldown(finalAbilityCooldown);
        }
    }

    private void AdjustWeaponDuration()
    {
        finalAbilityDuration = baseAbilityDuration;

        foreach (IAdjustWeaponDuration durationSpell in EntitySpell.GetSpellsOfType<IAdjustWeaponDuration>())
        {
            finalAbilityDuration += durationSpell.AdjustWeaponDuration(finalAbilityDuration);
        }
    }

    #endregion

    
    public HitInfo CalculateHitInfo()
    {
        return new HitInfo(finalDamage, equipedStatuses);
    }
}

public struct HitInfo
{
    public int Damage;
    public List<StatusEffect> Effects;

    public HitInfo(int damage, List<StatusEffect> effects)
    {
        Damage = damage;
        Effects = effects;
    }
}

public enum Target
{
    Enemy,
    Player
}
