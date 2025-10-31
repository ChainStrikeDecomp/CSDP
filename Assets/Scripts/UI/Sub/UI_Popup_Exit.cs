using System;
using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;

[CanBack]
public class UI_Popup_Exit : BaseSubUI
{
    private UILabel CMMJJOLCNCF;
    private UILabel MCBGHLKIHHJ;
    private UILabel EFBPEFKFJEH;
    private UILabel KCMFFCACKDI;
    private UILabel COILIPHLGBG;
    private UILabel KJJMLPIIBFF;
    private Action<ClickAction> _callback;

    private event Action<ClickAction> KAKOMPAAAII;

    // Nested types
    public enum ClickAction
    {
        No = 0,
        Yes = 1,
        Function = 2
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.CMMJJOLCNCF = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MCBGHLKIHHJ = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/SubContents/Label_SubContents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.EFBPEFKFJEH = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Button_Yes/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.KCMFFCACKDI = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Button_No/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.COILIPHLGBG = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Button_Function/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.KJJMLPIIBFF = pUVar2;
        pUVar2 = this.KCMFFCACKDI;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0011");
        pUVar2.text = pSVar4;
        pUVar2 = this.COILIPHLGBG;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0012");
        pUVar2.text = pSVar4;
        pUVar2 = this.KJJMLPIIBFF;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common_msg0050");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Button_Yes");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, OnYes);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Button_No");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, OnNo);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Button_Function");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, OnFunction);
        return;
    }

    public void Show(string MNHGOJIMJKI, string EDFMAPHACGE, string AHFAENKFOJE, Action<ClickAction> CLMJEMIFADL)
    {
        bool bVar1;
        TableManager this_00;
        UILabel this_01;

        this.MCBGHLKIHHJ.text = MNHGOJIMJKI;
        this.EFBPEFKFJEH.text = EDFMAPHACGE;
        bVar1 = string.IsNullOrEmpty(AHFAENKFOJE);
        this_01 = this.CMMJJOLCNCF;
        if (bVar1)
        {
            this_00 = TableManager.Instance;
            AHFAENKFOJE = this_00.GetDescription("common0003");
        }
        this_01.text = AHFAENKFOJE;
        this._callback = CLMJEMIFADL;
        return;
    }

    public void OnYes()
    {
        throw new NotImplementedException();
    }

    public void OnNo()
    {
        throw new NotImplementedException();
    }

    public void OnFunction()
    {
        throw new NotImplementedException();
    }
}