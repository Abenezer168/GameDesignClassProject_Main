// UnityEngine gives us Unity's basic types (MonoBehaviour, AudioSource).
using UnityEngine;
// UnityEngine.UI gives us the user-interface types, here the Slider.
using UnityEngine.UI;

// OptionsMenu runs the Options page: one slider for the music volume.
// It sits on the "OptionsMenu" object in the Options scene. ": MonoBehaviour" makes it a Unity component.
public class OptionsMenu : MonoBehaviour
{
    // The music slider on the page. It is dragged into this slot in the Inspector.
    public Slider musicSlider;

    // The AudioSource that plays the menu music, so a volume change can be heard right away.
    public AudioSource music;

    // Start() is called by Unity once, when the Options page opens.
    void Start()
    {
        // Move the music slider to the saved music volume.
        // "SetValueWithoutNotify" moves the slider without running SetMusicVolume below.
        musicSlider.SetValueWithoutNotify(SaveManager.GetMusicVolume());
    }

    // Called by the music slider every time it is moved (this is set in the slider's "On Value Changed"
    // list in the Inspector). "volume" is the slider's new value, from 0 to 1.
    public void SetMusicVolume(float volume)
    {
        // Save the new music volume so it is used in every scene and next time the game starts.
        SaveManager.SetMusicVolume(volume);

        // Change the volume of the music that is playing right now, so the player hears the change.
        music.volume = volume;
    }
}
