
using System;

public enum ResearchTaskTrigger
{
    None,
    PlantTooDry
}

public struct EventData
{
    public string tool;
    public string plant;

    public EventData(string tool, string plant)
    {
        this.tool = tool;
        this.plant = plant;
    }
}

public static class GameEvents
{
    // Events that progress existing objectives
    public static Action<EventData> OnUseTool;
    public static Action<EventData> OnPlantSeed;
    public static Action<EventData> OnCheckPlantHealth;
    public static Action<EventData, Plant.GrowthStage> OnPlantGrowth;

    // Events that can trigger new research tasks
    public static Action<EventData> OnPlantTooDry;
}
