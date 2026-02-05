using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/LightningDamageModifier")]
public class LightningDamageModifierData : ModifierData
{
    public float lightningDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Lightning)
            {
                dmg.Amount += (int)lightningDamageIncrease;
            }
            else
            {
                stats.AddDamage(new Damage((int)lightningDamageIncrease, DamageType.Lightning));
            }
        }
    }
}