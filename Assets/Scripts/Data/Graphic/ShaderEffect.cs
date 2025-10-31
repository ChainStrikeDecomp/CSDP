using System;
using System.Collections.Generic;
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

    public bool IsPlaying()
    {
        return this.mPlay;
    }

    public void Tick(float CKFEIBPGKEP)
    {
        float JGFEFMGJIAI;
        float fVar1;
        if ((this.mPlay) != (false))
        {
            fVar1 = (this.mPlayTime) + (CKFEIBPGKEP);
            JGFEFMGJIAI = (fVar1) / (this.mDuration);
            this.mPlayTime = fVar1;
            if ((1.0) <= (JGFEFMGJIAI))
            {
                JGFEFMGJIAI = 1.0f;
                this.mPlay = false;
            }
            this.UpdateMaterial(JGFEFMGJIAI);
            return;
        }
        return;
    }

    public void UpdateMaterial(float JGFEFMGJIAI)
    {
        int iVar1;
        List<SkinnedMeshRenderer> this_00;
        SkinnedMeshRenderer this_01;
        Material this_02;
        int index;
        float fVar2;
        float b;
        float a;

        fVar2 = this.mAnimationCurve.Evaluate(JGFEFMGJIAI);
        a = this.mFrom;
        b = this.mTo;
        fVar2 = Mathf.Lerp(a, b, fVar2);
        this_00 = this.mPawn.GetMeshRendererList();
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_01 = this_00[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_02 = this_01.material;
            this_02.SetFloat(this.mIDProperty, fVar2);
            index = (index) + (1);
        }
    }
}