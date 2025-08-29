using UnityEngine;
using System.Collections.Generic;

public class LootZone : MonoBehaviour
{
    [Header("References")]
    public InventoryUI playerUI;    // PlayerInventoryUI
    public InventoryUI lootUI;      // LootInventoryUI
    
    [Header("Zone Configuration")]
    public string zoneName = "Forêt";
    public LootTable lootTable;
    
    private Inventory lootInventory = new Inventory();
    private Inventory playerInventory = new Inventory(); // Tu peux aussi récupérer depuis ailleurs

    void Start()
    {
        Debug.Log("Script LootZone démarré sur : " + gameObject.name);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("TRIGGER DÉTECTÉ avec : " + other.name + " - Tag : " + other.tag);
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("Le joueur est entré dans la zone de loot !");
        }
    }

    public void SearchForLoot()
    {
        //Debug.Log("Recherche de loot dans : " + zoneName);
        
        if (lootTable == null)
        {
            Debug.LogError("Pas de LootTable assignée !");
            return;
        }
        
        // Vider le loot précédent
        lootInventory.stacks.Clear();  // ✅ Corrigé
        
        foreach (LootItem lootItem in lootTable.possibleLoot)
        {
            float randomValue = Random.Range(0f, 100f);
        
            if (randomValue <= lootItem.dropChance)
            {
                int quantity = Random.Range(lootItem.minQuantity, lootItem.maxQuantity + 1);
                lootInventory.AddItem(lootItem.item ,quantity);
                //Debug.Log($"Trouvé : {lootItem.item.itemName} !");
                //lootInventory.AddItem(lootItem.item);
                //lootInventory.AddItem(lootItem.item);

                //Debug.Log("=== INVENTAIRES ===");
                //Debug.Log("Items dans loot: " + lootInventory.stacks.Count);      // ✅ Corrigé
                //Debug.Log("Items dans player: " + playerInventory.stacks.Count);  // ✅ Corrigé
            }
        }
        lootUI.SetInventory(lootInventory);
        lootUI.Show();
    }

    public void TransferItems(List<int> selectedSlots)
    {
        selectedSlots.Sort((a, b) => b.CompareTo(a));
        
        foreach(int slotIndex in selectedSlots)
        {
            if (slotIndex < lootInventory.stacks.Count)
            {
                ItemStack stackToTransfer = lootInventory.stacks[slotIndex];
                
                // SOLUTION TEMPORAIRE : Utiliser l'ancienne méthode en boucle
                for (int i = 0; i < stackToTransfer.quantity; i++)
                {
                    playerInventory.AddItem(stackToTransfer.item);
                }
                
                Debug.Log($"Transféré: {stackToTransfer.item.itemName} x{stackToTransfer.quantity}");
                lootInventory.stacks.RemoveAt(slotIndex);
            }
        }
        
        // IMPORTANT : Mettre à jour l'affichage !
        playerUI.SetInventory(playerInventory);
        playerUI.UpdateDisplay();
    }

    
}



