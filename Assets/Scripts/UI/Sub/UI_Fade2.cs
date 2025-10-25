using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Fade2 : BaseSubUI
{
    private readonly float CNFMKHGIJBH;
    private readonly float PPKMPEPIPEH;
    private AnimationCurve JPCCJJBBNJP;
    private AnimationCurve NGPCFANOKBP;
    private readonly float AGCPCFENINN;
    private readonly float JCOLIPEMHEB;
    private UITexture LHBJCMOBJLN;

    public override void Awake()
    {
        UI_AnimationCurve pUVar1;
        AnimationCurve pDVar2;
        Transform pTVar3;
        UITexture this_00;
        GameObject this_01;
        List<AnimationCurve> this_02;

        base.Awake();
        pUVar1 = this.GetComponent<UI_AnimationCurve>();
        this_02 = pUVar1.mAnimationCurves;
        pDVar2 = this_02[0];
        this.JPCCJJBBNJP = pDVar2;
        pDVar2 = this_02[1];
        this.NGPCFANOKBP = pDVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Texture");
        this_00 = pTVar3.GetComponent<UITexture>();
        this.LHBJCMOBJLN = this_00;
        this_01 = this_00.gameObject;
        this_01.SetActive(false);
        return;
    }

    public UI_Fade2()
    {
        this.CNFMKHGIJBH = 0.3f;
        this.PPKMPEPIPEH = 0.4f;
        this.AGCPCFENINN = 50.0f;
        this.JCOLIPEMHEB = 0.1f;
    }

    public void Play(bool DJKLBGNIECK, Action ACNMKHLKKMF)
    {
        IEnumerator routine;
        AnimationCurve GDONNLOPPGK;
        float PDIPMLKLOCC;

        if (DJKLBGNIECK)
        {
            GDONNLOPPGK = this.JPCCJJBBNJP;
            PDIPMLKLOCC = this.CNFMKHGIJBH;
        }
        else
        {
            GDONNLOPPGK = this.NGPCFANOKBP;
            PDIPMLKLOCC = this.PPKMPEPIPEH;
        }
        routine = this.PlayAni(ACNMKHLKKMF, GDONNLOPPGK, PDIPMLKLOCC);
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator PlayAni(Action onFinish, AnimationCurve animationCurve, float durationTime)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float HBAHFLFAAEH = 0;
        float JICOEPHEHND = 0;

        Rect LNENGBAHBKI;
        Rect LNENGBAHBKI_00;
        GameObject pGVar1;
        Action this_00;
        UITexture pUVar2;
        UI_Fade2 pUVar3;
        float fVar4;
        float fVar5;
        float fVar6;
        Rect uStack_50;

        pUVar3 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                fVar5 = HBAHFLFAAEH;
                if ((pUVar3.AGCPCFENINN) <= (fVar5))
                {
                    pUVar2 = pUVar3.LHBJCMOBJLN;
                    uStack_50 = new();
                    Inlined.FUN_026676e8(0, 0, fVar5, fVar5, ref uStack_50);
                    LNENGBAHBKI = uStack_50;
                    pUVar2.uvRect = LNENGBAHBKI;
                }
                else if (fVar5 <= pUVar3.JCOLIPEMHEB)
                {
                    pGVar1 = pUVar3.LHBJCMOBJLN.gameObject;
                    pGVar1.SetActive(false);
                }
                fVar5 = JICOEPHEHND;
                if ((durationTime) <= (fVar5))
                {
                    this_00 = onFinish;
                    if ((this_00) == (null))
                    {
                        yield break;
                    }
                    this_00.Invoke();
                    this_00 = null;
                    yield break;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    this_00 = null;
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pGVar1 = pUVar3.LHBJCMOBJLN.gameObject;
                pGVar1.SetActive(true);
                fVar5 = 0.0f;
                JICOEPHEHND = 0.0f;
                HBAHFLFAAEH = 0.0f;
            }
            fVar4 = Time.deltaTime;
            JICOEPHEHND = (fVar5) + (fVar4);
            fVar6 = pUVar3.AGCPCFENINN;
            fVar5 = animationCurve.Evaluate(((fVar5) + (fVar4)) / (durationTime));
            fVar4 = ((fVar6) * (fVar5)) + (pUVar3.JCOLIPEMHEB);
            HBAHFLFAAEH = fVar4;
            pUVar2 = pUVar3.LHBJCMOBJLN;
            fVar5 = ((fVar4) + (-(1.0f))) * (-(0.5f));
            uStack_50 = new();
            Inlined.FUN_026676e8(fVar5, fVar5, fVar4, fVar4, ref uStack_50);
            LNENGBAHBKI_00 = uStack_50;
            pUVar2.uvRect = LNENGBAHBKI_00;
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF;
            continue;
        }
    }
}