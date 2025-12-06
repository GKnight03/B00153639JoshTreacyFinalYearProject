using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using System.Collections;

public class BeatManager : MonoBehaviour
{
    public static BeatManager Instance;

    public Animator animator;

    [Header("Beat Settings")]
    [Tooltip("Beats per minute - controls rhythm tempo")]
    public float bpm = 160f;
    
    [Tooltip("Perfect hit window in seconds (±150ms)")]
    public float beatWindowPerfect = 0.15f;
    
    [Tooltip("Great hit window in seconds (±250ms)")]
    public float beatWindowGreat = 0.25f;
    
    [Tooltip("Good hit window in seconds (±350ms)")]
    public float beatWindowGood = 0.35f;

    // Marks if player can currently hit (within good window)
    public bool canHit = false;

    [Header("Optional Music Sync")]
    [Tooltip("AudioSource with music track - will auto-play on beat start")]
    public AudioSource musicSource;
    
    [Tooltip("Delay before music/beats start (seconds)")]
    public float musicStartDelay = 0f;

    [Header("Metronome (Visual + Event)")]
    [Tooltip("Event fired on each beat - subscribe UI/gameplay systems")]
    public UnityEvent onBeat;
    
    [Tooltip("Optional visual effect spawned on each beat")]
    public GameObject metronomePrefab;
    
    [Tooltip("Where to spawn metronome visual")]
    public Transform metronomePoint;
    
    [Tooltip("How long metronome visual lives (seconds)")]
    public float metronomeDuration = 0.18f;

    // Timestamp of last beat (Time.time)
    float lastBeatTime = -999f;
    Coroutine beatRoutine;

    public InputAction attackAction;

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        attackAction?.Enable();
        if (beatRoutine == null)
            beatRoutine = StartCoroutine(BeatPulse());
    }

    void OnDisable()
    {
        attackAction?.Disable();
        if (beatRoutine != null)
        {
            StopCoroutine(beatRoutine);
            beatRoutine = null;
        }
    }

    /// <summary>
    /// Coroutine that fires beat events at regular intervals based on BPM.
    /// Optionally syncs and plays music.
    /// </summary>
    IEnumerator BeatPulse()
    {
        if (bpm <= 0f) yield break;
        
        // Calculate time between beats
        float interval = 60f / bpm;

        // Start music if assigned
        if (musicSource != null)
        {
            if (musicStartDelay > 0f)
                yield return new WaitForSeconds(musicStartDelay);
            musicSource.Play();
        }

        Debug.Log($"BeatManager started. BPM: {bpm}, Interval: {interval}s");

        while (true)
        {
            // Record beat timestamp
            lastBeatTime = Time.time;
            Debug.Log($"BEAT at {Time.time:F3}");

            // Fire beat event for subscribers
            onBeat?.Invoke();

            // Spawn optional visual metronome
            if (metronomePrefab != null && metronomePoint != null)
            {
                GameObject go = Instantiate(metronomePrefab, metronomePoint.position, metronomePoint.rotation);
                Destroy(go, Mathf.Max(0.01f, metronomeDuration));
            }

            // Open hit window for "good" timing
            canHit = true;
            float hold = Mathf.Min(beatWindowGood, interval * 0.5f);
            yield return new WaitForSeconds(hold);
            canHit = false;

            // Wait for rest of beat interval
            float rest = interval - hold;
            if (rest > 0f)
                yield return new WaitForSeconds(rest);
            else
                yield return null;
        }
    }

    /// <summary>
    /// Evaluates hit quality based on timing difference from last beat.
    /// Returns Perfect/Great/Good/Bad based on configured time windows.
    /// </summary>
    public HitQuality EvaluateHit()
    {
        float diff = Mathf.Abs(Time.time - lastBeatTime);
        Debug.Log($"EvaluateHit: diff={diff:F3}s, lastBeat={lastBeatTime:F3}, now={Time.time:F3}");

        if (diff <= beatWindowPerfect)
        {
            Debug.Log("-> Perfect");
            return HitQuality.Perfect;
        }
        if (diff <= beatWindowGreat)
        {
            Debug.Log("-> Great");
            return HitQuality.Great;
        }
        if (diff <= beatWindowGood)
        {
            Debug.Log("-> Good");
            return HitQuality.Good;
        }
        Debug.Log("-> Bad");
        return HitQuality.Bad;
    }
}
