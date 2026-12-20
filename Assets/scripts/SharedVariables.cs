using UnityEngine;

public static class SharedVariables
{
    [Header("ячейки")]
        [Tooltip("нужна для генерации, расчета длины шага, и для расчёта падения камней")] public static float sellSize = 1f; 
        [Tooltip("Высота карты")] public static int gridHeight = 10;
        [Tooltip("Ширина карты")] public static int gridWidth = 10;

        [Tooltip("Примерное время за которое ячейка удалится")] public static float timeToDeleteFloor = 1f;
        [Tooltip("количество шагов за которые прозрачность упадет до нуля, и удалится объект")] public static int oppSteps = 10;


    [Header("Настройки уровня")]
        public static int stonesCount = 5;
        public static int heartsCount = 5;

    [Header("камни")]
        [Tooltip("Примерное время до падения камня")]public static float timeToStoneFall = 1f;


    [Header("игрок")]
        [Tooltip("Имя игрока")] public static string PlayerName;
        [Tooltip("Скорость игрока")] public static float playerSpeed = 5f;

    [Header("Общее")]
        public static LayerMask floorLayer;
        public static LayerMask stoneLayer;

        public static float LastTime;

}
