// UnityEngine gives us Unity's basic types (MonoBehaviour, Debug, Application).
using UnityEngine;
// UnityEngine.SceneManagement gives us SceneManager, which loads scenes (MainMenu, Level1, Shop, Options).
using UnityEngine.SceneManagement;

// ButtonManagerScript was written by our team. The menu buttons use it to move between scenes and to quit.
// It sits on the "ButtonManager" object in the MainMenu, Shop and Options scenes.
// Each button's "On Click ()" list in the Inspector says which function to call, and with which scene name.
public class ButtonManagerScript: MonoBehaviour
{

    //stores scene name so we can load previous scene. This is used when pressing on the back button on the options and shop screen.
    // "private" means only this script can use it; "static" means it is remembered even when a new scene loads.
    private static string lastSceneName;

    //This function loads whichever scene the user puts as the parameter
    // For example the Play button calls LoadGameScene("Level1"). "SceneName" is that name.
    public void LoadGameScene(string SceneName)
    {
        // Remember the name of the scene we are in now, so LoadPreviousScene can come back to it.
        lastSceneName = SceneManager.GetActiveScene().name;
        // Load the scene with the given name. The current scene is closed and the new one opens.
        SceneManager.LoadScene(SceneName);
        // Write a message in the Console window (only for checking; players don't see it).
        Debug.Log("Scene is being loaded: " + SceneName);
    }

    // Goes back to the scene we came from (not used by our current buttons, which load "MainMenu" directly).
    public void LoadPreviousScene()
    {
        //We check if the previous scene string is empty or null. if it is not null or empty we then load that scene, otherwise we load the mainmenu screen scene.
        // "!string.IsNullOrEmpty(...)" means "a scene name was remembered".
        if (!string.IsNullOrEmpty(lastSceneName))
        {
            // Load the remembered scene.
            SceneManager.LoadScene(lastSceneName);
        }
        // No scene was remembered.
        else
        {
            // Write a message in the Console.
            Debug.Log("No previous scene recorded, loading Main Menu instead.");
            // Go to the main menu instead.
            SceneManager.LoadScene("MainMenu");
        }
    }
    // Called by the Exit button on the main menu.
    public void QuitGame()
    {
        //Quits application
        // Write a message in the Console.
        Debug.Log("Player is quitting.");
        // Close the game. This only works in the finished (built) game, not inside the Unity editor.
        Application.Quit();

        //Simulates closing game but in unity editor
        // "#if UNITY_EDITOR" means the next line only exists when running inside the Unity editor:
        // there it stops Play mode, which is the editor's version of quitting.
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
