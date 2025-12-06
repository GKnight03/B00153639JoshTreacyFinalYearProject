/// <summary>
/// Represents the quality of a rhythm hit based on timing accuracy.
/// Used by BeatManager to evaluate player input timing.
/// </summary>
public enum HitQuality
{
    Bad,      // Missed the timing window or very late/early
    Good,     // Hit within acceptable timing window
    Great,    // Hit within tight timing window
    Perfect   // Hit exactly on beat within perfect timing window
}
