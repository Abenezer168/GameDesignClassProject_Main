using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The Missions page (opens from PLAY GAME on the home page).
// Shows the three missions as cards: the chosen one big in the middle, the others on the sides.
// A mission unlocks when the one before it is complete (its Data Shard is saved).
// Keys: Left/Right = change mission, Enter/Space = start, Escape = back.
public class MissionSelect : MonoBehaviour
{
    // One mission. [System.Serializable] lets the Inspector show and edit the list.
    [System.Serializable]
    public class Mission
    {
        public string title;              // "NEON ROOFTOPS"
        public string sceneName;          // "Level1"
        [TextArea] public string description;
        public int difficulty;            // 0 = easy, 1 = normal, 2 = hard
        public Sprite picture;
    }

    public Mission[] missions;
    public MainMenu mainMenu;                   // for the back button

    [Header("Middle card")]
    public Text titleText;
    public Image centerPicture;
    public Text centerNumber, centerInfo, startText;
    public GameObject centerLock;

    [Header("Side cards")]
    public GameObject leftCard, rightCard;
    public Text leftTitle, rightTitle, leftNumber, rightNumber, leftInfo, rightInfo;
    public Image leftPicture, rightPicture;
    public GameObject leftLock, rightLock;

    [Header("Bottom")]
    public Text descriptionText;
    public Text shardsText;
    public RectTransform shardsBarFill;

    int index;                            // the mission in the middle
    int openedFrame;                      // the frame the page opened (its keys wait one frame)

    // Called by PLAY GAME: always starts on Mission 1,
    // or on startScene when coming back from the character page.
    public void Open(string startScene)
    {
        openedFrame = Time.frameCount;
        index = 0;
        for (int i = 0; i < missions.Length; i++)
            if (missions[i].sceneName == startScene) index = i;
        Refresh();
    }

    // A mission unlocks when the one before it is complete.
    bool IsUnlocked(int i)
    {
        if (i == 0) return true;
        return SaveManager.HasDataShard(missions[i - 1].sceneName);
    }

    // A mission is complete when its Data Shard is saved.
    bool IsComplete(int i) { return SaveManager.HasDataShard(missions[i].sceneName); }

    // Handles the keys and makes the START tab pulse.
    void Update()
    {
        Keyboard key = Keyboard.current;
        if (key == null || Time.frameCount == openedFrame) return;   // ignore the key press that opened the page
        if (key.leftArrowKey.wasPressedThisFrame || key.aKey.wasPressedThisFrame) Previous();
        if (key.rightArrowKey.wasPressedThisFrame || key.dKey.wasPressedThisFrame) Next();
        if (key.enterKey.wasPressedThisFrame || key.spaceKey.wasPressedThisFrame) StartMission();
        if (key.escapeKey.wasPressedThisFrame) mainMenu.ShowMainButtons();

        // The START tab pulses gently on a mission you can play.
        if (IsUnlocked(index)) startText.color = Color.Lerp(Color.white, new Color(1f, 0.85f, 0.95f), (Mathf.Sin(Time.time * 4f) + 1f) / 2f);
    }

    // Arrow buttons and clicking a side card.
    public void Previous() { if (index > 0) { index--; Refresh(); } }
    public void Next() { if (index < missions.Length - 1) { index++; Refresh(); } }

    // START button: next comes the character page.
    public void StartMission()
    {
        if (!IsUnlocked(index)) return;
        mainMenu.ShowCharacters(missions[index].sceneName);
    }

    // "MISSION 02  -  HALCYON TOWER" for the character page.
    public string TitleOf(string sceneName)
    {
        for (int i = 0; i < missions.Length; i++)
            if (missions[i].sceneName == sceneName) return "MISSION " + (i + 1).ToString("00") + "  -  " + missions[i].title;
        return "";
    }

    // Puts the right mission on each card.
    void Refresh()
    {
        Mission m = missions[index];
        titleText.text = m.title;
        centerPicture.sprite = m.picture;
        centerNumber.text = "MISSION " + (index + 1).ToString("00");
        centerInfo.text = Difficulty(m.difficulty);
        centerLock.SetActive(!IsUnlocked(index));
        startText.text = IsUnlocked(index) ? (IsComplete(index) ? "REPLAY" : "START") : "LOCKED";
        startText.color = Color.white;
        centerPicture.color = IsUnlocked(index) ? Color.white : new Color(0.3f, 0.3f, 0.4f);

        descriptionText.text = IsUnlocked(index) ? m.description : "Finish MISSION " + index.ToString("00") + " to unlock this mission.";

        ShowSideCard(index - 1, leftCard, leftTitle, leftNumber, leftInfo, leftPicture, leftLock);
        ShowSideCard(index + 1, rightCard, rightTitle, rightNumber, rightInfo, rightPicture, rightLock);

        // Data Shards collected across the campaign.
        int shards = 0;
        for (int i = 0; i < missions.Length; i++) if (IsComplete(i)) shards++;
        shardsText.text = shards + " / " + missions.Length;
        shardsBarFill.localScale = new Vector3(shards / (float)missions.Length, 1f, 1f);
    }

    // Fills in a small card next to the middle one, or hides it if there is no mission there.
    void ShowSideCard(int i, GameObject card, Text title, Text number, Text info, Image picture, GameObject lockIcon)
    {
        if (i < 0 || i >= missions.Length) { card.SetActive(false); return; }
        card.SetActive(true);
        title.text = missions[i].title;
        number.text = (i + 1).ToString("00");
        info.text = Difficulty(missions[i].difficulty);
        picture.sprite = missions[i].picture;
        picture.color = IsUnlocked(i) ? new Color(0.75f, 0.75f, 0.85f) : new Color(0.25f, 0.25f, 0.35f);
        lockIcon.SetActive(!IsUnlocked(i));
    }

    // "EASY | NORMAL | HARD" with the mission's difficulty lit up (rich text colours).
    string Difficulty(int level)
    {
        string[] names = { "EASY", "NORMAL", "HARD" };
        string text = "";
        for (int i = 0; i < 3; i++)
        {
            if (i > 0) text += "<color=#6B5A8E>  |  </color>";
            if (i == level) text += "<color=#23DCE8>" + names[i] + "</color>";
            else text += "<color=#6B5A8E>" + names[i] + "</color>";
        }
        return text;
    }
}
