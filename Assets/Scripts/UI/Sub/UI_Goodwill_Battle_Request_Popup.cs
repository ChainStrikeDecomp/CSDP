using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Goodwill_Battle_Request_Popup : BaseSubUI
{
    private UILabel EBKMKBDOPOK;
    private UILabel EHIEKNMPMIJ;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        Callback pEVar6;
        List<EventDelegate> pLVar8;
        GameTableDataStr GVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Btn_Yes");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Btn_Yes/Label_Yes");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0011");
        pUVar3.text = pSVar5;
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.ClickOK);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Btn_No");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Btn_No/Label_No");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0012");
        pUVar3.text = pSVar5;
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.ClickCancel);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Label_Battle_Request");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.EBKMKBDOPOK = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Text_Num_bg/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.EHIEKNMPMIJ = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Progress_Bar_Time");
        var pUVar2_1 = pTVar1.GetComponent<UIPlayTween>();
        pUVar2_1.Play(true);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Progress_Bar_Time/Bar_Color");
        var pUVar2_2 = pTVar1.GetComponent<TweenWidth>();
        pTVar4 = TableManager.Instance;
        GVar9 = pTVar4.GetGameInfo(0x927e0, 0);
        if ((pUVar2) != (null))
        {
            pUVar2_2.duration = GVar9.mValue01;
            pLVar8 = pUVar2_2.onFinished;
            EventDelegate.Set(pLVar8, this.BattleRequestFail);
            return;
        }
    }


    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickCancel();
        return;
    }

    public void ClickCancel()
    {
        throw new NotImplementedException();
    }

    public void ClickOK()
    {
        throw new NotImplementedException();
    }

    public void BattleRequestFail()
    {
        throw new NotImplementedException();
    }
}