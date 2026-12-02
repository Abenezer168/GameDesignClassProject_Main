using UnityEngine;
using UnityEngine.UI;

// The Options page: one slider for the music volume and one for the sound effects.
public class OptionsMenu : MonoBehaviour
{
    public Slider musicSlider, soundSlider;
    public AudioSource music;             // the menu music, so the change is heard right away

    void Start()
    {
        // Show the saved volumes (without calling the Set functions below).
        musicSlider.SetValueWithoutNotify(SaveManager.GetMusicVolume());
        soundSlider.SetValueWithoutNotify(SaveManager.GetSoundVolume());
    }

    // Called by the music slider when it moves. "volume" is from 0 to 1.
    public void SetMusicVolume(float volume)
    {
        SaveManager.SetMusicVolume(volume);
        music.volume = volume;
    }

    // Called by the sound slider when it moves. The new volume is used by the button clicks
    // and in the next scene that loads.
    public void SetSoundVolume(float volume)
    {
        SaveManager.SetSoundVolume(volume);
    }
}
