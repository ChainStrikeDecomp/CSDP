using MiniJSON;
using System;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static Unity.VisualScripting.Member;

public class RelinkSimpleAnimation
{
    public static void LinkAnimationsForAsset_FromDump(AnimatorController controller, string body)
    {
        var content = Json.Deserialize(body) as Dictionary<string, object>;
        foreach(var st in controller.layers[0].stateMachine.states)
        {
            var state = st.state;
            if (content.ContainsKey(state.name))
            {
                var targetAsset = content[state.name] as string;
                if (targetAsset == "No motion exists")
                {
                    Debug.Log($"Skipping state {state.name} as no motion exists in dump asset for this state.");
                }
                else if (targetAsset == "No motion found")
                {
                    Debug.LogError($"Skipping state {state.name} - a motion exists for this state but it was not found in matching dump folder.");
                }
                else if (targetAsset != null)
                {
                    if (!SetStateAnimation(targetAsset, state, true))
                    {
                        throw new Exception($"Cannot relink animation for state {state.name} as the linking process failed.");
                    }
                    else
                    {
                        Debug.Log($"Successfully re-linked animation for state {state.name} with asset {content[state.name]}");
                    }
                }
            }
            else
            {
                Debug.LogError($"No animation provided in dump for state {state.name}");
            }
        }
    }

    public static void LinkAnimationsForAsset_Internal(string source, AnimatorController controller)
    {
        Debug.Log($"Will relink animations on controller {controller.name}");

        if (controller.layers[0].stateMachine.states.Length != 1)
        {
            throw new Exception($"Cannot relink animation for controller {controller.name} as it is non-simple.");
        }

        if (!SetStateAnimation(source, controller.layers[0].stateMachine.states[0].state))
        {
            throw new Exception($"Cannot relink animation for controller {controller.name} as the linking process failed.");
        }
    }

    private static bool SetStateAnimation(string source, AnimatorState state, bool force = false)
    {
        if (state.motion != null && !force)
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