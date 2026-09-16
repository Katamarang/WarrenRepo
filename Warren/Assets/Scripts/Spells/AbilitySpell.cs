using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class AbilitySpell : Spell
{
    // ability spells are those that require input from the player.

    [Header("Ability")]
    [SerializeField] protected float baseAbilityDuration;
    protected float finalAbilityDuration;
    [SerializeField] protected float baseAbilityCooldown;
    protected float finalAbilityCooldown;
    bool isAbilityActive;
    [SerializeField] float bufferFrames;

    [Header("Animation")]
    [SerializeField] DirectionalAnim animationClips;
    [SerializeField] string animationSetName;
    [SerializeField] string triggerName;

    protected EntityInput EntityInput;
    protected EntityMovement EntityMovement;
    
    PlayerAnimator Animator;

    public override void Initialised(EntitySpells spell)
    {     
        EntityMovement = spell.GetComponent<EntityMovement>();
        EntityInput = spell.GetComponent<EntityInput>();

        Animator = spell.GetComponent<PlayerAnimator>();

        Animator.SetAnimation(animationSetName, animationClips);

        base.Initialised(spell);
    }

    public virtual void OnAbilityStarted()
    {
        EntityMovement.StopMovement();
        Animator.SetAnimTrigger(triggerName);
    }

    protected async Awaitable<bool> IsAbilityActive()
    {
        for (float i = 0; i < bufferFrames; i += Time.deltaTime)
        {
            if (!isAbilityActive) return false;
            await Awaitable.WaitForSecondsAsync(Time.deltaTime);
        }
              
        return true;
    }

    public virtual void OnAbilityReleased() { OnAbilityEnd(); }

    public virtual void OnAbilityEnd()
    {
        EntityMovement.StartMovement();
    }

    protected async Awaitable BeginCooldown()
    {
        isAbilityActive = true;

        await Awaitable.WaitForSecondsAsync(finalAbilityDuration);

        OnAbilityEnd();

        await Awaitable.WaitForSecondsAsync(finalAbilityCooldown);

        isAbilityActive = false;
    }
}
