using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The Shop scene and the Options scene both use this script.
// Shop: spend saved coins on items for the next run. Each item lasts for one run.
//   Extra Health Bar - a second health bar
//   Shield           - press E for a 5-second force field (15-second recharge)
//   Coin Magnet      - pulls nearby coins to the player
//   Rocket Boots     - double jump from the start
// Options: one slider for the music volume and one for the sound effects.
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
            messageText.text = "Bought the " + itemName + "!";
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
}
