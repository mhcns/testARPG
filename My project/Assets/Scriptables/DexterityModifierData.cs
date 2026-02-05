using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/DexteritySourceModifier")]
public class DexterityModifierData : ModifierData
{
    public int dexterityIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Dexterity += dexterityIncrease;
    }
}
