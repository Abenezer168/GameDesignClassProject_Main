using UnityEngine;

// A beacon in the level. When Kai runs past it, Retry after a Game Over starts the run here
// (used before the Guardian in Level 3).
public class Checkpoint : MonoBehaviour
{
    void Update()
    {
        if (GameManager.instance.player.transform.position.x >= transform.position.x)
        {
            GameManager.instance.SaveCheckpoint(transform.position.x);
            enabled = false;              // only once
        }
    }
}
