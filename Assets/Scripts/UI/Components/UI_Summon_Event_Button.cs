using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Summon_Event_Button : MonoBehaviour
{
    private UI_Summon CAGAMGOHHOE;
    private UILabel DFFBJPFIEDJ;
    private GameDefine.SummonInfoStr _NELMHDOIJFG_k__BackingField;
    private DateTime DKCCNGAEHIF;

    public void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        Callback this_00;
        UILabel this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, ClickEventButton);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button/Label");
        this_01 = pTVar1.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = this_01;
        this_01.text = "";
        return;
    }

    public void ClickEventButton()
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        bool bVar1;
        DateTime d2;
        TimeSpan t1;
        UIManager this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        DateTime d1;

        d2 = ServerTimeInfo.GetServerCurrentTime(true);
        d1 = this.DKCCNGAEHIF;
        t1 = d1 - d2;
        bVar1 = t1 < TimeSpan.Zero;
        if (bVar1)
        {
            this_00 = UIManager.Instance;
            this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Summon);
            return;
        }
        this_01 = this.DFFBJPFIEDJ;
        LNENGBAHBKI = UIUtilityClass.GetRemainTimeShortText(t1);
        this_01.text = LNENGBAHBKI;
        return;
    }
}