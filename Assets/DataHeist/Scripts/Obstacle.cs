using UnityEngine;

// The kinds of moving obstacle (a drop-down called "Obstacle Type" in the Inspector).
public enum ObstacleType { Laser, FallingBlock, GlassFloor, ElectricFloor }

// Obstacles that do something by themselves. Trash cans and barriers don't need a script.
//   Laser         - a red bar that moves up and down (Halcyon Tower and The Final Shutdown)
//   FallingBlock  - a steel block that drops in front of the player
//   GlassFloor    - a glass panel that cracks when the player lands on it and then breaks (Halcyon Tower)
//   ElectricFloor - a floor strip that goes off -> sparks (warning) -> on (hurts) (The Final Shutdown)
public class Obstacle : MonoBehaviour
{
    public ObstacleType obstacleType;

    [Header("Laser")]
    public float lowest = 0.3f;
    public float highest = 1.6f;
    public float speed = 1.8f;

    [Header("Falling block")]
    public float dropDistance = 4.5f;
    public float fallHeight = 4.5f;
    public float fallSpeed = 20f;

    [Header("Glass floor")]
    public float breakDelay = 0.4f;
    public AudioClip crackSound;
    public AudioClip breakSound;

    [Header("Electric floor")]
    public float offTime = 1.4f;
    public float warningTime = 0.7f;
    public float onTime = 1.1f;
    public float startDelay = 0f;
    public Sprite offPicture;
    public Sprite[] warningFrames;
    public Sprite[] onFrames;
    public AudioClip zapSound;

    SpriteRenderer picture;
    Vector3 startPosition;
    float timer;
    bool cracked;
    bool playerOnIt;

    // Remembers the start position. The electric floor waits for its start delay,
    // so strips next to each other are out of step.
    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
        if (obstacleType == ObstacleType.ElectricFloor)
        {
            timer = -startDelay;
        }
    }

    // Runs the right behaviour for this kind of obstacle.
    void Update()
    {
        if (obstacleType == ObstacleType.Laser)
        {
            LaserUpdate();
        }
        else if (obstacleType == ObstacleType.FallingBlock)
        {
            FallingBlockUpdate();
        }
        else if (obstacleType == ObstacleType.GlassFloor)
        {
            GlassUpdate();
        }
        else
        {
            ElectricUpdate();
        }
    }

    // Moves the laser up and down, and switches it off while Cipher's System Override is on.
    void LaserUpdate()
    {
        bool off = GameManager.instance.player.IsSwitchedOff(transform.position);
        float alpha = 1f;
        if (off)
        {
            alpha = 0.2f;
        }
        foreach (Collider2D part in GetComponentsInChildren<Collider2D>())
        {
            part.enabled = !off;
        }
        foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>())
        {
            part.color = new Color(1f, 1f, 1f, alpha);
        }

        float upDown = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        float height = Mathf.Lerp(lowest, highest, upDown);
        transform.position = new Vector3(transform.position.x, height, 0f);
    }

    // Drops the block when the player gets close.
    void FallingBlockUpdate()
    {
        float playerX = GameManager.instance.player.transform.position.x;
        float distance = transform.position.x - playerX;
        if (distance >= dropDistance)
        {
            return;
        }

        transform.DetachChildren();

        Vector3 roof = startPosition + new Vector3(0f, -fallHeight, 0f);
        transform.position = Vector3.MoveTowards(transform.position, roof, fallSpeed * Time.deltaTime);
    }

    // Breaks the glass a moment after it cracked.
    void GlassUpdate()
    {
        if (!cracked)
        {
            return;
        }
        timer += Time.deltaTime;
        if (timer < breakDelay)
        {
            return;
        }

        GameManager.instance.PlaySound(breakSound);
        Destroy(gameObject);
    }

    // Moves through off, warning and on, and hurts the player while it is on.
    void ElectricUpdate()
    {
        timer += Time.deltaTime;
        float cycle = offTime + warningTime + onTime;
        float t = ((timer % cycle) + cycle) % cycle;

        bool on = t >= offTime + warningTime;
        if (t < offTime)
        {
            picture.sprite = offPicture;
        }
        else if (!on)
        {
            picture.sprite = warningFrames[(int)(Time.time * 12f) % warningFrames.Length];
        }
        else
        {
            picture.sprite = onFrames[(int)(Time.time * 16f) % onFrames.Length];
        }

        if (on && playerOnIt && !GameManager.instance.isGameOver)
        {
            PlayerController player = GameManager.instance.player;
            int healthBefore = player.playerHealth;
            player.TakeDamage();
            if (player.playerHealth < healthBefore)
            {
                GameManager.instance.PlaySound(zapSound);
            }
        }
    }

    // The glass cracks when the player lands on it.
    void OnCollisionEnter2D(Collision2D other)
    {
        if (obstacleType != ObstacleType.GlassFloor || cracked || !other.gameObject.CompareTag("Player"))
        {
            return;
        }
        cracked = true;
        picture.color = new Color(1f, 0.6f, 0.6f);
        GameManager.instance.PlaySound(crackSound);
    }

    // The electric floor remembers when the player steps on it.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (obstacleType == ObstacleType.ElectricFloor && other.CompareTag("Player"))
        {
            playerOnIt = true;
        }
    }

    // The electric floor remembers when the player steps off it.
    void OnTriggerExit2D(Collider2D other)
    {
        if (obstacleType == ObstacleType.ElectricFloor && other.CompareTag("Player"))
        {
            playerOnIt = false;
        }
    }
}
