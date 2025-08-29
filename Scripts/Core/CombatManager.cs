using UnityEngine;
using System.Collections.Generic;

public class CombatManager : MonoBehaviour
{
    [Header("Game Data")]
    public MapData currentMap;

    [Header("Player")]
    public PlayerCombat playerCombat;

    [Header("Visual Feedback")]
    public Color highlightColor = Color.green;
    
    // ENUM = liste de constantes nommées pour représenter des états
    // Plus lisible que des int : au lieu de state = 0, 1, 2
    // On a state = PlayerTurn, EnemyTurn, GameOver
    public enum CombatState
    {
        PlayerTurn,   // = 0 en interne (tour du joueur)
        EnemyTurn,    // = 1 en interne (tour de l'ennemi)
        GameOver      // = 2 en interne (fin de combat)
    }

    // État actuel du combat
    public CombatState currentState = CombatState.PlayerTurn;
    
    // VARIABLES PRIVÉES - Données internes du système
    private int[,] gridData;              // Copie des données 0/1 de la map
    private List<Vector2Int> validMoveCells; // Liste des positions où le player peut aller
    
    // DICTIONARY = comme un annuaire téléphonique (Clé → Valeur)
    // Vector2Int = Clé (position grid comme (2,3))
    // CombatTile = Valeur (le script CombatTile à cette position)
    // Usage : allTiles[(2,3)] = le bouton qui est en position (2,3)
    // Plus rapide que parcourir 60 boutons pour trouver celui en (2,3)
    private Dictionary<Vector2Int, CombatTile> allTiles;

    // SINGLETON = 1 seule instance dans toute la scène
    // Permet d'accéder au CombatManager depuis n'importe où
    public static CombatManager Instance;

    // AWAKE = appelée AVANT Start(), même si GameObject désactivé
    // Parfait pour initialiser les Singletons
    void Awake()
    {
        Instance = this; // Permet CombatManager.Instance.OnTileClicked(x,y)
    }

    // START = appelée au premier frame, après Awake
    void Start()
    {
        InitializeCombat(); // Lance l'initialisation du combat
    }

    // INITIALIZECOMBAT = setup initial de tout le système
    void InitializeCombat()
    {
        // Vérifier qu'on a bien une map assignée
        if (currentMap != null)
        {
            // 1. Récupère les données 0/1 de la map (obstacles, cases libres)
            gridData = currentMap.GetGridData();
            Debug.Log($"Combat initialisé avec la map: {currentMap.mapName}");
            
            // 2. Place le player à sa position de départ (définie dans MapData)
            playerCombat.SetPosition(currentMap.playerSpawnPos);
            
            // 3. Efface tous les highlights (cases vertes/colorées)
            ClearAllHighlights();
            
            // 4. Lance le premier tour du joueur
            StartPlayerTurn();
        }
        else
        {
            Debug.LogError("Aucune map assignée au CombatManager!");
        }
    }

    // STARTPLAYERTURN = début du tour joueur
    public void StartPlayerTurn()
    {
        currentState = CombatState.PlayerTurn; // Change l'état du combat
        ShowPossibleMoves(); // Highlight les cases où le player peut aller
        Debug.Log("Tour du joueur - Choisissez votre action");
    }

    // SHOWPOSSIBLEMOVES = calcule et affiche les cases accessibles au player
    void ShowPossibleMoves()
    {
        // À coder : calculer les cases dans un rayon de 4 du player
        // et les highlighter en vert
        Debug.Log("Affichage des mouvements possibles");

    }

    // CLEARALLHIGHLIGHTS = enlève tous les highlights colorés des cases
    void ClearAllHighlights()
    {
        // À coder : remettre toutes les cases à leur couleur normale
        Debug.Log("Highlights effacés");
    }

    // ONTILECLICKED = reçoit les clics des boutons CombatTile
    // Appelée depuis CombatTile.OnTileClicked()
    public void OnTileClicked(int x, int y)
    {
        Debug.Log($"CombatManager reçoit clic: ({x}, {y})");
        
        // Vérifie si c'est bien le tour du joueur avant d'agir
        if (currentState == CombatState.PlayerTurn)
        {
            TryMovePlayer(x, y); // Tente de déplacer le player
        }
        else
        {
            Debug.Log("Ce n'est pas le tour du joueur!");
        }
    }

    // TRYMOVEPLAYER = vérifie si le mouvement est valide et l'exécute
    void TryMovePlayer(int x, int y)
    {
        // À coder : 
        // 1. Vérifier si la case (x,y) est dans validMoveCells
        // 2. Si oui, déplacer le player et finir le tour
        // 3. Si non, afficher un message d'erreur
        Debug.Log($"Tentative de mouvement vers ({x}, {y})");
    }
    void CalculatePossibleMoves()
    {
        // 1. Setup initial
        Vector2Int playerPos = playerCombat.GetCurrentPosition();
        Vector2Int[] directions = {
            new Vector2Int(0, 1),   // HAUT
            new Vector2Int(1, 0),   // DROITE  
            new Vector2Int(0, -1),  // BAS
            new Vector2Int(-1, 0)   // GAUCHE
        };
        
        // 2. Reset des données précédentes
        validMoveCells = new List<Vector2Int>();
        
        // 3. Structures BFS
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, int> distances = new Dictionary<Vector2Int, int>();
        
        // 4. Commence par le player
        queue.Enqueue(playerPos);
        distances[playerPos] = 0;
        
        // 5. BFS Loop
        while(queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            int currentDistance = distances[current];
            
            // Stop à 4 steps
            if(currentDistance >= 4) continue;
            
            // Regarde les 4 directions
            foreach(Vector2Int direction in directions)
            {
                Vector2Int neighbor = current + direction;
                
                // Déjà visitée ?
                if(distances.ContainsKey(neighbor)) continue;
                
                // Dans les limites ?
                if(neighbor.x < 0 || neighbor.x >= currentMap.width || 
                neighbor.y < 0 || neighbor.y >= currentMap.height) continue;
                
                // Walkable ?
                if(gridData[neighbor.y, neighbor.x] != 0) continue;
                
                // Case valide ! L'ajouter
                int newDistance = currentDistance + 1;
                distances[neighbor] = newDistance;
                queue.Enqueue(neighbor);
                
                // L'ajouter aux cases possibles (sauf position player)
                if(neighbor != playerPos)
                {
                    validMoveCells.Add(neighbor);
                }
            }
        }
        
        Debug.Log($"{validMoveCells.Count} cases accessibles trouvées");
    }
}