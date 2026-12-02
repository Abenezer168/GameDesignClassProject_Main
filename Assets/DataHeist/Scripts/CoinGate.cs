using UnityEngine;
using UnityEngine.UI;

// A security gate that only lets Kai through with enough coins collected in this run.
// Enough coins: the gate opens. Not enough: Game Over.
// The force field is red while Kai doesn't have enough coins and turns green when he does.
public class CoinGate : MonoBehaviour
{
    public int requiredCoins = 50;
    public SpriteRenderer[] glowParts;    // the field and the two emitters (tinted red or green)
    public Text priceText;                // the number on the sign above the gate
    public AudioClip openSound;

    Color red = new Color(1f, 0.3f, 0.35f);
    Color green = new Color(0.35f, 1f, 0.6f);
    bool opened;
    float openTimer;                      // the field fades out after opening

    void Start()
    {
        priceText.text = requiredCoins.ToString();
    }

    void Update()
    {
        // Red or green, depending on the coins collected so far.
        bool enough = GameManager.instance.coinCount >= requiredCoins;
        Color color = enough ? green : red;
        priceText.color = color;

        // After opening, fade the field out over half a second.
        if (opened)
        {
            openTimer += Time.deltaTime;
            color.a = 1f - openTimer / 0.5f;
            priceText.text = "OPEN";
        }
        foreach (SpriteRenderer part in glowParts) part.color = color;
    }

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
