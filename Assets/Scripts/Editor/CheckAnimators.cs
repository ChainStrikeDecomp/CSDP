using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class CheckAnimators
{
    [MenuItem("CSDP/Check Char and FX Animators")]
    public static void Check()
    {
        CheckDir("char/animation/controller");
        CheckDir("fx/animation");
        CheckDir("fx/animation/ui");
    }

    private static void CheckDir(string dir)
    {
        var directory = Application.dataPath + "/Resources/" + dir;
        foreach (var file in Directory.GetFiles(directory))
        {
            if (file.EndsWith(".controller"))
            {
                var fn = dir + file.Split(dir)[^1].Split(".")[0].Replace("\\", "/");
                var rsc = Resources.Load<AnimatorController>(fn);
                var missingCount = CheckAnimator(rsc);
                if (missingCount != 0)
                {
                    Debug.LogError($"{fn}::{missingCount}");
                }
            }
        }
    }

    private static int CheckAnimator(AnimatorController rsc)
    {
        var count = 0;
        foreach (var state in rsc.layers[0].stateMachine.states)
        {
            if (state.state.motion == null)
            {
                count++;
            }
        }
        return count;
    }
}