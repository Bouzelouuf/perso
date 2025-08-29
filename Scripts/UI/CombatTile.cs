using UnityEngine;
using UnityEngine.UI;

public class CombatTile : MonoBehaviour
{
    [Header("Grid Position")]
    public int gridX;
    public int gridY;

    private Button tileButton;  // "private" pas "privat"
    
    void Start()
    {
        ExtractCoordinatesFromName();
        tileButton = GetComponent<Button>();
        tileButton.onClick.AddListener(OnTileClicked);
    }
    
    void ExtractCoordinatesFromName()
    {
        string tileName = gameObject.name;
        string[] parts = tileName.Split('_');  // ".Split" pas "Split"

        if (parts.Length == 3)  // "Length" pas "Lengnt"
        {
            gridX = int.Parse(parts[1]);
            gridY = int.Parse(parts[2]);
            Debug.Log($"Tile {tileName} → Coordonnées: ({gridX}, {gridY})");
        }
    }
    
    public void OnTileClicked()
    {
        Debug.Log($"Case cliquée: ({gridX}, {gridY})");
        CombatManager.Instance.OnTileClicked(gridX, gridY); // ← Tu passes tes variables
    }
}