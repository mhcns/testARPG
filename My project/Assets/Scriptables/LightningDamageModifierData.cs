using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/LightningDamageModifier")]
public class LightningDamageModifierData : ModifierData
{
    public float lightningDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.RealStats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Lightning)
            {
                dmg.Amount += (int)lightningDamageIncrease;
            }
            else
            {
                stats.RealStats.AddDamage(
                    new Damage((int)lightningDamageIncrease, DamageType.Lightning)
                );
            }
        }
    }
}
