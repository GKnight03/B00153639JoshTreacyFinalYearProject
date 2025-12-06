using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Linq;

public class AnimatorBuilder
{
    [MenuItem("Tools/Build Goku Animator")]
    public static void BuildAnimator()
    {
        // 1. Auto-search for ALL AnimationClips anywhere in the project
        string[] guids = AssetDatabase.FindAssets("t:AnimationClip");

        AnimationClip idle = null;
        AnimationClip punch = null;
        AnimationClip kick = null;
        AnimationClip powerUp = null;
        AnimationClip walk = null; // NEW: try to find walk/run clip

        // 2. Try matching animation names intelligently
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);

            string name = clip.name.ToLower();

            if (name.Contains("idle"))
                idle = clip;

            if (name.Contains("punch") || name.Contains("attack"))
                punch = clip;

            if (name.Contains("kick"))
                kick = clip;

            if (name.Contains("power") || name.Contains("charge"))
                powerUp = clip;

            if (name.Contains("walk") || name.Contains("run"))
                walk = clip;
        }

        // 3. Validate animations found
        if (idle == null || punch == null || kick == null)
        {
            Debug.LogError("Missing animations! Idle, Punch, and Kick must exist somewhere in the project.");
            return;
        }

        // 4. Create controller
        string controllerPath = "Assets/GokuController.controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        controller.AddParameter("Punch", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Kick", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("PowerUp", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float); // NEW: Speed parameter to drive Walk/Idle transitions

        // 5. Build states
        var root = controller.layers[0].stateMachine;

        var idleState = root.AddState("Idle");
        idleState.motion = idle;

        var punchState = root.AddState("Punch");
        punchState.motion = punch;

        var kickState = root.AddState("Kick");
        kickState.motion = kick;

        AnimatorState walkState = null;
        if (walk != null)
        {
            walkState = root.AddState("Walk");
            walkState.motion = walk;
        }

        var powerUpState = root.AddState("PowerUp");
        powerUpState.motion = powerUp;

        root.defaultState = idleState;

        // 6. Transitions
        // Idle -> Punch/Kick/PowerUp
        idleState.AddTransition(punchState).AddCondition(AnimatorConditionMode.If, 0, "Punch");
        idleState.AddTransition(kickState).AddCondition(AnimatorConditionMode.If, 0, "Kick");

        if (powerUp != null)
            idleState.AddTransition(powerUpState).AddCondition(AnimatorConditionMode.If, 0, "PowerUp");

        // NEW: Idle <-> Walk transitions driven by Speed
        if (walkState != null)
        {
            var idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            idleToWalk.hasExitTime = false;
            idleToWalk.duration = 0.1f;

            var walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            walkToIdle.hasExitTime = false;
            walkToIdle.duration = 0.1f;
        }

        // Return to Idle for attack states
        var punchToIdle = punchState.AddTransition(idleState);
        punchToIdle.hasExitTime = true;
        punchToIdle.exitTime = 1f; // wait until the animation has played through
        punchToIdle.duration = 0f;

        var kickToIdle = kickState.AddTransition(idleState);
        kickToIdle.hasExitTime = true;
        kickToIdle.exitTime = 1f;
        kickToIdle.duration = 0f;

        if (powerUp != null)
        {
            var powerToIdle = powerUpState.AddTransition(idleState);
            powerToIdle.hasExitTime = true;
            powerToIdle.exitTime = 1f;
            powerToIdle.duration = 0f;
        }

        Debug.Log("Goku Animator built successfully! Saved at: " + controllerPath);
    }
}
