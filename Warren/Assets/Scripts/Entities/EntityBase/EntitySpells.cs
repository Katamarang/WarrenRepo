using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class EntitySpells : Entity
{
    [SerializeField] List<Spell> ActiveEntitySpells = new();
    [SerializeField] Transform SpellContainer;

    public UnityAction UpdateValues;

    private void Start()
    {
        UpdateValues?.Invoke();
    }

    public List<T> GetSpellsOfType<T>() where T : class
    {
        List<T> list = new List<T>();
        foreach (var spell in ActiveEntitySpells)
        {
            if (IsSpellValid<T>(spell))
            {
                list.Add(spell as T);
            }
        }

        return list;
    }

    private bool IsSpellValid<T>(Spell spell) where T : class
    {
        return spell is T;
    }

    public void ApplySpells(List<Spell> spells)
    {
        ResetSpells();

        foreach (var spell in spells)
        {
            Spell s = Instantiate(spell, SpellContainer);

            ActiveEntitySpells.Add(s);
            s.Initialised(this);
        }

        UpdateValues?.Invoke();
    }

    public void ResetSpells()
    {
        for (int i = 0; i < SpellContainer.childCount; i++)
        {
            Spell spell = ActiveEntitySpells[i];
            spell.OnDisabled();

            Destroy(SpellContainer.GetChild(i).gameObject);
        }   

        UpdateValues?.Invoke();
        ActiveEntitySpells.Clear();
    }
}

public interface IVariableValues { public void UpdateValues(); }
