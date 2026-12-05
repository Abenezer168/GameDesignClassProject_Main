using UnityEngine;
using UnityEngine.SceneManagement;

// Written by our team. The menu buttons use it to change scenes and to quit.
// Each button's "On Click ()" list in the Inspector says which function to call.
public class ButtonManagerScript : MonoBehaviour
{
    // Loads a scene by name, for example LoadGameScene("Shop").
    public void LoadGameScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }

    // Called by the Exit button.
    public void QuitGame()
    {
        Application.Quit();               // works in the built game

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;   // stops Play mode in the editor
        #endif
    }
}
