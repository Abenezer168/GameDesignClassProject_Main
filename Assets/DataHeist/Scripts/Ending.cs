using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The ending after Level 3: captions over the city skyline while night turns into dawn,
// a small celebration, the ending text and the credits. Escape, Enter, Space or a click skips it.
public class Ending : MonoBehaviour
{
    [Header("Pictures")]
    public Image[] skyline;
    public Image dawnGlow;
    public Image blackScreen;
    public RectTransform[] fireworks;

    [Header("Text")]
    public Text caption;
    public Text newsBanner;
    public RectTransform credits;
    public Text skipHint;

    [Header("Captions: each one starts at its time (seconds)")]
    public float[] captionTimes = { 1f, 6f, 11f, 16f, 21f, 28f };
    [TextArea] public string[] captions = {
        "THE HALCYON NETWORK GOES DARK.",
        "ACROSS SECTOR 7, EVERY SCREEN CHANGES ITS MESSAGE.",
        "FOR THE FIRST TIME IN YEARS, THE SUN RISES OVER A FREE CITY.",
        "THE STREETS FILL WITH PEOPLE CELEBRATING.",
        "THE NETWORK HAS BEEN RESTORED. THE CORPORATION'S CONTROL HAS ENDED.\nBECAUSE OF YOUR COURAGE, THE CITY IS FREE ONCE AGAIN.",
        "MISSION COMPLETE - THE DATA HEIST",
    };
    public string[] headlines = { "BREAKING: HALCYON NETWORK OFFLINE", "CITY SCREENS: SECTOR 7 IS FREE", "", "", "", "" };

    public float creditsStart = 33f;
    public float creditsSpeed = 60f;
    public float endTime = 52f;

    Color night = new Color(0.75f, 0.7f, 0.95f);
    Color dawn = new Color(1f, 0.82f, 0.75f);
    float time;

    // Plays the ending: fades, sunrise, captions, fireworks and credits. Any skip key returns to the menu.
    void Update()
    {
        time += Time.deltaTime;

        Keyboard key = Keyboard.current;
        bool skip = key != null && (key.escapeKey.wasPressedThisFrame || key.enterKey.wasPressedThisFrame || key.spaceKey.wasPressedThisFrame);
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            skip = true;
        }
        if (skip || time >= endTime)
        {
            SceneManager.LoadScene("MainMenu");
            return;
        }

        float black = Mathf.Max(1f - time, (time - (endTime - 2f)) / 2f);
        blackScreen.color = new Color(0f, 0f, 0f, Mathf.Clamp01(black));

        float sunrise = Mathf.Clamp01((time - 11f) / 7f);
        foreach (Image picture in skyline)
        {
            picture.color = Color.Lerp(night, dawn, sunrise);
        }
        dawnGlow.color = new Color(1f, 0.55f, 0.3f, 0.45f * sunrise);

        int current = -1;
        for (int i = 0; i < captionTimes.Length; i++)
        {
            if (time >= captionTimes[i])
            {
                current = i;
            }
        }
        if (current >= 0 && time < creditsStart)
        {
            caption.text = captions[current];
            newsBanner.text = headlines[current];
            float fade = Mathf.Clamp01((time - captionTimes[current]) / 0.5f);
            caption.color = new Color(1f, 1f, 1f, fade);
            newsBanner.color = new Color(1f, 0.22f, 0.6f, fade);
        }
        else
        {
            caption.text = "";
            newsBanner.text = "";
        }

        // The last caption is bigger.
        if (current == captions.Length - 1)
        {
            caption.fontSize = 30;
        }
        else
        {
            caption.fontSize = 18;
        }

        for (int i = 0; i < fireworks.Length; i++)
        {
            float t = (time - 16f - i * 0.7f) % 2.8f;
            bool show = time > 16f + i * 0.7f && time < 30f && t < 1.2f;
            fireworks[i].gameObject.SetActive(show);
            if (show)
            {
                fireworks[i].localScale = Vector3.one * (0.3f + t);
                Image burst = fireworks[i].GetComponent<Image>();
                Color c = burst.color;
                c.a = 1f - t / 1.2f;
                burst.color = c;
            }
        }

        if (time > creditsStart)
        {
            credits.anchoredPosition += new Vector2(0f, creditsSpeed * Time.deltaTime);
        }

        skipHint.color = new Color(1f, 1f, 1f, 0.35f + 0.25f * Mathf.Sin(time * 3f));
    }
}
