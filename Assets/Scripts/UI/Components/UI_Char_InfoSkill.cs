using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Char_InfoSkill : MonoBehaviour
{
    private GameDefine.SkillTableStr _JIMNHDDIBMN_k__BackingField;
    private int _PMEJBLEBCOK_k__BackingField;
    private UISprite PHLKOKIHKLC;
    private UILabel JNOCGLGJCKH;
    private UILabel IDGPIDGNFGG;
    private GameObject IHPNBPGIAAP;
    private GameObject BBMIHHJDODE;
    private Action EOEAMHCBKNC;

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        GameObject pGVar5;
        UIEventTrigger pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Icon");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Lv");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Lv");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.JNOCGLGJCKH = pUVar4;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Effect_passive");
        pGVar5 = pTVar2.gameObject;
        this.IHPNBPGIAAP = pGVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Lb_Ap");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.IDGPIDGNFGG = pUVar4;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Lock");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Lock");
            pGVar5 = pTVar2.gameObject;
            this.BBMIHHJDODE = pGVar5;
        }
        pUVar6 = this.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar6.onPress;
        EventDelegate.Set(GKMEFHBPPKM, DoPress);
        return;
    }

    public void DoPress()
    {
        throw new NotImplementedException();
    }
}