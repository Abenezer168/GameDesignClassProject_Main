using UnityEngine;

// An empty object in the level. When the player runs past it, it can play a sound (like the alarm),
// change the music (the boss fight) and change the background ambience (inside the tower).
public class SoundZone : MonoBehaviour
{
    public AudioClip sound;               // optional
    public AudioClip newMusic;            // optional
    public AudioClip newAmbience;         // optional

    bool done;                            // only do it once

    void Update()
    {
        if (done) return;
        if (GameManager.instance.player.transform.position.x < transform.position.x) return;   // not here yet

        done = true;
        GameManager.instance.PlaySound(sound);
        if (newMusic != null) SceneAudio.instance.ChangeMusic(newMusic);
        if (newAmbience != null) SceneAudio.instance.ChangeAmbience(newAmbience);
    }
}
