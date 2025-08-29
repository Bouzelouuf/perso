using UnityEngine;

[CreateAssetMenu(fileName = "NewLootTable", menuName = "Loot/LootTable")]
public class LootTable : ScriptableObject
{
    [Header("Loot Configuration")]
    public LootItem[] possibleLoot;
}

[System.Serializable]
public class LootItem
{
    public Item item;           // Référence vers ton Item existant
    [Range(0, 100)]
    public float dropChance = 50f;
    [Header("Quantity Range")]
    public int minQuantity = 1; // ← REMPLACER quantity par ça
    public int maxQuantity = 1; // ← ET AJOUTER ça
}