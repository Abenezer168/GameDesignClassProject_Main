using UnityEngine;
using UnityEngine.UI;

// Sound for the whole scene (one SceneAudio in every scene):
//   - Music: fades in at the start, fades out when the run ends, can change to new music (the boss fight),
//     and sounds muffled while the game is paused.
//   - Ambience: a quiet background loop (wind and city on the roofs, a machine hum inside the tower).
//   - A click sound on every button.
public class SceneAudio : MonoBehaviour
{
    // Any script can reach it with SceneAudio.instance.
    public static SceneAudio instance;

    public AudioSource music;
    public AudioSource ambience;          // optional: empty in the menus
    public AudioClip clickSound;
    public float fadeTime = 1.5f;         // seconds a music fade takes

    // Plays the clicks. "static" = shared and kept when a new scene loads.
    static AudioSource clickPlayer;

    bool fadingOut;                       // true when the music should go silent
    AudioClip nextMusic;                  // music to start after the old music has faded out
    AudioLowPassFilter muffle;            // cuts the high sounds, for the "muffled" pause effect

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        music.volume = 0f;                // start silent, then fade in (see Update)
        muffle = music.gameObject.AddComponent<AudioLowPassFilter>();
        muffle.cutoffFrequency = 22000f;  // 22000 = not muffled

        if (ambience != null) ambience.volume = 0.5f * SaveManager.GetSoundVolume();

        // Find every button in the scene (also hidden ones, like on the Pause screen) and add the click.
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            button.onClick.AddListener(PlayClick);
    }

    void Update()
    {
        // The volume the music should have right now.
        float target = SaveManager.GetMusicVolume();
        if (fadingOut || nextMusic != null) target = 0f;

        // Move the volume a little towards the target every frame, so a full fade takes fadeTime seconds.
        // "unscaled" time keeps working while the game is paused.
        float step = SaveManager.GetMusicVolume() / fadeTime * Time.unscaledDeltaTime;
        music.volume = Mathf.MoveTowards(music.volume, target, step);

        // Changing music: once the old music is silent, start the new one (it then fades in).
        if (nextMusic != null && music.volume == 0f)
        {
            music.clip = nextMusic;
            music.Play();
            nextMusic = null;
        }
    }

    // ---------- Called by other scripts ----------

    public void FadeOutMusic() { fadingOut = true; }

    public void ChangeMusic(AudioClip clip) { nextMusic = clip; }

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

    void PlayClick()
    {
        // The first time: make an object that plays the clicks. DontDestroyOnLoad keeps it when a new scene
        // loads, so the click of a button like Play is not cut off.
        if (clickPlayer == null)
        {
            clickPlayer = new GameObject("ClickSoundPlayer").AddComponent<AudioSource>();
            DontDestroyOnLoad(clickPlayer.gameObject);
        }
        clickPlayer.PlayOneShot(clickSound, SaveManager.GetSoundVolume());
    }
}
