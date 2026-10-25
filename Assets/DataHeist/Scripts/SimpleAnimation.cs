// "using" lines tell C# which libraries this file needs. UnityEngine gives us Unity's basic types
// such as MonoBehaviour, Sprite, SpriteRenderer and Time.
using UnityEngine;

// SimpleAnimation plays a list of pictures in a loop, like a flip book.
// It is used by coins (spinning), drones, guards (moving parts), bullets and the Data Shard.
// "public class SimpleAnimation" creates a new kind of component with this name.
// ": MonoBehaviour" means it is a Unity component, so it can be added to a GameObject in the Inspector
// and Unity will automatically call functions such as Update() on it.
public class SimpleAnimation : MonoBehaviour
{
    // The pictures to flip through, in order. "Sprite[]" means "a list (array) of sprites".
    // Because it is "public", the list appears in the Inspector, where the pictures are dragged in.
    public Sprite[] frames;

    // How many pictures are shown per second. "float" is a number that can have decimals; the "f" after 8 marks
    // it as a float. 8 means a new picture every 1/8 of a second. Each object can change this in the Inspector.
    public float framesPerSecond = 8f;

    // Update() is called by Unity once every frame (about 60 times a second) while the game is playing.
    // "void" means the function does not give back (return) a value.
    void Update()
    {
        // Work out which picture belongs to "now":
        //   Time.time = seconds since the game started (for example 2.5).
        //   Time.time * framesPerSecond = how many pictures would have been shown so far (2.5 * 8 = 20).
        //   (int)(...) turns that into a whole number (20.7 becomes 20).
        //   % frames.Length = the remainder after dividing by the number of pictures, so with 6 pictures
        //   the result always goes 0, 1, 2, 3, 4, 5, 0, 1, ... and the animation loops forever.
        int frame = (int)(Time.time * framesPerSecond) % frames.Length;

        // Find the SpriteRenderer component on this same GameObject (the part that draws the picture)
        // and tell it to draw the picture number we just worked out.
        GetComponent<SpriteRenderer>().sprite = frames[frame];
    }
}
