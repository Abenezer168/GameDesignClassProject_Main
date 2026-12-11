using UnityEngine;
using UnityEngine.SceneManagement;

// Controls the ending screen.
public class Ending : MonoBehaviour
{
    public AudioSource soundEffects;
    public AudioClip victorySound;

    void Start()
    {
        soundEffects.volume = SaveManager.GetSoundVolume();
        soundEffects.PlayOneShot(victorySound);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
