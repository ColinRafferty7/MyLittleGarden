using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class JournalTabSwitch : MonoBehaviour
{
    [SerializeField] private JournalTab[] JournalTabs;
    private JournalTab activeTab;

    void Start()
    {
        activeTab = JournalTabs[0];
        activeTab.Select();
    }

    public void SwitchTab(int index)
    {
        activeTab.Deselect();
        activeTab = JournalTabs[index];
        activeTab.Select();
    }
}
