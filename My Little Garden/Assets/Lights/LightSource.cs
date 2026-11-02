using UnityEngine;

public class LightSource : MonoBehaviour
{
    public string lightName;
    [SerializeField] private float Range;

    void Start()
    {
        LightManager.Instance.RegisterLight(this);
    }

    public virtual float GetLightAmount(Vector3 position)
    {
        float distance = (transform.position - position).magnitude;

        return Mathf.Clamp01((Range - distance) / Range);
    }
}
