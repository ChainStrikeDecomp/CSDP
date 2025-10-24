using System;
using UnityEngine;

[Serializable]
public class ShaderEffect
{
    public AnimationCurve mAnimationCurve;
    public float mDuration;
    public float mFrom;
    public float mTo;
    public string mPropertyName;
    protected float mPlayTime;
    protected Pawn mPawn;
    protected bool mPlay;
    protected int mIDProperty;

    public ShaderEffect()
    {
        Keyframe[] keys;
        AnimationCurve this_00;
        Keyframe local_90;
        Keyframe local_50;

        keys = new Keyframe[2];
        local_50 = new(0.0f, 0.0f, 0.0f, 1.0f);
        keys[0] = local_50;
        local_90 = new(1.0f, 1.0f, 1.0f, 0.0f);
        keys[1] = local_90;
        this_00 = new(keys);
        this.mAnimationCurve = this_00;
        this.mDuration = 1.0f;
        this.mTo = 1.0f;
        this.mPropertyName = "_DissolveVal";
    }

    public void Init(Pawn AJJEPFPPHON)
    {
        int iVar1;
        this.mPawn = AJJEPFPPHON;
        iVar1 = Shader.PropertyToID(this.mPropertyName);
        this.mIDProperty = iVar1;
        return;
    }

    public void Play()
    {
        this.mPlayTime = 0.0f;
        this.mPlay = true;
        return;
    }
}