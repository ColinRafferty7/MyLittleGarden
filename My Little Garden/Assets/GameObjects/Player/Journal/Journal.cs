using UnityEngine;

public class Journal : MonoBehaviour
{
    [SerializeField] private GameObject journalUI;
    private bool journalOpen;

    public void ToggleJournal()
    {
        if (journalOpen)
        {
            journalUI.SetActive(false);
            journalOpen = false;
        }
        else
        {
            journalUI.SetActive(true);
            journalOpen = true;
        }
    }
}
