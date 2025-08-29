using UnityEngine;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour
{
    [Header("Player Stats")]
    public int movePoints = 4;        // Points de mouvement par tour
    public int currentHP = 100;       // Points de vie actuels
    public int maxHP = 100;          // Points de vie maximum
    
    [Header("Visual")]
    public Image playerIcon;         // L'icône du joueur sur la grille
    
    [Header("Position")]
    public Vector2Int currentPosition; // Position actuelle sur la grille (x, y)
    
    // VARIABLES PRIVÉES
    private RectTransform playerRect; // Transform de l'icône pour la positionner
    
    // START = initialisation du joueur
    void Start()
    {
        // Récupère le RectTransform de l'icône pour pouvoir la déplacer
        if (playerIcon != null)
        {
            playerRect = playerIcon.GetComponent<RectTransform>();
        }
        else
        {
            Debug.LogError("PlayerIcon non assigné dans PlayerCombat!");
        }
    }
    
    // SETPOSITION = place le joueur à une position spécifique sur la grille
    // Appelée par CombatManager.InitializeCombat()
    public void SetPosition(Vector2Int newPosition)
    {
        // Met à jour la position logique
        currentPosition = newPosition;
        
        // Met à jour la position visuelle
        UpdateVisualPosition();
        
        Debug.Log($"Player placé en position: ({currentPosition.x}, {currentPosition.y})");
    }
    
    // UPDATEVISUALPOSITION = synchronise la position visuelle avec la position logique
    void UpdateVisualPosition()
    {
        if (playerRect == null) return;
        
        // Trouve le bouton CombatTile à cette position pour copier sa position
        string tileName = $"Tile_{currentPosition.x}_{currentPosition.y}";
        GameObject targetTile = GameObject.Find(tileName);
        
        if (targetTile != null)
        {
            // Récupère la position du bouton cible
            RectTransform tileRect = targetTile.GetComponent<RectTransform>();
            
            // Copie cette position pour l'icône du joueur
            playerRect.anchoredPosition = tileRect.anchoredPosition;
            
            Debug.Log($"Position visuelle mise à jour: {playerRect.anchoredPosition}");
        }
        else
        {
            Debug.LogError($"Impossible de trouver le tile: {tileName}");
        }
    }
    
    // MOVETO = déplace le joueur vers une nouvelle position
    // Appelée par CombatManager.TryMovePlayer() après validation
    public void MoveTo(Vector2Int newPosition)
    {
        // Vérifie que la nouvelle position est différente de l'actuelle
        if (newPosition != currentPosition)
        {
            Vector2Int oldPosition = currentPosition;
            
            // Met à jour les positions
            SetPosition(newPosition);
            
            Debug.Log($"Player déplacé de ({oldPosition.x}, {oldPosition.y}) vers ({newPosition.x}, {newPosition.y})");
            
            // Ici on pourrait ajouter des animations plus tard
        }
        else
        {
            Debug.Log("Le joueur est déjà à cette position!");
        }
    }
    
    // GETCURRENTPOSITION = retourne la position actuelle du joueur
    // Utilisée par CombatManager pour calculer les mouvements possibles
    public Vector2Int GetCurrentPosition()
    {
        return currentPosition;
    }
    
    // GETMOVEPOINTS = retourne les points de mouvement disponibles
    // Utilisée par CombatManager pour calculer la portée
    public int GetMovePoints()
    {
        return movePoints;
    }
    
    // CANHEALTHPOTION = vérifie si le joueur peut utiliser une potion (futur)
    public bool CanUseHealthPotion()
    {
        return currentHP < maxHP; // Peut se soigner si pas à fond
    }
    
    // TAKEDAMAGE = fait subir des dégâts au joueur (pour plus tard avec les ennemis)
    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        
        Debug.Log($"Player prend {damage} dégâts. HP: {currentHP}/{maxHP}");
        
        // Vérifier si le joueur est mort
        if (currentHP <= 0)
        {
            Debug.Log("Player mort!");
            // Ici on pourrait déclencher un Game Over
        }
    }
    
    // HEAL = soigne le joueur (pour les potions plus tard)
    public void Heal(int healAmount)
    {
        currentHP += healAmount;
        if (currentHP > maxHP) currentHP = maxHP;
        
        Debug.Log($"Player soigné de {healAmount}. HP: {currentHP}/{maxHP}");
    }
}