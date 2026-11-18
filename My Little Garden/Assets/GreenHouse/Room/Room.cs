using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private float temperature;
    private float targetTemp;

    public float GetTemperature()
    {
        return temperature;
    }

    public void ChangeTargetTemp(float target)
    {
        temperature += target;
        Debug.Log($"Room Temp Increased To: {temperature}");
    }
}
