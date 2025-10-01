using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIAnimationEvent : MonoBehaviour
{
    [SerializeField]
    private List<UIPlayTween> mPlayTweens;
    [SerializeField]
    private List<UITweener> mTweeners;
    [SerializeField]
    private List<ParticleSystem> mParticles;
    private Dictionary<string, Action> EEHBHJEPIMB;

    public UIAnimationEvent()
    {
        List<UIPlayTween> this_00;
        List<UITweener> this_01;
        List<ParticleSystem> this_02;
        Dictionary<string, Action> this_03;

        this_00 = new();
        this.mPlayTweens = this_00;
        this_01 = new();
        this.mTweeners = this_01;
        this_02 = new();
        this.mParticles = this_02;
        this_03 = new();
        this.EEHBHJEPIMB = this_03;
    }

    public void Awake()
    {
        bool bVar1;
        int iVar2;
        Animation pUVar3;
        Animator pUVar4;
        string pSVar4;
        UITweener[] pUVar5;
        ParticleSystem pDVar7;
        int iVar8;
        UITweener pUVar9;
        uint uVar10;

        pUVar3 = this.GetComponent<Animation>();
        bVar1 = pUVar3 == null;
        if (bVar1)
        {
            pUVar4 = this.GetComponent<Animator>();
            bVar1 = pUVar4 == null;
            if (bVar1)
            {
                pSVar4 = this.name;
                pSVar4 = UtilityClass.StrFormat("UPAnimationTween({0}) : Animation and animator do not exist.", pSVar4);
                LogClass.DebugLogError(pSVar4, null);
                return;
            }
        }
        iVar8 = 0;
        while (true)
        {
            iVar2 = this.mPlayTweens.Count;
            if ((iVar2) <= (iVar8))
            {
                iVar8 = 0;
                while (true)
                {
                    iVar2 = this.mTweeners.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        iVar8 = 0;
                        while (true)
                        {
                            iVar2 = this.mParticles.Count;
                            if ((iVar2) <= (iVar8))
                            {
                                return;
                            }
                            pDVar7 = this.mParticles[iVar8];
                            bVar1 = pDVar7 == null;
                            if (bVar1)
                            {
                                pSVar4 = this.name;
                                pSVar4 = UtilityClass.StrFormat("{0} UIAnimationEvent Particle does not exist.", pSVar4);
                                LogClass.DebugLogError(pSVar4, null);
                            }
                            if ((this.mParticles) == (null))
                            {
                                break;
                            }
                            pDVar7 = this.mParticles[iVar8];
                            pDVar7.Stop(true);
                            iVar8 = (iVar8) + (1);
                        }
                    }
                    var pDVar7_tw = this.mTweeners[iVar8];
                    bVar1 = pDVar7_tw == null;
                    if (bVar1)
                    {
                        pSVar4 = this.name;
                        pSVar4 = UtilityClass.StrFormat("{0} UIAnimationEvent Tweener does not exist.", pSVar4);
                        LogClass.DebugLogError(pSVar4, null);
                    }
                    pDVar7_tw = this.mTweeners[iVar8];
                    pDVar7_tw.enabled = false;
                    if ((this.mTweeners) == (null))
                    {
                        break;
                    }
                    pDVar7_tw = this.mTweeners[iVar8];
                    iVar8 = (iVar8) + (1);
                    pDVar7_tw.ignoreTimeScale = false;
                }
            }
            var pDVar7_pt = this.mPlayTweens[iVar8];
            bVar1 = pDVar7_pt == null;
            if (bVar1)
            {
                pSVar4 = this.name;
                pSVar4 = UtilityClass.StrFormat("{0} UIAnimationEvent PlayTween does not exist.", pSVar4);
                LogClass.DebugLogError(pSVar4, null);
            }
            pDVar7_pt = this.mPlayTweens[iVar8];
            pDVar7_pt.enabled = false;
            if ((this.mPlayTweens) == (null))
            {
                break;
            }
            pDVar7_pt = this.mPlayTweens[iVar8];
            pUVar5 = pDVar7_pt.GetComponentsInChildren<UITweener>();
            uVar10 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar10))
                {
                    break;
                }
                pUVar9 = pUVar5[uVar10];
                pUVar9.enabled = false;
                pUVar9 = pUVar5[uVar10];
                uVar10 = (uVar10) + (1);
                pUVar9.ignoreTimeScale = false;
            }
            iVar8 = (iVar8) + (1);
        }
    }

    public void SetEvent(string GKCKGDKHCNG, Action HPKAGJKGDMC)
    {
        bool bVar1;
        bVar1 = this.EEHBHJEPIMB.ContainsKey(GKCKGDKHCNG);
        if (bVar1)
        {
            this.EEHBHJEPIMB.Remove(GKCKGDKHCNG);
        }
        this.EEHBHJEPIMB.Add(GKCKGDKHCNG, HPKAGJKGDMC);
        return;
    }

}