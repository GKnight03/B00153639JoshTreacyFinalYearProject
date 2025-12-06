using UnityEngine;

/// <summary>
/// Simple visual effect that expands and auto-destroys after a duration.
/// Used for attack hit feedback (e.g., particle effect, sprite, mesh).
/// </summary>
public class HitFlash : MonoBehaviour
{
    [Tooltip("How long the effect lives before being destroyed (seconds)")]
    public float duration = 0.2f;
    
    [Tooltip("How fast the effect scales up per second")]
    public float expand = 2f;

    void Start()
    {
        // Auto-destroy after duration to prevent memory leaks
        Destroy(gameObject, duration);
    }

    void Update()
    {
        // Continuously expand the visual effect
        transform.localScale += Vector3.one * expand * Time.deltaTime;
    }
}
