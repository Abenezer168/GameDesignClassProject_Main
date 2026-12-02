using UnityEngine;

// A bodyguard inside the building (Level 2). He blocks the hallway with a solid hit box,
// walks up to Kai and fights him:
//   - Kai has to punch him (F key) 3 times to beat him.
//   - If the bodyguard punches Kai 5 times first, Kai is knocked out (Game Over).
public class Bodyguard : MonoBehaviour
{
    public int health = 3;                // Kai's punches needed to beat him
    public int hitsToKnockOut = 5;        // his punches needed to knock Kai out
    public float punchInterval = 0.8f;    // seconds between his punches
    public float noticeRange = 5f;        // he starts walking to Kai when Kai is this close
    public float reach = 1f;              // he stops walking and punches when Kai is this close
    public float walkSpeed = 2.5f;        // units per second
    public int coinReward = 5;            // coins Kai gets for beating him
    public GameObject dropOnDefeat;       // optional: something he drops (the Head of Security drops the keycard)
    public string bossName = "";         // optional: a name here shows his health bar on screen (the Head of Security)

    [Header("Pictures and sounds")]
    public Sprite[] standFrames, punchFrames;
    public AudioClip hitSound, defeatedSound;

    SpriteRenderer picture;
    int maxHealth;
    int hitsOnKai;                        // how many times he has punched Kai
    float punchTimer = 0.6f;              // a short wait before his first punch
    float flashTimer;                     // red flash after being hit
    float punchPictureTimer;              // how long to show the punch pictures

    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        maxHealth = health;
    }

    void Update()
    {
        if (GameManager.instance.isGameOver) return;

        // Pictures: punching or standing, and red for a moment after a hit.
        flashTimer -= Time.deltaTime;
        punchPictureTimer -= Time.deltaTime;
        Sprite[] frames = standFrames;
        if (punchPictureTimer > 0f) frames = punchFrames;
        picture.sprite = frames[(int)(Time.time * 8f) % frames.Length];
        if (flashTimer > 0f) picture.color = Color.red;
        else picture.color = Color.white;

        // How far Kai is in front of him (left to right).
        PlayerController player = GameManager.instance.player;
        float distance = transform.position.x - player.transform.position.x;
        if (distance > noticeRange || distance < -0.5f) return;   // Kai is not here (yet)
        if (bossName != "") GameManager.instance.ShowBossBar(bossName, health, maxHealth);

        // Walk towards Kai until Kai is in reach.
        if (distance > reach)
        {
            transform.position += Vector3.left * walkSpeed * Time.deltaTime;
            return;
        }

        // In reach: punch Kai every punchInterval seconds.
        punchTimer -= Time.deltaTime;
        if (punchTimer > 0f) return;
        punchTimer = punchInterval;
        punchPictureTimer = 0.3f;

        // HitByBodyguard() is false when Kai's Shield blocked the punch.
        if (player.HitByBodyguard())
        {
            hitsOnKai += 1;
            if (hitsOnKai >= hitsToKnockOut) GameManager.instance.GameOver("The bodyguard knocked you out!");
        }
    }

    // Kai's punch calls this.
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
            Destroy(gameObject);   // the way is clear
        }
    }
}
