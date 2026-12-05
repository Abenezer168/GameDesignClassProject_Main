using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Makes a main menu button light up when it is selected: the mouse is over it,
// or it was picked with the Up/Down arrow keys. Selected = cyan with dark text and an arrow.
public class MenuButton : MonoBehaviour, IPointerEnterHandler
{
    public Image fill;                    // the button's background
    public Image frame;                   // the thin border around it
    public Text label;
    public Text detail;                   // optional second text on the right (mission status)
    public GameObject arrow;              // the small arrow on the right, only on the selected button

    Color cyan = new Color(0f, 0.9f, 1f);
    Color dark = new Color(0.03f, 0.07f, 0.1f);

    // Moving the mouse over a button selects it, so only one button is lit at a time.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (GetComponent<Button>().interactable) EventSystem.current.SetSelectedGameObject(gameObject);
    }

    // Colors the button for selected, normal or locked.
    void Update()
    {
        bool selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        bool locked = !GetComponent<Button>().interactable;

        if (selected)
        {
            fill.color = cyan;
            frame.color = cyan;
            label.color = dark;
            if (detail != null) detail.color = dark;
        }
        else
        {
            fill.color = new Color(0.07f, 0.1f, 0.16f, 0.9f);
            frame.color = new Color(0.25f, 0.35f, 0.45f);
            label.color = locked ? new Color(0.4f, 0.45f, 0.5f) : new Color(0.78f, 0.83f, 0.88f);
            if (detail != null) detail.color = locked ? new Color(0.4f, 0.45f, 0.5f) : new Color(0.94f, 0.33f, 0.78f);   // pink
        }
        arrow.SetActive(selected);
    }
}
