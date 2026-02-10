using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/ModifierData")]
public abstract class ModifierData : ScriptableObject
{
    public abstract void ApplyModifier(CharacterStats stats);
}

public class Modifier
{
    public ModifierData Data { get; }
    public float Value { get; }

    public Modifier(ModifierData data, float value)
    {
        Data = data;
        Value = value;
    }

    public void Apply(CharacterStats stats)
    {
        Data.ApplyModifier(stats);
    }
}

public enum ModifierType
{
    AddFireDmg,
    AddColdDmg,
    AddLightningDmg,
    AddChaosDmg,
    IncreaseCritChance,
    IncreaseCritDamage,
    IncreaseAttackSpeed,
    IncreaseHealth,
    IncreasePowerSource,
    IncreaseArmor,
    IncreaseEvasion,
    IncreaseStrength,
    IncreaseDexterity,
    IncreaseIntellect,
    IncreaseFireResist,
    IncreaseColdResist,
    IncreaseLightningResist,
    IncreaseChaosResist,
    IncreaseHealthRegen,
    IncreasePowerSourceRegen,
    AddLifeSteal,
    AddManaSteal,
}
