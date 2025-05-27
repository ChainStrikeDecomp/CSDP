using System.Collections.Generic;
using UnityEngine;

public class AnimationEffectScriptableObjectData : ScriptableObject
{
    [SerializeField]
    public List<GameDefine.AnimationEffectData> mAnimationEffectDataList;
}