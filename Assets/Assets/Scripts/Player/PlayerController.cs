using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

public class PlayerController : MonoBehaviour
{
    private Animator animator;

    // Optional InputActions (new Input System)
    public InputAction punchAction;
    public InputAction kickAction;
    public InputAction moveAction; // Vector2

    // Movement settings
    public float moveSpeed = 3f;
    public float rotateSpeed = 10f;
    public CharacterController characterController;
    public Transform cameraTransform;

    // Alternation for spacebar
    private bool nextIsPunch = true;

    // New: guard to avoid overlapping attack monitors
    private bool isMonitoringAttack = false;

    // New: whether movement is relative to camera facing
    public bool cameraRelative = true;

    void Start()
    {
        animator = GetComponent<Animator>();

        // try to auto-assign components if not provided
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        // ensure we always have a camera reference for camera-relative movement
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void OnEnable()
    {
        punchAction?.Enable();
        kickAction?.Enable();
        moveAction?.Enable();
    }

    void OnDisable()
    {
        punchAction?.Disable();
        kickAction?.Disable();
        moveAction?.Disable();
    }

    void Update()
    {
        // --- Action input handling (punch/kick) ---
        bool punchPressed = false;
        bool kickPressed = false;

        // If explicit InputActions are provided, use them (no alternation)
        if (punchAction != null && punchAction.enabled && punchAction.WasPressedThisFrame())
            punchPressed = true;
        if (kickAction != null && kickAction.enabled && kickAction.WasPressedThisFrame())
            kickPressed = true;

        // If no action bindings were used, fall back to keyboard handling.
        // Spacebar alternates between punch and kick.
        if (!punchPressed && !kickPressed)
        {
            bool spacePressed = false;
            if (Keyboard.current != null)
                spacePressed = Keyboard.current.spaceKey.wasPressedThisFrame;
            else
                spacePressed = UnityEngine.Input.GetKeyDown(KeyCode.Space);

            if (spacePressed)
            {
                if (nextIsPunch) punchPressed = true; else kickPressed = true;
                nextIsPunch = !nextIsPunch;
            }
        }

        // Also allow direct keypresses to trigger specific actions (optional)
        if (!punchPressed && !kickPressed)
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.leftShiftKey.wasPressedThisFrame) kickPressed = true;
            }
            else
            {
                if (UnityEngine.Input.GetKeyDown(KeyCode.LeftShift)) kickPressed = true;
            }
        }

        if (punchPressed && animator != null)
        {
            if (!isMonitoringAttack) StartCoroutine(PlayAttackAndSync("Punch"));
        }

        if (kickPressed && animator != null)
        {
            if (!isMonitoringAttack) StartCoroutine(PlayAttackAndSync("Kick"));
        }

        // --- Movement handling ---
        Vector2 rawInput = Vector2.zero;
        bool usedMoveAction = false;

        // Try configured InputAction first, but only if it actually returns input.
        if (moveAction != null && moveAction.enabled)
        {
            rawInput = moveAction.ReadValue<Vector2>();
            if (rawInput.sqrMagnitude > 0.000001f)
                usedMoveAction = true;
            else
                rawInput = Vector2.zero; // fall through to keyboard fallback
        }

        // Fallback to keyboard input (new Input System) or legacy key checks.
        if (!usedMoveAction)
        {
            if (Keyboard.current != null)
            {
                float x = 0f;
                float y = 0f;
                if (Keyboard.current.aKey.isPressed) x -= 1f;
                if (Keyboard.current.dKey.isPressed) x += 1f;
                if (Keyboard.current.wKey.isPressed) y += 1f;
                if (Keyboard.current.sKey.isPressed) y -= 1f;
                rawInput = new Vector2(x, y);
            }
            else
            {
                // Legacy fallback: direct WASD key checks (robust) before trying Input axes
                float x = 0f;
                float y = 0f;
                if (UnityEngine.Input.GetKey(KeyCode.A)) x -= 1f;
                if (UnityEngine.Input.GetKey(KeyCode.D)) x += 1f;
                if (UnityEngine.Input.GetKey(KeyCode.W)) y += 1f;
                if (UnityEngine.Input.GetKey(KeyCode.S)) y -= 1f;

                // If no direct keys detected, use Input axes as a last resort
                if (Mathf.Approximately(x, 0f) && Mathf.Approximately(y, 0f))
                {
                    x = UnityEngine.Input.GetAxisRaw("Horizontal");
                    y = UnityEngine.Input.GetAxisRaw("Vertical");
                }

                rawInput = new Vector2(x, y);
            }
        }

        // === MOVEMENT EXECUTION ===
        Vector3 moveDir = Vector3.zero;
        if (rawInput.sqrMagnitude > 0.0001f)
        {
            // Calculate movement direction relative to camera or player
            Vector3 camForward;
            Vector3 camRight;

            if (cameraRelative && cameraTransform != null)
            {
                // Project camera axes onto XZ plane for horizontal movement
                camForward = cameraTransform.forward;
                camRight = cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();
            }
            else
            {
                // Use player's facing direction
                camForward = transform.forward;
                camRight = transform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();
            }

            Vector3 desired = (camRight * rawInput.x + camForward * rawInput.y);
            float inputMagnitude = Mathf.Clamp01(desired.magnitude);

            // movement
            moveDir = desired.normalized * moveSpeed * inputMagnitude * Time.deltaTime;

            // move via CharacterController if available (handles collisions), otherwise move transform
            if (characterController != null)
            {
                characterController.Move(moveDir);
            }
            else
            {
                transform.position += moveDir;
            }

            // smooth rotate to movement direction (keep upright)
            Vector3 lookDir = desired;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
            }

            // update animator Speed parameter if present
            if (animator != null && AnimatorHasParameter("Speed"))
                animator.SetFloat("Speed", inputMagnitude * moveSpeed);
        }
        else
        {
            // no input -> ensure animator speed goes to zero
            if (animator != null && AnimatorHasParameter("Speed"))
                animator.SetFloat("Speed", 0f);
        }
    }

    /// <summary>
    /// Plays attack animation synchronized to BeatManager timing.
    /// Adjusts animator speed so attack plays in one beat interval.
    /// </summary>
    System.Collections.IEnumerator PlayAttackAndSync(string attackStateName)
    {
        if (animator == null) yield break;
        isMonitoringAttack = true;

        // Disable root motion during attack to prevent unwanted transform shifts
        bool originalApplyRootMotion = animator.applyRootMotion;
        animator.applyRootMotion = false;

        // Get clip length and desired duration (one beat interval)
        float clipLength = GetClipLengthForState(attackStateName);
        float desiredDuration = clipLength;
        if (BeatManager.Instance != null && BeatManager.Instance.bpm > 0f)
            desiredDuration = 60f / BeatManager.Instance.bpm;

        if (desiredDuration <= 0f) desiredDuration = clipLength;

        // Scale animator speed to fit attack within one beat
        float newSpeed = clipLength / desiredDuration;
        newSpeed = Mathf.Clamp(newSpeed, 0.25f, 4f); // keep within reasonable bounds

        float originalSpeed = animator.speed;
        animator.speed = newSpeed;

        // Trigger attack animation
        animator.SetTrigger(attackStateName);

        // Wait a frame to let the animator consume the trigger
        yield return null;

        // Wait until animator enters the attack state (with a safety cap)
        int tries = 0;
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        while (!info.IsName(attackStateName) && tries < 60)
        {
            yield return null;
            tries++;
            info = animator.GetCurrentAnimatorStateInfo(0);
        }

        // If we entered the state, wait until the animation finishes (normalizedTime >= 1)
        if (info.IsName(attackStateName))
        {
            while (animator.GetCurrentAnimatorStateInfo(0).IsName(attackStateName) &&
                   animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                yield return null;
            }
        }
        else
        {
            // If we never entered the named state, wait a short fallback time equal to desiredDuration
            yield return new WaitForSeconds(desiredDuration);
        }

        // Restore original animator settings
        animator.speed = originalSpeed;
        animator.applyRootMotion = originalApplyRootMotion;

        // Snap to ground to prevent sinking from animation artifacts
        SnapToGround();

        // Return to Walk or Idle based on current movement
        string targetState = "Idle";
        bool hasWalk = HasWalkOrRunClip();
        float currentSpeed = (AnimatorHasParameter("Speed") ? animator.GetFloat("Speed") : 0f);
        if (hasWalk && currentSpeed > 0.1f) targetState = "Walk";

        // Force return to target state (use CrossFade then fallback to Play)
        if (animator != null)
        {
            try { animator.CrossFade(targetState, 0.05f); }
            catch { animator.Play(targetState, 0, 0f); }
        }

        // small buffer
        yield return null;
        isMonitoringAttack = false;
    }

    /// <summary>
    /// Raycasts down to find ground and snaps character to it.
    /// Prevents character from sinking after animations that shift Y position.
    /// </summary>
    void SnapToGround()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        Ray ray = new Ray(origin, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, 5f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (characterController != null)
            {
                // Account for CharacterController height/center offset
                float bottomOffset = (characterController.height * 0.5f) - characterController.center.y;
                Vector3 pos = transform.position;
                pos.y = hit.point.y + bottomOffset;
                transform.position = pos;
            }
            else
            {
                Vector3 pos = transform.position;
                pos.y = hit.point.y;
                transform.position = pos;
            }
        }
    }

    /// <summary>
    /// Finds animation clip length by matching state name to clip name.
    /// </summary>
    float GetClipLengthForState(string stateName)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return 1f;
        var clips = animator.runtimeAnimatorController.animationClips;
        if (clips == null || clips.Length == 0) return 1f;

        string s = stateName.ToLower();
        foreach (var c in clips)
        {
            if (c == null || string.IsNullOrEmpty(c.name)) continue;
            string n = c.name.ToLower();
            if (n.Contains(s))
                return Mathf.Max(0.01f, c.length);
        }

        // fallback: return first clip length
        return Mathf.Max(0.01f, clips[0].length);
    }

    /// <summary>
    /// Checks if animator has Walk or Run animation clips.
    /// </summary>
    bool HasWalkOrRunClip()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;
        var clips = animator.runtimeAnimatorController.animationClips;
        if (clips == null || clips.Length == 0) return false;
        foreach (var c in clips)
        {
            if (string.IsNullOrEmpty(c.name)) continue;
            string n = c.name.ToLower();
            if (n.Contains("walk") || n.Contains("run")) return true;
        }
        return false;
    }

    bool AnimatorHasParameter(string paramName)
    {
        if (animator == null) return false;
        foreach (var p in animator.parameters)
            if (p.name == paramName) return true;
        return false;
    }
}
