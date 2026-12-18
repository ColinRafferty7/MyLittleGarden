using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InventoryTabSwitch : MonoBehaviour
{
    [SerializeField] private InventoryTab[] InventoryTabs;
    private InventoryTab activeTab;

    void Start()
    {
        activeTab = InventoryTabs[0];
        activeTab.Select();
    }

    public void SwitchTab(int index)
    {
        activeTab.Deselect();
        activeTab = InventoryTabs[index];
        activeTab.Select();
    }
}
