using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string description;
    public Sprite icon;
    public Rarity rarity;
    public ModifierData baseModifier;
    public List<ModifierData> modifiers;
    public UniqueEffect uniqueEffect;
}

public struct UniqueEffect
{
    public string effectName;
    public string effectDescription;
}

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
}
