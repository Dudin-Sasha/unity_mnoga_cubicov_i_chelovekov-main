using TMPro;
using UnityEngine;

public class ResultScreenController : MonoBehaviour
{
    public TMP_Text label;
    public TMP_Text messageText;
    public TMP_Text timeText;

    private void Start()
    {
        string playerName = SharedVariables.PlayerName;
        bool isVictory = GameManager.CauseOfDeath == DeathCause.None;

        timeText.gameObject.SetActive(isVictory);
        if (isVictory)
        {
            timeText.text = SharedVariables.LastTime;
        }

        (string title, string message, Color color) = GameManager.CauseOfDeath switch
        {
            DeathCause.Stone => ("Поражение", "Цеза-а-а-арь! 😭😭", Color.red),
            DeathCause.Fall => ("Поражение", $"{playerName}, это не так-то не спарта", Color.red),
            DeathCause.NoPath => ("Поражение", $"{playerName} больше не найдет все предметы", Color.red),
            _ => ("Победа", $"Поздравляю {playerName}, неплохой забег", Color.green)
        };

        label.text = title;
        messageText.text = message;
        messageText.color = color;
    }

    public void toScene(string sceneName)
    {
        SceneLoader.Instance.FadeToScene(sceneName);
    }
}
