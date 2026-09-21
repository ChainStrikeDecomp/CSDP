using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Char_Awaken_Finish : BaseSubUI
{
    public void Init(Action ACNMKHLKKMF)
    {
        UIManager this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        Transform pTVar1;
        UILabel pUVar2;
        UIPlayTween pUVar3;
        List<EventDelegate> pLVar5;

        var onFinish = ACNMKHLKKMF;
        base.Awake();
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("guardianmanage_0059");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Base/Label 2");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Base/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = LNENGBAHBKI;
        pUVar3 = this.GetComponent<UIPlayTween>();
        pUVar3.Play(true);
        SoundHelper.Play("se_ui_awaken02", 0.0f);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Fx/Light 5");
        var pUVar3_00 = pTVar1.GetComponent<TweenScale>();
        pLVar5 = pUVar3_00.onFinished;
        EventDelegate.Set(pLVar5, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Bt");
        var pUVar3_01 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar3_01.onClick;
        EventDelegate.Set(pLVar5, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Finish);
            if ((onFinish) != (null))
            {
                onFinish.Invoke();
                return;
            }
            return;
        });
        return;
    }
}