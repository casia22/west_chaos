using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/New Item")]
public class Item : ScriptableObject
{
    public string itemName;
    public Sprite itemImage;
    // itemtype用于标识物品的类型，例如武器、防具、消耗品等。
    public ItemType itemType;
    public enum ItemType
    {
        Consumable,
        Equipment,
        Weapon,
        Material
    }
    [TextArea]
    public string itemInfo;
    public bool equip;
}
