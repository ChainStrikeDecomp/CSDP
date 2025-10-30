using System.Collections;
using UnityEngine;

public class UI_Battle_Ap_Data : MonoBehaviour
{
    private Effect GEJFCIDANIL;
    private Effect KGMBECFNGPF;
    private Effect PIIHDOKJAAD;
    private Effect HFAGAPLLIBF;
    public Effect BLMOEJGGPNP;
    private int LAKCHBIFDOA;
    private WaitForSeconds MBINCOOHNBI;
    private Coroutine INJOOEHKFPO;
    private WaitForSeconds LBCJPBPFFAD;
    private WaitForSeconds BDHLDFMPDPA;

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public GameObject mGo;
    }

    public UI_Battle_Ap_Data()
    {
        LBCJPBPFFAD = new(0.2f);
        BDHLDFMPDPA = new(1.5f);
    }

    public void Init(int FGNBLEPEEJI)
    {
        WaitForSeconds this_00;
        Transform pTVar1;
        GameObject pGVar2;
        ParticleSystem[] pUVar3;
        UIPlayTween pUVar4;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        this_00 = new((FGNBLEPEEJI) * (0.1f));
        this.MBINCOOHNBI = this_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Loop");
        pGVar2 = pTVar1.gameObject;
        this.GEJFCIDANIL.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.GEJFCIDANIL.mGo;
        this.GEJFCIDANIL.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.GEJFCIDANIL.mPt = pUVar4;
        pGVar2 = this.GEJFCIDANIL.mGo;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Start");
        pGVar2 = pTVar1.gameObject;
        this.KGMBECFNGPF.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.KGMBECFNGPF.mGo;
        this.KGMBECFNGPF.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.KGMBECFNGPF.mPt = pUVar4;
        UtilityClass.SetActiveSafe(this.KGMBECFNGPF.mGo, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Restart");
        pGVar2 = pTVar1.gameObject;
        this.PIIHDOKJAAD.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.PIIHDOKJAAD.mGo;
        this.PIIHDOKJAAD.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.PIIHDOKJAAD.mPt = pUVar4;
        UtilityClass.SetActiveSafe(this.PIIHDOKJAAD.mGo, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_End");
        pGVar2 = pTVar1.gameObject;
        this.HFAGAPLLIBF.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.HFAGAPLLIBF.mGo;
        this.HFAGAPLLIBF.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.HFAGAPLLIBF.mPt = pUVar4;
        UtilityClass.SetActiveSafe(this.HFAGAPLLIBF.mGo, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Break");
        pGVar2 = pTVar1.gameObject;
        this.BLMOEJGGPNP.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        this.BLMOEJGGPNP.mPss = pUVar3;
        UtilityClass.SetActiveSafe(this.BLMOEJGGPNP.mGo, false);
        return;
    }

    public void PlayEffect(Effect FIKNACCLJFO)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        ParticleSystem[] pPVar3;
        UIPlayTween x;
        int uVar4;

        BGPFPBHEKJL = FIKNACCLJFO.mGo;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        uVar4 = 0;
        while (true)
        {
            if ((FIKNACCLJFO.mPss.Length) <= (uVar4))
            {
                x = FIKNACCLJFO.mPt;
                bVar1 = x != null;
                if (bVar1)
                {
                    FIKNACCLJFO.mPt.Play(true);
                    return;
                }
                return;
            }
            pPVar3 = FIKNACCLJFO.mPss;
            if ((pPVar3.Length) <= (uVar4))
            {
                break;
            }
            pPVar3[uVar4].Play();
            uVar4 = (uVar4) + (1);
        }
    }

    public void SetOffEffect()
    {
        bool bVar1;
        UPResourceManager this_00;
        GameObject pGVar2;
        Effect local_50;

        pGVar2 = this.GEJFCIDANIL.mGo;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UtilityClass.SetActiveSafe(this.KGMBECFNGPF.mGo, false);
        UtilityClass.SetActiveSafe(this.PIIHDOKJAAD.mGo, false);
        pGVar2 = this.HFAGAPLLIBF.mGo;
        bVar1 = pGVar2.activeSelf;
        if (!(bVar1))
        {
            if ((this.INJOOEHKFPO) != (null))
            {
                this_00 = UPResourceManager.Instance;
                this_00.StopCoroutine(this.INJOOEHKFPO);
            }
            local_50.mGo = this.HFAGAPLLIBF.mGo;
            local_50.mPt = this.HFAGAPLLIBF.mPt;
            local_50.mPss = this.HFAGAPLLIBF.mPss;
            PlayEffect(local_50);
        }
        return;
    }

    public void SetTurnOnEffect()
    {
        bool bVar1;
        UPResourceManager this_00;
        IEnumerator routine;
        Coroutine pCVar2;
        GameObject pGVar3;
        Effect local_70;
        Effect local_50;

        pGVar3 = this.PIIHDOKJAAD.mGo;
        UtilityClass.SetActiveSafe(pGVar3, false);
        UtilityClass.SetActiveSafe(this.KGMBECFNGPF.mGo, false);
        pGVar3 = this.HFAGAPLLIBF.mGo;
        bVar1 = pGVar3.activeSelf;
        if (bVar1)
        {
            pGVar3 = this.HFAGAPLLIBF.mGo;
            UtilityClass.SetActiveSafe(pGVar3, false);
            this_00 = UPResourceManager.Instance;
            local_50.mGo = this.KGMBECFNGPF.mGo;
            local_50.mPt = this.KGMBECFNGPF.mPt;
            local_50.mPss = this.KGMBECFNGPF.mPss;
            routine = this.StartTurnOn(local_50);
        }
        else
        {
            this_00 = UPResourceManager.Instance;
            local_70.mGo = this.PIIHDOKJAAD.mGo;
            local_70.mPt = this.PIIHDOKJAAD.mPt;
            local_70.mPss = this.PIIHDOKJAAD.mPss;
            routine = this.StartTurnOn(local_70);
        }
        pCVar2 = this_00.StartCoroutine(routine);
        this.INJOOEHKFPO = pCVar2;
        return;
    }

    public IEnumerator StartTurnOn(Effect effect)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds pWVar2 = null;
        int iVar3 = 0;
        GameObject BGPFPBHEKJL;
        UI_Battle_Ap_Data pUVar4;
        Effect UStack_80;
        Effect UStack_60;
        ParticleSystem[] pPStack_40;
        UIPlayTween pUStack_38;
        GameObject pGStack_30;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                pUVar4 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        if ((pUVar4) != (null))
                        {
                            pWVar2 = pUVar4.MBINCOOHNBI;
                            DKPPOLODFOJ = 1;
                            HNDLHAEMIJF = pWVar2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        break;
                    case 1:
                        UStack_60.mGo = effect.mGo;
                        DKPPOLODFOJ = -(1);
                        UStack_60.mPt = effect.mPt;
                        UStack_60.mPss = effect.mPss;
                        pPStack_40 = UStack_60.mPss;
                        pUStack_38 = UStack_60.mPt;
                        pGStack_30 = UStack_60.mGo;
                        PlayEffect(UStack_60);
                        pWVar2 = pUVar4.LBCJPBPFFAD;
                        iVar3 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        pGStack_30 = pUVar4.GEJFCIDANIL.mGo;
                        pUStack_38 = pUVar4.GEJFCIDANIL.mPt;
                        pPStack_40 = pUVar4.GEJFCIDANIL.mPss;
                        UStack_80.mGo = pUVar4.GEJFCIDANIL.mGo;
                        UStack_80.mPt = pUVar4.GEJFCIDANIL.mPt;
                        UStack_80.mPss = pUVar4.GEJFCIDANIL.mPss;
                        PlayEffect(UStack_80);
                        pWVar2 = pUVar4.BDHLDFMPDPA;
                        iVar3 = 3;
                        break;
                    case 3:
                        DKPPOLODFOJ = -(1);
                        BGPFPBHEKJL = pUVar4.KGMBECFNGPF.mGo;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                        UtilityClass.SetActiveSafe(pUVar4.PIIHDOKJAAD.mGo, false);
                        yield break;
                }
                DKPPOLODFOJ = iVar3;
                HNDLHAEMIJF = pWVar2;
                bVar1 = true;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }
}