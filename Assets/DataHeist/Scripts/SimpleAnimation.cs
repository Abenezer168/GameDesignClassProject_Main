using UnityEngine;

// Plays a list of pictures in a loop, like a flip book (coins, drones, guards, bullets, Data Shard).
public class SimpleAnimation : MonoBehaviour
{
    public Sprite[] frames;               // the pictures, in order
    public float framesPerSecond = 8f;

    // Shows the picture for the current time. "%" starts again from the first picture after the last.
    void Update()
    {
        int frame = (int)(Time.time * framesPerSecond) % frames.Length;
        GetComponent<SpriteRenderer>().sprite = frames[frame];
    }
}
