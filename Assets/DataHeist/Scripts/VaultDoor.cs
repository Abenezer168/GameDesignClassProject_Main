using UnityEngine;

// The vault door in front of the Data Shard (Level 2). It is solid, so Kai can't get past
// until he has the keycard. Then it opens by itself.
public class VaultDoor : MonoBehaviour
{
    public Sprite openPicture;            // the picture of the open door
    public AudioClip openSound;

    bool isOpen;

    void Update()
    {
        if (isOpen || !GameManager.instance.hasKeycard) return;

        isOpen = true;
        GetComponent<SpriteRenderer>().sprite = openPicture;
        GetComponent<BoxCollider2D>().enabled = false;   // the way is clear
        GameManager.instance.PlaySound(openSound);
        GameManager.instance.ShowNotice("VAULT UNLOCKED", new Color(1f, 0.85f, 0.2f));
    }
}
