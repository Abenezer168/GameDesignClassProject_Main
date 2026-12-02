using UnityEngine;

// A heavy steel block that hangs from a cable and drops in front of the player.
// It is an obstacle (tag "Obstacle"): touching it costs 1 health, and it blocks the player until they jump.
public class FallingObstacle : MonoBehaviour
{
    public float dropDistance = 4.5f;   // drop when the player is this close
    public float fallHeight = 4.5f;     // how far it falls (down to the roof)
    public float fallSpeed = 20f;       // units per second

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Wait until the player is close.
        float playerX = GameManager.instance.player.transform.position.x;
        float distance = transform.position.x - playerX;
        if (distance >= dropDistance) return;

        // Let go of the cable (a child object), so it stays hanging.
        transform.DetachChildren();   // built-in Unity function: unhooks the cable so it stays up while the block falls

        // Fall a little each frame; MoveTowards stops exactly on the roof.
        Vector3 roof = startPosition + new Vector3(0f, -fallHeight, 0f);
        transform.position = Vector3.MoveTowards(transform.position, roof, fallSpeed * Time.deltaTime);
    }
}
