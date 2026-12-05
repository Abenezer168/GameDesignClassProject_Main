using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The main menu scene. It has three pages:
//   1. Home page       - PLAY GAME, SHOP, OPTIONS and EXIT
//   2. Missions page   - the three missions as cards. A mission unlocks when the one before it is complete.
//   3. Character page  - Kai, Cipher or Titan. PLAY GAME saves the character and loads the mission.
// Keys on the Missions and Character pages: Left/Right = change, Enter/Space = choose, Escape = back.
public class MainMenu : MonoBehaviour
{
    [System.Serializable]
    public class Mission
    {
        public string title;
        public string sceneName;
        [TextArea] public string description;
        public int difficulty;
        public Sprite picture;
    }

    [System.Serializable]
    public class Character
    {
        public string name;
        public string ability;
        [TextArea] public string description;
        public string unlockText;
        public Color color;
        public Sprite[] runFrames;
    }

    public Text coinsText;

    [Header("Pages")]
    public GameObject homePage;
    public GameObject missionsPage;
    public GameObject charactersPage;
    public GameObject firstButton;

    [Header("Missions page")]
    public Mission[] missions;
    public Text titleText;
    public Image centerPicture;
    public Text centerNumber;
    public Text centerInfo;
    public Text startText;
    public GameObject centerLock;
    public GameObject leftCard;
    public GameObject rightCard;
    public Text leftTitle;
    public Text rightTitle;
    public Text leftNumber;
    public Text rightNumber;
    public Text leftInfo;
    public Text rightInfo;
    public Image leftPicture;
    public Image rightPicture;
    public GameObject leftLock;
    public GameObject rightLock;
    public Text descriptionText;
    public Text shardsText;
    public RectTransform shardsBarFill;

    [Header("Character page (one card per character, in the same order)")]
    public Character[] characters;
    public Image[] cardFrames;
    public Image[] cardPictures;
    public Text[] cardNames;
    public Text[] cardAbilities;
    public GameObject[] cardLocks;
    public Text missionText;
    public Text infoTitle;
    public Text infoText;
    public Text playText;

    // Set by "Next Level" in a level, so the menu opens the character page for that mission.
    public static string nextMission = "";

    int missionIndex;
    int characterIndex;
    string chosenScene;
    int openedFrame;

    // Shows the coins and opens the right page.
    void Start()
    {
        coinsText.text = "COINS  " + SaveManager.GetTotalCoins();
        ShowMainButtons();
        if (nextMission != "")
        {
            ShowCharacters(nextMission);
            nextMission = "";
        }
    }

    // Handles the keys for the page that is open.
    void Update()
    {
        // Selects PLAY GAME again if nothing is selected, so the arrow keys always work on the home page.
        if (homePage.activeSelf && EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton);
        }

        if (missionsPage.activeSelf)
        {
            MissionsPageUpdate();
        }
        else if (charactersPage.activeSelf)
        {
            CharactersPageUpdate();
        }
    }

    // ---------- Home page ----------

    // PLAY GAME button: opens the Missions page on Mission 1.
    public void ShowMissions()
    {
        ShowMissionsAt("");
    }

    // Opens the Missions page with this mission in the middle ("" = Mission 1).
    public void ShowMissionsAt(string sceneName)
    {
        homePage.SetActive(false);
        charactersPage.SetActive(false);
        missionsPage.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);

        openedFrame = Time.frameCount;
        missionIndex = 0;
        for (int i = 0; i < missions.Length; i++)
        {
            if (missions[i].sceneName == sceneName)
            {
                missionIndex = i;
            }
        }
        RefreshMissions();
    }

    // Opens the Character page for a mission. Starts on the character picked last time (if it is unlocked).
    public void ShowCharacters(string sceneName)
    {
        homePage.SetActive(false);
        missionsPage.SetActive(false);
        charactersPage.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);

        chosenScene = sceneName;
        missionText.text = MissionTitle(sceneName);
        openedFrame = Time.frameCount;
        characterIndex = 0;
        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i].name == SaveManager.GetCharacter() && IsCharacterUnlocked(i))
            {
                characterIndex = i;
            }
        }
        RefreshCharacters();
    }

    // Shows the home page (BACK on the Missions page, and Escape).
    public void ShowMainButtons()
    {
        missionsPage.SetActive(false);
        charactersPage.SetActive(false);
        homePage.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstButton);
    }

    // Loads a scene by name, for example LoadGameScene("Shop").
    public void LoadGameScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // EXIT button.
    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // ---------- Missions page ----------

    // Arrow keys, Enter and Escape on the Missions page, and the pulsing START text.
    void MissionsPageUpdate()
    {
        Keyboard key = Keyboard.current;
        if (key == null || Time.frameCount == openedFrame)
        {
            return;
        }
        if (key.leftArrowKey.wasPressedThisFrame || key.aKey.wasPressedThisFrame)
        {
            PreviousMission();
        }
        if (key.rightArrowKey.wasPressedThisFrame || key.dKey.wasPressedThisFrame)
        {
            NextMission();
        }
        if (key.enterKey.wasPressedThisFrame || key.spaceKey.wasPressedThisFrame)
        {
            StartMission();
        }
        if (key.escapeKey.wasPressedThisFrame)
        {
            ShowMainButtons();
        }

        if (IsMissionUnlocked(missionIndex))
        {
            float pulse = (Mathf.Sin(Time.time * 4f) + 1f) / 2f;
            startText.color = Color.Lerp(Color.white, new Color(1f, 0.85f, 0.95f), pulse);
        }
    }

    // A mission unlocks when the one before it is complete.
    bool IsMissionUnlocked(int i)
    {
        if (i == 0)
        {
            return true;
        }
        return SaveManager.HasDataShard(missions[i - 1].sceneName);
    }

    // A mission is complete when its Data Shard is saved.
    bool IsMissionComplete(int i)
    {
        return SaveManager.HasDataShard(missions[i].sceneName);
    }

    // Left arrow button (and clicking the left card).
    public void PreviousMission()
    {
        if (missionIndex > 0)
        {
            missionIndex--;
            RefreshMissions();
        }
    }

    // Right arrow button (and clicking the right card).
    public void NextMission()
    {
        if (missionIndex < missions.Length - 1)
        {
            missionIndex++;
            RefreshMissions();
        }
    }

    // START button: next comes the Character page.
    public void StartMission()
    {
        if (IsMissionUnlocked(missionIndex))
        {
            ShowCharacters(missions[missionIndex].sceneName);
        }
    }

    // "MISSION 02  -  HALCYON TOWER" for the Character page.
    string MissionTitle(string sceneName)
    {
        for (int i = 0; i < missions.Length; i++)
        {
            if (missions[i].sceneName == sceneName)
            {
                return "MISSION " + (i + 1).ToString("00") + "  -  " + missions[i].title;
            }
        }
        return "";
    }

    // Puts the right mission on each card.
    void RefreshMissions()
    {
        Mission m = missions[missionIndex];
        bool unlocked = IsMissionUnlocked(missionIndex);

        titleText.text = m.title;
        centerPicture.sprite = m.picture;
        centerNumber.text = "MISSION " + (missionIndex + 1).ToString("00");
        centerInfo.text = Difficulty(m.difficulty);
        centerLock.SetActive(!unlocked);
        startText.color = Color.white;

        if (!unlocked)
        {
            startText.text = "LOCKED";
            centerPicture.color = new Color(0.3f, 0.3f, 0.4f);
            descriptionText.text = "Finish MISSION " + missionIndex.ToString("00") + " to unlock this mission.";
        }
        else
        {
            startText.text = "START";
            if (IsMissionComplete(missionIndex))
            {
                startText.text = "REPLAY";
            }
            centerPicture.color = Color.white;
            descriptionText.text = m.description;
        }

        ShowSideCard(missionIndex - 1, leftCard, leftTitle, leftNumber, leftInfo, leftPicture, leftLock);
        ShowSideCard(missionIndex + 1, rightCard, rightTitle, rightNumber, rightInfo, rightPicture, rightLock);

        int shards = 0;
        for (int i = 0; i < missions.Length; i++)
        {
            if (IsMissionComplete(i))
            {
                shards++;
            }
        }
        shardsText.text = shards + " / " + missions.Length;
        shardsBarFill.localScale = new Vector3(shards / (float)missions.Length, 1f, 1f);
    }

    // Fills in a small card next to the middle one, or hides it if there is no mission there.
    void ShowSideCard(int i, GameObject card, Text title, Text number, Text info, Image picture, GameObject lockIcon)
    {
        if (i < 0 || i >= missions.Length)
        {
            card.SetActive(false);
            return;
        }
        card.SetActive(true);
        title.text = missions[i].title;
        number.text = (i + 1).ToString("00");
        info.text = Difficulty(missions[i].difficulty);
        picture.sprite = missions[i].picture;
        lockIcon.SetActive(!IsMissionUnlocked(i));

        if (IsMissionUnlocked(i))
        {
            picture.color = new Color(0.75f, 0.75f, 0.85f);
        }
        else
        {
            picture.color = new Color(0.25f, 0.25f, 0.35f);
        }
    }

    // "EASY | NORMAL | HARD" with the mission's difficulty lit up (rich text colours).
    string Difficulty(int level)
    {
        string[] names = { "EASY", "NORMAL", "HARD" };
        string text = "";
        for (int i = 0; i < 3; i++)
        {
            if (i > 0)
            {
                text += "<color=#6B5A8E>  |  </color>";
            }
            if (i == level)
            {
                text += "<color=#23DCE8>" + names[i] + "</color>";
            }
            else
            {
                text += "<color=#6B5A8E>" + names[i] + "</color>";
            }
        }
        return text;
    }

    // ---------- Character page ----------

    // Arrow keys, Enter and Escape on the Character page, and the running picture on the chosen card.
    void CharactersPageUpdate()
    {
        Keyboard key = Keyboard.current;
        if (key != null && Time.frameCount != openedFrame)
        {
            if (key.leftArrowKey.wasPressedThisFrame || key.aKey.wasPressedThisFrame)
            {
                PreviousCharacter();
            }
            if (key.rightArrowKey.wasPressedThisFrame || key.dKey.wasPressedThisFrame)
            {
                NextCharacter();
            }
            if (key.enterKey.wasPressedThisFrame || key.spaceKey.wasPressedThisFrame)
            {
                PlayGame();
            }
            if (key.escapeKey.wasPressedThisFrame)
            {
                BackToMissions();
            }
        }

        for (int i = 0; i < characters.Length; i++)
        {
            int frame = 0;
            if (i == characterIndex && IsCharacterUnlocked(i))
            {
                frame = (int)(Time.time * 12f) % characters[i].runFrames.Length;
            }
            cardPictures[i].sprite = characters[i].runFrames[frame];
        }
    }

    // True if character number i can be played.
    bool IsCharacterUnlocked(int i)
    {
        return SaveManager.IsCharacterUnlocked(characters[i].name);
    }

    // Clicking a card (its Button sends the card number).
    public void ChooseCharacter(int i)
    {
        characterIndex = i;
        RefreshCharacters();
    }

    // Left arrow button.
    public void PreviousCharacter()
    {
        if (characterIndex > 0)
        {
            characterIndex--;
            RefreshCharacters();
        }
    }

    // Right arrow button.
    public void NextCharacter()
    {
        if (characterIndex < characters.Length - 1)
        {
            characterIndex++;
            RefreshCharacters();
        }
    }

    // BACK button on the Character page.
    public void BackToMissions()
    {
        ShowMissionsAt(chosenScene);
    }

    // PLAY GAME button on the Character page: saves the character and loads the mission.
    public void PlayGame()
    {
        if (IsCharacterUnlocked(characterIndex))
        {
            SaveManager.SetCharacter(characters[characterIndex].name);
            LoadGameScene(chosenScene);
        }
    }

    // Lights up the chosen card and writes its text.
    void RefreshCharacters()
    {
        Color dim = new Color(0.42f, 0.35f, 0.56f);
        for (int i = 0; i < characters.Length; i++)
        {
            bool unlocked = IsCharacterUnlocked(i);
            cardNames[i].text = characters[i].name.ToUpper();
            cardLocks[i].SetActive(!unlocked);

            if (i == characterIndex)
            {
                cardFrames[i].color = characters[i].color;
                cardFrames[i].transform.localScale = Vector3.one * 1.06f;
            }
            else
            {
                cardFrames[i].color = dim;
                cardFrames[i].transform.localScale = Vector3.one;
            }

            if (unlocked)
            {
                cardPictures[i].color = Color.white;
                cardAbilities[i].text = characters[i].ability;
            }
            else
            {
                cardPictures[i].color = new Color(0.15f, 0.12f, 0.25f);
                cardAbilities[i].text = characters[i].unlockText;
            }
        }

        Character c = characters[characterIndex];
        string hex = ColorUtility.ToHtmlStringRGB(c.color);
        infoTitle.text = "<color=#" + hex + ">" + c.name.ToUpper() + "  /  " + c.ability + "</color>";

        if (IsCharacterUnlocked(characterIndex))
        {
            infoText.text = c.description;
            playText.text = "PLAY GAME";
        }
        else
        {
            infoText.text = "LOCKED: " + c.unlockText + " to play as " + c.name + ".";
            playText.text = "LOCKED";
        }
    }
}
