using System.Collections.Generic;
using UnityEngine;

public class UI_AnimationCurve : MonoBehaviour
{
    public List<AnimationCurve> mAnimationCurves;

    public UI_AnimationCurve()
    {
        this.mAnimationCurves = new();
    }
}