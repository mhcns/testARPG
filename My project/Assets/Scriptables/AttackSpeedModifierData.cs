using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/AttackSpeedModifier")]
public class AttackSpeedModifierData : ModifierData
{
    public int attackSpeedIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.AttackSpeed += attackSpeedIncrease;
    }
}
