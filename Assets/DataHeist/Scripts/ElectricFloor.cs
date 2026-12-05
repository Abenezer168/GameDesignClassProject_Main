using UnityEngine;

// A strip of electrified floor in the data center (Level 3). It repeats:
//   off  -> sparks (a warning) -> on (hurts the player standing on it) -> off ...
public class ElectricFloor : MonoBehaviour
{
    public float offTime = 1.4f;
    public float warningTime = 0.7f;
    public float onTime = 1.1f;
    public float startDelay = 0f;         // so strips next to each other are not all on together

    public Sprite offPicture;
    public Sprite[] warningFrames, onFrames;
    public AudioClip zapSound;

    SpriteRenderer picture;
    float timer;
    bool playerOnIt;

    // Sets the start delay, so strips next to each other are out of step.
    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        timer = -startDelay;
    }

    // Moves through off, warning and on, and hurts the player while it is on.
    void Update()
    {
        // One full cycle lasts offTime + warningTime + onTime. "%" starts the count again after each cycle.
        timer += Time.deltaTime;
        float cycle = offTime + warningTime + onTime;
        float t = ((timer % cycle) + cycle) % cycle;

        bool on = t >= offTime + warningTime;
        if (t < offTime) picture.sprite = offPicture;
        else if (!on) picture.sprite = warningFrames[(int)(Time.time * 12f) % warningFrames.Length];
        else picture.sprite = onFrames[(int)(Time.time * 16f) % onFrames.Length];

        // PlayerController's safe time stops it hurting every frame.
        if (on && playerOnIt && !GameManager.instance.isGameOver)
        {
            PlayerController player = GameManager.instance.player;
            int healthBefore = player.playerHealth;
            player.TakeDamage();
            if (player.playerHealth < healthBefore) GameManager.instance.PlaySound(zapSound);   // only when it really hurt
        }
    }

    // Remembers whether the player is standing on the strip.
    void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Player")) playerOnIt = true; }
    void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Player")) playerOnIt = false; }
}
