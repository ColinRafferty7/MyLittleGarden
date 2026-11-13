using System.Collections.Generic;
using UnityEngine;

public class Planter : MonoBehaviour, IInteractive
{
    public enum State
    {
        Empty,
        Dug,
        Planted
    }

    private Plant CurrentPlant;
    private State state;
    private int moisture = 50;
    [SerializeField] private List<Renderer> renderers;
    [SerializeField] private Color DrySoil;
    [SerializeField] private Color WetSoil;
    [SerializeField] private GameObject SoilSpot;

    void Awake()
    {
        UpdateMoisture(0);
    }

    void FixedUpdate()
    {
        if (Random.Range(0, 200) == 0)
        {
            UpdateMoisture(-1);
        }
    }

    public void View()
    {
        if (CurrentPlant != null)
        {
            CurrentPlant.View();
        }
    }

    public void Unview()
    {
        if (CurrentPlant != null)
        {
            CurrentPlant.Unview();
        }
    }

    public void Interact(ItemData item)
    {
        switch (item)
        {
            case SeedData seed:
                PlantSeed(seed);
                break;
            case ToolData tool:
                switch (tool.id)
                {
                    case "watering_can":
                        WaterSoil();
                        break;
                    case "trowel":
                        DigHole();
                        break;
                }
                break;
            default:
                return;
        }

        
    }

    private void PlantSeed(SeedData seed)
    {
        if (CurrentPlant != null || state != State.Dug) return;

        TaskManager.Instance.TaskUpdate(TaskType.UseTool, PlantType.Tomato, ItemType.Seed);

        GameObject plant = Instantiate(seed.plant, transform);
        plant.transform.position += Vector3.up * 0.15f;
        CurrentPlant = plant.GetComponent<Plant>();
        CurrentPlant.AssignPlanter(this);
        SoilSpot.transform.position += Vector3.up * 0.1f;
        state = State.Planted;
    }

    private void WaterSoil()
    {
        TaskManager.Instance.TaskUpdate(TaskType.UseTool, PlantType.NULL, ItemType.WateringCan);

        UpdateMoisture(20);
    }

    private void UpdateMoisture(int val)
    {
        moisture = Mathf.Clamp(moisture + val, 0, 100);
        foreach (Renderer renderer in renderers)
        {
            renderer.material.color = Color.Lerp(DrySoil, WetSoil, moisture / 100f);
        }
    }

    public int GetMoisture()
    {
        return moisture;
    }

    private void DigHole()
    {
        if (CurrentPlant != null || state != State.Empty) return;

        TaskManager.Instance.TaskUpdate(TaskType.UseTool, PlantType.NULL, ItemType.Trowel);

        SoilSpot.transform.position -= Vector3.up * 0.05f;

        state = State.Dug;
    }

    public void PlantHarvested()
    {
        CurrentPlant = null;
        SoilSpot.transform.position -= Vector3.up * 0.05f;
        state = State.Empty;
    }
}
