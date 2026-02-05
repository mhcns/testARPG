using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/HealthRegenModifier")]
public class HealthRegenModifierData : ModifierData
{
    public int healthRegenIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.HealthRegen += healthRegenIncrease;
    }
}
