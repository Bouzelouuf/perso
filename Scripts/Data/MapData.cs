using UnityEngine;

[CreateAssetMenu(fileName = "NewMap", menuName = "Combat/Map Data")]
public class MapData: ScriptableObject
{
    [Header("MapInfo")]
    public string mapName = "map_01";
    public int width = 10;
    public int height = 6;
    
    [Header("Map Layout")]
    [TextArea(6, 10)]
    public string mapLayout = 
    "0000000000\n" +
    "0001100000\n" +
    "0001100000\n" +
    "0000000000\n" +
    "0000110000\n" +
    "0000000000";

    [Header("Spawn Positions")]
    public Vector2Int playerSpawnPos = new Vector2Int(1,1);
    public Vector2Int enemySpawnPos = new Vector2Int(8,4);
    public Vector2Int exitposition = new Vector2Int(9,5);

    public int[,] GetGridData()
    {
        string[] lines = mapLayout.Split('\n');
        int[,] grid = new int[height, width];
        
        for(int y = 0; y < height; y++)
        {
            string line = lines[y].Replace(" ", "");
            for(int x = 0; x < width; x++)
            {
                if(x < line.Length)
                {
                    grid[y, x] = int.Parse(line[x].ToString());
                }
            }
        }
        return grid;
    }

    public bool IsWalkable(int x, int y)
    {
        int[,] grid = GetGridData();
        if(x < 0 || x >= width || y < 0 || y >= height) return false;
        return grid[y, x] == 0;
    }
}