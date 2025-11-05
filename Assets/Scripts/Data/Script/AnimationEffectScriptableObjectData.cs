using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Animation Effect Data", order = 1)]
public class AnimationEffectScriptableObjectData : ScriptableObject
{
    [SerializeField]
    public List<GameDefine.AnimationEffectData> mAnimationEffectDataList;
}