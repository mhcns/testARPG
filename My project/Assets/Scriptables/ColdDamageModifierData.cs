using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ColdDamageModifier")]
public class ColdDamageModifierData : ModifierData
{
    public float coldDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Cold)
            {
                dmg.Amount += (int)coldDamageIncrease;
            }
            else
            {
                stats.AddDamage(new Damage((int)coldDamageIncrease, DamageType.Cold));
            }
        }
    }
}