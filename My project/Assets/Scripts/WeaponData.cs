using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/WeaponData")]
public class WeaponData : ItemData
{
    public WeaponType weaponType;
    public Damage damage;
    public float attackSpeed;

    [ShowIf("weaponType", WeaponType.Ranged)]
    public RangedWeaponData rangedWeaponData;

    [ShowIf("weaponType", WeaponType.Melee)]
    public MeleeWeaponData meleeWeaponData;
}

public enum WeaponType
{
    Melee,
    Ranged,
}

[System.Serializable]
public class MeleeWeaponData
{
    public float reach;
    public float swingArc;
    public float forwardForce;
}

[System.Serializable]
public class RangedWeaponData
{
    public float range;
    public Sprite projectileSprite;
    public float projectileSpeed;

    [Tooltip("Number of times the projectile can pierce enemies")]
    public int pierceTimes;
    public float knockbackForce;
}
