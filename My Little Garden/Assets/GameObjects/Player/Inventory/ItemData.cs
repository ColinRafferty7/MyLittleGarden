using System;
using UnityEngine;
using UnityEngine.UI;

public enum ItemCategory
{
    Tool,
    Seed,
    Harvest,
    Soil,
    Placeable
}

[CreateAssetMenu(menuName = "Item/Base")]
public class ItemData : ScriptableObject
{
    public string id;
    public string itemName;
    public Sprite icon;
    public GameObject model;
    public ItemCategory category;
    public bool stackable;
}
