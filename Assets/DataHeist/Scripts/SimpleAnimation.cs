using UnityEngine;

// Plays a list of pictures in a loop, like a flip book (coins, drones, guards, bullets, Data Shard).
public class SimpleAnimation : MonoBehaviour
{
    public Sprite[] frames;               // the pictures, in order
    public float framesPerSecond = 8f;

    void Update()
    {
        // Which picture to show now. "%" starts again from the first picture after the last.
        int frame = (int)(Time.time * framesPerSecond) % frames.Length;
        GetComponent<SpriteRenderer>().sprite = frames[frame];
    }
}
