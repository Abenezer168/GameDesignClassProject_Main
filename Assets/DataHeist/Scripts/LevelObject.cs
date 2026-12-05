using UnityEngine;

// The kinds of level object (a drop-down called "Object Type" in the Inspector).
public enum LevelObjectType { HealthCoin, Checkpoint, Keycard, VaultDoor }

// Small objects placed in the levels.
//   HealthCoin - a red coin that gives back health (only on the main health bar, never the Shop bar)
//   Checkpoint - once the player runs past it, Retry starts the run here (before the final boss)
//   Keycard    - dropped by the Head of Security. Touching it picks it up.
//   VaultDoor  - a solid door in front of the Data Shard. It opens once the player has the keycard.
public class LevelObject : MonoBehaviour
{
    public LevelObjectType objectType;

    [Header("Health coin")]
    public int healAmount = 2;
    public AudioClip healSound;

    [Header("Keycard")]
    public AudioClip pickupSound;

    [Header("Vault door")]
    public Sprite openPicture;
    public AudioClip openSound;

    bool isOpen;

    // The checkpoint and the vault door check every frame.
    void Update()
    {
        if (objectType == LevelObjectType.Checkpoint)
        {
            CheckpointUpdate();
        }
        if (objectType == LevelObjectType.VaultDoor)
        {
            VaultDoorUpdate();
        }
    }

    // Saves the checkpoint the first time the player passes it.
    void CheckpointUpdate()
    {
        if (GameManager.instance.player.transform.position.x >= transform.position.x)
        {
            GameManager.instance.SaveCheckpoint(transform.position.x);
            enabled = false;
        }
    }

    // Opens the door once the player has the keycard.
    void VaultDoorUpdate()
    {
        if (isOpen || !GameManager.instance.hasKeycard)
        {
            return;
        }

        isOpen = true;
        GetComponent<SpriteRenderer>().sprite = openPicture;
        GetComponent<BoxCollider2D>().enabled = false;
        GameManager.instance.PlaySound(openSound);
        GameManager.instance.ShowNotice("VAULT UNLOCKED", new Color(1f, 0.85f, 0.2f));
    }

    // Health coins and the keycard are picked up when the player touches them.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (objectType == LevelObjectType.HealthCoin)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            int fullHealth = player.maxHealth * player.healthBars;
            if (player.playerHealth < fullHealth)
            {
                player.playerHealth = Mathf.Min(player.playerHealth + healAmount, fullHealth);
            }
            GameManager.instance.PlaySound(healSound);
            Destroy(gameObject);
        }

        if (objectType == LevelObjectType.Keycard)
        {
            GameManager.instance.hasKeycard = true;
            GameManager.instance.PlaySound(pickupSound);
            GameManager.instance.ShowNotice("KEYCARD ACQUIRED", new Color(1f, 0.85f, 0.2f));
            Destroy(gameObject);
        }
    }
}
