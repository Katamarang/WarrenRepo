using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UltEvents;

public class EntityHealth : Entity
{
    // class for controlling the health of an entity, and applying status effects to it.

    [Header("Health")]
    public int MaxHealth;
    public int CurrentHealth = 50;

    [SerializeField] UltEvent OnEntityDeath;

    private void Awake()
    {
        CurrentHealth = MaxHealth;
    }

    public void Load()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth <= 0) { print(gameObject.name + " Death"); OnDeath(); }
    }

    public void OnDeath()
    {
        OnEntityDeath?.Invoke();
    }  

}
