using UnityEngine;
using UnityEngine.UI;

public class PlantUI : MonoBehaviour
{
    private Planter planter;
    private Image image;
    [SerializeField] private Color Unhealthy, Healthy;

    public void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Update()
    {
        if (!enabled) return;

        if (planter != null) image.color = Color.Lerp(Unhealthy, Healthy, planter.GetMoisture() / 100f);
    }

    public void SetPlanter(Planter planter)
    {
        this.planter = planter;
    }
}
