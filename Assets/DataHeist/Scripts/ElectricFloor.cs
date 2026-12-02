using UnityEngine;

// A strip of electrified floor in the data center (Level 3). It repeats:
//   off  -> sparks (a warning) -> on (hurts if Kai is standing on it) -> off ...
// Jump over it while it is sparking or on.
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

    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        timer = -startDelay;
    }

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

        // Live and Kai is touching it: 1 damage (PlayerController's safe time stops it hurting every frame).
        if (on && playerOnIt && !GameManager.instance.isGameOver)
        {
            PlayerController player = GameManager.instance.player;
            int healthBefore = player.playerHealth;
            player.TakeDamage();
            if (player.playerHealth < healthBefore) GameManager.instance.PlaySound(zapSound);   // only when it really hurt
        }
    }

    void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Player")) playerOnIt = true; }
    void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Player")) playerOnIt = false; }
}
