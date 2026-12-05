using UnityEngine;

// The kinds of enemy (a drop-down called "Enemy Type" in the Inspector).
public enum EnemyType { ScoutDrone, Guard, Bomber, Turret, Bodyguard }

// All the enemies in the game.
//   ScoutDrone - floats around and shoots left
//   Guard      - stands still and shoots left
//   Bomber     - hovers still and drops bombs straight down
//   Turret     - hangs from the ceiling and shoots straight down (slide under the shots)
//   Bodyguard  - blocks the hallway, walks up to the player and punches. The player has to punch
//                him 3 times, and 5 of his punches knock the player out. The Head of Security is a
//                Bodyguard with more health and a boss name.
public class EnemyController : MonoBehaviour
{
    public EnemyType enemyType;

    [Header("Shooting enemies")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootInterval = 1.45f;
    public AudioClip shootSound;

    [Header("Bodyguards")]
    public int health = 3;
    public int hitsToKnockOut = 5;
    public float punchInterval = 0.8f;
    public float noticeRange = 5f;
    public float reach = 1f;
    public float walkSpeed = 2.5f;
    public int coinReward = 5;
    public GameObject dropOnDefeat;
    public string bossName = "";
    public Sprite[] standFrames;
    public Sprite[] punchFrames;
    public AudioClip hitSound;
    public AudioClip defeatedSound;

    SpriteRenderer picture;
    Vector3 startPosition;
    float shootTimer;

    int maxHealth;
    int hitsOnPlayer;
    float punchTimer = 0.6f;
    float flashTimer;
    float punchPictureTimer;

    // Remembers the start position and the full health.
    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
        shootTimer = 0.5f;
        maxHealth = health;
    }

    // Runs the right behaviour for this kind of enemy.
    void Update()
    {
        if (enemyType == EnemyType.Bodyguard)
        {
            BodyguardUpdate();
        }
        else
        {
            ShooterUpdate();
        }
    }

    // Drones, guards, bombers and turrets: move and shoot when the player is in range.
    void ShooterUpdate()
    {
        float playerX = GameManager.instance.player.transform.position.x;
        float distance = transform.position.x - playerX;

        if (enemyType == EnemyType.ScoutDrone)
        {
            float x = Mathf.Sin(Time.time * 2f);
            float y = Mathf.Sin(Time.time * 3f) * 0.15f;
            transform.position = startPosition + new Vector3(x, y, 0f);
        }

        if (GameManager.instance.player.IsSwitchedOff(transform.position))
        {
            picture.color = new Color(0.3f, 0.8f, 0.9f, 0.6f);
            if (shootTimer < 0.5f)
            {
                shootTimer = 0.5f;
            }
            return;
        }

        float nearest = 6f;
        float farthest = 13f;
        if (enemyType == EnemyType.Bomber || enemyType == EnemyType.Turret)
        {
            nearest = 0f;
            farthest = 12f;
        }
        if (distance < nearest || distance > farthest || GameManager.instance.isGameOver)
        {
            picture.color = Color.white;
            return;
        }

        // Flash red just before shooting.
        bool aboutToShoot = shootTimer < 0.4f && (int)(Time.time * 12f) % 2 == 0;
        if (aboutToShoot)
        {
            picture.color = new Color(1f, 0.35f, 0.35f);
        }
        else
        {
            picture.color = Color.white;
        }

        shootTimer -= Time.deltaTime;
        if (shootTimer > 0f)
        {
            return;
        }
        shootTimer = shootInterval;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        GameManager.instance.PlaySound(shootSound);

        Vector2 velocity = new Vector2(-7.5f, 0f);
        float lifetime = 4f;
        if (enemyType == EnemyType.Bomber)
        {
            velocity = new Vector2(0f, -6f);
            lifetime = 0.32f;
        }
        if (enemyType == EnemyType.Turret)
        {
            velocity = new Vector2(0f, -9f);
            lifetime = 0.23f;
            bullet.transform.Rotate(0f, 0f, 90f);
        }

        bullet.GetComponent<Rigidbody2D>().linearVelocity = velocity;
        Destroy(bullet, lifetime);
    }

    // Bodyguards: animate, walk up to the player and punch.
    void BodyguardUpdate()
    {
        if (GameManager.instance.isGameOver)
        {
            return;
        }

        flashTimer -= Time.deltaTime;
        punchPictureTimer -= Time.deltaTime;

        Sprite[] frames = standFrames;
        if (punchPictureTimer > 0f)
        {
            frames = punchFrames;
        }
        picture.sprite = frames[(int)(Time.time * 8f) % frames.Length];

        if (flashTimer > 0f)
        {
            picture.color = Color.red;
        }
        else
        {
            picture.color = Color.white;
        }

        PlayerController player = GameManager.instance.player;
        float distance = transform.position.x - player.transform.position.x;
        if (distance > noticeRange || distance < -0.5f)
        {
            return;
        }
        if (bossName != "")
        {
            GameManager.instance.ShowBossBar(bossName, health, maxHealth);
        }

        if (distance > reach)
        {
            transform.position += Vector3.left * walkSpeed * Time.deltaTime;
            return;
        }

        punchTimer -= Time.deltaTime;
        if (punchTimer > 0f)
        {
            return;
        }
        punchTimer = punchInterval;
        punchPictureTimer = 0.3f;

        if (player.HitByBodyguard())
        {
            hitsOnPlayer += 1;
            if (hitsOnPlayer >= hitsToKnockOut)
            {
                GameManager.instance.GameOver("The bodyguard knocked you out!");
            }
        }
    }

    // Called by the player's punch (only bodyguards can be punched).
    public void TakeHit()
    {
        health -= 1;
        flashTimer = 0.15f;
        GameManager.instance.PlaySound(hitSound);
        transform.position += new Vector3(0.3f, 0f, 0f);

        if (health <= 0)
        {
            GameManager.instance.PlaySound(defeatedSound);
            if (bossName != "")
            {
                GameManager.instance.HideBossBar();
            }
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
