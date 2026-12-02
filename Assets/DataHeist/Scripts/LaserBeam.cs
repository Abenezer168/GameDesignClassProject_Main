using UnityEngine;

// A security laser in the tower (Level 2): a red bar that moves smoothly up and down.
// Jump over it when it is low, slide under it when it is at chest height, run under it when it is high.
// It is an obstacle (tag "Obstacle"), so touching it costs 1 health.
public class LaserBeam : MonoBehaviour
{
    public float lowest = 0.3f;           // lowest height of the laser
    public float highest = 1.6f;          // highest height of the laser
    public float speed = 1.8f;            // how fast it moves

    void Update()
    {
        // Switched off by Cipher's System Override: the beam fades and can't hurt.
        bool off = GameManager.instance.player.IsSwitchedOff(transform.position);
        foreach (Collider2D part in GetComponentsInChildren<Collider2D>()) part.enabled = !off;
        foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>()) part.color = new Color(1f, 1f, 1f, off ? 0.2f : 1f);

        // Mathf.Sin goes smoothly from -1 to 1 and back. "(... + 1) / 2" turns that into 0 to 1,
        // and Mathf.Lerp turns 0 to 1 into a height between lowest and highest.
        float upDown = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        float height = Mathf.Lerp(lowest, highest, upDown);
        transform.position = new Vector3(transform.position.x, height, 0f);
    }
}
