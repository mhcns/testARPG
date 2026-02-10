using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ArmorSourceModifier")]
public class ArmorModifierData : ModifierData
{
    public int armorIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Armor += armorIncrease;
    }
}
