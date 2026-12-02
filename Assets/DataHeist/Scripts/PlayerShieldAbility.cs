using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The Shield bought in the Shop. Press E during a run: a force field covers Kai for 5 seconds
// and blocks every hit. After that it needs 15 seconds to recharge before E works again.
// The text under the health bar shows the seconds left, the recharge, or "READY".
public class PlayerShieldAbility : MonoBehaviour
{
    public PlayerController player;
    public GameObject shield;             // the bubble picture that covers Kai
    public Text shieldTimerText;          // "SHIELD 4s" on the HUD

    public float shieldTime = 5f;         // seconds the shield stays on
    public float cooldownTime = 15f;      // seconds before it can be used again

    public AudioClip shieldOnSound, shieldOffSound;

    float timer;                          // seconds of shield left
    float cooldown;                       // seconds of recharge left

    void Start()
    {
        shield.SetActive(false);
        // No Shield bought: hide the text, this script has nothing to do.
        shieldTimerText.gameObject.SetActive(player.hasShield);
    }

    void Update()
    {
        if (!player.hasShield) return;

        // Recharge
        if (cooldown > 0f) cooldown -= Time.deltaTime;

        // E: switch the shield on (only when it is off and recharged).
        bool pressedE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        if (pressedE && !shield.activeSelf && cooldown <= 0f && !GameManager.instance.isGameOver)
        {
            shield.SetActive(true);
            timer = shieldTime;
            player.shieldActive = true;
            GameManager.instance.PlaySound(shieldOnSound);
        }

        // Shield is on: count down, then switch it off and start the recharge.
        if (shield.activeSelf)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                shield.SetActive(false);
                player.shieldActive = false;
                cooldown = cooldownTime;
                GameManager.instance.PlaySound(shieldOffSound);
            }
        }

        UpdateText();
    }

    // LateUpdate runs after Kai has moved, so the bubble stays exactly on him.
    void LateUpdate()
    {
        if (!shield.activeSelf) return;
        shield.transform.position = player.transform.position + new Vector3(0f, 0.75f, 0f);

        // Blink during the last 1.5 seconds, so the player knows it is about to end.
        bool blink = timer < 1.5f && (int)(Time.time * 10f) % 2 == 0;
        shield.GetComponent<SpriteRenderer>().enabled = !blink;
    }

    void UpdateText()
    {
        if (shield.activeSelf)
        {
            shieldTimerText.text = "SHIELD ON  " + Mathf.CeilToInt(timer) + "s";
            shieldTimerText.color = new Color(0.55f, 1f, 1f);          // light blue
        }
        else if (cooldown > 0f)
        {
            shieldTimerText.text = "SHIELD RECHARGING  " + Mathf.CeilToInt(cooldown) + "s";
            shieldTimerText.color = new Color(0.6f, 0.6f, 0.7f);       // grey
        }
        else
        {
            shieldTimerText.text = "SHIELD READY  [E]";
            shieldTimerText.color = new Color(0.55f, 1f, 1f);
        }
    }
}
