using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class RelinkSimpleAnimation
{
    public static void LinkAnimationsForAsset_Internal(string source, AnimatorController controller)
    {
        Debug.Log($"Will relink animations on controller {controller.name}");

        if (controller.layers[0].stateMachine.states.Length != 1)
        {
            Debug.LogError($"Cannot relink animation for controller {controller.name} as it is non-simple.");
            return;
        }

        if (!SetStateAnimation(source, controller.layers[0].stateMachine.states[0].state))
        {
            Debug.LogError($"Cannot relink animation for controller {controller.name} as the linking process failed.");
            return;
        }
    }

    private static bool SetStateAnimation(string source, AnimatorState state)
    {
        if (state.motion != null)
        {
            Debug.LogWarning($"Skipping state {state.name} for {source} as it is already set to {state.motion.name}");
            return false;
        }

        var clip = Resources.Load<AnimationClip>(source);
        if (clip == null)
        {
            Debug.LogError($"No animation clip could be found for state {state.name} for animation {source}.");
            return false;
        }

        state.motion = clip;
        Debug.Log($"Successfully set motion on state {state.name} to {clip.name}.");
        return true;
    }
}