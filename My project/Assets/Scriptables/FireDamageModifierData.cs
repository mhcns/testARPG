using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/FireDamageModifier")]
public class FireDamageModifierData : ModifierData
{
    public float fireDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Fire)
            {
                dmg.Amount += (int)fireDamageIncrease;
            }
            else
            {
                stats.AddDamage(new Damage((int)fireDamageIncrease, DamageType.Fire));
            }
        }
    }
}