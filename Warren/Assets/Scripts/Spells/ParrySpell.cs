using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParrySpell : AbilitySpell, IBlockDamage
{
    EntityResource resources;

    [Header("Parry")]
    public bool IsParrying;

    public override void Initialised(EntitySpells spell)
    {
        resources = spell.GetComponent<EntityResource>();

        base.Initialised(spell);
    }

    public override void OnEnabled() 
    { 
        base.OnEnabled();
        EntityInput.OnParryPressed += OnAbilityStarted; 
    }

    public override void OnDisabled() 
    { 
        base.OnDisabled();
        EntityInput.OnParryPressed -= OnAbilityStarted; 
    }

    public override async void OnAbilityStarted()
    {
        if (await IsAbilityActive()) return;

        base.OnAbilityStarted();

        IsParrying = true;
        Parry(); //TEMPORARY

        await BeginCooldown();
    }

    public override void OnAbilityEnd()
    {
        base.OnAbilityEnd();
        IsParrying = false;
    }

    public bool BlockDamage()
    {
        if (IsParrying) Parry();
        
        return IsParrying;
    }

    public virtual void Parry()
    {
        resources.AddSpellCharges(1);
        OnAbilityEnd();
    }

    
}
