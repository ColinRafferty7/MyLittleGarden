using System;
using UnityEngine;
using UnityEngine.UI;

public enum ItemCategory
{
    Tool,
    Seed,
    Harvest,
    Soil,
    Utility
}

public class ItemData : ScriptableObject
{
    public string id;
    public string itemName;
    public ItemCategory category;
    public Sprite icon;
    public GameObject model;
}

[CreateAssetMenu(menuName = "Item/Tool")]
public class ToolData : ItemData
{
    public MonoBehaviour GetTool()
    {
        return model.GetComponent<MonoBehaviour>();
    }
}

[CreateAssetMenu(menuName = "Item/Seed")]
public class SeedData : ItemData
{
    public GameObject plant;
}

[CreateAssetMenu(menuName = "Item/Harvest")]
public class HarvestData : ItemData
{
    public int sellAmount;
}

[CreateAssetMenu(menuName = "Item/Soil")]
public class SoilData : ItemData
{

}

[CreateAssetMenu(menuName = "Item/Utility")]
public class UtilityData : ItemData
{
    public GameObject structure;
}
