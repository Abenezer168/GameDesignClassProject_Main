using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Written by our team. The menu buttons use it to change scenes and to quit.
// Each button's "On Click ()" list in the Inspector says which function to call.
public class ButtonManagerScript : MonoBehaviour
{
    // The scene we came from (static = remembered when a new scene loads).
    private static string lastSceneName;

    // Main Menu only: the "LEVEL 2" button. It can be pressed once Level 1 is complete (grey before that).
    public Button level2Button;

    void Start()
    {
        if (level2Button != null) level2Button.interactable = SaveManager.HasDataShard("Level1");
    }

    // Loads a scene by name, for example the Play button calls LoadGameScene("Level1").
    public void LoadGameScene(string SceneName)
    {
        lastSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(SceneName);
        Debug.Log("Scene is being loaded: " + SceneName);
    }

    // Goes back to the scene we came from, or to the main menu.
    public void LoadPreviousScene()
    {
        if (!string.IsNullOrEmpty(lastSceneName)) SceneManager.LoadScene(lastSceneName);
        else
        {
            Debug.Log("No previous scene recorded, loading Main Menu instead.");
            SceneManager.LoadScene("MainMenu");
        }
    }

    // Called by the Exit button.
    public void QuitGame()
    {
        Debug.Log("Player is quitting.");
        Application.Quit();               // works in the built game

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;   // stops Play mode in the editor
        #endif
    }
}
