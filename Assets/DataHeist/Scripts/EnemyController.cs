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
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootInterval = 1.45f;
    public AudioClip shootSound;

    Vector3 startPosition;
    float shootTimer;
    SpriteRenderer picture;

    // Remembers the start position.
    void Start()
    {
        startPosition = transform.position;
        picture = GetComponent<SpriteRenderer>();
        shootTimer = 0.5f;
    }

    // Moves the enemy and shoots at the player when they are in range.
    void Update()
    {
        float playerX = GameManager.instance.player.transform.position.x;
        float distance = transform.position.x - playerX;

        if (enemyType == EnemyType.ScoutDrone)
            transform.position = startPosition + new Vector3(Mathf.Sin(Time.time * 2f), Mathf.Sin(Time.time * 3f) * 0.15f, 0f);

        if (GameManager.instance.player.IsSwitchedOff(transform.position))
        {
            picture.color = new Color(0.3f, 0.8f, 0.9f, 0.6f);
            shootTimer = Mathf.Max(shootTimer, 0.5f);
            return;
        }

        float nearest = 6f;
        float farthest = 13f;
        if (enemyType == EnemyType.Bomber || enemyType == EnemyType.Turret) { nearest = 0f; farthest = 12f; }
        if (distance < nearest || distance > farthest || GameManager.instance.isGameOver) { picture.color = Color.white; return; }

        bool aboutToShoot = shootTimer < 0.4f && (int)(Time.time * 12f) % 2 == 0;
        picture.color = aboutToShoot ? new Color(1f, 0.35f, 0.35f) : Color.white;

        shootTimer -= Time.deltaTime;
        if (shootTimer > 0f) return;
        shootTimer = shootInterval;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        GameManager.instance.PlaySound(shootSound);

        Vector2 velocity = new Vector2(-7.5f, 0f);
        float lifetime = 4f;
        if (enemyType == EnemyType.Bomber) { velocity = new Vector2(0f, -6f); lifetime = 0.32f; }
        if (enemyType == EnemyType.Turret) { velocity = new Vector2(0f, -9f); lifetime = 0.23f; bullet.transform.Rotate(0f, 0f, 90f); }

        bullet.GetComponent<Rigidbody2D>().linearVelocity = velocity;
        Destroy(bullet, lifetime);
    }
}
