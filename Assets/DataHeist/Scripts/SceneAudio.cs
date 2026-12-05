using UnityEngine;
using UnityEngine.UI;

// Sound for the whole scene (one SceneAudio in every scene):
//   - Music: fades in at the start, fades out when the run ends, can change to new music (the boss fight),
//     and sounds muffled while the game is paused.
//   - Ambience: a quiet background loop (wind and city on the roofs, a machine hum inside the tower).
//   - A click sound on every button.
public class SceneAudio : MonoBehaviour
{
    public static SceneAudio instance;   // any script can use SceneAudio.instance

    public AudioSource music;
    public AudioSource ambience;          // optional: empty in the menus
    public AudioClip clickSound;
    public float fadeTime = 1.5f;         // seconds a music fade takes

    static AudioSource clickPlayer;       // kept when a new scene loads, so clicks are not cut off

    bool fadingOut;                       // true when the music should go silent
    AudioClip nextMusic;                  // music to start after the old music has faded out
    AudioLowPassFilter muffle;            // cuts the high sounds, for the "muffled" pause effect

    // Lets other scripts find this one.
    void Awake()
    {
        instance = this;
    }

    // Starts the music silent, sets the ambience volume and adds the click sound to every button.
    void Start()
    {
        music.volume = 0f;
        muffle = music.gameObject.AddComponent<AudioLowPassFilter>();
        muffle.cutoffFrequency = 22000f;  // 22000 = not muffled

        if (ambience != null) ambience.volume = 0.5f * SaveManager.GetSoundVolume();

        // Also hidden buttons, like the ones on the Pause screen.
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            button.onClick.AddListener(PlayClick);
    }

    // Fades the music in or out, and starts the next music once the old one is silent.
    void Update()
    {
        float target = SaveManager.GetMusicVolume();
        if (fadingOut || nextMusic != null) target = 0f;

        // "unscaled" time keeps working while the game is paused.
        float step = SaveManager.GetMusicVolume() / fadeTime * Time.unscaledDeltaTime;
        music.volume = Mathf.MoveTowards(music.volume, target, step);

        if (nextMusic != null && music.volume == 0f)
        {
            music.clip = nextMusic;
            music.Play();
            nextMusic = null;
        }
    }

    // Fades the music out (when the run ends).
    public void FadeOutMusic() { fadingOut = true; }

    // Fades out the current music and then plays this one.
    public void ChangeMusic(AudioClip clip) { nextMusic = clip; }

    // Switches to another background loop.
    public void ChangeAmbience(AudioClip clip)
    {
        if (ambience == null) return;
        ambience.clip = clip;
        ambience.Play();
    }

    // Muffled music while paused: only the low sounds get through.
    public void Muffle(bool on)
    {
        if (on) muffle.cutoffFrequency = 700f;
        else muffle.cutoffFrequency = 22000f;
    }

    // Plays the button click sound.
    void PlayClick()
    {
        if (clickPlayer == null)
        {
            clickPlayer = new GameObject("ClickSoundPlayer").AddComponent<AudioSource>();
            DontDestroyOnLoad(clickPlayer.gameObject);
        }
        clickPlayer.PlayOneShot(clickSound, SaveManager.GetSoundVolume());
    }
}
