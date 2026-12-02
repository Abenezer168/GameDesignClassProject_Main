using UnityEngine;

// The kinds of enemy (a drop-down called "Enemy Type" in the Inspector).
public enum EnemyType { ScoutDrone, Guard, Bomber, Turret }

// Moves an enemy and makes it shoot at the player.
//   ScoutDrone - floats around and shoots left
//   Guard      - stands still and shoots left
//   Bomber     - hovers still and drops bombs straight down
//   Turret     - hangs from the ceiling and shoots straight down (the shots stop above the floor: slide under them)
public class EnemyController : MonoBehaviour
{
    public EnemyType enemyType;
    public GameObject bulletPrefab;       // Bolt (or Bomb for the bomber)
    public Transform firePoint;           // where bullets appear
    public float shootInterval = 1.45f;   // seconds between shots
    public AudioClip shootSound;          // played for each shot

    Vector3 startPosition;
    float shootTimer;
    SpriteRenderer picture;

    void Start()
    {
        startPosition = transform.position;
        picture = GetComponent<SpriteRenderer>();
        shootTimer = 0.5f;                // the first shot also gets its red warning flash
    }

    void Update()
    {
        // Where the player is, and how far the player is in front of this enemy.
        float playerX = GameManager.instance.player.transform.position.x;
        float distance = transform.position.x - playerX;

        // ---------- Move ----------
        // A scout drone floats left/right (1 unit) and up/down (0.15 units). Mathf.Sin goes smoothly from -1 to 1.
        if (enemyType == EnemyType.ScoutDrone)
            transform.position = startPosition + new Vector3(Mathf.Sin(Time.time * 2f), Mathf.Sin(Time.time * 3f) * 0.15f, 0f);
        // GUNNER (Guard): no move line, so the gunner stands still. The bomber also stays in place.

        // Switched off by Cipher's System Override: no shooting, shown in dim cyan.
        if (GameManager.instance.player.IsSwitchedOff(transform.position))
        {
            picture.color = new Color(0.3f, 0.8f, 0.9f, 0.6f);
            shootTimer = Mathf.Max(shootTimer, 0.5f);   // a warning flash again before the next shot
            return;
        }

        // ---------- Shoot ----------
        // GUNNER (Guard): everything below is the gunner's shooting code. It is the "normal" shooter,
        // so it uses these shared lines with no extra gunner-only code.
        // Shoot while the player is 6 to 13 units in front (on screen). The bomber: 0 to 12.
        float nearest = 6f;
        float farthest = 13f;
        if (enemyType == EnemyType.Bomber || enemyType == EnemyType.Turret) { nearest = 0f; farthest = 12f; }
        if (distance < nearest || distance > farthest || GameManager.instance.isGameOver) { picture.color = Color.white; return; }

        // Warning: flash red for the last 0.4 seconds before each shot, so the player can react.
        bool aboutToShoot = shootTimer < 0.4f && (int)(Time.time * 12f) % 2 == 0;
        picture.color = aboutToShoot ? new Color(1f, 0.35f, 0.35f) : Color.white;

        // Wait for the timer (the gunner's Shoot Interval is 2 seconds in the Inspector).
        shootTimer -= Time.deltaTime;
        if (shootTimer > 0f) return;
        shootTimer = shootInterval;

        // Make a copy of the bullet at the fire point (for the gunner: a Bolt at chest height).
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        GameManager.instance.PlaySound(shootSound);

        // Normal bullets (gunner and scout drone) fly straight left. Bombs fall straight down and vanish at the roof.
        Vector2 velocity = new Vector2(-7.5f, 0f);
        float lifetime = 4f;
        if (enemyType == EnemyType.Bomber) { velocity = new Vector2(0f, -6f); lifetime = 0.32f; }
        if (enemyType == EnemyType.Turret) { velocity = new Vector2(0f, -9f); lifetime = 0.23f; bullet.transform.Rotate(0f, 0f, 90f); }

        bullet.GetComponent<Rigidbody2D>().linearVelocity = velocity;
        Destroy(bullet, lifetime);        // remove it later so missed bullets don't pile up
    }
}
