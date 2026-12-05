using UnityEngine;

// A beacon in the level. Once the player runs past it, Retry after a Game Over starts the run here
// (used before the Guardian in Level 3).
public class Checkpoint : MonoBehaviour
{
    // Saves the checkpoint the first time the player passes it.
    void Update()
    {
        if (GameManager.instance.player.transform.position.x >= transform.position.x)
        {
            GameManager.instance.SaveCheckpoint(transform.position.x);
            enabled = false;
        }
    }
}
