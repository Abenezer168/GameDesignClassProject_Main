using UnityEngine;

// A red coin that gives back health. It only fills the main health bar (3), never the bar bought in the Shop.
public class HealthCoin : MonoBehaviour
{
    public int healAmount = 2;
    public AudioClip healSound;

    // Unity calls this when something touches the coin.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerController player = other.GetComponent<PlayerController>();

        // Add 2 health, but never more than 3 (Mathf.Min picks the smaller number): 1 -> 3, 2 -> 3, 3 -> 3.
        if (player.playerHealth < player.maxHealth)
            player.playerHealth = Mathf.Min(player.playerHealth + healAmount, player.maxHealth);

        GameManager.instance.PlaySound(healSound);
        Destroy(gameObject);
    }
}
