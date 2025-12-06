using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Disables GraphicRaycaster when the Canvas is not actively rendering.
/// This prevents EventSystem errors when trying to raycast destroyed UI elements.
/// </summary>
[RequireComponent(typeof(GraphicRaycaster))]
public class SafeGraphicRaycaster : MonoBehaviour
{
    private GraphicRaycaster raycaster;
    private Canvas canvas;

    private void Start()
    {
        raycaster = GetComponent<GraphicRaycaster>();
        canvas = GetComponent<Canvas>();
    }

    private void Update()
    {
        if (raycaster == null || canvas == null)
            return;

        // Disable raycaster if canvas is not active/enabled
        if (!canvas.isActiveAndEnabled && raycaster.enabled)
        {
            raycaster.enabled = false;
        }
        else if (canvas.isActiveAndEnabled && !raycaster.enabled)
        {
            raycaster.enabled = true;
        }
    }
}
