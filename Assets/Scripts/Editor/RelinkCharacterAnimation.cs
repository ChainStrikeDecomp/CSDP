// this is a tool which links the animation controller for a given character back to its actual animations.
// it's a game-specific script.

using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class RelinkCharacterAnimation
{
    public static void LinkAnimationsForCharacterAsset_Internal(AnimatorController controller)
    {
        Debug.Log($"Will relink animations on controller {controller.name}");

        var characterName = controller.name.Split("_")[0];
        if (characterName == "emperor10") characterName = "emperor00";

        if (controller.name.EndsWith("_lobby_controller"))
        {
            foreach (var state in controller.layers[0].stateMachine.states)
            {
                SetCharacterStateAnimation(state.state, characterName, "lobby", "");
            }
        }
        else if (controller.name.EndsWith("_camera_controller"))
        {
            foreach (var state in controller.layers[0].stateMachine.states)
            {
                SetCharacterStateAnimation(state.state, characterName, "", "_camera");
            }
        }
        else if (controller.name.EndsWith("_controller"))
        {
            foreach (var state in controller.layers[0].stateMachine.states)
            {
                if (!SetCharacterStateAnimation(state.state, characterName, "", ""))
                {
                    if (state.state.name == "cooperation_move" && SetCharacterStateAnimation(state.state, characterName, "", "", "cooperation"))
                    {
                        Debug.Log($"Character {characterName} used cooperation clip instead of cooperation_move");
                    }
                    else if (state.state.name == "cooperation_move" && SetCharacterStateAnimation(state.state, characterName, "", "", "jump"))
                    {
                        Debug.Log($"Character {characterName} used jump clip instead of cooperation_move");
                    }
                    else if (state.state.name == "cooperation_attack" && SetCharacterStateAnimation(state.state, characterName, "", "", "jumpattack"))
                    {
                        Debug.Log($"Character {characterName} used jumpattack clip instead of cooperation_move");
                    }
                }
            }
        }
        else
        {
            Debug.LogWarning("Current selection is not a character controller!!");
        }
    }

    [MenuItem("CSDP/Animation/Relink Character")]

    public static void LinkAnimationsForCharacterAsset()
    {
        var selection = Selection.activeObject;
        if (selection is AnimatorController controller)
        {
            LinkAnimationsForCharacterAsset_Internal(controller);
        }
        else
        {
            Debug.LogWarning("Current selection is not an animation controller!!");
        }
    }

    private static bool SetCharacterStateAnimation(AnimatorState state, string character, string prefix, string suffix, string nameOverride = "")
    {
        var animationName = !string.IsNullOrEmpty(nameOverride) ? nameOverride : state.name;

        if (state.motion != null)
        {
            Debug.LogWarning($"Skipping state {state.name} for {character} as it is already set to {state.motion.name}");
            return true;
        }

        var clip = Resources.Load<AnimationClip>($"char/animation/{character}/c_a_{character}_{prefix}{animationName}{suffix}");
        if (clip == null)
        {
            // try without the prefix
            clip = Resources.Load<AnimationClip>($"char/animation/{character}/c_a_{character}_{animationName}{suffix}");
            if (clip == null)
            {
                Debug.LogWarning($"No animation clip could be found for state {state.name} for character {character}.");
                return false;
            }
        }

        state.motion = clip;
        Debug.Log($"Successfully set motion on state {state.name} to {clip.name}.");
        return true;
    }
}