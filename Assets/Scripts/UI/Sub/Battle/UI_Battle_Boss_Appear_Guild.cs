using System;
using UnityEngine;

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

}