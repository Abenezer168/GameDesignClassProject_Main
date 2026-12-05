using UnityEngine;
using UnityEngine.UI;

// The Shop page: spend saved coins on items for the next run. Each item lasts for one run.
//   Extra Health Bar - a second health bar
//   Shield           - press E for a 5-second force field (15-second recharge)
//   Coin Magnet      - pulls nearby coins to the player
//   Rocket Boots     - double jump from the start
public class ShopMenu : MonoBehaviour
{
    public Text coinsText, itemsText, messageText;
    public int healthBarPrice = 100, shieldPrice = 100, magnetPrice = 75, bootsPrice = 60;

    [Header("Sound")]
    public AudioSource soundEffects;
    public AudioClip buySound;

    // Sets the volume and shows the coins and items.
    void Start()
    {
        soundEffects.volume = SaveManager.GetSoundVolume();
        messageText.text = "";
        UpdateText();
    }

    // Each Buy button calls one of these.
    public void BuyHealthBar() { BuyItem("HealthBar", "Extra Health Bar", healthBarPrice); }
    public void BuyShield() { BuyItem("Shield", "Shield", shieldPrice); }
    public void BuyMagnet() { BuyItem("Magnet", "Coin Magnet", magnetPrice); }
    public void BuyBoots() { BuyItem("Boots", "Rocket Boots", bootsPrice); }

    // Buys an item if the player has enough coins.
    // item = the name SaveManager uses, itemName = the name shown on the screen.
    void BuyItem(string item, string itemName, int price)
    {
        if (SaveManager.HasItem(item)) messageText.text = "You already have the " + itemName + "!";
        else if (!SaveManager.SpendCoins(price)) messageText.text = "Not enough coins.";
        else
        {
            SaveManager.GiveItem(item);
            messageText.text = "Bought the " + itemName + "!";
            soundEffects.PlayOneShot(buySound);
        }
        UpdateText();
    }

    // Shows the coins and the items ready for the next run.
    void UpdateText()
    {
        coinsText.text = "Coins: " + SaveManager.GetTotalCoins();

        string items = "";
        if (SaveManager.HasItem("HealthBar")) items += " Health Bar ";
        if (SaveManager.HasItem("Shield")) items += " Shield ";
        if (SaveManager.HasItem("Magnet")) items += " Magnet ";
        if (SaveManager.HasItem("Boots")) items += " Boots ";
        if (items == "") items = " none";
        itemsText.text = "Ready for your next run:" + items;
    }
}
