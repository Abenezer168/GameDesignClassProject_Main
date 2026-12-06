using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The Shop scene and the Options scene both use this script.
// Shop: spend saved coins on items for the next run. Each item lasts for one run.
//   Extra Health Bar - a second health bar
//   Shield           - press E for a 5-second force field (15-second recharge)
//   Coin Magnet      - pulls nearby coins to the player
//   Rocket Boots     - double jump from the start
// Options: three tabs.
//   CONTROLS - the keys of the game
//   AUDIO    - one slider for the music volume and one for the sound effects
//   DISPLAY  - fullscreen on/off and the screen size (only works in a build, not in the Unity editor)
public class ShopAndOptions : MonoBehaviour
{
    [Header("Shop")]
    public Text coinsText;
    public Text itemsText;
    public Text messageText;
    public int healthBarPrice = 100;
    public int shieldPrice = 100;
    public int magnetPrice = 75;
    public int bootsPrice = 60;
    public AudioSource soundEffects;
    public AudioClip buySound;

    [Header("Options")]
    public Slider musicSlider;
    public Slider soundSlider;
    public AudioSource music;
    public GameObject[] tabPanels;
    public Image[] tabButtons;
    public Text[] tabLabels;
    public Text fullscreenText;
    public Text resolutionText;

    // The screen sizes the player can pick on the DISPLAY tab.
    int[] screenWidths = { 1280, 1600, 1920 };
    int[] screenHeights = { 720, 900, 1080 };
    int resolutionIndex;
    bool fullscreen;

    // Sets up the Shop or the Options page (whichever this scene has).
    void Start()
    {
        if (coinsText != null)
        {
            soundEffects.volume = SaveManager.GetSoundVolume();
            messageText.text = "";
            UpdateShopText();
        }

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(SaveManager.GetMusicVolume());
            soundSlider.SetValueWithoutNotify(SaveManager.GetSoundVolume());

            fullscreen = Screen.fullScreen;
            for (int i = 0; i < screenWidths.Length; i++)
            {
                if (screenWidths[i] == Screen.width)
                {
                    resolutionIndex = i;
                }
            }
            UpdateDisplayText();
            ShowTab(0);
        }
    }

    // BACK button: loads a scene by name, for example LoadGameScene("MainMenu").
    public void LoadGameScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // ---------- Shop ----------

    // Buy button for the Extra Health Bar.
    public void BuyHealthBar()
    {
        BuyItem("HealthBar", "Extra Health Bar", healthBarPrice);
    }

    // Buy button for the Shield.
    public void BuyShield()
    {
        BuyItem("Shield", "Shield", shieldPrice);
    }

    // Buy button for the Coin Magnet.
    public void BuyMagnet()
    {
        BuyItem("Magnet", "Coin Magnet", magnetPrice);
    }

    // Buy button for the Rocket Boots.
    public void BuyBoots()
    {
        BuyItem("Boots", "Rocket Boots", bootsPrice);
    }

    // Buys an item if the player has enough coins.
    // item = the name SaveManager uses, itemName = the name shown on the screen.
    void BuyItem(string item, string itemName, int price)
    {
        if (SaveManager.HasItem(item))
        {
            messageText.text = "You already have the " + itemName + "!";
        }
        else if (!SaveManager.SpendCoins(price))
        {
            messageText.text = "Not enough coins.";
        }
        else
        {
            SaveManager.GiveItem(item);
            messageText.text = "You bought the " + itemName + "!";
            soundEffects.PlayOneShot(buySound);
        }
        UpdateShopText();
    }

    // Shows the coins and the items ready for the next run.
    void UpdateShopText()
    {
        coinsText.text = "Coins: " + SaveManager.GetTotalCoins();

        string items = "";
        if (SaveManager.HasItem("HealthBar"))
        {
            items += " Health Bar ";
        }
        if (SaveManager.HasItem("Shield"))
        {
            items += " Shield ";
        }
        if (SaveManager.HasItem("Magnet"))
        {
            items += " Magnet ";
        }
        if (SaveManager.HasItem("Boots"))
        {
            items += " Boots ";
        }
        if (items == "")
        {
            items = " none";
        }
        itemsText.text = "Ready for your next run:" + items;
    }

    // ---------- Options ----------

    // Called by the music slider when it moves. "volume" is from 0 to 1.
    public void SetMusicVolume(float volume)
    {
        SaveManager.SetMusicVolume(volume);
        music.volume = volume;
    }

    // Called by the sound slider when it moves.
    public void SetSoundVolume(float volume)
    {
        SaveManager.SetSoundVolume(volume);
    }

    // The tab buttons: 0 = CONTROLS, 1 = AUDIO, 2 = DISPLAY.
    // Shows that tab's panel and lights up its button.
    public void ShowTab(int tab)
    {
        for (int i = 0; i < tabPanels.Length; i++)
        {
            tabPanels[i].SetActive(i == tab);
            if (i == tab)
            {
                tabButtons[i].color = new Color(0f, 0.9f, 1f);
                tabLabels[i].color = new Color(0.03f, 0.07f, 0.1f);
            }
            else
            {
                tabButtons[i].color = new Color(0.1f, 0.13f, 0.28f, 0.95f);
                tabLabels[i].color = Color.white;
            }
        }
    }

    // FULLSCREEN button on the DISPLAY tab: switches between fullscreen and a window.
    public void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        Screen.fullScreen = fullscreen;
        UpdateDisplayText();
    }

    // Left arrow next to the screen size.
    public void PreviousResolution()
    {
        if (resolutionIndex > 0)
        {
            resolutionIndex--;
            ApplyResolution();
        }
    }

    // Right arrow next to the screen size.
    public void NextResolution()
    {
        if (resolutionIndex < screenWidths.Length - 1)
        {
            resolutionIndex++;
            ApplyResolution();
        }
    }

    // Changes the screen size.
    void ApplyResolution()
    {
        FullScreenMode mode = FullScreenMode.Windowed;
        if (fullscreen)
        {
            mode = FullScreenMode.FullScreenWindow;
        }
        Screen.SetResolution(screenWidths[resolutionIndex], screenHeights[resolutionIndex], mode);
        UpdateDisplayText();
    }

    // Shows ON/OFF and the screen size on the DISPLAY tab.
    void UpdateDisplayText()
    {
        if (fullscreen)
        {
            fullscreenText.text = "ON";
        }
        else
        {
            fullscreenText.text = "OFF";
        }
        resolutionText.text = screenWidths[resolutionIndex] + " x " + screenHeights[resolutionIndex];
    }
}
