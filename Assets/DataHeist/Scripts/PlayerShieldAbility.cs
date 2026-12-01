using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerShieldAbility : MonoBehaviour
{
    public GameObject shield;
    public TextMeshProUGUI shieldTimerText;

    public float shieldTime = 5;
    public float cooldownTime = 15;

    float timer = 0;
    float cooldown = 0;

    private Transform player;
    private PlayerController playerController;

    void Start()
    {
        shield.SetActive(false);
        shieldTimerText.gameObject.SetActive(false);

        GameObject found = GameObject.Find("Player");

        if (found != null)
        {
            player = found.transform;
            playerController = found.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        // Cooldown timer
        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
        }

        // Press E to use shield
        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (SaveManager.HasShield())
                {
                    if (cooldown <= 0)
                    {
                        if (shield.activeSelf == false)
                        {
                            shield.SetActive(true);
                            timer = shieldTime;
                            shieldTimerText.gameObject.SetActive(true);
                            shieldTimerText.text = "Shield: " + Mathf.CeilToInt(timer) + "s";
                            playerController.shieldActive = true;
                        }
                    }
                }
            }
        }

        // Shield timer
        if (shield.activeSelf)
        {
            timer -= Time.deltaTime;
            shieldTimerText.text = "Shield: " + Mathf.CeilToInt(timer) + "s";

            if (timer <= 0)
            {
                shield.SetActive(false);
                playerController.shieldActive = false;
                cooldown = cooldownTime;
                shieldTimerText.gameObject.SetActive(false);
            }
        }
    }

    void LateUpdate()
    {
        if (player != null)
        {
            shield.transform.position = player.position + new Vector3(0, 0.75f, 0);
        }
    }
}