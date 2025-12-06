using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BeatIndicatorUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image beatImage;           // optional Image to pulse
    [SerializeField] private TextMeshProUGUI beatText;  // optional Text to pulse

    [Header("Pulse Settings")]
    [SerializeField] private float pulseDuration = 0.15f;
    [SerializeField] private float pulseScale = 1.3f;
    [SerializeField] private Color beatColor = Color.yellow;
    [SerializeField] private Color normalColor = Color.white;

    private Coroutine pulseRoutine;

    void Awake()
    {
        // Auto-find components if not assigned
        if (beatImage == null)
            beatImage = GetComponent<Image>();
        if (beatText == null)
            beatText = GetComponent<TextMeshProUGUI>();

        // Set initial color
        if (beatImage != null)
            beatImage.color = normalColor;
        if (beatText != null)
            beatText.color = normalColor;

        Debug.Log($"[BeatIndicatorUI] Initialized. Image: {beatImage != null}, Text: {beatText != null}");
    }

    void OnEnable()
    {
        // Try to subscribe immediately
        TrySubscribeToBeatManager();
        // If that fails, retry after a short delay (BeatManager might be enabled later)
        StartCoroutine(RetrySubscription());
    }

    void OnDisable()
    {
        // Unsubscribe from onBeat event
        if (BeatManager.Instance != null && BeatManager.Instance.onBeat != null)
        {
            BeatManager.Instance.onBeat.RemoveListener(OnBeat);
        }
    }

    void TrySubscribeToBeatManager()
    {
        if (BeatManager.Instance != null && BeatManager.Instance.onBeat != null)
        {
            // Check if already subscribed to avoid duplicates
            BeatManager.Instance.onBeat.RemoveListener(OnBeat);
            BeatManager.Instance.onBeat.AddListener(OnBeat);
            Debug.Log("[BeatIndicatorUI] Subscribed to BeatManager.onBeat");
        }
        else
        {
            Debug.LogWarning("[BeatIndicatorUI] BeatManager.Instance or onBeat is null!");
        }
    }

    IEnumerator RetrySubscription()
    {
        // Retry a few times in case BeatManager is enabled after this script
        for (int i = 0; i < 10; i++)
        {
            yield return new WaitForSeconds(0.5f);
            
            if (BeatManager.Instance != null && BeatManager.Instance.onBeat != null)
            {
                TrySubscribeToBeatManager();
                yield break; // success, stop retrying
            }
        }
        
        Debug.LogWarning("[BeatIndicatorUI] Failed to subscribe to BeatManager after retries.");
    }

    void OnBeat()
    {
        Debug.Log("[BeatIndicatorUI] OnBeat called!");

        if (pulseRoutine != null)
            StopCoroutine(pulseRoutine);
        pulseRoutine = StartCoroutine(PulseBeat());
    }

    IEnumerator PulseBeat()
    {
        // Pulse scale and color
        float t = 0f;
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * pulseScale;

        // FORCE color change
        if (beatImage != null)
        {
            beatImage.color = beatColor;
            Debug.Log($"[BeatIndicatorUI] Set Image color to {beatColor}");
        }
        if (beatText != null)
        {
            beatText.color = beatColor;
            Debug.Log($"[BeatIndicatorUI] Set Text color to {beatColor}");
        }

        // Scale up quickly
        while (t < pulseDuration * 0.5f)
        {
            t += Time.deltaTime;
            float n = t / (pulseDuration * 0.5f);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, n);
            yield return null;
        }

        t = 0f;
        // Scale down and fade back to normal
        while (t < pulseDuration * 0.5f)
        {
            t += Time.deltaTime;
            float n = t / (pulseDuration * 0.5f);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, n);

            if (beatImage != null)
                beatImage.color = Color.Lerp(beatColor, normalColor, n);
            if (beatText != null)
                beatText.color = Color.Lerp(beatColor, normalColor, n);

            yield return null;
        }

        // Reset
        transform.localScale = originalScale;
        if (beatImage != null)
            beatImage.color = normalColor;
        if (beatText != null)
            beatText.color = normalColor;
    }
}
