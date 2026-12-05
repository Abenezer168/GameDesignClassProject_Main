using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The character page. It opens after START on the Missions page (and after Next Level).
// Three cards: Kai, Cipher and Titan. A locked character is dark with a lock and can't be picked.
// PLAY GAME saves the chosen character (SaveManager.SetCharacter) and loads the mission straight away.
// Keys: Left/Right = change character, Enter/Space = play, Escape = back to the missions.
public class CharacterSelect : MonoBehaviour
{
    // One character. [System.Serializable] lets the Inspector show and edit the list.
    [System.Serializable]
    public class Character
    {
        public string name;               // "Cipher" (the same name is saved and used by PlayerController)
        public string ability;            // "SYSTEM OVERRIDE"
        [TextArea] public string description;
        public string unlockText;         // "COMPLETE MISSION 01"
        public Color color;               // frame colour of the chosen card
        public Sprite[] runFrames;        // the running pictures shown on the card
    }

    public Character[] characters;
    public ButtonManagerScript buttonManager;   // loads the scene
    public MainMenu mainMenu;                   // for the back button

    [Header("Cards (one per character, in the same order)")]
    public Image[] cardFrames;
    public Image[] cardPictures;
    public Text[] cardNames, cardAbilities;
    public GameObject[] cardLocks;

    [Header("Text")]
    public Text missionText;              // "MISSION 03  -  THE FINAL SHUTDOWN"
    public Text infoTitle;                // "CIPHER  /  SYSTEM OVERRIDE"
    public Text infoText;                 // what the ability does
    public Text playText;                 // "PLAY GAME" or "LOCKED"

    string sceneName;                     // the mission to load
    int index;                            // the chosen card
    int openedFrame;                      // the frame the page opened (its keys wait one frame)

    // Opens the page for a mission. Starts on the character picked last time (if it is unlocked).
    public void Open(string level, string missionTitle)
    {
        sceneName = level;
        missionText.text = missionTitle;
        openedFrame = Time.frameCount;
        index = 0;
        for (int i = 0; i < characters.Length; i++)
            if (characters[i].name == SaveManager.GetCharacter() && IsUnlocked(i)) index = i;
        Refresh();
    }

    // True if character number i can be played.
    bool IsUnlocked(int i) { return SaveManager.IsCharacterUnlocked(characters[i].name); }

    // Handles the keys and animates the chosen character's card.
    void Update()
    {
        Keyboard key = Keyboard.current;
        if (key != null && Time.frameCount != openedFrame)   // ignore the key press that opened the page
        {
            if (key.leftArrowKey.wasPressedThisFrame || key.aKey.wasPressedThisFrame) Previous();
            if (key.rightArrowKey.wasPressedThisFrame || key.dKey.wasPressedThisFrame) Next();
            if (key.enterKey.wasPressedThisFrame || key.spaceKey.wasPressedThisFrame) Play();
            if (key.escapeKey.wasPressedThisFrame) Back();
        }

        // The chosen character runs on its card, the others stand still.
        for (int i = 0; i < characters.Length; i++)
        {
            int frame = 0;
            if (i == index && IsUnlocked(i)) frame = (int)(Time.time * 12f) % characters[i].runFrames.Length;
            cardPictures[i].sprite = characters[i].runFrames[frame];
        }
    }

    // Clicking a card (its Button sends the card number), the arrow keys and BACK.
    public void Choose(int i) { index = i; Refresh(); }
    public void Previous() { if (index > 0) { index--; Refresh(); } }
    public void Next() { if (index < characters.Length - 1) { index++; Refresh(); } }
    public void Back() { mainMenu.ShowMissionsAt(sceneName); }

    // PLAY GAME: saves the character and loads the mission.
    public void Play()
    {
        if (!IsUnlocked(index)) return;
        SaveManager.SetCharacter(characters[index].name);
        buttonManager.LoadGameScene(sceneName);
    }

    // Lights up the chosen card and writes its text.
    void Refresh()
    {
        Color dim = new Color(0.42f, 0.35f, 0.56f);
        for (int i = 0; i < characters.Length; i++)
        {
            bool unlocked = IsUnlocked(i);
            cardFrames[i].color = i == index ? characters[i].color : dim;
            cardFrames[i].transform.localScale = Vector3.one * (i == index ? 1.06f : 1f);
            cardPictures[i].color = unlocked ? Color.white : new Color(0.15f, 0.12f, 0.25f);
            cardNames[i].text = characters[i].name.ToUpper();
            cardAbilities[i].text = unlocked ? characters[i].ability : characters[i].unlockText;
            cardLocks[i].SetActive(!unlocked);
        }

        Character c = characters[index];
        string hex = ColorUtility.ToHtmlStringRGB(c.color);
        infoTitle.text = "<color=#" + hex + ">" + c.name.ToUpper() + "  /  " + c.ability + "</color>";
        infoText.text = IsUnlocked(index) ? c.description : "LOCKED: " + c.unlockText + " to play as " + c.name + ".";
        playText.text = IsUnlocked(index) ? "PLAY GAME" : "LOCKED";
    }
}
