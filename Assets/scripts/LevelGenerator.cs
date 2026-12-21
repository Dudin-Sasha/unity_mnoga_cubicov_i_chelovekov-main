using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LevelGenerator : MonoBehaviour
{
    public static LevelGenerator Instance { get; private set; }

    [Header("Настройки сетки")]
    public GameObject floorPrefab;
    public GameObject heartsPrefab;
    public GameObject StonePrefab;
    public GameObject Player;

    [Tooltip("Позиция центра клетки (0, 0)")]
    public Vector2 FirstPosition;

    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    private int gridWidth;
    private int gridHeight;
    private float tileSize;
    private bool[,] walkableGrid;
    private readonly List<GameObject> activeHearts = new();
    private Transform levelRoot;

    public int HeartsCount { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        gridWidth = SharedVariables.gridWidth;
        gridHeight = SharedVariables.gridHeight;
        tileSize = SharedVariables.cellSize;

        levelRoot = new GameObject("GeneratedLevel").transform;
        walkableGrid = new bool[gridWidth, gridHeight];

        CenterCamera();
        GenerateGrid();
        GenerateObjects();
        GenerateAt(0, 0, Player);
    }

    private void CenterCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        cam.transform.position = new Vector3(
            FirstPosition.x + (gridWidth - 1) * tileSize * 0.5f,
            FirstPosition.y + (gridHeight - 1) * tileSize * 0.5f,
            cam.transform.position.z);
    }

    private void GenerateGrid()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                GenerateAt(x, y, floorPrefab);
                walkableGrid[x, y] = true;
            }
        }
    }

    private void GenerateObjects()
    {
        int totalCells = gridWidth * gridHeight;
        int heartsToPlace = Mathf.Clamp(SharedVariables.heartsCount, 0, Mathf.Max(0, totalCells - 1));
        int stonesToPlace = Mathf.Clamp(SharedVariables.stonesCount, 0, Mathf.Max(0, totalCells - 1 - heartsToPlace));
        int stonesMinY = gridHeight > 1 ? 1 : 0;

        HashSet<Vector2Int> heartPositions = new();
        HashSet<Vector2Int> stonePositions = new();

        for (int attempt = 0; attempt < 100; attempt++)
        {
            heartPositions.Clear();
            stonePositions.Clear();

            HashSet<Vector2Int> occupied = new() { Vector2Int.zero };
            PlaceRandom(heartPositions, heartsToPlace, occupied, 0);
            PlaceRandom(stonePositions, stonesToPlace, occupied, stonesMinY);

            if (IsSolvable(heartPositions, stonePositions)) break;
        }

        HeartsCount = heartPositions.Count;
        activeHearts.Clear();
        foreach (Vector2Int pos in heartPositions)
        {
            activeHearts.Add(GenerateAt(pos.x, pos.y, heartsPrefab));
        }

        foreach (Vector2Int pos in stonePositions)
        {
            GenerateAt(pos.x, pos.y, StonePrefab);
            walkableGrid[pos.x, pos.y] = false;
        }
    }

    private void PlaceRandom(HashSet<Vector2Int> target, int count, HashSet<Vector2Int> occupied, int minY)
    {
        int attempts = 0;
        while (target.Count < count && attempts++ < 1000)
        {
            Vector2Int pos = new Vector2Int(Random.Range(0, gridWidth), Random.Range(minY, gridHeight));
            if (occupied.Add(pos)) target.Add(pos);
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
    public void OnTileStepped(Vector3 worldPos)
    {
        Vector2Int tileCoord = WorldToGrid(worldPos);
        if (IsInsideGrid(tileCoord))
        {
            walkableGrid[tileCoord.x, tileCoord.y] = false;
        }

        activeHearts.RemoveAll(heart => heart == null);
        if (activeHearts.Count == 0) return;

        HashSet<Vector2Int> reachable = ReachableFrom(tileCoord, pos => !walkableGrid[pos.x, pos.y]);

        foreach (GameObject heart in activeHearts)
        {
            if (!reachable.Contains(WorldToGrid(heart.transform.position)))
            {
                GameManager.NoPathPlayer();
                return;
            }
        }
    }

    // Камень упал из одной клетки в другую — обновляем проходимость
    public void OnStoneMoved(Vector2Int from, Vector2Int to)
    {
        if (IsInsideGrid(from) && Physics2D.OverlapPoint(GridToWorld(from), SharedVariables.floorLayer) != null)
        {
            walkableGrid[from.x, from.y] = true;
        }

        if (IsInsideGrid(to))
        {
            walkableGrid[to.x, to.y] = false;
        }
    }

    public bool IsInsideGrid(Vector2Int coord)
    {
        return coord.x >= 0 && coord.x < gridWidth && coord.y >= 0 && coord.y < gridHeight;
    }

    private bool IsSolvable(HashSet<Vector2Int> heartPositions, HashSet<Vector2Int> stonePositions)
    {
        HashSet<Vector2Int> reachable = ReachableFrom(Vector2Int.zero, pos => stonePositions.Contains(pos));

        foreach (Vector2Int heart in heartPositions)
        {
            if (!reachable.Contains(heart)) return false;
        }
        return true;
    }

    private HashSet<Vector2Int> ReachableFrom(Vector2Int start, System.Func<Vector2Int, bool> isBlocked)
    {
        HashSet<Vector2Int> visited = new();
        if (!IsInsideGrid(start)) return visited;

        Queue<Vector2Int> queue = new();
        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            foreach (Vector2Int dir in Directions)
            {
                Vector2Int next = current + dir;
                if (!IsInsideGrid(next) || visited.Contains(next) || isBlocked(next)) continue;

                visited.Add(next);
                queue.Enqueue(next);
            }
        }

        return visited;
    }

    private Vector3 GridToWorld(Vector2Int coord)
    {
        return new Vector3(FirstPosition.x + coord.x * tileSize, FirstPosition.y + coord.y * tileSize, 0f);
    }

    private GameObject GenerateAt(int x, int y, GameObject prefab)
    {
        Vector3 spawnPosition = GridToWorld(new Vector2Int(x, y));
        GameObject spawned = Instantiate(prefab, spawnPosition, Quaternion.identity);
        spawned.transform.SetParent(levelRoot, true);
        return spawned;
    }
}
