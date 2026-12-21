using UnityEngine;

public enum DeathCause
{
    None,
    Stone,
    Fall,
    NoPath
}

public static class GameManager
{
    public static DeathCause CauseOfDeath { get; private set; }
    public static bool IsGameOver { get; private set; }

    public static void Reset()
    {
        CauseOfDeath = DeathCause.None;
        IsGameOver = false;
    }

    public static void FallPlayer() => EndGame(DeathCause.Fall);

    public static void SmashPlayer() => EndGame(DeathCause.Stone);

    public static void NoPathPlayer() => EndGame(DeathCause.NoPath);

    public static void WinPlayer(string time)
    {
        if (IsGameOver) return;
        SharedVariables.LastTime = time;
        SaveResult(time);
        EndGame(DeathCause.None);
    }

    private static void EndGame(DeathCause cause)
    {
        if (IsGameOver) return;
        IsGameOver = true;
        CauseOfDeath = cause;
        SceneLoader.Instance.FadeToScene("EndScreen");
    }

    private static void SaveResult(string time)
    {
        Debug.Log($"Результат: {SharedVariables.PlayerName}, время {time} — это пока заглушка");
    }

    public static string FormatTime(float time)
    {
        int totalSeconds = Mathf.FloorToInt(time);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }
}
