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
    public int health = 9;                // punches on the open core needed to beat it
    public int hitsPerOpening = 3;        // the core closes again after this many punches
    public float startRange = 13f;        // the fight starts when the player is this close

    [Header("Timing (seconds)")]
    public float warningTime = 0.9f;      // how long each attack is shown before it happens
    public float laserTime = 0.7f;        // how long the laser stays on
    public float coreTime = 3f;           // how long the core stays open
    public float pause = 1.1f;            // rest between attacks

    [Header("Parts")]
    public GameObject shield;             // solid energy wall in front of the Guardian
    public GameObject laser;              // the overhead laser (an "Obstacle" that hurts)
    public GameObject laserPreview;       // dashed line shown before the laser fires
    public GameObject bulletPrefab;       // Bolt
    public Transform lowCannon;           // where the low shot starts
    public GameObject dropOnDefeat;       // the final Data Shard

    [Header("Pictures and sounds")]
    public Sprite[] idleFrames, openFrames;
    public Sprite lowWarningPicture, laserWarningPicture;
    public AudioClip warningSound, shootSound, laserSound, hitSound, shieldSound, defeatedSound;

    SpriteRenderer picture;
    int maxHealth;
    int hitsThisOpening;
    bool fighting;
    int step;                             // 0 = low shot, 1 = laser, 2 = core open
    float timer;                          // counts down to the next thing
    bool warned;                          // the current attack has been shown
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
        if (GameManager.instance.isGameOver) return;
        PlayerController player = GameManager.instance.player;

        if (!fighting)
        {
            if (transform.position.x - player.transform.position.x > startRange) { picture.sprite = idleFrames[0]; return; }
            fighting = true;
        }
        GameManager.instance.ShowBossBar(bossName, health, maxHealth);

        // Red flash after a punch.
        flashTimer -= Time.deltaTime;
        picture.color = flashTimer > 0f ? new Color(1f, 0.5f, 0.6f) : Color.white;

        timer -= Time.deltaTime;

        if (step == 0) LowShot();
        else if (step == 1) Laser();
        else CoreOpen(player);
    }

    // Attack 1: the low cannon flashes, then fires along the floor (jump over it).
    void LowShot()
    {
        if (!warned)
        {
            if (timer > 0f) { picture.sprite = idleFrames[(int)(Time.time * 4f) % idleFrames.Length]; return; }
            warned = true;
            timer = warningTime;
            GameManager.instance.PlaySound(warningSound);
        }
        if (timer > 0f) { picture.sprite = (int)(Time.time * 10f) % 2 == 0 ? lowWarningPicture : idleFrames[0]; return; }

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
            if (timer > 0f) { picture.sprite = idleFrames[(int)(Time.time * 4f) % idleFrames.Length]; return; }
            warned = true;
            timer = warningTime;
            laserPreview.SetActive(true);
            GameManager.instance.PlaySound(warningSound);
        }
        if (timer > 0f)
        {
            picture.sprite = laserWarningPicture;
            laserPreview.SetActive((int)(Time.time * 10f) % 2 == 0);   // the dashed line blinks
            return;
        }

        // Fire: the laser stays on for laserTime, then turns off.
        if (!laser.activeSelf && timer > -laserTime)
        {
            laserPreview.SetActive(false);
            laser.SetActive(true);
            GameManager.instance.PlaySound(laserSound);
        }
        if (timer > -laserTime) return;
        laser.SetActive(false);
        NextStep(2, pause);
    }

    // Attack 3: the shield drops and the core can be punched, then the shield comes back.
    void CoreOpen(PlayerController player)
    {
        if (!warned)
        {
            if (timer > 0f) { picture.sprite = idleFrames[(int)(Time.time * 4f) % idleFrames.Length]; return; }
            warned = true;
            timer = coreTime;
            hitsThisOpening = 0;
            shield.SetActive(false);      // the way to the core is open
            GameManager.instance.PlaySound(shieldSound);
        }
        picture.sprite = openFrames[(int)(Time.time * 6f) % openFrames.Length];
        if (timer > 0f && hitsThisOpening < hitsPerOpening) return;

        // The shield comes back and pushes the player back in front of it.
        shield.SetActive(true);
        GameManager.instance.PlaySound(shieldSound);
        float wallX = shield.transform.position.x - 0.8f;
        if (player.transform.position.x > wallX)
            player.transform.position = new Vector3(wallX, player.transform.position.y, 0f);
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
        if (step != 2 || shield.activeSelf || hitsThisOpening >= hitsPerOpening) return;
        health -= 1;
        hitsThisOpening += 1;
        flashTimer = 0.15f;
        GameManager.instance.PlaySound(hitSound);
        if (health > 0) return;

        // Beaten: drop the final Data Shard and clear the way.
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
