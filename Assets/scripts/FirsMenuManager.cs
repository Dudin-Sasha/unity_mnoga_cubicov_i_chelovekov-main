using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FirsMenuManager : MonoBehaviour
{
    [SerializeField] private Button targetButton;
    [SerializeField] private TMP_InputField nameField;

    private void Start()
    {
        if (nameField == null)
        {
            nameField = GameObject.Find("NameInput").GetComponent<TMP_InputField>();
        }
    }

    public void StartGame()
    {
        string playerName = nameField.text.Trim();
        if (playerName.Length <= 1 || playerName.Length >= 15) return;
        if (SceneLoader.Instance == null) return;

        SharedVariables.PlayerName = playerName;
        Debug.Log($"Имя {playerName} сохранено");
        SceneLoader.Instance.FadeToScene("Field");
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Return) && !Input.GetKeyDown(KeyCode.KeypadEnter)) return;

        if (targetButton != null && targetButton.gameObject.activeInHierarchy && targetButton.interactable)
        {
            targetButton.onClick.Invoke();
        }
    }
}
