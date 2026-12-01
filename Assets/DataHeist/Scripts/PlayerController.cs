// UnityEngine gives us Unity's basic types (MonoBehaviour, Rigidbody2D, Vector2, Physics2D, Time...).
using UnityEngine;
// UnityEngine.InputSystem lets us read the keyboard and the mouse.
using UnityEngine.InputSystem;

// PlayerController is everything the player (Kai) does: run, jump, double jump, slide, attack,
// collect coins and the Data Shard, and get hurt. It sits on the "Player" object in the Level1 scene.
// ": MonoBehaviour" makes it a Unity component, so Unity calls Start(), Update(), FixedUpdate() and
// OnTriggerEnter2D() on it automatically.
public class PlayerController : MonoBehaviour
{
    public bool shieldActive = false; //Annex code
    public GameObject lowHealthText;
    // [Header("...")] only adds a bold title above the next fields in the Inspector, to keep them organised.
    // "public" fields appear in the Inspector, where their numbers can be changed without touching the code.
    [Header("Running and jumping")]
    // Running speed to the right, in Unity units per second. "float" is a number with decimals ("f" marks it).
    public float moveSpeed = 7.5f;
    // The upward speed given by a normal jump. Bigger = higher jump.
    public float jumpForce = 15.5f;
    // The upward speed given by the double jump.
    public float doubleJumpForce = 14f;
    // How many coins must be collected in a run before the double jump works. "int" is a whole number.
    public int coinsForDoubleJump = 30;
    // true once enough coins are collected. "bool" is true or false. It is worked out again every frame.
    public bool canDoubleJump;
    // How long one slide lasts, in seconds.
    public float slideTime = 0.6f;

    [Header("Attack")]
    // How far in front of the player the attack reaches, in units.
    public float attackRange = 1.8f;
    // How long one attack lasts, in seconds. During this time enemies in front are destroyed.
    public float attackTime = 0.25f;

    [Header("Health")]
    // How much health one health bar holds.
    public int maxHealth = 3;
    // How many health bars the player has this run: 1, or 2 if an extra bar was bought in the Shop.
    public int healthBars = 1;
    // The player's health right now. The GameManager reads it to draw the health bars.
    public int playerHealth;
    // After a hit, the player can't be hurt again for this many seconds.
    public float safeTime = 1.25f;

    [Header("Ground check")]
    // An empty child object at the player's feet, used to check for ground.
    public Transform groundCheck;
    // Which layers count as ground (the rooftops are on the "Ground" layer).
    public LayerMask groundLayer;
    // Which layers the player can't stand up inside after a slide (ground and obstacles such as barriers).
    public LayerMask ceilingLayers;

    [Header("Pictures and sounds")]
    // Lists of pictures for each animation ("Sprite[]" means a list of sprites): running, jumping up,
    // falling, sliding and attacking.
    public Sprite[] runFrames, jumpFrames, fallFrames, slideFrames, attackFrames;
    // The sound effects for jumping, double jumping, sliding, attacking, destroying an enemy and getting hurt.
    public AudioClip jumpSound, doubleJumpSound, slideSound, attackSound, enemyDestroyedSound, hurtSound;

    // The fields below have no "public", so they are only used inside this script and don't show in the Inspector.
    // The player's physics body (it makes the player fall, land and move).
    Rigidbody2D rb;
    // The player's hit box (its size changes when sliding).
    BoxCollider2D box;
    // The part that draws the player's picture.
    SpriteRenderer picture;
    // The hit box size when standing, remembered so it can be put back after a slide.
    Vector2 standSize;
    // What the player is doing right now: standing on a roof, has used the double jump, is sliding.
    bool onGround, usedDoubleJump, sliding;
    // Timers in seconds: time in the air, time left of the slide, of the attack, of the safe time after a hit,
    // and a timer for the animation.
    float airTimer, slideTimer, attackTimer, hurtTimer, animationTimer;

    // Start() is called by Unity once, when the level starts.
    void Start()
    {
        // GetComponent finds another component on this same GameObject. Find the physics body.
        rb = GetComponent<Rigidbody2D>();
        // Find the hit box.
        box = GetComponent<BoxCollider2D>();
        // Find the picture.
        picture = GetComponent<SpriteRenderer>();
        // Remember how big the hit box is when standing.
        standSize = box.size;
        // Every run has 1 health bar, plus 1 if an extra bar was bought in the Shop.
        healthBars = 1 + SaveManager.GetExtraHealthBars();
        // Start with every bar full: 3 health per bar (3 or 6 in total).
        playerHealth = maxHealth * healthBars;
    }

    // Update() is called by Unity once every frame (about 60 times a second).
    void Update()
    {
        if (playerHealth == 1)//annex code
        {
         lowHealthText.SetActive(true);
        }
         else
        {
         lowHealthText.SetActive(false);
        }
        // If the run is over, switch off the player's physics (so it freezes) and stop here.
        // "return" leaves the function straight away.
        if (GameManager.instance.isGameOver) { rb.simulated = false; return; }

        // ---------- Timers ----------
        // Is the player standing on a roof? Physics2D.OverlapBox checks if any ground is in a small box at
        // the feet, and "&& rb.linearVelocity.y <= 0.1f" makes sure we are not moving upward (just jumped).
        // "&&" means "and".
        onGround = Physics2D.OverlapBox(groundCheck.position, new Vector2(0.5f, 0.1f), 0f, groundLayer) && rb.linearVelocity.y <= 0.1f;
        // On the ground: reset the air timer, and give the double jump back.
        if (onGround) { airTimer = 0f; usedDoubleJump = false; }
        // Time.deltaTime is the time since the last frame (about 1/60 of a second).
        // Add it to the air timer ("+=" means "add to").
        airTimer += Time.deltaTime;
        // Count the slide timer down ("-=" means "subtract from").
        slideTimer -= Time.deltaTime;
        // Count the attack timer down.
        attackTimer -= Time.deltaTime;
        // Count the safe time after a hit down.
        hurtTimer -= Time.deltaTime;
        // The double jump is unlocked when the coins collected this run are at least 30 (">=" means "at least").
        canDoubleJump = GameManager.instance.coinCount >= coinsForDoubleJump;

        // ---------- Keys ----------
        // The keyboard. "Keyboard.current" can be null (missing) if there is no keyboard, so we check for that.
        Keyboard key = Keyboard.current;
        // Space or Up Arrow pressed this frame: jump. "||" means "or". "wasPressedThisFrame" is true only on the
        // frame the key goes down, so holding the key doesn't jump again and again.
        if (key != null && (key.spaceKey.wasPressedThisFrame || key.upArrowKey.wasPressedThisFrame)) Jump();
        // S or Down Arrow pressed this frame: slide.
        if (key != null && (key.sKey.wasPressedThisFrame || key.downArrowKey.wasPressedThisFrame)) StartSlide();
        // J pressed this frame: attack.
        if (key != null && key.jKey.wasPressedThisFrame) StartAttack();
        // Left mouse button clicked this frame: attack.
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) StartAttack();

        // ---------- Every frame ----------
        // If sliding, the slide time is over and there is room above the head: stand up.
        if (sliding && slideTimer <= 0f && CanStandUp()) StopSlide();
        // While an attack is going on, destroy any enemy in front.
        if (attackTimer > 0f) HitEnemies();
        // If the player fell below y = -9 (into a gap between the roofs): no health left, end the run.
        if (transform.position.y < -9f) { playerHealth = 0; GameManager.instance.GameOver("You fell!"); }
        // Show the right picture for what the player is doing.
        Animate();
    }

    // FixedUpdate() is called by Unity at every physics step (a fixed number of times per second).
    // Physics changes, like setting a speed, belong here.
    void FixedUpdate()
    {
        // While the run is not over ("!" means "not"): set the sideways speed to moveSpeed, so the player always
        // runs to the right, and keep the up/down speed (rb.linearVelocity.y) as it is, so gravity still works.
        if (!GameManager.instance.isGameOver) rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
    }

    // Called when Space or Up Arrow is pressed.
    void Jump()
    {
        // If sliding under something (no room to stand up), the player can't jump: stop here.
        if (sliding && !CanStandUp()) return;
        // Stand up first (does nothing if not sliding).
        StopSlide();
        // On the ground, or less than 0.1 seconds after running off an edge (this small extra time is often
        // called "coyote time" and makes jumping at edges fairer).
        if (airTimer < 0.1f)
        {
            // Give the player an upward speed of jumpForce, while keeping the running speed.
            rb.linearVelocity = new Vector2(moveSpeed, jumpForce);
            // Set the air timer high so this "ground jump" can't happen again in the air.
            airTimer = 1f;
            // Play the jump sound.
            GameManager.instance.PlaySound(jumpSound);
        }
        // Otherwise we are in the air: double jump, but only if it is unlocked and not used yet.
        else if (canDoubleJump && !usedDoubleJump)
        {
            // Give the player an upward speed again, for a second jump in the air.
            rb.linearVelocity = new Vector2(moveSpeed, doubleJumpForce);
            // Remember that the double jump is used; it comes back when the player lands.
            usedDoubleJump = true;
            // Play the double jump sound.
            GameManager.instance.PlaySound(doubleJumpSound);
        }
    }

    // Called when S or Down Arrow is pressed.
    void StartSlide()
    {
        // Only slide when standing on the ground and not already sliding.
        if (!onGround || sliding) return;
        // Now sliding.
        sliding = true;
        // Start the slide timer.
        slideTimer = slideTime;
        // Make the hit box 45% as tall, so the player fits under barriers and bullets.
        box.size = new Vector2(standSize.x, standSize.y * 0.45f);
        // Move the shorter box down so it still sits on the ground.
        box.offset = new Vector2(0f, box.size.y / 2f);
        // Play the slide sound.
        GameManager.instance.PlaySound(slideSound);
    }

    // Ends the slide and makes the player stand up.
    void StopSlide()
    {
        // Not sliding any more.
        sliding = false;
        // Full-height hit box again.
        box.size = standSize;
        // Put the box back in its standing position.
        box.offset = new Vector2(0f, standSize.y / 2f);
    }

    // Is there room above the player's head to stand up? Gives back (returns) true or false.
    bool CanStandUp()
    {
        // The space above the sliding player, where the upper body would be when standing.
        Vector2 above = (Vector2)transform.position + new Vector2(0f, standSize.y * 0.75f);
        // Check that space for ground or obstacles. OverlapBox finds something if the space is blocked;
        // "!" turns that around, so this gives back true when the space is empty.
        return !Physics2D.OverlapBox(above, new Vector2(standSize.x * 0.9f, standSize.y * 0.5f), 0f, ceilingLayers);
    }

    // Called when J or the left mouse button is pressed.
    void StartAttack()
    {
        // If an attack is already going on, don't start another one.
        if (attackTimer > 0f) return;
        // Start the attack; it lasts attackTime seconds.
        attackTimer = attackTime;
        // Play the attack sound.
        GameManager.instance.PlaySound(attackSound);
    }

    // Destroys every enemy in a box in front of the player. Called every frame while attacking.
    void HitEnemies()
    {
        // The centre of the attack box: a little in front of the player, about chest high.
        Vector2 center = (Vector2)transform.position + new Vector2(0.3f + attackRange / 2f, 1f);
        // Physics2D.OverlapBoxAll gives back a list of every collider inside the box.
        // "foreach" repeats the code inside { } once for each of them ("hit" is the current one).
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(center, new Vector2(attackRange, 2f), 0f))
        {
            // Only enemies matter. If this one doesn't have the tag "Enemy", "continue" skips to the next one.
            if (!hit.CompareTag("Enemy")) continue;
            // Destroy the enemy (removes it from the game).
            Destroy(hit.gameObject);
            // Play the explosion sound.
            GameManager.instance.PlaySound(enemyDestroyedSound);
        }
    }

    // OnTriggerEnter2D() is called by Unity when the player starts touching a trigger collider.
    // "other" is the collider that was touched. Its tag tells us what it is.
    void OnTriggerEnter2D(Collider2D other)
    {
        // A coin: remove it from the level and add 1 coin.
        if (other.CompareTag("Coin")) { Destroy(other.gameObject); GameManager.instance.AddCoin(); }
        // The Data Shard: remove it from the level and tell the GameManager it was collected.
        if (other.CompareTag("DataShard")) { Destroy(other.gameObject); GameManager.instance.CollectDataShard(); }
        // A bullet: remove the bullet and lose health.
        if (other.CompareTag("Bullet")) { Destroy(other.gameObject); TakeDamage(); }
        // An enemy (drone, guard) or an obstacle (trash can, barrier): lose health.
        if (other.CompareTag("Enemy") || other.CompareTag("Obstacle")) TakeDamage();
    }

    // Removes 1 health, unless the player is still safe after the last hit.
    void TakeDamage()
    {
        if (shieldActive)
        {
            return;
        }
        // Still in the safe time after a hit, or the run is already over: do nothing.
        if (hurtTimer > 0f || GameManager.instance.isGameOver) return;
        // Lose 1 health.
        playerHealth -= 1;
        // Start the safe time, so one touch can't remove health twice.
        hurtTimer = safeTime;
        // Play the hurt sound.
        GameManager.instance.PlaySound(hurtSound);
        // No health left: end the run.
        if (playerHealth <= 0) GameManager.instance.GameOver("Out of health!");
    }

    // Picks and shows the right picture for what the player is doing, like a flip book.
    void Animate()
    {
        // Use the running pictures by default.
        Sprite[] frames = runFrames;
        // Attacking: use the attack pictures.
        if (attackTimer > 0f) frames = attackFrames;
        // Sliding: use the slide pictures.
        else if (sliding) frames = slideFrames;
        // In the air and moving up: use the jump pictures.
        else if (!onGround && rb.linearVelocity.y > 0) frames = jumpFrames;
        // In the air and moving down: use the fall pictures.
        else if (!onGround) frames = fallFrames;
        // Add the time since the last frame to the animation timer.
        animationTimer += Time.deltaTime;
        // Show 12 pictures per second. "%" (remainder) makes it start again from the first picture after the last.
        picture.sprite = frames[(int)(animationTimer * 12f) % frames.Length];
    }
}
