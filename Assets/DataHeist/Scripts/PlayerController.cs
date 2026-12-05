using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The player: runs, jumps, slides, swims, punches, collects coins and gets hurt.
// It can be Kai, Cipher or Titan (picked on the character page). All three move the same way;
// Cipher and Titan also have an ability on the W key.
public class PlayerController : MonoBehaviour
{
    [System.Serializable]
    public class CharacterLook
    {
        public string name;
        public Sprite[] runFrames, jumpFrames, fallFrames, slideFrames, punchFrames;
    }

    [Header("Running and jumping")]
    public float moveSpeed = 7.5f;
    public float jumpForce = 15.5f;
    public float doubleJumpForce = 14f;
    public int coinsForDoubleJump = 30;
    public bool canDoubleJump;
    public float slideTime = 0.6f;

    [Header("Swimming")]
    public float swimSpeed = 4f;
    public float swimForce = 8f;
    public float waterGravity = 1.5f;

    [Header("Punching (F key)")]
    public float punchRange = 0.8f;
    public float punchTime = 0.3f;

    [Header("Health")]
    public int maxHealth = 3;
    public int healthBars = 1;
    public int playerHealth;
    public float safeTime = 1.25f;

    [Header("Shop items (bought in the Shop, last one run)")]
    public bool hasShield;
    public bool shieldActive;
    public bool hasMagnet;
    public bool hasBoots;
    public float magnetRange = 4f;

    [Header("Character (picked in the menu)")]
    public string characterName = "Kai";
    public CharacterLook[] looks;

    [Header("Abilities (W key)")]
    public float overrideTime = 3f;
    public float overrideCooldown = 15f;
    public float overrideRange = 8f;
    public float strikeCooldown = 12f;
    public float strikeRange = 2.2f;
    public SpriteRenderer abilityEffect;
    public Text abilityText;
    public AudioClip overrideSound, strikeSound, breakSound;

    [Header("Ground check")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public LayerMask ceilingLayers;

    [Header("Pictures and sounds")]
    public Sprite[] runFrames, jumpFrames, fallFrames, slideFrames, punchFrames;
    public AudioClip jumpSound, doubleJumpSound, slideSound, punchSound, hurtSound, shieldSound, landSound;
    public AudioClip[] footstepSounds;

    Rigidbody2D rb;
    BoxCollider2D box;
    SpriteRenderer picture;
    Vector2 standSize;
    float normalGravity;
    bool onGround, usedDoubleJump, sliding, inWater;
    float airTimer, slideTimer, hurtTimer, punchTimer, animationTimer, redFlashTimer;
    int lastFrame;
    float abilityRecharge;
    float overrideTimer;
    float effectTimer;

    // Sets up health, Shop items and the chosen character's pictures.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        picture = GetComponent<SpriteRenderer>();
        standSize = box.size;
        normalGravity = rb.gravityScale;

        healthBars = 1;
        if (SaveManager.HasItem("HealthBar")) healthBars = 2;
        playerHealth = maxHealth * healthBars;

        hasShield = SaveManager.HasItem("Shield");
        hasMagnet = SaveManager.HasItem("Magnet");
        hasBoots = SaveManager.HasItem("Boots");

        characterName = SaveManager.GetCharacter();
        if (!SaveManager.IsCharacterUnlocked(characterName)) characterName = "Kai";
        foreach (CharacterLook look in looks)
        {
            if (look.name != characterName) continue;
            runFrames = look.runFrames; jumpFrames = look.jumpFrames; fallFrames = look.fallFrames;
            slideFrames = look.slideFrames; punchFrames = look.punchFrames;
        }
        abilityEffect.gameObject.SetActive(false);
        abilityText.gameObject.SetActive(characterName != "Kai");
        abilityText.color = characterName == "Cipher" ? new Color(0.14f, 0.86f, 0.91f) : new Color(1f, 0.54f, 0.3f);
    }

    // Reads the keys, updates the timers and checks for falling off the roofs.
    void Update()
    {
        if (GameManager.instance.isGameOver) { rb.simulated = false; return; }

        bool wasOnGround = onGround;
        onGround = Physics2D.OverlapBox(groundCheck.position, new Vector2(0.5f, 0.1f), 0f, groundLayer) && rb.linearVelocity.y <= 0.1f;
        if (onGround && !wasOnGround && airTimer > 0.3f) GameManager.instance.PlaySound(landSound);
        if (onGround) { airTimer = 0f; usedDoubleJump = false; }

        airTimer += Time.deltaTime;
        slideTimer -= Time.deltaTime;
        hurtTimer -= Time.deltaTime;
        punchTimer -= Time.deltaTime;
        redFlashTimer -= Time.deltaTime;
        abilityRecharge -= Time.deltaTime;
        overrideTimer -= Time.deltaTime;
        effectTimer -= Time.deltaTime;

        canDoubleJump = hasBoots || GameManager.instance.coinCount >= coinsForDoubleJump;

        Keyboard key = Keyboard.current;
        if (key != null && (key.spaceKey.wasPressedThisFrame || key.upArrowKey.wasPressedThisFrame)) Jump();
        if (key != null && (key.sKey.wasPressedThisFrame || key.downArrowKey.wasPressedThisFrame)) StartSlide();
        if (key != null && key.fKey.wasPressedThisFrame) Punch();
        if (key != null && key.wKey.wasPressedThisFrame) UseAbility();

        if (sliding && slideTimer <= 0f && CanStandUp()) StopSlide();

        if (hasMagnet || overrideTimer > 0f) PullCoins();

        ShowAbility();

        if (transform.position.y < -9f) { playerHealth = 0; GameManager.instance.GameOver("You fell!"); }

        Animate();
    }

    // Always moves to the right (slower in water).
    void FixedUpdate()
    {
        if (GameManager.instance.isGameOver) return;
        float speed = moveSpeed;
        if (inWater) speed = swimSpeed;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    // Jumps, double jumps, or swims up in water.
    void Jump()
    {
        if (inWater) { rb.linearVelocity = new Vector2(swimSpeed, swimForce); GameManager.instance.PlaySound(jumpSound); return; }

        if (sliding && !CanStandUp()) return;
        StopSlide();

        if (airTimer < 0.1f)
        {
            rb.linearVelocity = new Vector2(moveSpeed, jumpForce);
            airTimer = 1f;
            GameManager.instance.PlaySound(jumpSound);
        }
        else if (canDoubleJump && !usedDoubleJump)
        {
            rb.linearVelocity = new Vector2(moveSpeed, doubleJumpForce);
            usedDoubleJump = true;
            GameManager.instance.PlaySound(doubleJumpSound);
        }
    }

    // Shrinks the hit box so the player fits under things.
    void StartSlide()
    {
        if (!onGround || sliding) return;
        sliding = true;
        slideTimer = slideTime;
        box.size = new Vector2(standSize.x, standSize.y * 0.45f);
        box.offset = new Vector2(0f, box.size.y / 2f);
        GameManager.instance.PlaySound(slideSound);
    }

    // Puts the hit box back to standing size.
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

    // Hits every bodyguard (and the Level 3 Guardian) inside a small circle in front of the player.
    void Punch()
    {
        if (punchTimer > 0f || sliding) return;
        punchTimer = punchTime;
        GameManager.instance.PlaySound(punchSound);

        Vector2 fist = (Vector2)transform.position + new Vector2(0.7f, 0.7f);
        foreach (Collider2D thing in Physics2D.OverlapCircleAll(fist, punchRange))
        {
            Bodyguard guard = thing.GetComponent<Bodyguard>();
            if (guard != null) guard.TakeHit();
            Guardian guardian = thing.GetComponent<Guardian>();
            if (guardian != null) guardian.TakeHit();
        }
    }

    // The W key: Cipher's System Override or Titan's Power Strike.
    void UseAbility()
    {
        if (abilityRecharge > 0f) return;

        if (characterName == "Cipher")
        {
            overrideTimer = overrideTime;
            abilityRecharge = overrideCooldown;
            GameManager.instance.PlaySound(overrideSound);
        }
        if (characterName == "Titan") PowerStrike();
    }

    // Titan's Power Strike: a punch that counts twice, with a shockwave that knocks out drones and
    // guards and breaks trash cans and barriers in front.
    void PowerStrike()
    {
        abilityRecharge = strikeCooldown;
        punchTimer = punchTime;
        effectTimer = 0.35f;
        GameManager.instance.PlaySound(strikeSound);

        Vector2 center = (Vector2)transform.position + new Vector2(1.2f, 0.7f);
        foreach (Collider2D thing in Physics2D.OverlapCircleAll(center, strikeRange))
        {
            if (thing == null) continue;
            Bodyguard guard = thing.GetComponent<Bodyguard>();
            if (guard != null) { guard.TakeHit(); if (guard.health > 0) guard.TakeHit(); }
            Guardian guardian = thing.GetComponent<Guardian>();
            if (guardian != null) { guardian.TakeHit(); guardian.TakeHit(); }
            if (thing.GetComponent<EnemyController>() != null) Destroy(thing.gameObject);
            if (thing.name == "TrashCan" || thing.name == "Barrier")
            {
                Destroy(thing.gameObject);
                GameManager.instance.PlaySound(breakSound);
            }
        }
    }

    // True while Cipher's pulse is on and this position is close enough to be switched off.
    public bool IsSwitchedOff(Vector3 position)
    {
        return overrideTimer > 0f && Vector2.Distance(position, transform.position) < overrideRange;
    }

    // Shows the ability's ring picture and its HUD line.
    void ShowAbility()
    {
        if (characterName == "Kai") return;

        if (overrideTimer > 0f)
        {
            abilityEffect.gameObject.SetActive(true);
            abilityEffect.transform.position = transform.position + new Vector3(0f, 0.7f, 0f);
            float grow = Mathf.Clamp01((overrideTime - overrideTimer) / 0.3f);
            abilityEffect.transform.localScale = Vector3.one * overrideRange * grow;
            abilityEffect.color = new Color(0.14f, 0.86f, 0.91f, 0.55f + 0.2f * Mathf.Sin(Time.time * 10f));
        }
        else if (effectTimer > 0f)
        {
            abilityEffect.gameObject.SetActive(true);
            abilityEffect.transform.position = transform.position + new Vector3(1.2f, 0.7f, 0f);
            float grow = 1f - effectTimer / 0.35f;
            abilityEffect.transform.localScale = Vector3.one * strikeRange * (0.3f + grow);
            abilityEffect.color = new Color(1f, 0.54f, 0.3f, 1f - grow);
        }
        else abilityEffect.gameObject.SetActive(false);

        string ability = characterName == "Cipher" ? "SYSTEM OVERRIDE" : "POWER STRIKE";
        if (overrideTimer > 0f) abilityText.text = ability + " ON  " + Mathf.CeilToInt(overrideTimer) + "s";
        else if (abilityRecharge > 0f) abilityText.text = ability + " RECHARGING  " + Mathf.CeilToInt(abilityRecharge) + "s";
        else abilityText.text = ability + " READY  [W]";
    }

    // Moves each nearby coin a little closer to the player every frame.
    void PullCoins()
    {
        Vector3 chest = transform.position + new Vector3(0f, 0.6f, 0f);
        foreach (GameObject coin in GameObject.FindGameObjectsWithTag("Coin"))
        {
            if (Vector2.Distance(coin.transform.position, chest) < magnetRange)
                coin.transform.position = Vector3.MoveTowards(coin.transform.position, chest, 15f * Time.deltaTime);
        }
    }

    // Called when the player touches a trigger. The tag says what it is.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin")) { Destroy(other.gameObject); GameManager.instance.AddCoin(); }
        if (other.CompareTag("DataShard")) { Destroy(other.gameObject); GameManager.instance.CollectDataShard(); }
        if (other.CompareTag("Bullet")) { Destroy(other.gameObject); TakeDamage(); }
        if (other.CompareTag("Enemy") && IsSwitchedOff(other.transform.position)) return;
        if (other.CompareTag("Enemy") || other.CompareTag("Obstacle")) TakeDamage();

        if (other.gameObject.layer == LayerMask.NameToLayer("Water")) { inWater = true; rb.gravityScale = waterGravity; }
    }

    // Stops swimming when the player leaves the water.
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Water")) { inWater = false; rb.gravityScale = normalGravity; }
    }

    // A bodyguard's punch. It does not use the health bar: each bodyguard counts his own punches.
    // Returns false if the Shield blocked the punch.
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

        if (shieldActive) { GameManager.instance.PlaySound(shieldSound); return; }

        playerHealth -= 1;
        GameManager.instance.PlaySound(hurtSound);
        if (playerHealth <= 0) GameManager.instance.GameOver("Out of health!");
    }

    // Picks the pictures for what the player is doing and flips through them like a flip book.
    void Animate()
    {
        Sprite[] frames = runFrames;
        if (punchTimer > 0f) frames = punchFrames;
        else if (sliding) frames = slideFrames;
        else if (inWater) frames = jumpFrames;
        else if (!onGround && rb.linearVelocity.y > 0) frames = jumpFrames;
        else if (!onGround) frames = fallFrames;

        animationTimer += Time.deltaTime;
        int frame = (int)(animationTimer * 12f) % frames.Length;
        picture.sprite = frames[frame];

        if (frames == runFrames && onGround && frame != lastFrame && (frame == 0 || frame == 4) && footstepSounds.Length > 0)
            GameManager.instance.PlaySound(footstepSounds[Random.Range(0, footstepSounds.Length)]);
        lastFrame = frame;

        if (redFlashTimer > 0f) picture.color = new Color(1f, 0.4f, 0.4f);
        else picture.color = Color.white;
    }
}
