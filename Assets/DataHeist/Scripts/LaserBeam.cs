using UnityEngine;

// A security laser (Levels 2 and 3): a red bar that moves smoothly up and down.
// It is an obstacle (tag "Obstacle"), so touching it costs 1 health.
public class LaserBeam : MonoBehaviour
{
    public float lowest = 0.3f;           // lowest height of the laser
    public float highest = 1.6f;          // highest height of the laser
    public float speed = 1.8f;            // how fast it moves

    // Moves the laser and switches it off while Cipher's System Override is on.
    void Update()
    {
        bool off = GameManager.instance.player.IsSwitchedOff(transform.position);
        foreach (Collider2D part in GetComponentsInChildren<Collider2D>()) part.enabled = !off;
        foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>()) part.color = new Color(1f, 1f, 1f, off ? 0.2f : 1f);

        // Mathf.Sin goes from -1 to 1. This turns it into a height between lowest and highest.
        float upDown = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        float height = Mathf.Lerp(lowest, highest, upDown);
        transform.position = new Vector3(transform.position.x, height, 0f);
    }
}
