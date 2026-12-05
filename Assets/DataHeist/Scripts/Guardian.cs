using UnityEngine;

// The Central Security Guardian, the final boss of Level 3. It stands still behind an energy shield
// (a solid wall that stops the player) and repeats three attacks:
//   1. Low shot      - its low cannon flashes orange, then fires along the floor.   JUMP over it.
//   2. Overhead laser - a dashed line shows where the laser will be, then it fires. SLIDE under it.
//   3. Core open     - the shield drops and the cyan core glows.                    Run in and PUNCH it (F).
// After the core phase the shield comes back and pushes the player back. Beat it to get the final Data Shard.
public class Guardian : MonoBehaviour
{
    public string bossName = "CENTRAL SECURITY GUARDIAN";
    public int health = 9;
    public int hitsPerOpening = 3;
    public float startRange = 13f;

    [Header("Timing (seconds)")]
    public float warningTime = 0.9f;
    public float laserTime = 0.7f;
    public float coreTime = 3f;
    public float pause = 1.1f;

    [Header("Parts")]
    public GameObject shield;
    public GameObject laser;
    public GameObject laserPreview;
    public GameObject bulletPrefab;
    public Transform lowCannon;
    public GameObject dropOnDefeat;

    [Header("Pictures and sounds")]
    public Sprite[] idleFrames, openFrames;
    public Sprite lowWarningPicture, laserWarningPicture;
    public AudioClip warningSound, shootSound, laserSound, hitSound, shieldSound, defeatedSound;

    SpriteRenderer picture;
    int maxHealth;
    int hitsThisOpening;
    bool fighting;
    int step;
    float timer;
    bool warned;
    float flashTimer;

    // Hides the laser and waits a moment before the first attack.
    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        maxHealth = health;
        laser.SetActive(false);
        laserPreview.SetActive(false);
        timer = 1.5f;
    }

    // Starts the fight when the player is close, then runs the current attack.
    void Update()
    {
        if (GameManager.instance.isGameOver)
        {
            return;
        }
        PlayerController player = GameManager.instance.player;

        if (!fighting)
        {
            if (transform.position.x - player.transform.position.x > startRange)
            {
                picture.sprite = idleFrames[0];
                return;
            }
            fighting = true;
        }
        GameManager.instance.ShowBossBar(bossName, health, maxHealth);

        flashTimer -= Time.deltaTime;
        if (flashTimer > 0f)
        {
            picture.color = new Color(1f, 0.5f, 0.6f);
        }
        else
        {
            picture.color = Color.white;
        }

        timer -= Time.deltaTime;

        if (step == 0)
        {
            LowShot();
        }
        else if (step == 1)
        {
            Laser();
        }
        else
        {
            CoreOpen(player);
        }
    }

    // Attack 1: the low cannon flashes, then fires along the floor (jump over it).
    void LowShot()
    {
        if (!warned)
        {
            if (timer > 0f)
            {
                picture.sprite = idleFrames[(int)(Time.time * 4f) % idleFrames.Length];
                return;
            }
            warned = true;
            timer = warningTime;
            GameManager.instance.PlaySound(warningSound);
        }
        if (timer > 0f)
        {
            if ((int)(Time.time * 10f) % 2 == 0)
            {
                picture.sprite = lowWarningPicture;
            }
            else
            {
                picture.sprite = idleFrames[0];
            }
            return;
        }

        GameObject bullet = Instantiate(bulletPrefab, lowCannon.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-8f, 0f);
        Destroy(bullet, 3f);
        GameManager.instance.PlaySound(shootSound);
        NextStep(1, pause);
    }

    // Attack 2: a dashed line shows where the laser will be, then it fires (slide under it).
    void Laser()
    {
        if (!warned)
        {
            if (timer > 0f)
            {
                picture.sprite = idleFrames[(int)(Time.time * 4f) % idleFrames.Length];
                return;
            }
            warned = true;
            timer = warningTime;
            laserPreview.SetActive(true);
            GameManager.instance.PlaySound(warningSound);
        }
        if (timer > 0f)
        {
            picture.sprite = laserWarningPicture;
            laserPreview.SetActive((int)(Time.time * 10f) % 2 == 0);
            return;
        }

        if (!laser.activeSelf && timer > -laserTime)
        {
            laserPreview.SetActive(false);
            laser.SetActive(true);
            GameManager.instance.PlaySound(laserSound);
        }
        if (timer > -laserTime)
        {
            return;
        }
        laser.SetActive(false);
        NextStep(2, pause);
    }

    // Attack 3: the shield drops and the core can be punched, then the shield comes back.
    void CoreOpen(PlayerController player)
    {
        if (!warned)
        {
            if (timer > 0f)
            {
                picture.sprite = idleFrames[(int)(Time.time * 4f) % idleFrames.Length];
                return;
            }
            warned = true;
            timer = coreTime;
            hitsThisOpening = 0;
            shield.SetActive(false);
            GameManager.instance.PlaySound(shieldSound);
        }
        picture.sprite = openFrames[(int)(Time.time * 6f) % openFrames.Length];
        if (timer > 0f && hitsThisOpening < hitsPerOpening)
        {
            return;
        }

        shield.SetActive(true);
        GameManager.instance.PlaySound(shieldSound);
        float wallX = shield.transform.position.x - 0.8f;
        if (player.transform.position.x > wallX)
        {
            player.transform.position = new Vector3(wallX, player.transform.position.y, 0f);
        }
        NextStep(0, pause);
    }

    // Moves on to the next attack after a short wait.
    void NextStep(int next, float wait)
    {
        step = next;
        warned = false;
        timer = wait;
    }

    // Called by the player's punch. It only hurts while the core is open.
    public void TakeHit()
    {
        if (step != 2 || shield.activeSelf || hitsThisOpening >= hitsPerOpening)
        {
            return;
        }
        health -= 1;
        hitsThisOpening += 1;
        flashTimer = 0.15f;
        GameManager.instance.PlaySound(hitSound);
        if (health > 0)
        {
            return;
        }

        GameManager.instance.PlaySound(defeatedSound);
        GameManager.instance.HideBossBar();
        GameManager.instance.ShowNotice("GUARDIAN DOWN", new Color(0.55f, 1f, 1f));
        dropOnDefeat.SetActive(true);
        shield.SetActive(false);
        laser.SetActive(false);
        laserPreview.SetActive(false);
        Destroy(gameObject);
    }
}
