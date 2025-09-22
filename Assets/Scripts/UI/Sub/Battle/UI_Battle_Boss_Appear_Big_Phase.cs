using System;
using UnityEngine;

public class UI_Battle_Boss_Appear_Big_Phase : BaseSubUI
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
        pTVar1 = pTVar1.Find("Base/Sub");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Main");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("worldboss013");
        pUVar3.text = LNENGBAHBKI;
        return;
    }

}