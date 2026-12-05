using UnityEngine;

// A glass panel over a gap between two roofs (Level 2). It cracks when the player lands on it
// and breaks a moment later.
public class GlassFloor : MonoBehaviour
{
    public float breakDelay = 0.4f;       // seconds between cracking and breaking
    public AudioClip crackSound, breakSound;

    bool cracked;
    float timer;

    // Cracks the glass when the player lands on it.
    void OnCollisionEnter2D(Collision2D other)
    {
        if (cracked || !other.gameObject.CompareTag("Player")) return;
        cracked = true;
        GetComponent<SpriteRenderer>().color = new Color(1f, 0.6f, 0.6f);   // turns red: about to break
        GameManager.instance.PlaySound(crackSound);
    }

    // Breaks the glass a moment after it cracked.
    void Update()
    {
        if (!cracked) return;
        timer += Time.deltaTime;
        if (timer < breakDelay) return;

        GameManager.instance.PlaySound(breakSound);
        Destroy(gameObject);
    }
}
