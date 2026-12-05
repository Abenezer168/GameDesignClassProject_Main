using UnityEngine;

// A heavy steel block that hangs from a cable and drops in front of the player.
// It is an obstacle (tag "Obstacle"): touching it costs 1 health, and it blocks the player until they jump.
public class FallingObstacle : MonoBehaviour
{
    public float dropDistance = 4.5f;
    public float fallHeight = 4.5f;
    public float fallSpeed = 20f;

    Vector3 startPosition;

    // Remembers where the block starts.
    void Start()
    {
        startPosition = transform.position;
    }

    // Drops the block when the player gets close.
    void Update()
    {
        float playerX = GameManager.instance.player.transform.position.x;
        float distance = transform.position.x - playerX;
        if (distance >= dropDistance) return;

        transform.DetachChildren();

        Vector3 roof = startPosition + new Vector3(0f, -fallHeight, 0f);
        transform.position = Vector3.MoveTowards(transform.position, roof, fallSpeed * Time.deltaTime);
    }
}
