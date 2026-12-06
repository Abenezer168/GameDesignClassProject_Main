using UnityEngine;
using UnityEngine.SceneManagement;

// The ending after Level 3: the city at night, a victory sound
// and a congratulations box with a Main Menu button.
public class Ending : MonoBehaviour
{
    public AudioSource soundEffects;
    public AudioClip victorySound;

    // Plays the victory sound once.
    void Start()
    {
        soundEffects.volume = SaveManager.GetSoundVolume();
        soundEffects.PlayOneShot(victorySound);
    }

    // Main Menu button. Coins, levels and characters are already saved at the end of Level 3.
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
