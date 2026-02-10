using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/HealthModifier")]
public class HealthModifierData : ModifierData
{
    public int healthIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Health.Max += healthIncrease;
    }
}
