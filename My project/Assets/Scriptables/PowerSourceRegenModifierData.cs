using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/PowerSourceRegenModifier")]
public class PowerSourceRegenModifierData : ModifierData
{
    public PowerSourceType powerSourceType;
    public int powerSourceRegenIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        if (stats.PowerSource.Type != powerSourceType)
            return;

        stats.RealStats.PowerSourceRegen += powerSourceRegenIncrease;
    }
}
