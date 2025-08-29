using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ItemTooltip : MonoBehaviour
{
    [Header("Tooltip UI Elements")]
    public GameObject tooltipPanel;
    public Image itemIcon;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI effectsText;
    public TextMeshProUGUI descriptionText;

    private static ItemTooltip instance;

    void Awake()
    {
        instance = this;
        tooltipPanel.SetActive(false);
    }

    public static void ShowTooltip(Item item)  // ← Plus besoin de position !
    {
        if (instance == null || !item.isUsable) return;
        
        // Remplir les infos
        instance.itemIcon.sprite = item.icon;
        instance.itemNameText.text = item.itemName;
        
        string effects = "";
        if (item.healthRestore > 0) effects += $"+{item.healthRestore} HP\n";
        if (item.hungerRestore > 0) effects += $"+{item.hungerRestore} Faim\n";
        if (item.thirstRestore > 0) effects += $"+{item.thirstRestore} Soif\n";
        
        instance.effectsText.text = effects;
        instance.descriptionText.text = item.description;
        
        // PAS de positionnement - il reste où vous l'avez mis dans Unity !
        instance.tooltipPanel.SetActive(true);
    }
    
    public static void HideTooltip()
    {
        if (instance != null)
            instance.tooltipPanel.SetActive(false);
    }
}