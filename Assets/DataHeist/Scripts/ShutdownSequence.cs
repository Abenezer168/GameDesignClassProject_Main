using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Level 3's finish: at the terminal, the three Data Shards join into the shutdown key,
// the key is uploaded (a progress bar) and the network shuts down. Then the ending plays.
// GameManager calls Play() instead of showing the Level Complete screen.
public class ShutdownSequence : MonoBehaviour
{
    public GameObject panel;              // the dark screen everything sits on
    public RectTransform[] shardIcons;    // the three shard pictures
    public RectTransform keyIcon;         // the joined shutdown key
    public Text titleText, progressText;
    public RectTransform progressFill;
    public AudioClip mergeSound, beepSound, successSound;
    public string endingScene = "Ending";

    bool playing;
    float time;                           // seconds since Play()
    float beepTimer;
    bool merged, finished;
    Vector2[] startPositions;

    // Hides the shutdown screen until it is needed.
    void Start()
    {
        panel.SetActive(false);
    }

    // Called by the GameManager when Level 3 is complete.
    public void Play()
    {
        playing = true;
        time = 0f;
        panel.SetActive(true);
        keyIcon.gameObject.SetActive(false);
        startPositions = new Vector2[shardIcons.Length];
        for (int i = 0; i < shardIcons.Length; i++) startPositions[i] = shardIcons[i].anchoredPosition;
        titleText.text = "DATA SHARDS SECURED  3 / 3";
        progressText.text = "";
        progressFill.localScale = new Vector3(0f, 1f, 1f);
    }

    // Plays the shards joining, the upload and the success message, then loads the ending.
    void Update()
    {
        if (!playing) return;
        time += Time.deltaTime;

        // 0.6 - 2 s: the three shards slide together.
        float join = Mathf.Clamp01((time - 0.6f) / 1.4f);
        for (int i = 0; i < shardIcons.Length; i++)
        {
            shardIcons[i].anchoredPosition = Vector2.Lerp(startPositions[i], Vector2.zero, join * join);
            shardIcons[i].localScale = Vector3.one * (1f - 0.3f * join);
        }

        // 2 s: they become the key.
        if (time >= 2f && !merged)
        {
            merged = true;
            foreach (RectTransform icon in shardIcons) icon.gameObject.SetActive(false);
            keyIcon.gameObject.SetActive(true);
            titleText.text = "SHUTDOWN KEY ASSEMBLED";
            GameManager.instance.PlaySound(mergeSound);
        }
        if (merged) keyIcon.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(time * 6f));   // gentle pulse

        // 2.6 - 5.6 s: upload with a progress bar and quick beeps.
        float upload = Mathf.Clamp01((time - 2.6f) / 3f);
        if (time >= 2.6f && !finished)
        {
            progressFill.localScale = new Vector3(upload, 1f, 1f);
            progressText.text = "UPLOADING SHUTDOWN KEY...  " + Mathf.RoundToInt(upload * 100f) + "%";
            beepTimer -= Time.deltaTime;
            if (beepTimer <= 0f) { beepTimer = 0.25f; GameManager.instance.PlaySound(beepSound); }
        }

        // 5.6 s: done. Save that the campaign is complete.
        if (upload >= 1f && !finished)
        {
            finished = true;
            titleText.text = "NETWORK SHUTDOWN SUCCESSFUL";
            titleText.color = new Color(0.55f, 1f, 1f);
            progressText.text = "HALCYON CONTROL: OFFLINE";
            GameManager.instance.PlaySound(successSound);
            SaveManager.SaveGameComplete();
        }

        // 8.5 s: the ending.
        if (time >= 8.5f) SceneManager.LoadScene(endingScene);
    }
}
