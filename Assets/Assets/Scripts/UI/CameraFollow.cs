using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 1.5f, -3.5f); // closer to Goku
    public float smooth = 5f;

    [Header("Orbit Controls")]
    public bool enableOrbit = true;
    public float orbitSensitivity = 0.05f;  // Reduced from 0.15f for less jarring movement
    public float minPitch = -30f;
    public float maxPitch = 60f;
    public float minDistance = 2f;          // minimum zoom distance
    public float maxDistance = 8f;          // maximum zoom distance (reduced from 15)

    [Header("Skinned Mesh / Bone Follow")]
    public bool followRootIfSkinned = true;
    public string followBoneName = "";

    // internal orbit state
    float yaw;
    float pitch;
    float distance;

    void Awake()
    {
        if (target != null)
            ResolveTarget();

        // initialize spherical coordinates from offset
        distance = offset.magnitude;
        // compute yaw/pitch from offset vector
        if (distance > 0.0001f)
        {
            Vector3 dir = offset / distance; // normalized
            // compute yaw/pitch from offset vector
            // offset = (0, 2, -6) means behind and above, so yaw should point backward
            yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            pitch = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;
        }
    }

    void ResolveTarget()
    {
        if (target == null) return;

        // If target sits under an Animator (typical for skinned characters), resolve a better follow target
        Animator animator = target.GetComponentInParent<Animator>();
        if (animator == null) return;

        // Try follow a specific bone if requested
        if (!string.IsNullOrEmpty(followBoneName))
        {
            // Try HumanBodyBones enum parse first (useful for humanoid rigs "Hips", "Head", etc.)
            HumanBodyBones boneEnum;
            if (System.Enum.TryParse<HumanBodyBones>(followBoneName, true, out boneEnum))
            {
                Transform boneT = animator.GetBoneTransform(boneEnum);
                if (boneT != null)
                {
                    target = boneT;
                    return;
                }
            }

            // Fallback: deep-search by name under the animator root
            Transform found = FindDeepChild(animator.transform, followBoneName);
            if (found != null)
            {
                target = found;
                return;
            }
        }

        // If no bone requested (or not found) optionally follow the animator root to track character movement
        if (followRootIfSkinned)
        {
            target = animator.transform;
        }
    }

    // recursive search for a child transform by name
    Transform FindDeepChild(Transform parent, string name)
    {
        if (parent.name == name) return parent;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            Transform found = FindDeepChild(child, name);
            if (found != null) return found;
        }
        return null;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: target is null. Disabling.");
            enabled = false;
            return;
        }

        // Orbit handling (right mouse drag)
        if (enableOrbit)
        {
            bool rightPressed = false;
            Vector2 delta = Vector2.zero;

            // New Input System
            if (Mouse.current != null)
            {
                rightPressed = Mouse.current.rightButton.isPressed;
                if (rightPressed)
                    delta = Mouse.current.delta.ReadValue();
            }
            else
            {
                // Legacy fallback
                rightPressed = UnityEngine.Input.GetMouseButton(1);
                if (rightPressed)
                    delta = new Vector2(UnityEngine.Input.GetAxis("Mouse X"), UnityEngine.Input.GetAxis("Mouse Y"));
            }

            if (rightPressed)
            {
                // invert Y so dragging up rotates up
                yaw += delta.x * orbitSensitivity;
                pitch -= delta.y * orbitSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }
        }

        // Clamp distance so camera doesn't clip through character or get too far
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        // compute desired position from spherical coords (yaw/pitch/distance)
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desired = target.position + rot * (Vector3.forward * -distance);

        // smooth position
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);

        // always look at target (slightly offset if you want)
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
