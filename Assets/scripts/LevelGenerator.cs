using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LevelGenerator : MonoBehaviour
{
    public static LevelGenerator Instance; // Для доступа из скрипта плитки/игрока

    [Header("Настройки сетки")]
    public GameObject floorPrefab;
    public GameObject heartsPrefab;
    public GameObject StonePrefab;
    public GameObject Player;

    [Tooltip("Левый нижний угол")] 
    public Vector2 FirstPosition;
    private int gridY;
    private int gridX;
    private float tileSize; 
    [SerializeField] private int stones;
    [SerializeField] private int hearts;

    // Сетка проходимости: true — по клетке можно идти, false — там камень или пол уже исчез
    private bool[,] walkableGrid;
    // Список всех активных сердец на уровне
    private List<GameObject> activeHearts = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        gridX = SharedVariables.gridWidth;
        gridY = SharedVariables.gridHeight;
        tileSize = SharedVariables.сellSize;
        stones = SharedVariables.stonesCount;
        hearts = SharedVariables.heartsCount;

        walkableGrid = new bool[gridX, gridY];

        MoveTo((float)gridX / 2f, (float)gridY / 2f, GameObject.Find("Main Camera"));
        GenerateGrid();
        GenerateObj();
        GenerateAt(0, 0, Player);
    }

    void GenerateGrid()
    {
        for (int x = 0; x < gridX; x++)
        {
            for (int y = 0; y < gridY; y++)
            {
                GenerateAt(x, y, floorPrefab);
                walkableGrid[x, y] = true; // Изначально весь пол целый
            }
        }
    }

    void GenerateObj()
    {
        List<Vector2Int> heartPositions = new List<Vector2Int>();
        HashSet<Vector2Int> stonePositions = new HashSet<Vector2Int>();

        bool isValidLevel = false;
        int generationAttempts = 0;

        while (!isValidLevel && generationAttempts < 100)
        {
            generationAttempts++;
            heartPositions.Clear();
            stonePositions.Clear();

            HashSet<Vector2Int> occupied = new HashSet<Vector2Int>
            {
                new Vector2Int(0, 0)
            };

            int safety = 0;
            while (heartPositions.Count < hearts && safety < 1000)
            {
                safety++;
                Vector2Int pos = new Vector2Int(Random.Range(0, gridX), Random.Range(0, gridY));
                if (occupied.Add(pos)) heartPositions.Add(pos);
            }

            safety = 0;
            while (stonePositions.Count < stones && safety < 1000)
            {
                safety++;
                Vector2Int pos = new Vector2Int(Random.Range(0, gridX), Random.Range(1, gridY));
                if (occupied.Add(pos)) stonePositions.Add(pos);
            }

            isValidLevel = IsInitialLevelSolvable(heartPositions, stonePositions);
        }

        activeHearts.Clear();
        foreach (Vector2Int pos in heartPositions)
        {
            GameObject heartObj = GenerateAt(pos.x, pos.y, heartsPrefab);
            activeHearts.Add(heartObj);
        }

        foreach (Vector2Int pos in stonePositions)
        {
            GenerateAt(pos.x, pos.y, StonePrefab);
            walkableGrid[pos.x, pos.y] = false; // Помечаем камни как непроходимые
        }
    }

    // Перевод мировых координат в индексы сетки (x, y)
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt((worldPos.x - FirstPosition.x) / tileSize);
        int y = Mathf.RoundToInt((worldPos.y - FirstPosition.y) / tileSize);
        return new Vector2Int(x, y);
    }

    // Вызывается в момент, когда игрок наступил на плитку (она начинает исчезать)
    public void OnTileStepped(Vector3 tileWorldPos, Vector3 playerWorldPos)
    {
        Vector2Int tileCoord = WorldToGrid(tileWorldPos);
        
        // Помечаем плитку как недоступную для повторного прохода
        if (IsInsideGrid(tileCoord))
        {
            walkableGrid[tileCoord.x, tileCoord.y] = false;
        }

        // Проверяем, остались ли пути ко всем несобранным сердцам
        if (!CanReachAllRemainingHearts(playerWorldPos))
        {
            GameManager.NoPathPlayer();
        }
    }

    private bool CanReachAllRemainingHearts(Vector3 playerWorldPos)
    {
        // Удаляем из списка уже собранные (уничтоженные) сердца
        activeHearts.RemoveAll(h => h == null);

        // Если все сердца уже собраны — уровень пройден
        if (activeHearts.Count == 0) return true;

        Vector2Int start = WorldToGrid(playerWorldPos);
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        queue.Enqueue(start);
        visited.Add(start);

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            foreach (Vector2Int dir in directions)
            {
                Vector2Int next = current + dir;

                if (!IsInsideGrid(next) || visited.Contains(next))
                    continue;

                // Проверяем, цела ли плитка и нет ли там камня
                if (!walkableGrid[next.x, next.y])
                    continue;

                visited.Add(next);
                queue.Enqueue(next);
            }
        }

        // Проверяем, можно ли дойти до КАЖДОГО оставшегося сердца
        foreach (GameObject heart in activeHearts)
        {
            Vector2Int heartCoord = WorldToGrid(heart.transform.position);
            if (!visited.Contains(heartCoord))
            {
                return false; // Одно из сердец отрезано!
            }
        }

        return true;
    }

    private bool IsInsideGrid(Vector2Int coord)
    {
        return coord.x >= 0 && coord.x < gridX && coord.y >= 0 && coord.y < gridY;
    }

    bool IsInitialLevelSolvable(List<Vector2Int> targetHearts, HashSet<Vector2Int> obstacles)
    {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Vector2Int start = new Vector2Int(0, 0);
        queue.Enqueue(start);
        visited.Add(start);

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            foreach (Vector2Int dir in directions)
            {
                Vector2Int next = current + dir;
                if (!IsInsideGrid(next) || visited.Contains(next) || obstacles.Contains(next))
                    continue;

                visited.Add(next);
                queue.Enqueue(next);
            }
        }

        foreach (Vector2Int heart in targetHearts)
        {
            if (!visited.Contains(heart)) return false;
        }
        return true;
    }

    GameObject GenerateAt(int x, int y, GameObject type)
    {
        Vector3 spawnPosition = new Vector3(FirstPosition.x + x * tileSize, FirstPosition.y + y * tileSize, 0);
        GameObject spawnTile = Instantiate(type, spawnPosition, Quaternion.identity);
        spawnTile.transform.parent = this.transform;
        return spawnTile;
    }

    void MoveTo(float x, float y, GameObject obj)
    {
        Vector3 newPosition = new Vector3(FirstPosition.x + x * tileSize, FirstPosition.y + (y - 0.5f) * tileSize, obj.transform.position.z);
        obj.transform.position = newPosition;
    }
}
