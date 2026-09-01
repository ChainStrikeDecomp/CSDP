using System;
using UnityEngine;

[ExecuteInEditMode]
public class UPSpriteAnimation : UISpriteAnimation
{
    [HideInInspector]
    [SerializeField]
    protected float mTerm;
    private float KPNDGCGAONP;
    protected float EKGCJEHIGLL;

    // IDACADBEKMA == mSprite
    // DCPFIBBKCND == mDelta
    // CNGCLHLFBJF == mActive
    // OFFBIDDJHEF == mSpriteNames

    public new void Start()
    {
        UISprite pUVar1;
        float fVar2;

        base.Start();
        pUVar1 = this.mSprite;
        this.EKGCJEHIGLL = this.mTerm;
        fVar2 = pUVar1.alpha;
        this.KPNDGCGAONP = fVar2;
        return;
    }

    public new void Update()
    {
        int iVar1;
        bool cVar2;
        int iVar4;
        string LNENGBAHBKI;
        UISprite pUVar5;
        float fVar6;
        float fVar7;

        if ((this.mActive) != (false))
        {
            iVar4 = this.mSpriteNames.Count;
            if ((((1) < (iVar4)) && Application.isPlaying && ((0) < (this.mFPS))))
            {
                pUVar5 = this.mSprite;
                if ((this.EKGCJEHIGLL) <= (0.0))
                {
                    pUVar5.alpha = KPNDGCGAONP;
                    fVar7 = this.mDelta;
                    fVar6 = RealTime.deltaTime;
                    fVar6 = Mathf.Min(1.0f, fVar6);
                    fVar7 = (fVar7) + (fVar6);
                    this.mDelta = fVar7;
                    fVar6 = (1.0f) / (this.mFPS);
                    if ((fVar6) < (fVar7))
                    {
                        do
                        {
                            fVar7 = (fVar7) - (fVar6);
                            if ((fVar6) <= (0.0f))
                            {
                                fVar7 = 0.0f;
                            }
                            iVar1 = (this.frameIndex) + (1);
                            this.mDelta = fVar7;
                            this.frameIndex = iVar1;
                            iVar4 = this.mSpriteNames.Count;
                            if ((iVar1) < (iVar4))
                            {
                                cVar2 = this.mActive;
                            }
                            else
                            {
                                cVar2 = this.mLoop;
                                this.frameIndex = 0;
                                this.mActive = cVar2;
                                this.EKGCJEHIGLL = this.mTerm;
                            }
                            if ((cVar2) != false)
                            {
                                pUVar5 = this.mSprite;
                                LNENGBAHBKI = this.mSpriteNames[this.frameIndex];
                                pUVar5.spriteName = LNENGBAHBKI;
                                if ((this.mSnap) != (false))
                                {
                                    pUVar5 = this.mSprite;
                                    pUVar5.MakePixelPerfect();
                                }
                            }
                            fVar7 = this.mDelta;
                        } while ((fVar6) < (fVar7));
                    }
                }
                else
                {
                    pUVar5.alpha = 0;
                    fVar7 = this.EKGCJEHIGLL;
                    fVar6 = Time.deltaTime;
                    this.EKGCJEHIGLL = (fVar7) - (fVar6);
                }
            }
        }
        return;
    }

}