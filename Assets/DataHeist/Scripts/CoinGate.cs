using UnityEngine;
using UnityEngine.UI;

// A security gate that only lets the player through with enough coins collected in this run.
// Enough coins: the gate opens. Not enough: Game Over.
// The force field is red without enough coins and green with enough.
public class CoinGate : MonoBehaviour
{
    public int requiredCoins = 50;
    public SpriteRenderer[] glowParts;
    public Text priceText;
    public AudioClip openSound;

    Color red = new Color(1f, 0.3f, 0.35f);
    Color green = new Color(0.35f, 1f, 0.6f);
    bool opened;
    float openTimer;

    // Shows the price on the sign.
    void Start()
    {
        priceText.text = requiredCoins.ToString();
    }

    // Colors the gate red or green, and fades it out after it opens.
    void Update()
    {
        bool enough = GameManager.instance.coinCount >= requiredCoins;
        Color color = enough ? green : red;
        priceText.color = color;

        if (opened)
        {
            openTimer += Time.deltaTime;
            color.a = 1f - openTimer / 0.5f;
            priceText.text = "OPEN";
        }
        foreach (SpriteRenderer part in glowParts) part.color = color;
    }

    // Opens the gate, or ends the run if there are not enough coins.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || !other.CompareTag("Player")) return;

        if (GameManager.instance.coinCount >= requiredCoins)
        {
            opened = true;
            GameManager.instance.PlaySound(openSound);
        }
        else
        {
            GameManager.instance.GameOver("Not enough coins for the gate!");
        }
    }
}
