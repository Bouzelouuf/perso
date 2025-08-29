using UnityEngine;
using System.Collections.Generic;

public class Inventory
{
    [Header("Inventory Settings")]
    public List<ItemStack> stacks = new List<ItemStack>();
    public float maxWeight = 30f;
    
public float GetTotalWeight()
{
    float totalWeight = 0f;
    
    foreach(ItemStack stack in stacks)
    {
        // Directement utiliser la quantité du stack !
        totalWeight += stack.item.weight * stack.quantity;
        
       // Debug.Log($"{stack.item.itemName} x{stack.quantity} = {stack.item.weight * stack.quantity}kg");
    }
    
    return totalWeight;
}

    public int CountItem(Item targetItem)
    {
        foreach(ItemStack stack in stacks)
        {
            if (stack.item.itemName == targetItem.itemName)
                return stack.quantity;
        }
        return 0;
    }
    
    public bool CanAddItem(Item newItem)
    {
        return GetTotalWeight() + newItem.weight <= maxWeight;
    }
    
    public void AddItem(Item newItem, int quantity)
    {
        // Recherche d'un stack existant
        foreach(ItemStack stack in stacks)
        {
            if (stack.item.itemName == newItem.itemName)
            {
                stack.quantity += quantity; // ← Ajouter la quantité complète
                Debug.Log($"Stack mis à jour: {newItem.itemName} x{stack.quantity}");
                return;
            }
        }
        
        // Créer un nouveau stack avec la quantité
        ItemStack newStack = new ItemStack();
        newStack.item = newItem;
        newStack.quantity = quantity; // ← Quantité complète directement
        stacks.Add(newStack);
        Debug.Log($"Nouveau stack créé: {newItem.itemName} x{quantity}");
    }

    public void AddItem(Item newItem)
    {
        // Recherche d'un stack existant
        foreach(ItemStack stack in stacks)
        {
            if (stack.item.itemName == newItem.itemName)
            {
                stack.quantity++;
                Debug.Log($"Stack mis à jour: {newItem.itemName} x{stack.quantity}");
                return;
            }
        }
        
        // Créer un nouveau stack avec 1 item
        ItemStack newStack = new ItemStack();
        newStack.item = newItem;
        newStack.quantity = 1;
        stacks.Add(newStack);
        Debug.Log($"Nouveau stack créé: {newItem.itemName} x1");
    }

    int CountSameItems(Item targetItem)
    {
        int count = 0;
        foreach(ItemStack stack in stacks)
        {
            if (stack.item.itemName == targetItem.itemName)
                count++;
        }
        return count;
    }
    
    public void RemoveItem(Item item)
    {
        item.Remove(item);
        //Debug.Log($"Retiré: {item.itemName}");
    }
}