using UnityEngine;

// Plays a looping sprite animation.
public class SimpleAnimation : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 8f;

    void Update()
    {
        int frame = (int)(Time.time * framesPerSecond) % frames.Length;
        GetComponent<SpriteRenderer>().sprite = frames[frame];
    }
}
