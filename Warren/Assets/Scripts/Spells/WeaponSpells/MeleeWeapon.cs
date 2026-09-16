using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeWeapon : WeaponSpell
{
    [Header("Melee Weapon")]
    [SerializeField] float launchPower;

    [SerializeField] Animator hitboxAnimator;

    public override async void OnAbilityStarted()
    {
        if (await IsAbilityActive()) return;
        
        base.OnAbilityStarted();

        hitboxAnimator.SetFloat("FaceX", EntityMovement._facing.x);
        hitboxAnimator.SetFloat("FaceY", EntityMovement._facing.y);
        hitboxAnimator.SetTrigger("Play");

        EntityMovement.LaunchTowardsFacing(launchPower);

        await BeginCooldown();
    }

    //TO DO
    // Implement Combos+

}
