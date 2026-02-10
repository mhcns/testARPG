using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/CritDamageModifier")]
public class CritDamageModifierData : ModifierData
{
    public int critDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.CritDamage += critDamageIncrease;
    }
}
