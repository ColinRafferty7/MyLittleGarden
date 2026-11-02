using UnityEngine;

public enum EventType
{
    SeedPlanted,
    PlantHarvested,
    ItemUsed
}

public class Event
{
    public EventType type;
}
