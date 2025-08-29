using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]

public class Item : ScriptableObject
{
    public string itemName;
    public float weight;
    public Sprite icon;
    public ItemType type;
    public int maxStackSize = 99;
    [Header("Usable Item Effects")]
        public bool isUsable = false;
        public int healthRestore = 0;    // +20 HP
        public int hungerRestore = 0;    // +30 Faim
        public int thirstRestore = 0;    // +25 Soif
        public string description = "";
    public void Remove(Item item)
    {
        return;
    }
}

public enum ItemType
{
    Food,
    Water,
    Material,
    Tool
}