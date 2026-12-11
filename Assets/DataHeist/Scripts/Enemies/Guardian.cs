using UnityEngine;

// Controls the final boss and its attacks.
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

    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        maxHealth = health;
        laser.SetActive(false);
        laserPreview.SetActive(false);
        timer = 1.5f;
    }

    // Starts the fight when the player is close and runs the current attack.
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

    // Fires a low shot that the player jumps over.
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

    // Fires a laser that the player slides under.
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

    // Drops the shield so the player can hit the core.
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

    // Moves on to the next attack.
    void NextStep(int next, float wait)
    {
        step = next;
        warned = false;
        timer = wait;
    }

    // Damages the boss while its core is open.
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
