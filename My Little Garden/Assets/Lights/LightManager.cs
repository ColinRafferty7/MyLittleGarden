using UnityEngine;
using System.Collections.Generic;

public class LightManager : MonoBehaviour
{
    public static LightManager Instance;

    private List<LightSource> lights = new List<LightSource>();

    void Awake()
    {
        Instance = this;
    }

    public void RegisterLight(LightSource light)
    {
        lights.Add(light);
        Debug.Log("Adding " + light.lightName);
    }

    public float GetTotalLight(Vector3 position)
    {
        float lightTotal = 0f;
        foreach (LightSource light in lights)
        {
            lightTotal += light.GetLightAmount(position);
        }

        return Mathf.Clamp01(lightTotal);
    }
}
