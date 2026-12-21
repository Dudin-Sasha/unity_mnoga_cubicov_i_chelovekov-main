using UnityEngine;

public static class GameManager{
    public static string causeOfDeath;
    public static void ResetReason()
    {
        causeOfDeath = "";
    }

    public static void FallPlayer()
    {
        causeOfDeath = "fall";
        toScene();
    }

    public static void SmashPlayer()
    {
        causeOfDeath = "stone";
        toScene();
    }

    public static void WinPlayer(string time)
    {
        causeOfDeath = "none";
        SharedVariables.LastTime = time;
        SaveResult(time);
        toScene();
    }
    
    public static void NoPathPlayer()
    {
        causeOfDeath = "NoPath";
        toScene();
    }

    private static void toScene()
    {
        SceneLoader.Instance.FadeToScene("EndScreen");
    }

    private static void SaveResult(string time)
    {
        string name = SharedVariables.PlayerName;
        Debug.Log("это просто заглушка ехехехе");
    }
    public static string FormatTime(float t)
    {
        int s = Mathf.FloorToInt(t);
        return $"{s / 60:00}:{s % 60:00}";
    }    
}