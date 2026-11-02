using UnityEngine;

public enum TaskType
{
    Harvest,
    UseTool,
    Grow,
}

[CreateAssetMenu]
public class ResearchTask : ScriptableObject
{
    public TaskType Type;
    public PlantType PlantType;
    public ItemType ItemType;
    public string Title;
    public string Description;
    public int Amount;
}
