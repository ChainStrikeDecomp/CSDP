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

    public void RunPlayTween_Forward(string NPFEHFHMOEK)
    {
        bool bVar1;
        UIPlayTween this_00;
        this_00 = this.GetPlayTween(NPFEHFHMOEK);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.Play(true);
            return;
        }
        return;
    }

    public UIPlayTween GetPlayTween(string NPFEHFHMOEK)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        UIPlayTween pUVar4;
        int index;

        index = 0;
        while (true)
        {
            iVar2 = this.mPlayTweens.Count;
            if ((iVar2) <= (index))
            {
                pSVar3 = this.name;
                pSVar3 = UtilityClass.StrFormat_1("{0}ì?? UIAnimationEventì?? '{1}'ì?´ ë?±ë¡?ë??ì?´ ì??ì§? ì??ì?µë??ë?¤.", pSVar3, NPFEHFHMOEK);
                LogClass.DebugLogError(pSVar3, null);
                return null;
            }
            var this_00 = this.mPlayTweens[index];
            if ((this_00) == (null))
            {
                break;
            }
            pSVar3 = this_00.name;
            bVar1 = pSVar3.Equals(NPFEHFHMOEK);
            if (bVar1)
            {
                if ((this.mPlayTweens) != (null))
                {
                    pUVar4 = this.mPlayTweens[index];
                    return pUVar4;
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public void RunPlayTween_Reverse(string NPFEHFHMOEK)
    {
        bool bVar1;
        UIPlayTween this_00;
        this_00 = this.GetPlayTween(NPFEHFHMOEK);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.Play(false);
            return;
        }
        return;
    }

    public void RunTweener_Forward(string NPFEHFHMOEK)
    {
        bool bVar1;
        UITweener this_00;
        this_00 = this.GetTweener(NPFEHFHMOEK);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            if ((this_00) != (null))
            {
                this_00.ResetToBeginning();
                this_00.PlayForward();
                return;
            }
        }
        return;
    }

    public UITweener GetTweener(string NPFEHFHMOEK)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        UITweener pUVar4;
        int index;

        index = 0;
        while (true)
        {
            iVar2 = this.mTweeners.Count;
            if ((iVar2) <= (index))
            {
                pSVar3 = this.name;
                pSVar3 = UtilityClass.StrFormat_1("{0}ì?? UIAnimationEventì?? '{1}'ì?´ ë?±ë¡?ë??ì?´ ì??ì§? ì??ì?µë??ë?¤.", pSVar3, NPFEHFHMOEK);
                LogClass.DebugLogError(pSVar3, null);
                return null;
            }
            var this_00 = this.mTweeners[index];
            if ((this_00) == (null))
            {
                break;
            }
            pSVar3 = this_00.name;
            bVar1 = pSVar3.Equals(NPFEHFHMOEK);
            if (bVar1)
            {
                if ((this.mTweeners) != (null))
                {
                    pUVar4 = this.mTweeners[index];
                    return pUVar4;
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public void RunTweener_Reverse(string NPFEHFHMOEK)
    {
        bool bVar1;
        UITweener this_00;
        this_00 = this.GetTweener(NPFEHFHMOEK);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.PlayReverse();
            return;
        }
        return;
    }

    public void RunParticle(string NPFEHFHMOEK)
    {
        bool bVar1;
        ParticleSystem x;

        x = this.GetParticle(NPFEHFHMOEK);
        bVar1 = x != null;
        if (bVar1)
        {
            x.Play(true);
            return;
        }
        return;
    }

    public ParticleSystem GetParticle(string NPFEHFHMOEK)
    {
        bool bVar1;
        int iVar2;
        string pSVar4;
        int index;

        index = 0;
        while (true)
        {
            iVar2 = this.mParticles.Count;
            if ((iVar2) <= (index))
            {
                pSVar4 = this.name;
                pSVar4 = UtilityClass.StrFormat_1("{0}ì?? UIAnimationEventì?? '{1}'ì?´ ë?±ë¡?ë??ì?´ ì??ì§? ì??ì?µë??ë?¤.", pSVar4, NPFEHFHMOEK);
                LogClass.DebugLogError(pSVar4, null);
                return null;
            }
            var pDVar3 = this.mParticles[index];
            if ((pDVar3) == (null))
            {
                break;
            }
            pSVar4 = pDVar3.name;
            bVar1 = pSVar4.Equals(NPFEHFHMOEK);
            if (bVar1)
            {
                if ((this.mParticles) != (null))
                {
                    pDVar3 = this.mParticles[index];
                    return pDVar3;
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public void ReceiveAnimEvent(string GKCKGDKHCNG)
    {
        bool bVar1;
        Action this_00;
        string message;

        bVar1 = this.EEHBHJEPIMB.ContainsKey(GKCKGDKHCNG);
        if (!(bVar1))
        {
            message = string.Concat("ì?´ë²¤í?¸ê°? ë?±ë¡?ë??ì?´ ì??ì§? ì??ì?? : ", GKCKGDKHCNG);
            LogClass.DebugLogError(message, null);
            return;
        }
        this_00 = this.EEHBHJEPIMB[GKCKGDKHCNG];
        this_00.Invoke();
        return;
    }

    public void StopAndInactive_ParticlesAll()
    {
        int iVar1;
        GameObject this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.mParticles.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            var pDVar2 = this.mParticles[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            pDVar2.Stop();
            pDVar2 = this.mParticles[index];
            this_00 = pDVar2.gameObject;
            this_00.SetActive(false);
            index = (index) + (1);
        }
    }
}