using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerRhythmFighter : MonoBehaviour
{
    [Header("Hit Effects")]
    public Transform hitEffectPoint;
    public GameObject hitFlashPrefab;

    [Header("Attack Motion")]
    public float punchDistance = 0.6f;
    public float punchSpeed = 15f;
    public float returnSpeed = 10f;

    [Header("UI Feedback")]
    [SerializeField] private GokuHitUI gokuHitUI;

    [Header("UI Fallback")]
    [SerializeField] private bool autoFindUI = true;
    [SerializeField] private float fallbackDisplayTime = 0.8f;
    private string lastFeedbackText = "";
    private Color lastFeedbackColor = Color.white;
    private float lastFeedbackTimer = 0f;

    bool isAttacking = false;

    void Update()
    {
        // NEW INPUT SYSTEM space key
        bool spacePressed = Keyboard.current != null &&
                            Keyboard.current.spaceKey.wasPressedThisFrame;
        if (spacePressed)
            TryAttack();

        // countdown fallback timer
        if (lastFeedbackTimer > 0f)
            lastFeedbackTimer -= Time.deltaTime;
    }

    void TryAttack()
    {
        HitQuality result = HitQuality.Bad;
        if (BeatManager.Instance != null)
            result = BeatManager.Instance.EvaluateHit();
        else
            Debug.LogWarning("[PlayerRhythmFighter] BeatManager.Instance is null.");

        // auto-find HUD if missing
        if (gokuHitUI == null && autoFindUI)
        {
            gokuHitUI = FindObjectOfType<GokuHitUI>();
            if (gokuHitUI != null)
                Debug.Log("[PlayerRhythmFighter] Auto-assigned GokuHitUI.");
        }

        if (gokuHitUI != null)
            gokuHitUI.ShowFeedback(result);
        else
            Debug.LogWarning("[PlayerRhythmFighter] gokuHitUI not assigned. Using fallback.");

        // fallback text always set (even if HUD exists, for debug)
        lastFeedbackText = GetTextForQuality(result);
        lastFeedbackColor = GetColorForQuality(result);
        lastFeedbackTimer = fallbackDisplayTime;

        if (result == HitQuality.Bad || isAttacking)
            return;

        StartCoroutine(AttackRoutine(result));
    }

    string GetTextForQuality(HitQuality q)
    {
        switch (q)
        {
            case HitQuality.Perfect: return "Perfect";
            case HitQuality.Great: return "Great";
            case HitQuality.Good: return "Good";
            default: return "Bad";
        }
    }

    Color GetColorForQuality(HitQuality q)
    {
        switch (q)
        {
            case HitQuality.Perfect: return Color.cyan;
            case HitQuality.Great: return new Color(0.3f, 1f, 0.3f);
            case HitQuality.Good: return Color.yellow;
            default: return Color.red;
        }
    }

    IEnumerator AttackRoutine(HitQuality quality)
    {
        isAttacking = true;

        Vector3 startPos = transform.position;
        float mult = quality == HitQuality.Perfect ? 1.2f :
                     quality == HitQuality.Great   ? 1.1f : 1f;
        Vector3 targetPos = startPos + transform.forward * punchDistance * mult;

        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, punchSpeed * Time.deltaTime);
            yield return null;
        }

        if (hitFlashPrefab != null && hitEffectPoint != null)
            Instantiate(hitFlashPrefab, hitEffectPoint.position, Quaternion.identity);

        while (Vector3.Distance(transform.position, startPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, returnSpeed * Time.deltaTime);
            yield return null;
        }

        isAttacking = false;
    }

    void OnGUI()
    {
        // fallback UI (top-left) – only if timer active
        if (lastFeedbackTimer > 0f && !string.IsNullOrEmpty(lastFeedbackText))
        {
            var prevColor = GUI.color;
            GUI.color = lastFeedbackColor;
            GUI.Label(new Rect(20, 20, 200, 30), lastFeedbackText);
            GUI.color = prevColor;
        }
    }
}
