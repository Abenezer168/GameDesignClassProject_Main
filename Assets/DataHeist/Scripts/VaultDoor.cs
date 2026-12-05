using UnityEngine;

// The vault door in front of the Data Shard (Level 2). It is solid, so the player can't get past
// without the keycard. Then it opens by itself.
public class VaultDoor : MonoBehaviour
{
    public Sprite openPicture;            // the picture of the open door
    public AudioClip openSound;

    bool isOpen;

    // Opens the door once the player has the keycard.
    void Update()
    {
        if (isOpen || !GameManager.instance.hasKeycard) return;

        isOpen = true;
        GetComponent<SpriteRenderer>().sprite = openPicture;
        GetComponent<BoxCollider2D>().enabled = false;
        GameManager.instance.PlaySound(openSound);
        GameManager.instance.ShowNotice("VAULT UNLOCKED", new Color(1f, 0.85f, 0.2f));
    }
}
