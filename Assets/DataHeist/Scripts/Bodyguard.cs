using UnityEngine;

// A bodyguard inside the buildings (Levels 2 and 3). He blocks the hallway with a solid hit box,
// walks up to the player and fights:
//   - The player has to punch him (F key) 3 times to beat him.
//   - If he punches the player 5 times first, the player is knocked out (Game Over).
// The Head of Security uses this script too, with more health and a boss name.
public class Bodyguard : MonoBehaviour
{
    public int health = 3;                // punches needed to beat him
    public int hitsToKnockOut = 5;        // his punches needed to knock the player out
    public float punchInterval = 0.8f;    // seconds between his punches
    public float noticeRange = 5f;        // he starts walking when the player is this close
    public float reach = 1f;              // he stops walking and punches when the player is this close
    public float walkSpeed = 2.5f;        // units per second
    public int coinReward = 5;            // coins for beating him
    public GameObject dropOnDefeat;       // optional: something he drops (the Head of Security drops the keycard)
    public string bossName = "";         // optional: a name here shows his health bar on screen (the Head of Security)

    [Header("Pictures and sounds")]
    public Sprite[] standFrames, punchFrames;
    public AudioClip hitSound, defeatedSound;

    SpriteRenderer picture;
    int maxHealth;
    int hitsOnPlayer;                     // how many times he has punched the player
    float punchTimer = 0.6f;              // a short wait before his first punch
    float flashTimer;                     // red flash after being hit
    float punchPictureTimer;              // how long to show the punch pictures

    // Remembers the full health for the boss bar.
    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        maxHealth = health;
    }

    // Animates the bodyguard, walks up to the player and punches.
    void Update()
    {
        if (GameManager.instance.isGameOver) return;

        // Punching or standing pictures, and red for a moment after a hit.
        flashTimer -= Time.deltaTime;
        punchPictureTimer -= Time.deltaTime;
        Sprite[] frames = standFrames;
        if (punchPictureTimer > 0f) frames = punchFrames;
        picture.sprite = frames[(int)(Time.time * 8f) % frames.Length];
        if (flashTimer > 0f) picture.color = Color.red;
        else picture.color = Color.white;

        PlayerController player = GameManager.instance.player;
        float distance = transform.position.x - player.transform.position.x;
        if (distance > noticeRange || distance < -0.5f) return;   // the player is not here yet
        if (bossName != "") GameManager.instance.ShowBossBar(bossName, health, maxHealth);

        // Walk towards the player until they are in reach.
        if (distance > reach)
        {
            transform.position += Vector3.left * walkSpeed * Time.deltaTime;
            return;
        }

        // In reach: punch every punchInterval seconds.
        punchTimer -= Time.deltaTime;
        if (punchTimer > 0f) return;
        punchTimer = punchInterval;
        punchPictureTimer = 0.3f;

        // HitByBodyguard() is false when the Shield blocked the punch.
        if (player.HitByBodyguard())
        {
            hitsOnPlayer += 1;
            if (hitsOnPlayer >= hitsToKnockOut) GameManager.instance.GameOver("The bodyguard knocked you out!");
        }
    }

    // Called by the player's punch.
    public void TakeHit()
    {
        health -= 1;
        flashTimer = 0.15f;
        GameManager.instance.PlaySound(hitSound);
        transform.position += new Vector3(0.3f, 0f, 0f);   // pushed back a little

        if (health <= 0)
        {
            GameManager.instance.PlaySound(defeatedSound);
            if (bossName != "") GameManager.instance.HideBossBar();
            GameManager.instance.coinCount += coinReward;
            if (dropOnDefeat != null)
            {
                dropOnDefeat.transform.position = transform.position + new Vector3(0f, 0.6f, 0f);
                dropOnDefeat.SetActive(true);
            }
            Destroy(gameObject);
        }
    }
}
