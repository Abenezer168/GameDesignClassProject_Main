using UnityEngine;

// A bodyguard inside the buildings (Levels 2 and 3). He blocks the hallway with a solid hit box,
// walks up to the player and fights:
//   - The player has to punch him (F key) 3 times to beat him.
//   - If he punches the player 5 times first, the player is knocked out (Game Over).
// The Head of Security uses this script too, with more health and a boss name.
public class Bodyguard : MonoBehaviour
{
    public int health = 3;
    public int hitsToKnockOut = 5;
    public float punchInterval = 0.8f;
    public float noticeRange = 5f;
    public float reach = 1f;
    public float walkSpeed = 2.5f;
    public int coinReward = 5;
    public GameObject dropOnDefeat;
    public string bossName = "";

    [Header("Pictures and sounds")]
    public Sprite[] standFrames, punchFrames;
    public AudioClip hitSound, defeatedSound;

    SpriteRenderer picture;
    int maxHealth;
    int hitsOnPlayer;
    float punchTimer = 0.6f;
    float flashTimer;
    float punchPictureTimer;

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

        flashTimer -= Time.deltaTime;
        punchPictureTimer -= Time.deltaTime;
        Sprite[] frames = standFrames;
        if (punchPictureTimer > 0f) frames = punchFrames;
        picture.sprite = frames[(int)(Time.time * 8f) % frames.Length];
        if (flashTimer > 0f) picture.color = Color.red;
        else picture.color = Color.white;

        PlayerController player = GameManager.instance.player;
        float distance = transform.position.x - player.transform.position.x;
        if (distance > noticeRange || distance < -0.5f) return;
        if (bossName != "") GameManager.instance.ShowBossBar(bossName, health, maxHealth);

        if (distance > reach)
        {
            transform.position += Vector3.left * walkSpeed * Time.deltaTime;
            return;
        }

        punchTimer -= Time.deltaTime;
        if (punchTimer > 0f) return;
        punchTimer = punchInterval;
        punchPictureTimer = 0.3f;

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
        transform.position += new Vector3(0.3f, 0f, 0f);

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
