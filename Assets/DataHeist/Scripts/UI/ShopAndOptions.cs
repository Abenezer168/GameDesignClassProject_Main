using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controls the Shop and Options screens.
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

    int[] screenWidths = { 1280, 1600, 1920 };
    int[] screenHeights = { 720, 900, 1080 };
    int resolutionIndex;
    bool fullscreen;

    // Sets up the Shop or Options screen.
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

    public void LoadGameScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void BuyHealthBar()
    {
        BuyItem("HealthBar", "Extra Health Bar", healthBarPrice);
    }

    public void BuyShield()
    {
        BuyItem("Shield", "Shield", shieldPrice);
    }

    public void BuyMagnet()
    {
        BuyItem("Magnet", "Coin Magnet", magnetPrice);
    }

    public void BuyBoots()
    {
        BuyItem("Boots", "Rocket Boots", bootsPrice);
    }

    // Buys an item if the player has enough coins.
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

    // Shows the saved coins and purchased items.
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

    public void SetMusicVolume(float volume)
    {
        SaveManager.SetMusicVolume(volume);
        music.volume = volume;
    }

    public void SetSoundVolume(float volume)
    {
        SaveManager.SetSoundVolume(volume);
    }

    // Shows the selected Options tab.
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

    public void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        Screen.fullScreen = fullscreen;
        UpdateDisplayText();
    }

    public void PreviousResolution()
    {
        if (resolutionIndex > 0)
        {
            resolutionIndex--;
            ApplyResolution();
        }
    }

    public void NextResolution()
    {
        if (resolutionIndex < screenWidths.Length - 1)
        {
            resolutionIndex++;
            ApplyResolution();
        }
    }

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
