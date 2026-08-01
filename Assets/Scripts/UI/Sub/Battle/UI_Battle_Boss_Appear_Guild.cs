using System;
using System.Collections;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Boss_Appear_Guild : BaseSubUI
{
    private Action MCFJIPGEHJB;
    private float EEPALJEHMPP;
    private ParticleSystem[] GLODAFGNEEK;
    private UILabel ILMMOFAFBLH;
    private UILabel OECLEKLIFKP;
    private UI_GuildEmblem KCCIFKADEKC;
    private WaitForSeconds CGHIBKNHPKD;

    public void Init()
    {
        Animator this_00;
        WaitForSeconds this_01;
        Transform pTVar1;
        ParticleSystem[] pSVar2;
        GameObject this_02;
        UI_GuildEmblem pUVar3;
        UILabel pUVar4;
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
        pTVar1 = pTVar1.Find("Particle_Line 1");
        pSVar2 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        this.GLODAFGNEEK = pSVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Emblem");
        this_02 = pTVar1.gameObject;
        pUVar3 = this_02.AddComponent<UI_GuildEmblem>();
        this.KCCIFKADEKC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label_Guild_Boss");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.ILMMOFAFBLH = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label_Guild_Name");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.OECLEKLIFKP = pUVar4;
        return;
    }

    public void Show(BattlePawn IGBLBAECHJP, Action IFPABIPOPIC)
    {
        GameObject BGPFPBHEKJL;
        IEnumerator routine;
        string LNENGBAHBKI;
        GuildWarManager pGVar1;
        UI_GuildEmblem this_00;
        UILabel pUVar2;
        GuildBattleStepBattle GStack_c0;
        GuildBattleStepBattle GStack_78;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        SoundHelper.Play("se_ui_dungeon_cinema_02", 0.0f);
        this.MCFJIPGEHJB = IFPABIPOPIC;
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        pUVar2 = this.ILMMOFAFBLH;
        LNENGBAHBKI = IGBLBAECHJP.GetName();
        pUVar2.text = LNENGBAHBKI;
        pUVar2 = this.OECLEKLIFKP;
        pGVar1 = GuildWarManager.Instance;
        GStack_78 = pGVar1.GetGuildBattleStepBattle();
        pUVar2.text = GStack_78.mTopBannerInfo.mOpponentGuildName;
        this_00 = this.KCCIFKADEKC;
        pGVar1 = GuildWarManager.Instance;
        GStack_c0 = pGVar1.GetGuildBattleStepBattle();
        this_00.Set(GStack_c0.mTopBannerInfo.mOppenentGuildMark);
        return;
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar2;
        UI_Battle_Boss_Appear_Guild this_00;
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
                        yield return HNDLHAEMIJF; continue;
                    }
                    pPVar3 = this_00.GLODAFGNEEK;
                    if ((pPVar3) == (null))
                    {
                        break;
                    }
                    pPVar3[uVar4].Play(false);
                    uVar4 = (uVar4) + (1);
                }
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