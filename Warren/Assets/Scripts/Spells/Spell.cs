using UnityEngine;

public abstract class Spell : MonoBehaviour, IVariableValues
{
    [Header("Spell")]
    public string Name;

    [TextArea(3, 5)] 
    public string Desc;

    [Space(10)]
    public Sprite IconSprite;

    protected EntitySpells EntitySpell;

    public virtual void Initialised(EntitySpells spell) 
    { 
        EntitySpell = spell;

        OnEnabled();
    }

    public virtual void OnEnabled() { EntitySpell.UpdateValues += UpdateValues; }

    public virtual void OnDisabled() { EntitySpell.UpdateValues -= UpdateValues; }

    public virtual void UpdateValues() { }
}

//public interface IAdjustValue { public float AdjustValue(float initialValue); }
//public interface IApplyStatus { public DamageType ApplyStatusEffect(); }

#region Weapon Mods
public interface IAdjustWeaponDamage { public float AdjustWeaponDamage(float initialDmg); }
public interface IAdjustWeaponRadius { public float AdjustWeaponRadius(float initialRad); }
public interface IAdjustWeaponDuration { public float AdjustWeaponDuration(float initialSpd); }
public interface IAdjustWeaponCooldown { public float AdjustWeaponCooldown(float initialCld); }
public interface IAdjustWeaponStatus { public StatusEffect ApplyWeaponStatus(); }
public interface IBlockDamage { public bool BlockDamage(); }
#endregion

#region Player Mods
public interface IAdjustPlayerSpeed {  public float AdjustPlayerSpeed(float initialSpd); }
#endregion

public enum DamageType
{
    None,
    Fire,
    Lightning,
    Poison
}
