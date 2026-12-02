using UnityEngine;
using UnityEngine.UI;

// An invisible area before a Coin Gate. While Kai runs through it, a warning on the screen
// says how many coins the gate needs and how many Kai has. It disappears when he leaves the area.
public class GateWarning : MonoBehaviour
{
    public CoinGate gate;                 // the gate this warning is for
    public Text warningText;              // the warning on the HUD

    bool showing;

    void Start()
    {
        warningText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!showing) return;

        int coins = GameManager.instance.coinCount;
        warningText.text = "SECURITY GATE AHEAD: " + gate.requiredCoins + " COINS NEEDED  (YOU HAVE " + coins + ")";

        // Green if Kai has enough coins, otherwise blinking yellow.
        if (coins >= gate.requiredCoins) warningText.color = new Color(0.35f, 1f, 0.6f);
        else warningText.color = (int)(Time.time * 4f) % 2 == 0 ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.4f, 0.2f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        showing = true;
        warningText.gameObject.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        showing = false;
        warningText.gameObject.SetActive(false);
    }
}
