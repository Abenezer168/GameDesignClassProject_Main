using UnityEngine;

public enum LevelObjectType { HealthCoin, Checkpoint, Keycard, VaultDoor }

// Controls health coins, checkpoints, the keycard, and the vault door.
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

    // Saves the checkpoint when the player passes it.
    void CheckpointUpdate()
    {
        if (GameManager.instance.player.transform.position.x >= transform.position.x)
        {
            GameManager.instance.SaveCheckpoint(transform.position.x);
            enabled = false;
        }
    }

    // Opens the vault when the player has the keycard.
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

    // Collects health coins and the keycard.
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
