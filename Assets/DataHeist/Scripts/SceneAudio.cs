// UnityEngine gives us Unity's basic types (MonoBehaviour, AudioSource, AudioClip, GameObject).
using UnityEngine;
// UnityEngine.UI gives us the user-interface types, here Button.
using UnityEngine.UI;

// SceneAudio takes care of sound in a scene. There is one on the "SceneAudio" object in every scene.
// It does two jobs: it sets the music to the volume chosen in Options,
// and it makes every button play a click sound when it is pressed.
public class SceneAudio : MonoBehaviour
{
    // The AudioSource on the "Music" object, which plays this scene's music.
    public AudioSource music;

    // The click sound (an audio file), dragged in in the Inspector.
    public AudioClip clickSound;

    // The AudioSource that plays the clicks. It is created on the first click (see PlayClick).
    // "static" means it is shared and remembered even after a new scene loads.
    static AudioSource clickPlayer;

    // Start() is called by Unity once, when the scene starts.
    void Start()
    {
        // Set the music's volume to the value saved in Options.
        music.volume = SaveManager.GetMusicVolume();

        // FindObjectsByType<Button> finds every Button in the scene. "FindObjectsInactive.Include" also
        // finds the hidden ones, such as the buttons on the Pause and Game Over screens.
        // "foreach" repeats the code inside { } once for each button found.
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            // Add PlayClick to the list of functions the button runs when it is clicked.
            button.onClick.AddListener(PlayClick);
        }
    }

    // Runs every time any button is clicked.
    void PlayClick()
    {
        // "== null" means "doesn't exist yet". This is true only on the very first click of the game.
        if (clickPlayer == null)
        {
            // Create a new empty GameObject called "ClickSoundPlayer" and give it an AudioSource to play sounds.
            clickPlayer = new GameObject("ClickSoundPlayer").AddComponent<AudioSource>();

            // Normally every object is deleted when a new scene loads. DontDestroyOnLoad keeps this one,
            // so a click on a button that loads another scene (like Play) is not cut off.
            DontDestroyOnLoad(clickPlayer.gameObject);
        }

        // Play the click once.
        clickPlayer.PlayOneShot(clickSound);
    }
}
