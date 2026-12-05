using UnityEngine;
using UnityEngine.UI;

// Sound for the whole scene (one SceneAudio in every scene):
//   - Music: fades in at the start, fades out when the run ends, can change to new music (the boss fight),
//     and sounds muffled while the game is paused.
//   - Ambience: a quiet background loop (wind and city on the roofs, a machine hum inside the tower).
//   - A click sound on every button.
// The same script is also used for sound zones (tick "Is Sound Zone"): empty objects in the level that
// play a sound and/or change the music or ambience once when the player runs past them.
public class SceneAudio : MonoBehaviour
{
    public static SceneAudio instance;

    public bool isSoundZone;

    [Header("Scene sound")]
    public AudioSource music;
    public AudioSource ambience;
    public AudioClip clickSound;
    public float fadeTime = 1.5f;

    [Header("Sound zone")]
    public AudioClip sound;
    public AudioClip newMusic;
    public AudioClip newAmbience;

    static AudioSource clickPlayer;

    bool fadingOut;
    AudioClip nextMusic;
    AudioLowPassFilter muffle;
    bool zoneDone;

    // Lets other scripts find the scene's SceneAudio.
    void Awake()
    {
        if (!isSoundZone)
        {
            instance = this;
        }
    }

    // Starts the music silent, sets the ambience volume and adds the click sound to every button.
    void Start()
    {
        if (isSoundZone)
        {
            return;
        }

        music.volume = 0f;
        muffle = music.gameObject.AddComponent<AudioLowPassFilter>();
        muffle.cutoffFrequency = 22000f;

        if (ambience != null)
        {
            ambience.volume = 0.5f * SaveManager.GetSoundVolume();
        }

        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    // Fades the music in or out, and starts the next music once the old one is silent.
    void Update()
    {
        if (isSoundZone)
        {
            SoundZoneUpdate();
            return;
        }

        float target = SaveManager.GetMusicVolume();
        if (fadingOut || nextMusic != null)
        {
            target = 0f;
        }

        float step = SaveManager.GetMusicVolume() / fadeTime * Time.unscaledDeltaTime;
        music.volume = Mathf.MoveTowards(music.volume, target, step);

        if (nextMusic != null && music.volume == 0f)
        {
            music.clip = nextMusic;
            music.Play();
            nextMusic = null;
        }
    }

    // A sound zone does its job once, when the player runs past.
    void SoundZoneUpdate()
    {
        if (zoneDone)
        {
            return;
        }
        if (GameManager.instance.player.transform.position.x < transform.position.x)
        {
            return;
        }

        zoneDone = true;
        GameManager.instance.PlaySound(sound);
        if (newMusic != null)
        {
            instance.ChangeMusic(newMusic);
        }
        if (newAmbience != null)
        {
            instance.ChangeAmbience(newAmbience);
        }
    }

    // Fades the music out (when the run ends).
    public void FadeOutMusic()
    {
        fadingOut = true;
    }

    // Fades out the current music and then plays this one.
    public void ChangeMusic(AudioClip clip)
    {
        nextMusic = clip;
    }

    // Switches to another background loop.
    public void ChangeAmbience(AudioClip clip)
    {
        if (ambience == null)
        {
            return;
        }
        ambience.clip = clip;
        ambience.Play();
    }

    // Muffled music while paused: only the low sounds get through.
    public void Muffle(bool on)
    {
        if (on)
        {
            muffle.cutoffFrequency = 700f;
        }
        else
        {
            muffle.cutoffFrequency = 22000f;
        }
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
