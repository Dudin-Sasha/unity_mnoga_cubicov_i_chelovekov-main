using UnityEngine;

public static class SharedVariables
{
    // настройки уровня
        public static float sellSize = 1f;//влияет на scale, длину шага и еще чота 
        public static int gridHeight = 10;//ячейки в высоту
        public static int gridWidth = 10; //ячейки в ширину
        public static float timeToDeleteFloor = 1f; //время на удаление пола
        public static int oppSteps = 10; //плавность удаление пола


    //настройки сложности
        public static int stonesCount = 5;//количество камней
        public static int heartsCount = 5;//количество сердец
        public static float timeToStoneFall = 1f; //время до падения камня

    //раздел с игроком
        public static string PlayerName; //имя игрока
        public static float playerSpeed = 5f;//скорость игрока
    
    // Слои
        public static LayerMask floorLayer;
        public static LayerMask stoneLayer;
        public static float LastTime;//рудимент как по мне

}
