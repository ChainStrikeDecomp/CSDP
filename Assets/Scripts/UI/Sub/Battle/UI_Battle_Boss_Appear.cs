using System;
using UnityEngine;

public class UI_Battle_Boss_Appear : BaseSubUI
{
    private UIPlayTween DHIKBNDNDID;
    private Action MCFJIPGEHJB;
    private UILabel OICLKFIGOJL;
    private Transform IODMOAHIIGM;
    private Material CBPFOBOBICF;
    private Animation BGFNHFJKCBK;
    private float EEPALJEHMPP;
    private ParticleSystem[] GLODAFGNEEK;
    private WaitForSeconds IOGJAPNPEBD;
    private WaitForSeconds CGHIBKNHPKD;

    public override void Awake()
    {
        UIManager this_00;
        Transform OHJPMCMDAFE;
        GameDefine.DeviceScreenTableDataStr GStack_40;

        this_00 = UIManager.Instance;
        GStack_40 = this_00.mDeviceScreenTableData;
        if ((GStack_40.mNotch) != (false))
        {
            OHJPMCMDAFE = this.transform;
            UIUtilityClass.SetScale(OHJPMCMDAFE);
        }
        base.Awake();
        return;
    }

    public UI_Battle_Boss_Appear()
    {
        this.IOGJAPNPEBD = new(0.35f);
    }

    public void Init()
    {
        Animator pUVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        WaitForSeconds this_01;
        ParticleSystem[] pSVar4;
        float seconds;
        AnimatorStateInfo local_88;

        var pUVar1_Tween = this.GetComponent<UIPlayTween>();
        this.DHIKBNDNDID = pUVar1_Tween;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Appear_namebase/Main");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.OICLKFIGOJL = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Appear_portrait/PortraitPos");
        this.IODMOAHIIGM = pTVar2;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Appear_namebase/Sub");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("selectstage_0018");
        pUVar3.text = LNENGBAHBKI;
        pUVar1 = this.GetComponent<Animator>();
        local_88 = pUVar1.GetCurrentAnimatorStateInfo(0);
        seconds = local_88.length;
        this.EEPALJEHMPP = seconds;
        this_01 = new(seconds);
        this.CGHIBKNHPKD = this_01;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Light/Particle_Spark 3");
        pSVar4 = pTVar2.GetComponentsInChildren<ParticleSystem>(true);
        this.GLODAFGNEEK = pSVar4;
        return;
    }

}