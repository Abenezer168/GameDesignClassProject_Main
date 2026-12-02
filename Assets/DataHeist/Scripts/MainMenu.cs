using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The home page: shows the saved coins and switches between its three pages:
// the main buttons -> the Missions page -> the Character page (then the mission loads).
// Loading scenes and quitting is still done by ButtonManagerScript.
public class MainMenu : MonoBehaviour
{
    public Text coinsText;

    [Header("Pages")]
    public GameObject homePage;           // title and PLAY GAME, SHOP, OPTIONS, EXIT
    public GameObject missionsPage;       // the mission cards
    public MissionSelect missionSelect;
    public GameObject charactersPage;     // Kai, Cipher and Titan
    public CharacterSelect characterSelect;
    public GameObject firstButton;        // PLAY GAME, selected when the home page opens

    // Set by Next Level in a level: open the character page for this mission instead of the home page.
    // "static" keeps the value when the new scene loads.
    public static string nextMission = "";

    void Start()
    {
        coinsText.text = "COINS  " + SaveManager.GetTotalCoins();
        ShowMainButtons();
        if (nextMission != "") { ShowCharacters(nextMission); nextMission = ""; }
    }

    void Update()
    {
        // If nothing is selected (for example after clicking the background), select PLAY GAME again,
        // so the arrow keys always work on the home page.
        if (homePage.activeSelf && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(firstButton);
    }

    // PLAY GAME button
    public void ShowMissions() { ShowMissionsAt(""); }

    // The Missions page, with this mission in the middle ("" = the newest one). BACK on the character page uses it.
    public void ShowMissionsAt(string sceneName)
    {
        homePage.SetActive(false);
        charactersPage.SetActive(false);
        missionsPage.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);   // the Missions page uses its own keys
        missionSelect.Open(sceneName);
    }

    // START on the Missions page: choose a character for this mission.
    public void ShowCharacters(string sceneName)
    {
        homePage.SetActive(false);
        missionsPage.SetActive(false);
        charactersPage.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);   // the character page uses its own keys
        characterSelect.Open(sceneName, missionSelect.TitleOf(sceneName));
    }

    // Back button on the Missions page (and Escape)
    public void ShowMainButtons()
    {
        missionsPage.SetActive(false);
        charactersPage.SetActive(false);
        homePage.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstButton);
    }
}
