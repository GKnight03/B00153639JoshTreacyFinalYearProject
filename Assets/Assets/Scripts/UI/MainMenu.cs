using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject songSelectPanel;

    [Header("Game References")]
    public BeatManager beatManager;
    public AudioSource musicSource;
    public float stereoMadnessBpm = 160f;

    [Header("Optional References")]
    public TextMeshProUGUI titleText;                 // Assign the "KameGroove" title TMP
    public Button playButton;                         // Play button
    public Button quitButton;                         // Optional quit
    public TextMeshProUGUI songHeaderText;            // "Select Song"
    public Button stereoMadnessButton;                // The song select button

    [Header("Theme")]
    public Color backdropColor = new Color(0f, 0f, 0f, 0.5f);
    public Color panelColor = new Color(0.08f, 0.08f, 0.12f, 0.9f);
    public Color accentColor = new Color(0.2f, 0.6f, 1f, 1f);
    public Color buttonTextColor = Color.white;
    public Color titleColor = Color.white;

    [Header("Game UI")]
    public GameObject hudCanvas;           // Assign HUDCanvas with BeatIndicator
    public BeatIndicatorUI beatIndicator;  // Optional: direct reference

    void Awake()
    {
        // Ensure base canvas scaler looks good on different resolutions
        var canvas = GetComponent<Canvas>();
        var scaler = GetComponent<CanvasScaler>();
        if (scaler == null)
            scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        // Use a common 16:9 baseline
        scaler.referenceResolution = new Vector2(1920, 1080);
        // Keep consistent scaling regardless of aspect ratio to avoid squash
        scaler.matchWidthOrHeight = 0.5f;

        // Backdrop
        EnsureBackdrop();

        // Style panels with responsive sizing
        StylePanel(mainMenuPanel);
        StylePanel(songSelectPanel);

        // Typography and explicit layout
        if (titleText != null)
        {
            titleText.text = "KameGroove";
            titleText.color = titleColor;
            titleText.alignment = TextAlignmentOptions.Center;
            // Enable auto-size to prevent squashing and clip
            titleText.enableAutoSizing = true;
            titleText.fontSizeMin = 32;
            titleText.fontSizeMax = 80;

            // Anchor title to top-center inside its parent panel
            var tr = titleText.rectTransform;
            tr.anchorMin = new Vector2(0.5f, 1f);
            tr.anchorMax = new Vector2(0.5f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.anchoredPosition = new Vector2(0f, -60f);
            tr.sizeDelta = new Vector2(800f, 120f);
        }

        if (songHeaderText != null)
        {
            songHeaderText.text = "Select Song";
            songHeaderText.color = titleColor;
            songHeaderText.alignment = TextAlignmentOptions.Center;
            songHeaderText.enableAutoSizing = true;
            songHeaderText.fontSizeMin = 28;
            songHeaderText.fontSizeMax = 64;

            var tr = songHeaderText.rectTransform;
            tr.anchorMin = new Vector2(0.5f, 1f);
            tr.anchorMax = new Vector2(0.5f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.anchoredPosition = new Vector2(0f, -60f);
            tr.sizeDelta = new Vector2(800f, 100f);
        }

        // Buttons
        StyleButton(playButton, "Play");
        StyleButton(stereoMadnessButton, "Stereo Madness");
        StyleButton(quitButton, "Quit");

        // Explicit layout for Play button in main menu panel
        if (playButton != null)
        {
            var br = playButton.GetComponent<RectTransform>();
            br.anchorMin = new Vector2(0.5f, 0.5f);
            br.anchorMax = new Vector2(0.5f, 0.5f);
            br.pivot = new Vector2(0.5f, 0.5f);
            br.anchoredPosition = new Vector2(0f, -40f); // below title
            br.sizeDelta = new Vector2(420f, 88f);
        }

        // Initial visibility
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (songSelectPanel != null) songSelectPanel.SetActive(false);

        // Gameplay disabled until start
        if (beatManager != null) beatManager.enabled = false;
        if (musicSource != null) musicSource.playOnAwake = false;

        // Wire up button events if not set in Inspector
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(OnClickPlay);
            playButton.onClick.AddListener(OnClickPlay);
        }
        if (stereoMadnessButton != null)
        {
            stereoMadnessButton.onClick.RemoveListener(OnClickStereoMadness);
            stereoMadnessButton.onClick.AddListener(OnClickStereoMadness);
        }
        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(OnClickQuit);
            quitButton.onClick.AddListener(OnClickQuit);
        }
    }

    void EnsureBackdrop()
    {
        // Create or style a full-screen backdrop image under this canvas
        var backdropGO = transform.Find("Backdrop");
        RectTransform rt;
        Image img;
        if (backdropGO == null)
        {
            var go = new GameObject("Backdrop", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            rt = go.GetComponent<RectTransform>();
            img = go.GetComponent<Image>();
        }
        else
        {
            rt = backdropGO.GetComponent<RectTransform>();
            img = backdropGO.GetComponent<Image>();
            if (img == null) img = backdropGO.gameObject.AddComponent<Image>();
        }

        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        img.color = backdropColor;
        img.raycastTarget = false; // purely visual, not blocking
        // Move backdrop to be the first child so panels render above
        rt.SetSiblingIndex(0);
    }

    void StylePanel(GameObject panelGO)
    {
        if (panelGO == null) return;
        var rt = panelGO.GetComponent<RectTransform>();
        var img = panelGO.GetComponent<Image>();
        if (img == null) img = panelGO.AddComponent<Image>();
        img.color = panelColor;

        // Center panels with responsive size based on safe area
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        Rect safe = Screen.safeArea;
        float shorter = Mathf.Min(safe.width, safe.height);
        float targetW = Mathf.Clamp(shorter * 0.6f, 640f, 1280f);
        float targetH = targetW * (9f / 16f);
        rt.sizeDelta = new Vector2(targetW, targetH);
        rt.anchoredPosition = Vector2.zero;
    }

    void StyleButton(Button btn, string label)
    {
        if (btn == null) return;

        var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (txt != null)
        {
            txt.text = label;
            txt.color = buttonTextColor;
            txt.enableAutoSizing = true;
            txt.fontSizeMin = 18;
            txt.fontSizeMax = 42;
            txt.alignment = TextAlignmentOptions.Center;
        }

        var img = btn.GetComponent<Image>();
        if (img != null)
        {
            img.color = accentColor * new Color(1f, 1f, 1f, 0.85f);
        }

        var colors = btn.colors;
        colors.normalColor = accentColor * new Color(1f, 1f, 1f, 0.85f);
        colors.highlightedColor = accentColor * new Color(1f, 1f, 1f, 1f);
        colors.pressedColor = accentColor * new Color(0.9f, 0.9f, 0.9f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.6f);
        btn.colors = colors;

        var rt = btn.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.sizeDelta = new Vector2(420f, 88f);
        }
    }

    // Transitions
    void ShowPanel(GameObject go)
    {
        if (go == null) return;
        go.SetActive(true);
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = true;
        cg.interactable = true;
        StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.2f));
    }

    void HidePanel(GameObject go)
    {
        if (go == null) return;
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.interactable = false;
        StartCoroutine(FadeOutAndDisable(go, cg, 0.2f));
    }

    System.Collections.IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        float t = 0f;
        cg.alpha = from;
        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        cg.alpha = to;
    }

    System.Collections.IEnumerator FadeOutAndDisable(GameObject go, CanvasGroup cg, float duration)
    {
        float t = 0f;
        float start = cg.alpha;
        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, 0f, t / duration);
            yield return null;
        }
        cg.alpha = 0f;
        go.SetActive(false);
    }

    // Button hooks
    public void OnClickPlay()
    {
        HidePanel(mainMenuPanel);
        ShowPanel(songSelectPanel);
    }

    public void OnClickStereoMadness()
    {
        if (beatManager != null)
        {
            beatManager.bpm = stereoMadnessBpm;
            beatManager.enabled = true;
        }

        if (musicSource != null && !musicSource.isPlaying)
            musicSource.Play();

        // Enable HUD/BeatIndicator when song starts
        if (hudCanvas != null)
            hudCanvas.SetActive(true);

        if (beatIndicator != null)
        {
            beatIndicator.enabled = true;
            // Force re-subscription after BeatManager is enabled
            beatIndicator.gameObject.SetActive(false);
            beatIndicator.gameObject.SetActive(true);
        }

        // Hide menu
        HidePanel(mainMenuPanel);
        HidePanel(songSelectPanel);
        StartCoroutine(DisableAfter(0.25f));
    }

    System.Collections.IEnumerator DisableAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }

    public void OnClickQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}