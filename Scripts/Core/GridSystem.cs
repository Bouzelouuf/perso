using UnityEngine;

public class GridSystem : MonoBehaviour  // Il manquait ": MonoBehaviour"
{
    [Header("Map Data")]
    public MapData currentMap;

    void Start()
    {
        if (currentMap != null)  // "!currentMap" était incorrect
        {
            LoadMap(currentMap);
        }
    }

    void LoadMap(MapData mapData)  // Paramètre s'appelle "mapData"
    {
        int[,] gridData = mapData.GetGridData();
        Vector2Int playerStart = mapData.playerSpawnPos;  // Vector2Int, pas Vector2
        Vector2Int enemyStart = mapData.enemySpawnPos;
        Vector2Int exitPos = mapData.exitposition;  // "exitPosition" pas "exitposition"
        
        Debug.Log($"Map chargée: {mapData.mapName}");
    }
}