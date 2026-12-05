using UnityEngine;

// The keycard the Head of Security drops when beaten (Level 2).
// The player picks it up by touching it, and then the vault door opens.
public class Keycard : MonoBehaviour
{
    public AudioClip pickupSound;

    // Picks up the keycard when the player touches it.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.instance.hasKeycard = true;
        GameManager.instance.PlaySound(pickupSound);
        GameManager.instance.ShowNotice("KEYCARD ACQUIRED", new Color(1f, 0.85f, 0.2f));
        Destroy(gameObject);
    }
}
