using UnityEngine;

public abstract class StatusEffect : MonoBehaviour
{
    public DamageType DamageType;
    [SerializeField] protected float effectLength;
    
    protected EntityHealth EntityHealth; // the target of the status effect
    protected EntityStatus EntityStatus; // the target of the status effect
    protected float time;

    bool running;

    public virtual void OnStatusApplied(EntityStatus entity)
    {
        if (running) { OnStatusReapplied(); return; }

        EntityHealth = entity.GetComponent<EntityHealth>();
        EntityStatus = entity;
        running = true;
    }

    public virtual void OnStatusReapplied() { }

    private void Update()
    {
        OnStatusUpdate();
    }

    public virtual void OnStatusUpdate()
    {
        if (time > effectLength) { OnStatusEnd(); return; }
        time += Time.deltaTime;
    }

    public virtual void OnStatusEnd()
    {
        time = 0;
        running = false;

        EntityStatus.RemoveStatusEffect(this);
    }
}
