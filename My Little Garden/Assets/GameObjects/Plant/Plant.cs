using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


public enum PlantType
{
    NULL,
    Tomato,
    Cucumber,
    Beet,
    Potato,
    Carrot,
    Onion,
    Squash,
    Garlic,
    Eggplant,
    Mushroom,
    Pumpkin
}

[System.Serializable]
public struct PlantStage
{
    public GameObject model;
    public Plant.GrowthStage stage;
}

public class Plant : MonoBehaviour, IInteractive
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
        Slow = 1 * SLOW_GROWTH_SPEED,
        Medium = 1 * MEDIUM_GROWTH_SPEED,
        Fast = 1 * FAST_GROWTH_SPEED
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
    protected int growthTicks = 0;
    protected int deathTicks = 0;

    [SerializeField] private int lowerMoisture = 65;
    [SerializeField] private int optimalMoisture = 70;
    [SerializeField] private int upperMoisture = 75;

    [SerializeField] private GameObject moistureUI;
    private PlantUI plantUI;

    [SerializeField] private PlantType plantType;

    private Planter planter;

    [SerializeField] private int price;

    private Room room;
    
    void Start()
    {
        moistureUI = Instantiate(moistureUI, CanvasManager.Canvas.transform);
        moistureUI.SetActive(false);
        plantUI = moistureUI.GetComponent<PlantUI>();
        plantUI.SetPlanter(planter);
        InitializeRoom();
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if (Random.Range(0, 50) == 0 && (int) growthStage < 2)
        {
            AttemptGrow();
        }

        if (growthStage == GrowthStage.Sprout && growthTicks > GetGrowthSpeed() * 0.5f)
        {
            ChangeGrowthStage(GrowthStage.Immature);
        }
        else if (growthStage == GrowthStage.Immature && growthTicks > GetGrowthSpeed())
        {
            ChangeGrowthStage(GrowthStage.Ripe);
        }
        else if (growthStage == GrowthStage.Ripe && growthTicks > GetGrowthSpeed() * 1.5f)
        {
            //ChangeGrowthStage(GrowthStage.Rotten);
        }

        if (deathTicks > 10)
        {
            ChangeGrowthStage(GrowthStage.Rotten);
        }
    }

    public void AttemptGrow()
    {
        int moist = planter.GetMoisture();
        float light = LightManager.Instance.GetTotalLight(transform.position);

        if (moist > 30 && light > 0.3f)
        {
            growthTicks++;
            GrowModel();
        }
        else
        {
            deathTicks++;
        }
    }

    public void GrowModel()
    {
        switch (growthStage)
        {
            case GrowthStage.Sprout:
                CurrentStageObj.transform.localScale += Vector3.one * 0.005f;
                break;
            case GrowthStage.Immature:
                CurrentStageObj.transform.localScale += Vector3.one * 0.005f;
                break;
            case GrowthStage.Ripe:
                CurrentStageObj.transform.localScale -= Vector3.one * 0.01f;
                break;
        }
    }

    public int GetGrowthSpeed()
    {
        return (int) growthSpeed; 
    }

    public void ChangeGrowthStage(GrowthStage stage)
    {
        if (stage == GrowthStage.Ripe) TaskManager.Instance.TaskUpdate(TaskType.Grow, plantType);

        growthStage = stage;
        Destroy(CurrentStageObj);
        CurrentStageObj = Instantiate(plantStages[(int)stage].model, transform);
    }

    public void View()
    {
        moistureUI.SetActive(true);
    }

    public void Unview()
    {
        if (moistureUI != null) moistureUI.SetActive(false);
    }

    public void Interact(ItemData item)
    {
        if ((int) growthStage > 1)
        {
            Harvest();
            return;
        }

        if (item.id == "watering_can")
        {
            planter.Interact(item);
            return;
        }
    }

    private void Harvest()
    {
        TaskManager.Instance.TaskUpdate(TaskType.Harvest, plantType);
        PlayerTokens.Instance.UpdateTokenCount(price);

        planter.PlantHarvested();
        Destroy(moistureUI);
        Destroy(this.gameObject);
    }

    public void AssignPlanter(Planter planter)
    {
        this.planter = planter;
    }

    public void InitializeRoom()
    {
        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            0.1f
        );

        foreach (Collider collider in colliders)
        {
            Room room = collider.GetComponent<Room>();

            if (room != null)
            {
                Debug.Log($"Room Detected: {room.GetTemperature()}");
                this.room = room;
                break;
            }
        }
    }
}
