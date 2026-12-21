using UnityEngine;

[CreateAssetMenu(fileName = "Settings", menuName = "Game/Game Settings")]
public class GameSettings : ScriptableObject
{
    [Header("Настройки уровня")]
    public float cellSize = 1f;
    public int gridHeight = 10;
    public int gridWidth = 10;
    public float timeToDeleteFloor = 1f;
    public int oppSteps = 10;

    [Header("Настройки сложности")]
    public int stonesCount = 5;
    public int heartsCount = 5;
    public float timeToStoneFall = 1f;

    [Header("Настройки игрока")]
    public float playerSpeed = 5f;

    [Header("Слои")]
    public LayerMask floorLayer;
    public LayerMask stoneLayer;
}
