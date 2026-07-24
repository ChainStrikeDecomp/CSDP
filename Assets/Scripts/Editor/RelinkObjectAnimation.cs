// this is a tool which links the animation controller for a given character back to its actual animations.
// it's a game-specific script.

using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class RelinkObjectCharacterAnimation
{
    [MenuItem("CSDP/Animation/Relink Object")]

    public static void LinkAnimationsForObjectAsset()
    {
        var selection = Selection.activeObject;
        if (selection is AnimatorController controller)
        {
            Debug.Log($"Will relink animations on controller {controller.name}");

            var characterName = controller.name.Replace("_controller", "");

            if (controller.name.EndsWith("_controller"))
            {
                foreach (var state in controller.layers[0].stateMachine.states)
                {
                    SetObjectStateAnimation(state.state, characterName, "", "");
                }
            }
            else
            {
                Debug.LogWarning("Current selection is not an object controller!!");
            }
        }
        else
        {
            Debug.LogWarning("Current selection is not an animation controller!!");
        }
    }

    private static bool SetObjectStateAnimation(AnimatorState state, string character, string prefix, string suffix, string nameOverride = "")
    {
        var animationName = !string.IsNullOrEmpty(nameOverride) ? nameOverride : state.name;

        if (state.motion != null)
        {
            Debug.LogWarning($"Skipping state {state.name} for {character} as it is already set to {state.motion.name}");
            return true;
        }

        var clip = Resources.Load<AnimationClip>($"object/animation/{character}/o_a_{character}_{prefix}{animationName}{suffix}");
        if (clip == null)
        {
            // try without the prefix
            clip = Resources.Load<AnimationClip>($"object/animation/{character}/o_a_{character}_{animationName}{suffix}");
            if (clip == null)
            {
                Debug.LogError($"No animation clip could be found for state {state.name} for character {character}.");
                return false;
            }
        }

        state.motion = clip;
        Debug.Log($"Successfully set motion on state {state.name} to {clip.name}.");
        return true;
    }
}