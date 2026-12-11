using UnityEngine;
using UnityEngine.UI;

// Controls the security gates and their warnings.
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

    // Updates the gate's color and fades it out after it opens.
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

    // Updates the coin warning message.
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

    // Shows the warning, or opens the gate if the player has enough coins.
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

    // Hides the warning after the player passes it.
    void OnTriggerExit2D(Collider2D other)
    {
        if (isWarning && other.CompareTag("Player"))
        {
            showing = false;
            warningText.gameObject.SetActive(false);
        }
    }
}
