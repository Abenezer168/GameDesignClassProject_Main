using UnityEngine;
using UnityEngine.UI;

// Controls music, background sounds, and sound zones.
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

    void Awake()
    {
        if (!isSoundZone)
        {
            instance = this;
        }
    }

    // Sets up the audio and adds a click sound to every button.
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

    // Fades the music and switches tracks.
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

    // Changes the sound when the player passes the zone.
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

    public void FadeOutMusic()
    {
        fadingOut = true;
    }

    // Fades to a new music track.
    public void ChangeMusic(AudioClip clip)
    {
        nextMusic = clip;
    }

    public void ChangeAmbience(AudioClip clip)
    {
        if (ambience == null)
        {
            return;
        }
        ambience.clip = clip;
        ambience.Play();
    }

    // Muffles the music while the game is paused.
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

    // Keeps the click sound playing when the scene changes.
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
