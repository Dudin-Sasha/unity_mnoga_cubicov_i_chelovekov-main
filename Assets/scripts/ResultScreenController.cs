using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultScreenController : MonoBehaviour
{
    public bool victory;
    public TMP_Text messageText;
    public TMP_Text timeText;
    void Start()
    {
        if (victory)
        {
            messageText.text = $"{SharedVariables.PlayerName.ToUpperInvariant()}, Вы победили!";
            timeText.text = FormatTime(SharedVariables.LastTime);
        }
        else
        {
            messageText.text = "Вы проиграли!";
            timeText.gameObject.SetActive(false);
        }
    }

    public static string FormatTime(float t)
    {
        int s = Mathf.FloorToInt(t);
        return $"{s / 60:00}:{s % 60:00}";
    }
}