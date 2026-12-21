using UnityEngine;

public static class SharedVariables
{
    private static GameSettings _settings;

    // Автоматически загружает настройки из папки Resources при первом обращении
    public static GameSettings Settings
    {
        get
        {
            if (_settings == null)
            {
                _settings = Resources.Load<GameSettings>("Settings");
                if (_settings == null)
                {
                    Debug.LogError("Не найден файл Settings в папке Resources! Используются настройки по умолчанию.");
                    _settings = ScriptableObject.CreateInstance<GameSettings>();
                }
            }
            return _settings;
        }
        // Позволяет на лету подменять настройки (например, при выборе сложности в меню)
        set => _settings = value;
    }

    // Настройки уровня (читаются из ScriptableObject)
    public static float cellSize => Settings.cellSize;
    public static int gridHeight => Settings.gridHeight;
    public static int gridWidth => Settings.gridWidth;
    public static float timeToDeleteFloor => Settings.timeToDeleteFloor;
    public static int oppSteps => Settings.oppSteps;

    // Настройки сложности
    public static int stonesCount => Settings.stonesCount;
    public static int heartsCount => Settings.heartsCount;
    public static float timeToStoneFall => Settings.timeToStoneFall;

    // Настройки игрока
    public static float playerSpeed => Settings.playerSpeed;

    // Слои
    public static LayerMask floorLayer => Settings.floorLayer;
    public static LayerMask stoneLayer => Settings.stoneLayer;

    // Динамические данные текущей сессии (их лучше оставить в памяти, а не в ассете)
    public static string PlayerName = "";
    public static string LastTime = "";
}
