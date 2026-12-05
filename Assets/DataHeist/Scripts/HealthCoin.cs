using UnityEngine;

// A red coin that gives back health. It only fills the main health bar (3), never the bar bought in the Shop.
public class HealthCoin : MonoBehaviour
{
    public int healAmount = 2;
    public AudioClip healSound;

    // Gives back health when the player touches the coin.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerController player = other.GetComponent<PlayerController>();

        // Never more than the main bar can hold.
        if (player.playerHealth < player.maxHealth)
            player.playerHealth = Mathf.Min(player.playerHealth + healAmount, player.maxHealth);

        GameManager.instance.PlaySound(healSound);
        Destroy(gameObject);
    }
}
