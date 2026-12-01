// UnityEngine gives us Unity's basic types (MonoBehaviour, AudioSource, AudioClip).
using UnityEngine;
// UnityEngine.UI gives us the user-interface types, here Text.
using UnityEngine.UI;

// ShopMenu runs the Shop page: the player spends saved coins on an extra health bar for the next run.
// It sits on the "ShopMenu" object in the Shop scene. ": MonoBehaviour" makes it a Unity component.
public class ShopMenu : MonoBehaviour
{
    // The three texts on the Shop page: saved coins, how many health bars you will have, and a message.
    public Text coinsText, healthBarsText, messageText;

    // The price of the extra health bar in coins. "int" is a whole number. Can be changed in the Inspector.
    public int healthBarPrice = 100;
    public int shieldPrice = 50; //annex code

    // The AudioSource that plays the "bought" sound.
    public AudioSource soundEffects;

    // The "bought" sound itself (an audio file).
    public AudioClip buySound;

    // Start() is called by Unity once, when the Shop page opens.
    void Start()
    {
        // Start with an empty message ("" is empty text).
        messageText.text = "";

        // Fill in the coin and health bar texts (see UpdateText below).
        UpdateText();
    }

    // Called by the Buy button (this is set in the button's "On Click ()" list in the Inspector).
    // "public" so the button is allowed to call it.
    public void BuyHealthBar()
    {
        // If an extra health bar is already waiting to be used, don't sell another one. Show a message instead.
        if (SaveManager.GetExtraHealthBars() >= 1) messageText.text = "You already have the extra health bar!";
        // Otherwise try to pay. SpendCoins gives back false if there are not enough coins; "!" turns that into
        // "not paid", so the message is shown and nothing is bought.
        else if (!SaveManager.SpendCoins(healthBarPrice)) messageText.text = "Not enough coins.";
        // Otherwise the coins were paid, so complete the purchase.
        else
        {
            // Save the bought health bar; the next level run will show 2 health bars.
            SaveManager.AddExtraHealthBar();

            // Tell the player it worked.
            messageText.text = "Bought an extra health bar!";

            // Play the "bought" sound.
            soundEffects.PlayOneShot(buySound);
        }

        // In every case, refresh the texts so they show the new numbers.
        UpdateText();
    }

    // Writes the current numbers into the texts. Not "public": only this script uses it.
    void UpdateText()
    {
        // For example "Coins: 250". The + joins text and numbers together.
        coinsText.text = "Coins: " + SaveManager.GetTotalCoins();

        // Every run has 1 health bar, plus 1 if an extra bar was bought, for example "Health bars: 2 / 2".
        healthBarsText.text = "Health bars: " + (1 + SaveManager.GetExtraHealthBars()) + " / 2";
    }
    //annex code
    public void BuyShield()
{
    if (SaveManager.HasShield() == false)
    {
        if (SaveManager.GetTotalCoins() >= 50)
        {
            SaveManager.BuyShield();
        }
    }

    UpdateText();
}

}