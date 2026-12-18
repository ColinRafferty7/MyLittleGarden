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
    [SerializeField] private GameObject flatSoil, dugSoil, moundSoil;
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

        GameObject plant = Instantiate(seed.plant, transform);
        plant.transform.position += Vector3.up * 0.25f;
        CurrentPlant = plant.GetComponent<Plant>();
        CurrentPlant.AssignPlanter(this);
        dugSoil.SetActive(false);
        moundSoil.SetActive(true);
        state = State.Planted;

        GameEvents.OnPlantSeed(new EventData(seed.id, seed.id));
    }

    private void WaterSoil()
    {
        UpdateMoisture(20);

        GameEvents.OnUseTool(new EventData("watering_can", ""));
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

        GameEvents.OnUseTool(new EventData("trowel", ""));

        flatSoil.SetActive(false);
        dugSoil.SetActive(true);

        state = State.Dug;
    }

    public void PlantHarvested()
    {
        CurrentPlant = null;
        moundSoil.SetActive(false);
        flatSoil.SetActive(true);
        state = State.Empty;
    }
}
