// UnityEngine gives us Unity's basic types (MonoBehaviour, Vector3, Mathf, Time, GameObject...).
using UnityEngine;

// An "enum" is a short list of named choices. EnemyType lists the two kinds of enemy.
// In the Inspector it shows as a drop-down menu called "Enemy Type".
public enum EnemyType { ScoutDrone, Guard }

// EnemyController moves an enemy and makes it shoot bullets at the player.
// Every scout drone and guard in Level 1 has this component; "enemyType" decides which kind it is.
// (Touching an enemy, or being hit by a bullet, is handled by PlayerController, using the tags "Enemy" and "Bullet".)
public class EnemyController : MonoBehaviour
{
    // Which kind of enemy this is: ScoutDrone or Guard. Chosen in the Inspector.
    public EnemyType enemyType;

    // The bullet to copy each time the enemy shoots. It is the "Bolt" prefab from Assets/DataHeist/Prefabs.
    public GameObject bulletPrefab;

    // An empty child object marking where bullets appear (at the player's chest height).
    public Transform firePoint;

    // Seconds between shots. Drones use 2.5, guards 2 (set on each object in the Inspector).
    public float shootInterval = 1.45f;

    // The sound played for each shot.
    public AudioClip shootSound;

    // Where the enemy was when the level started. Movement is measured from this point.
    // No "public": these are only used inside this script and don't show in the Inspector.
    Vector3 startPosition;

    // Counts down to the next shot. Starts at 0, so the first shot comes as soon as the player is in range.
    float shootTimer;

    // Start() is called by Unity once, when the level starts.
    void Start()
    {
        // Remember the starting position. "transform" is this object's position, rotation and size.
        startPosition = transform.position;
    }

    // Update() is called by Unity once every frame.
    void Update()
    {
        // ---------- Move ----------
        // Mathf.Sin gives a number that moves smoothly between -1 and 1 as time passes, which makes a gentle
        // back-and-forth motion. A scout drone moves left and right by up to 1 unit (the x part)
        // and up and down by up to 0.15 units (the y part), around its starting position.
        if (enemyType == EnemyType.ScoutDrone) transform.position = startPosition + new Vector3(Mathf.Sin(Time.time * 2f), Mathf.Sin(Time.time * 3f) * 0.15f, 0f);
        // (a Guard does not move, so there is no line for it)

        // ---------- Shoot ----------
        // How far the player is in front of the enemy, from left to right. Positive = the player is to the left,
        // still coming towards the enemy. GameManager.instance.player is the player, found through the GameManager.
        float distance = transform.position.x - GameManager.instance.player.transform.position.x;
        // Only shoot while the player is between 6 and 15 units in front, and the run is not over.
        // "||" means "or". "return" stops Update here for this frame.
        if (distance < 6f || distance > 15f || GameManager.instance.isGameOver) return;
        // Count the timer down by the time since the last frame (Time.deltaTime, about 1/60 of a second).
        shootTimer -= Time.deltaTime;
        // Not yet time to shoot: stop here for this frame.
        if (shootTimer > 0f) return;
        // Time to shoot: Instantiate makes a copy of the bullet prefab at the fire point.
        // Quaternion.identity means "no rotation".
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        // Give the bullet's physics body a speed of 7.5 units per second to the left (negative x = left).
        bullet.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-7.5f, 0f);
        // Delete the bullet after 4 seconds, so missed bullets don't pile up.
        Destroy(bullet, 4f);
        // Play the shot sound (through the GameManager).
        GameManager.instance.PlaySound(shootSound);
        // Start the timer again, so the next shot comes after shootInterval seconds.
        shootTimer = shootInterval;
    }
}
