using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultScreenController : MonoBehaviour
{
    // public bool victory;
    public TMP_Text label;
    public TMP_Text messageText;
    public TMP_Text timeText;
    private string playerName = SharedVariables.PlayerName;
    private string cause = GameManager.causeOfDeath;

    void Start()
    {
        switch (cause)
        {
            case("stone"):
                timeText.gameObject.SetActive(false);
                ScreenChanger("Поражение","Цеза-а-а-арь! 😭😭",Color.red);
                break;
            case ("fall"):
            {
                timeText.gameObject.SetActive(false);
                ScreenChanger("Поражение", $"{playerName}, это не так-то не спарта", Color.red);
                break;
            }
            default:
                    string time = timeText.text = GameManager.FormatTime(SharedVariables.LastTime);
                    ScreenChanger("Победа",
                    $"Поздравляю {playerName}, неплохой забег", Color.green);
                    // SaveResult(playerName,time); перенесу в геймМенеджер
                    break;
        }
    }


    private void ScreenChanger(string Label, string text, Color textColor)
    {

        messageText.text = text;
        messageText.color = textColor;
        timeText.gameObject.SetActive(false);
    }


}