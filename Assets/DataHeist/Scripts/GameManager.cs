// UnityEngine gives us Unity's basic types (MonoBehaviour, Transform, Vector3, Mathf, Time...).
using UnityEngine;
// UnityEngine.InputSystem lets us read the keyboard (here the Escape key).
using UnityEngine.InputSystem;
// UnityEngine.SceneManagement lets us load scenes (retry, next level, main menu).
using UnityEngine.SceneManagement;
// UnityEngine.UI gives us the Text type used for the words on screen.
using UnityEngine.UI;

// GameManager runs one level. It keeps track of the coins and the Data Shard, moves the camera,
// updates the health bars and text on screen, and handles pause, game over and level complete.
// It sits on the "GameManager" object in the Level1 scene.
public class GameManager : MonoBehaviour
{
    // "static" means this variable belongs to the GameManager type itself, not to one object.
    // We store the level's GameManager here, so any script can reach it by writing GameManager.instance.
    public static GameManager instance;

    // [Header("...")] only adds a bold title above the next fields in the Inspector, to keep them organised.
    [Header("Level")]
    // The player's script. Used to read the player's position and health.
    public PlayerController player;
    // An object placed at the end of the level. Reaching its x position ends the level.
    public Transform finishLine;
    // The camera's Transform, so we can move the camera.
    public Transform gameCamera;
    // The scene to load with the Next Level button. Empty ("") because Level 1 is the last level.
    public string nextLevelName = "";

    [Header("Sounds")]
    // The AudioSource that plays all the sound effects.
    public AudioSource soundEffects;
    // The sounds for collecting a coin, collecting the Data Shard, game over and level complete.
    public AudioClip coinSound, dataShardSound, gameOverSound, levelCompleteSound;

    [Header("Screen")]
    // The text at the top right, for example "Coins: 25     Data Shard: 0/1".
    public Text statusText;
    // The red parts ("Fill") of the first and the second health bar. Their width shows the health left.
    public RectTransform healthBarFill, healthBarFill2;
    // The whole second health bar. Only shown if an extra health bar was bought in the Shop.
    public GameObject healthBar2;
    // The three pop-up screens, and the Next Level button on the Level Complete screen.
    public GameObject pausePanel, gameOverPanel, levelCompletePanel, nextLevelButton;
    // The two texts on the Game Over screen: why the run ended, and the coins collected.
    public Text gameOverReasonText, gameOverCoinsText;
    // The three texts on the Level Complete screen: coins this run, total saved coins, and the Data Shard.
    public Text levelCompleteCoinsText, levelCompleteTotalText, levelCompleteShardText;

    [Header("This run")]
    // Coins collected in this run. "int" is a whole number; it starts at 0.
    public int coinCount;
    // true once the Data Shard has been collected. "bool" is true or false; it starts as false.
    public bool hasDataShard;
    // true once the run has ended (game over or level complete). Other scripts check this to stop.
    public bool isGameOver;

    // Awake() is called by Unity first, even before Start(), when the level loads.
    void Awake()
    {
        // Store this GameManager in "instance", so every other script can find it.
        instance = this;
        // Time.timeScale is the game's speed: 1 = normal, 0 = frozen. Make sure the game is not still
        // frozen from a pause in an earlier run.
        Time.timeScale = 1f;
    }

    // Start() is called by Unity once, when the level starts.
    void Start()
    {
        // SetActive(false) hides an object. In the editor all three screens are visible so they can be edited;
        // when the game starts they are hidden until they are needed.
        // Hide the Pause screen.
        pausePanel.SetActive(false);
        // Hide the Game Over screen.
        gameOverPanel.SetActive(false);
        // Hide the Level Complete screen.
        levelCompletePanel.SetActive(false);
    }

    // Update() is called by Unity once every frame.
    void Update()
    {
        // ---------- Screen ----------
        // Write the coin and shard text. The + joins text and numbers. "(hasDataShard ? "1/1" : "0/1")" means:
        // if hasDataShard is true use "1/1", otherwise use "0/1".
        statusText.text = "Coins: " + coinCount + "     Data Shard: " + (hasDataShard ? "1/1" : "0/1");
        // Two whole-number variables: the player's health right now, and how much health one bar holds (3).
        int health = player.playerHealth, perBar = player.maxHealth;
        // First bar: shows the first 3 health. Mathf.Clamp keeps the value between 0 and 3; dividing by 3 gives
        // a number from 0 to 1, which becomes the width of the red part (1 = full, 0.5 = half, 0 = empty).
        healthBarFill.localScale = new Vector3(Mathf.Clamp(health, 0, perBar) / (float)perBar, 1f, 1f);
        // Second bar: shows the health above 3 (health - 3), so with 6 health it is full and it empties first.
        healthBarFill2.localScale = new Vector3(Mathf.Clamp(health - perBar, 0, perBar) / (float)perBar, 1f, 1f);
        // Show the second bar only if the player has 2 health bars this run. "==" asks "is it equal?".
        healthBar2.SetActive(player.healthBars == 2);

        // If the run has ended, nothing else needs to happen: stop here.
        if (isGameOver) return;
        // Was Escape pressed this frame? (Keyboard.current is the keyboard; "!= null" checks that one exists.)
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // If the game is frozen (paused), resume it; otherwise pause it.
            if (Time.timeScale == 0f) ResumeGame(); else PauseGame();
        }
        // If the player has not reached the finish line yet, stop here for this frame.
        if (player.transform.position.x < finishLine.position.x) return;
        // The player reached the finish: with the Data Shard the level is complete, without it the run is over.
        if (hasDataShard) LevelComplete(); else GameOver("You missed the Data Shard!");
    }

    // LateUpdate() is called by Unity every frame, after all Update() functions. It's the right moment to move
    // the camera, because the player has already moved this frame.
    void LateUpdate()
    {
        // Where the player is now.
        Vector3 target = player.transform.position;
        // The height we want: 2 units above the player, but never lower than -1 (so the camera doesn't follow
        // the player down into a gap). Mathf.Lerp moves a little of the way there each frame, which looks smooth.
        float y = Mathf.Lerp(gameCamera.position.y, Mathf.Max(target.y + 2f, -1f), 4f * Time.deltaTime);
        // Place the camera 4 units ahead of the player (so you can see what's coming), at that height.
        // -10 keeps the camera in front of the 2D scene.
        gameCamera.position = new Vector3(target.x + 4f, y, -10f);
    }

    // Called by PlayerController when the player touches a coin. "public" so other scripts can call it.
    public void AddCoin()
    {
        // Add 1 to the coin count ("++" means "add one").
        coinCount++;
        // Play the coin sound.
        PlaySound(coinSound);
    }

    // Called by PlayerController when the player touches the Data Shard.
    public void CollectDataShard()
    {
        // Remember that the shard was collected.
        hasDataShard = true;
        // Play the shard sound.
        PlaySound(dataShardSound);
    }

    // Ends the run as a loss. "reason" is the text shown on the screen, for example "You fell!".
    public void GameOver(string reason)
    {
        // If the run already ended, don't do it twice (this stops coins being saved twice).
        if (isGameOver) return;
        // Mark the run as over. The player and enemies check this and stop.
        isGameOver = true;
        // Add this run's coins to the saved total, so they can be spent in the Shop.
        SaveManager.AddCoins(coinCount);
        // The bought health bar only lasts one run, so use it up.
        SaveManager.RemoveExtraHealthBar();
        // Play the game over sound.
        PlaySound(gameOverSound);
        // Show why the run ended.
        gameOverReasonText.text = reason;
        // Show how many coins were collected.
        gameOverCoinsText.text = "Coins Collected: " + coinCount;
        // Show the Game Over screen.
        gameOverPanel.SetActive(true);
    }

    // Ends the run as a win. Only called from Update(), when the player reaches the finish with the shard.
    void LevelComplete()
    {
        // Mark the run as over.
        isGameOver = true;
        // Add this run's coins to the saved total.
        SaveManager.AddCoins(coinCount);
        // The bought health bar only lasts one run, so use it up.
        SaveManager.RemoveExtraHealthBar();
        // Save that this level's Data Shard was collected. The level's name is the scene's name ("Level1").
        SaveManager.RemoveShield();
        SaveManager.SaveDataShard(SceneManager.GetActiveScene().name);
        // Play the level complete sound.
        PlaySound(levelCompleteSound);
        // Show the coins collected in this run.
        levelCompleteCoinsText.text = "Coins Collected: " + coinCount;
        // Show all saved coins (including this run's).
        levelCompleteTotalText.text = "Total Coins: " + SaveManager.GetTotalCoins();
        // The level can only be completed with the shard, so this always says Yes.
        levelCompleteShardText.text = "Data Shard Collected: Yes";
        // Show the Next Level button only if there is a next level ("!=" means "is not equal to").
        nextLevelButton.SetActive(nextLevelName != "");
        // Show the Level Complete screen.
        levelCompletePanel.SetActive(true);
    }

    // Plays a sound effect. The player, the enemies and the GameManager all use this.
    public void PlaySound(AudioClip clip)
    {
        // Only if a sound was given ("!= null" means "exists"): play it once.
        if (clip != null) soundEffects.PlayOneShot(clip);
    }

    // Pauses the game (called when Escape is pressed).
    public void PauseGame()
    {
        // Freeze the game: movement, physics and timers stop.
        Time.timeScale = 0f;
        // Show the Pause screen.
        pausePanel.SetActive(true);
    }

    // Resumes the game. Called by the Resume button, or when Escape is pressed again.
    public void ResumeGame()
    {
        // Unfreeze the game.
        Time.timeScale = 1f;
        // Hide the Pause screen.
        pausePanel.SetActive(false);
    }

    // Called by the Retry button: loads the current scene again, which starts the level from the beginning.
    public void RetryLevel() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    // Called by the Next Level button: loads the scene named in nextLevelName.
    public void LoadNextLevel() { SceneManager.LoadScene(nextLevelName); }

    // Called by the Main Menu buttons (on the Pause, Game Over and Level Complete screens).
    public void LoadMainMenu()
    {
        // Unfreeze the game first, in case it was paused (the main menu has no GameManager to do it).
        Time.timeScale = 1f;
        // Load the main menu scene.
        SceneManager.LoadScene("MainMenu");
    }
}
