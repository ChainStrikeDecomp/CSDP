using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Common_MaterialTooltip : BaseSubUI
{
    private UILabel LJGPIBIDCMC;
    private UILabel CPJBNAHENGN;
    private UISprite PHLKOKIHKLC;
    private UILabel HOGJIPHFPNN;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button_Close");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait_base/Portrait");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Quantity");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HOGJIPHFPNN = pUVar3;
        return;
    }


    public override void UpdateTarget()
    {
        GameObject this_00;

        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }
}