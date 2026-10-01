using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct PlantStage
{
    public GameObject model;
    public Plant.GrowthStage stage;
}

public class Plant : MonoBehaviour
{
    // Assigned value is the number of seconds that a plant with
    // this growth speed will take to grow
    protected const int SLOW_GROWTH_SPEED   = 60;
    protected const int MEDIUM_GROWTH_SPEED = 40;
    protected const int FAST_GROWTH_SPEED   = 20;

    // Stores total number of ticks needed for the plant to grow
    // Fixed update runs at 50 ticks/second, so a growth speed of 1000 would take 20 seconds to grow : 1000/50 = 20
    public enum GrowthSpeed
    {
        Slow = 50 * SLOW_GROWTH_SPEED,
        Medium = 50 * MEDIUM_GROWTH_SPEED,
        Fast = 50 * FAST_GROWTH_SPEED
    }

    public enum GrowthStage
    { 
        Sprout,
        Immature,
        Ripe,
        Rotten,
    }

    [SerializeField] protected GrowthSpeed growthSpeed = GrowthSpeed.Medium;
    [Tooltip("This list needs to always be filled in order from Sprout->Immature->Ripe->Rotten")]
    [SerializeField] protected PlantStage[] plantStages;
    protected GrowthStage growthStage = GrowthStage.Sprout;
    [SerializeField] protected GameObject CurrentStageObj;
    protected int totalTicks = 0;
    
    void Start()
    {
        Debug.Log("Sprout");
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        totalTicks++;
        GrowModel();

        int ripe = GetGrowthSpeed();

        if (growthStage == GrowthStage.Sprout && totalTicks > ripe * 0.5f)
        {
            ChangeGrowthStage(GrowthStage.Immature);
        }
        else if (growthStage == GrowthStage.Immature && totalTicks > ripe)
        {
            ChangeGrowthStage(GrowthStage.Ripe);
        }
        else if (growthStage == GrowthStage.Ripe && totalTicks > ripe * 1.5f)
        {
            ChangeGrowthStage(GrowthStage.Rotten);
        }
    }

    public void GrowModel()
    {
        switch (growthStage)
        {
            case GrowthStage.Sprout:
                CurrentStageObj.transform.localScale += Vector3.one * 0.0006f;
                break;
            case GrowthStage.Immature:
                CurrentStageObj.transform.localScale += Vector3.one * 0.001f;
                break;
            case GrowthStage.Ripe:
                CurrentStageObj.transform.localScale -= Vector3.one * 0.0004f;
                break;
        }
    }

    public int GetGrowthSpeed()
    {
        return (int) growthSpeed; 
    }

    public void ChangeGrowthStage(GrowthStage stage)
    {
        growthStage = stage;
        Destroy(CurrentStageObj);
        CurrentStageObj = Instantiate(plantStages[(int)stage].model, transform);
    }
}
