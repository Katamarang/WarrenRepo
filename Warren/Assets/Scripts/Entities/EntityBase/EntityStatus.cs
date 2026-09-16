using System.Collections.Generic;
using UnityEngine;

public class EntityStatus : MonoBehaviour
{
    [SerializeField] Transform StatusContainer;
    [SerializeField] StatusUI StatusUI;
 

    public void ApplyStatusEffect(List<StatusEffect> statuses)
    {
        foreach (StatusEffect status in statuses)
        {
            ApplyOrReapply(status);
        }
    }

    public void RemoveStatusEffect(StatusEffect status)
    {
        StatusUI.DisableStatusUI(status.DamageType);
        Destroy(status.gameObject);
    }

    public void RemoveAllStatuses()
    {
        foreach (StatusEffect status in StatusContainer.GetComponentsInChildren<StatusEffect>())
        {
            RemoveStatusEffect(status);
        }
    }

    private void ApplyOrReapply(StatusEffect status)
    {
        if (!IsStatusApplied(status.DamageType, out StatusEffect existing))
        {
            existing = Instantiate(status, StatusContainer);
            StatusUI.EnableStatusUI(status.DamageType);
        }

        existing.OnStatusApplied(this);
    }

    private bool IsStatusApplied(DamageType damageType, out StatusEffect returnedStatus)
    {
        foreach(StatusEffect effect in StatusContainer.GetComponentsInChildren<StatusEffect>())
        {
            if (effect.DamageType == damageType)
            {
                returnedStatus = effect;
                return true;
            }
        }

        returnedStatus = null;
        return false;
    }
}
