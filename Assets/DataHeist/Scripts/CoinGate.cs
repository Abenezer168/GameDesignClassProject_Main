using UnityEngine;
using UnityEngine.UI;

// A security gate that only lets the player through with enough coins collected in this run.
// Enough coins: the gate opens. Not enough: Game Over. The force field is red or green.
// The same script is used for the invisible warning area before the gate (tick "Is Warning"):
// while the player runs through it, the screen says how many coins the gate needs.
public class CoinGate : MonoBehaviour
{
    public bool isWarning;

    [Header("Gate")]
    public int requiredCoins = 50;
    public SpriteRenderer[] glowParts;
    public Text priceText;
    public AudioClip openSound;

    [Header("Warning area")]
    public CoinGate gate;
    public Text warningText;

    Color red = new Color(1f, 0.3f, 0.35f);
    Color green = new Color(0.35f, 1f, 0.6f);
    bool opened;
    float openTimer;
    bool showing;

    // Shows the price on the sign, or hides the warning at the start.
    void Start()
    {
        if (isWarning)
        {
            warningText.gameObject.SetActive(false);
        }
        else
        {
            priceText.text = requiredCoins.ToString();
        }
    }

    // Updates the gate colors or the warning text.
    void Update()
    {
        if (isWarning)
        {
            WarningUpdate();
        }
        else
        {
            GateUpdate();
        }
    }

    // Colors the gate red or green, and fades it out after it opens.
    void GateUpdate()
    {
        Color color = red;
        if (GameManager.instance.coinCount >= requiredCoins)
        {
            color = green;
        }
        priceText.color = color;

        if (opened)
        {
            openTimer += Time.deltaTime;
            color.a = 1f - openTimer / 0.5f;
            priceText.text = "OPEN";
        }
        foreach (SpriteRenderer part in glowParts)
        {
            part.color = color;
        }
    }

    // Updates the warning text while it is showing. It blinks when there are not enough coins.
    void WarningUpdate()
    {
        if (!showing)
        {
            return;
        }

        int coins = GameManager.instance.coinCount;
        warningText.text = "SECURITY GATE AHEAD: YOU NEED " + gate.requiredCoins + " COINS  (YOU HAVE " + coins + ")";

        if (coins >= gate.requiredCoins)
        {
            warningText.color = new Color(0.35f, 1f, 0.6f);
        }
        else if ((int)(Time.time * 4f) % 2 == 0)
        {
            warningText.color = new Color(1f, 0.85f, 0.2f);
        }
        else
        {
            warningText.color = new Color(1f, 0.4f, 0.2f);
        }
    }

    // The gate opens or ends the run. The warning area shows its text.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (isWarning)
        {
            showing = true;
            warningText.gameObject.SetActive(true);
            return;
        }

        if (opened)
        {
            return;
        }
        if (GameManager.instance.coinCount >= requiredCoins)
        {
            opened = true;
            GameManager.instance.PlaySound(openSound);
        }
        else
        {
            GameManager.instance.GameOver("You did not have enough coins to open the gate.");
        }
    }

    // Hides the warning when the player leaves the warning area.
    void OnTriggerExit2D(Collider2D other)
    {
        if (isWarning && other.CompareTag("Player"))
        {
            showing = false;
            warningText.gameObject.SetActive(false);
        }
    }
}
