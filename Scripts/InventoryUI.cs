using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic; 
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    [Header("UI References")]
    public Transform slotsContainer;
    public GameObject panel;
    public TextMeshProUGUI weightText;
    
    private Image[] inventorySlots;
    private Text[] quantityTexts;
    private Inventory currentInventory;
    private bool isOpen = false;
    

    [Header("Click Detection")]  // ← AJOUTER ICI
    public int columns = 7;
    public float slotSize = 32f;
    public float spacing = 10f;

    [Header("Selection")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    [Header("References")]
    public LootZone lootZone;
    public UI uiManager;

    private List<int> selectedSlots = new List<int>();  // Slots sélectionnés

    void Start()
    {
        inventorySlots = slotsContainer.GetComponentsInChildren<Image>();
        panel.SetActive(false);
        AddButtonsToSlots();
        CreateQuantityTexts();
    }
    
    public void SetInventory(Inventory inventory)
    {
        currentInventory = inventory;
        UpdateDisplay();
    }
    
    public void UpdateDisplay()
    {
        if (currentInventory == null || inventorySlots == null) return;
        
        // Vider tous les slots
        for(int i = 0; i < inventorySlots.Length; i++)
        {
            if (selectedSlots.Contains(i))
                inventorySlots[i].color = selectedColor;  // Jaune si sélectionné  
            else
                inventorySlots[i].color = new Color(1,1,1,0.3f);
        }
        
        // Afficher les items
        for (int i = 0; i < inventorySlots.Length && i < currentInventory.stacks.Count; i++)
        {
            inventorySlots[i].sprite = currentInventory.stacks[i].item.icon;            //inventorySlots[i].color = Color.white;
            if (selectedSlots.Contains(i))
                inventorySlots[i].color = selectedColor;  // Jaune si sélectionné  
            else
                inventorySlots[i].color = normalColor;
            int quantity = currentInventory.stacks[i].quantity;
            if (quantity > 1)
                quantityTexts[i].text = "x" + quantity;
            else
                quantityTexts[i].text = "";  // Pas de texte si quantité = 1
        }
        for (int i = currentInventory.stacks.Count; i < inventorySlots.Length; i++)
        {
            quantityTexts[i].text = "";  // Pas de texte pour les slots vides
        }
        
        // Mettre à jour le poids
        if (weightText != null)
        {
            weightText.text = $"{currentInventory.GetTotalWeight():F1} / {currentInventory.maxWeight:F1} kg";
        }
    }
    
    public void Show()
    {
        panel.SetActive(true);
        isOpen = true;
        UpdateDisplay();
        
        Debug.Log("uiManager est null ? " + (uiManager == null)); // ← AJOUTEZ ÇA
        
        if (uiManager != null)
        {
            Debug.Log("AVANT PauseGame: Time.timeScale = " + Time.timeScale); // ← AJOUTEZ ÇA
            uiManager.PauseGame();
            Debug.Log("APRÈS PauseGame: Time.timeScale = " + Time.timeScale); // ← AJOUTEZ ÇA
            Debug.Log("Jeu mis en pause - Inventaire ouvert");
        }
        else
        {
            Debug.Log("ERREUR: uiManager est null !"); // ← AJOUTEZ ÇA
        }
    }
    
    public void Hide()
    {
        panel.SetActive(false);
        isOpen = false;
        selectedSlots.Clear();
        ItemTooltip.HideTooltip();
        UpdateDisplay();  // Refresh pour enlever les couleurs jaunes
        if (uiManager != null)
        {
           uiManager.ResumeGame();
        }
    }

    public void OnSlotClicker(int slotIndex)
    {
        // Vérifier si le slot est vide
        if (slotIndex >= currentInventory.stacks.Count)
        {
            ItemTooltip.HideTooltip(); // ← Cacher tooltip si slot vide
            Debug.Log("Slot vide - sélection ignorée");
            return;
        }
        
        // Récupérer l'item cliqué
        Item clickedItem = currentInventory.stacks[slotIndex].item;
        
        // Afficher tooltip SEULEMENT si item utilisable
        if (clickedItem.isUsable)
        {
            //Vector3 mousePos = Mouse.current.position.ReadValue();
            ItemTooltip.ShowTooltip(clickedItem);
            //Debug.Log($"Tooltip affiché pour : {clickedItem.itemName}");
        }
        else
        {
            ItemTooltip.HideTooltip(); // ← Cacher tooltip si pas utilisable
            Debug.Log($"Item non utilisable : {clickedItem.itemName}");
        }
        
        // VOTRE LOGIQUE DE SÉLECTION EXISTANTE (gardez ça)
        if (selectedSlots.Contains(slotIndex))
        {
            selectedSlots.Remove(slotIndex);
            inventorySlots[slotIndex].color = normalColor;
        }
        else
        {
            selectedSlots.Add(slotIndex);
            inventorySlots[slotIndex].color = selectedColor;
        }
    }
    
    public void TakeSelectedItems()
    {
        //Debug.Log("=== BOUTON PRENDRE CLIQUÉ ===");
        //Debug.Log("Nombre de slots sélectionnés: " + selectedSlots.Count);
        
        if (selectedSlots.Count == 0)
        {
            Debug.Log("Aucun slot sélectionné !");
            return;
        }
        
        foreach(int slot in selectedSlots)
        {
            Debug.Log("Slot sélectionné: " + slot);
        }
        
        lootZone.TransferItems(selectedSlots);
        selectedSlots.Clear();
        UpdateDisplay();
    }

    public void UseSelectedItems()
    {
        Debug.Log("===Utiliser Items===");
         
        if (selectedSlots.Count == 0)
        {
            Debug.Log("Aucun slot sélectionné !");
            return;
        }

        foreach (int slotIndex in selectedSlots)
        {
            ItemStack stack = currentInventory.stacks[slotIndex];
            Debug.Log($"Jeter : {stack.item.itemName}");
            currentInventory.stacks.RemoveAt(slotIndex);
        }

    }

    public void TrashSelectedItems()
    {
        Debug.Log("===Jeter Items===");
        if (selectedSlots.Count == 0)
        {
            Debug.Log("Aucun slot sélectionné !");
            return;
        }
        foreach (int slotIndex in selectedSlots)
        {
            ItemStack stack = currentInventory.stacks[slotIndex];
            Debug.Log($"Jeter : {stack.item.itemName}");
            currentInventory.stacks.RemoveAt(slotIndex);
        }
        selectedSlots.Clear();  // ← Vider la sélection
        UpdateDisplay();        // ← Rafraîchir l'affichage
    }

    void AddButtonsToSlots()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            Button slotButton = inventorySlots[i].GetComponent<Button>();
            
            if (slotButton == null)
            {
                slotButton = inventorySlots[i].gameObject.AddComponent<Button>();
                //Debug.Log($"Button ajouté sur slot {i}");
            }
            
            // IMPORTANT : Capturer l'index et connecter le clic
            int slotIndex = i;
            slotButton.onClick.RemoveAllListeners();  // Nettoyer
            slotButton.onClick.AddListener(() => OnSlotClicker(slotIndex));  // Connecter !
            
            //Debug.Log($"Slot {i} connecté à OnSlotClicker");
        }
    }
    
    public void TakeAllItems()
    {
        if (currentInventory.stacks.Count == 0)
        {
            Debug.Log("Aucun item à prendre !");
            return;
        }
        
        // Créer une liste avec TOUS les indices
        List<int> allSlots = new List<int>();
        for (int i = 0; i < currentInventory.stacks.Count; i++)
        {
            allSlots.Add(i);
            //Debug.Log("Ajout du slot " + i + " à la liste");
        }
        
        // Transfer tout
        lootZone.TransferItems(allSlots);
        
        // Nettoyer
        selectedSlots.Clear();
        UpdateDisplay();
    }

    void CreateQuantityTexts()
    {
        quantityTexts = new Text[inventorySlots.Length];
        
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            GameObject textObj = new GameObject("QuantityText");
            textObj.transform.SetParent(inventorySlots[i].transform);
            
            Text quantityText = textObj.AddComponent<Text>();
            quantityText.fontSize = 14; // ← Plus gros
            quantityText.color = Color.black; // ← NOIR au lieu de blanc
            quantityText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            quantityText.alignment = TextAnchor.LowerRight;
            quantityText.fontStyle = FontStyle.Bold; // ← GRAS pour plus de visibilité

            // AJOUTER un contour blanc pour contraste
            Outline outline = textObj.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(1, -1);
            
            // NOUVEAU : Position relative au slot parent
            RectTransform rectTransform = textObj.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(1, 0); // ← Coin bas-droit
            rectTransform.anchorMax = new Vector2(1, 0); // ← Coin bas-droit
            rectTransform.anchoredPosition = new Vector2(-5, 5); // ← Petit décalage
            rectTransform.sizeDelta = new Vector2(30, 20); // ← Taille du texte
            
            quantityTexts[i] = quantityText;
        }
    }
}
