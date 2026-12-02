using UnityEngine;

// A glass panel over a gap between two roofs (Level 2). It cracks when Kai lands on it
// and breaks a moment later, so jump off it quickly (or jump over it).
public class GlassFloor : MonoBehaviour
{
    public float breakDelay = 0.4f;       // seconds between cracking and breaking
    public AudioClip crackSound, breakSound;

    bool cracked;
    float timer;

    // Unity calls this when something lands on the glass (it has a solid collider).
    void OnCollisionEnter2D(Collision2D other)
    {
        if (cracked || !other.gameObject.CompareTag("Player")) return;
        cracked = true;
        GetComponent<SpriteRenderer>().color = new Color(1f, 0.6f, 0.6f);   // turns red: about to break
        GameManager.instance.PlaySound(crackSound);
    }

    void Update()
    {
        if (!cracked) return;
        timer += Time.deltaTime;
        if (timer < breakDelay) return;

        GameManager.instance.PlaySound(breakSound);
        Destroy(gameObject);              // gone: anyone still on it falls
    }
}
