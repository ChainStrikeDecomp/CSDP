using System;
using System.Collections;
using UnityEngine;

public class UI_Battle_Boss_Appear_Big : BaseSubUI
{
    private Action MCFJIPGEHJB;
    private float EEPALJEHMPP;
    private ParticleSystem[] GLODAFGNEEK;
    private UILabel LJGPIBIDCMC;
    private WaitForSeconds CGHIBKNHPKD;

    public void Init()
    {
        Animator this_00;
        WaitForSeconds this_01;
        Transform pTVar1;
        ParticleSystem[] pSVar2;
        UILabel pUVar3;
        TableManager this_02;
        string LNENGBAHBKI;
        float seconds;
        AnimatorStateInfo local_88;
        AnimatorStateInfo local_60;

        this_00 = this.GetComponent<Animator>();
        local_88 = this_00.GetCurrentAnimatorStateInfo(0);
        local_60 = local_88;
        seconds = local_60.length;
        this.EEPALJEHMPP = seconds;
        this_01 = new(seconds);
        this.CGHIBKNHPKD = this_01;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Particle_Spark 1");
        pSVar2 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        this.GLODAFGNEEK = pSVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Main");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Sub");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("selectstage_0018");
        pUVar3.text = LNENGBAHBKI;
        return;
    }

    public void Show(BattlePawn IGBLBAECHJP, Action IFPABIPOPIC)
    {
        GameObject BGPFPBHEKJL;
        IEnumerator routine;
        string LNENGBAHBKI;
        UILabel this_00;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        SoundHelper.Play("se_ui_dungeon_cinema_02", 0.0f);
        this.MCFJIPGEHJB = IFPABIPOPIC;
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        this_00 = this.LJGPIBIDCMC;
        LNENGBAHBKI = IGBLBAECHJP.GetName();
        this_00.text = LNENGBAHBKI;
        return;
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar2;
        UI_Battle_Boss_Appear_Big this_00;
        ParticleSystem[] pPVar3;
        int uVar4;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00.MCFJIPGEHJB.Invoke();
                BGPFPBHEKJL = this_00.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            else if (DKPPOLODFOJ == 0)
            {
                uVar4 = 0;
                DKPPOLODFOJ = -(1);
                while (true)
                {
                    if ((this_00.GLODAFGNEEK.Length) <= (uVar4))
                    {
                        pWVar2 = this_00.CGHIBKNHPKD;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar2;
                        yield return HNDLHAEMIJF; break;
                    }
                    pPVar3 = this_00.GLODAFGNEEK;
                    if ((pPVar3) == (null))
                    {
                        break;
                    }
                    pPVar3[uVar4].Play(false);
                    uVar4 = (uVar4) + (1);
                }
                continue;
            }
            yield break;
        }
    }

    public void HideBoss()
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.StopAllCoroutines();
        return;
    }
}