using UnityEngine;
using UltEvents;
using System.Collections.Generic;

public class Hurtbox : MonoBehaviour
{
    public Target Source;
    [SerializeField] UltEvent<int, List<StatusEffect>> OnHitEvent;
    EntitySpells spell;

    private void Awake() { spell = GetComponentInParent<EntitySpells>(); }

    public void OnHit(HitInfo hitInfo)
    {
        foreach (IBlockDamage block in spell.GetSpellsOfType<IBlockDamage>())
        {
            if (block.BlockDamage()) return;
        }
        
        OnHitEvent?.Invoke(hitInfo.Damage, hitInfo.Effects);
    }
}
