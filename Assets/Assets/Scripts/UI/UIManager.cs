using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Manages floating world-space feedback text that appears near the player.
/// Shows hit quality (Perfect/Good/Miss) with color-coded text.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("References")]
    public Text feedbackText;
    public Canvas feedbackCanvas;
    public Transform player;

    [Header("Feedback Colors")]
    public Color perfectColor = Color.yellow;
    public Color goodColor = Color.green;
    public Color missColor = Color.red;

    [Header("Position Settings")]
    public float distanceFromPlayer = 5f;  // How far in front of player the text appears

    public float showDuration = 0.4f;      // How long text stays at full opacity
    public float fadeDuration = 0.25f;     // How long fade-out animation takes

    Coroutine fadeRoutine;

    void Awake()
    {
        Instance = this;

        // Auto-find feedback text if not assigned
        if (feedbackText == null)
        {
            feedbackText = GetComponentInChildren<Text>();
            if (feedbackText == null)
                Debug.LogError("UIManager: feedbackText not found!");
        }

        if (feedbackCanvas == null)
            feedbackCanvas = GetComponentInParent<Canvas>();

        // Default to camera transform if player not assigned
        if (player == null)
            player = Camera.main?.transform;
    }

    /// <summary>
    /// Displays feedback text with color based on hit quality.
    /// Positions text in world space in front of the player.
    /// </summary>
    public void ShowFeedback(string message, HitQuality quality)
    {
        if (feedbackText == null)
        {
            Debug.LogError("UIManager: feedbackText is null.");
            return;
        }

        // Map quality to color
        Color color = missColor;
        if (quality == HitQuality.Good) color = goodColor;
        if (quality == HitQuality.Perfect) color = perfectColor;

        feedbackText.text = message;
        feedbackText.color = color;
        feedbackText.gameObject.SetActive(true);

        // Calculate position in front of player
        Vector3 worldPos = (player != null) 
            ? player.position + player.forward * distanceFromPlayer 
            : Camera.main.transform.position + Camera.main.transform.forward * distanceFromPlayer;

        // Handle different canvas render modes
        if (feedbackCanvas != null && feedbackCanvas.renderMode == RenderMode.WorldSpace)
        {
            // For world-space canvas, set position directly and make it face camera
            feedbackText.rectTransform.position = worldPos;
            if (Camera.main != null)
                feedbackText.rectTransform.LookAt(Camera.main.transform);
        }
        else
        {
            // For screen-space canvas, convert world position to screen coordinates
            Camera cam = feedbackCanvas != null ? feedbackCanvas.worldCamera ?? Camera.main : Camera.main;
            if (cam != null)
            {
                Vector3 screen = cam.WorldToScreenPoint(worldPos);
                feedbackText.rectTransform.position = screen;
            }
        }

        // Restart fade animation
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeOut());
    }

    /// <summary>
    /// Fades out the feedback text after a delay.
    /// </summary>
    IEnumerator FadeOut()
    {
        // Wait at full opacity
        yield return new WaitForSeconds(showDuration);

        // Gradually fade alpha to zero
        float t = 0;
        Color original = feedbackText.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            feedbackText.color = new Color(original.r, original.g, original.b, a);
            yield return null;
        }

        feedbackText.gameObject.SetActive(false);
    }
}
