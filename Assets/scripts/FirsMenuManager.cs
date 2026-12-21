using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEditor.Tilemaps;

public class FirsMenuManager : MonoBehaviour
{
    [SerializeField] private Button targetButton;
    private TMP_InputField nameField;
    private SceneLoader SL;
    private void Start() {
        nameField = GameObject.Find("NameInput").GetComponent<TMP_InputField>();

        SL = GameObject.Find("SceneFader").GetComponent<SceneLoader>();
    }

    public void StartGame()
    {
        string name = nameField.text;
        if (name.Length < 15 && name.Length > 1)
        {
            SetName(name);
            SL.FadeToScene("Field");
        }
    }
    private void SetName(string name)
    {
        try
        {
            SharedVariables.PlayerName = name;
            Debug.Log($"Имя {name} сохранено");
        }
        catch (System.Exception e)
        {
            Debug.Log($"не сохранено с ошибкой: {e}");
            throw;
        }

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (targetButton != null && targetButton.gameObject.activeInHierarchy && targetButton.interactable)
            {
                targetButton.onClick.Invoke();
            }
        }
    }
}

