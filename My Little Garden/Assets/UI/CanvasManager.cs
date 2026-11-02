using Unity.VisualScripting;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static GameObject Canvas;
    [SerializeField] private GameObject worldSpace;
    public static GameObject WorldSpaceCamera;

    void Awake()
    {
        Canvas = this.gameObject;
        WorldSpaceCamera = worldSpace;
    }
}
