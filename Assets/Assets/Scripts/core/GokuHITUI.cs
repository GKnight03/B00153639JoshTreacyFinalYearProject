using UnityEngine;
using TMPro;
using System.Collections;

public class GokuHitUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Colours")]
    [SerializeField] private Color badColor     = Color.red;
    [SerializeField] private Color goodColor    = Color.yellow;
    [SerializeField] private Color greatColor   = new Color(0.3f, 1f, 0.3f);
    [SerializeField] private Color perfectColor = Color.cyan;

    [Header("Feedback")]
    [SerializeField] private float feedbackDuration = 0.6f;

    [Header("Scoring")]
    [SerializeField] private int scorePerBad     = 0;
    [SerializeField] private int scorePerGood    = 50;
    [SerializeField] private int scorePerGreat   = 100;
    [SerializeField] private int scorePerPerfect = 200;

    int score;
    Coroutine fadeRoutine;

    void Awake()
    {
        // Auto-find if not assigned
        if (feedbackText == null)
            feedbackText = transform.Find("HitFeedBackText")?.GetComponent<TextMeshProUGUI>();
        if (scoreText == null)
            scoreText = transform.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();

        // Prepare feedback text
        if (feedbackText != null)
        {
            var rt = feedbackText.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            if (rt.anchoredPosition == Vector2.zero)
                rt.anchoredPosition = new Vector2(40, -40);
            feedbackText.text = "";
            var c = feedbackText.color; c.a = 1f; feedbackText.color = c;
            feedbackText.gameObject.SetActive(true);
        }

        // Prepare score text
        if (scoreText != null)
        {
            var rt = scoreText.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            if (rt.anchoredPosition == Vector2.zero)
                rt.anchoredPosition = new Vector2(40, -110);
        }

        UpdateScoreUI();
    }

    public void ShowFeedback(HitQuality quality)
    {
        if (feedbackText == null) return;

        int deltaScore = 0;
        switch (quality)
        {
            case HitQuality.Bad:
                feedbackText.text = "Bad";
                feedbackText.color = badColor;
                deltaScore = scorePerBad;
                break;
            case HitQuality.Good:
                feedbackText.text = "Good";
                feedbackText.color = goodColor;
                deltaScore = scorePerGood;
                break;
            case HitQuality.Great:
                feedbackText.text = "Great";
                feedbackText.color = greatColor;
                deltaScore = scorePerGreat;
                break;
            case HitQuality.Perfect:
                feedbackText.text = "Perfect";
                feedbackText.color = perfectColor;
                deltaScore = scorePerPerfect;
                break;
        }

        // Force visible
        var c = feedbackText.color; c.a = 1f; feedbackText.color = c;

        AddScore(deltaScore);

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeOut());
    }

    void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }

    IEnumerator FadeOut()
    {
        float t = 0f;
        Color start = feedbackText.color;
        while (t < feedbackDuration)
        {
            t += Time.deltaTime;
            float n = t / feedbackDuration;
            var c = start; c.a = Mathf.Lerp(1f, 0f, n);
            feedbackText.color = c;
            yield return null;
        }
        feedbackText.text = "";
    }
}
