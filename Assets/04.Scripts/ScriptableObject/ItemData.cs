using UnityEngine;

public enum ItemType { Resource, Consumable }
public enum ConsumableType { Stamina, Health }

[System.Serializable]
public class ItemDataConsumable
{
    public ConsumableType type;
    public float value;
}

[CreateAssetMenu(fileName = "Item", menuName = "Items/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string displayName;
    [TextArea] public string description;
    public ItemType type;
    public Sprite icon;
    public GameObject dropPrefab;

    [Header("Stacking")]
    [Min(1)] public int maxStackAmount = 1;

    [Header("Consumable")]
    public ItemDataConsumable[] consumables;

    [Header("Pickup")]
    public bool applyOnPickup;
}