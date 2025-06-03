using System;
using System.Collections.Generic;
using UnityEngine;

[CanBack]
public class UI_Video : BaseSubUI
{
    private MediaPlayerCtrl EOHIOMCEHJK;
    private MediaPlayerCtrl.VideoEnd CHJCNIEENHB;
    private int HOEBGKOHCJD;
    private int GPALPMBAOHK;
    private UIButton LPLCCMEDHPI;
    private GameObject AFPCJENLKBL;
    private UILabel JJFCAHBCOFO;
    private TweenAlpha GPMKINFCEPO;
    private UILabel DFFBJPFIEDJ;
    private UIEventTrigger CDLODBBCECN;
    private float ODMDKKGAJGM;
    private float FMEDNIFHDEK;
    private List<GameDefine.Caption> BKMEDOFGGHA;

    public override void CustomBackFunction()
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        throw new NotImplementedException();
    }

    public new void Awake()
    {
        List<GameDefine.Caption> this_00;
        Transform pTVar1;
        UIButton this_01;
        GameObject pGVar2;
        UILabel pUVar4;
        TableManager this_02;
        string LNENGBAHBKI;
        TweenAlpha this_03;
        UIEventTrigger pUVar5;
        List<EventDelegate> pLVar6;

        base.Awake();
        this.ODMDKKGAJGM = -(1.0f);
        this_00 = new();
        this.BKMEDOFGGHA = this_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip");
        this_01 = pTVar1.GetComponent<UIButton>();
        this.LPLCCMEDHPI = this_01;
        pGVar2 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pLVar6 = this.LPLCCMEDHPI.onClick;
        EventDelegate.Set(pLVar6, CustomBackFunction);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("common0065");
        pUVar4.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Caption");
        pGVar2 = pTVar1.gameObject;
        this.AFPCJENLKBL = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Caption/Label_Caption");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.JJFCAHBCOFO = pUVar4;
        UtilityClass.SetActiveSafe(this.AFPCJENLKBL, false);
        pTVar1 = this.JJFCAHBCOFO.transform;
        this_03 = pTVar1.GetComponent<TweenAlpha>();
        this.GPMKINFCEPO = this_03;
        this_03.enabled = false;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Time");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar4;
        pGVar2 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.FMEDNIFHDEK = 1.0f;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip_Whole");
        pUVar5 = pTVar1.GetComponent<UIEventTrigger>();
        this.CDLODBBCECN = pUVar5;
        pLVar6 = pUVar5.onPress;
        EventDelegate.Set(pLVar6, SetSpeedFast);
        pLVar6 = this.CDLODBBCECN.onRelease;
        EventDelegate.Set(pLVar6, SetSpeedNormal);
        return;
    }

    public void SetSpeedFast()
    {
        throw new NotImplementedException();
    }

    public void SetSpeedNormal()
    {
        throw new NotImplementedException();
    }
}