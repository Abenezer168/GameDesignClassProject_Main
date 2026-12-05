using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Runs the level: coins, Data Shard, camera, health bars, sounds, pause, game over and level complete.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;   // any script can use GameManager.instance

    [Header("Level")]
    public PlayerController player;
    public Transform finishLine;          // reaching this x ends the level
    public Transform gameCamera;
    public string nextLevelName = "";     // empty = no next level
    public string nextMissionTitle = "";  // shown on the Level Complete screen, e.g. "MISSION 02: HALCYON TOWER"

    [Header("Screen")]
    public Text statusText;                               // "Coins: 25     Data Shard: 0/1"
    public RectTransform healthBarFill, healthBarFill2;   // red parts of the health bars
    public GameObject healthBar2;                         // second bar (only if bought)
    public GameObject pausePanel, gameOverPanel, levelCompletePanel, nextLevelButton;
    public Text gameOverReasonText, gameOverCoinsText;
    public Text levelCompleteCoinsText, levelCompleteTotalText, levelCompleteShardText;
    public Text nextMissionText;                          // "UNLOCKED: MISSION 02: HALCYON TOWER"
    public Text itemsText;                                // Shop items still active, under the health bars
    public Text lowHealthText;                            // "LOW HEALTH!" when only 1 health is left
    public Text noticeText;                               // short messages like "DATA SHARD SECURED"
    public GameObject bossBar;                            // boss name and health bar at the bottom
    public Text bossNameText;
    public RectTransform bossBarFill;

    [Header("Sounds")]
    public AudioSource soundEffects;                      // plays all the sound effects
    public AudioClip coinSound, dataShardSound, gameOverSound, levelCompleteSound, unlockSound;

    [Header("This run")]
    public int coinCount;
    public bool hasDataShard;
    public bool isGameOver;               // other scripts stop when this is true
    public bool hasKeycard;               // Level 2: opens the vault door

    [Header("Escape (Level 2)")]
    public float escapeTime = 0f;         // seconds to reach the exit after taking the Data Shard (0 = no escape)
    public AudioClip escapeMusic;
    public Image alarmLight;              // a red picture over the whole screen that flashes during the escape
    float escapeTimer;
    bool escaping;

    [Header("Level 3")]
    public ShutdownSequence shutdown;     // Level 3 only: plays the network shutdown instead of the Level Complete screen

    // Checkpoint: "static" values are kept when the scene reloads (Retry), so the run can restart there.
    static string checkpointScene = "";
    static float checkpointX;

    float cameraHeight;                   // the camera stays at this height
    float noticeTimer;                    // seconds the notice stays on screen

    // Lets other scripts find this one and makes sure the game is not paused.
    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    // Hides the screens and moves the player to the checkpoint after a Retry.
    void Start()
    {
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        levelCompletePanel.SetActive(false);
        cameraHeight = gameCamera.position.y;
        soundEffects.volume = SaveManager.GetSoundVolume();
        noticeText.gameObject.SetActive(false);
        bossBar.SetActive(false);

        if (checkpointScene == SceneManager.GetActiveScene().name)
        {
            player.transform.position = new Vector3(checkpointX, player.transform.position.y + 1f, 0f);
            ShowNotice("CHECKPOINT", new Color(0.55f, 1f, 1f));
        }
    }

    // Shows a short message in the middle of the screen for 2.5 seconds.
    public void ShowNotice(string message, Color color)
    {
        noticeText.text = message;
        noticeText.color = color;
        noticeText.gameObject.SetActive(true);
        noticeTimer = 2.5f;
    }

    // Shows the boss bar. health / maxHealth sets how full it is (1 = full).
    public void ShowBossBar(string bossName, int health, int maxHealth)
    {
        bossBar.SetActive(true);
        bossNameText.text = bossName;
        bossBarFill.localScale = new Vector3(Mathf.Clamp01(health / (float)maxHealth), 1f, 1f);
    }

    // Hides the boss bar.
    public void HideBossBar() { bossBar.SetActive(false); }

    // Called by a Checkpoint when the player runs past it.
    public void SaveCheckpoint(float x)
    {
        if (checkpointScene == SceneManager.GetActiveScene().name && checkpointX >= x) return;   // already saved
        checkpointScene = SceneManager.GetActiveScene().name;
        checkpointX = x;
        ShowNotice("CHECKPOINT", new Color(0.55f, 1f, 1f));
    }

    // Forgets the checkpoint (when the level is finished or left).
    static void ClearCheckpoint() { checkpointScene = ""; }

    // Updates the HUD, the escape timer and pause, and checks the finish line.
    void Update()
    {
        // The notice fades out at the end of its time.
        if (noticeTimer > 0f)
        {
            noticeTimer -= Time.deltaTime;
            Color c = noticeText.color;
            c.a = Mathf.Clamp01(noticeTimer / 0.5f);
            noticeText.color = c;
            if (noticeTimer <= 0f) noticeText.gameObject.SetActive(false);
        }

        statusText.text = "Coins: " + coinCount + "     Data Shard: " + (hasDataShard ? "1/1" : "0/1");
        itemsText.text = "";
        if (player.hasMagnet) itemsText.text += "MAGNET  ";
        if (player.hasBoots) itemsText.text += "BOOTS  ";
        if (hasKeycard) itemsText.text += "KEYCARD";

        // Escape: show the seconds left and flash the red alarm light.
        if (escaping)
        {
            statusText.text = "Coins: " + coinCount + "     ESCAPE: " + Mathf.CeilToInt(escapeTimer);
            alarmLight.color = new Color(1f, 0f, 0f, 0.12f + 0.12f * Mathf.Sin(Time.time * 8f));
        }
        int health = player.playerHealth, perBar = player.maxHealth;
        healthBarFill.localScale = new Vector3(Mathf.Clamp(health, 0, perBar) / (float)perBar, 1f, 1f);   // 1 = full, 0 = empty
        //healthBarFill2.localScale = new Vector3(Mathf.Clamp(health - perBar, 0, perBar) / (float)perBar, 1f, 1f);
        healthBar2.SetActive(player.healthBars == 2);

        // Low health warning: blinks while only 1 health is left.
        bool lowHealth = health == 1 && !isGameOver;
        lowHealthText.gameObject.SetActive(lowHealth);
        if (lowHealth) lowHealthText.enabled = (int)(Time.time * 3f) % 2 == 0;

        if (isGameOver) return;

        // Escape timer: out of time = caught.
        if (escaping)
        {
            escapeTimer -= Time.deltaTime;
            if (escapeTimer <= 0f) GameOver("Security caught you!");
        }

        // The Esc key pauses and resumes.
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Time.timeScale == 0f) ResumeGame(); else PauseGame();
        }

        // At the finish line: win with the Data Shard, lose without it.
        if (player.transform.position.x < finishLine.position.x) return;
        if (hasDataShard) LevelComplete(); else GameOver("You missed the Data Shard!");
    }

    // Moves the camera after the player has moved: 4 units ahead, at a fixed height.
    void LateUpdate()
    {
        gameCamera.position = new Vector3(player.transform.position.x + 4f, cameraHeight, -10f);
    }

    // Adds a coin and announces the double jump at 30 coins.
    public void AddCoin()
    {
        coinCount++;
        PlaySound(coinSound);
        if (coinCount == player.coinsForDoubleJump && !player.hasBoots)   // double jump unlocked
        {
            PlaySound(unlockSound);
            ShowNotice("DOUBLE JUMP UNLOCKED", new Color(0.55f, 1f, 1f));
        }
    }

    // Collects the Data Shard. In Level 2 this also starts the escape.
    public void CollectDataShard()
    {
        hasDataShard = true;
        PlaySound(dataShardSound);
        ShowNotice("DATA SHARD SECURED", new Color(1f, 0.25f, 0.65f));

        if (escapeTime > 0f)
        {
            escaping = true;
            escapeTimer = escapeTime;
            ShowNotice("DATA SHARD SECURED - LOCKDOWN! REACH THE EXIT!", new Color(1f, 0.54f, 0.3f));
            SceneAudio.instance.ChangeMusic(escapeMusic);
        }
    }

    // Plays a sound effect once. The pitch changes a tiny bit every time, so repeated sounds don't sound copy-pasted.
    public void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        soundEffects.pitch = Random.Range(0.95f, 1.05f);
        soundEffects.PlayOneShot(clip);
    }

    // Ends the run, saves the coins and shows the Game Over screen.
    public void GameOver(string reason)
    {
        if (isGameOver) return;
        isGameOver = true;
        StopAlarm();
        SaveManager.AddCoins(coinCount);
        SaveManager.UseUpItems();         // Shop items last one run
        StopMusic();
        PlaySound(gameOverSound);
        gameOverReasonText.text = reason;
        gameOverCoinsText.text = "Coins Collected: " + coinCount;
        noticeText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
    }

    // Saves the Data Shard and coins and shows the Level Complete screen (or the shutdown in Level 3).
    void LevelComplete()
    {
        isGameOver = true;
        StopAlarm();
        SaveManager.AddCoins(coinCount);
        SaveManager.UseUpItems();
        SaveManager.SaveDataShard(SceneManager.GetActiveScene().name);
        ClearCheckpoint();
        StopMusic();
        HideBossBar();

        if (shutdown != null) { shutdown.Play(); return; }

        PlaySound(levelCompleteSound);
        levelCompleteCoinsText.text = "Coins Collected: " + coinCount;
        levelCompleteTotalText.text = "Total Coins: " + SaveManager.GetTotalCoins();
        levelCompleteShardText.text = "Data Shard Collected: Yes";
        nextMissionText.text = nextMissionTitle == "" ? "" : "UNLOCKED:  " + nextMissionTitle;
        nextLevelButton.SetActive(nextLevelName != "");
        noticeText.gameObject.SetActive(false);
        levelCompletePanel.SetActive(true);
    }

    // Stops the escape timer and the red alarm light.
    void StopAlarm()
    {
        escaping = false;
        if (alarmLight != null) alarmLight.color = Color.clear;
    }

    // Fades the music out while the jingle plays.
    void StopMusic()
    {
        SceneAudio.instance.FadeOutMusic();
    }

    // Pauses the game and muffles the music.
    public void PauseGame()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        SceneAudio.instance.Muffle(true);
    }

    // Resumes the game.
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        SceneAudio.instance.Muffle(false);
    }

    // Retry button: loads the level again.
    public void RetryLevel() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }

    // Next Level button: opens the menu's character page for the next mission.
    public void LoadNextLevel()
    {
        ClearCheckpoint();
        MainMenu.nextMission = nextLevelName;
        SceneManager.LoadScene("MainMenu");
    }

    // Main Menu button.
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        ClearCheckpoint();
        SceneManager.LoadScene("MainMenu");
    }
}
