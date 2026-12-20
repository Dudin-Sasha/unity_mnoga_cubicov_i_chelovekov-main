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
    
    }

    public static void SmashPlayer()
    {
        causeOfDeath = "stone";
    }

    public static void WinPlayer(string time)
    {
        causeOfDeath = "none";
        SaveResult(time);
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