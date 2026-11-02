
using UnityEngine;

public class Sun : LightSource
{
    [Header("Sun")]
    [SerializeField] private Light sun;
    [SerializeField] private float maxSunIntensity = 1.5f;

    [Header("Time")]
    [SerializeField] private float dayLengthMinutes = 10f;
    [SerializeField, Range(0f, 24f)]
    private float timeOfDay = 8f;

    [Header("Sun Colors")]
    [SerializeField]
    private Color dayColor =
        new Color(1f, 0.95f, 0.8f);

    [SerializeField]
    private Color nightColor =
        new Color(0.2f, 0.25f, 0.4f);

    [SerializeField] private Material Skybox;
    [SerializeField] private Color DaySky, NightSky;

    public float TimeOfDay => timeOfDay;

    // 0 at night, approaching 1 around midday.
    public float SunlightExposure { get; private set; }

    private void Update()
    {
        // Advance the clock.
        timeOfDay += Time.deltaTime * 24f /
                     (dayLengthMinutes * 60f);

        if (timeOfDay >= 24f)
            timeOfDay -= 24f;

        UpdateSun();
    }

    private void UpdateSun()
    {
        // Rotate the sun around the X axis.
        float sunAngle = timeOfDay / 24f * 360f - 90f;

        sun.transform.rotation =
            Quaternion.Euler(sunAngle, 30f, 0f);

        // Daylight is active between 6 AM and 6 PM.
        float daylight = Mathf.Sin(
            (timeOfDay - 6f) / 14f * Mathf.PI
        );

        daylight = Mathf.Clamp01(daylight);

        SunlightExposure = daylight;

        // Fade the sun's intensity in and out.
        sun.intensity = maxSunIntensity * daylight;

        // Warm daylight, cooler light near nighttime.
        sun.color = Color.Lerp(
            nightColor,
            dayColor,
            daylight
        );

        Skybox.color = Color.Lerp(
            NightSky,
            DaySky,
            daylight
        );
    }

    public override float GetLightAmount(Vector3 position)
    {
        return Mathf.Sin((timeOfDay - 6f) / 14f * Mathf.PI);
    }
}
