
using UnityEngine;

public class GateWarning : MonoBehaviour
{
    public GameObject warningText;

    void Start()
    {
        warningText.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger touched by: " + other.name);

        if (other.CompareTag("Player"))
        {
            warningText.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            warningText.SetActive(false);
        }
    }
}
