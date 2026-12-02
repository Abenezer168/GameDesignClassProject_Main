using UnityEngine;
using UnityEngine.InputSystem;

// The player (Kai): runs, jumps, slides, swims, punches, collects coins and gets hurt.
public class PlayerController : MonoBehaviour
{
    [Header("Running and jumping")]
    public float moveSpeed = 7.5f;       // running speed (units per second)
    public float jumpForce = 15.5f;      // upward speed of a jump
    public float doubleJumpForce = 14f;  // upward speed of the double jump
    public int coinsForDoubleJump = 30;  // coins needed to unlock the double jump
    public bool canDoubleJump;           // true once enough coins are collected
    public float slideTime = 0.6f;       // how long a slide lasts (seconds)

    [Header("Swimming")]
    public float swimSpeed = 4f;         // speed in water
    public float swimForce = 8f;         // upward speed of one swim stroke
    public float waterGravity = 1.5f;    // gravity in water (lower = sink slower)

    [Header("Punching (F key)")]
    public float punchRange = 0.8f;      // size of the punch (a circle in front of Kai)
    public float punchTime = 0.3f;       // how long the punch pictures show

    [Header("Health")]
    public int maxHealth = 3;            // health in one bar
    public int healthBars = 1;           // 1, or 2 with the bar bought in the Shop
    public int playerHealth;             // health right now
    public float safeTime = 1.25f;       // can't be hurt again for this long after a hit

    [Header("Shop items (bought in the Shop, last one run)")]
    public bool hasShield;               // E switches on a force field (see PlayerShieldAbility)
    public bool shieldActive;            // true while the force field is on: no damage
    public bool hasMagnet;               // pulls nearby coins
    public bool hasBoots;                // double jump from the start
    public float magnetRange = 4f;       // how close a coin must be to fly to Kai

    [Header("Ground check")]
    public Transform groundCheck;        // empty object at the player's feet
    public LayerMask groundLayer;        // what counts as ground (the rooftops)
    public LayerMask ceilingLayers;      // what can block standing up after a slide

    [Header("Pictures and sounds")]
    public Sprite[] runFrames, jumpFrames, fallFrames, slideFrames, punchFrames;
    public AudioClip jumpSound, doubleJumpSound, slideSound, punchSound, hurtSound, shieldSound, landSound;
    public AudioClip[] footstepSounds;   // a few different steps, one is picked at random

    // Private: only this script uses these.
    Rigidbody2D rb;                      // physics body
    BoxCollider2D box;                   // hit box
    SpriteRenderer picture;              // draws the player
    Vector2 standSize;                   // hit box size when standing
    float normalGravity;                 // gravity on the roof
    bool onGround, usedDoubleJump, sliding, inWater;
    float airTimer, slideTimer, hurtTimer, punchTimer, animationTimer, redFlashTimer;
    int lastFrame;                       // the picture shown last frame (for the footsteps)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        picture = GetComponent<SpriteRenderer>();
        standSize = box.size;
        normalGravity = rb.gravityScale;

        // 1 health bar, plus 1 if one was bought in the Shop.
        healthBars = 1;
        if (SaveManager.HasItem("HealthBar")) healthBars = 2;
        playerHealth = maxHealth * healthBars;

        // The other things bought in the Shop.
        hasShield = SaveManager.HasItem("Shield");
        hasMagnet = SaveManager.HasItem("Magnet");
        hasBoots = SaveManager.HasItem("Boots");
    }

    void Update()
    {
        // Run over: freeze the player.
        if (GameManager.instance.isGameOver) { rb.simulated = false; return; }

        // Standing on a roof? (ground under the feet and not moving up)
        bool wasOnGround = onGround;
        onGround = Physics2D.OverlapBox(groundCheck.position, new Vector2(0.5f, 0.1f), 0f, groundLayer) && rb.linearVelocity.y <= 0.1f;
        if (onGround && !wasOnGround && airTimer > 0.3f) GameManager.instance.PlaySound(landSound);   // landed after a jump
        if (onGround) { airTimer = 0f; usedDoubleJump = false; }

        // Timers
        airTimer += Time.deltaTime;
        slideTimer -= Time.deltaTime;
        hurtTimer -= Time.deltaTime;
        punchTimer -= Time.deltaTime;
        redFlashTimer -= Time.deltaTime;

        // Double jump: with Rocket Boots, or after collecting 30 coins.
        canDoubleJump = hasBoots || GameManager.instance.coinCount >= coinsForDoubleJump;

        // Keys: Space/Up = jump, S/Down = slide, F = punch
        Keyboard key = Keyboard.current;
        if (key != null && (key.spaceKey.wasPressedThisFrame || key.upArrowKey.wasPressedThisFrame)) Jump();
        if (key != null && (key.sKey.wasPressedThisFrame || key.downArrowKey.wasPressedThisFrame)) StartSlide();
        if (key != null && key.fKey.wasPressedThisFrame) Punch();

        // Stand up when the slide is over and there is room.
        if (sliding && slideTimer <= 0f && CanStandUp()) StopSlide();

        // Coin Magnet: every coin close to Kai flies towards him.
        if (hasMagnet) PullCoins();

        // Fell into a gap between the roofs.
        if (transform.position.y < -9f) { playerHealth = 0; GameManager.instance.GameOver("You fell!"); }

        Animate();
    }

    // Physics step: always move to the right (slower in water).
    void FixedUpdate()
    {
        if (GameManager.instance.isGameOver) return;
        float speed = moveSpeed;
        if (inWater) speed = swimSpeed;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    // ---------- Moves ----------

    void Jump()
    {
        // In water a jump is a swim stroke (as many as you like).
        if (inWater) { rb.linearVelocity = new Vector2(swimSpeed, swimForce); GameManager.instance.PlaySound(jumpSound); return; }

        if (sliding && !CanStandUp()) return;   // stuck under something
        StopSlide();

        if (airTimer < 0.1f)   // on the ground (or just ran off an edge)
        {
            rb.linearVelocity = new Vector2(moveSpeed, jumpForce);
            airTimer = 1f;
            GameManager.instance.PlaySound(jumpSound);
        }
        else if (canDoubleJump && !usedDoubleJump)   // in the air: double jump
        {
            rb.linearVelocity = new Vector2(moveSpeed, doubleJumpForce);
            usedDoubleJump = true;
            GameManager.instance.PlaySound(doubleJumpSound);
        }
    }

    void StartSlide()
    {
        if (!onGround || sliding) return;
        sliding = true;
        slideTimer = slideTime;
        // Shrink the hit box to 45% height so the player fits under things.
        box.size = new Vector2(standSize.x, standSize.y * 0.45f);
        box.offset = new Vector2(0f, box.size.y / 2f);
        GameManager.instance.PlaySound(slideSound);
    }

    void StopSlide()
    {
        sliding = false;
        box.size = standSize;
        box.offset = new Vector2(0f, standSize.y / 2f);
    }

    // True if nothing is above the head.
    bool CanStandUp()
    {
        Vector2 above = (Vector2)transform.position + new Vector2(0f, standSize.y * 0.75f);
        return !Physics2D.OverlapBox(above, new Vector2(standSize.x * 0.9f, standSize.y * 0.5f), 0f, ceilingLayers);
    }

    // Punch: hits every bodyguard inside a small circle just in front of Kai.
    void Punch()
    {
        if (punchTimer > 0f || sliding) return;   // one punch at a time
        punchTimer = punchTime;
        GameManager.instance.PlaySound(punchSound);

        Vector2 fist = (Vector2)transform.position + new Vector2(0.7f, 0.7f);   // in front of Kai, at chest height
        foreach (Collider2D thing in Physics2D.OverlapCircleAll(fist, punchRange))
        {
            Bodyguard guard = thing.GetComponent<Bodyguard>();
            if (guard != null) guard.TakeHit();
        }
    }

    // Coin Magnet: move each coin that is close a little closer to Kai every frame.
    void PullCoins()
    {
        Vector3 chest = transform.position + new Vector3(0f, 0.6f, 0f);
        foreach (GameObject coin in GameObject.FindGameObjectsWithTag("Coin"))
        {
            if (Vector2.Distance(coin.transform.position, chest) < magnetRange)
                coin.transform.position = Vector3.MoveTowards(coin.transform.position, chest, 15f * Time.deltaTime);
        }
    }

    // ---------- Touching things ----------

    // Unity calls this when the player touches a trigger. The tag says what it is.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin")) { Destroy(other.gameObject); GameManager.instance.AddCoin(); }
        if (other.CompareTag("DataShard")) { Destroy(other.gameObject); GameManager.instance.CollectDataShard(); }
        if (other.CompareTag("Bullet")) { Destroy(other.gameObject); TakeDamage(); }
        if (other.CompareTag("Enemy") || other.CompareTag("Obstacle")) TakeDamage();

        // The pool is on Unity's "Water" layer: start swimming.
        if (other.gameObject.layer == LayerMask.NameToLayer("Water")) { inWater = true; rb.gravityScale = waterGravity; }
    }

    // Unity calls this when the player stops touching a trigger.
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Water")) { inWater = false; rb.gravityScale = normalGravity; }
    }

    // A bodyguard's punch. It does not use the health bar: each bodyguard counts his own punches
    // (5 = Kai is knocked out). Returns false if the Shield blocked the punch.
    public bool HitByBodyguard()
    {
        if (shieldActive) { GameManager.instance.PlaySound(shieldSound); return false; }
        redFlashTimer = 0.2f;
        GameManager.instance.PlaySound(hurtSound);
        return true;
    }

    // Lose 1 health (not again during the safe time).
    public void TakeDamage()
    {
        if (hurtTimer > 0f || GameManager.instance.isGameOver) return;
        hurtTimer = safeTime;

        // While the Shield's force field is on, every hit is blocked.
        if (shieldActive) { GameManager.instance.PlaySound(shieldSound); return; }

        playerHealth -= 1;
        GameManager.instance.PlaySound(hurtSound);
        if (playerHealth <= 0) GameManager.instance.GameOver("Out of health!");
    }

    // ---------- Pictures ----------

    // Pick the pictures for what the player is doing, then flip through them like a flip book.
    void Animate()
    {
        Sprite[] frames = runFrames;
        if (punchTimer > 0f) frames = punchFrames;
        else if (sliding) frames = slideFrames;
        else if (inWater) frames = jumpFrames;                                 // swim strokes
        else if (!onGround && rb.linearVelocity.y > 0) frames = jumpFrames;   // going up
        else if (!onGround) frames = fallFrames;                               // coming down

        animationTimer += Time.deltaTime;
        int frame = (int)(animationTimer * 12f) % frames.Length;   // 12 pictures per second
        picture.sprite = frames[frame];

        // Footsteps: a quiet step each time a foot touches the roof (run pictures 0 and 4).
        if (frames == runFrames && onGround && frame != lastFrame && (frame == 0 || frame == 4) && footstepSounds.Length > 0)
            GameManager.instance.PlaySound(footstepSounds[Random.Range(0, footstepSounds.Length)]);
        lastFrame = frame;

        // Red for a moment after a bodyguard's punch.
        if (redFlashTimer > 0f) picture.color = new Color(1f, 0.4f, 0.4f);
        else picture.color = Color.white;
    }
}
