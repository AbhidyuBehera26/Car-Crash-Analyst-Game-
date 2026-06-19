using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuAssets : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("The exact name of the Scene to load when Start Game is clicked.")]
    public string gameSceneName = "Garage Scene"; 

    private UIDocument _uiDocument;



    private void OnEnable()
    {
        _uiDocument = GetComponent<UIDocument>();

        if (_uiDocument == null)
        {
            Debug.LogError("MainMenuAssets: No UIDocument component found! Please attach one.");
            return;
        }

        var root = _uiDocument.rootVisualElement;

        var startButton = root.Q<Button>("StartButton");
        var quitButton = root.Q<Button>("ExitButton");

        if (startButton != null)
        {
            startButton.RegisterCallback<ClickEvent>(OnStartGameClicked);
        }
        else
        {
            Debug.LogError("MainMenuAssets: Could not find the Start button. Check your UXML names.");
        }

        if (quitButton != null)
        {
            quitButton.RegisterCallback<ClickEvent>(OnQuitClicked);
        }
        else
        {
            Debug.LogError("MainMenuAssets: Could not find the Quit button. Check your UXML names.");
        }
    }



    private void OnStartGameClicked(ClickEvent evt)
    {
        Debug.Log($"Loading: {gameSceneName}");
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnQuitClicked(ClickEvent evt)
    {
        Debug.Log("Quit Clicked!");
        Application.Quit();
        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
