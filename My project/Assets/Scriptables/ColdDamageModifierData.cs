using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ColdDamageModifier")]
public class ColdDamageModifierData : ModifierData
{
    public float coldDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.RealStats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Cold)
            {
                dmg.Amount += (int)coldDamageIncrease;
            }
            else
            {
                stats.RealStats.AddDamage(new Damage((int)coldDamageIncrease, DamageType.Cold));
            }
        }
    }
}
