using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/PowerSourceModifier")]
public class PowerSourceModifierData : ModifierData
{
    public PowerSourceType powerSourceType;
    public int powerSourceIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        if (stats.PowerSource.Type != powerSourceType)
            return;

        stats.RealStats.PowerSource.Max += powerSourceIncrease;
    }
}
